// Debug.cs -- starts the game in the middle of things, for tests: v32csharp -DDEBUGSTART -DT_...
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

#if T_BOSS_SWORD
        class BossSwordField : Field
        {
            bool swung, dialogue;

            public BossSwordField(string area, int x, int y) : base(area, x, y, Dir.Up) { }

            public override void Update()
            {
                // Allow a real A press to hit before the first proximity check.
                if (!swung) {
                    if (!Pad.Ok) return;
                    swung = true;
                }
                base.Update();
                if (Dialog.Open) dialogue = true;
                if (Fight != null) Stop(dialogue ? "dialogue before combat" : "the sword skipped the dialogue");
            }
        }
#endif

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

        static void Tools(int n)
        {
            Party.Set(Flag.KeyTaken); Party.Set(Flag.BanditBeaten); Party.Set(Flag.TikJoined); Party.Set(Flag.GateOpen); Party.Set(Flag.Ram);
            if (n > 1) { Party.Set(Flag.Keel); Party.Set(Flag.MetIdris); }
            if (n > 2) { Party.Set(Flag.Lens); Party.Set(Flag.SealStar); }
            if (n > 3) { Party.Set(Flag.SealMoon); Party.Set(Flag.SealSun); Party.Set(Flag.SawDoor); Party.Set(Flag.MetSamira); Party.Set(Flag.Whistle); }
        }

        static void Act2Party(int level)
        {
            Party.Join(2);
            Tools(4);
            Party.Set(Flag.SealsSet); Party.Set(Flag.ShadeBeaten);
            Party.Leave(1); Party.Join(3);
            Party.Set(Flag.LampFailed); Party.Set(Flag.NoorStays); Party.Set(Flag.SamiraJoined);
            Grow(level);
            Act2.JoinGear();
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
        // ---- can the whole game be played through, and in which order do things come? (Solver: Chapters.cs)
        static void World()
        {
            int bad = Solver.Whole(null, 0, 0);
            Stop(bad == 0 ? "the world is whole" : $"{bad} things in a wall");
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
        static bool samira, shade;
        static void Try(string name, int level, int tier, int friends, params FoeKind[] pack)
        {
            const int Times = 20;
            int won = 0, left = 0, frames = 0, vials = 0;
            for (int n = 0; n < Times; n++) {
                Party.NewGame();
                if (shade) { Party.Join(3); Party.Join(4); }
                else if (samira) { Party.Join(2); Party.Join(3); }       // the second act's party: Rafi, Tik, Samira
                else for (int i = 1; i < friends; i++) Party.Join(i);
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
                for (int i = 0; i < pack.Length; i++) f.Map.Foes.Add(new Foe(pack[i], f.Player.X + 90 + (shade && pack.Length == 5 ? i % 4 * 60 : 0), f.Player.Y - 40 + (shade && pack.Length == 5 ? 0 : i * 30), 77));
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
            Lang.Now = 1;
#elif T_FRENCH
            Lang.Now = 2;
#endif
            Party.NewGame();
            Party.Join(1);
            Party.Set(Flag.MetElder);
            Party.Set(Flag.NoorJoined);
#if T_WORLD
            World();
#elif T_CHAPTERS
            Chapters.Test();
#elif T_CHAPTER
            // the test player from a chapter (T_CH1 ... T_CH8; none: the first) to the ending
            int n = 0;
#if T_CH1
            n = 1;
#elif T_CH2
            n = 2;
#elif T_CH3
            n = 3;
#elif T_CH4
            n = 4;
#elif T_CH5
            n = 5;
#elif T_CH6
            n = 6;
#elif T_CH7
            n = 7;
#elif T_CH8
            n = 8;
#elif T_CH9
            n = 9;
#elif T_CH10
            n = 10;
#elif T_CH11
            n = 11;
#elif T_CH12
            n = 12;
#elif T_CH13
            n = 13;
#elif T_CH14
            n = 14;
#elif T_CH15
            n = 15;
#elif T_CH16
            n = 16;
#elif T_CH17
            n = 17;
#elif T_CH18
            n = 18;
#elif T_CH19
            n = 19;
#elif T_CH20
            n = 20;
#endif
#if T_CHWALK
            // tools/chapterwalks.sh: chapter n's walk, as Solver.Walk makes it, for ChapterWalks.cs
            Chapters.Solve = true;
            Chapters.Apply(n, Difficulty.Normal);
            string line = "";
            Console.WriteLine($"walk {n} begins");
            foreach (int v in Chapters.Record()) {
                if (line.Length > 66) { Console.WriteLine(line); line = ""; }
                line += $"{v}, ";
            }
            Console.WriteLine(line + "-1,");
            Debug.Stop($"walk {n} ends");
#endif
            Chapters.Apply(n, Difficulty.Normal);
            Game.Current = Chapters.Start(n);
#elif T_MAPS
            Party.Set(Flag.SealStar); Party.Set(Flag.BanditBeaten);
            Game.Current = new MapView();
            Game.Current.Update();
#elif T_BEHIND
            // behind the guild: no feet may show on its roof
            Game.Current = new Field("town", 28, 23, Dir.Right);
#elif T_TOWN
            Game.Current = new Field("town", 21, 12, Dir.Down);
#elif T_SEER
            // the seer has something new to say after every step of the story
            {
                var road = new[] { Flag.KeyTaken, Flag.TikJoined, Flag.SawDoor, Flag.SeenCanyon, Flag.SealStar, Flag.SeenMarsh, Flag.SealMoon, Flag.SeenPalace,
                                   Flag.SealSun, Flag.LampFailed, Flag.SamiraJoined, Flag.MetBashir, Flag.StarIron, Flag.Axe, Flag.SeenWood, Flag.Heartwood, Flag.KindlingHome, Flag.SeenQamar, Flag.SeenLoom, Flag.VeilBeaten, Flag.Wick, Flag.WickHome, Flag.ShadeLamp, Flag.TikStays, Flag.Oil, Flag.OilHome };
                var said = new List<string>();
                said.Add(Story.Fortune());
                foreach (Flag step in road) {
                    Party.Set(step);
                    string s = Story.Fortune();
                    if (said.Contains(s)) Console.WriteLine($"nothing new at {(int)step}");
                    else said.Add(s);
                }
                Stop($"{said.Count} fortunes");
            }
#elif T_NOCARD
            // no card, or a bad one: which words does the player get?
            try { Party.Save("inn", 0); Stop("saved"); } catch (SaveException e) { Stop(e.Message.Replace("\n", " ")); }
#elif T_SEERTALK
            Party.Gold = 50;
            Game.Current = new Field("town", 11, 20, Dir.Left);
#elif T_TALK
            // beside the camel driver, who has one thing to say
            Game.Current = new Field("town", 29, 11, Dir.Up);
#elif T_INN
            Grow(3);
            Game.Current = new Field("inn", 9, 6, Dir.Right);
#elif T_YUSUF
            // what Yusuf says after the shop, without Samira, with her, and once more
            var sh = new Field("shop", 7, 6, Dir.Up);
            string words = "";
            for (int i = 0; i < 3; i++) {
                if (i == 1) Party.Join(3);
                IEnumerator<int> talk = Story.Shop(sh);
                int steps = 0;
                while (talk.MoveNext()) { steps++; Dialog.Picked = 0; }
                words += " " + steps;
            }
            Stop("steps of the talk:" + words);
#elif T_SHOP
#if T_SAMIRA
            Party.Join(3);
#endif
            Grow(3);
            Game.Current = new Field("shop", 7, 6, Dir.Up);
#elif T_GUILD
            Grow(3);
            Game.Current = new Field("guild", 7, 6, Dir.Up);
#elif T_DUNES
            Game.Current = new Field("dunes", 31, 2, Dir.Down);
#elif T_LINE
            string first = "help first:";
            for (int d = 0; d < 3; d++) {
                Party.Mode = (Difficulty)d;
                var lf = new Field("dunes", 18, 16, Dir.Down);
                lf.Map.Foes.Clear();
                for (int i = 0; i < 2; i++) lf.Map.Foes.Add(new Foe(FoeKind.Vulture, lf.Player.X + 90, lf.Player.Y - 40 + i * 40, 7));
                lf.StartFight(7, false);
                first += (d > 0 ? ", " : " ") + new[] { "Easy", "Normal", "Hard" }[d] + (lf.Fight.HelpIsFirst() ? " yes" : " no");
            }
            Stop(first);
#elif T_REST
            foreach (int c in new[] { 1, 5, 14, 20 }) {
                Chapters.Apply(c, Difficulty.Normal);
                Checkpoint.Everywhere($"chapter {c}", c == 5 || c == 20);
                Console.WriteLine($"chapter {c}: {Checkpoint.Result()}");
            }
            Stop(Checkpoint.Result());
#elif T_KO || T_ARROWS
            // T_KO: a battle that two of the party come to on their backs. T_ARROWS: one to look at the arrows in
            Party.Join(2);
            Grow(12);
            var kf = new Field("dunes", 18, 16, Dir.Down);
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
#elif T_BOSS_SWORD
            Party.Join(2);
#if T_SWORD_WARDEN
            Party.Join(3);
            var sword = new BossSwordField("mine2", 17, 7);
            sword.Map.Remove(sword.Map.PropAt(17, 10));
#elif T_SWORD_GOAD
            Party.Leave(2);
            Party.Join(3);
            Party.Join(4);
            Party.Set(Flag.SeenSeabed);
            var sword = new BossSwordField("seabed", 12, 11);
            sword.Player.Y -= 10;
            sword.FillTrail();
#else
            var sword = new BossSwordField("deep", 18, 6);
#endif
            Game.Current = sword;
#elif T_BOSS_GATES
            Party.Join(2);
            Tools(1);
            Party.Set(Flag.MetSamira);
            foreach (string area in new[] { "orrery", "pool", "throne", "mine2" }) {
                var hall = new Field(area, area == "mine2" ? 16 : 17, 12, Dir.Up);
                hall.Player.Y -= 13;
                hall.FillTrail();
                Prop gate = hall.Map.PropAt(17, 10);
                hall.Update();
                if (hall.Busy || hall.Fight != null || hall.StartFight(9, true)) Stop(area + " woke through the closed gate");

                hall.Map.Remove(gate);
                hall.Player.X = 17 * 32 + 16;
                hall.Player.Y = 10 * 32 + 15;
                hall.FillTrail();
                hall.Update();
                if (hall.Busy || hall.Fight != null || hall.StartFight(9, true)) Stop(area + " woke under the gate");

                hall.Player.Y = 9 * 32 + 28;
                hall.FillTrail();
                if (hall.StartFight(9, true, fromRod: true)) Stop(area + " woke from a rod shot");
                hall.Update();
                if (!hall.Busy) Stop(area + " did not wake inside its hall");
            }
            Stop("all four bosses wake inside their halls");
#elif T_BOSS_ROD
            Party.Join(2);
            var shade = new Field("deep", 18, 13, Dir.Up);
            shade.Player.Y -= 13;
            shade.FillTrail();
            Game.Current = shade;
#elif T_BOSS_ROD_PACKS
            var dunes = new Field("dunes", 51, 21, Dir.Up);
            if (!dunes.StartFight(5, true, fromRod: true)) Stop("a rod shot did not start Zahir's fight");
            string began = "";
            for (int m = 2; m >= 0; m--) {
                Party.Mode = (Difficulty)m;
                began += $" {m} {(dunes.StartFight(1, true, fromRod: true) ? "yes" : "no")}";
            }
            Stop("a rod shot begins a battle with a pack, by difficulty:" + began);
#elif T_PAUSE
            // the battle with the Orrery, with the list of techs open and time standing still: does the collector ever hold a frame up?
            Party.Join(2);
            Grow(10);
            Party.Mode = Difficulty.Normal;
            var pf = new Field("orrery", 17, 7, Dir.Up);
            pf.Map.Remove(pf.Map.PropAt(17, 10));
            pf.Run(null);
            Game.Current = pf;
            if (!pf.StartFight(9, true)) Stop("the Orrery does not fight");
            Waits.Watch(9000);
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
#elif T_GRAVES
            // the second act: Rafi and Tik, on their way to wake Samira
            Party.Join(2); Tools(4);
            Party.Set(Flag.SealsSet); Party.Set(Flag.ShadeBeaten); Party.Set(Flag.SamiraRests);
            Party.Leave(1); Party.Set(Flag.LampFailed); Party.Set(Flag.NoorStays);
            Grow(15);
#if T_WAKE
            Party.Set(Flag.SeenGraves);
            Game.Current = new Field("graves", 18, 16, Dir.Down);
            Field.Now.Run(Act2.SamiraWakes(Field.Now, (Graves)Field.Now.Map));
#else
            Game.Current = new Field("graves", 18, 2, Dir.Down);
#endif
#elif T_WILDS
            Act2Party(16);
            Game.Current = new Field("wilds", 2, 27, Dir.Right);
#elif T_HILLS
            Act2Party(16);
            Game.Current = new Field("hills", 11, 33, Dir.Up);
#elif T_MINEDOOR
            Act2Party(16);
            Party.Set(Flag.SeenHills);
            Game.Current = new Field("hills", 45, 10, Dir.Up);
#elif T_MINE
            Act2Party(17);
            Party.Set(Flag.MetBashir); Party.Set(Flag.MineOpen);
            Game.Current = new Field("mine", 17, 18, Dir.Up);
#elif T_PLATE
            // on the plate, off it again, and then the stone
            Act2Party(17);
            Party.Set(Flag.MetBashir); Party.Set(Flag.MineOpen); Party.Set(Flag.SeenMine);
            Game.Current = new Field("mine", 27, 11, Dir.Up);
#elif T_MINE3
            Act2Party(17);
            Party.Set(Flag.MetBashir); Party.Set(Flag.MineOpen);
            Game.Current = new Field("mine3", 21, 29, Dir.Up);
#elif T_MINE2
            Act2Party(17);
            Party.Set(Flag.MetBashir); Party.Set(Flag.MineOpen);
            Game.Current = new Field("mine2", 17, 22, Dir.Up);
#elif T_WOOD
            Act2Party(18);
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron); Party.Set(Flag.Axe);
            Game.Current = new Field("wood", 10, 1, Dir.Down);
#elif T_HEART
            Act2Party(19);
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron); Party.Set(Flag.Axe);
            Game.Current = new Field("heart", 17, 31, Dir.Up);
#elif T_ROOT
            Act2Party(19);
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron); Party.Set(Flag.Axe);
            Game.Current = new Field("heart", 17, 13, Dir.Up);
#elif T_SALT || T_QAMAR || T_LOOM || T_LOOM2 || T_VEIL || T_SPIN || T_WICKHOME
            // the wick (Qamar.cs)
            Act2Party(20);
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron); Party.Set(Flag.Axe); Party.Set(Flag.RootYielded); Party.Set(Flag.Heartwood); Party.Set(Flag.KindlingHome);
#if T_SALT
            Game.Current = new Field("salt", 47, 2, Dir.Down);
