// Debug.cs -- starts the game in the middle of things, for tests: v32csharp -DDEBUGSTART -DT_... (tests/play.sh uses them);
// nothing of this is in the cartridge otherwise. Scenes to look at: T_AT_x starts on a map at a point of the story, T_MAPS
// shows every map small. Tests that end with a line on the text screen: T_WORLD, T_BALANCE, T_CRASH, T_SAVED.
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

#if T_LOOK
        // what the map page's look round costs while one walks: the dearest frame, on every floor, from every third tile
        static void LookRound()
        {
            int worst = 0;
            foreach (string name in Floors.All) {
                Area a = Area.Make(name);
                int most = 0, mx = 0, my = 0;
                for (int i = 0; i < a.W * a.H; i += 3) {
                    if (a.Solid[i]) continue;
                    int x = i % a.W, y = i / a.W;
                    for (int n = 0; n < 16; n++) {
                        Time.EndFrame();
                        Game.Frame = n;
                        int f = Time.FrameCounter(), c = Time.CycleCounter();
                        Floors.Watch(a, x, y);
                        c = Time.CycleCounter() - c + (Time.FrameCounter() - f) * 250000;
                        if (c > most) { most = c; mx = x; my = y; }
                    }
                    if (Floors.Watching) Stop($"{name} at {x},{y}: 16 frames are not enough to look round");
                }
                Console.WriteLine($"{name}: {most} cycles at {mx},{my}, {a.Props.Count} props");
                if (most > worst) worst = most;
                v32.GCCollect();
            }
            Stop(worst < 25000 ? "looking round costs little" : $"looking round costs {worst} cycles in one frame");
        }
