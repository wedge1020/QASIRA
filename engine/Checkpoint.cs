// Checkpoint.cs -- where the party goes on: after Continue, after a defeat, with the bell. Both games use it.
//
// The save keeps the very tile that somebody stood on at the inn or the lantern (Party.RestSpot). There is no table of
// places to keep in step with the maps: there was one (Field.Wake, until 2026-12-26), and where the two disagreed a saved
// game went on inside a lantern, past a shut gate, or at the other end of the floor.
using System;

namespace Qasira
{
    public static class Checkpoint
    {
        /// A tile in one number, for the save. -1: not known (an older save, or a scene that sends everybody home).
        public static int Pack(int x, int y) => y * 1024 + x;

        /// The tile that these feet stand on.
        public static int Under(Actor a) => Pack((int)a.X / 32, (int)(a.Y - 4) / 32);

        /// Can the party stand there, and walk off again? Not on a way out, not in a wall, nor in somebody.
        public static bool Good(Area a, int x, int y)
        {
            if (x < 0 || y < 0 || x >= a.W || y >= a.H) return false;
            int i = y * a.W + x;
            if (a.Solid[i] && !(a.Water[i] && Party.Is(Flag.Keel))) return false;
            foreach (Warp w in a.Warps) if (x >= w.X && y >= w.Y && x < w.X + w.W && y < w.Y + w.H) return false;
            foreach (Npc n in a.Npcs) if (!n.Hidden && (int)n.X / 32 == x && (int)(n.Y - 4) / 32 == y) return false;
            return true;
        }

        /// The tile where the party goes on in this map, given the one it rested on: that one, or if something stands there now
        /// (the maps may change between two versions of the game) the nearest that will do.
        public static int Find(Area a, int spot)
        {
            if (spot < 0) return ByLantern(a);
            int sx = spot % 1024, sy = spot / 1024;
            if (Good(a, sx, sy)) return spot;
            for (int far = 1; far < 8; far++)
                for (int y = sy - far; y <= sy + far; y++)
                    for (int x = sx - far; x <= sx + far; x++)
                        if ((Math.Abs(x - sx) == far || Math.Abs(y - sy) == far) && Good(a, x, y)) return Pack(x, y);
            return ByLantern(a);
        }

        /// The party goes on there: fades out, makes the map in the dark, fades in.
        public static void GoOn(string area, int spot) => Game.Blink(() => { Game.Current = Field.Wake(area, spot); });

        static bool Close(Foe e, Actor a) => !e.IsBoss && e.Distance(a) < 130;

        /// Nobody lies in wait where the party wakes: who stands that close to the spot, with their whole pack, is away until the
        /// next visit. (A defeat would lead straight back into a battle.) A guardian stays where it is.
        public static Field Quiet(Field f)
        {
            Game.Breathe();
            var packs = new System.Collections.Generic.List<int>();
            foreach (Foe e in f.Map.Foes) if (e.Pack != 0 && Close(e, f.Player)) packs.Add(e.Pack);
            f.Map.Foes.RemoveAll(e => packs.Contains(e.Pack) || e.Pack == 0 && Close(e, f.Player));
            return f;
        }

        /// Beside this map's lantern (below it, if there is room), or -1: it has none.
        public static int ByLantern(Area a)
        {
            for (int i = 0; i < a.Deco.Length; i++) {
                if (a.Deco[i] != T.SAVE) continue;
                int x = i % a.W, y = i / a.W;
                if (Good(a, x, y + 1)) return Pack(x, y + 1);
                if (Good(a, x - 1, y)) return Pack(x - 1, y);
                if (Good(a, x + 1, y)) return Pack(x + 1, y);
                if (Good(a, x, y - 1)) return Pack(x, y - 1);
            }
            return -1;
        }

        /// The tile in this area, whatever the save knew; -1: nobody can rest there, so go home.
        /// Which lanterns there are depends on the difficulty, and that can be changed after the rest: then the lantern
        /// that Normal has (it is by the way in), or else Easy's.
        public static int Resolve(string area, int spot)
        {
            int at = Find(Area.Make(area), spot);
            Difficulty mode = Party.Mode;
            for (int m = (int)Difficulty.Normal; at < 0 && m >= (int)Difficulty.Easy; m--) {
                Party.Mode = (Difficulty)m;
                at = ByLantern(Area.Make(area));
            }
            Party.Mode = mode;
            return at;
        }

#if T_REST
        // ---- the test: rest everywhere, keep it on the card, load it, and see where everybody stands
        static int bad, places, tried;