#elif T_QAMAR
            Game.Current = new Field("qamar", 44, 13, Dir.Left);
#else
            Party.Set(Flag.SeenSalt); Party.Set(Flag.SeenQamar); Party.Set(Flag.MetZaynab);
            Party.Class = Role.Magician;
#if T_LOOM
            Game.Current = new Field("loom", 21, 30, Dir.Up);
#elif T_LOOM2
            Party.Set(Flag.SeenLoom);
            Game.Current = new Field("loom2", 7, 27, Dir.Up);
#elif T_VEIL
            Party.Set(Flag.SeenLoom);
            Game.Current = new Field("veil", 17, 16, Dir.Up);
#elif T_SPIN
            // the veil is undone: the spools, east, middle, west
            Party.Set(Flag.SeenLoom); Party.Set(Flag.VeilBeaten);
            Game.Current = new Field("veil", 22, 9, Dir.Right);
#elif T_WICKHOME
            Party.Set(Flag.SeenLoom); Party.Set(Flag.VeilBeaten); Party.Set(Flag.Wick);
            Game.Current = new Field("town", 21, 11, Dir.Up);
#endif
#endif
#elif T_STAIRS
            // down from Halim's room with the wick, into the pack below, as the author met it: a battle won on the stairs
            // must not send the party back up them
            {
                Chapters.Apply(17, Difficulty.Normal);
                int again = 0;
                for (int turn = 0; turn < 6; turn++) {
                    Party.RestAll();
                    var f = new Field("loom2", 35, 5, Dir.Down);
                    Game.Current = f;
                    int k = 0;
                    foreach (Foe e in f.Map.Foes) if (e.Pack == 5) { e.X = e.HomeX = (k == 0 ? 30 : 33) * 32 + 16; e.Y = e.HomeY = (5 + k++) * 32 + 28; }
                    f.StartFight(5, false);
                    while (f.Fight != null) { Game.Frame++; f.Update(); }
                    for (int i = 0; i < 90; i++) { Game.Frame++; f.Update(); }
                    if (Game.Fading) again++;
                    v32.GCCollect();
                }
                Debug.Stop($"battles that end on the stairs: {again} of 6");
            }
