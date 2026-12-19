// Debug.cs -- starts the game in the middle of things, for tests: v32cs -DDEBUGSTART -DT_...
// (tests/play.sh uses them); nothing of this is in the cartridge otherwise.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
#if DEBUGSTART
    static class Debug
    {
        /// The result of a test on the text screen, which nothing draws over any more.
        public static void Stop(string result)
        {
            Console.WriteLine(result);
            while (true) Time.EndFrame();
        }

        static void Grow(int level)
        {
            foreach (Hero h in Party.Members)
                while (h.Level < level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
            foreach (Hero h in Party.Members) { h.Weapon = level / 3; h.Armor = level / 3; }
            Party.Gold = level * 100;
            Party.Bag[0] = Party.Bag[1] = Party.Bag[2] = Party.Bag[3] = 5;
        }

#if T_PATHS
        static void Paths(string name, int x, int y)
        {
            Area a = Area.Make(name);
            var seen = new bool[a.W * a.H];
            var q = new Queue<int>();
            q.Enqueue(y * a.W + x);
            seen[y * a.W + x] = true;
            while (q.Count > 0) {
                int at = q.Dequeue();
                for (int d = 0; d < 4; d++) {
                    int nx = at % a.W + Dir.DX[d], ny = at / a.W + Dir.DY[d], n = ny * a.W + nx;
                    if (nx < 0 || ny < 0 || nx >= a.W || ny >= a.H || seen[n] || a.Solid[n]) continue;
                    seen[n] = true;
                    q.Enqueue(n);
                }
            }
            foreach (Chest c in a.Chests) Near(a, seen, c.X, c.Y, $"{name}: chest {c.Id}");
            foreach (Lamp l in a.Lamps) Near(a, seen, l.X, l.Y, name + ": lamp");
            foreach (Npc n in a.Npcs) Near(a, seen, (int)n.X / 32, (int)n.Y / 32, $"{name}: {n.Id}");
            foreach (Warp w in a.Warps) if (!seen[w.Y * a.W + w.X]) Console.WriteLine($"{name}: no way to the warp to {w.To}");
            foreach (Foe f in a.Foes) if (!seen[(int)f.Y / 32 * a.W + (int)f.X / 32]) Console.WriteLine($"{name}: {f.Info.Name} at {(int)f.X / 32},{(int)f.Y / 32} is walled in");
            foreach (Warp w in a.Warps) {
                Area b = Area.Make(w.To);
                if (b.Solid[w.ToY * b.W + w.ToX]) Console.WriteLine($"{name}: the warp to {w.To} ends in a wall");
            }
        }

        static void Near(Area a, bool[] seen, int x, int y, string what)
        {
            for (int d = 0; d < 4; d++)
                for (int far = 1; far < 3; far++) {
                    int nx = x + Dir.DX[d] * far, ny = y + Dir.DY[d] * far;
                    if (nx >= 0 && ny >= 0 && nx < a.W && ny < a.H && seen[ny * a.W + nx]) return;
                }
            Console.WriteLine($"{what} at {x},{y} cannot be reached");
        }
#endif

#if T_BALANCE
        /// Fights many battles without drawing them (Battle.Auto plays) and says how they went.
        static void Try(string name, int level, int tier, int friends, params FoeKind[] pack)
        {
            const int Times = 30;
            int won = 0, left = 0, frames = 0, vials = 0;
            for (int n = 0; n < Times; n++) {
                Party.NewGame();
                for (int i = 1; i < friends; i++) Party.Join(i);
                Grow(level);
                foreach (Hero h in Party.Members) { h.Weapon = h.Armor = tier; }
                Party.RestAll();
                Party.Bag[0] = 4; Party.Bag[1] = level > 4 ? 2 : 0; Party.Bag[2] = 1; Party.Bag[3] = level > 5 ? 1 : 0;
                var f = new Field("dunes", 26, 30, Dir.Right);
                f.Map.Foes.Clear();
                for (int i = 0; i < pack.Length; i++) f.Map.Foes.Add(new Foe(pack[i], f.Player.X + 90, f.Player.Y - 40 + i * 30, 77));
                f.StartFight(77, false);
                while (f.Fight != null && !f.Fight.Over) { Game.Frame++; frames++; f.Update(); }
                int hp = 0, max = 0;
                foreach (Hero h in Party.Members) { hp += h.Hp; max += h.MaxHp; }
                if (hp > 0) { won++; left += hp * 100 / max; }
                vials += 4 - Party.Bag[0];
                v32.GCCollect();
            }
            Console.WriteLine($"{name} L{level} g{tier}: {won * 100 / Times}% hp {(won > 0 ? left / won : 0)}% {frames / Times / 60}s v{vials * 10 / Times}");
        }
#endif

        public static void Start()
        {
#if T_SPANISH
            Lang.Es = true;
#endif
            Party.NewGame();
            Party.Join(1);
            Party.Set(Flag.MetElder);
            Party.Set(Flag.NoorJoined);
#if T_TOWN
            Game.Current = new Field("town", 21, 12, Dir.Down);
#elif T_TALK
            // beside the camel driver, who has one thing to say
            Game.Current = new Field("town", 29, 11, Dir.Up);
#elif T_INN
            Grow(3);
            Game.Current = new Field("inn", 9, 6, Dir.Right);
#elif T_SHOP
            Grow(3);
            Game.Current = new Field("shop", 7, 6, Dir.Up);
#elif T_GUILD
            Grow(3);
            Game.Current = new Field("guild", 7, 6, Dir.Up);
#elif T_DUNES
            Game.Current = new Field("dunes", 31, 2, Dir.Down);
#elif T_FALL
            // too weak for the bandits: the party falls, and wakes at the inn
            foreach (Hero h in Party.Members) h.Hp = 1;
            Party.Gold = 100;
            Game.Current = new Field("dunes", 50, 21, Dir.Up);
#elif T_PACK
            Grow(2);
            Game.Current = new Field("dunes", 22, 16, Dir.Down);
#elif T_BANDIT
            Grow(4);
            Game.Current = new Field("dunes", 50, 21, Dir.Up);
#elif T_CISTERN
            Grow(5);
            Party.Set(Flag.KeyTaken);
            Game.Current = new Field("cistern", 22, 36, Dir.Up);
#elif T_TIK
            Grow(5);
            Game.Current = new Field("cistern", 6, 22, Dir.Up);
#elif T_DEEP
            Party.Join(2);
            Grow(7);
            Game.Current = new Field("deep", 18, 40, Dir.Up);
#elif T_BOSS
            Party.Join(2);
            Grow(7);
            Game.Current = new Field("deep", 18, 12, Dir.Up);
#elif T_HOME
            Party.Join(2);
            Party.Set(Flag.ShadeBeaten);
            Game.Current = new Field("town", 21, 10, Dir.Up);
#elif T_PATHS
            // everything on every map can be walked to
            Party.Join(2);
            Party.Set(Flag.GateOpen);
            string[] names = { "town", "inn", "shop", "guild", "dunes", "cistern", "deep" };
            int[] from = { 21, 12, 7, 8, 7, 8, 7, 8, 31, 2, 22, 36, 18, 40 };
            for (int i = 0; i < names.Length; i++) Paths(names[i], from[i * 2], from[i * 2 + 1]);
            Console.WriteLine("paths checked");
            while (true) Time.EndFrame();
#elif T_BALANCE
            for (int l = 1; l <= 3; l++) Try("jelly2+scorp", l, 0, 2, FoeKind.Jelly, FoeKind.Jelly, FoeKind.Scorp);
            for (int l = 1; l <= 3; l++) Try("2 jackals", l, 0, 2, FoeKind.Jackal, FoeKind.Jackal);
            for (int l = 2; l <= 4; l++) Try("ZAHIR", l, l / 3, 2, FoeKind.Bandit, FoeKind.Jackal, FoeKind.Jackal);
            Try("ZAHIR", 3, 0, 2, FoeKind.Bandit, FoeKind.Jackal, FoeKind.Jackal);
            for (int l = 3; l <= 4; l++) Try("scorp2+cobra", l, 1, 2, FoeKind.Scorp, FoeKind.Scorp, FoeKind.Cobra);
            for (int l = 4; l <= 5; l++) Try("skel+bat2", l, 1, 2, FoeKind.Skel, FoeKind.Batty, FoeKind.Batty);
            for (int l = 4; l <= 5; l++) Try("skel+wisp2", l, 1, 3, FoeKind.Skel, FoeKind.Wisp, FoeKind.Wisp);
            for (int l = 5; l <= 7; l++) Try("mummy", l, 2, 3, FoeKind.Mummy, FoeKind.Skel, FoeKind.Skel);
            for (int l = 5; l <= 7; l++) Try("golem", l, 2, 3, FoeKind.Golem, FoeKind.Wisp, FoeKind.Wisp);
            for (int l = 6; l <= 8; l++) Try("SHADE", l, 2, 3, FoeKind.Shade);
            Console.WriteLine("balance done");
            while (true) Time.EndFrame();
#elif T_CRASH
            // proves that tests/play.sh would see one
            Game.Current = new Field("nowhere", 1, 1, 0);
#elif T_GC
            // what a collection costs with the biggest map loaded
            Party.Join(2);
            Game.Current = new Field("dunes", 31, 2, Dir.Down);
            for (int i = 0; i < 3; i++) {
                int used = v32.HeapUsed();
                Time.EndFrame();
                int f = Time.FrameCounter(), c = Time.CycleCounter();
                v32.GCCollect();
                c = Time.CycleCounter() - c + (Time.FrameCounter() - f) * 250000;
                Console.WriteLine($"collection {i}: {used} words before, {v32.HeapUsed()} after, {c} cycles");
            }
            while (true) Time.EndFrame();
#elif T_END
            Game.Current = new EndScene();
#endif
        }
    }
#endif
}
