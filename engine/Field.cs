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
        public int X, Y, Age, Ink, Slow = 1;    // Slow: how many times longer it stays
    }

    public class Spark
    {
        public float X, Y, DX, DY;
        public int Life;
    }

    public partial class Field : Scene
    {
        public static Field Now;

        public Area Map;
        public Actor Player => Walkers[0];
        public List<Actor> Walkers = new List<Actor>();     // the party, the hero first
        public int CamX, CamY;
        public int LookUp;                      // a scene's: how far above the party the camera looks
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
        bool stay;                              // a battle ended on a way out: it waits until the player has stepped off
        int swing, rod, safe;                   // frames left of a sabre cut, a rod cast, of no harm
        int banner;                             // frames the map's name shows
        string areaTitle;
        float hurtX, hurtY;
        public int Shake;
        public bool Rain;                       // a scene's: it rains
        public int White;                       // a scene's: how far the ground is lost in white (0 to 255)
        public bool OneSong;                    // a scene's: the song goes on through every map it shows
        public Interlude Curtain;               // a scene's: a picture and a text in front of everything
        public int Held = -1;                   // a tool the hero holds up: its picture
        public float StoodX, StoodY;            // where one who only stops was beaten (FoeInfo.Stays)
        int tintNow = Color.White;

        public Field(string area, int x, int y, int dir)
        {
            Now = this;
            Regroup(0, 0);
            Enter(area, x, y, dir);
        }

        /// Where the party goes on: on the very spot where it last rested (Checkpoint.cs).
        public static Field Wake(string area, int spot)
        {
            OldSpot(ref area, ref spot);
            int at = Checkpoint.Resolve(area, spot);
            return at < 0 ? new Field(Party.Home, HomeX, HomeY, Dir.Down) : Checkpoint.Quiet(new Field(area, at % 1024, at / 1024, Dir.Down));
        }

        public bool Busy => script != null || Dialog.Open;

        // ---- maps
        /// The party changed: someone new walks from where they stood (x, y), someone who stays behind
        /// leaves the line, and the walkers keep the order of Party.Members (a battle pairs them up).
        public void Regroup(float x, float y)
        {
            var line = new List<Actor>();
            foreach (Hero h in Party.Members) {
                Actor a = null;
                foreach (Actor w in Walkers) if (w.Row == h.Row) a = w;
                line.Add(a ?? new Actor { Row = h.Row, X = x, Y = y });
            }
            Walkers.Clear();
            foreach (Actor a in line) Walkers.Add(a);
        }

        public void Enter(string area, int tx, int ty, int dir)
        {
            Map = Area.Make(area);
            Party.AreaName = area;
            fxs.Clear(); floats.Clear(); sparks.Clear();
            Fight = null;
            swing = rod = slide = pushTime = 0;
            pushed = null;
            platesDone = false;
            LookUp = 0;
            hurtX = hurtY = 0;
            stay = false;
            safe = 60;                          // a breath at the door before anybody attacks
            Afloat = Map.IsWater(tx * 32 + 16, ty * 32 + 28);
            foreach (Actor a in Walkers) {
                a.X = tx * 32 + 16; a.Y = ty * 32 + 28; a.Dir = dir; a.Pose = -1; a.Steps = 0; a.Walking = false;
            }
            FillTrail();
            if (Map.Title != areaTitle) { areaTitle = Map.Title; banner = 150; }
            tintNow = Map.Tint;
            Atlas.Look(area, tx, ty);
            Floors.Look(Map, tx, ty);
            PlayMusic();
            Aim(true);
#if T_FALL
            if (area == Party.Home) Debug.Stop($"{area} gold {Party.Gold} hp {Party.All[0].Hp}");
#endif
#if T_SAVES
            // the test player keeps its story at every door: does it ever fail? (tests/play.sh, bot_saves)
            try { Party.Save(Party.Home, saves % Slots.Count); saves++; }
            catch (SaveException e) { Debug.Stop($"save {saves + 1} failed in {area}: {e.Message}"); }
#endif
            IEnumerator<int> s = Map.Arrive();
            if (s != null) Run(s);
        }

#if T_SAVES
        public static int saves;
#endif
        public void PlayMusic()
        {
            if (!OneSong && !Synth.IsPlaying(Map.Song)) Synth.Play(Map.Song);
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

#if T_PLACES
        public void Behold(Battle b) { Fight = b; Aim(true); }
#endif
        void Aim(bool now)
        {
            int cx, cy;
            if (Fight != null) { cx = Fight.CamX; cy = Fight.CamY; }
            else {
                cx = (int)Player.X - 320; cy = (int)Player.Y - 190 - LookUp;
                int mw = Map.W * 32 - 640, mh = Map.H * 32 - 360;
                cx = mw < 0 ? mw / 2 : Math.Clamp(cx, 0, mw);
                cy = mh < 0 ? mh / 2 : Math.Clamp(cy, 0, mh);
            }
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

        public Floater Float(string text, float x, float y, int ink)
        {
            var f = new Floater { Text = text, X = (int)x, Y = (int)y, Ink = ink };
            floats.Add(f);
            return f;
        }

        // ---- a frame
        public override bool Played => true;
        public override void Update()
        {
#if T_TALK
            if (Game.Frame == 240) Debug.Stop($"talks {Runs}, {(Busy ? "still talking" : "over")}");
#endif
#if T_BOSS_ROD
            if (Fight != null || Busy) Debug.Stop("the rod woke the Shade from the corridor");
            if (Game.Frame == 100) Debug.Stop("the rod did not wake the Shade");
#endif
            if (safe > 0) safe--;
            // the map's name waits until nothing hides it
            if (banner > 0 && !Busy && !Game.Fading && Fight == null) banner--;
            if (Shake > 0) Shake--;
            // the A that ends a talk is spent: it must not begin the talk again in the same frame
            bool busy = Busy;
            if (Dialog.Open) Dialog.Update();
            if (Curtain != null) Curtain.Update();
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
                if (++floats[i].Age > 50 * floats[i].Slow) floats.RemoveAt(i);
        }

        // ---- roaming
        void Roam()
        {
            Actor p = Player;
            if (In.IsPressed(Button.Start)) { Synth.Sfx(Music.confirm); Game.Current = new PauseMenu(this); return; }
            if (In.IsPressed(Button.Y)) { Synth.Sfx(Music.confirm); Game.Current = new PauseMenu(this, PauseMenu.MapPage); return; }
            if (Game.Frame % 16 == 0) Atlas.Look(Map.Name, (int)p.X / 32, (int)(p.Y - 4) / 32);
            Floors.Watch(Map, (int)p.X / 32, (int)(p.Y - 4) / 32);
            foreach (Npc n in Map.Npcs) { n.StepWalk(); n.Idle(Map, p); }

            if (hurtX != 0 || hurtY != 0) {
                Slide(p, hurtX, hurtY);
                hurtX *= 0.8f; hurtY *= 0.8f;
                if (Math.Abs(hurtX) + Math.Abs(hurtY) < 0.6f) { hurtX = hurtY = 0; p.Pose = -1; }
            } else if (slide > 0) {
                StepSlide(p);
            } else if (swing > 0) {
                if (--swing == 0) p.Pose = -1;
            } else if (rod > 0) {
                if (--rod == 8) p.Pose = -1;
            } else {
                if (In.IsPressed(Button.A)) { if (Act(p)) return; }
                else if (In.IsPressed(Button.X) && Map.Wild && !Afloat) CastRod(p);
                else Steer(p);
            }
            Follow();
            bool wet = Map.IsWater(p.X, p.Y);
            if (wet != Afloat) {
                Afloat = wet;
                Synth.Sfx(Music.splash);
                IEnumerator<int> first = wet ? FirstSwim() : null;
                if (first != null) { Run(first); return; }
            }
            StepSparks();
            if (script != null) return;
            StepFoes(p);
            if (Fight != null || script != null) return;
            CheckWarps(p);
            if (Busy || Game.Fading) return;
            if (slide == 0) CheckPlates();
            if (script == null) { IEnumerator<int> s = Map.Step(this); if (s != null) { p.Steps = 0; Run(s); } }
        }

        void Steer(Actor p)
        {
            float dx = 0, dy = 0;
            if (In.IsHeld(Button.Left)) dx = -1;
            if (In.IsHeld(Button.Right)) dx = 1;
            if (In.IsHeld(Button.Up)) dy = -1;
            if (In.IsHeld(Button.Down)) dy = 1;
            if (dx == 0 && dy == 0) { p.Steps = 0; return; }
            float v = In.IsHeld(Button.B) ? 3.6f : 2.4f;
            if (dx != 0 && dy != 0) v *= 0.75f;
            if (dy == 0 || (dx != 0 && p.Dir >= Dir.Left)) p.Dir = dx < 0 ? Dir.Left : Dir.Right;
            else p.Dir = dy < 0 ? Dir.Up : Dir.Down;
            float ox = p.X, oy = p.Y;
            Slide(p, dx * v, dy * v);
            // round the corners: pushing straight at an edge slips past it, and into a door from further
            if (p.X == ox && p.Y == oy) {
                if (dx == 0) {
                    float to = DoorAhead(p, dy);
                    if (to == 0) to = SideStep(p, 0, dy);
                    p.X += Math.Clamp(to, -2.4f, 2.4f);
                }
                else if (dy == 0) p.Y += Math.Clamp(SideStep(p, dx, 0), -2.4f, 2.4f);
                if (!Can(p.X, p.Y) || Bumps(p.X, p.Y)) { p.X = ox; p.Y = oy; }
            }
            p.Steps += v > 3 ? 2 : 1;
            if (p.X != ox || p.Y != oy) {
                LeaveTrail(p);
                pushTime = 0;
            }
            else if (!Afloat) Push(p, dx, dy);
        }

        /// How far to the side the way goes on, up to 16 pixels; 0 when it does not.
        float SideStep(Actor p, float dx, float dy)
        {
            for (int s = 2; s <= 16; s += 2) {
                if (Can(p.X - dy * s + dx * 4, p.Y - dx * s + dy * 4)) return -(dx + dy) * s;
                if (Can(p.X + dy * s + dx * 4, p.Y + dx * s + dy * 4)) return (dx + dy) * s;
            }
            return 0;
        }

        /// How far to the side the middle of a door is, when one is just ahead.
        float DoorAhead(Actor p, float dy)
        {
            int row = (int)(p.Y + (dy < 0 ? -18 : 12)) / 32;
            foreach (Warp w in Map.Warps) {
                float d = w.X * 32 + 16 - p.X;
                if (w.W == 1 && w.Y == row && Math.Abs(d) < 38) return d;
            }
            return 0;
        }

        void Slide(Actor p, float dx, float dy)
        {
            if (Can(p.X + dx, p.Y) && !Bumps(p.X + dx, p.Y)) p.X += dx;
            if (Can(p.X, p.Y + dy) && !Bumps(p.X, p.Y + dy)) p.Y += dy;
        }

#if T_BOT
        public string Debugging() => $"{swing} {rod} {slide} {hurtX} {hurtY} {pushTime} {Player.Walking} {Player.Pose}";
#endif
        bool Can(float x, float y) => Party.Is(Flag.Keel) ? Map.FreeAfloat(x, y) : Map.Free(x, y);

        /// On the water the party sits on Tik's back.
        public bool Afloat;

        // ---- stones to push
        Prop pushed;
        int pushTime, slide, slideDir;

        void Push(Actor p, float dx, float dy)
        {
            int d = dx < 0 ? Dir.Left : dx > 0 ? Dir.Right : dy < 0 ? Dir.Up : Dir.Down;
            int x = (int)(p.X + Dir.DX[d] * 16) / 32, y = (int)(p.Y - 4 + Dir.DY[d] * 14) / 32;
            Prop b = Map.PropAt(x, y);
            // a plate under the stone may answer first
            foreach (Prop o in Map.Props) if (o.Kind == PropKind.Block && o.X == x && o.Y == y) b = o;
            if (b == null || b.Kind != PropKind.Block || (dx != 0 && dy != 0)) { pushTime = 0; return; }
            if (b != pushed) { pushed = b; pushTime = 0; }
            if (++pushTime < 12) return;
            pushTime = 0;
            int to = (y + Dir.DY[d]) * Map.W + x + Dir.DX[d];
            if (Map.Solid[to] || Map.Deco[to] >= 0 && Map.Deco[to] != T.PLATE && Map.Deco[to] != T.PLATED) { Synth.Sfx(Music.buzz); pushTime = -30; return; }
            Map.Deco[y * Map.W + x] = b.Under;
            Map.Solid[to] = true;
            slide = 16; slideDir = d;
            Synth.Sfx(Music.push);
        }

        void StepSlide(Actor p)
        {
            slide--;
            p.Steps++;
            p.X += Dir.DX[slideDir] * 2 * (slide < 14 ? 1 : 0);
            p.Y += Dir.DY[slideDir] * 2 * (slide < 14 ? 1 : 0);
            LeaveTrail(p);
            if (slide > 0) return;
            int from = pushed.Y * Map.W + pushed.X;
            pushed.X += Dir.DX[slideDir]; pushed.Y += Dir.DY[slideDir];
            int at = pushed.Y * Map.W + pushed.X;
            Map.Solid[from] = false;
            pushed.Under = Map.Deco[at] == T.PLATED ? T.PLATE : Map.Deco[at];
            Map.Deco[at] = T.BLOCK;
            CheckPlates();
        }

        bool platesDone;
        void CheckPlates()
        {
            // only stones open a gate for good; a foot on the plate holds it up as long as it stays there
            bool down = Map.PlatesDown(-1, -1);
            bool held = Map.PlatesDown((int)Player.X / 32, (int)(Player.Y - 4) / 32) && !down;
            if (!down) Map.HoldGates(this, held);
            if (down && !platesDone) {
                IEnumerator<int> s = Map.PlatesDone();
                if (s != null) Run(s);
            }
            platesDone = down;
        }

        void LeaveTrail(Actor p)
        {
            trailAt = (trailAt + 1) % TrailLen;
            trailX[trailAt] = p.X; trailY[trailAt] = p.Y; trailDir[trailAt] = p.Dir;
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
                float far = Math.Abs(a.X - trailX[t]) + Math.Abs(a.Y - trailY[t]);
                if (far > 0) a.Steps += far > 3 ? 2 : 1;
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
            Prop what = Map.PropAt(tx, ty);
            if (what != null) {
                IEnumerator<int> s = Quest.Touch(this, what);
                if (s != null) { p.Steps = 0; Run(s); return true; }
            }
            foreach (Lamp l in Map.Lamps)
                if (l.Shadow && l.Lit && l.X == tx && l.Y == ty) { p.Steps = 0; Run(PutOut(l)); return true; }
            if (Afloat) return false;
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
                if (e.Pack != 0) {
                    if (CutPack(e.Pack)) return true;
                    continue;
                }
                Strike(e, (Party.All[0].Attack + 4) / (e.Info.Woven ? 3 : 1), Dir.DX[p.Dir] * 6, Dir.DY[p.Dir] * 6);
            }
            return false;
        }

        bool CutPack(int pack)
        {
            foreach (Foe foe in Map.Foes) {
                if (foe.Pack != pack || foe.Dead || !foe.IsGuardian || foe.Info.Still) continue;
                if (!StartBossDialogue(foe)) break;
                swing = 0;
                Player.Pose = -1;
                return true;
            }
            return StartFight(pack, true);
        }

        int shots;                              // since the rod last took a point of MP

        void CastRod(Actor p)
        {
            // a point of the leader's MP every 100 shots on Easy, every 10 on Normal, every shot on Hard
            int every = Party.Mode == Difficulty.Easy ? 100 : Party.Mode == Difficulty.Normal ? 10 : 1;
            Hero lead = Party.All[0];
            if (Map.NoLight) {
                rod = 26;
                p.Pose = Actor.Attack + (p.Dir == Dir.Down ? 0 : p.Dir == Dir.Up ? 1 : p.Dir);
                Synth.Sfx(Music.fail);
                Burst(Gfx.Smoke, 4, p.X + Dir.DX[p.Dir] * 18, p.Y - 4 + Dir.DY[p.Dir] * 12, 4);
                Float(Tr("No light down here", "Aquí no hay luz", "Pas de lumière ici"), p.X, p.Y - 56, Gfx.Dim);
                return;
            }
            if (shots + 1 >= every && lead.Mp < 1) { Synth.Sfx(Music.buzz); rod = 12; return; }
            if (++shots >= every) { shots = 0; lead.Mp--; }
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
                    if (e.Pack != 0) {
                        if (StartFight(e.Pack, true, fromRod: true)) return;
                        Burst(Gfx.Smoke, 4, s.X, s.Y, 4);           // it goes out, and nobody has minded
                        break;
                    }
                    int power = Party.All[0].Magic;
                    Strike(e, e.Info.Weak == Element.Fire ? power * 2 : power, s.DX * 0.7f, s.DY * 0.7f);
                }
                Prop bush = gone ? null : Map.PropAt((int)s.X / 32, (int)s.Y / 32);
                if (bush != null && bush.Kind == PropKind.Thorn) {
                    gone = true;
                    if (Party.Is(Flag.Lens)) {
                        Map.Remove(bush);
                        Synth.Sfx(Music.burn);
                        for (int k = 0; k < 3; k++) Burst(Gfx.Fire, 4, bush.X * 32 + 6 + k * 10, bush.Y * 32 + 28, 5 + k);
                    } else Float(Tr("Too damp to catch", "No prende", "Trop humide"), s.X, s.Y - 20, Gfx.Ink);
                }
                foreach (Lamp l in Map.Lamps) {
                    if (gone || Math.Abs(l.X * 32 + 16 - s.X) > 20 || Math.Abs(l.Y * 32 + 12 - s.Y) > 24) continue;
                    gone = true;
                    if (l.Lit || l.Shadow) continue;
                    if (l.Spool && !Party.Weaves) { Synth.Sfx(Music.fail); Float(Tr("It wants a magician's light", "Pide la luz de un mago", "Il faut la lumière d'un mage"), s.X, s.Y - 20, Gfx.Ink); continue; }
                    if (l.Spool && !Map.SpoolsTurn) { Float(Tr("It doesn't turn yet", "Aún no gira", "Elle ne tourne pas encore"), s.X, s.Y - 20, Gfx.Ink); continue; }
                    if (l.Crystal && !Party.Is(Flag.Lens)) { Float(Tr("It only glimmers", "Solo titila", "Ça luit à peine"), s.X, s.Y - 20, Gfx.Ink); continue; }
                    int burning = 0;
                    foreach (Lamp m in Map.Lamps) if (m.Lit) burning++;
                    if (l.Order > 0 && l.Order != burning + 1) {
                        Map.Unlight();
                        Synth.Sfx(Music.fail);
                        Float(Tr("Wrong order!", "¡Ese no tocaba!", "Pas dans cet ordre !"), s.X, s.Y - 20, Gfx.RedInk);
                        continue;
                    }
                    Map.LightLamp(l);
                    Synth.Sfx(Music.light);
                    if (l.Spool) {
                        Burst(Gfx.Heal, 4, l.X * 32 + 16, l.Y * 32 + 24, 6);
                        if (l.BW > 0) {
                            Synth.Sfx(Music.secret);
                            for (int by = l.BY; by < l.BY + l.BH; by++) for (int bx = l.BX; bx < l.BX + l.BW; bx++) Burst(Gfx.Heal, 4, bx * 32 + 16, by * 32 + 24, 4 + (bx - l.BX + by - l.BY)).Tint = 0xFFFFE0A0;
                        }
                    }
                    else Burst(Gfx.Fire, 4, l.X * 32 + 16, l.Y * 32 + 20, 5);
                    bool all = true;
                    foreach (Lamp m in Map.Lamps) if (!m.Lit) all = false;
                    IEnumerator<int> d = Map.LampLit(l);
                    if (d == null && all) d = Map.LampsDone();
                    if (d != null) { Run(d); break; }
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
            if (Map.Dungeon >= 0 && Map.Solid[y * Map.W + x] && !Map.Wall[y * Map.W + x] && Map.Deco[y * Map.W + x] < 0) return true;     // a drop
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
            Float($"+{e.Info.Gold} {Tr("rupees", "rupias", "roupies")}", e.X, e.Y - e.Height + 16, Gfx.GoldInk);
            foreach (Hero h in Party.Members) {
                if (!h.Alive) continue;
                if (h.Gain(e.Info.Xp) > 0) {
                    Synth.Sfx(Music.levelup);
                    Float($"{h.Name}: {Tr("level", "nivel", "niveau")} {h.Level}!", Player.X, Player.Y - 60 - h.Id * 18, Gfx.GreenInk);
                }
            }
        }

        // nothing but air (or water) between the two
        bool Sees(Actor a, Actor b)
        {
            for (int i = 1; i < 10; i++) {
                int x = (int)(a.X + (b.X - a.X) * i / 10), y = (int)(a.Y + (b.Y - a.Y) * i / 10) - 4;
                if (Map.Blocked(x, y) && !Map.IsWater(x, y + 4) && Map.Wall[y / 32 * Map.W + x / 32]) return false;
            }
            return true;
        }

        void StepFoes(Actor p)
        {
            foreach (Foe e in Map.Foes) {
                if (e.Dead) continue;
                float d = Math.Abs(e.X - p.X) + Math.Abs(e.Y - p.Y);
                if (d > 700) continue;
                e.Think(Map, p);
                if (e.IsBoss) {
                    if (e.Distance(p) < 190 && Sees(e, p) && StartBossDialogue(e)) return;
                    continue;
                }
                if (e.Pack != 0) {
                    if (e.Distance(p) < 78 && Sees(e, p) && !Afloat && safe <= 0 && slide == 0 &&
                        StartFight(e.Pack, false)) return;
                    continue;
                }
                if (safe > 0 || Math.Abs(e.X - p.X) > 24 || Afloat || Math.Abs(e.Y - p.Y) > 20) continue;
                Hero h = Party.All[0];
                int n = Math.Max(1, (int)((e.Info.Atk - h.Defense) * 0.8f * Party.FoeForce(false)));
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
            bool on = false;
            foreach (Warp w in Map.Warps) if (x >= w.X && y >= w.Y && x < w.X + w.W && y < w.Y + w.H) on = true;
            if (!on) stay = false;
            if (stay) return;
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
        bool StartBossDialogue(Foe boss)
        {
            if (!Map.CanFightBoss(Player)) return false;
            IEnumerator<int> intro = Map.BossSpeaks(boss);
            if (intro == null) return false;
            Player.Steps = 0;
            Run(intro);
            return true;
        }

        public bool StartFight(int pack, bool first, bool fromRod = false)
        {
            var foes = new List<Foe>();
            foreach (Foe f in Map.Foes) {
                if (f.Pack != pack || f.Dead) continue;
                if (f.IsGuardian && !Map.CanFightBoss(Player)) return false;
                // Check the whole pack: a shot at a boss's escort must not skip the encounter.
                // A spark begins a battle only on Easy: on Normal and Hard one has to walk up to them (the author, 2026-12-31, for both
                // games). Never with a guardian, nor with one who has a talk before (Zahir).
                if (fromRod && (Party.Mode != Difficulty.Easy || f.IsGuardian || f.Info.Stays)) return false;
                foes.Add(f);
            }
            if (foes.Count == 0) return false;
            sparks.Clear();
            swing = rod = 0;
            hurtX = hurtY = 0;
            foreach (Actor a in Walkers) { a.Pose = -1; a.Flash = 0; }
            Fight = new Battle(this, foes, pack, first);
            return true;
        }

        void EndFight()
        {
            Battle b = Fight;
            Fight = null;
            stay = true;
            if (b.Lost) { Run(Story.Fallen(this)); return; }
            foreach (Actor a in Walkers) { a.Pose = -1; a.Steps = 0; }
            foreach (Foe f in Map.Foes) if (f.Dead && f.Info.Stays) { StoodX = f.X; StoodY = f.Y; }
            Map.Foes.RemoveAll(f => f.Dead);
            if (b.Fled) {
                // they go back to their places, and look the other way for a while
                foreach (Foe f in Map.Foes) if (f.Pack == b.Pack) { f.Hp = f.MaxHp; f.X = f.HomeX; f.Y = f.HomeY; f.Walking = false; }
                safe = 240;
                FillTrail();
                PlayMusic();
                return;
            }
            Party.GetUp();
            safe = 60;
            FillTrail();
            IEnumerator<int> s = Map.PackDone(b.Pack);
            if (s != null) Run(s);
            else PlayMusic();
        }

#if T_STAIRS
        public void WonOnStair() { stay = true; }
#endif

        // ---- drawing
        static int Mix(int a, int b)
        {
            int r = a & 255, g = a >> 8 & 255, l = a >> 16 & 255;
            r = r * (b & 255) / 255; g = g * (b >> 8 & 255) / 255; l = l * (b >> 16 & 255) / 255;
            return Color.RGB(r, g, l);
        }

        static void Pieces(List<Area.Piece> list, int cx, int cy)
        {
            for (int i = 0; i < list.Count; i++) {
                int x = list[i].X * 32 - cx, y = list[i].Y * 32 - cy;
                if (x <= -32 || y <= -32 || x >= 640 || y >= 360) continue;
                Video.SelectRegion(list[i].Tile);
                Video.DrawRegionAt(x, y);
            }
        }

        /// Light thrown back by the ground (Area.Glare, the Salt): added to the ground, before anybody stands on it, so that
        /// people and foes keep their colors. It grows from the map's west end to its east end.
        void Shine(int cx, int cy)
        {
            int glare = Map.Glare + (int)((Map.GlareEast - Map.Glare) * Math.Clamp((cx + 320f) / (Map.W * 32), 0, 1));
            if (Fight != null) glare = glare * 3 / 4;
            glare = Math.Min(255, glare + White);
            if (glare <= 0) return;
            Video.SetBlendingMode(Blending.Add);
            Video.FillRect(0, 0, 640, 360, Color.RGB(glare, glare, glare));
            Video.SetBlendingMode(Blending.Alpha);
            if (Fight != null || White > 0) return;
            // grains of salt that catch the light, each in its place on the ground
            for (int i = 0; i < 16; i++) {
                int x = ((i * 197 + 41 - cx) % 700 + 700) % 700 - 30, y = ((i * 131 + 17 - cy) % 420 + 420) % 420 - 30, beat = (Game.Frame / 3 + i * 23) % 90;
                if (beat < 12) Gfx.Glow(x, y, 0.03f * (beat < 6 ? beat + 1 : 12 - beat), Color.White);
            }
        }

        // what the white leaves to be seen, so many times 8 pixels away from the party: a bell curve, 256 is all
        static readonly int[] clear = new int[96];
        int hazeNow = -1;
        static int clearOf;                     // the Map.HazeClear that it was made for

        /// The white in the air (Area.Haze, the Salt): one sees the ground close by, and farther off less and less. Bands across and bands
        /// down, each clear by a bell curve: where two cross, what is left is a round clearing.
        void DrawHaze(int cx, int cy)
        {
            int haze = Map.Haze + (int)((Map.HazeEast - Map.Haze) * Math.Clamp((cx + 320f) / (Map.W * 32), 0, 1));
            if (White > 0) haze = 0;
            if (Fight != null) haze /= 3;       // whom one fights, one sees
            hazeNow = hazeNow < 0 ? haze : hazeNow + Math.Clamp(haze - hazeNow, -4, 4);       // it draws back, and comes again
            haze = hazeNow;
            if (haze <= 0) return;
            haze = Math.Min(250, haze + (int)(Math.Sin(Game.Frame * 0.02) * 8));       // it shimmers
            if (clearOf != Map.HazeClear) {
                clearOf = Map.HazeClear;
                for (int i = 0; i < clear.Length; i++) { float d = i * 8f / clearOf; clear[i] = (int)(256 * Math.Exp(-d * d / 2)); }
            }
            int x0 = (int)Player.X - cx, y0 = (int)Player.Y - cy - 20;
            for (int y = 0; y < 360; y += 8) {
                int a = haze * (256 - clear[Math.Min(clear.Length - 1, Math.Abs(y + 4 - y0) / 8)]) >> 8;
                if (a > 2) Video.FillRect(0, y, 640, 8, a << 24 | 0xFFFFFF);
            }
            for (int x = 0; x < 640; x += 8) {
                int a = haze * (256 - clear[Math.Min(clear.Length - 1, Math.Abs(x + 4 - x0) / 8)]) >> 8;
                if (a > 2) Video.FillRect(x, 0, 8, 360, a << 24 | 0xFFFFFF);
            }
        }

        public override void Draw()
        {
            if (Curtain != null) { Curtain.Draw(); return; }
            int cx = CamX, cy = CamY;
            if (Shake > 0) { cx += Game.Roll(7) - 3; cy += Game.Roll(7) - 3; }
            Video.ClearScreen(0xFF1C0A0E);
            int tint = Fight != null ? Mix(Map.Tint, 0xFFD8C8C8) : Map.Tint;
            Video.SetMultiplyColor(tint);
            Video.SelectTexture(TilesTex);
            Video.DrawTiles(Map.Ground, Map.W, cx, cy, 32, 32);
            Pieces(Map.Under, cx, cy);
            Video.DrawTiles(Map.Deco, Map.W, cx, cy, 32, 32);
            Video.SetMultiplyColor(Color.White);
            Shine(cx, cy);

            // everyone, the farthest first
            int n = 0;
            foreach (RaisedGate gate in Map.RaisedGates) {
                if (!gate.OnScreen(cx, cy)) continue;
                gate.Tint = tint;
                n = Sort(gate, n);
            }
            Actor tall = Map.Tall(tint);
            if (tall != null) n = Sort(tall, n);
            if (White < 128) {
                foreach (Npc a in Map.Npcs) n = Sort(a, n);
                foreach (Foe f in Map.Foes) if (!f.Hidden) n = Sort(f, n);
            }
            for (int i = Afloat && Fight == null ? 0 : Walkers.Count - 1; i >= 0; i--) n = Sort(Walkers[i], n);
            if (slide > 0) {
                Video.SetMultiplyColor(tint);
                Video.SelectRegion(T.BLOCK);
                Video.DrawRegionAt(pushed.X * 32 - cx + Dir.DX[slideDir] * (32 - slide * 2), pushed.Y * 32 - cy + Dir.DY[slideDir] * (32 - slide * 2));
                Video.SetMultiplyColor(Color.White);
            }
            for (int i = 0; i < n; i++) {
                if (Afloat && Fight == null && order[i] == Player) DrawRaft(cx, cy);
                else if (Fight != null && order[i] is Foe foe && foe.Pack != Fight.Pack) foe.DrawInactive(cx, cy, Fight.StartFrame);
                else order[i].Draw(cx, cy);
            }

            Video.SetMultiplyColor(White > 0 ? (tint & 0xFFFFFF) | (255 - White) << 24 : tint);
            Video.SelectTexture(TilesTex);
            Video.DrawTiles(Map.Over, Map.W, cx, cy, 32, 32);
            Pieces(Map.Tops, cx, cy);
            Video.SetMultiplyColor(Color.White);

            if (Map.Dark)
                foreach (Light l in Map.Lights) {
                    int x = l.X - cx, y = l.Y - cy;
                    if (x < -150 || y < -150 || x > 790 || y > 510) continue;
                    Gfx.Glow(x, y, l.Size + ((Game.Frame + l.X) / 6 % 3) * 0.04f, l.Color);
                }

            if (Map.NoLight) Gfx.Glow((int)Player.X - cx, (int)Player.Y - cy - 16, 2.6f, 0xFF483828);
            if (Rain)
                for (int i = 0; i < 40; i++) {
                    // Jitter one drop per cell, leaving room between streaks even at the wrap.
                    int jitter = (i * 197 + 101) * (i * 157 + 29);
                    jitter ^= jitter >> 11;
                    int rx = 648 - (i % 8 * 82 + 4 + jitter % 74 + Game.Frame * 3) % 656;
                    int ry = (i / 8 * 76 + 8 + (jitter >> 8) % 60 + Game.Frame * 11) % 380 - 16;
                    for (int part = 0; part < 3; part++)
                        Video.FillRect(rx - part, ry + part * 3, 2, 8, 0xB3F8E8D8);
                }
            if (Map.Haze + Map.HazeEast > 0) DrawHaze(cx, cy);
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
            foreach (Floater f in floats) {
                // (a long whisper keeps clear of the edges: letters are 10 wide)
                int half = f.Text.Length * 5 + 6, x = f.X - cx;
                if (f.Slow > 1) x = Math.Clamp(x, half, Math.Max(half, 640 - half));
                Gfx.Centered(x, f.Y - cy - Math.Min(f.Age, 18), f.Text, f.Ink);
            }

            if (Held >= 0) {
                Gfx.Glow((int)Player.X - cx, (int)Player.Y - cy - 64, 0.9f, 0xFF3070A0);
                Gfx.ToolIcon(Held, (int)Player.X - cx, (int)Player.Y - cy - 64);
            }

            if (Fight != null) Fight.Draw(cx, cy);
            else if (!Dialog.Open && script == null) Status();
            if (banner > 0 && Fight == null && !Busy) {
                int w = areaTitle.Length * 10 + 48, slide = banner > 130 ? (banner - 130) * 4 : banner < 20 ? (20 - banner) * 4 : 0;
                Gfx.Window(320 - w / 2, 14 - slide, w, 40);
                Gfx.Centered(320, 24 - slide, areaTitle, Gfx.GoldInk);
            }
            if (Dialog.Open) Dialog.Draw();
        }

        // Tik on his back in the water (or whoever carries them in his place: OwnRaft), the others on him
        void DrawRaft(int cx, int cy)
        {
            int x = (int)Player.X - cx, y = (int)Player.Y - cy + (Game.Frame / 20 & 1);
            Gfx.Glow(x, y, 0.5f, 0xFF403020);
            int legs = Player.Steps / 10 & 1;
            if (Party.All[2].Joined) Actor.Cell(2, Actor.Down, x, y + 12);
            else OwnRaft(x, y);
            // the second rider, when there is one
            foreach (Actor a in Walkers) {
                if (a == Player || a.Row == 2 || !Rides(a)) continue;
                int rx = x + (Player.Dir == Dir.Left ? 10 : Player.Dir == Dir.Right ? -10 : 8), ry = y - 9 - legs;
                Actor.Cell(a.Row, Player.Dir * 3, rx, ry);
            }
            if (Player.Flash <= 0 || --Player.Flash / 3 % 2 == 0)
                Actor.Cell(Player.Row, Player.Dir * 3, x + (Player.Dir == Dir.Left ? -8 : Player.Dir == Dir.Right ? 8 : -6), y - 6 - legs);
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
            if (Map.Dungeon >= 0 && Map.Dungeon < Party.Keys.Length) {
                Gfx.ItemIcon(11, 150, 30);
                Gfx.Text(170, 28, Party.Keys[Map.Dungeon].ToString());
            }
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