#elif T_SEA
            // the oil (Sea.cs): one scene after the other
#if T_SHADELAMP
            Chapters.Apply(17, Difficulty.Normal);
            Game.Current = new Field("deep", 18, 8, Dir.Up);
#elif T_WHITE
            Chapters.Apply(18, Difficulty.Normal);
            Game.Current = new Field("salt", 52, 15, Dir.Right);
#elif T_SHORE
            Chapters.Apply(18, Difficulty.Normal);
            Game.Current = new Field("shore", 2, 15, Dir.Right);
#elif T_SIEGE
            Chapters.Apply(18, Difficulty.Normal);
            Party.Set(Flag.SeenShore);
            Game.Current = new Field("shore", 19, 12, Dir.Right);
#elif T_MARSA
            Chapters.Apply(18, Difficulty.Normal);
            Party.Set(Flag.SeenShore); Party.Set(Flag.SiegeLifted);
            Game.Current = new Field("marsa", 2, 12, Dir.Right);
#elif T_BEHINDSTAIR
            // Tik's choice begins before One, and from no tile past the walls of the stair
            {
                Chapters.Apply(18, Difficulty.Normal);
                Party.Set(Flag.SeenShore); Party.Set(Flag.SiegeLifted); Party.Set(Flag.SeenMarsa);
                var f = new Field("marsa", 13, 17, Dir.Down);
                int before = 0, behind = 0;
                for (int y = 16; y < 30; y++)
                    for (int x = 0; x < 26; x++) {
                        if (f.Map.Solid[y * f.Map.W + x]) continue;
                        f.Player.X = x * 32 + 16; f.Player.Y = y * 32 + 28;
                        if (f.Map.Step(f) == null) continue;
                        if (y < 21 && x >= 10 && x <= 16) before++; else behind++;
                    }
                Debug.Stop($"Tik's choice: from {(before > 0 ? "before One" : "nowhere")}, {behind} tiles elsewhere");
            }
