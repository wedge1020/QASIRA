// Bot.cs -- a player for tests (-DT_BOT with -DT_AUTO, tests/play.sh): it plays the real game through
// the pad, from the first word to the ending. It walks, talks, pushes, smashes, burns and lights whatever
// it can, goes where something is left to do, and says when nothing is. Not in the normal cartridge.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    /// The buttons the game looks at: the pad's and the keyboard's (Keys.cs), or the bot's.
    public static class In
    {
#if T_BOT
        public static bool IsHeld(Button b) => Bot.Held[(int)b];
        public static bool IsPressed(Button b) => Bot.Held[(int)b] && !Bot.Was[(int)b];
#else
        public static bool IsHeld(Button b) => Gamepad.IsHeld(b) || Keys.IsHeld(b);
        public static bool IsPressed(Button b) => Gamepad.IsPressed(b) || Keys.IsPressed(b);
#endif
    }

#if T_BOT
    public static class Bot
    {
        /// Asked at the ending: whoever gets there has beaten them all.
        public static bool MetEveryGuardian() =>
            Party.Is(Flag.ShadeBeaten) && Party.Is(Flag.WardenBeaten) && Party.Is(Flag.RootYielded) && Party.Is(Flag.VeilBeaten) && Party.Is(Flag.BeastCalm);

        public static bool[] Held = new bool[16], Was = new bool[16];
        static int frame, idle, lastMark = -1, tries;
        static readonly Dictionary<string, int> doneAt = new Dictionary<string, int>();   // a map: the progress when nothing was left there
        static readonly Dictionary<string, List<string>> ways = new Dictionary<string, List<string>>();
        static string said = "";
        static Field hurt;
        static readonly Dictionary<string, bool> fought = new Dictionary<string, bool>();

        static void Press(Button b) { Held[(int)b] = true; }

        /// Grows with everything that is done for good.
        static int Progress()
        {
            int n = 0;
            for (int i = 0; i < Party.FlagCount; i++) if (!Party.IsLanguage(i) && Party.Is((Flag)i)) n++;
            for (int i = 0; i < Party.PerMap * Party.Maps; i++) if (Party.IsDone(i)) n++;
            return n;
        }

        static void Say(string s)
        {
            if (s == said) return;
            said = s;
            log.Add($"{Game.PlayFrames / 3600}m {s}");
            if (log.Count > 11) log.RemoveAt(0);
        }
        static readonly List<string> log = new List<string>();

        static void GiveUp(string why)
        {
            foreach (string s in log) Console.WriteLine(s);
            Field f = Field.Now;
            Console.WriteLine($"at {f.Player.X}, {f.Player.Y} next {Next(f.Map.Name)} canyon {(doneAt.ContainsKey("canyon") ? 1 : 0)} keel {Party.Is(Flag.Keel)}");
            string flags = "";
            for (int i = 0; i < 32; i++) flags += Party.Is((Flag)i) ? "1" : "0";
            Console.WriteLine($"flags {flags} seals {Party.Seals} keys {Party.Keys[0]}{Party.Keys[1]}{Party.Keys[2]}");
            string h = "";
            for (int i = 0; i < 16; i++) h += Was[i] ? "1" : "0";
            Console.WriteLine($"was {h} said {said} work {Work(f, f.Map)} flooded at {px},{py} age {floodAge} swing {f.Debugging()}");
            string foes = "", ways2 = "";
            foreach (Foe e in f.Map.Foes) foes += $" {e.Info.Name}/{e.Pack}@{(int)e.X / 32},{(int)e.Y / 32}{(e.Dead ? "x" : "")}";
            if (ways.ContainsKey(f.Map.Name)) foreach (string w in ways[f.Map.Name]) ways2 += " " + w;
            Console.WriteLine($"foes{foes} ways{ways2}");
            string col = "";
            for (int y = 0; y < f.Map.H; y++) col += f.Map.Solid[y * f.Map.W + (int)f.Player.X / 32 + 3] ? "#" : from != null && from[y * f.Map.W + (int)f.Player.X / 32 + 3] >= 0 ? "+" : ".";
            Console.WriteLine($"column {(int)f.Player.X / 32 + 3}: {col} iron {Party.Is(Flag.StarIron)}");
            Debug.Stop($"BOT STUCK: {why} in {f.Map.Name} at {(int)f.Player.X / 32},{(int)f.Player.Y / 32} level {Party.All[0].Level}");
        }

        public static void Think()
        {
            for (int i = 0; i < 16; i++) { Was[i] = Held[i]; Held[i] = false; }
            frame++;
#if T_SHORT
            if (frame == 100000) GiveUp("time is up");
#endif
            if (Game.Fading || !(Game.Current is Field)) {
                if (Game.Current is TitleScene && frame % 30 == 0) Press(Button.A);
                if (Game.Current is VignetteScene && frame % 30 == 0) Press(Button.A);
                if (Game.Current is SlotMenu && frame % 30 == 0) Press(Button.A);
                if (Game.Current is ShopMenu && frame % 30 == 0) Press(Button.B);
                return;
            }
            Field f = Field.Now;
            if (Dialog.Open) { if (frame % 4 == 0) Press(Button.A); return; }
            if (f.Fight != null) { hurt = f; string k = f.Map.Name + f.Fight.Pack; if (f.Fight.Pack != 9 && !fought.ContainsKey(k)) { fought[k] = true; idle = 0; } return; }
            if (f.Busy) return;
            if (hurt != null) {
                // what a player does with vials, beds and Yusuf
                hurt = null;
                Party.RestAll();
                Party.Bag[0] = Math.Max(Party.Bag[0], 5);
                Party.Bag[3] = Math.Max(Party.Bag[3], 1);
                if (Party.All[0].Level > 6) Party.Bag[1] = Math.Max(Party.Bag[1], 3);
                foreach (Hero h in Party.Members) { h.Weapon = Math.Max(h.Weapon, Math.Min(Party.Is(Flag.SeenMarsa) ? 7 : Party.Is(Flag.SeenQamar) ? 6 : 5, Party.All[0].Level / 3)); h.Armor = h.Weapon; }
            }
            int mark = Progress();
            if (mark != lastMark) { lastMark = mark; idle = 0; }
            else if (++idle > 60 * 60 * 8) GiveUp("eight minutes without anything new");
            if (idle % 900 > 840) {
                // no luck for a while: a step somewhere else
                int d = (idle / 900 * 7 + idle % 900 / 30) % 4;
                Press(d == 0 ? Button.Left : d == 1 ? Button.Right : d == 2 ? Button.Up : Button.Down);
                return;
            }
            Roam(f);
        }

        // ---- walking
        static int[] from;                      // the tile each tile was reached from, -1 not reached
        static int px, py, floodMark, floodAge;
        static Area flooded;

        static void Flood(Field f)
        {
            Area a = f.Map;
            int x0 = (int)f.Player.X / 32, y0 = (int)(f.Player.Y - 4) / 32;
            if (a == flooded && x0 == px && y0 == py && lastMark == floodMark && --floodAge > 0) return;
            flooded = a; floodMark = lastMark; floodAge = 50;
            from = new int[a.W * a.H];
            Array.Fill(from, -1);
            px = (int)f.Player.X / 32; py = (int)(f.Player.Y - 4) / 32;
            var q = new Queue<int>();
            int at = py * a.W + px;
            from[at] = at;
            q.Enqueue(at);
            while (q.Count > 0) {
                at = q.Dequeue();
                for (int d = 0; d < 4; d++) {
                    int x = at % a.W + Dir.DX[d], y = at / a.W + Dir.DY[d], n = y * a.W + x;
                    if (x < 0 || y < 0 || x >= a.W || y >= a.H || from[n] >= 0) continue;
                    if (a.Solid[n] && !(a.Water[n] && Party.Is(Flag.Keel))) continue;
                    bool taken = false;
                    foreach (Npc o in a.Npcs) if ((int)o.X / 32 == x && (int)(o.Y - 4) / 32 == y) taken = true;
                    if (taken) continue;
                    from[n] = at;
                    if (WarpAt(a, x, y) == null) q.Enqueue(n);     // one does not walk through a way out
                }
            }
        }

        static Warp WarpAt(Area a, int x, int y)
        {
            foreach (Warp w in a.Warps) if (x >= w.X && y >= w.Y && x < w.X + w.W && y < w.Y + w.H) return w;
            return null;
        }

        static bool Can(Area a, int x, int y) => x >= 0 && y >= 0 && x < a.W && y < a.H && from[y * a.W + x] >= 0;

        /// A step on the way to a tile; true when there.
        static bool Go(Field f, int x, int y)
        {
            Area a = f.Map;
            int at = y * a.W + x, here = py * a.W + px;
            if (at != here) {
                while (from[at] != here) at = from[at];
            }
            float gx = at % a.W * 32 + 16 - f.Player.X, gy = at / a.W * 32 + 22 - f.Player.Y;
            bool dry = !f.Afloat;
            if (Math.Abs(gx) < 3 && Math.Abs(gy) < 3) return y * a.W + x == here;
            // straighten up before turning, so that corners do not catch
            bool across = (at % a.W != px) ? Math.Abs(gy) >= 3 ? false : true : Math.Abs(gx) >= 3;
            if (at == here) across = Math.Abs(gx) >= 3;
            if (across) Press(gx < 0 ? Button.Left : Button.Right);
            else Press(gy < 0 ? Button.Up : Button.Down);
            return false;
        }

        static bool Drop(Area a, int n) => a.Dungeon >= 0 && a.Solid[n] && !a.Wall[n] && a.Deco[n] < 0;

        /// Walks beside (x, y), looks at it, and presses the button.
        static bool Use(Field f, int x, int y, Button b, int far)
        {
            Area a = f.Map;
            for (int k = 1; k <= far; k++)
                for (int d = 0; d < 4; d++) {
                    int sx = x - Dir.DX[d] * k, sy = y - Dir.DY[d] * k;
                    if (!Can(a, sx, sy) || a.Water[sy * a.W + sx] || WarpAt(a, sx, sy) != null) continue;
                    bool clear = true;
                    for (int j = 1; j < k; j++) if (!Drop(a, (sy + Dir.DY[d] * j) * a.W + sx + Dir.DX[d] * j) && a.Solid[(sy + Dir.DY[d] * j) * a.W + sx + Dir.DX[d] * j] && !a.Water[(sy + Dir.DY[d] * j) * a.W + sx + Dir.DX[d] * j]) clear = false;
                    if (!clear) continue;
                    bool here = Math.Abs(f.Player.X - sx * 32 - 16) < 18 && Math.Abs(f.Player.Y - sy * 32 - 22) < 18;
                    if (!(here && f.Player.Dir == d) && !Go(f, sx, sy)) return true;
                    // leaning on it, as anybody does (over one tile: from where one stands)
                    if (f.Player.Dir != d || (k == 1 && frame % 12 != 0)) { Press(d == Dir.Left ? Button.Left : d == Dir.Right ? Button.Right : d == Dir.Up ? Button.Up : Button.Down); return true; }
                    if (frame % 12 == 0) Press(b);
                    return true;
                }
            return false;
        }

        // ---- what to do
        static void Roam(Field f)
        {
            Area a = f.Map;
            Flood(f);
            if (a is Loom || a is Loom2 || a is VeilHall) Party.Class = Role.Magician;       // as at the road stone
            // a beast that is too near
            foreach (Foe e in a.Foes) {
                if (e.Dead || e.Pack != 0 || f.Afloat || e.Distance(f.Player) > 50) continue;
                if (idle % 600 > 200) break;        // it cannot be reached: never mind it for a while
                float dx = e.X - f.Player.X, dy = e.Y - f.Player.Y;
                int d = Dir.Of(dx, dy);
                if (f.Player.Dir != d) Press(d == Dir.Left ? Button.Left : d == Dir.Right ? Button.Right : d == Dir.Up ? Button.Up : Button.Down);
                else if (frame % 6 == 0) Press(Button.A);
                return;
            }
            if (Work(f, a)) return;
            doneAt[a.Name] = lastMark;
            // on to a place where something may be left
            var w = new List<string>();
            foreach (Warp v in a.Warps) if (Reach(a, v) && (!v.Locked || Party.Is(v.Needs)) && !w.Contains(v.To)) w.Add(v.To);
            ways[a.Name] = w;
            string to = Story(a.Name);
            if (to != null && !w.Contains(to)) to = null;
            to ??= Next(a.Name);
            if (to == null) GiveUp("nothing left to do");
            foreach (Warp v in a.Warps) {
                if (v.To != to || !Reach(a, v)) continue;
                Say($"{a.Name} -> {to}");
                for (int j = 0; j < v.H; j++)
                    for (int i = 0; i < v.W; i++)
                        if (Can(a, v.X + i, v.Y + j)) { if (Go(f, v.X + i, v.Y + j)) Press(v.Dir == Dir.Up ? Button.Up : v.Dir == Dir.Down ? Button.Down : v.Dir == Dir.Left ? Button.Left : Button.Right); return; }
            }
        }

        static bool Reach(Area a, Warp v)
        {
            for (int j = 0; j < v.H; j++) for (int i = 0; i < v.W; i++) if (Can(a, v.X + i, v.Y + j)) return true;
            return false;
        }

        // the second act: every way between the maps, and the map where the story goes on. Without it the bot looks
        // in every corner of the first act again before each step of the second
        static readonly string[] links = { "town", "dunes", "dunes", "graves", "dunes", "canyon", "canyon", "wilds", "wilds", "hills", "hills", "mine", "mine", "mine3", "mine3", "mine2",
            "dunes", "marsh", "marsh", "wood", "wood", "heart", "dunes", "cistern", "dunes", "palace", "canyon", "tower", "marsh", "shrine", "town", "inn", "town", "shop", "town", "guild", "marsh", "inn2", "marsh", "shop2",
            "wilds", "salt", "salt", "qamar", "qamar", "loom", "loom", "loom2", "loom2", "veil", "qamar", "inn3", "qamar", "shop3", "qamar", "guild2",
            "cistern", "deep", "salt", "shore", "shore", "marsa", "marsa", "inn4", "marsa", "shop4", "marsa", "stair", "stair", "black", "black", "seabed" };

        static string Story(string here)
        {
            string goal = !Party.Is(Flag.LampFailed) ? null : !Party.Is(Flag.SamiraJoined) ? "graves" : !Party.Is(Flag.MetBashir) ? "wilds" : !Party.Is(Flag.StarIron) ? "mine2" :
                          !Party.Is(Flag.Axe) ? "wilds" : !Party.Is(Flag.Heartwood) ? "heart" : !Party.Is(Flag.KindlingHome) ? "town" : !Party.Is(Flag.MetZaynab) ? "qamar" : !Party.Is(Flag.Wick) ? "veil" : !Party.Is(Flag.WickHome) ? "town" :
                          !Party.Is(Flag.ShadeLamp) ? "deep" : !Party.Is(Flag.TikStays) ? "marsa" : !Party.Is(Flag.Oil) ? "seabed" : "town";
            if (goal == null || goal == here) return null;
            // from the goal outwards until here: the map before it is the next one
            var q = new Queue<string>();
            var been = new List<string>();
            q.Enqueue(goal); been.Add(goal);
            while (q.Count > 0) {
                string m = q.Dequeue();
                for (int i = 0; i < links.Length; i++) {
                    if (links[i] != m) continue;
                    string o = links[i ^ 1];
                    if (o == here) return m;
                    if (been.Contains(o)) continue;
                    been.Add(o);
                    q.Enqueue(o);
                }
            }
            return null;
        }

        // the first step towards the nearest map that is new or was left before the last progress
        static string Next(string here)
        {
            var q = new Queue<string>();
            var first = new Dictionary<string, string>();
            first[here] = "";
            q.Enqueue(here);
            while (q.Count > 0) {
                string m = q.Dequeue();
                if (m != here && (!doneAt.ContainsKey(m) || doneAt[m] < lastMark)) return first[m];
                if (!ways.ContainsKey(m)) continue;
                foreach (string t in ways[m]) {
                    if (first.ContainsKey(t)) continue;
                    first[t] = m == here ? t : first[m];
                    q.Enqueue(t);
                }
            }
            return null;
        }

        static bool Work(Field f, Area a)
        {
            foreach (Chest c in a.Chests)
                if (!Party.IsChest(c.Id) && Use(f, c.X, c.Y, Button.A, 1)) { Say($"{a.Name}: chest at {c.X},{c.Y}"); return true; }
            // the stones: each pushed up to the plate above it
            bool want = false;
            foreach (Prop p in a.Props) if (p.Kind == PropKind.Gate && p.When == 'o' && !p.Gone) want = true;
            if (want)
                foreach (Prop b in a.Props) {
                    if (b.Kind != PropKind.Block) continue;
                    bool on = false;
                    Prop goal = null;
                    foreach (Prop p in a.Props) if (p.Kind == PropKind.Plate && p.X == b.X) { goal = p; if (p.Y == b.Y) on = true; }
                    if (on || goal == null || !Can(a, b.X, b.Y + 1)) continue;
                    Say($"{a.Name}: stone at {b.X},{b.Y}");
                    if (px == b.X && py == b.Y + 1 && Math.Abs(f.Player.X - b.X * 32 - 16) < 4) Press(Button.Up);
                    else Go(f, b.X, b.Y + 1);
                    return true;
                }
            foreach (Prop p in a.Props) {
                if (p.Gone) continue;
                bool can = p.Kind == PropKind.Rock ? Party.Is(Flag.Ram) : p.Kind == PropKind.Thorn ? Party.Is(Flag.Lens) :
                           p.Kind == PropKind.Lock ? Party.Keys[a.Dungeon] > 0 : p.Kind == PropKind.Fence || p.Kind == PropKind.Door && a.Name == "hills" ? Party.Is(Flag.SamiraJoined) :
                           p.Kind == PropKind.Knot || (p.Kind == PropKind.Tree ? Party.Is(Flag.Axe) : p.Kind == PropKind.Door && Party.Seals == 3);
                if (!can) continue;
                if (p.Kind == PropKind.Knot && Math.Abs(px - p.X) + Math.Abs(py - p.Y) < 3) Party.Class = Role.Fighter;
                int y = p.Kind == PropKind.Lock && Can(a, p.X, p.Y + 2) ? p.Y + 1 : p.Y;
                if (Use(f, p.X, y, p.Kind == PropKind.Thorn ? Button.X : Button.A, 1)) { Say($"{a.Name}: {p.Kind} at {p.X},{p.Y}"); return true; }
            }
            foreach (Lamp l in a.Lamps)
                if (l.Shadow && l.Lit && Party.Is(Flag.ShadeJoined) && Use(f, l.X, l.Y, Button.A, 1)) { Say($"{a.Name}: the Shade at {l.X},{l.Y}"); return true; }
            // the lamps, each in its turn
            int lit = 0;
            foreach (Lamp l in a.Lamps) if (l.Lit) lit++;
            foreach (Lamp l in a.Lamps)
                if (!l.Lit && !l.Shadow && a.Name != "canyon" && a.Name != "marsh" && a.Name != "dunes" && (!l.Crystal || Party.Is(Flag.Lens)) && (l.Order == 0 || l.Order == lit + 1) && (!l.Spool || a.SpoolsTurn) && Use(f, l.X, l.Y, Button.X, l.Spool ? 7 : 3)) { Say($"{a.Name}: lamp at {l.X},{l.Y}"); return true; }
            foreach (Npc n in a.Npcs) {
                bool ask = n.Id == "driver" ? Party.Is(Flag.CamelBell) && !Party.Is(Flag.BellGiven) : n.Id == "ibis" ? !Party.Is(Flag.MetIbis) : n.Id == "zahir" ? Party.Is(Flag.SealSun) && !Party.Is(Flag.ZahirsEmber) :
                           n.Id == "merch" && a.Name == "town" ? (Party.Is(Flag.SealStar) && !Party.Is(Flag.FigsAsked)) || (Party.Is(Flag.Figs) && !Party.Is(Flag.FigsDone)) :
                           n.Id == "cook" && Party.Is(Flag.FigsAsked) && !Party.Is(Flag.Figs) ||
                           n.Id == "noor" && (Party.Is(Flag.Heartwood) && !Party.Is(Flag.KindlingHome) || Party.Is(Flag.Wick) && !Party.Is(Flag.WickHome) || Party.Is(Flag.Oil) && !Party.Is(Flag.OilHome)) ||
                           n.Id == "shade" && Party.Is(Flag.WickHome) || n.Id == "one" && !Party.Is(Flag.TikStays) ||
                           n.Id == "zaynab" && !Party.Is(Flag.MetZaynab) || n.Id == "moth" ||
                           n.Id == "bashir" && (!Party.Is(Flag.MetBashir) || Party.Is(Flag.StarIron) && !Party.Is(Flag.Axe));
                if (ask && n.Id == "moth" && Math.Abs(px - (int)n.X / 32) + Math.Abs(py - (int)(n.Y - 4) / 32) < 3) Party.Class = Role.Saint;
                if (ask && Use(f, (int)n.X / 32, (int)(n.Y - 4) / 32, Button.A, 1)) { Say($"{a.Name}: {n.Id}"); return true; }
            }
            foreach (Foe e in a.Foes) {
                if (e.Dead || e.Pack == 0 || fought.ContainsKey(a.Name + e.Pack)) continue;
                if (e.Pack == 5 && a.Name == "dunes" && Party.All[0].Level < 3) continue;
                if (e.Info.Calm || e.Kind == FoeKind.Goad) { if (!Can(a, 17, 13)) continue; Say("seabed: the Weeper"); Go(f, 17, 13); return true; }
                int x = (int)e.X / 32, y = (int)(e.Y - 4) / 32;
                for (int d = 0; d < 4; d++)
                    if (Can(a, x + Dir.DX[d], y + Dir.DY[d]) && !a.Water[(y + Dir.DY[d]) * a.W + x + Dir.DX[d]]) { Say($"{a.Name}: pack {e.Pack} of {e.Info.Name}, level {Party.All[0].Level}"); Go(f, x + Dir.DX[d], y + Dir.DY[d]); return true; }
            }
            return false;
        }
    }
#endif
}
