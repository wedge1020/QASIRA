// Battle.cs -- a battle, fought where the party stands: gauges that fill in real time, commands,
// techs that hit by position, dual techs. Every action is a script (an iterator): it moves the
// sprites, waits some frames, and deals the harm at the right moment.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public class Unit
    {
        public Actor A;
        public Hero H;                          // one of these two
        public Foe F;
        public float HomeX, HomeY;
        public float Gauge;                     // 0 to 100
        public bool Queued;                     // its order waits its turn
        public bool Guard;                      // until it acts again
        public int Turns;
        public bool Charged;                    // the Shade, before its worst

        public bool IsFoe => F != null;
        public bool Alive => F != null ? F.Hp > 0 : H.Hp > 0;
        public string Name => F != null ? F.Info.Name : H.Name;
        public int Spd => F != null ? F.Info.Spd : H.Spd;
        public int Def => F != null ? F.Info.Def : H.Defense;
        public int Height => F != null ? F.Height : 50;
        /// Nobody can hurt it, and nobody has to: the Weeper, among the goads (Sea.cs).
        public bool Safe => F != null && F.Info.Calm;
        public bool Ready => Alive && Gauge >= 100 && !Queued;
    }

    public class Order
    {
        public Unit By, With, Target;
        public Tech Tech;                       // null: the plain attack
        public int Item = -1;
        public bool Guard;
        public bool Special;                    // a foe's own way (FoeAct)
    }

    public class Battle
    {
        enum Menu { None, Command, Techs, Items, Target }

        readonly Field field;
        readonly List<Unit> party = new List<Unit>(), foes = new List<Unit>();
        readonly List<Order> orders = new List<Order>();
        IEnumerator<int> act;
        int actWait;
        public readonly int Pack;
        public readonly int StartFrame;
        public int CenterX, CenterY;
        public bool Over, Lost, Fled;
        bool hasBoss;
        bool ending;
        int wall;                               // frames the Shell Wall still stands

        Menu menu;
        Unit chooser;
        Order draft;
        int at, sub;                            // cursors: the command, the list
        List<Tech> techs;
        readonly List<Unit> aims = new List<Unit>();
        int aim;
        string banner, prompt;
        int bannerTime;

        static readonly string[,] commandNames = { { "Attack", "Tech", "Item", "Guard" }, { "Atacar", "Técnica", "Objeto", "Defender" }, { "Attaquer", "Technique", "Objet", "Garde" } };
        const int Commands = 4;
        static string Command(int i) => commandNames[Now, i];

        public Battle(Field f, List<Foe> pack, int packId, bool first)
        {
            field = f;
            Pack = packId;
            StartFrame = Game.Frame;
            float px = f.Player.X, py = f.Player.Y, ex = 0, ey = 0;
            bool boss = false;
            foreach (Foe e in pack) { ex += e.X; ey += e.Y; if (e.IsBoss) boss = true; }
            ex /= pack.Count; ey /= pack.Count;
            int side = px <= ex ? 1 : -1;       // where the foes stand
            float cx = (px + ex) / 2, cy = (py + ey) / 2;
            CenterX = (int)cx; CenterY = (int)cy;
            Spread((int)px / 32, (int)(py - 4) / 32);
            int i = 0;
            foreach (Actor a in f.Walkers) {
                var u = new Unit { A = a, H = Party.Members[i] };
                Place(u, cx - side * (100 + i % 2 * 34), cy - 34 + i * 42);
                u.Gauge = first ? 100 : 30 + Game.Roll(40);
                party.Add(u);
                i++;
            }
            i = 0;
            Foe still = null;                   // the Weeper stays where it lies, and the party stands below it
            foreach (Foe e in pack) if (e.Info.Calm) still = e;
            if (still != null) {
                CenterX = (int)still.X; CenterY = (int)still.Y + 52;
                for (int k = 0; k < party.Count; k++) Place(party[k], still.X - 164 + k * 74, still.Y + 142 + k % 2 * 14);
            }
            foreach (Foe e in pack) {
                var u = new Unit { A = e, F = e };
                if (still != null) { u.HomeX = e.X; u.HomeY = e.Y; u.Gauge = Game.Roll(50); foes.Add(u); continue; }
                bool lead = boss || pack.Count == 1;
                Place(u, cx + side * (lead ? 100 : 74 + i % 2 * 62), cy + (boss ? 36 : lead ? 10 : -52 + i * 40));
                u.Gauge = first ? 0 : Game.Roll(50);
                foes.Add(u);
                i++;
            }
            foreach (Unit u in party) { u.A.WalkTo(u.HomeX, u.HomeY, 5); u.A.Pose = -1; }
            foreach (Unit u in foes) { u.F.PushX = u.F.PushY = 0; u.F.Stun = 0; u.A.WalkTo(u.HomeX, u.HomeY, 4); }
            hasBoss = boss || packId == 9;     // a guardian in a Big picture (the Iron Warden) is one too
            Synth.Play(!hasBoss ? Music.battle : pack[0].Kind == FoeKind.Shade ? Music.boss : Music.guardian);
            if (first) Say(Tr("First strike!", "¡Primer golpe!", "Premier coup !"));
        }

        // the ground that joins on to where the party is: nobody may be put behind a wall, a lock or a tree, where
        // they could not walk out again after the battle (or would be past a gate that is still shut)
        bool[] near;
        void Spread(int sx, int sy)
        {
            Area m = field.Map;
            near = new bool[m.W * m.H];
            var q = new Queue<int>();
            near[sy * m.W + sx] = true;
            q.Enqueue(sy * m.W + sx);
            while (q.Count > 0) {
                int c = q.Dequeue(), x = c % m.W, y = c / m.W;
                for (int d = 0; d < 4; d++) {
                    int nx = x + Dir.DX[d], ny = y + Dir.DY[d], n = ny * m.W + nx;
                    if (nx < 0 || ny < 0 || nx >= m.W || ny >= m.H || Math.Abs(nx - sx) > 14 || Math.Abs(ny - sy) > 10) continue;
                    if (near[n] || (m.Solid[n] && !m.Water[n])) continue;
                    near[n] = true;
                    q.Enqueue(n);
                }
            }
        }

        // a place to stand near x, y
        void Place(Unit u, float x, float y)
        {
            u.HomeX = u.A.X; u.HomeY = u.A.Y;
            for (int r = 0; r <= 6; r++)
                for (int k = 0; k < 8; k++) {
                    float tx = x + ring[k * 2] * r * 14, ty = y + ring[k * 2 + 1] * r * 14;
                    if (!field.Map.Free(tx, ty) || !near[(int)(ty - 4) / 32 * field.Map.W + (int)tx / 32] || field.Map.WayOut(tx, ty) || Taken(party, tx, ty) || Taken(foes, tx, ty)) continue;
                    u.HomeX = tx; u.HomeY = ty;
                    return;
                }
        }
        static readonly int[] ring = { 0, 1, 1, 0, 0, -1, -1, 0, 1, 1, -1, 1, 1, -1, -1, -1 };

        static bool Taken(List<Unit> l, float x, float y)
        {
            foreach (Unit u in l)
                if (Math.Abs(u.HomeX - x) < 26 && Math.Abs(u.HomeY - y) < 22) return true;
            return false;
        }

        void Say(string s) { banner = s; bannerTime = 80; }

        static Unit FirstAlive(List<Unit> l)
        {
            foreach (Unit u in l) if (u.Alive && !u.Safe) return u;
            return null;
        }

        // ---- a frame
        public void Update()
        {
            if (bannerTime > 0) bannerTime--;
            foreach (Unit u in party) {
                u.A.StepWalk();
                if (u.A.Walking) continue;
                if (!u.Alive) { u.A.Steps = 0; u.A.Pose = Actor.Down; }     // also who was down before this battle began
                else if (act == null) Settle(u, foes);
            }
            foreach (Unit u in foes) { u.A.StepWalk(); if (act == null && !u.A.Walking) Settle(u, party); }
            if (ending) { StepAct(); return; }

            if (act == null && orders.Count > 0) {
                Order o = orders[0];
                orders.RemoveAt(0);
                o.By.Queued = false;
                if (o.With != null) o.With.Queued = false;
                if (o.By.Alive && (o.With == null || o.With.Alive)) { act = Perform(o); actWait = 0; }
            }
            if (act != null) StepAct();
            else {
                // time waits while the player reads a list or picks a target (not in Hard)
                if (menu <= Menu.Command || Party.Mode == Difficulty.Hard) {
                    FillGauges(party);
                    FillGauges(foes);
                    if (wall > 0) wall--;
                }
                foreach (Unit u in foes) if (u.Ready) Decide(u);
            }
            if (act == null) {
                if (Fled) { CloseMenu(); Over = true; return; }
                if (FirstAlive(foes) == null) { ending = true; CloseMenu(); act = Victory(); actWait = 20; return; }
                if (FirstAlive(party) == null) { ending = true; CloseMenu(); act = Defeat(); actWait = 30; return; }
            }
            StepMenu();
        }

        void StepAct()
        {
            if (act == null) return;
            if (actWait > 0) { actWait--; return; }
            if (act.MoveNext()) actWait = act.Current;
            else act = null;
        }

        // standing ready: turned to the other side
        void Settle(Unit u, List<Unit> others)
        {
            if (!u.Alive) return;
            u.A.Steps = 0;
            Unit o = FirstAlive(others);
            if (o != null) u.A.Dir = o.HomeX < u.HomeX ? Dir.Left : Dir.Right;
            if (!u.IsFoe) u.A.Pose = u.Guard ? Actor.Hurt : -1;
        }

        void FillGauges(List<Unit> l)
        {
            foreach (Unit u in l) {
                if (!u.Alive) { u.Gauge = 0; continue; }
                if (u.Gauge >= 100) continue;
                u.Gauge += (0.22f + u.Spd * 0.026f) * (u.IsFoe && Party.Mode == Difficulty.Hard ? 1.12f : 1) * (u.Safe ? 0.25f + 0.1f * Goads : 1);
                if (u.Gauge >= 100) { u.Gauge = 100; if (!u.IsFoe) Synth.Sfx(Music.ready); }
            }
        }

        // what still hurts the Weeper: the fewer, the quieter it lies
        int Goads { get { int n = 0; foreach (Unit u in foes) if (u.Alive && !u.Safe) n++; return n; } }

#if T_LINE
        /// A test: two foes have their blows waiting, then somebody attacks, then somebody takes out an ash. Is the ash first?
        public bool HelpIsFirst()
        {
            orders.Clear();
            orders.Add(new Order { By = foes[0], Target = party[0] });
            orders.Add(new Order { By = foes[1], Target = party[0] });
            Line(new Order { By = party[0], Target = foes[0] });
            var ash = new Order { By = party[1], Target = party[0], Item = (int)Item.Ash };
            Line(ash);
            return orders[0] == ash && orders[3].By == party[0];
        }
#endif

        /// Puts an order of the party's in line. Help (an item, a healing, a guard) goes before whatever the foes
        /// still have waiting, or an ash would come five blows late; not in Hard.
        void Line(Order o)
        {
            int i = orders.Count;
            bool help = o.Guard || o.Item >= 0 && o.Item != (int)Item.Flask || o.Tech != null && (o.Tech.Aim == Aim.Ally || o.Tech.Aim == Aim.Party);
            if (help && Party.Mode != Difficulty.Hard)
                for (i = 0; i < orders.Count && !orders[i].By.IsFoe; ) i++;
            orders.Insert(i, o);
        }

        // ---- the player's side: menus
        void CloseMenu() { menu = Menu.None; chooser = null; draft = null; prompt = null; }

        void StepMenu()
        {
            if (chooser != null && !chooser.Alive) CloseMenu();
            if (menu == Menu.None) {
#if T_AUTO
                foreach (Unit u in party) if (u.Ready) {
#if T_HUMAN
#if T_SLOW
                    if (++autoWait < 150) return;       // and looks for the right thing
#else
                    if (++autoWait < 75) return;        // someone who reads the menu first
#endif
                    autoWait = 0;
#endif
                    Auto(u);
                    return;
                }
#endif
                foreach (Unit u in party)
                    if (u.Ready) { chooser = u; menu = Menu.Command; at = 0; u.Guard = false; break; }
                return;
            }
            switch (menu) {
            case Menu.Command:
                at = Pad.Move(at, Commands, 1);
                if (In.IsPressed(Button.Right) || In.IsPressed(Button.R)) NextChooser();
                if (!Pad.Ok) return;
                Synth.Sfx(Music.confirm);
                draft = new Order { By = chooser };
                sub = 0;
                switch (at) {
                case 0: Pick(Aim.Foe, Command(0)); break;
                case 1: techs = Party.Known(chooser.H); menu = Menu.Techs; break;
                case 2: menu = Menu.Items; break;
                case 3: draft.Guard = true; Commit(); break;
                }
                break;
            case Menu.Techs:
                sub = Pad.Move(sub, techs.Count, 1);
                prompt = techs.Count > 0 ? techs[sub].Help : "";
                if (Pad.Back) { Back(Menu.Command); return; }
                if (!Pad.Ok || techs.Count == 0) return;
                if (!CanUse(chooser, techs[sub])) { Synth.Sfx(Music.buzz); return; }
                Synth.Sfx(Music.confirm);
                draft.Tech = techs[sub];
                draft.With = PartnerOf(chooser, techs[sub]);
                Pick(techs[sub].Aim, techs[sub].Name);
                break;
            case Menu.Items:
                sub = Pad.Move(sub, Items.Count, 1);
                prompt = Items.Help(sub);
                if (Pad.Back) { Back(Menu.Command); return; }
                if (!Pad.Ok) return;
                if (Party.Bag[sub] == 0) { Synth.Sfx(Music.buzz); return; }
                Synth.Sfx(Music.confirm);
                draft.Item = sub;
                if (sub == (int)Item.Bell) { draft.Target = chooser; Commit(); break; }
                Pick(sub == (int)Item.Flask ? Aim.AllFoes : sub == (int)Item.Soup ? Aim.Party : Aim.Ally, Items.Name(sub));
                break;
            case Menu.Target:
                StepTarget();
                break;
            }
        }

#if T_AUTO
        /// A test's player: heals who needs it, uses every tech in turn, says how it went.
        static int autoTurn;
#if T_HUMAN
        static int autoWait;
#endif
        void Auto(Unit u)
        {
            autoTurn++;
            var o = new Order { By = u };
            Unit low = null;
            foreach (Unit p in party) if (p.H.Hp * 5 < p.H.MaxHp * 2 && (low == null || p.H.Hp < low.H.Hp)) low = p;
            if (low != null) {
                if (!low.Alive) { if (Party.Bag[3] > 0) { o.Item = 3; o.Target = low; } }
                else {
                    foreach (Tech k in Party.Known(u.H)) if (k.Anim == Anim.Heal && CanUse(u, k)) o.Tech = k;
                    if (o.Tech == null) { if (Party.Bag[1] > 0) o.Item = 1; else if (Party.Bag[0] > 0) o.Item = 0; }
                    if (o.Tech != null || o.Item >= 0) o.Target = low;
                }
            }
            if (o.Target == null) {
                o.Target = FirstAlive(foes);
                var l = new List<Tech>();
                foreach (Tech k in Party.Known(u.H)) if (k.Anim != Anim.Heal && (k.Magic || k.Anim == Anim.Shield || k.Anim == Anim.Ember || !o.Target.F.Info.Woven) && (k.Anim != Anim.Shield || wall == 0) && CanUse(u, k)) l.Add(k);
                if (l.Count > 0 && autoTurn % 4 != 0) {
                    o.Tech = l[autoTurn % l.Count];
                    o.With = PartnerOf(u, o.Tech);
                    if (o.Tech.Aim == Aim.Party) o.Target = u;
                }
            }
            u.Queued = true;
            if (o.With != null) o.With.Queued = true;
            Line(o);
        }
#endif

        void Back(Menu m) { Synth.Sfx(Music.cancel); menu = m; prompt = null; }

        void NextChooser()
        {
            int i = party.IndexOf(chooser);
            for (int k = 1; k < party.Count; k++) {
                Unit u = party[(i + k) % party.Count];
                if (u.Ready) { chooser = u; at = 0; Synth.Sfx(Music.cursor); return; }
            }
        }

        Unit PartnerOf(Unit u, Tech t)
        {
            if (t.Partner < 0) return null;
            int id = t.User == u.H.Id ? t.Partner : t.User;
            foreach (Unit o in party) if (o.H.Id == id) return o;
            return null;
        }

        bool CanUse(Unit u, Tech t)
        {
            if (u.H.Mp < t.Mp) return false;
            if (t.Partner < 0) return true;
            Unit o = PartnerOf(u, t);
            return o != null && o.Ready && o.H.Mp >= t.Mp;
        }

        // ---- targets
        Aim aimKind;

        void Pick(Aim kind, string what)
        {
            aims.Clear();
            aimKind = kind;
            bool friends = kind == Aim.Ally || kind == Aim.Party || kind == Aim.Self;
            foreach (Unit u in friends ? party : foes)
                if (u.Alive && !u.Safe || (draft.Item == (int)Item.Ash && friends)) aims.Add(u);
            if (aims.Count == 0) { menu = Menu.Command; return; }
            aim = kind == Aim.Ally ? aims.IndexOf(chooser) : 0;
            if (aim < 0) aim = 0;
            prompt = what;
            menu = Menu.Target;
        }

        void StepTarget()
        {
            for (int i = aims.Count - 1; i >= 0; i--)
                if (!aims[i].Alive && draft.Item != (int)Item.Ash) aims.RemoveAt(i);
            if (aims.Count == 0) { menu = Menu.Command; return; }
            if (aim >= aims.Count) aim = 0;
            int d = (Pad.Down || Pad.Right ? 1 : 0) - (Pad.Up || Pad.Left ? 1 : 0);
            if (d != 0 && aims.Count > 1 && aimKind != Aim.AllFoes && aimKind != Aim.Party) {
                aim = (aim + d + aims.Count) % aims.Count;
                Synth.Sfx(Music.cursor);
            }
            if (Pad.Back) { Back(draft.Tech != null ? Menu.Techs : draft.Item >= 0 ? Menu.Items : Menu.Command); return; }
            if (!Pad.Ok) return;
            if (draft.With != null && !draft.With.Ready) { Synth.Sfx(Music.buzz); return; }
            Synth.Sfx(Music.confirm);
            draft.Target = aims[aim];
            Commit();
        }

        void Commit()
        {
            chooser.Queued = true;
            if (draft.With != null) draft.With.Queued = true;
            Line(draft);
            CloseMenu();
        }

        /// Everyone a tech reaches when it is aimed at t: this is where standing matters.
        List<Unit> Reached(Unit by, Aim kind, Unit t)
        {
            var l = new List<Unit>();
            if (kind == Aim.Foe || kind == Aim.Ally || kind == Aim.Self) { if (t != null) l.Add(t); return l; }
            List<Unit> all = by.IsFoe == (kind == Aim.Party) ? foes : party;
            float dx = t.A.X - by.A.X, dy = t.A.Y - by.A.Y, len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.01f;
            foreach (Unit u in all) {
                if (!u.Alive || u.Safe) continue;
                float ux = u.A.X - t.A.X, uy = u.A.Y - t.A.Y;
                if (kind == Aim.Circle && ux * ux + uy * uy * 1.6f > 84 * 84) continue;
                if (kind == Aim.Line) {
                    float vx = u.A.X - by.A.X, vy = u.A.Y - by.A.Y;
                    float along = (vx * dx + vy * dy) / len, off = Math.Abs(vx * dy - vy * dx) / len;
                    if (u != t && (along < 0 || along > 340 || off > 34)) continue;
                }
                l.Add(u);
            }
            return l;
        }

        // ---- harm and help
        void Harm(Unit by, Unit t, float power, Element el, bool crit)
        {
            if (!t.Alive || t.Safe) return;
            Element weak = t.IsFoe ? t.F.Info.Weak : Element.None, resist = t.IsFoe ? t.F.Info.Resist : Element.None;
            if (el != Element.None && el == weak) power *= 1.5f;
            if (el != Element.None && el == resist) power *= 0.5f;
            if (!t.IsFoe && (t.Guard || wall > 0)) power *= 0.5f;
            if (crit) power *= 1.6f;
            if (!t.IsFoe) power *= Party.FoeForce(by.IsFoe && by.F.IsGuardian);
            int n = Math.Max(1, (int)power + Game.Roll(4));
            t.A.Flash = 18;
            t.A.Pose = Actor.Hurt;
            field.Float(n.ToString(), t.A.X, t.A.Y - t.Height, t.IsFoe ? (crit || el != Element.None && el == weak ? Gfx.GoldInk : Gfx.Ink) : Gfx.RedInk);
            Synth.Sfx(crit ? Music.crit : t.IsFoe ? Music.hit : Music.hurt);
            if (crit) field.Shake = 8;
            if (t.IsFoe) {
                t.F.Hp -= n;
                if (t.F.Hp <= 0) { t.F.Hp = 0; Fall(t); }
            } else {
                t.H.Hp -= n;
                if (t.H.Hp <= 0) { t.H.Hp = 0; t.Gauge = 0; t.Guard = false; t.A.Pose = Actor.Down; }
            }
        }

        void Fall(Unit t)
        {
            t.F.Dead = true;
            if (t.F.Kind == FoeKind.Shade) return;      // its end is a scene of its own
            t.F.Hidden = t.F.Kind != FoeKind.Bandit;    // Zahir only sits down
            field.Burst(Gfx.Smoke, 4, t.A.X, t.A.Y, 6).Scale = t.F.IsBig ? 2 : 1;
            Synth.Sfx(Music.poof);
            if (t.F.Kind != FoeKind.Goad) return;
            float gx = t.A.X;
            field.Map.Lights.RemoveAll(l => Math.Abs(l.X - gx) < 20);
            int n = Goads;
            Say(n > 1 ? Tr("A goad goes out. The Weeper is quieter.", "Se apaga un aguijón. La Que Llora se calma un poco.", "Un aiguillon s'éteint. La Pleureuse se calme un peu.") :
                n == 1 ? Tr("One goad left.", "Queda un solo aguijón.", "Il ne reste qu'un aiguillon.") : Tr("It's dark.", "Está oscuro.", "Il fait noir."));
        }

        void Mend(Unit t, int hp, int mp)
        {
            if (!t.Alive) return;
            t.H.Heal(hp, mp);
            field.Float((hp > 0 ? hp : mp).ToString(), t.A.X, t.A.Y - 50, hp > 0 ? Gfx.GreenInk : Gfx.BlueInk);
            field.Burst(Gfx.Heal, 4, t.A.X, t.A.Y, 8);
        }

        void Unpose(List<Unit> l)
        {
            foreach (Unit u in l) if (u.Alive) u.A.Pose = -1;
        }

        // a blow does little to what is woven: the threads close again
        static float Phys(Unit by, Unit t, int power) =>
            (power + (by.IsFoe ? by.F.Info.Atk : by.H.Attack * 1.25f) - t.Def * (by.IsFoe ? 1f : 0.6f)) * (t.IsFoe && t.F.Info.Woven ? 0.25f : 1);

        static bool Walks(Unit u, Role r) => !u.IsFoe && u.H.Id == 0 && Party.Class == r;
        static float Magic(Unit by, Unit t, int power) =>
            power + (by.IsFoe ? by.F.Info.Mag : by.H.Magic) - (t.IsFoe ? t.Def : t.H.Ward) * 0.4f;

        static int Swing(Unit u) => Actor.Attack + (u.IsFoe ? 0 : u.A.Dir);

        // ---- actions
        IEnumerator<int> Perform(Order o)
        {
            Unit by = o.By;
            by.Guard = false;
            if (o.Guard) {
                by.Guard = true;
                by.Gauge = 25;
                Synth.Sfx(Music.guard);
                field.Burst(Gfx.Shield, 1, by.A.X, by.A.Y, 24);
                yield return 16;
                yield break;
            }
            by.Gauge = 0;
            if (o.With != null) o.With.Gauge = 0;
            if (o.Item >= 0) {
                IEnumerator<int> it = UseItem(o);
                while (it.MoveNext()) yield return it.Current;
                yield break;
            }
            Unit t = o.Target;
            if (t == null || !t.Alive) t = FirstAlive(t != null && !t.IsFoe ? party : foes);
            if (t == null) yield break;
            IEnumerator<int> a;
            if (o.Special) a = FoeAct(by, t);
            else if (o.Tech == null) a = Cut(by, t);
            else {
                by.H.Mp -= o.Tech.Mp;
                if (o.With != null) o.With.H.Mp -= o.Tech.Mp;
                Say(o.Tech.Name);
                a = DoTech(o, t);
            }
            while (a.MoveNext()) yield return a.Current;
            Unpose(party); Unpose(foes);
            if (Walks(by, Role.Magician) && by.Alive) by.H.Mp = Math.Min(by.H.MaxMp, by.H.Mp + 2 + by.H.Level / 7);       // he gets his breath back
            by.A.WalkTo(by.HomeX, by.HomeY, 6);
            if (o.With != null) o.With.A.WalkTo(o.With.HomeX, o.With.HomeY, 6);
            while (by.A.Walking || (o.With != null && o.With.A.Walking)) yield return 0;
        }

        /// Runs up to someone; stops a sabre's length away.
        void RunUp(Unit by, Unit t)
        {
            float side = by.A.X < t.A.X ? -1 : 1;
            float gap = t.IsFoe && t.F.IsBoss || by.IsFoe && by.F.IsBoss ? 64 : t.IsFoe && t.F.IsBig || by.IsFoe && by.F.IsBig ? 44 : 32;
            by.A.WalkTo(t.A.X + side * gap, t.A.Y + 2, 7);
        }

        void SlashAt(Unit by, Unit t)
        {
            Fx f = field.Burst(Gfx.Slash, 3, t.A.X - (by.A.X < t.A.X ? 8 : -8), t.A.Y - t.Height / 2, 4);
            f.Turned = true;
            f.Scale = 1.2f;
            f.Angle = by.A.X < t.A.X ? 0 : 3.1416f;
        }

        bool toldWoven;
        IEnumerator<int> Cut(Unit by, Unit t)
        {
            if (Walks(by, Role.Magician)) {
                // a magician throws a spark from where he stands
                by.A.Dir = by.A.X < t.A.X ? Dir.Right : Dir.Left;
                by.A.Pose = Swing(by);
                Synth.Sfx(Music.bolt);
                for (int i = 1; i <= 6; i++) {
                    field.Burst(Gfx.Bolt, 2, by.A.X + (t.A.X - by.A.X) * i / 6, by.A.Y - 18 + (t.A.Y - by.A.Y) * i / 6, 2);
                    yield return 2;
                }
                field.Burst(Gfx.Spark, 4, t.A.X, t.A.Y, 4);
                Harm(by, t, Magic(by, t, 0), Element.Spark, Game.Roll(12) == 0);
                yield return 20;
                yield break;
            }
            RunUp(by, t);
            while (by.A.Walking) yield return 0;
            by.A.Dir = by.A.X < t.A.X ? Dir.Right : Dir.Left;
            by.A.Pose = Swing(by);
            Synth.Sfx(Music.slash);
            if (!by.IsFoe) SlashAt(by, t);
            yield return 8;
            Harm(by, t, Phys(by, t, 0), Element.None, Game.Roll(by.IsFoe ? 24 : Walks(by, Role.Fighter) ? 6 : 12) == 0);
            if (t.IsFoe && t.F.Info.Woven && t.Alive && !toldWoven) {
                toldWoven = true;
                Say(Tr("The threads close again. Try magic!", "Los hilos se vuelven a cerrar. ¡Prueba con magia!", "Les fils se referment. Essayez la magie !"));
                yield return 40;
            }
            yield return 20;
        }

        IEnumerator<int> UseItem(Order o)
        {
            Unit t = o.Target;
            if (Party.Bag[o.Item] <= 0) yield break;
            if (o.Item == (int)Item.Bell && hasBoss) {
                Say(Tr("There is no running from this!", "¡De esto no se huye!", "Impossible de fuir ce combat !"));
                Synth.Sfx(Music.buzz);
                yield return 30;
                yield break;
            }
            Party.Bag[o.Item]--;
            Say(Items.Name(o.Item));
            o.By.A.Pose = Actor.Cast;
            Synth.Sfx(Music.heal);
            yield return 16;
            switch ((Item)o.Item) {
            case Item.Potion: Mend(t, 60, 0); break;
            case Item.Honey: Mend(t, 200, 0); break;
            case Item.Leaf: Mend(t, 0, 25); break;
            case Item.Flask:
                Synth.Sfx(Music.fire);
                foreach (Unit u in foes) if (u.Alive) field.Burst(Gfx.Fire, 4, u.A.X, u.A.Y, 6).Scale = 1.5f;
                yield return 14;
                foreach (Unit u in foes) if (u.Alive && !u.Safe) Harm(o.By, u, 50 + o.By.H.Level * 4, Element.Fire, false);
                break;
            case Item.Soup:
                foreach (Unit u in party) if (u.Alive) Mend(u, 120, 0);
                break;
            case Item.Bell:
                foreach (Unit u in party) if (u.Alive) field.Burst(Gfx.Smoke, 4, u.A.X, u.A.Y, 6);
                Fled = true;
                break;
            case Item.Ash:
                if (t.H.Hp <= 0) { t.H.Hp = 1; t.A.Pose = -1; Mend(t, t.H.MaxHp / 2, 0); }
                break;
            }
            yield return 24;
            o.By.A.Pose = -1;
        }

        IEnumerator<int> DoTech(Order o, Unit t)
        {
            Tech k = o.Tech;
            Unit by = o.By, with = o.With;
            // a dual tech is led by the hero it is named for
            if (with != null && by.H.Id != k.User) { by = o.With; with = o.By; }
            by.A.Pose = Actor.Cast;
            if (with != null) with.A.Pose = Actor.Cast;
            field.Burst(Gfx.Heal, 2, by.A.X, by.A.Y, 8).Tint = k.El == Element.Fire ? 0xFF60A0FF : k.El == Element.Ice ? 0xFFFFC890 : Color.White;
            yield return 22;
            if (!t.Alive) { t = FirstAlive(t.IsFoe ? foes : party); if (t == null) yield break; }
            List<Unit> hit = Reached(by, k.Aim, t);

            switch (k.Anim) {
            case Anim.Slash: {
                // the wave runs from the sabre along the line
                by.A.Pose = Swing(by);
                Synth.Sfx(Music.crit);
                float dx = t.A.X - by.A.X, dy = t.A.Y - by.A.Y, len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.01f;
                for (int i = 1; i <= 8; i++) {
                    Fx f = field.Burst(Gfx.Slash, 3, by.A.X + dx / len * i * 38, by.A.Y - 18 + dy / len * i * 38, 5);
                    f.Turned = true; f.Scale = 1.5f; f.Angle = dx < 0 ? 3.1416f : 0; f.Tint = 0xFFA0F0FF;
                    foreach (Unit u in hit) {
                        float along = ((u.A.X - by.A.X) * dx + (u.A.Y - by.A.Y) * dy) / len;
                        if (along > i * 38 - 38 && along <= i * 38 || (i == 8 && along > 304)) Harm(by, u, Phys(by, u, k.Power), k.El, false);
                    }
                    yield return 3;
                }
                yield return 16;
                break;
            }
            case Anim.Spin: {
                by.A.WalkTo(t.A.X + (by.A.X < t.A.X ? -24 : 24), t.A.Y + 4, 8);
                while (by.A.Walking) yield return 0;
                for (int i = 0; i < 12; i++) {
                    by.A.Pose = Actor.Attack + spin[i & 3];
                    if (i % 4 == 0) Synth.Sfx(Music.slash);
                    Fx f = field.Burst(Gfx.Slash, 3, by.A.X + turnX[i & 3] * 34, by.A.Y - 20 + turnY[i & 3] * 24, 3);
                    f.Turned = true; f.Scale = 1.4f; f.Angle = (i & 3) * 1.5708f;
                    if (i == 6) foreach (Unit u in hit) Harm(by, u, Phys(by, u, k.Power), k.El, false);
                    yield return 3;
                }
                yield return 12;
                break;
            }
            case Anim.Leap: {
                float sx = by.A.X, sy = by.A.Y, gx = t.A.X + (sx < t.A.X ? -28 : 28), gy = t.A.Y + 3;
                by.A.Pose = Actor.Cheer;
                Synth.Sfx(Music.run);
                for (int i = 1; i <= 24; i++) {
                    float p = i / 24f;
                    by.A.X = sx + (gx - sx) * p; by.A.Y = sy + (gy - sy) * p;
                    by.A.Z = p * (1 - p) * 380;
                    if (i == 16) by.A.Pose = Swing(by);
                    yield return 0;
                }
                by.A.Z = 0;
                SlashAt(by, t);
                field.Shake = 12;
                Harm(by, t, Phys(by, t, k.Power), k.El, false);
                Synth.Sfx(Music.crit);
                yield return 26;
                break;
            }
            case Anim.Fire: case Anim.Ice:
                Synth.Sfx(k.Anim == Anim.Fire ? Music.fire : Music.ice);
                foreach (Unit u in hit)
                    for (int i = 0; i < 3; i++)
                        field.Burst(k.Anim == Anim.Fire ? Gfx.Fire : Gfx.Ice, 4, u.A.X + (i - 1) * 22, u.A.Y + (i == 1 ? 8 : 0), 5 + i);
                yield return 14;
                foreach (Unit u in hit) Harm(by, u, Magic(by, u, k.Power), k.El, false);
                yield return 24;
                break;
            case Anim.Spark:
                foreach (Unit u in hit) {
                    Synth.Sfx(Music.spark);
                    for (int i = 0; i < 4; i++) field.Burst(Gfx.Spark, 4, u.A.X, u.A.Y - i * 44, 4).Scale = 1.2f;
                    field.Shake = 5;
                    yield return 8;
                    Harm(by, u, Magic(by, u, k.Power), k.El, false);
                }
                yield return 22;
                break;
            case Anim.Heal:
                Synth.Sfx(Music.heal);
                foreach (Unit u in hit) Mend(u, (k.Power + by.H.Magic * 2) * (Walks(by, Role.Saint) ? 5 : 4) / 4, 0);
                yield return 34;
                break;
            case Anim.Shield:
                Synth.Sfx(Music.guard);
                wall = 1100;
                foreach (Unit u in hit) field.Burst(Gfx.Shield, 1, u.A.X, u.A.Y, 40).Scale = 1.2f;
                yield return 40;
                break;
            case Anim.Quake:
                by.A.WalkTo(t.A.X + (by.A.X < t.A.X ? -36 : 36), t.A.Y + 4, 6);
                while (by.A.Walking) yield return 0;
                by.A.Pose = Actor.Cheer;
                for (int i = 0; i < 16; i++) { by.A.Z = i < 8 ? i * 5 : (15 - i) * 5; yield return 0; }
                by.A.Z = 0;
                field.Shake = 26;
                Synth.Sfx(Music.roar);
                for (int i = 0; i < 6; i++) field.Burst(Gfx.Smoke, 4, by.A.X + (i - 2) * 30, by.A.Y + (i % 2) * 14, 5);
                foreach (Unit u in hit) Harm(by, u, Phys(by, u, k.Power), k.El, false);
                yield return 26;
                break;
            case Anim.Ember: {
                // Noor's fire flies to the sabre, and the sabre falls
                int trail = k.El == Element.Dark ? Gfx.Smoke : Gfx.Fire, ink = k.El == Element.Dark ? Night : Color.White;
                field.Burst(trail, 4, by.A.X, by.A.Y - 20, 6).Tint = ink;
                Synth.Sfx(k.El == Element.Dark ? Music.ice : Music.fire);
                yield return 22;
                RunUp(by, t);
                while (by.A.Walking) { if (Game.Frame % 3 == 0) field.Burst(trail, 4, by.A.X, by.A.Y, 3).Tint = ink; yield return 0; }
                by.A.Pose = Swing(by);
                SlashAt(by, t);
                Synth.Sfx(Music.crit);
                field.Shake = 14;
                for (int i = 0; i < 3; i++) { Fx f = field.Burst(trail, 4, t.A.X + (i - 1) * 26, t.A.Y + 4, 6 + i); f.Scale = 1.5f; f.Tint = ink; }
                yield return 6;
                Harm(by, t, Phys(by, t, k.Power) + with.H.Magic, k.El, false);
                yield return 34;
                break;
            }
            case Anim.Toss: {
                // Rafi kicks Tik, who flies down the line
                RunUp(by, with);
                while (by.A.Walking) yield return 0;
                by.A.Pose = Actor.Cheer;
                Synth.Sfx(Music.run);
                yield return 8;
                with.A.Pose = Actor.Down;
                float dx = t.A.X - with.A.X, dy = t.A.Y - with.A.Y, len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.01f;
                hit = Reached(with, Aim.Line, t);
                for (int i = 0; i < 28; i++) {
                    with.A.X += dx / len * 12; with.A.Y += dy / len * 12;
                    with.A.Z = 14;
                    if (i % 4 == 0) field.Burst(Gfx.Smoke, 4, with.A.X, with.A.Y, 3);
                    for (int j = hit.Count - 1; j >= 0; j--)
                        if (with.A.Distance(hit[j].A) < 26) {
                            Harm(by, hit[j], Phys(by, hit[j], k.Power) + with.H.Attack / 2, k.El, false);
                            field.Shake = 8;
                            hit.RemoveAt(j);
                        }
                    yield return 0;
                }
                foreach (Unit u in hit) Harm(by, u, Phys(by, u, k.Power) + with.H.Attack / 2, k.El, false);
                with.A.Z = 0;
                yield return 14;
                break;
            }
            case Anim.Dark:
                Synth.Sfx(Music.roar);
                for (int i = 0; i < 12; i++) {
                    Unit u = hit[i % hit.Count];
                    Fx f = field.Burst(Gfx.Smoke, 4, u.A.X + Game.Roll(70) - 35, u.A.Y + Game.Roll(30) - 10, 6);
                    f.Scale = 1.8f; f.Tint = Night;
                    yield return 2;
                }
                foreach (Unit u in hit) Harm(by, u, Magic(by, u, k.Power), k.El, false);
                yield return 24;
                break;
            case Anim.Drain: {
                Synth.Sfx(Music.ice);
                for (int i = 0; i <= 8; i++) {
                    field.Burst(Gfx.Ember, 2, t.A.X + (by.A.X - t.A.X) * i / 8, t.A.Y - 24 + (by.A.Y - t.A.Y) * i / 8, 4).Tint = 0xFFFFC0A0;
                    yield return 2;
                }
                int was = t.F.Hp;
                Harm(by, t, Magic(by, t, k.Power), k.El, false);
                Mend(by, Math.Max(1, (was - t.F.Hp) / 2), 8);
                yield return 26;
                break;
            }
            case Anim.Hush:
                Synth.Sfx(Music.ice);
                foreach (Unit u in foes) {
                    if (!u.Alive) continue;
                    if (!u.Queued) u.Gauge = 0;
                    Fx f = field.Burst(Gfx.Smoke, 4, u.A.X, u.A.Y - 10, 8);
                    f.Scale = 1.6f; f.Tint = Night;
                    u.A.Show(3);
                }
                yield return 36;
                break;
            case Anim.Steam:
                Synth.Sfx(Music.ice);
                for (int i = 0; i < 14; i++) {
                    Unit u = hit[i % hit.Count];
                    Fx f = field.Burst(i % 3 == 0 ? (k.El == Element.Light ? Gfx.Spark : Gfx.Fire) : Gfx.Smoke, 4, u.A.X + Game.Roll(60) - 30, u.A.Y + Game.Roll(30) - 12, 6);
                    f.Scale = 1.6f; f.DY = -1; if (k.El == Element.Light && i % 3 != 0) f.Tint = Night;
                    if (i == 5) Synth.Sfx(Music.fire);
                    yield return 3;
                }
                foreach (Unit u in hit) Harm(by, u, Magic(by, u, k.Power) + with.H.Attack / 2, k.El, false);
                yield return 26;
                break;
            }
        }
        const int Night = 0xFF603848;           // smoke of the Shade's
        static readonly int[] spin = { 0, 2, 1, 3 };
        static readonly int[] turnX = { 1, 0, -1, 0 }, turnY = { 0, 1, 0, -1 };

        // ---- the foes' side
        void Decide(Unit u)
        {
            Unit t = null;
            int n = 0;
            foreach (Unit p in party)           // anyone standing, each as likely
                if (p.Alive && Game.Roll(++n) == 0) t = p;
            if (t == null) return;
            u.Queued = true;
            u.Turns++;
            orders.Add(new Order { By = u, Target = t, Special = Special(u) });
        }

        /// Is this turn one for the foe's own way of fighting (FoeAct), not a plain blow?
        static bool Special(Unit u)
        {
            FoeInfo k = u.F.Info;
            if (k.Trick == Trick.None) return false;
            if (k.Calm) return true;
            if (u.F.IsBoss) return u.Turns % 2 == 0 || u.Charged;
            return u.Turns % k.Every == (k.Every == 2 ? 1 : k.Trick == Trick.Dance ? 2 : 0);
        }

        IEnumerator<int> FoeAct(Unit u, Unit t)
        {
            u.A.Pose = Actor.Attack;
            switch (u.F.Info.Trick) {
            case Trick.Fire:
                Say(u.F.Info.TrickName);
                yield return 18;
                Synth.Sfx(Music.fire);
                field.Burst(Gfx.Fire, 4, t.A.X, t.A.Y + 2, 6).Tint = 0xFFFFB070;
                yield return 10;
                Harm(u, t, Magic(u, t, 8), Element.Fire, false);
                yield return 24;
                break;
            case Trick.Venom:
                Say(u.F.Info.TrickName);
                yield return 14;
                Synth.Sfx(Music.bolt);
                field.Burst(Gfx.Smoke, 4, t.A.X, t.A.Y, 5).Tint = 0xFF60E090;
                Harm(u, t, Magic(u, t, 14), Element.None, false);
                t.Gauge *= 0.5f;
                yield return 24;
                break;
            case Trick.Dance:
                Say(u.F.Info.TrickName);
                for (int i = 0; i < 2; i++) {
                    t = FirstAlive(party);
                    if (t == null) break;
                    if (i == 1 && party[party.Count - 1].Alive) t = party[party.Count - 1];
                    IEnumerator<int> c = Cut(u, t);
                    while (c.MoveNext()) yield return c.Current;
                }
                break;
            case Trick.Curse:
                Say(u.F.Info.TrickName);
                yield return 20;
                Synth.Sfx(Music.ice);
                foreach (Unit p in party) {
                    if (!p.Alive) continue;
                    field.Burst(Gfx.Smoke, 4, p.A.X, p.A.Y, 6).Tint = 0xFFC060A0;
                    Harm(u, p, Magic(u, p, 4), Element.None, false);
                    p.Gauge *= 0.4f;
                }
                yield return 28;
                break;
            case Trick.Slam:
                Say(u.F.Info.TrickName);
                yield return 24;
                field.Shake = 30;
                Synth.Sfx(Music.roar);
                foreach (Unit p in party) if (p.Alive) Harm(u, p, Phys(u, p, -6), Element.None, false);
                yield return 30;
                break;
            case Trick.Bolt:
                Say(u.F.Info.TrickName);
                yield return 14;
                Synth.Sfx(Music.spark);
                for (int i = 0; i < 4; i++) field.Burst(Gfx.Spark, 4, t.A.X, t.A.Y - i * 44, 4);
                field.Shake = 5;
                Harm(u, t, Magic(u, t, 14), Element.Spark, false);
                yield return 24;
                break;
            case Trick.Guardian: {
                int look = u.F.Kind == FoeKind.Weeper ? 5 : u.F.Kind == FoeKind.LongVeil ? 4 : u.F.Kind == FoeKind.OldRoot ? 3 : u.F.Info.Row;   // 0 the Orrery, 1 the Serpent, 2 the Sun King, 3 the Old Root, 4 the Long Veil, 5 the Weeper
                bool worse = look == 5 ? Goads <= 2 : u.F.Hp * 2 < u.F.MaxHp;
                int fx = look == 0 ? Gfx.Spark : look == 1 || look == 5 ? Gfx.Ice : look == 2 ? Gfx.Fire : Gfx.Smoke;
                int ink = look == 3 ? 0xFF50C070 : look == 4 ? 0xFFFFD0C8 : Color.White;
                if (u.Charged) {
                    u.Charged = false;
                    Say(u.F.Info.TrickName + "!");
                    Synth.Sfx(Music.roar);
                    for (int i = 0; i < 18; i++) {
                        Fx f = field.Burst(fx, 4, CenterX + Game.Roll(380) - 190, CenterY + Game.Roll(140) - 50, 5);
                        f.Scale = 1.4f; f.Tint = ink;
                        field.Shake = 9;
                        yield return 2;
                    }
                    foreach (Unit p in party) if (p.Alive) Harm(u, p, Magic(u, p, 36), look == 1 || look == 5 ? Element.Ice : look >= 3 ? Element.None : Element.Fire, false);
                    yield return 30;
                } else if (worse && u.Turns % 4 == 0) {
                    u.Charged = true;
                    Say(look == 5 ? Tr("It takes a very long breath... Guard!", "Toma aire, mucho aire... ¡Defiende!", "Elle prend une très longue inspiration... En garde !") :
                        look == 0 ? Tr("The planets stand in line... Guard!", "Los planetas se alinean... ¡Defiende!", "Les planètes s'alignent... En garde !") :
                        look == 1 ? Tr("The water draws back... Guard!", "El agua se retira... ¡Defiende!", "L'eau se retire... En garde !") :
                        look == 4 ? Tr("Every thread pulls tight... Guard!", "Todos los hilos se tensan... ¡Defiende!", "Tous les fils se tendent... En garde !") :
                        look == 3 ? Tr("The whole wood breathes in... Guard!", "El bosque entero toma aire... ¡Defiende!", "Le bois entier inspire... En garde !") :
                                    Tr("The sun disc blazes... Guard!", "El disco solar arde... ¡Defiende!", "Le disque solaire flamboie... En garde !"));
                    Synth.Sfx(Music.light);
                    field.Burst(Gfx.Heal, 4, u.A.X, u.A.Y - 50, 12).Scale = 2;
                    yield return 60;
                } else if (u.Turns % 6 == 2) {
                    // a blow for everyone who stands near the one it looks at
                    Say(look == 5 ? Tr("Blind Fluke", "Coletazo a Ciegas", "Coup de Queue Aveugle") : look == 0 ? Tr("Great Wheel", "Gran Rueda", "Grande Roue") : look == 1 ? Tr("Coil", "Abrazo", "Étreinte") : look == 3 ? Tr("Grasping Root", "Raíz Tenaz", "Racine Avide") : look == 4 ? Tr("Fold", "Pliegue", "Repli") : Tr("Staff of Noon", "Báculo de Mediodía", "Bâton de Midi"));
                    yield return 18;
                    field.Shake = 16;
                    Synth.Sfx(Music.crit);
                    foreach (Unit p in Reached(u, Aim.Circle, t)) Harm(u, p, Phys(u, p, 8), Element.None, false);
                    yield return 28;
                } else {
                    Say(look == 5 ? Tr("Weeping", "Llanto", "Pleurs") : look == 0 ? Tr("Starlight", "Luz de Estrellas", "Lueur d'Étoiles") : look == 1 ? Tr("Mist", "Bruma", "Brume") : look == 3 ? Tr("Leaf Storm", "Vendaval de Hojas", "Tempête de Feuilles") : look == 4 ? Tr("Storm of Moths", "Tormenta de Polillas", "Nuée de Mites") : Tr("Scorch", "Abrasar", "Brûlure"));
                    yield return 14;
                    Synth.Sfx(look == 0 ? Music.spark : look == 1 || look == 5 ? Music.ice : look >= 3 ? Music.slash : Music.fire);
                    foreach (Unit p in party) {
                        if (!p.Alive) continue;
                        field.Burst(fx, 4, p.A.X, p.A.Y, 6).Tint = ink;
                        Harm(u, p, Magic(u, p, 8), Element.None, false);
                        if (look == 1) p.Gauge *= 0.6f;
                    }
                    yield return 28;
                }
                break;
            }
            case Trick.Shade:
                if (u.Charged) {
                    u.Charged = false;
                    Say(Tr("Night Without End", "Noche Sin Fin", "Nuit sans Fin"));
                    Synth.Sfx(Music.roar);
                    for (int i = 0; i < 20; i++) {
                        field.Burst(Gfx.Fire, 4, u.A.X + Game.Roll(360) - 180, u.A.Y + Game.Roll(120) - 40, 5).Tint = 0xFFFF6080;
                        field.Shake = 10;
                        yield return 2;
                    }
                    foreach (Unit p in party) if (p.Alive) Harm(u, p, Magic(u, p, 34), Element.None, false);
                    yield return 30;
                } else if (u.F.Hp * 2 < u.F.MaxHp && u.Turns % 4 == 0) {
                    u.Charged = true;
                    Say(Tr("The stolen ember flares... Guard!", "La brasa robada se aviva... ¡Defiende!", "La braise volée s'embrase... En garde !"));
                    Synth.Sfx(Music.light);
                    field.Burst(Gfx.Fire, 4, u.A.X, u.A.Y - 50, 12).Scale = 2;
                    yield return 60;
                } else if (u.Turns % 6 == 0) {
                    Say(Tr("Drink Light", "Beber Luz", "Boire la Lumière"));
                    Synth.Sfx(Music.ice);
                    foreach (Unit p in party) {
                        if (!p.Alive) continue;
                        int n = Math.Min(p.H.Mp, 6);
                        p.H.Mp -= n;
                        field.Float($"-{n} {Tr("MP", "PM", "PM")}", p.A.X, p.A.Y - 50, Gfx.BlueInk);
                        field.Burst(Gfx.Heal, 4, p.A.X, p.A.Y, 8).Tint = 0xFFFF8080;
                    }
                    u.F.Hp = Math.Min(u.F.MaxHp, u.F.Hp + 40);
                    field.Float("40", u.A.X, u.A.Y - u.Height, Gfx.GreenInk);
                    yield return 40;
                } else {
                    Say(Tr("Smoke Wave", "Ola de Humo", "Vague de Fumée"));
                    yield return 16;
                    Synth.Sfx(Music.roar);
                    foreach (Unit p in party) {
                        if (!p.Alive) continue;
                        field.Burst(Gfx.Smoke, 4, p.A.X, p.A.Y, 6).Tint = 0xFFC07090;
                        Harm(u, p, Magic(u, p, 6), Element.None, false);
                    }
                    yield return 30;
                }
                break;
            }
        }

        // ---- the end
        IEnumerator<int> Victory()
        {
            int xp = 0, gold = 0;
            bool boss = false;
            foreach (Unit u in foes) { xp += u.F.Info.Xp; gold += u.F.Info.Gold; if (u.F.Kind == FoeKind.Shade) boss = true; }
            if (boss) { Synth.StopMusic(); Over = true; yield break; }
            Synth.Play(Music.victory);
            foreach (Unit u in party) if (u.Alive) { u.A.Dance = true; u.A.Dir = Dir.Down; }
            Party.Gold += gold;
            string found = "";
            foreach (Unit u in foes) {
                int d = u.F.Info.Drop;
                if (d < 0 || Game.Roll(u.F.IsBig ? 1 : 6) != 0) continue;
                Party.Bag[d]++;
                found += "\n" + Tr("Found: ", "Encuentras: ", "Trouvé : ") + Items.Name(d) + ".";
            }
            yield return 40;
            string ups = "";
            bool any = false;
            foreach (Unit u in party) {
                if (!u.Alive) continue;
                if (u.H.Gain(xp) == 0) continue;
                any = true;
                ups += Fr ? $"\n{u.H.Name} passe au niveau {u.H.Level} !" : Es ? $"\n¡{u.H.Name} sube al nivel {u.H.Level}!" : $"\n{u.H.Name} is now level {u.H.Level}!";
                foreach (Tech k in Party.Techs)
                    if (k.User == u.H.Id && k.Level == u.H.Level && Party.Knows(u.H, k)) ups += Fr ? $" Nouvelle technique : {k.Name} !" : Es ? $" ¡Nueva técnica: {k.Name}!" : $" New tech: {k.Name}!";
            }
            if (any) Synth.Sfx(Music.levelup);
            Dialog.Tell((Fr ? $"Vous gagnez {xp} points d'expérience et {gold} roupies." : Es ? $"Ganas {xp} de experiencia y {gold} rupias." : $"Won {xp} experience and {gold} rupees.") + found + ups);
            while (Dialog.Open) yield return 0;
            foreach (Unit u in party) if (u.A.Dance) { u.A.Dance = false; u.A.Pose = -1; }
            Over = true;
        }

        IEnumerator<int> Defeat()
        {
            Synth.StopMusic();
            yield return 50;
            Lost = true;
            Over = true;
        }

        // ---- drawing
        const int AlsoInk = 0xFF5050FF, TurnInk = 0xFF90FF58;      // over the yellow of the arrow: red, green

#if T_KO
        /// Is everybody who has fallen lying down, and nobody else?
        public bool FallenLie() { foreach (Unit u in party) if ((u.A.Pose == Actor.Down) == u.Alive) return false; return true; }
#endif

        public void Draw(int cx, int cy)
        {
            // the arrows: yellow, whom one aims at, and can change; red, everybody else it reaches; green, whose turn it is
            bool self = false;
            if (menu == Menu.Target) {
                Unit aimed = aims[aim < aims.Count ? aim : 0];
                bool all = aimKind == Aim.AllFoes || aimKind == Aim.Party;      // nothing to choose: they are all red
                foreach (Unit u in Reached(chooser, aimKind, aimed)) {
                    if (u == chooser) self = true;
                    int x = (int)u.A.X - cx, y = (int)u.A.Y - cy - u.Height + 4 + (Game.Frame / 6 & 1) * 2;
                    if (u == aimed && !all) Gfx.Ui(Gfx.Arrow, x, y);
                    else Gfx.UiTinted(Gfx.Arrow, x, y, AlsoInk);
                }
            }
            if (wall > 0)
                foreach (Unit u in party)
                    if (u.Alive && (Game.Frame / 4 + (int)u.HomeY) % 12 == 0) Gfx.Ui(Gfx.Shield, (int)u.A.X - cx, (int)u.A.Y - cy);
            if (chooser != null && !self) Gfx.UiTinted(Gfx.Arrow, (int)chooser.A.X - cx, (int)chooser.A.Y - cy - chooser.Height + 4, TurnInk);
            foreach (Unit u in foes) {
                if (!u.Alive || u.Safe || (menu != Menu.Target && u.A.Flash == 0)) continue;
                int w = u.F.IsBoss ? 120 : 40;
                Gfx.Gauge((int)u.A.X - cx - w / 2, (int)u.A.Y - cy + 6, w, 4, (float)u.F.Hp / u.F.MaxHp, 0xFF58C878);
            }
            if (Dialog.Open) return;
            if (ending) { if (bannerTime > 0) DrawBanner(); return; }

            // the party
            int h = party.Count * 24 + 22, y = 352 - h;
            Gfx.Window(286, y, 346, h);
            for (int i = 0; i < party.Count; i++) {
                Unit u = party[i];
                int ty = y + 12 + i * 24;
                Gfx.Text(300, ty, u.H.Name, u == chooser ? Gfx.GoldInk : u.Alive ? Gfx.Ink : Gfx.Dim);
                Gfx.Text(352, ty, $"{u.H.Hp,4}/{u.H.MaxHp,3}", u.H.Hp * 4 < u.H.MaxHp ? Gfx.RedInk : Gfx.Ink);
                Gfx.Text(444, ty, $"{u.H.Mp,3}", Gfx.BlueInk);
                Gfx.Gauge(488, ty + 6, 126, 8, u.Gauge / 100, u.Queued ? 0xFF9090A0 : u.Gauge >= 100 ? 0xFF50D8FC : 0xFFD89860);
            }
            if (menu == Menu.Command) {
                Gfx.Window(12, 242, 150, 110);
                for (int i = 0; i < Commands; i++)
                    Gfx.Text(52, 254 + i * 23, Command(i), i == at ? Gfx.GoldInk : Gfx.Ink);
                Gfx.Ui(Gfx.Hand, 46, 264 + at * 23);
            } else if (menu == Menu.Techs) {
                int n = techs.Count, top = Math.Max(0, Math.Min(sub - 2, n - 5));
                Gfx.Window(12, 206, 268, 146);
                for (int i = top; i < n && i < top + 5; i++) {
                    Tech k = techs[i];
                    int c = !CanUse(chooser, k) ? Gfx.Dim : i == sub ? Gfx.GoldInk : k.Partner >= 0 ? Gfx.GreenInk : Gfx.Ink;
                    Gfx.Text(48, 218 + (i - top) * 25, k.Name, c);
                    Gfx.Text(232, 218 + (i - top) * 25, $"{k.Mp,2}", Gfx.BlueInk);
                }
                Gfx.Ui(Gfx.Hand, 42, 228 + (sub - top) * 25);
            } else if (menu == Menu.Items) {
                int y0 = 352 - Items.Count * 22 - 22;
                Gfx.Window(12, y0, 236, Items.Count * 22 + 22);
                for (int i = 0; i < Items.Count; i++) {
                    Gfx.Text(48, y0 + 10 + i * 22, Items.Name(i), Party.Bag[i] == 0 ? Gfx.Dim : i == sub ? Gfx.GoldInk : Gfx.Ink);
                    Gfx.Text(206, y0 + 10 + i * 22, $"{Party.Bag[i],2}", Gfx.Ink);
                }
                Gfx.Ui(Gfx.Hand, 42, y0 + 20 + sub * 22);
            }
            if (menu >= Menu.Techs && prompt != null) {
                string s = menu == Menu.Target && aims.Count > 0 && aimKind != Aim.AllFoes && aimKind != Aim.Party
                    ? $"{prompt}: {aims[aim < aims.Count ? aim : 0].Name}" : prompt;
                int w = s.Length * 10 + 40;
                if (w > 620) {
                    Gfx.Window(24, 6, 592, 60);
                    PauseMenu.Help(44, 14, 55, s);
                } else {
                    Gfx.Window(320 - w / 2, 6, w, 36);
                    Gfx.Centered(320, 14, s, Gfx.Ink);
                }
            } else if (bannerTime > 0) DrawBanner();
        }

        void DrawBanner()
        {
            int w = banner.Length * 10 + 40;
            Gfx.Window(320 - w / 2, 6, w, 36);
            Gfx.Centered(320, 14, banner, Gfx.GoldInk);
        }
    }
}