#elif T_TIKSTAYS
            Chapters.Apply(18, Difficulty.Normal);
            Party.Set(Flag.SeenShore); Party.Set(Flag.SiegeLifted); Party.Set(Flag.SeenMarsa);
            Game.Current = new Field("marsa", 13, 17, Dir.Down);
#elif T_STAIR
            Chapters.Apply(19, Difficulty.Normal);
            Game.Current = new Field("stair", 21, 5, Dir.Down);
#elif T_BLACK
            Chapters.Apply(19, Difficulty.Normal);
            Party.Set(Flag.SeenStair);
            Game.Current = new Field("black", 8, 5, Dir.Down);
#elif T_SEABED
            Chapters.Apply(20, Difficulty.Normal);
#if T_CALM
            Party.Set(Flag.SeenSeabed);
            Game.Current = new Field("seabed", 17, 14, Dir.Up);
            foreach (Foe e in Field.Now.Map.Foes) if (e.Kind == FoeKind.Goad) e.Hp = 1;
#else
            Game.Current = new Field("seabed", 17, 17, Dir.Up);
#endif
#else
            Chapters.Apply(20, Difficulty.Normal);
            Party.Set(Flag.SeenSeabed); Party.Set(Flag.BeastCalm); Party.Set(Flag.Oil);