        static bool[] Reach(Area a, int from)
        {
            var seen = new bool[a.W * a.H];
            var q = new System.Collections.Generic.Queue<int>();
            int first = from / 1024 * a.W + from % 1024;
            seen[first] = true;
            q.Enqueue(first);
            while (q.Count > 0) {
                int i = q.Dequeue();
                for (int d = 0; d < 4; d++) {
                    int x = i % a.W + Dir.DX[d], y = i / a.W + Dir.DY[d], n = y * a.W + x;
                    if (x < 0 || y < 0 || x >= a.W || y >= a.H || seen[n] || a.Solid[n] && !(a.Water[n] && Party.Is(Flag.Keel))) continue;
                    seen[n] = true;
                    q.Enqueue(n);
                }
            }
            return seen;
        }

        static void Wrong(string when, string area, int spot, string what)
        {
            bad++;
            if (bad < 30) Console.WriteLine($"{when} {Party.Mode} {area} {spot % 1024},{spot / 1024}: {what}");
        }

        static void At(string when, string area, int spot)
        {
            tried++;
            Difficulty kept = Party.Mode;
            var f = new Field(area, spot % 1024, spot / 1024, Dir.Up);
            Party.Rest(area, Under(f.Player));
            Party.Save(area, 0);
            Party.Rest("town", 5);
            Party.Load(0);
            Field w = Field.Wake(Party.AreaName, Party.AreaName == Party.Rested ? Party.RestSpot : -1);
            if (w.Map.Name != area || Under(w.Player) != spot) Wrong(when, area, spot, $"goes on in {w.Map.Name} at {(int)w.Player.X / 32},{(int)w.Player.Y / 32}");
            bool[] near = Reach(w.Map, spot);
            int room = 0;
            foreach (bool b in near) if (b) room++;
            if (room < 6) Wrong(when, area, spot, "shut in");
            foreach (Foe e in w.Map.Foes) if (Close(e, w.Player)) Wrong(when, area, spot, $"wakes beside {e.Info.Name}");
            // a save that does not know the spot (made before 2026-12-26), and a difficulty that was changed after the rest
            for (int m = 0; m < 3; m++) {
                Party.Mode = (Difficulty)m;
                w = Field.Wake(area, spot);
                if (w.Map.Name != area || Under(w.Player) != spot) Wrong(when, area, spot, $"from {kept}: goes on in {w.Map.Name} at {(int)w.Player.X / 32},{(int)w.Player.Y / 32}");
            }
            Party.Mode = kept;
            w = Field.Wake(area, -1);
            int old = Under(w.Player);
            if (w.Map.Name != area || !Good(w.Map, old % 1024, old / 1024) || !near[old / 1024 * w.Map.W + old % 1024]) Wrong(when, area, spot, $"an old save goes on in {w.Map.Name} at {old % 1024},{old / 1024}");
        }

        /// full: from every side of a lantern, not only the first.
        public static void Everywhere(string when, bool full)
        {
            for (int m = 0; m < 3; m++) {
                foreach (string name in Area.Names) {
                    Party.Mode = (Difficulty)m;
                    Area a = Area.Make(name);
                    for (int i = 0; i < a.Deco.Length; i++) {
                        if (a.Deco[i] != T.SAVE) continue;
                        places++;
                        int sides = 0;
                        for (int d = 0; d < 4; d++) {
                            int x = i % a.W + Dir.DX[d], y = i / a.W + Dir.DY[d];
                            if (Good(a, x, y) && (sides++ == 0 || full)) At(when, name, Pack(x, y));
                        }
                        if (sides == 0) Wrong(when, name, Pack(i % a.W, i / a.W), "nobody can touch this lantern");
                    }
                    if (name.StartsWith("inn")) { places++; At(when, name, Pack(8, 6)); At(when, name, Pack(7, 6)); }
                    if (name == "workshop") { places++; At(when, name, Pack(9, 7)); }
                    v32.GCCollect();
                }
            }
        }

        public static string Result() => bad == 0 ? $"everybody goes on where they rested ({places} places, {tried} rests)" : $"{bad} rests go wrong";
#endif
    }
}