#endif

        static void Grow(int level)
        {
            foreach (Hero h in Party.Members) while (h.Level < level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
        }

        static void Did(params Flag[] flags) { foreach (Flag f in flags) Party.Set(f); }

#if T_WORLD
        // ---- can the chapter be played through, and in which order do things come?
        class Seen { public Area A; public bool[] At; }
        static readonly Dictionary<string, Seen> world = new Dictionary<string, Seen>();
        static bool news;

        static void News(string s) { news = true; Console.WriteLine(s); }

        static void Visit(string name, int x, int y)
        {
            if (!world.ContainsKey(name)) {
                Area a = Area.Make(name);
                world[name] = new Seen { A = a, At = new bool[a.W * a.H] };
                News($"  -> {name}");
            }
            Seen s = world[name];
            if (s.A.Solid[y * s.A.W + x]) Stop($"the way into {name} at {x},{y} ends in a wall");
            if (!s.At[y * s.A.W + x]) { s.At[y * s.A.W + x] = true; news = true; }
        }

        static bool By(Seen s, int x, int y)
        {
            for (int d = 0; d < 4; d++) {
                int nx = x + Dir.DX[d], ny = y + Dir.DY[d];
                if (nx >= 0 && ny >= 0 && nx < s.A.W && ny < s.A.H && s.At[ny * s.A.W + nx]) return true;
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
                    if (x < 0 || y < 0 || x >= a.W || y >= a.H || s.At[n] || a.Solid[n]) continue;
                    s.At[n] = true;
                    news = true;
                    q.Enqueue(n);
                }
            }
            foreach (Chest c in a.Chests)
                if (!Party.IsChest(c.Id) && By(s, c.X, c.Y)) { Party.SetChest(c.Id); news = true; if (c.Item >= Loot.Tool) { Party.Set((Flag)(c.Item - Loot.Tool)); News($"{name}: {(Flag)(c.Item - Loot.Tool) == Flag.NightBall}"); } if (c.Item == Loot.Key) Party.Keys[a.Dungeon]++; }
            bool lamps = a.Lamps.Count > 0, plates = false;
            foreach (Lamp l in a.Lamps) if (!By(s, l.X, l.Y) || l.Crystal && !Party.Is(Flag.Lens)) lamps = false;
            foreach (Prop p in a.Props) if (p.Kind == PropKind.Plate) plates = true;
            foreach (Prop p in a.Props) if ((p.Kind == PropKind.Plate && !s.At[p.Y * a.W + p.X]) || (p.Kind == PropKind.Block && !By(s, p.X, p.Y))) plates = false;
            foreach (Prop p in a.Props) {
                if (p.Gone) continue;
                bool near = By(s, p.X, p.Y) || By(s, p.X, p.Y + 1);
                if (p.Kind == PropKind.Gate && near && (p.When == 'b' ? lamps : p.When == 'o' ? plates : Party.Is(Flag.ZeroBeaten))) { a.Remove(p); News($"{name}: gate {p.When}"); }
                else if (near && (p.Kind == PropKind.Rock && Party.Is(Flag.Ram) || p.Kind == PropKind.Thorn && Party.Is(Flag.Lens))) { a.Remove(p); news = true; }
                else if (p.Kind == PropKind.Lock && near && Party.Keys[a.Dungeon] > 0) { Party.Keys[a.Dungeon]--; a.Remove(p); News($"{name}: lock"); }
                else if (p.Kind == PropKind.Note && By(s, p.X, p.Y)) {
                    if (name == "dunes" && Party.Is(Flag.MetDalila) && !Party.Is(Flag.SandTaken)) { Did(Flag.WhiteSand, Flag.SandTaken); News("dunes: the white sand"); }
                    if (name == "town" && p.Id == 2 && Party.Is(Flag.EyesDone) && !Party.Is(Flag.FlameTaken)) { Did(Flag.HomeFlame, Flag.FlameTaken); News("town: the flame"); }
                }
            }
            if (name == "workshop" && !Party.Is(Flag.MetDalila) && By(s, 12, 5)) { Party.Set(Flag.MetDalila); News("workshop: Dalila asks for sand"); }
            if (name == "workshop" && Party.Is(Flag.SandTaken) && !Party.Is(Flag.EyesDone)) { Party.Set(Flag.EyesDone); News("workshop: the eyes"); }
            foreach (Foe e in a.Foes) if (e.Kind == FoeKind.NumberZero && s.At[(int)(e.Y - 4) / 32 * a.W + (int)e.X / 32] && !Party.Is(Flag.ZeroBeaten)) { Party.Set(Flag.ZeroBeaten); News("cellar2: Number Zero"); }
            foreach (Npc n in a.Npcs) if (n.Id == "tik" && By(s, (int)n.X / 32, (int)(n.Y - 4) / 32) && !Party.Is(Flag.TikWoke)) { Party.Set(Flag.TikWoke); News("cellar2: Tik"); }
            // chapter two, as it happens to whoever walks there
            if (name == "workshop" && Party.Is(Flag.TikWoke) && !Party.Is(Flag.Summoned)) { Did(Flag.OmarCame, Flag.ChapterDone, Flag.Summoned); News("workshop: chapter two"); }
            if (name == "hall" && !Party.Is(Flag.DinnerDone) && lamps) { Did(Flag.StarKey, Flag.DinnerDone); News("hall: dinner"); }
            if (name == "workshop" && Party.Is(Flag.DinnerDone) && !Party.Is(Flag.Lens)) { Did(Flag.Lens, Flag.Ram); News("workshop: the lens and the head"); }
            if (name == "startop" && !Party.Is(Flag.NightBack) && s.At[12 * a.W + 17]) { Party.Set(Flag.NightBack); News("startop: the night is back"); }
            // chapter three: the cart, the mine, the wood
            if (name == "workshop" && Party.Is(Flag.NightBack) && !Party.Is(Flag.CartReady)) { Did(Flag.Reported, Flag.StoneLaid, Flag.Chapter2Done, Flag.CartReady); world.Remove("town"); Visit("town", 14, 8); News("workshop: chapter three"); }
            foreach (Npc n in a.Npcs) if (n.Id == "omar" && Party.Is(Flag.CartReady) && By(s, (int)n.X / 32, (int)(n.Y - 4) / 32)) {
                if (name == "town") Visit("hills", 12, 31);
                if (name == "hills") Visit("town", 29, 27);
                if (Party.Is(Flag.MineShut)) Visit("wood", 14, 5);
            }
            if (name == "galleries" && !Party.Is(Flag.Pumped) && lamps) { Did(Flag.Pumped, Flag.SeenDry); world.Remove(name); Visit(name, 21, 29); News("galleries: the pump runs"); return; }
            if (name == "vein" && !Party.Is(Flag.WardenDown) && s.At[8 * a.W + 17]) { Did(Flag.WardenDown, Flag.StarIron); News("vein: the warden, and the star iron"); }
            if (name == "hills" && Party.Is(Flag.StarIron) && !Party.Is(Flag.MineShut) && By(s, 40, 10)) {
                foreach (string m in new[] { "hills", "mine", "galleries", "vein" }) foreach (Chest c in world[m].A.Chests) if (!Party.IsChest(c.Id)) { Console.WriteLine($"{m}: the chest at {c.X},{c.Y} is left when the mine is shut"); }
                Did(Flag.Axe, Flag.MineShut); News("hills: the axe; the mine is shut");
            }
            if (name == "heart" && !Party.Is(Flag.FortyCut)) {
                int red = 0;
                foreach (Prop p in a.Props) if (p.Kind == PropKind.Tree && By(s, p.X, p.Y)) red++;
                if (red == 40) { foreach (Chest c in world["wood"].A.Chests) if (!Party.IsChest(c.Id)) Console.WriteLine($"wood: the chest at {c.X},{c.Y} is not reached before the cutting");
                    Did(Flag.SeenHeart, Flag.FortyCut); world.Remove("wood"); world.Remove("heart"); Visit("heart", 17, 27); News("heart: forty trees"); return; }
            }
            if (name == "wood" && Party.Is(Flag.FortyCut) && !Party.Is(Flag.Chapter3Done) && By(s, 13, 4)) { Party.Set(Flag.Chapter3Done); News("wood: out again, and home"); }
            foreach (Warp w in a.Warps)
                for (int j = 0; j < w.H; j++)
                    for (int i = 0; i < w.W; i++)
                        if (s.At[(w.Y + j) * a.W + w.X + i] && (!w.Locked || Party.Is(w.Needs))) Visit(w.To, w.ToX, w.ToY);
        }

        static void World()
        {
            Did(Flag.Woke);
            Visit("workshop", 7, 7);
            while (news) {
                news = false;
                var names = new List<string>();
                foreach (string n in world.Keys) names.Add(n);
                foreach (string n in names) if (world.ContainsKey(n)) Sweep(n, world[n]);
            }
            int bad = 0;
            foreach (string name in Area.Names) {
                if (!world.ContainsKey(name)) { Console.WriteLine($"{name} cannot be reached"); bad++; continue; }
                Seen s = world[name];
                Area a = s.A;
                foreach (Chest c in a.Chests) if (!Party.IsChest(c.Id)) { Console.WriteLine($"{name}: the chest at {c.X},{c.Y} cannot be reached"); bad++; }
                foreach (Prop p in a.Props) if (p.Kind != PropKind.Plate && !p.Gone && !By(s, p.X, p.Y)) { Console.WriteLine($"{name}: {p.Kind} at {p.X},{p.Y} cannot be reached"); bad++; }
                foreach (Foe f in a.Foes) if (!s.At[(int)(f.Y - 4) / 32 * a.W + (int)f.X / 32]) { Console.WriteLine($"{name}: {f.Info.Name} at {(int)f.X / 32},{(int)f.Y / 32} is walled in"); bad++; }
                foreach (Npc n in a.Npcs) {
                    int x = (int)n.X / 32, y = (int)(n.Y - 4) / 32;
                    bool ok = false;
                    for (int d = -2; d <= 2; d++) if (y + d >= 0 && y + d < a.H && s.At[(y + d) * a.W + x]) ok = true;
                    if (!ok && !By(s, x, y)) { Console.WriteLine($"{name}: {n.Id} cannot be reached"); bad++; }
                }
            }
            // nobody may stand so near an arrival that they attack whoever comes through the door
            foreach (Seen s in world.Values)
                foreach (Warp w in s.A.Warps)
                    foreach (Foe f in world[w.To].A.Foes) {
                        float dx = f.X - (w.ToX * 32 + 16), dy = f.Y - (w.ToY * 32 + 28);
                        if (!f.IsBoss && Math.Sqrt(dx * dx + dy * dy) < 130) { Console.WriteLine($"{w.To}: {f.Info.Name} is too near the door from {s.A.Name}"); bad++; }
                    }
            if (!Party.Is(Flag.NightBack)) { Console.WriteLine("there is no way to the top of the tower"); bad++; }
            if (!Party.Is(Flag.Chapter3Done)) { Console.WriteLine("there is no way to the end of chapter three"); bad++; }
            if (!Party.Is(Flag.TikWoke)) { Console.WriteLine("there is no way to number seven"); bad++; }
            Stop(bad == 0 ? "the world is whole" : $"{bad} things are wrong");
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
        static void Try(string name, int level, int tier, params FoeKind[] pack)
        {
            const int Times = 20;
            foreach (Difficulty mode in new[] { Difficulty.Easy, Difficulty.Normal, Difficulty.Hard }) {
                int won = 0, left = 0, frames = 0, vials = 0;
                for (int n = 0; n < Times; n++) {
                    Party.NewGame();
                    Party.Join(1);
                    if (level > 6) Party.Join(2);
                    Grow(level);
                    foreach (Hero h in Party.Members) { h.Weapon = h.Armor = tier; }
                    Party.Mode = mode;
                    Party.RestAll();
                    Party.Bag[0] = 5;
                    var f = new Field("dunes", 24, 24, Dir.Right);
                    f.Map.Foes.Clear();
                    for (int i = 0; i < pack.Length; i++) f.Map.Foes.Add(new Foe(pack[i], f.Player.X + 90, f.Player.Y - 40 + i * 30, 77));
                    f.StartFight(77, false);
                    while (f.Fight != null && !f.Fight.Over) { Game.Frame++; frames++; f.Update(); }
                    int hp = 0, max = 0;
                    foreach (Hero h in Party.Members) { hp += h.Hp; max += h.MaxHp; }
                    if (hp > 0) { won++; left += hp * 100 / max; }
                    vials += 5 - Party.Bag[0];
                    v32.GCCollect();
                }
                Console.WriteLine($"{name} L{level} g{tier} {mode}: {won * 100 / Times}% hp {(won > 0 ? left / won : 0)}% {frames / Times / 60}s v{vials * 10 / Times}");
            }
        }
#endif

#if T_ON
        static void On()
        {
#if T_DINNER
            Party.NewGame();
#else
            Chapters.Start(2);
#endif
            Did(Flag.Lens, Flag.Ram, Flag.SeenStar, Flag.NightBall);
            foreach (Hero h in Party.Members) h.Weapon = h.Armor = 2;
            Grow(10);
#if T_REPORT || T_STONE || T_LETTER
            Did(Flag.NightBack);
#endif
#if T_STONE || T_LETTER
            Did(Flag.Reported);
#endif
#if T_DINNER
            Chapters.Start(1);
            Party.Set(Flag.Summoned);
            Game.Current = new Field("hall", 13, 16, Dir.Up);
#elif T_COURT
            Game.Current = new Field("court", 37, 13, Dir.Left);
#elif T_HALL || T_REPORT
            Game.Current = new Field("hall", 13, 16, Dir.Up);
#elif T_TOP
            Game.Current = new Field("startop", 17, 14, Dir.Up);
#elif T_STAR1
            Game.Current = new Field("star1", 18, 23, Dir.Up);
#elif T_STAR2
            Game.Current = new Field("star2", 17, 21, Dir.Up);
#elif T_ROAD
            Game.Current = new Field("road", 31, 29, Dir.Up);
#elif T_STONE
            Game.Current = new Field("town", 20, 10, Dir.Up);
#elif T_LETTER
            Did(Flag.StoneLaid);
            Game.Current = new Field("workshop", 9, 7, Dir.Up);
#endif
        }
#endif

#if T_THREE
        static void Three()
        {
            Chapters.Start(4);
#if T_HILLS || T_FORGE || T_SHUT || T_MINE || T_VEIN
            for (Flag f = Flag.SeenHills; f <= Flag.MineShut; f++) Party.Unset(f);
            Did(Flag.CartReady);
#endif
#if T_FORGE || T_SHUT
            Did(Flag.SeenHills, Flag.MetBashir, Flag.SeenMine, Flag.WardenDown, Flag.StarIron);
#endif
#if T_HILLS
            Game.Current = new Field("hills", 12, 31, Dir.Up);
#elif T_FORGE
            Game.Current = new Field("hills", 40, 12, Dir.Up);
#elif T_SHUT
            Did(Flag.Axe);
            Game.Current = new Field("hills", 45, 11, Dir.Up);
#elif T_MINE
            for (int n = 13 * Party.PerMap; n < 16 * Party.PerMap; n++) Party.Undo(n);
            Game.Current = new Field("mine", 27, 13, Dir.Up);
#elif T_VEIN
            Did(Flag.SeenMine);
            Game.Current = new Field("vein", 17, 11, Dir.Up);
#elif T_HEART
            Did(Flag.SeenWood);
            Game.Current = new Field("heart", 17, 27, Dir.Up);
#elif T_BACK
            Did(Flag.SeenWood, Flag.SeenHeart, Flag.FortyCut);
            Game.Current = new Field("wood", 41, 29, Dir.Up);
#elif T_NIGHT
            Did(Flag.SeenWood, Flag.SeenHeart, Flag.FortyCut, Flag.HeardLie);
            Game.Current = new Field("workshop", 9, 9, Dir.Up);
#endif
        }
#endif

        public static void Start()
        {
#if T_SPANISH
            Lang.Now = 1;
#elif T_FRENCH
            Lang.Now = 2;
#endif
            Party.NewGame();
            Party.Mode = Difficulty.Normal;
#if T_CH1
            Game.Current = Chapters.Start(1);
#elif T_CH2
            Game.Current = Chapters.Start(2);
#elif T_CH3
            Game.Current = Chapters.Start(3);
#elif T_CH4
            Game.Current = Chapters.Start(4);
#elif T_THREE && !T_BALANCE
            // T_THREE with T_HILLS, T_FORGE, T_SHUT, T_MINE, T_VEIN, T_HEART, T_BACK, T_NIGHT: a place of chapter three
            Three();
#elif T_ON
            // T_ON with T_DINNER, T_COURT, T_HALL, T_TOP, T_REPORT, T_STONE, T_LETTER, T_STAR1, T_STAR2, T_ROAD: a place of chapter two
            On();
#elif T_LOOK
            LookRound();
#elif T_CRASH
            Game.Current = new Field("nowhere", 1, 1, 0);
#elif T_MAPS
            Did(Flag.Woke);
            Game.Current = new MapView();
#elif T_OPENING
            Game.Current = Story.Begin();
#elif T_END
            Game.Current = new EndScene();
#else
            Party.Join(1);
            Did(Flag.Woke, Flag.SeenTown);
#if T_WORLD
            World();
#elif T_BALANCE
#if T_THREE
            Try("spiders", 11, 2, FoeKind.OreSpider, FoeKind.OreSpider);
            Try("coal", 11, 2, FoeKind.CoalGolem, FoeKind.GloomBat, FoeKind.OreSpider);
            Try("cinders", 11, 2, FoeKind.Cinder, FoeKind.Cinder, FoeKind.OreSpider);
            Try("WARDEN", 12, 2, FoeKind.Warden);
            Try("WARDEN", 12, 3, FoeKind.Warden);
            Try("wood", 12, 3, FoeKind.Toad, FoeKind.Glow, FoeKind.Glow);
            Try("roots", 13, 3, FoeKind.MossGolem, FoeKind.MossGolem, FoeKind.Toad);
            Try("ambush", 13, 3, FoeKind.MossGolem, FoeKind.Toad, FoeKind.Toad);
            Stop("measured");
#endif
            Try("the pit", 2, 0, FoeKind.Scorp, FoeKind.GlassScorp, FoeKind.Scorp);
            Try("ZERO", 5, 1, FoeKind.NumberZero);
            Try("road", 7, 1, FoeKind.Dust, FoeKind.Vulture, FoeKind.Vulture);
            Try("scarabs", 7, 1, FoeKind.Scarab, FoeKind.Scarab, FoeKind.Dust);
            Try("sentry", 8, 1, FoeKind.Sentry, FoeKind.Moth, FoeKind.Spider);
            Try("dark", 9, 2, FoeKind.Imp, FoeKind.Imp, FoeKind.Sentry);
            Try("ORRERY", 9, 1, FoeKind.Orrery);
            Try("ORRERY", 10, 2, FoeKind.Orrery);
            Stop("the battles are fought");
#endif
#if T_AT_EYES || T_AT_WINDOW || T_AT_CELLAR || T_AT_ZERO || T_AT_TIK || T_AT_UPSTAIRS || T_AT_DUNES || T_SAVED || T_FALL
            Did(Flag.MetDalila, Flag.OneHolds);
#endif
#if T_AT_EYES || T_AT_WINDOW || T_AT_CELLAR || T_AT_ZERO || T_AT_TIK || T_AT_UPSTAIRS || T_SAVED
            Did(Flag.WhiteSand, Flag.SandTaken);
#endif
#if T_AT_WINDOW || T_AT_CELLAR || T_AT_ZERO || T_AT_TIK || T_AT_UPSTAIRS || T_SAVED
            Did(Flag.EyesDone, Flag.GlassEyes);
            Grow(5);
#endif
#if T_AT_CELLAR || T_AT_ZERO || T_AT_TIK || T_AT_UPSTAIRS
            Did(Flag.FlameTaken, Flag.HomeFlame);
#endif
#if T_AT_TIK || T_AT_UPSTAIRS
            Did(Flag.ZeroBeaten, Flag.SeenDeep);
            Party.SetDone(5 * Party.PerMap);
#endif
#if T_STAIRS
            // a pack at the foot of the stairs, fought from the last step and won: nobody is sent up again (and the test
            // wins it standing on the stair itself, whatever Battle.Place says)
            Did(Flag.SeenDeep, Flag.SeenCellar, Flag.FlameTaken);
            var sf = new Field("cellar2", 17, 23, Dir.Up);
            Game.Current = sf;
            sf.Map.Foes.Clear();
            sf.Map.Foes.Add(new Foe(FoeKind.Bat, 18 * 32 + 16, 23 * 32 + 28, 7));
            sf.Player.Y += 32;
            sf.StartFight(7, false);
            bool onStair = false;
            for (int i = 0; i < 6000 && sf.Fight != null; i++) { Game.Frame++; foreach (Actor a in sf.Walkers) if (!a.Walking && sf.Map.WayOut((int)a.X / 32, (int)(a.Y - 5) / 32) && i > 60) onStair = true; sf.Update(); }
            sf.Player.X = 17 * 32 + 16; sf.Player.Y = 24 * 32 + 20;
            sf.WonOnStair();
            for (int i = 0; i < 200; i++) { Game.Frame++; sf.Update(); }
            Stop(sf.Map.Name == "cellar2" && !Game.Fading && !onStair ? "the stairs wait" : $"the stairs took them to {sf.Map.Name}, stood on: {onStair}");
#endif
#if T_AT_WINDOW
            Game.Current = new Field("town", 6, 17, Dir.Up);
#elif T_AT_CELLAR
            Game.Current = new Field("cellar", 5, 5, Dir.Down);
#elif T_AT_ZERO
            Did(Flag.SeenDeep);
            Game.Current = new Field("cellar2", 17, 20, Dir.Up);
#elif T_AT_TIK
            Game.Current = new Field("cellar2", 16, 7, Dir.Up);
#elif T_AT_UPSTAIRS
            Party.Join(2);
            Did(Flag.TikWoke);
            Game.Current = new Field("workshop", 13, 5, Dir.Left);
#elif T_AT_DUNES
            Game.Current = new Field("dunes", 24, 3, Dir.Down);
#elif T_AT_TOWN
            Party.All[0].Joined = true;
            Game.Current = new Field("town", 20, 10, Dir.Down);
#elif T_PAUSE
            // a battle, with the menu open: does the collector ever hold a frame up?
            Chapters.Start(4);
            var pf = new Field("dunes", 24, 6, Dir.Down);
            pf.Run(null);
            Game.Current = pf;
            pf.Map.Foes.Clear();
            for (int i = 0; i < 3; i++) pf.Map.Foes.Add(new Foe(FoeKind.Vulture, pf.Player.X + 90 + i % 2 * 40, pf.Player.Y - 40 + i * 40, 7));
            pf.StartFight(7, true);
            Waits.Watch(9000);
#elif T_KO || T_ARROWS
            // T_KO: a battle that two of the party come to on their backs. T_ARROWS: one to look at the arrows in
            Chapters.Start(4);
            var kf = new Field("dunes", 24, 6, Dir.Down);
            Game.Current = kf;
            kf.Map.Foes.Clear();
            for (int i = 0; i < 3; i++) kf.Map.Foes.Add(new Foe(FoeKind.Vulture, kf.Player.X + 90 + i % 2 * 40, kf.Player.Y - 40 + i * 40, 7));
#if T_KO
            Party.Members[0].Hp = Party.Members[1].Hp = 0;
#endif
            kf.StartFight(7, false);
#if T_KO
            for (int i = 0; i < 90; i++) { Game.Frame++; kf.Update(); }
            Stop(kf.Fight != null && kf.Fight.FallenLie() ? "the fallen lie" : "somebody stands who should lie, or lies who should stand");
#endif
#elif T_PLACES
            // every battle from every spot it can begin on: has everybody a place? (../engine/Places.cs)
            Party.Join(2);
            Places.Look("new", Area.Names);
            for (int c = 1; c < Chapters.Count; c++) { Party.NewGame(); Chapters.Start(c); Places.Look($"start {c}", Area.Names); }
            Stop(Places.Result());
#elif T_REST
            Chapters.Start(0); Checkpoint.Everywhere("chapter one", false);
            for (int c = 1; c < Chapters.Count; c++) {
                Party.NewGame();
                Chapters.Start(c);
                Checkpoint.Everywhere($"start {c}", c > 2);
            }
            Party.Set(Flag.Pumped); Party.Set(Flag.FortyCut);
            Checkpoint.Everywhere("the wood cut", true);
            // rested in the mine, and then its door was shut for good: not behind it (Story3.ShutMine)
            Stop(Checkpoint.Result());
#elif T_FALL
            Party.Gold = 90;
            Game.Current = new Field("dunes", 24, 3, Dir.Down);
            foreach (Hero h in Party.Members) h.Hp = 0;
            Field.Now.Run(Story.Fallen(Field.Now));
#elif T_SLOTS
            // the four slots (../engine/Slots.cs)
            Stop(Slots.Try("workshop"));
#elif T_ROD_PACKS
            // the rod's spark: does it begin a battle with a pack, on Hard, Normal, Easy? (the first foe of the road)
            var kr = new Field("road", 24, 3, Dir.Down);
            string began = "";
            int pack = 0;
            while (kr.Map.Foes[pack].Pack == 0 || kr.Map.Foes[pack].IsGuardian || kr.Map.Foes[pack].Info.Stays) pack++;
            for (int m = 2; m >= 0; m--) {
                Party.Mode = (Difficulty)m;
                began += $" {m} {(kr.StartFight(kr.Map.Foes[pack].Pack, true, fromRod: true) ? "yes" : "no")}";
            }
            Stop("a spark begins a battle, by difficulty:" + began);
#elif T_WAITS && !T_SLOTPAGE
            // no WAIT is missed at any door, nor in saving, loading and going on (../engine/Waits.cs)
            Game.Current = Waits.Start();
#elif T_SLOTPAGE
            // ... and their page, with the pad: at a lantern, with a new story and no slot free
            Slots.Try("workshop");
            Party.NewGame();
            Party.Gold = 4321;
            Game.Current = new Field("workshop", 9, 7, Dir.Up);
            Field.Now.Run(Slots.TryPage(Field.Now));
#elif T_SLOTTITLE
            // ... and at the title
            Slots.Try("workshop");
            Game.Current = new TitleScene();
            Game.Current.Enter();
#elif T_SAVED
            // what is saved comes back
            Party.Gold = 77; Party.Bag[3] = 4; Party.SetChest(Party.Drawn + 70);
            int level = Party.All[1].Level, hp = Party.All[1].Hp;
            Lang.Now = 2;
            Party.Save("workshop", 0);
            Lang.Now = 0;
            Party.NewGame();
            Party.PeekLanguage();
            Party.Load(0);
            bool ok = Party.Gold == 77 && Party.Bag[3] == 4 && Party.IsChest(Party.Drawn + 70) && Party.All[1].Level == level && Party.All[1].Hp == hp && Party.Members.Count == 2 &&
                      Party.Is(Flag.EyesDone) && !Party.Is(Flag.FlameTaken) && Lang.Now == 2 && Party.AreaName == "workshop" && Party.Mode == Difficulty.Normal;
            Stop(ok ? "the save is whole" : "the save came back wrong");
#else
            Game.Current = new Field("workshop", 9, 8, Dir.Up);
#endif
#endif
        }
    }
#endif
}