#if T_UPAGAIN
            Game.Current = new Field("marsa", 13, 18, Dir.Down);
#elif T_OILHOME
            Party.Set(Flag.OneRests);
            Game.Current = new Field("town", 21, 12, Dir.Up);
#else
            // the ending
            Party.Set(Flag.OneRests); Party.Set(Flag.OilHome); Party.Set(Flag.LampLit);
            Game.Current = new Field("town", 21, 10, Dir.Up);
#endif
#endif
#elif T_BRANCH
            // the Old Root has given in: the branch, for the axe
            Act2Party(19);
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron); Party.Set(Flag.Axe); Party.Set(Flag.SeenMarsh);
#if T_ROOTGATE
            // the whole way: through the heartwood before the clearing, the fight, and only then the branch
            Game.Current = new Field("heart", 16, 17, Dir.Up);
#else
            Party.Set(Flag.RootYielded);
            Game.Current = new Field("heart", 17, 6, Dir.Up);
#endif
#elif T_KINDLING
            // home with the heartwood: the end of what there is of the second act
            Act2Party(19);
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron); Party.Set(Flag.Axe); Party.Set(Flag.Heartwood);
            Game.Current = new Field("town", 21, 11, Dir.Up);
#elif T_FORGE
            // in front of Bashir with the star iron: the axe
            Act2Party(17);
            Party.Set(Flag.SeenWilds); Party.Set(Flag.MetBashir); Party.Set(Flag.ForgeLit); Party.Set(Flag.MineOpen); Party.Set(Flag.StarIron); Party.Set(Flag.WardenBeaten);
            Game.Current = new Field("wilds", 46, 18, Dir.Up);
