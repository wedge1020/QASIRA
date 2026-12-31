// Chapters.cs -- starts the game later in the story, for whoever only wants to sample it, and to try new work
// without playing up to it: "Chapters" on the title, then the difficulty, and play from there. Each chapter
// gives the party what the story would have given it by then: who has joined, their levels and gear, gold and
// the bag, the tools, the story's flags, and the maps already played through, with their chests opened and
// their locks and gates open (the world solver below works that out, as the world test does). The test scenes
// use it too (tests/play.sh: chapters, menu).
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// A point in the story to start from. Each chapter adds to the one before it: it lists only what is
    /// new since then (who joins, flags, maps played through).
    public class Chapter
    {
        public string En, Es, Fr;               // its name
        public string Area;                     // where the party stands, facing Dir
        public int X, Y, Dir;
        public int Level;                       // everyone's (the test player's, near enough)
        public int Tier;                        // weapon and armor (Items.Weapon / Armor): level / 3, as it buys them
        public int Gold;
        public int[] Bag;                       // Items, in their order; null: as the chapter before
        public int[] Join = new int[0];         // heroes who join (Party.All)
        public int[] Leave = new int[0];        // heroes who stay behind
        public Flag[] Flags = new Flag[0];      // what has happened
        public string[] Done = new string[0];   // maps played through: their chests, locks and gates
        public string Rested = "inn";           // where a defeat wakes the party
        public string Name => Tr(En, Es, Fr);
    }

    public static class Chapters
    {
        // In the order of the story. To add one, put it where it falls and list what is new; tests/play.sh
        // (scene "chapters") checks every one of them.
        public static readonly Chapter[] All = {
            new Chapter { En = "The dunes", Es = "Las dunas", Fr = "Les dunes", Area = "dunes", X = 31, Y = 2, Dir = Qasira.Dir.Down,
                          Level = 1, Tier = 0, Gold = 40, Bag = new[] { 5, 0, 1, 0, 0, 0, 0 },
                          Join = new[] { 1 }, Flags = new[] { Flag.MetElder, Flag.NoorJoined },
                          Done = new[] { "town", "inn", "shop", "guild" } },
            new Chapter { En = "The cistern", Es = "La cisterna", Fr = "La citerne", Area = "cistern", X = 22, Y = 36, Dir = Qasira.Dir.Up,
                          Level = 5, Tier = 1, Gold = 250, Bag = new[] { 6, 0, 2, 1, 0, 0, 1 },
                          Flags = new[] { Flag.BanditBeaten, Flag.KeyTaken },
                          Done = new[] { "dunes" } },
            new Chapter { En = "The Red Canyon", Es = "El Cañón Rojo", Fr = "Le Canyon Rouge", Area = "canyon", X = 2, Y = 21, Dir = Qasira.Dir.Right,
                          Level = 8, Tier = 2, Gold = 600, Bag = new[] { 6, 2, 2, 1, 0, 0, 1 },
                          Join = new[] { 2 }, Flags = new[] { Flag.TikJoined, Flag.GateOpen, Flag.Ram, Flag.SawDoor },
                          Done = new[] { "cistern" } },
            new Chapter { En = "The Reed Sea", Es = "El Mar de Juncos", Fr = "La Mer de Roseaux", Area = "marsh", X = 61, Y = 22, Dir = Qasira.Dir.Left,
                          Level = 11, Tier = 3, Gold = 900, Bag = new[] { 6, 3, 3, 1, 1, 0, 1 },
                          Flags = new[] { Flag.SeenCanyon, Flag.MetIdris, Flag.CamelBell, Flag.BellGiven, Flag.Whistle, Flag.Keel, Flag.Swam, Flag.SealStar },
                          Done = new[] { "canyon", "tower", "orrery" } },
            new Chapter { En = "The buried palace", Es = "El palacio enterrado", Fr = "Le palais enseveli", Area = "dunes", X = 2, Y = 14, Dir = Qasira.Dir.Right,
                          Level = 13, Tier = 4, Gold = 1300, Bag = new[] { 6, 3, 3, 2, 1, 1, 1 },
                          Flags = new[] { Flag.SeenMarsh, Flag.MetIbis, Flag.Lens, Flag.SealMoon },
                          Done = new[] { "marsh", "inn2", "shop2", "shrine", "pool" } },
            new Chapter { En = "The great door", Es = "La gran puerta", Fr = "La grande porte", Area = "cistern", X = 22, Y = 7, Dir = Qasira.Dir.Up,
                          Level = 14, Tier = 4, Gold = 1800, Bag = new[] { 6, 4, 3, 2, 1, 1, 1 },
                          Flags = new[] { Flag.SeenPalace, Flag.MetSamira, Flag.SealSun, Flag.SamiraRests },
                          Done = new[] { "palace", "throne" } },
            new Chapter { En = "The deep", Es = "Las profundidades", Fr = "Les profondeurs", Area = "deep", X = 18, Y = 40, Dir = Qasira.Dir.Up,
                          Level = 14, Tier = 4, Gold = 1800,
                          Flags = new[] { Flag.SealsSet } },
            new Chapter { En = "The Shade", Es = "La Sombra", Fr = "L'Ombre", Area = "deep", X = 18, Y = 12, Dir = Qasira.Dir.Up,
                          Level = 15, Tier = 5, Gold = 2000,
                          Done = new[] { "deep" } },
            new Chapter { En = "Homecoming", Es = "El regreso", Fr = "Le retour", Area = "town", X = 21, Y = 10, Dir = Qasira.Dir.Up,
                          Level = 15, Tier = 5, Gold = 2200,
                          Flags = new[] { Flag.ShadeBeaten } },
            // the second act (Act2.cs)
            new Chapter { En = "The Lampwrights' Rest", Es = "El Descanso", Fr = "Le Repos des Lampistes", Area = "dunes", X = 31, Y = 2, Dir = Qasira.Dir.Down,
                          Level = 15, Tier = 5, Gold = 2200,
                          Leave = new[] { 1 }, Flags = new[] { Flag.LampFailed, Flag.NoorStays },
                          Done = new[] { "town" } },
            new Chapter { En = "The wilds", Es = "Las tierras salvajes", Fr = "Les terres sauvages", Area = "wilds", X = 2, Y = 27, Dir = Qasira.Dir.Right,
                          Level = 16, Tier = 5, Gold = 2400,
                          Join = new[] { 3 }, Flags = new[] { Flag.SeenGraves, Flag.SamiraJoined },
                          Done = new[] { "graves", "canyon" } },
            new Chapter { En = "The Ironroot Mine", Es = "La Mina de Raíz de Hierro", Fr = "La Mine de Racine-de-Fer", Area = "mine", X = 17, Y = 18, Dir = Qasira.Dir.Up,
                          Level = 17, Tier = 5, Gold = 2700, Bag = new[] { 6, 5, 4, 3, 1, 1, 1 },
                          Flags = new[] { Flag.SeenWilds, Flag.MetBashir, Flag.ForgeLit, Flag.SeenHills, Flag.MineOpen },
                          Done = new[] { "wilds", "hills" } },
            new Chapter { En = "The Whisperwood", Es = "El Bosque Susurrante", Fr = "Le Bois aux Murmures", Area = "marsh", X = 10, Y = 43, Dir = Qasira.Dir.Down,
                          Level = 18, Tier = 5, Gold = 3200,
                          Flags = new[] { Flag.SeenMine, Flag.WardenBeaten, Flag.StarIron, Flag.Axe, Flag.AxeForged },
                          Done = new[] { "mine", "mine3", "mine2" } },
            new Chapter { En = "The heart of the wood", Es = "El corazón del bosque", Fr = "Le coeur du bois", Area = "heart", X = 17, Y = 31, Dir = Qasira.Dir.Up,
                          Level = 19, Tier = 5, Gold = 3600,
                          Flags = new[] { Flag.SeenWood },
                          Done = new[] { "wood" } },
            // the wick (Qamar.cs)
            new Chapter { En = "The Salt", Es = "La Sal", Fr = "Le Sel", Area = "salt", X = 47, Y = 2, Dir = Qasira.Dir.Down,
                          Level = 19, Tier = 5, Gold = 6000, Bag = new[] { 6, 6, 6, 4, 1, 1, 1 },
                          Flags = new[] { Flag.RootYielded, Flag.Heartwood, Flag.KindlingHome },
                          Done = new[] { "heart" } },
            new Chapter { En = "The House of Looms", Es = "La Casa de los Telares", Fr = "La Maison des Métiers", Area = "loom", X = 21, Y = 30, Dir = Qasira.Dir.Up,
                          Level = 20, Tier = 5, Gold = 7000,
                          Flags = new[] { Flag.SeenSalt, Flag.SeenQamar, Flag.MetZaynab, Flag.MetLayl },
                          Done = new[] { "salt", "qamar", "inn3", "shop3", "guild2" } },
            new Chapter { En = "Halim's room", Es = "El cuarto de Halim", Fr = "La chambre de Halim", Area = "veil", X = 17, Y = 22, Dir = Qasira.Dir.Up,
                          Level = 22, Tier = 5, Gold = 9000,
                          Flags = new[] { Flag.SeenLoom, Flag.MothHealed },
                          Done = new[] { "loom", "loom2" } },
            // the oil (Sea.cs)
            new Chapter { En = "An old acquaintance", Es = "Un viejo conocido", Fr = "Une vieille connaissance", Area = "deep", X = 18, Y = 11, Dir = Qasira.Dir.Up,
                          Level = 22, Tier = 6, Gold = 9000,
                          Flags = new[] { Flag.VeilBeaten, Flag.Wick, Flag.WickHome },
                          Done = new[] { "veil" } },
            new Chapter { En = "Over the white", Es = "Por lo blanco", Fr = "Dans le blanc", Area = "salt", X = 49, Y = 13, Dir = Qasira.Dir.Right,
                          Level = 22, Tier = 6, Gold = 9000,
                          Flags = new[] { Flag.ShadeLamp },
                          Done = new string[0] },
            new Chapter { En = "The Drowned Stair", Es = "La Escalera Hundida", Fr = "L'Escalier Noyé", Area = "stair", X = 21, Y = 6, Dir = Qasira.Dir.Down,
                          Level = 23, Tier = 6, Gold = 11000, Bag = new[] { 6, 8, 8, 5, 1, 1, 1 }, Rested = "inn4",
                          Flags = new[] { Flag.SeenWhite, Flag.SeenShore, Flag.SiegeLifted, Flag.SeenMarsa, Flag.MetOne, Flag.TikStays, Flag.ShadeJoined },
                          Leave = new[] { 2 }, Join = new[] { 4 },
                          Done = new[] { "shore", "marsa", "inn4", "shop4" } },
            new Chapter { En = "The bed of the sea", Es = "El lecho del mar", Fr = "Le lit de la mer", Area = "seabed", X = 17, Y = 23, Dir = Qasira.Dir.Up,
                          Level = 25, Tier = 7, Gold = 12000, Bag = new[] { 6, 8, 8, 5, 1, 1, 1 }, Rested = "inn4",
                          Flags = new[] { Flag.SeenStair, Flag.SeenBlack },
                          Done = new[] { "stair", "black" } },
        };

        /// Sets the party as the story has it at chapter n, in this difficulty.
        public static void Apply(int n, Difficulty mode)
        {
            Party.NewGame();
            Party.Mode = mode;
            Chapter c = All[n];
            var done = new List<string>();
            int[] bag = null;
            for (int i = 0; i <= n; i++) {
                foreach (int h in All[i].Join) Party.Join(h);
                foreach (int h in All[i].Leave) Party.Leave(h);
                foreach (Flag f in All[i].Flags) Party.Set(f);
                foreach (string a in All[i].Done) done.Add(a);
                if (All[i].Bag != null) bag = All[i].Bag;
                Game.Breathe();
            }
            foreach (Hero h in Party.Members) {
                while (h.Level < c.Level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
                h.Weapon = h.Armor = Math.Min(c.Tier, Items.BestTier);
                Game.Breathe();
            }
            if (Party.Is(Flag.MetSamira)) Party.All[1].Weapon = Items.SamirasRod;   // Samira's Rod
            if (Party.Is(Flag.NoorStays)) Party.All[1].Weapon = Items.SamirasRod - 1;
            if (Party.Is(Flag.SamiraJoined)) Act2.JoinGear();
            if (Party.Is(Flag.ShadeJoined)) Sea.JoinGear();
            foreach (string a in done) Atlas.Reveal(a);
            for (int i = 0; i < Items.Count && bag != null; i++) Party.Bag[i] = bag[i];
            Party.Gold = c.Gold;
            // what the maps before it have opened: the walk takes seconds in the last chapters, so it was
            // made ahead of time (ChapterWalks.cs, tools/chapterwalks.sh); the test "chapters" checks that
            // it is still what Solver.Walk gives
            Game.Breathe();
            int[] walk = Solve ? null : Recorded(n);
            Game.Breathe();
            if (walk == null) Solver.Walk(done);
            else Replay(walk);
            Game.Breathe();
            Party.RestAll();
            Party.Rest(c.Rested, -1);
            Party.AreaName = c.Area;
        }

        /// Apply walks the maps with Solver.Walk instead of using ChapterWalks.cs (the tests, the tool).
        public static bool Solve;

        const int FlagMark = 10000, KeyMark = 20000;

        /// The party's state after a walk: per-map ids (Party.SetDone: chests of drawn maps, locks, gates,
        /// doors), FlagMark + each flag that is set (the other chests, tools found in them), KeyMark +
        /// dungeon * 100 + the small keys left in it.
        public static List<int> Record()
        {
            var r = new List<int>();
            for (int i = 0; i < Party.PerMap * Party.Maps; i++) if (Party.IsDone(i)) r.Add(i);
            for (int i = 0; i < Party.FlagCount; i++) if (!Party.IsLanguage(i) && Party.Is((Flag)i)) r.Add(FlagMark + i);
            for (int d = 0; d < Party.Keys.Length; d++) if (Party.Keys[d] > 0) r.Add(KeyMark + d * 100 + Party.Keys[d]);
            return r;
        }

        static void Replay(int[] r)
        {
            foreach (int v in r) {
                if (v >= KeyMark) Party.Keys[(v - KeyMark) / 100] = (v - KeyMark) % 100;
                else if (v >= FlagMark) Party.Set((Flag)(v - FlagMark));
                else Party.SetDone(v);
            }
        }

        /// Chapter n's walk from ChapterWalks.Table (the chapters one after the other, each ended by -1);
        /// null when the table does not have it.
        static int[] Recorded(int n)
        {
            int[] t = ChapterWalks.Table;
            int at = 0;
            for (int k = 0; k < n; k++) {
                while (at < t.Length && t[at] != -1) at++;
                at++;
            }
            if (at >= t.Length) return null;
            int end = at;
            while (end < t.Length && t[end] != -1) end++;
            int[] r = new int[end - at];
            for (int i = 0; i < r.Length; i++) r[i] = t[at + i];
            return r;
        }

        /// The walk of chapter n as made now (Solver.Walk) and as recorded: the same?
        public static bool WalkKept(int n)
        {
            Solve = true;
            Apply(n, Difficulty.Normal);
            Solve = false;
            List<int> now = Record();
            int[] kept = Recorded(n);
            if (kept == null || kept.Length != now.Count) return false;
            for (int i = 0; i < kept.Length; i++) if (kept[i] != now[i]) return false;
            return true;
        }

        /// The field at chapter n (Apply first).
        // what the title asks (../engine/Scenes.cs): how many, their names and levels, and where its list stands
        public static int Count => All.Length;
        public static string Name(int n) => All[n].Name;
        public static int LevelOf(int n) => All[n].Level;
        public const int ListX = 120, ListW = 400;

        /// A chapter picked on the title: the party and the maps as the story has them by then, and the scene to go on with.
        public static Scene Begin(int n, Difficulty mode) { Apply(n, mode); return Start(n); }

        public static Field Start(int n) => new Field(All[n].Area, All[n].X, All[n].Y, All[n].Dir);

#if T_CHAPTERS
        /// The test: from every chapter the rest of the game can be played, the party stands where it can
        /// walk, and the field runs.
        public static void Test()
        {
            int bad = 0;
            Solver.Quiet = true;
            for (int n = 0; n < All.Length; n++) {
                Chapter c = All[n];
                Apply(n, Difficulty.Normal);
                int opened = 0;
                for (int i = 0; i < Party.PerMap * Party.Maps; i++) if (Party.IsDone(i)) opened++;
                for (int i = 0; i < (int)Flag.ZahirsEmber - (int)Flag.Chest0; i++) if (Party.IsChest(i)) opened++;
                int left = Solver.Whole(c.Area, c.X, c.Y);
                if (!WalkKept(n)) { Console.WriteLine($"chapter {n}: ChapterWalks.cs is out of date (tools/chapterwalks.sh)"); bad++; }
                Apply(n, Difficulty.Normal);
                Field f = Start(n);
                Game.Current = f;
                for (int t = 0; t < 300; t++) { Game.Frame++; Game.Current.Update(); }
                Game.Current.Draw();
                string how = left == 0 ? "whole" : $"{left} things left";
                Console.WriteLine($"chapter {n} {c.En}: {how}, level {Party.All[0].Level}, {Party.Members.Count} heroes, {opened} things opened before");
                if (left != 0) bad++;
                v32.GCCollect();
            }
            Debug.Stop(bad == 0 ? $"all {All.Length} chapters start" : $"{bad} chapters are broken");
        }
#endif
    }

    /// Walks the maps with the tools the party has, the way a player who misses nothing would, and opens what
    /// can be opened: chests, locks, gates. The world test uses it on every map (Whole), a chapter on the maps
    /// that were played through before it (Walk).
    public static class Solver
    {
        class Seen { public Area A; public bool[] At; }
        static readonly Dictionary<string, Seen> world = new Dictionary<string, Seen>();
        static bool news;
        static List<string> only;               // Walk: the maps it may go to; null: every map, foes beaten
        public static bool Quiet;               // Whole says only what is wrong

        static bool Pass(Area a, int i)
        {
            int x = i % a.W, y = i / a.W;
            foreach (Prop p in a.Props) {
                if (p.X != x || (p.Y != y && !(p.Y + 1 == y && (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate)))) continue;
                if (p.Gone) return true;
                if (p.Kind == PropKind.Rock) return Party.Is(Flag.Ram);
                if (p.Kind == PropKind.Thorn) return Party.Is(Flag.Lens);
                if (p.Kind == PropKind.Fence) return Party.Is(Flag.SamiraJoined);
                if (p.Kind == PropKind.Tree) return Party.Is(Flag.Axe);
                if (p.Kind == PropKind.Knot) return true;
                if (p.Kind == PropKind.Plate) return true;
                if (p.Kind == PropKind.Block) return false;
            }
            return !a.Solid[i] || (a.Water[i] && Party.Is(Flag.Keel));
        }

        static void Visit(string name, int x, int y)
        {
            if (only != null && !only.Contains(name)) return;
            Seen s;
            if (!world.TryGetValue(name, out s)) {
                s = new Seen { A = Area.Make(name) };
                s.At = new bool[s.A.W * s.A.H];
                world[name] = s;
                if (only == null && !Quiet) Console.WriteLine($"  -> {name}");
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

        /// Can a spark get to this spool from somewhere on its row or column?
        static bool Spark(Seen s, Lamp l)
        {
            Area a = s.A;
            for (int d = 0; d < 4; d++)
                for (int k = 1; k <= 7; k++) {
                    int n = (l.Y + Dir.DY[d] * k) * a.W + l.X + Dir.DX[d] * k;
                    if (n < 0 || n >= a.Solid.Length || a.Wall[n]) break;
                    if (s.At[n]) return true;
                    if (a.Solid[n] && a.Deco[n] >= 0) break;
                }
            return false;
        }

        static void Sweep(string name, Seen s)
        {
            Area a = s.A;
            bool all = only == null, talk = all && !Quiet;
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
                if (c.Item >= Loot.Tool) { Party.Set((Flag)(c.Item - Loot.Tool)); if (talk) Console.WriteLine($"{name}: {Quest.ToolName(Array.IndexOf(Quest.Tools, (Flag)(c.Item - Loot.Tool)))}"); }
                else if (c.Item == Loot.Key) { Party.Keys[a.Dungeon]++; }
            }
            bool lamps = a.Lamps.Count > 0, plates = false;
            foreach (Lamp l in a.Lamps) {
                if (!By(s, l.X, l.Y, 3) || (l.Crystal && !Party.Is(Flag.Lens))) lamps = false;
                else if (all && name == "cistern" && l == a.Lamps[0] && !Party.Is(Flag.TikJoined)) { Party.Join(2); Party.Set(Flag.TikJoined); news = true; if (talk) Console.WriteLine("cistern: Tik"); }
            }
            foreach (Lamp l in a.Lamps) if (l.Spool && l.BW > 0 && !l.Lit && Spark(s, l)) { a.LightLamp(l); news = true; }
            foreach (Lamp l in a.Lamps) if (l.Shadow && l.Lit && Party.Is(Flag.ShadeJoined) && By(s, l.X, l.Y, 1)) { a.Snuff(l); news = true; }
            foreach (Prop p in a.Props) if (p.Kind == PropKind.Plate) plates = true;
            foreach (Prop p in a.Props) if ((p.Kind == PropKind.Plate && !s.At[p.Y * a.W + p.X]) || (p.Kind == PropKind.Block && !By(s, p.X, p.Y, 1))) plates = false;
            if (all && name == "cistern" && lamps && !Party.Is(Flag.GateOpen)) { Party.Set(Flag.GateOpen); ((Cistern)a).OpenGate(); news = true; }
            foreach (Prop p in a.Props) {
                if (p.Gone) continue;
                if (p.Kind == PropKind.Gate && By(s, p.X, p.Y + 1, 1) | By(s, p.X, p.Y, 1) && (p.When == 'b' ? lamps : plates)) { a.Remove(p); news = true; }
                else if (p.Kind == PropKind.Lock && (By(s, p.X, p.Y, 1) || By(s, p.X, p.Y + 1, 1)) && Party.Keys[a.Dungeon] > 0) { Party.Keys[a.Dungeon]--; a.Remove(p); news = true; }
                else if (p.Kind == PropKind.Door && name == "hills") {
                    if (!Party.Is(Flag.SamiraJoined) || !(all || Party.Is(Flag.MineOpen)) || !By(s, p.X, p.Y, 1)) continue;
                    Party.Set(Flag.MineOpen); ((Hills)a).OpenDoor(p); news = true;
                    if (talk) Console.WriteLine("hills: Samira opens the mine");
                }
                else if (p.Kind == PropKind.Door && Party.Seals == 3 && (all || Party.Is(Flag.SealsSet)) && By(s, p.X, p.Y, 1)) {
                    p.Gone = true; Party.SetDone(p.Id); Party.Set(Flag.SealsSet); ((Cistern)a).OpenDoor(); news = true;
                    if (talk) Console.WriteLine("the great door");
                }
            }
            if (all)
                foreach (Foe e in a.Foes) {
                    if (!s.At[(int)e.Y / 32 * a.W + (int)e.X / 32]) continue;
                    Flag f = e.Kind == FoeKind.Bandit ? Flag.KeyTaken : e.Kind == FoeKind.Orrery ? Flag.SealStar : e.Kind == FoeKind.Serpent ? Flag.SealMoon : e.Kind == FoeKind.SunKing ? Flag.SealSun : e.Kind == FoeKind.Shade ? Flag.ShadeBeaten :
                             e.Kind == FoeKind.IronWarden ? Flag.StarIron : e.Kind == FoeKind.OldRoot ? Flag.Heartwood : e.Kind == FoeKind.LongVeil ? Flag.VeilBeaten : Flag.MetElder;
                    if (f == Flag.MetElder || Party.Is(f)) continue;
                    Party.Set(f);
                    news = true;
                    if (talk) Console.WriteLine($"{name}: beat {e.Info.Name}");
                }
            // the story of the second act, as it happens to a player who walks there
            if (all && name == "town" && Party.Is(Flag.ShadeBeaten) && !Party.Is(Flag.LampFailed)) {
                Party.Leave(1);
                Party.Set(Flag.NoorStays); Party.Set(Flag.LampFailed);
                news = true;
                if (talk) Console.WriteLine("town: the Lamp will not take it; Noor stays");
            }
            if (all && name == "town" && Party.Is(Flag.Heartwood) && !Party.Is(Flag.KindlingHome)) { Party.Set(Flag.KindlingHome); news = true; if (talk) Console.WriteLine("town: the kindling"); }
            if (all && name == "qamar" && !Party.Is(Flag.MetZaynab)) { Party.Set(Flag.MetZaynab); news = true; if (talk) Console.WriteLine("qamar: the key of the House of Looms"); }
            if (all && name == "veil" && lamps && Party.Is(Flag.VeilBeaten) && !Party.Is(Flag.Wick)) { Party.Set(Flag.Wick); news = true; if (talk) Console.WriteLine("veil: the wick"); }
            if (all && name == "graves" && lamps && !Party.Is(Flag.SamiraJoined)) {
                Party.Join(3); Party.Set(Flag.SamiraJoined); news = true;
                if (talk) Console.WriteLine("graves: Samira wakes");
            }
            if (all && name == "deep" && Party.Is(Flag.Wick) && !Party.Is(Flag.ShadeLamp) && By(s, 18, 5, 2)) {
                Party.Set(Flag.WickHome); Party.Set(Flag.ShadeLamp); news = true;
                if (talk) Console.WriteLine("deep: the Shade in his lamp");
            }
            if (all && name == "shore" && !Party.Is(Flag.SiegeLifted) && By(s, 22, 12, 2)) { Party.Set(Flag.SiegeLifted); news = true; }
            if (all && name == "marsa" && !Party.Is(Flag.TikStays) && By(s, 13, 20, 2)) {
                Party.Set(Flag.TikStays); Party.Leave(2); Party.Set(Flag.ShadeJoined); Party.Join(4); news = true;
                if (talk) Console.WriteLine("marsa: Tik stays, the Shade joins");
            }
            if (all && name == "seabed" && !Party.Is(Flag.Oil) && By(s, 17, 13, 2)) {
                Party.Set(Flag.BeastCalm); Party.Set(Flag.Oil); news = true;
                if (talk) Console.WriteLine("seabed: the tear");
            }
            if (all && name == "wilds")
                foreach (Npc p in a.Npcs)
                    if (p.Id == "bashir" && By(s, (int)p.X / 32, (int)p.Y / 32, 2)) {
                        if (!Party.Is(Flag.MetBashir)) { Party.Set(Flag.MetBashir); Party.Set(Flag.ForgeLit); news = true; if (talk) Console.WriteLine("wilds: Bashir"); }
                        if (Party.Is(Flag.StarIron) && !Party.Is(Flag.Axe)) { Party.Set(Flag.Axe); news = true; if (talk) Console.WriteLine("wilds: the axe"); }
                    }
            foreach (Warp w in a.Warps)
                for (int j = 0; j < w.H; j++)
                    for (int i = 0; i < w.W; i++)
                        if (s.At[(w.Y + j) * a.W + w.X + i] && (!w.Locked || Party.Is(w.Needs))) Visit(w.To, w.ToX, w.ToY);
        }

        static void Run(List<string> maps)
        {
            world.Clear();
            only = maps;
            news = false;
            Visit("town", 21, 12);
            while (news) {
                news = false;
                var names = new List<string>();
                foreach (string n in world.Keys) names.Add(n);
                foreach (string n in names) Sweep(n, world[n]);
            }
        }

        /// Opens what a player opens on these maps (in the order of Area.Names or any other), from the town.
        public static void Walk(List<string> maps)
        {
            Run(maps);
            world.Clear();
        }

        // things that stand on a floor: on a wall or a cliff they hang in the air
        static readonly int[] things = { T.CARTW + 32, T.CARTW + 33, T.BARREL, T.CRATE, T.CRATEF, T.SACK, T.POT, T.RUBBLE, T.ROCK, T.BUSH, T.TABLET, T.SAVE, T.CHEST, T.CHESTO,
            T.BRAZ, T.BRAZ_L, T.BLOCK, T.PLATE, T.SIGNP, T.MUSH, T.HEARTW, T.ANVIL, T.ROCK2 + 32, T.ROCK2 + 33, T.SKULLR + 32, T.SKULLR + 33, T.PILLAR + 32, T.COLUMN + 32, T.STATUE + 32, T.CRACK, T.BONES };

        static int OnWalls(string n, Area a)
        {
            int bad = 0;
            for (int i = 0; i < a.Deco.Length; i++) {
                int g = a.Ground[i];
                bool wall = g >= T.DWALL_A && g < T.DWALL_A + 16 || g >= T.DWALL_F && g < T.DWALL_F + 4 || g >= T.CLIFF_A && g < T.CLIFF_A + 16 ||
                            g >= T.CLIFF_F && g < T.CLIFF_F + 3 || g >= T.CLIFF_F + 32 && g < T.CLIFF_F + 35 || g == T.HTOP || g == T.VOID;
                if (!wall || a.Deco[i] < 0 || Array.IndexOf(things, a.Deco[i]) < 0) continue;
                Console.WriteLine($"{n}: something at {i % a.W},{i / a.W} is up in a wall");
                bad++;
            }
            return bad;
        }

        /// The world test: every map, chest, foe and door can be reached with the tools in the order the game
        /// gives them, and so can (area, x, y). Says what cannot; the number of those things.
        public static int Whole(string area, int x, int y)
        {
            Run(null);
            int bad = 0;
            foreach (string n in Area.Names) {
                if (!world.ContainsKey(n)) { Console.WriteLine($"{n} cannot be reached"); bad++; continue; }
                Seen s = world[n];
                foreach (Chest c in s.A.Chests) if (!Party.IsChest(c.Id)) { Console.WriteLine($"{n}: chest at {c.X},{c.Y} cannot be reached"); bad++; }
                foreach (Foe e in s.A.Foes) if (!e.Info.Calm && e.Kind != FoeKind.Goad && !s.At[(int)e.Y / 32 * s.A.W + (int)e.X / 32]) { Console.WriteLine($"{n}: {e.Info.Name} at {(int)e.X / 32},{(int)e.Y / 32} is walled in"); bad++; }
                foreach (Npc p in s.A.Npcs) if (!By(s, (int)p.X / 32, (int)p.Y / 32, 2)) { Console.WriteLine($"{n}: {p.Id} cannot be reached"); bad++; }
                foreach (Prop p in s.A.Props) if ((p.Kind == PropKind.Lock || p.Kind == PropKind.Gate) && !p.Gone) { Console.WriteLine($"{n}: no way to open {p.X},{p.Y}"); bad++; }
                foreach (Prop p in s.A.Props) if ((p.Kind == PropKind.Tablet || p.Kind == PropKind.Post) && !By(s, p.X, p.Y, 1)) { Console.WriteLine($"{n}: sign at {p.X},{p.Y} cannot be reached"); bad++; }
                bad += OnWalls(n, s.A);
                foreach (Warp w in s.A.Warps) {
                    Seen t = world[w.To];
                    int i = w.ToY * t.A.W + w.ToX;
                    if (t.A.Solid[i] && !t.A.Water[i]) { Console.WriteLine($"{n}: the warp to {w.To} ends in a wall"); bad++; }
                    // whoever comes in must not stand in a pack's reach (Field.StepFoes: 78 pixels, and a pack wanders 24 or so)
                    foreach (Foe e in t.A.Foes) {
                        float dx = e.X - (w.ToX * 32 + 16), dy = e.Y - (w.ToY * 32 + 28);
                        if (e.Pack == 0 || (w.To == "shore" && e.Pack == 5) || e.IsBoss || e.Kind == FoeKind.Goad || dx * dx + dy * dy >= 116 * 116) continue;
                        Console.WriteLine($"{n}: the warp to {w.To} {w.ToX},{w.ToY} ends beside pack {e.Pack}, {(int)Math.Sqrt(dx * dx + dy * dy)}");
                        bad++;
                    }
                    foreach (Warp v in t.A.Warps) if (w.ToX >= v.X && w.ToY >= v.Y && w.ToX < v.X + v.W && w.ToY < v.Y + v.H) { Console.WriteLine($"{n}: the warp to {w.To} lands on a warp"); bad++; }
                }
            }
            if (area != null) {
                Seen s = world.ContainsKey(area) ? world[area] : null;
                if (s == null || !s.At[y * s.A.W + x]) { Console.WriteLine($"{area} {x},{y} cannot be reached"); bad++; }
            }
            if (!Party.Is(Flag.ShadeBeaten)) { Console.WriteLine("the Shade cannot be reached"); bad++; }
            if (!Party.Is(Flag.Heartwood)) { Console.WriteLine("the heartwood cannot be had"); bad++; }
            if (!Party.Is(Flag.Wick)) { Console.WriteLine("the wick cannot be had"); bad++; }
            if (!Party.Is(Flag.Oil)) { Console.WriteLine("the oil cannot be had"); bad++; }
            world.Clear();
            return bad;
        }
    }
}
