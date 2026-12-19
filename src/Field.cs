// Field.cs -- the game's main scene: walking a map, the sabre and the rod against loners,
// talking, scripts; and, when a pack notices the party, the battle, fought right there.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// A short animation: cells of UiTex one after the other.
    public class Fx
    {
        public int Region, Cells, X, Y, Age, Pace = 4, Tint = Color.White;
        public float Scale = 1, Angle, DX, DY;
        public bool Turned;
    }

    /// A number or word that floats up from where it happened.
    public class Floater
    {
        public string Text;
        public int X, Y, Age, Ink;
    }

    public class Spark
    {
        public float X, Y, DX, DY;
        public int Life;
    }

    public class Field : Scene
    {
        public static Field Now;

        public Area Map;
        public Actor Player => Walkers[0];
        public List<Actor> Walkers = new List<Actor>();     // the party, the hero first
        public int CamX, CamY;
        public Battle Fight;

        readonly List<Fx> fxs = new List<Fx>();
        readonly List<Floater> floats = new List<Floater>();
        readonly List<Spark> sparks = new List<Spark>();
        readonly Actor[] order = new Actor[64];

        // the trail the others follow
        const int TrailLen = 64, Gap = 15;
        readonly float[] trailX = new float[TrailLen], trailY = new float[TrailLen];
        readonly int[] trailDir = new int[TrailLen];
        int trailAt;

        IEnumerator<int> script;
        int scriptWait;
        int swing, rod, safe;                   // frames left of a sabre cut, a rod cast, of no harm
        int banner;                             // frames the map's name shows
        string areaTitle;
        float hurtX, hurtY;
        public int Shake;
        int tintNow = Color.White;

        public Field(string area, int x, int y, int dir)
        {
            Now = this;
            Regroup(0, 0);
            Enter(area, x, y, dir);
        }

        /// Where a saved game goes on: beside the place it was kept.
        public static Field Wake(string area)
        {
            switch (area) {
            case "dunes": return new Field(area, 18, 16, Dir.Down);
            case "cistern": return new Field(area, 26, 7, Dir.Down);
            case "deep": return new Field(area, 21, 16, Dir.Down);
            default: return new Field("inn", 8, 6, Dir.Down);
            }
        }

        public bool Busy => script != null || Dialog.Open;

        // ---- maps
        /// The party changed: someone new walks from where they stood (x, y).
        public void Regroup(float x, float y)
        {
            foreach (Hero h in Party.Members)
                if (!Walkers.Exists(a => a.Row == h.Id)) Walkers.Add(new Actor { Row = h.Id, X = x, Y = y });
        }

        public void Enter(string area, int tx, int ty, int dir)
        {
            Map = Area.Make(area);
            Party.AreaName = area;
            fxs.Clear(); floats.Clear(); sparks.Clear();
            Fight = null;
            swing = rod = 0;
            foreach (Actor a in Walkers) {
                a.X = tx * 32 + 16; a.Y = ty * 32 + 28; a.Dir = dir; a.Pose = -1; a.Steps = 0; a.Walking = false;
            }
            FillTrail();
            if (Map.Title != areaTitle) { areaTitle = Map.Title; banner = 150; }
            tintNow = Map.Tint;
            PlayMusic();
            Aim(true);
#if T_FALL
            if (area == "inn") Debug.Stop($"{area} gold {Party.Gold} hp {Party.All[0].Hp}");
#endif
            IEnumerator<int> s = Map.Arrive();
            if (s != null) Run(s);
        }

        public void PlayMusic()
        {
            if (!Synth.IsPlaying(Map.Song)) Synth.Play(Map.Song);
        }

        public void FillTrail()
        {
            // from where each one stands to the one ahead, so that nobody jumps
            for (int k = 0; k < TrailLen; k++) {
                int i = Math.Min(k / Gap, Walkers.Count - 1);
                Actor a = Walkers[i], b = Walkers[Math.Min(i + 1, Walkers.Count - 1)];
                float p = k % Gap / (float)Gap;
                int t = (trailAt - k + TrailLen) % TrailLen;
                trailX[t] = a.X + (b.X - a.X) * p;
                trailY[t] = a.Y + (b.Y - a.Y) * p;
                trailDir[t] = b.Dir;
            }
        }

        void Aim(bool now)
        {
            int cx, cy;
            if (Fight != null) { cx = Fight.CenterX - 320; cy = Fight.CenterY - 150; }
            else { cx = (int)Player.X - 320; cy = (int)Player.Y - 190; }
            int mw = Map.W * 32 - 640, mh = Map.H * 32 - 360;
            cx = mw < 0 ? mw / 2 : Math.Clamp(cx, 0, mw);
            cy = mh < 0 ? mh / 2 : Math.Clamp(cy, 0, mh);
            if (now) { CamX = cx; CamY = cy; return; }
            int dx = cx - CamX, dy = cy - CamY;
            int top = Fight != null || script != null ? 6 : 12;
            CamX += Math.Clamp(Math.Abs(dx) < 4 ? dx : dx / 4, -top, top);
            CamY += Math.Clamp(Math.Abs(dy) < 4 ? dy : dy / 4, -top, top);
        }

        // ---- scripts
        public void Run(IEnumerator<int> s)
        {
            script = s;
            scriptWait = 0;
            Runs++;
        }
        public int Runs;                        // scripts begun so far (tests/play.sh counts them)

        void StepScript()
        {
            if (scriptWait > 0) { scriptWait--; return; }
            if (scriptWait == Wait.Talk && Dialog.Open) return;
            if (scriptWait == Wait.Walk && AnyWalking()) return;
            if (scriptWait == Wait.Fade && Game.Fading) return;
            IEnumerator<int> mine = script;
            try {
                if (mine.MoveNext()) scriptWait = mine.Current;
                else if (script == mine) script = null;
            } catch (SaveException e) {
                // the one thing a script may fail at that the player can mend
                script = null;
                Synth.Sfx(Music.buzz);
                Dialog.Tell(e.Message);
            }
        }

        bool AnyWalking()
        {
            foreach (Actor a in Walkers) if (a.Walking) return true;
            foreach (Npc n in Map.Npcs) if (n.Walking) return true;
            foreach (Foe f in Map.Foes) if (f.Walking) return true;
            return false;
        }

        // ---- effects
        public Fx Burst(int region, int cells, float x, float y, int pace)
        {
            var f = new Fx { Region = region, Cells = cells, X = (int)x, Y = (int)y, Pace = pace };
            fxs.Add(f);
            return f;
        }

        public void Float(string text, float x, float y, int ink)
        {
            floats.Add(new Floater { Text = text, X = (int)x, Y = (int)y, Ink = ink });
        }

        // ---- a frame
        public override void Update()
        {
            Game.PlayFrames++;
#if T_TALK
            if (Game.Frame == 240) Debug.Stop($"talks {Runs}, {(Busy ? "still talking" : "over")}");
#endif
            if (safe > 0) safe--;
            if (banner > 0) banner--;
            if (Shake > 0) Shake--;
            // the A that ends a talk is spent: it must not begin the talk again in the same frame
            bool busy = Busy;
            if (Dialog.Open) Dialog.Update();
            if (script != null) {
                foreach (Actor a in Walkers) a.StepWalk();
                foreach (Npc n in Map.Npcs) n.StepWalk();
                foreach (Foe f in Map.Foes) f.StepWalk();
                StepScript();
                if (script == null && Fight == null) FillTrail();
            }
            if (Fight != null) {
                Fight.Update();
                if (Fight != null && Fight.Over) EndFight();
            } else if (!busy) Roam();
            StepEffects();
            Aim(false);
        }

        void StepEffects()
        {
            for (int i = fxs.Count - 1; i >= 0; i--) {
                Fx f = fxs[i];
                f.X += (int)f.DX; f.Y += (int)f.DY;
                if (++f.Age >= f.Cells * f.Pace) fxs.RemoveAt(i);
            }
            for (int i = floats.Count - 1; i >= 0; i--)
                if (++floats[i].Age > 50) floats.RemoveAt(i);
        }

        // ---- roaming
        void Roam()
        {
            Actor p = Player;
            if (Gamepad.IsPressed(Button.Start)) { Synth.Sfx(Music.confirm); Game.Current = new PauseMenu(this); return; }
            foreach (Npc n in Map.Npcs) { n.StepWalk(); n.Idle(Map, p); }

            if (hurtX != 0 || hurtY != 0) {
                Slide(p, hurtX, hurtY);
                hurtX *= 0.8f; hurtY *= 0.8f;
                if (Math.Abs(hurtX) + Math.Abs(hurtY) < 0.6f) { hurtX = hurtY = 0; p.Pose = -1; }
            } else if (swing > 0) {
                if (--swing == 0) p.Pose = -1;
            } else if (rod > 0) {
                if (--rod == 8) p.Pose = -1;
            } else {
                if (Gamepad.IsPressed(Button.A)) { if (Act(p)) return; }
                else if (Gamepad.IsPressed(Button.X) && Map.Wild) CastRod(p);
                else Steer(p);
            }
            Follow();
            StepSparks();
            StepFoes(p);
            if (Fight == null) CheckWarps(p);
        }

        void Steer(Actor p)
        {
            float dx = 0, dy = 0;
            if (Gamepad.IsHeld(Button.Left)) dx = -1;
            if (Gamepad.IsHeld(Button.Right)) dx = 1;
            if (Gamepad.IsHeld(Button.Up)) dy = -1;
            if (Gamepad.IsHeld(Button.Down)) dy = 1;
            if (dx == 0 && dy == 0) { p.Steps = 0; return; }
            float v = Gamepad.IsHeld(Button.B) ? 3.6f : 2.4f;
            if (dx != 0 && dy != 0) v *= 0.75f;
            if (dy == 0 || (dx != 0 && p.Dir >= Dir.Left)) p.Dir = dx < 0 ? Dir.Left : Dir.Right;
            else p.Dir = dy < 0 ? Dir.Up : Dir.Down;
            float ox = p.X, oy = p.Y;
            Slide(p, dx * v, dy * v);
            // round the corners: pushing straight at an edge slips past it
            if (p.X == ox && p.Y == oy) {
                if (dx == 0) { if (Map.Free(p.X - 14, p.Y + dy * 4)) p.X -= 1.5f; else if (Map.Free(p.X + 14, p.Y + dy * 4)) p.X += 1.5f; }
                else if (dy == 0) { if (Map.Free(p.X + dx * 4, p.Y - 14)) p.Y -= 1.5f; else if (Map.Free(p.X + dx * 4, p.Y + 14)) p.Y += 1.5f; }
                if (!Map.Free(p.X, p.Y)) { p.X = ox; p.Y = oy; }
            }
            p.Steps += v > 3 ? 2 : 1;
            if (p.X != ox || p.Y != oy) {
                trailAt = (trailAt + 1) % TrailLen;
                trailX[trailAt] = p.X; trailY[trailAt] = p.Y; trailDir[trailAt] = p.Dir;
                if (v > 3) Follow();
            }
        }

        void Slide(Actor p, float dx, float dy)
        {
            if (Map.Free(p.X + dx, p.Y) && !Bumps(p.X + dx, p.Y)) p.X += dx;
            if (Map.Free(p.X, p.Y + dy) && !Bumps(p.X, p.Y + dy)) p.Y += dy;
        }

        bool Bumps(float x, float y)
        {
            foreach (Npc n in Map.Npcs) {
                float dx = Math.Abs(n.X - x), dy = Math.Abs(n.Y - y);
                if (dx < 20 && dy < 14 && dx + dy < Math.Abs(n.X - Player.X) + Math.Abs(n.Y - Player.Y)) return true;
            }
            return false;
        }

        void Follow()
        {
            for (int i = 1; i < Walkers.Count; i++) {
                Actor a = Walkers[i];
                int t = (trailAt - i * Gap + TrailLen * 2) % TrailLen;
                if (a.X != trailX[t] || a.Y != trailY[t]) a.Steps++;
                else a.Steps = 0;
                a.X = trailX[t]; a.Y = trailY[t]; a.Dir = trailDir[t];
            }
        }

        /// The A button: talk, open, or cut with the sabre. True when a script began.
        bool Act(Actor p)
        {
            float fx = p.X + Dir.DX[p.Dir] * 26, fy = p.Y - 4 + Dir.DY[p.Dir] * 24;
            foreach (Npc n in Map.Npcs) {
                // across a counter one can talk from a tile further
                if (Math.Abs(n.X - fx) < 24 && Math.Abs(n.Y - fy) < (p.Dir == Dir.Up ? 46 : 24)) {
                    int was = n.Dir;
                    n.Face(p);
                    n.Walking = false;
                    IEnumerator<int> s = Map.Talk(n);
                    if (s != null) { p.Steps = 0; Run(s); return true; }
                    n.Dir = was;
                }
            }
            int tx = (int)fx / 32, ty = (int)(fy - 4) / 32;
            foreach (Chest c in Map.Chests)
                if (c.X == tx && c.Y == ty && !Party.IsChest(c.Id)) { Run(Story.OpenChest(this, c)); return true; }
            if (tx >= 0 && ty >= 0 && tx < Map.W && ty < Map.H && Map.Deco[ty * Map.W + tx] == T.SAVE) {
                Run(Story.SaveLantern(this));
                return true;
            }
            if (!Map.Wild) return false;
            // a cut: everything in the half circle ahead
            swing = 14;
            p.Pose = Actor.Attack + (p.Dir == Dir.Down ? 0 : p.Dir == Dir.Up ? 1 : p.Dir);
            Synth.Sfx(Music.slash);
            var f = Burst(Gfx.Slash, 3, p.X + Dir.DX[p.Dir] * 22, p.Y - 18 + Dir.DY[p.Dir] * 20, 4);
            f.Turned = true;
            f.Angle = p.Dir == Dir.Right ? 0 : p.Dir == Dir.Down ? 1.5708f : p.Dir == Dir.Left ? 3.1416f : 4.7124f;
            f.Scale = 1.1f;
            foreach (Foe e in Map.Foes) {
                if (e.Dead || Math.Abs(e.X - fx) > 34 || Math.Abs(e.Y - fy) > 32) continue;
                if (e.Pack != 0) { StartFight(e.Pack, true); return true; }
                Strike(e, Party.All[0].Attack + 4, Dir.DX[p.Dir] * 6, Dir.DY[p.Dir] * 6);
            }
            return false;
        }

        void CastRod(Actor p)
        {
            rod = 26;
            p.Pose = Actor.Attack + (p.Dir == Dir.Down ? 0 : p.Dir == Dir.Up ? 1 : p.Dir);
            Synth.Sfx(Music.bolt);
            sparks.Add(new Spark { X = p.X + Dir.DX[p.Dir] * 18, Y = p.Y - 10 + Dir.DY[p.Dir] * 12,
                                   DX = Dir.DX[p.Dir] * 5.5f, DY = Dir.DY[p.Dir] * 5.5f, Life = 48 });
        }

        void StepSparks()
        {
            for (int i = sparks.Count - 1; i >= 0; i--) {
                Spark s = sparks[i];
                s.X += s.DX; s.Y += s.DY;
                bool gone = --s.Life <= 0;
                foreach (Foe e in Map.Foes) {
                    if (gone || e.Dead || Math.Abs(e.X - s.X) > (e.IsBig ? 34 : 20) || Math.Abs(e.Y - 12 - s.Y) > 24) continue;
                    gone = true;
                    if (e.Pack != 0) { StartFight(e.Pack, true); return; }
                    int power = Party.All[0].Magic;
                    Strike(e, e.Info.Weak == Element.Fire ? power * 2 : power, s.DX * 0.7f, s.DY * 0.7f);
                }
                foreach (Lamp l in Map.Lamps) {
                    if (gone || Math.Abs(l.X * 32 + 16 - s.X) > 20 || Math.Abs(l.Y * 32 + 12 - s.Y) > 24) continue;
                    gone = true;
                    if (l.Lit) continue;
                    Map.LightLamp(l);
                    Synth.Sfx(Music.light);
                    Burst(Gfx.Fire, 4, l.X * 32 + 16, l.Y * 32 + 20, 5);
                    bool all = true;
                    foreach (Lamp m in Map.Lamps) if (!m.Lit) all = false;
                    if (all) { IEnumerator<int> d = Map.LampsDone(); if (d != null) Run(d); }
                }
                if (!gone && Map.Blocked((int)s.X, (int)s.Y)) gone = !OverLow((int)s.X / 32, (int)s.Y / 32);
                if (gone) { Burst(Gfx.Spark, 2, s.X, s.Y + 14, 4); sparks.RemoveAt(i); }
            }
        }

        // a spark flies over water and low things
        bool OverLow(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Map.W || y >= Map.H) return false;
            int g = Map.Ground[y * Map.W + x];
            return Map.Deco[y * Map.W + x] < 0 && g >= T.WATER_A && g < T.DWATER_A + 16;
        }

        void Strike(Foe e, int power, float px, float py)
        {
            int n = Math.Max(1, power - e.Info.Def / 2 + Game.Roll(4));
            e.Hp -= n;
            e.Flash = 16; e.Stun = 16;
            e.PushX = px; e.PushY = py;
            Float(n.ToString(), e.X, e.Y - e.Height, Gfx.Ink);
            Synth.Sfx(Music.hit);
            if (e.Hp > 0) return;
            e.Dead = true;
            e.Hidden = true;
            Burst(Gfx.Smoke, 4, e.X, e.Y, 5);
            Synth.Sfx(Music.poof);
            Party.Gold += e.Info.Gold;
            Burst(Gfx.Coin, 2, e.X, e.Y - 20, 12).DY = -1;
            Float($"+{e.Info.Gold} {Tr("rupees", "rupias")}", e.X, e.Y - e.Height + 16, Gfx.GoldInk);
            foreach (Hero h in Party.Members) {
                if (!h.Alive) continue;
                if (h.Gain(e.Info.Xp) > 0) {
                    Synth.Sfx(Music.levelup);
                    Float($"{h.Name}: {Tr("level", "nivel")} {h.Level}!", Player.X, Player.Y - 60 - h.Id * 18, Gfx.GreenInk);
                }
            }
        }

        void StepFoes(Actor p)
        {
            foreach (Foe e in Map.Foes) {
                if (e.Dead) continue;
                float d = Math.Abs(e.X - p.X) + Math.Abs(e.Y - p.Y);
                if (d > 700) continue;
                e.Think(Map, p);
                if (e.Kind == FoeKind.Shade) {
                    if (e.Distance(p) < 190) { Run(Story.ShadeSpeaks(this, e)); return; }
                    continue;
                }
                if (e.Pack != 0) {
                    if (e.Distance(p) < 78) { StartFight(e.Pack, false); return; }
                    continue;
                }
                if (safe > 0 || Math.Abs(e.X - p.X) > 24 || Math.Abs(e.Y - p.Y) > 20) continue;
                Hero h = Party.All[0];
                int n = Math.Max(1, e.Info.Atk - h.Defense);
                h.Hp -= n;
                safe = 70;
                p.Flash = 70;
                p.Pose = Actor.Hurt;
                float q = e.Distance(p) + 0.1f;
                hurtX = (p.X - e.X) / q * 5; hurtY = (p.Y - e.Y) / q * 5;
                Synth.Sfx(Music.hurt);
                Float(n.ToString(), p.X, p.Y - 50, Gfx.RedInk);
                if (h.Hp > 0) continue;
                // a friend with a vial to spare catches him
                if (Party.Bag[(int)Item.Potion] > 0) {
                    Party.Bag[(int)Item.Potion]--;
                    h.Hp = Math.Min(60, h.MaxHp);
                    safe = p.Flash = 120;
                    Synth.Sfx(Music.heal);
                    Burst(Gfx.Heal, 4, p.X, p.Y, 8);
                    Float(Items.Name((int)Item.Potion) + "!", p.X, p.Y - 70, Gfx.GreenInk);
                    continue;
                }
                h.Hp = 0;
                Run(Story.Fallen(this));
                return;
            }
        }

        void CheckWarps(Actor p)
        {
            int x = (int)p.X / 32, y = (int)(p.Y - 5) / 32;
            foreach (Warp w in Map.Warps) {
                if (x < w.X || y < w.Y || x >= w.X + w.W || y >= w.Y + w.H) continue;
                if (w.Locked && !Party.Is(w.Needs)) {
                    p.Y += p.Dir == Dir.Up ? 6 : p.Dir == Dir.Down ? -6 : 0;
                    p.X += p.Dir == Dir.Left ? 6 : p.Dir == Dir.Right ? -6 : 0;
                    Synth.Sfx(Music.buzz);
                    Dialog.Tell(w.LockedText);
                    return;
                }
                Synth.Sfx(Music.door);
                Warp to = w;
                Game.Blink(() => Enter(to.To, to.ToX, to.ToY, to.Dir));
                return;
            }
        }

        // ---- battle
        public void StartFight(int pack, bool first)
        {
            var foes = new List<Foe>();
            foreach (Foe f in Map.Foes)
                if (f.Pack == pack && !f.Dead) foes.Add(f);
            if (foes.Count == 0) return;
            sparks.Clear();
            swing = rod = 0;
            hurtX = hurtY = 0;
            foreach (Actor a in Walkers) { a.Pose = -1; a.Flash = 0; }
            Fight = new Battle(this, foes, pack, first);
        }

        void EndFight()
        {
            Battle b = Fight;
            Fight = null;
            if (b.Lost) { Run(Story.Fallen(this)); return; }
            foreach (Actor a in Walkers) { a.Pose = -1; a.Steps = 0; }
            Map.Foes.RemoveAll(f => f.Dead);
            foreach (Hero h in Party.Members) if (h.Hp <= 0) h.Hp = h.MaxHp / 3;
            safe = 60;
            FillTrail();
            IEnumerator<int> s = Map.PackDone(b.Pack);
            if (s != null) Run(s);
            else PlayMusic();
        }

        // ---- drawing
        static int Mix(int a, int b)
        {
            int r = a & 255, g = a >> 8 & 255, l = a >> 16 & 255;
            r = r * (b & 255) / 255; g = g * (b >> 8 & 255) / 255; l = l * (b >> 16 & 255) / 255;
            return Color.RGB(r, g, l);
        }

        public override void Draw()
        {
            int cx = CamX, cy = CamY;
            if (Shake > 0) { cx += Game.Roll(7) - 3; cy += Game.Roll(7) - 3; }
            Video.ClearScreen(0xFF1C0A0E);
            int tint = Fight != null ? Mix(Map.Tint, 0xFFD8C8C8) : Map.Tint;
            Video.SetMultiplyColor(tint);
            Video.SelectTexture(TilesTex);
            Video.DrawTiles(Map.Ground, Map.W, cx, cy, 32, 32);
            Video.DrawTiles(Map.Deco, Map.W, cx, cy, 32, 32);
            Video.SetMultiplyColor(Color.White);

            // everyone, the farthest first
            int n = 0;
            foreach (Npc a in Map.Npcs) n = Sort(a, n);
            foreach (Foe f in Map.Foes) if (!f.Hidden) n = Sort(f, n);
            for (int i = Walkers.Count - 1; i >= 0; i--) n = Sort(Walkers[i], n);
            for (int i = 0; i < n; i++) order[i].Draw(cx, cy);

            Video.SetMultiplyColor(tint);
            Video.SelectTexture(TilesTex);
            Video.DrawTiles(Map.Over, Map.W, cx, cy, 32, 32);
            Video.SetMultiplyColor(Color.White);

            if (Map.Dark)
                foreach (Light l in Map.Lights) {
                    int x = l.X - cx, y = l.Y - cy;
                    if (x < -150 || y < -150 || x > 790 || y > 510) continue;
                    Gfx.Glow(x, y, l.Size + ((Game.Frame + l.X) / 6 % 3) * 0.04f, l.Color);
                }

            foreach (Spark s in sparks) {
                Gfx.Glow((int)s.X - cx, (int)s.Y - cy, 0.6f, 0xFF306090);
                Gfx.Ui(Gfx.Bolt + (Game.Frame / 4 & 1), (int)s.X - cx, (int)s.Y - cy);
            }
            foreach (Fx f in fxs) {
                int cell = f.Region + f.Age / f.Pace;
                Video.SetMultiplyColor(f.Tint);
                if (f.Turned) Gfx.UiTurned(cell, f.X - cx, f.Y - cy, f.Angle, f.Scale);
                else if (f.Scale != 1) Gfx.UiZoom(cell, f.X - cx, f.Y - cy, f.Scale, f.Scale);
                else Gfx.Ui(cell, f.X - cx, f.Y - cy);
                Video.SetMultiplyColor(Color.White);
            }
            foreach (Floater f in floats)
                Gfx.Centered(f.X - cx, f.Y - cy - Math.Min(f.Age, 18), f.Text, f.Ink);

            if (Fight != null) Fight.Draw(cx, cy);
            else if (!Dialog.Open && script == null) Status();
            if (banner > 0 && Fight == null && !Dialog.Open) {
                int w = areaTitle.Length * 10 + 48, slide = banner > 130 ? (banner - 130) * 4 : banner < 20 ? (20 - banner) * 4 : 0;
                Gfx.Window(320 - w / 2, 14 - slide, w, 40);
                Gfx.Centered(320, 24 - slide, areaTitle, Gfx.GoldInk);
            }
            if (Dialog.Open) Dialog.Draw();
        }

        void Status()
        {
            if (!Map.Wild) return;
            Hero h = Party.All[0];
            Gfx.Ui(Gfx.Heart, 12, 10);
            Gfx.Gauge(34, 13, 120, 8, (float)h.Hp / h.MaxHp, h.Hp * 4 < h.MaxHp ? 0xFF4848E8 : 0xFF58C878);
            Gfx.Ui(Gfx.Coin, 20, 38);
            Gfx.Text(34, 28, Party.Gold.ToString(), Gfx.GoldInk);
            Gfx.Ui(Gfx.Icon + Items.Icon[0], 100, 30);
            Gfx.Text(120, 28, Party.Bag[0].ToString());
        }

        int Sort(Actor a, int n)
        {
            if (n >= order.Length) return n;
            int i = n;
            while (i > 0 && order[i - 1].Y > a.Y) { order[i] = order[i - 1]; i--; }
            order[i] = a;
            return n + 1;
        }
    }
}