#elif T_ATLAS
            Game.Current = new Atlas.Sheets();
#elif T_MAPPAGE
            // the map page: from the start of the dunes, or (T_LATE) well into the second act
#if T_LATE
            Act2Party(17);
            foreach (string m in new[] { "dunes", "canyon", "marsh", "graves" }) Atlas.Reveal(m);
            Party.Set(Flag.SeenWilds); Party.Set(Flag.MetBashir);
            Game.Current = new Field("wilds", 11, 14, Dir.Up);
            for (int i = 2; i < 46; i += 2) Atlas.Look("wilds", i, i < 18 ? 27 : i < 32 ? 31 : 21);
            for (int i = 2; i < 28; i += 2) Atlas.Look("wilds", 11, i);
#else
            Game.Current = new Field("dunes", 24, 20, Dir.Down);
            for (int i = 2; i < 13; i++) Atlas.Look("dunes", 31, i);
            for (int i = 13; i < 21; i++) Atlas.Look("dunes", 24, i);
#endif
            Game.Current = new PauseMenu(Field.Now, PauseMenu.MapPage);
#elif T_FLOORS
            // the map page on every floor of every labyrinth, all of it seen, 20 frames each
            Act2Party(19);
            Game.Current = new FloorShow();
#elif T_SAVE
            // a save comes back as it went: who walks, in which order, the flags, the language, the map
            Act2Party(16);
            Atlas.Reveal("wilds");
            int cells = Atlas.Count();
            Party.Set(Flag.MetBashir); Party.Set(Flag.StarIron);
            if (Lang.Now == 0) Lang.Now = 1;
            Party.Gold = 1234;
            Party.Save("wilds", 0);
            Lang.Now = 0;
            Party.NewGame();
            Party.PeekLanguage();
            Party.Load(0);
            string who = "";
            foreach (Hero h in Party.Members) who += " " + h.Name;
            Debug.Stop($"loaded:{who}, {Party.Gold}, iron {Party.Is(Flag.StarIron)}, axe {Party.Is(Flag.Axe)}, language {Lang.Now}, {Party.AreaName}, map {(Atlas.Count() == cells ? "kept" : "lost")}");
#elif T_SLOTS
            // the four slots (../engine/Slots.cs)
            Stop(Slots.Try("inn"));
