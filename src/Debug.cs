// Debug.cs -- starts the game in the middle of things, for tests: v32cs -DDEBUGSTART -DT_...
// (tests/play.sh uses them); nothing of this is in the cartridge otherwise.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
#if DEBUGSTART || T_BOT
    public static class Debug
    {
        /// The result of a test on the text screen, which nothing draws over any more.
        public static void Stop(string result)
        {
            Console.WriteLine(result);
            while (true) Time.EndFrame();
        }

        static void Tools(int n)
        {
            Party.Set(Flag.KeyTaken); Party.Set(Flag.BanditBeaten); Party.Set(Flag.TikJoined); Party.Set(Flag.GateOpen); Party.Set(Flag.Ram);
            if (n > 1) { Party.Set(Flag.Keel); Party.Set(Flag.MetIdris); }
            if (n > 2) { Party.Set(Flag.Lens); Party.Set(Flag.SealStar); }
            if (n > 3) { Party.Set(Flag.SealMoon); Party.Set(Flag.SealSun); Party.Set(Flag.SawDoor); Party.Set(Flag.MetSamira); Party.Set(Flag.Whistle); }
        }

        static void Grow(int level)
        {
            foreach (Hero h in Party.Members)
                while (h.Level < level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
            foreach (Hero h in Party.Members) { h.Weapon = h.Armor = Math.Min(level / 3, Items.BestTier); }
            Party.Gold = level * 100;
            Party.Bag[0] = Party.Bag[1] = Party.Bag[2] = Party.Bag[3] = 5;
        }

#if T_WORLD
        // ---- can the whole game be played through, and in which order do things come?
        class Seen { public Area A; public bool[] At; public int From; }
        static readonly Dictionary<string, Seen> world = new Dictionary<string, Seen>();
        static bool news;

        static bool Pass(Area a, int i)
        {
            int x = i % a.W, y = i / a.W;
            foreach (Prop p in a.Props) {
                if (p.X != x || (p.Y != y && !(p.Y + 1 == y && (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate)))) continue;
                if (p.Gone) return true;
                if (p.Kind == PropKind.Rock) return Party.Is(Flag.Ram);
                if (p.Kind == PropKind.Thorn) return Party.Is(Flag.Lens);
                if (p.Kind == PropKind.Plate) return true;
                if (p.Kind == PropKind.Block) return false;
            }
            return !a.Solid[i] || (a.Water[i] && Party.Is(Flag.Keel));
        }

        static void Visit(string name, int x, int y)
        {
            Seen s;
            if (!world.TryGetValue(name, out s)) {
                s = new Seen { A = Area.Make(name) };
                s.At = new bool[s.A.W * s.A.H];
                s.From = y * s.A.W + x;
                world[name] = s;
                Console.WriteLine($"  -> {name}");
            }
            if (!s.At[y * s.A.W + x]) { s.At[y * s.A.W + x] = true; news = true; }
        }

        static bool By(Seen s, int x, int y, int far)
        {
            for (int d = 0; d < 4; d++)
                for (int k = 1; k <= far; k++) {
                    int nx = x + Dir.DX[d] * k, ny = y + Dir.DY[d] * k;
                    if (nx >= 0 && ny >= 0 && nx < s.A.W && ny < s.A.H && s.At[ny * s.A.W + nx] && !s.A.Water[ny * s.A.W + nx]) return true;
                }
            return false;
        }

        static void Sweep(string name, Seen s)
        {
            Area a = s.A;
            var q = new Queue<int>();
            for (int i = 0; i < s.At.Length; i++) if (s.At[i]) q.Enqueue(i);
            while (q.Count > 0) {
                int at = q.Dequeue();
                for (int d = 0; d < 4; d++) {
                    int x = at % a.W + Dir.DX[d], y = at / a.W + Dir.DY[d], n = y * a.W + x;
                    if (x < 0 || y < 0 || x >= a.W || y >= a.H || s.At[n] || !Pass(a, n)) continue;
                    s.At[n] = true;
                    news = true;
                    q.Enqueue(n);
                }
            }
            foreach (Chest c in a.Chests) {
                if (Party.IsChest(c.Id) || !By(s, c.X, c.Y, 1)) continue;
                Party.SetChest(c.Id);
                news = true;
                if (c.Item >= Loot.Tool) { Party.Set((Flag)(c.Item - Loot.Tool)); Console.WriteLine($"{name}: {Quest.ToolName(Array.IndexOf(Quest.Tools, (Flag)(c.Item - Loot.Tool)))}"); }
                else if (c.Item == Loot.Key) { Party.Keys[a.Dungeon]++; }
            }
            bool lamps = a.Lamps.Count > 0, plates = false;
            foreach (Lamp l in a.Lamps) {
                if (!By(s, l.X, l.Y, 3) || (l.Crystal && !Party.Is(Flag.Lens))) lamps = false;
                else if (name == "cistern" && l == a.Lamps[0] && !Party.Is(Flag.TikJoined)) { Party.Join(2); Party.Set(Flag.TikJoined); news = true; Console.WriteLine("cistern: Tik"); }
            }
            foreach (Prop p in a.Props) if (p.Kind == PropKind.Plate) plates = true;
            foreach (Prop p in a.Props) if ((p.Kind == PropKind.Plate && !s.At[p.Y * a.W + p.X]) || (p.Kind == PropKind.Block && !By(s, p.X, p.Y, 1))) plates = false;
            if (name == "cistern" && lamps && !Party.Is(Flag.GateOpen)) { Party.Set(Flag.GateOpen); ((Cistern)a).OpenGate(); news = true; }
            foreach (Prop p in a.Props) {
                if (p.Gone) continue;
                if (p.Kind == PropKind.Gate && By(s, p.X, p.Y + 1, 1) | By(s, p.X, p.Y, 1) && (p.When == 'b' ? lamps : plates)) { a.Remove(p); news = true; }
                else if (p.Kind == PropKind.Lock && (By(s, p.X, p.Y, 1) || By(s, p.X, p.Y + 1, 1)) && Party.Keys[a.Dungeon] > 0) { Party.Keys[a.Dungeon]--; a.Remove(p); news = true; }
                else if (p.Kind == PropKind.Door && Party.Seals == 3 && By(s, p.X, p.Y, 1)) { p.Gone = true; Party.Set(Flag.SealsSet); ((Cistern)a).OpenDoor(); news = true; Console.WriteLine("the great door"); }
            }
            foreach (Foe e in a.Foes) {
                if (!s.At[(int)e.Y / 32 * a.W + (int)e.X / 32]) continue;
                Flag f = e.Kind == FoeKind.Bandit ? Flag.KeyTaken : e.Kind == FoeKind.Orrery ? Flag.SealStar : e.Kind == FoeKind.Serpent ? Flag.SealMoon : e.Kind == FoeKind.SunKing ? Flag.SealSun : e.Kind == FoeKind.Shade ? Flag.ShadeBeaten : Flag.MetElder;
                if (f == Flag.MetElder || Party.Is(f)) continue;
                Party.Set(f);
                news = true;
                Console.WriteLine($"{name}: beat {e.Info.Name}");
            }
            foreach (Warp w in a.Warps)
                for (int j = 0; j < w.H; j++)
                    for (int i = 0; i < w.W; i++)
                        if (s.At[(w.Y + j) * a.W + w.X + i] && (!w.Locked || Party.Is(w.Needs))) Visit(w.To, w.ToX, w.ToY);
        }

        static void World()
        {
            Visit("town", 21, 12);
            while (news) {
                news = false;
                var names = new List<string>();
                foreach (string n in world.Keys) names.Add(n);
                foreach (string n in names) Sweep(n, world[n]);
            }
            int bad = 0;
            foreach (string n in Area.Names) {
                if (!world.ContainsKey(n)) { Console.WriteLine($"{n} cannot be reached"); bad++; continue; }
                Seen s = world[n];
                foreach (Chest c in s.A.Chests) if (!Party.IsChest(c.Id)) { Console.WriteLine($"{n}: chest at {c.X},{c.Y} cannot be reached"); bad++; }
                foreach (Foe e in s.A.Foes) if (!s.At[(int)e.Y / 32 * s.A.W + (int)e.X / 32]) { Console.WriteLine($"{n}: {e.Info.Name} at {(int)e.X / 32},{(int)e.Y / 32} is walled in"); bad++; }
                foreach (Npc p in s.A.Npcs) if (!By(s, (int)p.X / 32, (int)p.Y / 32, 2)) { Console.WriteLine($"{n}: {p.Id} cannot be reached"); bad++; }
                foreach (Prop p in s.A.Props) if ((p.Kind == PropKind.Lock || p.Kind == PropKind.Gate) && !p.Gone) { Console.WriteLine($"{n}: no way to open {p.X},{p.Y}"); bad++; }
                foreach (Prop p in s.A.Props) if ((p.Kind == PropKind.Tablet || p.Kind == PropKind.Post) && !By(s, p.X, p.Y, 1)) { Console.WriteLine($"{n}: sign at {p.X},{p.Y} cannot be reached"); bad++; }
                foreach (Warp w in s.A.Warps) {
                    Seen t = world[w.To];
                    int i = w.ToY * t.A.W + w.ToX;
                    if (t.A.Solid[i] && !t.A.Water[i]) { Console.WriteLine($"{n}: the warp to {w.To} ends in a wall"); bad++; }
                    foreach (Warp v in t.A.Warps) if (w.ToX >= v.X && w.ToY >= v.Y && w.ToX < v.X + v.W && w.ToY < v.Y + v.H) { Console.WriteLine($"{n}: the warp to {w.To} lands on a warp"); bad++; }
                }
            }
            Stop(bad == 0 && Party.Is(Flag.ShadeBeaten) ? "the world is whole" : $"{bad} things in a wall");
        }
#endif
#if T_MAPS
        // every map, small, one after the other: 30 frames each
        class MapView : Scene
        {
            int t;
            Area a;
            public override void Update() { if (t % 30 == 0 && t / 30 < Area.Names.Length) a = Area.Make(Area.Names[t / 30]); t++; }
            void Layer(int[] m, int size)
            {
                Video.SelectTexture(TilesTex);
                Video.SetDrawingScale(size / 32f, size / 32f);
                for (int i = 0; i < m.Length; i++) {
                    if (m[i] < 0) continue;
                    Video.SelectRegion(m[i]);
                    Video.DrawRegionZoomedAt(i % a.W * size, i / a.W * size);
                }
            }
            public override void Draw()
            {
                Video.ClearScreen(0xFF402020);
                int size = Math.Min(640 / a.W, 340 / a.H);
                Layer(a.Ground, size); Layer(a.Deco, size); Layer(a.Over, size);
                foreach (Foe f in a.Foes) Video.FillRect((int)f.X * size / 32 - 2, (int)f.Y * size / 32 - 5, 5, 5, f.Pack == 0 ? 0xFF00FFFF : 0xFF0000FF);
                foreach (Npc n in a.Npcs) Video.FillRect((int)n.X * size / 32 - 2, (int)n.Y * size / 32 - 5, 5, 5, 0xFF00FF00);
                foreach (Warp w in a.Warps) Video.FillRect(w.X * size + 2, w.Y * size + 2, w.W * size - 4, w.H * size - 4, 0xFFFF00FF);
                Gfx.Text(400, 338, a.Name);
            }
        }
#endif

#if T_BALANCE
        /// Fights many battles without drawing them (Battle.Auto plays) and says how they went.
        static void Try(string name, int level, int tier, int friends, params FoeKind[] pack)
        {
            const int Times = 20;
            int won = 0, left = 0, frames = 0, vials = 0;
            for (int n = 0; n < Times; n++) {
                Party.NewGame();
                for (int i = 1; i < friends; i++) Party.Join(i);
                Grow(level);
                foreach (Hero h in Party.Members) { h.Weapon = h.Armor = tier; }
#if T_NORMAL
                Party.Mode = Difficulty.Normal;
#elif T_HARD
                Party.Mode = Difficulty.Hard;
#endif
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
#if T_WORLD
            World();
#elif T_MAPS
            Party.Set(Flag.SealStar); Party.Set(Flag.BanditBeaten);
            Game.Current = new MapView();
            Game.Current.Update();
#elif T_BEHIND
            // behind the guild: no feet may show on its roof
            Game.Current = new Field("town", 28, 23, Dir.Right);
#elif T_TOWN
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
            Tools(4);
            Grow(14);
            Game.Current = new Field("deep", 18, 40, Dir.Up);
#elif T_BOSS
            Party.Join(2);
            Tools(4);
            Party.Set(Flag.SealsSet);
            Grow(15);
            Game.Current = new Field("deep", 18, 12, Dir.Up);
#elif T_CANYON
            Party.Join(2);
            Tools(1);
            Grow(8);
            Game.Current = new Field("canyon", 2, 21, Dir.Right);
#elif T_CAMP
            Party.Join(2);
            Tools(1);
            Grow(8);
            Game.Current = new Field("canyon", 27, 22, Dir.Right);
#elif T_TOWER
            Party.Join(2);
            Tools(1);
            Grow(9);
            Game.Current = new Field("tower", 17, 26, Dir.Up);
#elif T_ORRERY
            Party.Join(2);
            Tools(2);
            Grow(10);
            Game.Current = new Field("orrery", 17, 28, Dir.Up);
#elif T_STAR
            Party.Join(2);
            Tools(2);
            Grow(10);
            Game.Current = new Field("orrery", 17, 9, Dir.Up);
#elif T_MARSH
            Party.Join(2);
            Tools(2);
            Grow(11);
            Game.Current = new Field("marsh", 61, 22, Dir.Left);
#elif T_VILLAGE
            Party.Join(2);
            Tools(2);
            Grow(11);
            Game.Current = new Field("marsh", 30, 22, Dir.Left);
#elif T_SHRINE
            Party.Join(2);
            Tools(2);
            Grow(11);
            Game.Current = new Field("shrine", 17, 20, Dir.Up);
#elif T_POOL
            Party.Join(2);
            Tools(3);
            Grow(12);
            Game.Current = new Field("pool", 20, 21, Dir.Up);
#elif T_MOON
            Party.Join(2);
            Tools(3);
            Grow(12);
            Game.Current = new Field("pool", 17, 9, Dir.Up);
#elif T_PALACE
            Party.Join(2);
            Tools(3);
            Grow(13);
            Game.Current = new Field("palace", 17, 22, Dir.Up);
#elif T_THRONE
            Party.Join(2);
            Tools(3);
            Grow(13);
            Game.Current = new Field("throne", 18, 21, Dir.Up);
#elif T_SUN
            Party.Join(2);
            Tools(3);
            Grow(13);
            Game.Current = new Field("throne", 17, 9, Dir.Up);
#elif T_DOOR
            Party.Join(2);
            Tools(4);
            Grow(14);
            Game.Current = new Field("cistern", 22, 7, Dir.Up);
#elif T_HOME
            Party.Join(2);
            Party.Set(Flag.ShadeBeaten);
            Game.Current = new Field("town", 21, 10, Dir.Up);
#elif T_BALANCE
#if !T_LATE
            Try("jackals", 1, 0, 2, FoeKind.Jackal, FoeKind.Jackal);
            for (int l = 2; l <= 4; l++) Try("ZAHIR", l, l / 4, 2, FoeKind.Bandit, FoeKind.Jackal, FoeKind.Jackal);
            Try("skel+bats", 4, 1, 2, FoeKind.Skel, FoeKind.Batty, FoeKind.Batty);
            Try("skel+wisps", 5, 1, 3, FoeKind.Skel, FoeKind.Wisp, FoeKind.Wisp);
#else
            Try("canyon 1", 7, 2, 3, FoeKind.EmberJelly, FoeKind.EmberJelly, FoeKind.StoneScorp);
            Try("red golem", 8, 2, 3, FoeKind.RedGolem, FoeKind.Vulture);
            Try("sentry", 8, 2, 3, FoeKind.Spider, FoeKind.Sentry, FoeKind.Spider);
            for (int l = 8; l <= 10; l++) Try("ORRERY", l, 2 + l / 10, 3, FoeKind.Orrery);
            Try("toads", 10, 3, 3, FoeKind.Toad, FoeKind.Toad, FoeKind.BogCobra);
            Try("croc", 10, 3, 3, FoeKind.Croc, FoeKind.Toad, FoeKind.Toad);
            for (int l = 10; l <= 12; l++) Try("SERPENT", l, 3, 3, FoeKind.Serpent);
            Try("bones", 12, 3, 3, FoeKind.GoldSkel, FoeKind.GoldSkel, FoeKind.Scarab);
            Try("royal mummy", 12, 4, 3, FoeKind.SandMummy, FoeKind.Imp, FoeKind.Imp);
            for (int l = 11; l <= 13; l++) Try("SUN KING", l, 4, 3, FoeKind.SunKing);
            Try("deep golem", 13, 4, 3, FoeKind.RedGolem, FoeKind.Imp, FoeKind.Imp);
            for (int l = 12; l <= 14; l++) Try("SHADE", l, 4 + l / 14, 3, FoeKind.Shade);
#endif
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
