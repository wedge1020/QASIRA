// World.cs -- the country past the first cistern: the Red Canyon and its star tower, the Reed Sea and
// its shrine, the buried palace. The dungeons are drawn with letters: see Area.Letters.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// What a chest holds besides an Item (0 and up) and rupees (-1).
    public static class Loot
    {
        public const int Key = 50, Date = 51, Fig = 52, Tool = 100;     // Tool + a Flag
        public const int Gear = 60;             // Gear + a hero * 2 (+ 1: armour): the best there is
    }

    /// Maps that keep what was done to them, by their Number.
    public abstract class Drawn : Area
    {
        protected Drawn(int number) { Number = number; Wild = Dark = true; }
        protected void Carve(int x, int y, int w, int h) { Rect('.', x, y - 2, w, h + 2); }
        protected IEnumerator<int> NoEmber(Lamp l)
        {
            yield return 40;
            Unlight();
            yield return Dialog.Tell(Tr("The fire catches, shivers, and dies. Without its ember, nothing here will stay lit.", "El fuego prende, tiembla y se apaga. Sin su brasa, aquí no dura ningún fuego.",
                                        "Le feu prend, frissonne et meurt. Sans sa braise, rien ne restera allumé ici."));
        }
        protected int Id(int n) => Number * Party.PerMap + n;
        protected void Chest(int n, int x, int y, int item, int count) { AddChest(Party.Drawn + Id(n), x, y, item, count); }
    }

    // ==================================================================== the Red Canyon
    public class Canyon : Drawn
    {
        public Canyon() : base(0) { }

        protected override void Build()
        {
            Title = Tr("The Red Canyon", "El Cañón Rojo", "Le Canyon Rouge");
            Song = Music.canyon;
            bool glow = Party.Is(Flag.SealStar);        // its ember is back: the beacon burns
            Tint = Party.Is(Flag.LampLit) ? 0xFFC0D0FF : glow ? 0xFFA8B8F0 : 0xFF90A0E0;
            Size(56, 42, '^');
            Carve(0, 20, 12, 4);                // from the dunes
            Carve(10, 16, 13, 13);
            Carve(23, 21, 7, 3);
            Carve(28, 15, 15, 14);              // the camp
            Carve(35, 11, 3, 5);
            Carve(24, 5, 24, 7);                // before the tower
            Carve(14, 9, 3, 8);                 // behind the rocks, north
            Carve(6, 5, 13, 5);
            Carve(33, 28, 3, 6);                // south
            Carve(22, 32, 26, 6);
            Carve(48, 33, 6, 4);
            Carve(53, 33, 3, 3);                // the smiths' road, to the wilds
            Carve(43, 20, 8, 3);                // behind the rocks, east
            Carve(47, 14, 7, 9);

            Put(T.RUIN, 41, 4, 3, 3, 2, 1);
            Open(42, 6); Block(41, 5, 1, 2); Block(43, 5, 1, 2); Block(42, 5, 1, 1);
            Put(T.OBEL, 39, 4, 1, 3, 2, 1); Put(T.OBEL, 45, 4, 1, 3, 2, 1);
            Put(T.TENT2, 30, 16, 3, 2, 1, 1);
            Put(T.SCOPE, 37, 16, 2, 2, 1, 1);
            AddLamp(33, 19, glow); AddLamp(38, 8, glow); AddLamp(46, 8, glow);
            if (glow) Lights.Add(new Light(42 * 32 + 16, 5 * 32, 4f, 0xFF285080));
            Put(T.CRATE, 29, 18); Put(T.BARREL, 29, 19);
            SaveLamp(31, 19, false);
            Put(T.SKULLR, 18, 24, 2, 2, 1, 1); Put(T.SKULLR, 44, 35, 2, 2, 1, 1);
            Put(T.CARTW, 13, 18, 2, 2, 1, 1); Put(T.CARTW, 25, 36, 2, 2, 1, 1);
            Put(T.ROCK2, 40, 25, 2, 2, 1, 1); Put(T.ROCK2, 27, 8, 2, 2, 1, 1);
            Put(T.COLUMN, 35, 5, 1, 2, 1, 1); Put(T.COLUMN, 47, 8, 1, 2, 1, 1);
            Flat(T.BONES, 20, 18, 2, 1); Flat(T.BONES, 36, 33, 2, 1);
            AddProp(PropKind.Post, 11, 21, 0).Text = Tr("EAST: the Star Tower. SOUTH: the Bone Yard, and past it the smiths' road to the wilds. Mind the vultures.", "ESTE: la Torre de las Estrellas. SUR: el Osario y, más allá, el camino de los herreros a las tierras salvajes. Cuidado con los buitres.",
                                                        "EST : la Tour des Étoiles. SUD : le Champ d'Os et, passé celui-ci, le chemin des forgerons vers les terres sauvages. Gare aux vautours.");
            AddProp(PropKind.Post, 47, 33, 0).Text = Tr("EAST: the smiths' road, to the wilds.", "ESTE: el camino de los herreros, a las tierras salvajes.",
                                                        "EST : le chemin des forgerons, vers les terres sauvages.");
            Scatter(T.ROCK, 41, 5, true);
            Scatter(T.BUSH, 97, 2, true);
            for (int i = 0; i < 3; i++) { AddProp(PropKind.Rock, 14 + i, 14, Id(i)); AddProp(PropKind.Rock, 44, 20 + i, Id(3 + i)); AddProp(PropKind.Fence, 54, 33 + i, Id(12 + i)); }

            if (!Party.Is(Flag.MetIdris) || !Party.Is(Flag.ShadeBeaten)) AddNpc("idris", Actor.NewRows + 1, 35, 18, Dir.Down);
            AddFoe(FoeKind.EmberJelly, 13, 25, 0); AddFoe(FoeKind.StoneScorp, 20, 21, 0); AddFoe(FoeKind.Vulture, 21, 26, 0);
            AddFoe(FoeKind.EmberJelly, 36, 13, 0); AddFoe(FoeKind.Vulture, 34, 30, 0); AddFoe(FoeKind.StoneScorp, 24, 34, 0);
            AddFoe(FoeKind.EmberJelly, 16, 26, 1); AddFoe(FoeKind.EmberJelly, 18, 27, 1); AddFoe(FoeKind.StoneScorp, 17, 28, 1);
            AddFoe(FoeKind.Vulture, 31, 8, 2); AddFoe(FoeKind.StoneScorp, 32, 10, 2); AddFoe(FoeKind.Vulture, 33, 7, 2);
            AddFoe(FoeKind.RedGolem, 41, 34, 3); AddFoe(FoeKind.Vulture, 39, 36, 3);
            AddFoe(FoeKind.StoneScorp, 11, 7, 4); AddFoe(FoeKind.StoneScorp, 13, 8, 4); AddFoe(FoeKind.EmberJelly, 12, 6, 4);
            Chest(6, 7, 7, Loot.Date, 1);
            Chest(7, 52, 34, Loot.Tool + (int)Flag.CamelBell, 1);
            Chest(8, 52, 16, Loot.Fig, 1);
            Chest(9, 41, 28, (int)Item.Flask, 2);
            Chest(10, 23, 33, -1, 160);
            Chest(11, 46, 10, (int)Item.Ash, 1);

            AddWarp(0, 20, 1, 4, "dunes", 61, 21, Dir.Left);
            AddWarp(42, 6, 1, 1, "tower", 17, 26, Dir.Up);
            AddWarp(55, 33, 1, 3, "wilds", 1, 27, Dir.Right);
        }

        public override IEnumerator<int> Talk(Npc n) => Quest.Idris(Field.Now);
        // the braziers are the beacon's: a spark is not enough for them
        public override IEnumerator<int> LampLit(Lamp l) => NoEmber(l);
        public override IEnumerator<int> Step(Field f) => !Party.Is(Flag.MetIdris) && f.Player.X > 29 * 32 ? Quest.Idris(f) : null;
    }

    /// The star tower: keys, a stone, and a flooded hall.
    public class Tower : Drawn
    {
        public Tower() : base(1) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The Star Tower", "La Torre de las Estrellas", "La Tour des Étoiles");
            Song = Music.tower;
            Tint = 0xFFE8C0A8;
            Dungeon = 0;
            GateWhen = "o";
            Goods = new[] { Loot.Date, 1, (int)Item.Honey, 2, Loot.Tool + (int)Flag.Keel, 1, Loot.Key, 1 };
            Loners = new[] { FoeKind.Spider, FoeKind.Spider };
            Packs = new[] { FoeKind.Spider, FoeKind.Sentry, FoeKind.Spider, FoeKind.Scarab, FoeKind.Spider, FoeKind.Scarab };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "############t#########t############",
                "###########_____________###########",
                "###########_____________###########",
                "###########___f__>______###########",
                "######t####=============####t######",
                "#####______=============______#####",
                "#####__C___=============__C___#####",
                "#####______=============______#####",
                "###########=============###########",
                "###########=============###########",
                "###########_____________##_______##",
                "###########_I_________I_##___C___##",
                "###########___1_1_1_____##_______##",
                "#################L###########G#####",
                "######t##########l#########t#g#####",
                "####______####_______####________##",
                "####__2___####_I___I_####____o___##",
                "####_2____________________f______##",
                "####__2___####_______####____B___##",
                "####__C___####_I___I_####________##",
                "##############_______##############",
                "##############__*____##############",
                "##############_____S_##############",
                "##############_______##############",
                "##############_______##############",
                "##############___<___##############",
                "###################################",
            });
        }
        protected override string[] Tablets() => new[] {
            Tr("\"What will not open may want a weight.\" Below, in a hurry: \"If you push a stone into a corner, go out and come back. It sulks and returns.\"",
               "\"Lo que no se abre quizá pida un peso.\" Debajo, con prisa: \"Si arrinconas una piedra, sal y vuelve a entrar. Se enfurruña y regresa a su sitio.\"",
               "« Ce qui ne veut pas s'ouvrir attend peut-être un poids. » Dessous, à la hâte : « Si une pierre se coince dans un angle, sortez et revenez. Elle boude, puis elle reprend sa place. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "orrery", 17, 28, Dir.Up);
            else AddWarp(x, y, 1, 1, "canyon", 42, 8, Dir.Down);
        }
    }

    /// The top of the tower, and what turns there.
    public class Orrery : Drawn
    {
        public Orrery() : base(2) { }

        protected override void Build()
        {
            Title = Tr("The Hall of Planets", "La Sala de los Planetas", "La Salle des Planètes");
            Song = Music.tower;
            Tint = 0xFFF0B8A0;
            Dungeon = 0;
            GateWhen = "bo";
            Goods = new[] { Loot.Key, 1, Loot.Fig, 1 };
            LampOrder = new[] { 3, 2, 1 };
            Packs = new[] { FoeKind.Scarab, FoeKind.Sentry, FoeKind.Spider, FoeKind.Scarab, FoeKind.Spider };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "###########t###########t###########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "#################G#################",
                "#################g#################",
                "###########_____________###########",
                "###########_b____b____b_###########",
                "###########_____________###########",
                "###########___*______S__###########",
                "###########_____________###########",
                "#################L#################",
                "#####t###########l#########t#######",
                "####________###_____###_________###",
                "####_o____o_###__1__###____2____###",
                "####________________________2___###",
                "####_B____B_###__1__###___2_____###",
                "####________###_____###____C____###",
                "#######G#######_____###############",
                "#######g#######_____###############",
                "####________###_____###############",
                "####___C____###_____###############",
                "####________###_____###############",
                "###############__<__###############",
                "###################################",
            });
            Flat(T.STARP, 16, 5, 3, 3);
            Deco[4 * W + 11] = -1;
            Put(T.PILLAR, 11, 3, 1, 2, 1, 1); Put(T.PILLAR, 23, 3, 1, 2, 1, 1);
            Put(T.PILLAR, 11, 7, 1, 2, 1, 1); Put(T.PILLAR, 23, 7, 1, 2, 1, 1);
            if (!Party.Is(Flag.SealStar)) AddFoe(FoeKind.Orrery, 17, 6, 9);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"As the sun goes, so go the fires: first the east, then the noon, then the west.\"", "\"Como va el sol, van los fuegos: primero el este, luego el mediodía, luego el oeste.\"",
               "« Ainsi va le soleil, ainsi vont les feux : d'abord l'est, puis midi, puis l'ouest. »") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "tower", 17, 4, Dir.Up); }
        public override IEnumerator<int> BossSpeaks(Foe boss) => Quest.OrreryWakes(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Quest.SealWon(Field.Now, Flag.SealStar) : base.PackDone(pack);
    }

    // ==================================================================== the Reed Sea
    public class Marsh : Drawn
    {
        public Marsh() : base(3) { }

        void Isle(int cx, int cy, int rx, int ry)
        {
            Blob('.', cx, cy, rx, ry);
            Blob('"', cx, cy, rx - 1, ry - 1);
        }

        protected override void Build()
        {
            Title = Tr("The Reed Sea", "El Mar de Juncos", "La Mer de Roseaux");
            Song = Music.marsh;
            bool glow = Party.Is(Flag.SealMoon);        // its ember is back: the village is lit
            Tint = Party.Is(Flag.LampLit) ? 0xFFF0FFE8 : glow ? 0xFFE8DCC0 : 0xFFD8C898;
            Size(64, 46, '~');
            Isle(50, 22, 7, 5);                 // where one lands
            Isle(27, 22, 14, 9);                // the village
            Isle(30, 5, 8, 4);
            Isle(47, 38, 9, 5);
            Isle(10, 38, 7, 5);
            Isle(9, 10, 8, 7);                  // the shrine
            Isle(56, 8, 5, 4);
            Rect(',', 18, 21, 18, 2);
            Rect('-', 40, 21, 4, 2);            // jetties
            Rect('-', 27, 30, 2, 4);
            Rect('.', 9, 41, 3, 5);             // south, to the Whisperwood

            Roof(16, 14, 7, T.SIGN_INN, 3);
            Roof(29, 14, 7, T.SIGN_SHOP, 3);
            Roof(17, 24, 6, -1, 2);
            Roof(31, 24, 6, -1, 2);
            Put(T.STALL2, 25, 18, 3, 2, 1, 1);
            AddLamp(26, 25, glow);
            Put(T.CRATEF, 36, 20); Put(T.BARREL, 24, 20); Put(T.POT, 15, 19);
            Lantern(19, 20, glow); Lantern(34, 20, glow); Lantern(28, 28, glow); Lantern(40, 24, glow);
            AddProp(PropKind.Post, 47, 20, 0).Text = Tr("WEST: Reedhaven, soup at all hours. NORTH-WEST: the Moon Shrine. SOUTH-WEST: the Whisperwood. Do not feed the crocodiles.", "OESTE: Juncal, sopa a todas horas. NOROESTE: el Santuario de la Luna. SUROESTE: el Bosque Susurrante. No dar de comer a los cocodrilos.",
                                                        "OUEST : Roselière, soupe à toute heure. NORD-OUEST : le Sanctuaire de la Lune. SUD-OUEST : le Bois aux Murmures. Ne pas nourrir les crocodiles.");
            AddProp(PropKind.Post, 8, 41, 0).Text = Tr("SOUTH: the Whisperwood. If it speaks to you, you are close.", "SUR: el Bosque Susurrante. Si os habla, es que estáis cerca.",
                                                       "SUD : le Bois aux Murmures. S'il vous parle, vous êtes tout près.");
            SaveLamp(50, 20, false);
            Mangrove(45, 24); Mangrove(54, 21); Mangrove(26, 4); Mangrove(34, 5); Mangrove(41, 38); Mangrove(53, 36);
            Mangrove(6, 36); Mangrove(14, 38); Mangrove(3, 9); Mangrove(15, 11); Mangrove(56, 6); Mangrove(38, 17);
            foreach (int at in new[] { 42 + 14 * 100, 40 + 28 * 100, 20 + 34 * 100, 12 + 24 * 100, 20 + 7 * 100, 44 + 10 * 100, 58 + 30 * 100, 34 + 38 * 100, 6 + 24 * 100, 24 + 38 * 100 })
                Deco[at / 100 * W + at % 100] = T.LILY;
            // the shrine
            Put(T.RUIN, 8, 4, 3, 3, 2, 1);
            Open(9, 6); Block(8, 5, 1, 2); Block(10, 5, 1, 2); Block(9, 5, 1, 1);
            Put(T.SNAKEST, 6, 5, 1, 2, 1, 1); Put(T.SNAKEST, 12, 5, 1, 2, 1, 1);

            AddNpc("ibis", Actor.NewRows, 23, 20, Dir.Down);
            AddNpc("fisher", Actor.NewRows + 3, 39, 22, Dir.Right);
            AddNpc("fisher2", Actor.NewRows + 3, 29, 26, Dir.Left).Wanders = true;
            AddNpc("cook", 4, 26, 17, Dir.Down);

            AddFoe(FoeKind.Toad, 29, 6, 1); AddFoe(FoeKind.Toad, 31, 7, 1); AddFoe(FoeKind.BogCobra, 32, 5, 1);
            AddFoe(FoeKind.Croc, 48, 38, 2); AddFoe(FoeKind.Toad, 46, 40, 2); AddFoe(FoeKind.Toad, 50, 37, 2);
            AddFoe(FoeKind.MarshWisp, 10, 37, 3); AddFoe(FoeKind.BogCobra, 11, 40, 3); AddFoe(FoeKind.MarshWisp, 8, 39, 3);
            AddFoe(FoeKind.Croc, 9, 12, 4); AddFoe(FoeKind.MarshWisp, 7, 13, 4);
            AddFoe(FoeKind.Toad, 57, 9, 0); AddFoe(FoeKind.BogCobra, 43, 37, 0); AddFoe(FoeKind.BogCobra, 13, 9, 0);
            Chest(0, 28, 3, Loot.Date, 1);
            Chest(1, 51, 39, -1, 260);
            Chest(2, 9, 35, Loot.Fig, 1);
            Chest(3, 55, 9, (int)Item.Soup, 2);
            Chest(4, 35, 28, (int)Item.Leaf, 3);

            AddWarp(63, 20, 1, 5, "dunes", 2, 14, Dir.Right);
            AddWarp(19, 17, 1, 1, "inn2", 7, 8, Dir.Up);
            AddWarp(32, 17, 1, 1, "shop2", 7, 8, Dir.Up);
            AddWarp(9, 6, 1, 1, "shrine", 17, 20, Dir.Up);
            AddWarp(9, 45, 3, 1, "wood", 10, 1, Dir.Down);
        }

        // a house thatched with reeds
        void Roof(int x, int y, int w, int sign, int door)
        {
            House(x, y, w, false, door, sign);
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < w; i++) {
                    int part = i == 0 ? 0 : i == w - 1 ? 2 : 1, at = (y + j) * W + x + i;
                    if (j == 0) Over[at] = T.ROOF3 + part; else Deco[at] = T.ROOF3 + 32 + part;
                }
        }

        void Mangrove(int x, int y)
        {
            Put(T.MANGRO, x - 1, y - 2, 3, 3, 2, 0);
            Block(x, y, 1, 1);
        }

        public override IEnumerator<int> LampLit(Lamp l) => NoEmber(l);
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenMarsh) ? null : Quest.MarshSeen();
        public override IEnumerator<int> Talk(Npc n) => Quest.Reedhaven(Field.Now, n);
    }

    public class Shrine : Drawn
    {
        public Shrine() : base(4) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The Moon Shrine", "El Santuario de la Luna", "Le Sanctuaire de la Lune");
            Song = Music.cistern;
            Tint = 0xFFE0E8A8;
            Dungeon = 1;
            GateWhen = "b";
            Goods = new[] { Loot.Date, 1, Loot.Tool + (int)Flag.Lens, 1, (int)Item.Soup, 2, Loot.Key, 1 };
            Packs = new[] { FoeKind.MarshWisp, FoeKind.BogCobra, FoeKind.BogCobra, FoeKind.Croc, FoeKind.Toad };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "#####t##########t############t#####",
                "####______###_________####_______##",
                "####__C___###____>____####__C____##",
                "####______###_________####_______##",
                "####======###_________#######L#####",
                "####======#######G###########l#####",
                "####======#######g########_______##",
                "####======####_______#####=======##",
                "####======####_Y___Y_#####=======##",
                "####======####_______#####=======##",
                "####======####___1___#####=======##",
                "####======####_1___1_#####=======##",
                "####_____________________________##",
                "####_____________________________##",
                "####======####_______#####=======##",
                "####======####_S___*_#####=======##",
                "####======####_______#####=======##",
                "####______####_______#####_______##",
                "####___C__####_______#####__2_2__##",
                "####______####___<___#####___C___##",
                "###################################",
            });
        }
        protected override string[] Tablets() => new[] {
            Tr("\"The moon keeps no fire of its own. It only passes on what it is given.\"", "\"La luna no tiene fuego propio. Solo pasa el que le dan.\"",
               "« La lune n'a pas de feu à elle. Elle transmet seulement ce qu'on lui donne. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "pool", 20, 21, Dir.Up);
            else AddWarp(x, y, 1, 1, "marsh", 9, 8, Dir.Down);
        }
    }

    public class Pool : Drawn
    {
        public Pool() : base(5) { }

        protected override void Build()
        {
            Title = Tr("The Serpent's Pool", "El Estanque de la Sierpe", "Le Bassin du Serpent");
            Song = Music.cistern;
            Tint = 0xFFF0E0A0;
            Dungeon = 1;
            GateWhen = "b";
            LampOrder = new[] { 1, 2, 4, 3 };
            Goods = new[] { (int)Item.Ash, 2, Loot.Fig, 1, Loot.Key, 1 };
            Packs = new[] { FoeKind.MarshWisp, FoeKind.Croc, FoeKind.MarshWisp };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "############t#########t############",
                "##########===_________===##########",
                "##########==___________==##########",
                "##########=_____________=##########",
                "##########=_____________=##########",
                "##########=_____________=##########",
                "##########==___________==##########",
                "##########===_________===##########",
                "#################G#################",
                "#####t###########g###########t#####",
                "####________####_________###_____##",
                "####_Y____Y_####____S____###__C__##",
                "####________XXXX_________XXX_____##",
                "####_Y____Y_####____*____###_____##",
                "####________####_________###_____##",
                "####################L##############",
                "#######t############l##########t###",
                "####_______###____________###____##",
                "####__1____###____________###_C__##",
                "####______________________XXX____##",
                "####___1___###______<_____###____##",
                "####__C_1__###____________###____##",
                "###################################",
            });
            Flat(T.MOONP, 16, 5, 3, 3);
            if (!Party.Is(Flag.SealMoon)) AddFoe(FoeKind.Serpent, 17, 6, 9);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"The moon is born in the north-west, crosses to the east, sinks to the south, and comes home to the west.\"", "\"La luna nace en el noroeste, cruza hacia el este, se hunde en el sur y vuelve a casa por el oeste.\"",
               "« La lune naît au nord-ouest, passe à l'est, descend au sud, et rentre chez elle à l'ouest. »") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "shrine", 17, 5, Dir.Down); }
        public override IEnumerator<int> BossSpeaks(Foe boss) => Quest.SerpentWakes(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Quest.SealWon(Field.Now, Flag.SealMoon) : base.PackDone(pack);
    }

    // ==================================================================== the buried palace
    public class Palace : Drawn
    {
        public Palace() : base(6) { }

        protected override void Build()
        {
            Title = Tr("The Buried Palace", "El Palacio Enterrado", "Le Palais Enseveli");
            Song = Music.palace;
            Tint = 0xFFA8D0FF;
            Dungeon = 2;
            GateWhen = "ob";
            Goods = new[] { Loot.Key, 1, Loot.Date, 1, (int)Item.Honey, 2, (int)Item.Ash, 2 };
            Packs = new[] { FoeKind.GoldSkel, FoeKind.GoldSkel, FoeKind.Scarab, FoeKind.Imp, FoeKind.Imp, FoeKind.GoldSkel };
            Loners = new[] { FoeKind.Imp, FoeKind.Scarab };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "######t########t###t########t######",
                "####_______####_____####________###",
                "####___C___####__>__####____C___###",
                "####_______####_____####________###",
                "#######G#########L#########G#######",
                "#######g#########l#########g#######",
                "####_______####_____####________###",
                "####_o___o_####__*__####_Y____Y_###",
                "####__________R_____X______f____###",
                "####_B___B_####_____####___Y____###",
                "####_______####_S___####________###",
                "####_______####_____####________###",
                "#################_#################",
                "#####t###########_###########t#####",
                "####________###_____###_________###",
                "####__1_1___###_s_s_###==_____==###",
                "####________R_______X__==__C__==###",
                "####__C_1___###_____###===___===###",
                "####________###_____###=2_2_2===###",
                "###############_s_s_###=========###",
                "###############_f___###############",
                "###############__<__###############",
                "###################################",
            });
            if (Party.Mode == Difficulty.Normal) SaveLamp(19, 22, true);     // Normal: by the way in
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Here lies the King who asked for a day without evening. Kneel, or at least wipe your feet.\"", "\"Aquí yace el Rey que pidió un día sin atardecer. Arrodíllate, o al menos límpiate los pies.\"",
               "« Ici repose le Roi qui demanda un jour sans soir. À genoux, ou essuyez au moins vos pieds. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "throne", 18, 21, Dir.Up);
            else AddWarp(x, y, 1, 1, "dunes", 6, 33, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenPalace) ? null : Quest.PalaceSeen();
    }

    public class SunThrone : Drawn
    {
        public SunThrone() : base(7) { }

        protected override void Build()
        {
            Title = Tr("The Endless Noon", "El Mediodía Sin Fin", "Le Midi sans Fin");
            Song = Music.palace;
            Tint = 0xFF90C8FF;
            Dungeon = 2;
            GateWhen = "b";
            LampOrder = new[] { 2, 4, 1, 3 };
            Goods = new[] { Loot.Fig, 1, Loot.Key, 1 };
            Packs = new[] { FoeKind.Imp, FoeKind.SandMummy, FoeKind.Imp, FoeKind.GoldSkel, FoeKind.SandMummy, FoeKind.GoldSkel };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "############t#########t############",
                "##########_______________##########",
                "##########_s___________s_##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_s___________s_##########",
                "##########_______________##########",
                "#################G#################",
                "#####t###########g##########t######",
                "####________####_____####________##",
                "####_b____b_####__S__####_2____2_##",
                "####________R_________XXX___2____##",
                "####_b____b_####_____####____C___##",
                "####___*____####_____####________##",
                "##################L################",
                "######t###########l##########t#####",
                "####________###________###_______##",
                "####__1_____###________###___n___##",
                "####_____1__________________*____##",
                "####__1__C__###___<____###_______##",
                "####________###________###_______##",
                "###################################",
            });
            Flat(T.SUNP, 16, 5, 3, 3);
            if (!Party.Is(Flag.SealSun)) AddFoe(FoeKind.SunKing, 17, 6, 9);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"The King rose low in the west of this hall, and climbed. Then low in the east, and climbed again. Light his way.\"",
               "\"El Rey se alzó, bajo, en el oeste de esta sala, y subió. Luego, bajo, en el este, y volvió a subir. Ilumina su camino.\"",
               "« Le Roi se leva bas, à l'ouest de cette salle, et monta. Puis bas, à l'est, et monta encore. Éclairez son chemin. »"),
            Tr("\"We made one great light, and to make it we swept up every small one. S.\"", "\"Hicimos una gran luz, y para hacerla barrimos todas las pequeñas. S.\"",
               "« Nous avons fait une seule grande lumière et, pour la faire, nous avons balayé toutes les petites. S. »") };
        // (when the King has gone to bed she goes too: Act2.SamiraRests)
        protected override void Person(int n, int x, int y) { if (!Party.Is(Flag.SealSun)) AddNpc("samira", Actor.NewRows + 2, x, y, Dir.Down); }
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "palace", 17, 5, Dir.Down); }
        // she has waited long enough: she comes to them
        public override IEnumerator<int> Arrive() => Party.Is(Flag.MetSamira) ? null : Quest.Samira(Field.Now);
        public override IEnumerator<int> Talk(Npc n) => Quest.Samira(Field.Now);
        public override IEnumerator<int> BossSpeaks(Foe boss) => Quest.KingWakes(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Quest.SealWon(Field.Now, Flag.SealSun) : base.PackDone(pack);
    }
}