#elif T_WAITS && !T_SLOTPAGE
            // no WAIT is missed at any door, nor in saving, loading and going on (../engine/Waits.cs)
            Game.Current = Waits.Start();
#elif T_SLOTPAGE
            // ... and their page, with the pad: at a lantern, with a new story and no slot free
            Slots.Try("inn");
            Party.NewGame();
            Party.Gold = 4321;
            Game.Current = new Field("inn", 8, 6, Dir.Up);
            Field.Now.Run(Slots.TryPage(Field.Now));
#elif T_SLOTTITLE
            // ... and at the title
            Slots.Try("inn");
            Game.Current = new TitleScene();
            Game.Current.Enter();
#elif T_SAVESEA
            // the same with the Shade in Tik's place, small keys, and what is past 0x5145
            Chapters.Apply(20, Difficulty.Normal);
            Party.Keys[4] = 1; Party.Set(Flag.OneRests);
            int hp = Party.All[4].MaxHp, was = 0, now = 0;
            for (int i = 0; i < Party.PerMap * Party.Maps; i++) if (Party.IsDone(i)) was++;
            Party.Save("inn4", 0);
            Party.NewGame();
            Party.Load(0);
            for (int i = 0; i < Party.PerMap * Party.Maps; i++) if (Party.IsDone(i)) now++;
            string who = "";
            foreach (Hero h in Party.Members) who += " " + h.Name;
            Debug.Stop($"loaded:{who}, {Party.All[4].MaxHp == hp}, {was == now}, keys {Party.Keys[4]}, rests {Party.Is(Flag.OneRests)}, {Party.AreaName}");
#elif T_LOADOLD
            // a save of version 0x5142 or 0x5143 still loads
            Party.PeekLanguage();
            Party.Load(0);
            string who = "";
            foreach (Hero h in Party.Members) who += " " + h.Name;
            Debug.Stop($"old save:{who}, {Party.Gold}, star {Party.Is(Flag.SealStar)}, language {Lang.Now}, {Party.AreaName}, map {Atlas.Count()}, wilds {Party.Is(Flag.MetBashir)}, Samira {Party.All[3].Level}, Shade {Party.All[4].Level}");
#elif T_HOMEACT2
            // Homecoming: the Lamp will not take, Noor stays, Rafi and Tik go on
            Party.Join(2);
            Tools(4);
            Party.Set(Flag.SealsSet); Party.Set(Flag.ShadeBeaten);
            Grow(15);
            Game.Current = new Field("town", 21, 10, Dir.Up);
#elif T_BALANCE
#if T_WEEPER
            // from a party that hurried to one that did everything
            shade = true;
            foreach (int g in new[] { 5, 6, 7 })
                for (int l = 19; l <= 23; l += 2) Try("WEEPER", l, g, 3, FoeKind.Goad, FoeKind.Goad, FoeKind.Goad, FoeKind.Goad, FoeKind.Weeper);
#elif T_OIL
            // the Shade in Tik's place, from Marsa on
            shade = true;
            Try("eels", 22, 6, 3, FoeKind.BlackEel, FoeKind.BlackEel, FoeKind.BrineJelly);
            Try("drowned", 22, 6, 3, FoeKind.Drowned, FoeKind.Drowned, FoeKind.Lampfish);
            Try("anchor", 23, 6, 3, FoeKind.AnchorGolem, FoeKind.BlackEel, FoeKind.BlackEel);
            for (int l = 21; l <= 25; l += 2) Try("WEEPER", l, 7, 3, FoeKind.Goad, FoeKind.Goad, FoeKind.Goad, FoeKind.Goad, FoeKind.Weeper);
            shade = false; samira = true;
            Try("hounds", 21, 6, 3, FoeKind.BrineHound, FoeKind.BrineHound, FoeKind.BrineHound);
            Try("crabs", 21, 6, 3, FoeKind.SaltCrab, FoeKind.SaltCrab, FoeKind.Glare);
