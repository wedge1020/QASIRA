// Places.cs -- a test (tests/play.sh: places, with -DT_PLACES): every pack and guardian of every map is met from every spot where it
// can begin a battle. Does everybody get a place, on the ground, in sight of the others and of the player? Nothing of this is in the cartridge.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
#if T_PLACES
    public static class Places
    {
        static readonly string[] faults = { "inside walls", "behind a wall", "numbers off the top", "numbers under the banner", "under the window", "off the side", "on one another", "in a doorway" };
        static readonly int[] total = new int[8];
        static int battles, dearest;
        static string dearestAt = "";

        /// All the battles of these maps, as the story stands now.
        public static void Look(string when, string[] names)
        {
            foreach (string name in names) {
                Field f = new Field(name, 1, 1, Dir.Down);
                f.Run(null);
                var packs = new List<int>();
                foreach (Foe e in f.Map.Foes) if (e.Pack != 0 && !packs.Contains(e.Pack)) packs.Add(e.Pack);
                foreach (int pack in packs) One(when, f, pack);
                v32.GCCollect();
            }
        }

        static void One(string when, Field f, int pack)
        {
            Area m = f.Map;
            var foes = new List<Foe>();
            foreach (Foe e in m.Foes) if (e.Pack == pack) foes.Add(e);
            var n = new int[8];
            string first = "";
            int fought = 0;
            for (int i = 0; i < m.W * m.H; i++) {
                float x = i % m.W * 32 + 16, y = i / m.W * 32 + 22;
                if (m.Solid[i] || !Begins(m, foes, x, y)) continue;
                foreach (Actor a in f.Walkers) { a.X = x; a.Y = y; a.Walking = false; }
                Time.EndFrame();
                int fr = Time.FrameCounter(), c = Time.CycleCounter();
                var b = new Battle(f, foes, pack, false);
                c = Time.CycleCounter() - c + (Time.FrameCounter() - fr) * 250000;
                if (c > dearest) { dearest = c; dearestAt = $"{m.Name} {pack} from {i % m.W},{i / m.W}"; }
                f.Behold(b);
                int bad = Check(m, b, f.CamX, f.CamY);
                fought++;
                for (int k = 0; k < 8; k++) if ((bad >> k & 1) != 0) { n[k]++; total[k]++; }
                if (bad != 0 && first == "") first = $" e.g. from {i % m.W},{i / m.W}";
                f.Behold(null);
                foreach (Foe e in foes) e.Walking = false;
                if (fought % 8 == 0) v32.GCCollect();
            }
            battles += fought;
            string s = "";
            for (int k = 0; k < 8; k++) if (n[k] > 0) s += $" {faults[k]} {n[k]},";
            if (s != "") Log($"{when} {m.Name} {pack} {foes[0].Info.Name}: of {fought}{s}{first}");
        }

        /// The full list goes into memory, for `v32sim --dump=60000@300000`: a letter in each word, 0 at the end.
        static int logAt = 0x300000;
        static void Log(string s) { foreach (char ch in s) v32.Poke(logAt++, ch); v32.Poke(logAt++, 10); v32.Poke(logAt, 0); }

        static bool Begins(Area m, List<Foe> foes, float x, float y)
        {
            foreach (Foe e in foes) {
                float d = Math.Abs(e.X - x) + Math.Abs(e.Y - y);
                if (d < (e.IsGuardian ? 190 : 78) && d > 20 && !WallBetween(m, e.X, e.Y, x, y)) return true;
            }
            return false;
        }

        static bool WallBetween(Area m, float ax, float ay, float bx, float by)
        {
            for (int i = 0; i <= 24; i++) {
                int x = (int)(ax + (bx - ax) * i / 24) / 32, y = (int)(ay + (by - ay) * i / 24 - 4) / 32;
                if (m.Wall[y * m.W + x]) return true;
            }
            return false;
        }

        static int Check(Area m, Battle b, int cx, int cy)
        {
            int bad = 0;
            var all = new List<Unit>();
            foreach (Unit u in b.PartyUnits) all.Add(u);
            foreach (Unit u in b.FoeUnits) all.Add(u);
            foreach (Unit u in all) {
                int x = (int)u.HomeX, y = (int)u.HomeY, at = (y - 4) / 32 * m.W + x / 32;
                bool lies = u.IsFoe && u.HomeX == u.F.HomeX && u.HomeY == u.F.HomeY && b.FoeUnits.Count > 4;      // the Weeper and its goads, in the water
                if (!m.Free(x, y) && !lies) bad |= 1;
                foreach (Unit o in all) {
                    if (o == u) continue;
                    if (WallBetween(m, x, y, o.HomeX, o.HomeY)) bad |= 2;
                    if (Math.Abs(o.HomeX - x) < 24 && Math.Abs(o.HomeY - y) < 20) bad |= 64;
                }
                if (y - cy - u.Height - 18 < 0 && !Battle.NoNumbers(u)) bad |= 4;
                else if (y - cy - u.Height - 18 < 40 && !Battle.NoNumbers(u)) bad |= 8;
                if (y - cy > 258) bad |= 16;
                if (x - cx < 24 || x - cx > 616) bad |= 32;
                if (!lies) if (m.Solid[at - 1] && m.Solid[at + 1] || m.Solid[at - m.W] && m.Solid[at + m.W]) bad |= 128;
            }
            return bad;
        }

        public static string Result()
        {
            string s = "";
            for (int k = 0; k < 8; k++) s += $"{faults[k]} {total[k]}\n";
            s = $"{battles} battles\n{s}dearest {dearest} {dearestAt}\n";
            // a corner between two of them now and then is no harm, in a wood or a corridor; and a battle must begin within its frame
            // (250000 cycles; the test is built without v32opt, which saves a third)
            bool good = total[0] + total[2] + total[3] + total[4] + total[5] + total[6] == 0 && total[1] * 12 < battles && total[7] * 100 < battles && dearest < 280000;
            return s + (good ? "everybody has a place" : "somebody is badly placed");
        }
    }
#endif
}