#elif T_ACT2
            samira = true;
            Try("wolves", 15, 5, 3, FoeKind.DuskWolf, FoeKind.DuskWolf, FoeKind.GloomBat);
            Try("golem+wolf", 16, 5, 3, FoeKind.CoalGolem, FoeKind.DuskWolf);
            Try("wisps", 16, 5, 3, FoeKind.CinderWisp, FoeKind.CinderWisp, FoeKind.DuskWolf);
            Try("spiders", 16, 5, 3, FoeKind.OreSpider, FoeKind.CoalGolem, FoeKind.GloomBat);
            Try("mine3", 17, 5, 3, FoeKind.CoalGolem, FoeKind.OreSpider, FoeKind.OreSpider);
            for (int l = 15; l <= 18; l++) Try("WARDEN", l, 5, 3, FoeKind.IronWarden);
            for (int l = 16; l <= 17; l++) Try("WARDEN, old gear", l, 4, 3, FoeKind.IronWarden);
            Try("moss+toad", 18, 5, 3, FoeKind.MossGolem, FoeKind.BrambleToad, FoeKind.Lantern);
            Try("toads", 18, 5, 3, FoeKind.BrambleToad, FoeKind.BrambleToad, FoeKind.Lantern);
            for (int l = 18; l <= 20; l++) Try("OLD ROOT", l, 5, 3, FoeKind.OldRoot);
            Try("salt", 19, 5, 3, FoeKind.SaltScorp, FoeKind.SaltScorp, FoeKind.Mirage);
            Try("salt golem", 19, 5, 3, FoeKind.SaltGolem, FoeKind.Mirage);
            Party.Class = Role.Magician;
            Try("moths", 19, 5, 3, FoeKind.ClothMoth, FoeKind.LoomSpider, FoeKind.ClothMoth);
            Try("patchwork", 20, 5, 3, FoeKind.RagKing, FoeKind.LoomSpider);
            for (int l = 20; l <= 22; l++) Try("LONG VEIL, magician", l, 5, 3, FoeKind.LongVeil);
            Try("LONG VEIL, magician, new gear", 21, 6, 3, FoeKind.LongVeil);
            Party.Class = Role.Fighter;
            Try("LONG VEIL, fighter", 21, 5, 3, FoeKind.LongVeil);
            samira = false;
            for (int l = 14; l <= 15; l++) Try("SHADE (Noor)", l, 5, 3, FoeKind.Shade);
#elif !T_LATE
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
#elif T_PLACES
            // every battle from every spot it can begin on: has everybody a place? (../engine/Places.cs)
            Party.Join(2);
            Places.Look("new", Area.Names);
            foreach (int n in new[] { 4, 9, 13, 17, 19 }) { Chapters.Apply(n, Difficulty.Normal); Places.Look($"ch{n}", Area.Names); }
            Debug.Stop(Places.Result());
#elif T_LOOK
            LookRound();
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
#elif T_CAST
            Game.Current = new CastScene();
            Game.Current.Enter();
#elif T_LEVELUP
            // a level-up heals on Easy; on Normal and Hard the damage and the spent MP stay
            string said = "";
            for (int m = 0; m < 3; m++) {
                Party.NewGame();
                Party.Mode = (Difficulty)m;
                Hero h = Party.All[0];
                h.Gain(Hero.XpFor(h.Level) - h.Xp);
                h.Hp -= 10; h.Mp -= 2;
                h.Gain(Hero.XpFor(h.Level) - h.Xp);
                said += $" {Party.ModeName} {h.MaxHp - h.Hp}/{h.MaxMp - h.Mp}";
            }
            Debug.Stop("level-up, missing hp/mp:" + said);
#elif T_GETUP
            // after a battle won, who fell: up on Easy; on Normal and Hard Rafi at 1 HP, Noor still down
            string said = "";
            for (int m = 0; m < 3; m++) {
                Party.NewGame();
                Party.Mode = (Difficulty)m;
                Party.Join(1);
                foreach (Hero h in Party.Members) h.Hp = 0;
                Party.GetUp();
                said += $" {Party.ModeName} {Party.All[0].Hp},{Party.All[1].Hp}";
            }
            Debug.Stop("fallen, hp after a battle won:" + said);
#endif
        }
    }
#endif
}
