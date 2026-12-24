// Road.cs -- the places of chapter two: the King's road, his court and his hall, and the three floors of the Star Tower.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// North out of Nurabad: west to the King's house, and east, behind a fall of rocks, to the edge of the Red Canyon and the tower.
    public class Road : Area
    {
        protected override void Build()
        {
            int hour = Story.Hour;
            Title = Tr("The King's Road", "El Camino del Rey", "La Route du Roi");
            Song = Music.road;
            Tint = hour == 0 ? 0xFFF0E0E8 : hour == 1 ? Color.White : hour == 2 ? 0xFF9C94D4 : 0xFFB89098;
            Wild = Dark = true;
            Number = 6;
            Size(64, 32, '.');
            Rect(',', 30, 18, 4, 14);
            Rect(',', 0, 15, 48, 3);
            Rect('^', 0, 0, 64, 4);
            Rect('^', 0, 28, 28, 4); Rect('^', 36, 28, 28, 4);
            Rect('^', 46, 0, 5, 12); Rect('^', 46, 20, 5, 12);
            for (int i = 0; i < 6; i++) AddProp(PropKind.Rock, 48, 14 + i, 6 * Party.PerMap + i);
            // the avenue
            for (int i = 0; i < 4; i++) { Lantern(4 + i * 6, 14, hour != 1); Lantern(4 + i * 6, 19, hour != 1); }
            Palm(7, 12); Palm(13, 12); Palm(19, 12); Palm(7, 22); Palm(13, 22);
            Blob('"', 38, 22, 5, 3); Palm(37, 22); Flat(T.FLOWER, 40, 22, 1, 1);
            Put(T.WELL, 39, 9, 2, 2, 1, 1);
            Put(T.ROCK2, 24, 7, 2, 2, 1, 1); Put(T.ROCK2, 53, 22, 2, 2, 1, 1); Put(T.SKULLR, 60, 17, 2, 2, 1, 1); Flat(T.BONES, 55, 18, 2, 1);
            // the tower, and what has grown over its step
            Put(T.RUIN, 56, 6, 3, 3, 2, 1);
            Open(57, 8); Block(56, 7, 1, 2); Block(58, 7, 1, 2); Block(57, 7, 1, 1);
            Put(T.OBEL, 54, 6, 1, 3, 2, 1); Put(T.OBEL, 60, 6, 1, 3, 2, 1);
            for (int i = 0; i < 3; i++) AddProp(PropKind.Thorn, 56 + i, 9, 6 * Party.PerMap + 8 + i);
            AddProp(PropKind.Post, 29, 19, 0).Text = Tr("THE KING'S ROAD. West: the King. East: closed (rocks). It goes round by the north, so as not to pass anything ordinary.",
                "EL CAMINO DEL REY. Oeste: el Rey. Este: cerrado (rocas). Da la vuelta por el norte, para no pasar por delante de nada corriente.", "LA ROUTE DU ROI. Ouest : le Roi. Est : fermé (rochers). Elle fait le tour par le nord, pour ne passer devant rien d'ordinaire.");
            AddProp(PropKind.Post, 53, 12, 0).Text = Tr("THE STAR TOWER. Closed by order. Under it, in another hand: \"Knock loudly. S.\"", "LA TORRE DE LAS ESTRELLAS. Cerrada por orden. Debajo, con otra letra: \"Llamad fuerte. S.\"", "LA TOUR DES ÉTOILES. Fermée par ordre. Dessous, d'une autre main : « Frappez fort. S. »");
            SaveLamp(36, 13, true);
            Scatter(T.ROCK, 53, 9, true);
            Scatter(T.BUSH, 83, 4, true);

            AddFoe(FoeKind.Vulture, 20, 9, 0); AddFoe(FoeKind.Scarab, 26, 23, 0); AddFoe(FoeKind.Dust, 41, 19, 0); AddFoe(FoeKind.Scarab, 11, 25, 0);
            AddFoe(FoeKind.Vulture, 54, 14, 0);
            AddFoe(FoeKind.Dust, 16, 16, 1); AddFoe(FoeKind.Vulture, 18, 15, 1); AddFoe(FoeKind.Vulture, 18, 18, 1);
            AddFoe(FoeKind.Scarab, 41, 7, 2); AddFoe(FoeKind.Scarab, 43, 8, 2); AddFoe(FoeKind.Dust, 42, 9, 2);
            AddFoe(FoeKind.Scarab, 57, 23, 3); AddFoe(FoeKind.Dust, 59, 24, 3); AddFoe(FoeKind.Scarab, 58, 25, 3);
            AddChest(Party.Drawn + 6 * Party.PerMap + 16, 3, 24, (int)Item.Honey, 1);
            AddChest(Party.Drawn + 6 * Party.PerMap + 17, 43, 6, -1, 120);
            AddChest(Party.Drawn + 6 * Party.PerMap + 18, 61, 25, (int)Item.Leaf, 2);

            AddWarp(30, 31, 4, 1, "town", 20, 2, Dir.Down);
            AddWarp(0, 15, 1, 3, "court", 37, 13, Dir.Left);
            AddWarp(57, 8, 1, 1, "star1", 18, 23, Dir.Up);
            Warp tower = Warps[2];
            tower.Locked = true;
            tower.Needs = Flag.StarKey;
            tower.LockedText = Tr("The door is locked, and somebody has nailed a plank across the stars on it.", "La puerta está cerrada, y alguien ha clavado un tablón sobre las estrellas que tiene.", "La porte est fermée, et quelqu'un a cloué une planche sur ses étoiles.");
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenRoad) ? null : Story2.RoadSeen(Field.Now);
    }

    /// The King's house, before there was any sand on it: windows from end to end, and a lamp in each.
    public class Court : Area
    {
        protected override void Build()
        {
            int hour = Story.Hour;
            Title = Tr("The King's House", "La Casa del Rey", "La Maison du Roi");
            Song = Music.kingsman;
            Tint = !Party.Is(Flag.DinnerDone) ? 0xFFA8B8F0 : hour == 0 ? 0xFFF0E0E8 : hour == 1 ? Color.White : hour == 2 ? 0xFFA0B0F0 : 0xFFB89098;
            Dark = true;
            Number = 7;
            Size(40, 26, '.');
            Rect('"', 3, 9, 34, 14);
            Rect(',', 3, 12, 37, 3);
            Rect(',', 18, 6, 5, 9);
            Rect(',', 6, 6, 28, 3);
            Rect(',', 14, 15, 13, 5);
            House(6, 2, 28, true, -1, -1);
            foreach (Light l in Lights) { l.Color = 0xFF205080; l.Size = 0.8f; }
            Flat(T.DOORO, 20, 4, 1, 2);
            Open(20, 5);
            Put(T.DOME, 18, 0, 4, 3, 2, 0); Put(T.DOME, 8, 0, 4, 3, 2, 0); Put(T.DOME, 28, 0, 4, 3, 2, 0);
            Put(T.BANNER, 18, 4, 1, 2, 1, 1); Put(T.BANNER, 22, 4, 1, 2, 1, 1);
            Put(T.FOUNT, 19, 16, 3, 3, 1, 2);
            foreach (int x in new[] { 8, 13, 27, 32 }) Lantern(x, 10, true);
            foreach (int x in new[] { 8, 32 }) Lantern(x, 17, true);
            Lantern(35, 11, true); Lantern(35, 16, true);
            Palm(5, 11); Palm(11, 18); Palm(29, 18); Palm(5, 20); Palm(35, 20);
            for (int i = 0; i < 5; i++) { Flat(T.FLOWER, 7 + i * 6, 21, 1, 1); Put(T.BUSH, 10 + i * 5, 22); }
            AddProp(PropKind.Note, 9, 5, 0).Text = Tr("A window, a lamp behind it, and behind that a mirror, to make it two.", "Una ventana, detrás una lámpara, y detrás un espejo, para que sean dos.", "Une fenêtre, derrière, une lampe, et derrière encore, un miroir, pour que ça en fasse deux.");
            AddNpc("herald", Actor.Herald, 22, 7, Dir.Down);
            AddNpc("lamper", 8, 14, 10, Dir.Up);
            AddNpc("cook", 4, 27, 8, Dir.Down);
            AddNpc("farid", 7, 33, 13, Dir.Left).Wanders = true;
            AddChest(Party.Drawn + 7 * Party.PerMap, 4, 22, (int)Item.Ash, 1);
            AddWarp(39, 12, 1, 3, "road", 2, 16, Dir.Right);
            AddWarp(20, 5, 1, 1, "hall", 13, 16, Dir.Up);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenCourt) ? null : Story2.CourtSeen(Field.Now);
        public override IEnumerator<int> Talk(Npc n) => Story2.Court(Field.Now, n);
    }

    /// The hall: a very long table, six lamps, and the King as he would like to be, in stone.
    public class Hall : Room
    {
        public const int Lit = 0xFFC8B4C8;

        protected override void Build()
        {
            Title = Tr("The Long Table", "La Mesa Larga", "La Longue Table");
            Shell(27, 19, 20, 6, "court");
            Number = 8;
            Song = Music.kingsman;
            Dark = true;
            Tint = !Party.Is(Flag.DinnerDone) ? 0xFFB0C8F8 : Story.Hour == 1 || Story.Hour == 0 ? Color.White : Lit;
            for (int x = 4; x < 24; x += 3) if (x != 13) { Flat(T.WIN, x, 2, 1, 1); Lights.Add(new Light(x * 32 + 16, 2 * 32 + 16, 0.8f, 0xFF306080)); }
            Rug(12, 12, 3, 5);
            for (int i = 0; i < 4; i++) Put(T.COUNTER, 7 + i * 3, 8, 3, 1, 0, 1);
            foreach (int x in new[] { 3, 23 }) foreach (int y in new[] { 5, 10, 15 }) AddLamp(x, y, true);
            Put(T.BANNER, 9, 2, 1, 2, 1, 1); Put(T.BANNER, 17, 2, 1, 2, 1, 1);
            Put(T.PLANT, 5, 16); Put(T.PLANT, 21, 16);
            // (the statue is the picture of what he becomes, QASIRA's Sun King)
            Npcs.Add(new Npc("statue", 0, 13 * 32 + 16, 5 * 32 + 20, Dir.Down) { Statue = Gfx.Boss2 + 2 * 4, Tint = 0xFF9C9094 });
            Block(11, 4, 5, 2);
            AddProp(PropKind.Note, 13, 5, 0).Text = Tr("The King, twice as tall as he is, holding up the sun. The sculptor has made him look as if it weighs nothing.", "El Rey, el doble de alto de lo que es, sosteniendo el sol. El escultor lo ha hecho como si no pesara nada.", "Le Roi, deux fois plus grand que nature, portant le soleil. À voir le travail du sculpteur, on croirait qu'il ne pèse rien.");
            AddNpc("king", Actor.King, 13, 7, Dir.Down);
            Warps[0].Locked = !Party.Is(Flag.DinnerDone);
            Warps[0].Needs = Flag.DinnerDone;
            Warps[0].LockedText = Tr("The King's man looks at the floor. \"Nobody leaves before the last course.\"", "El hombre del Rey mira al suelo. \"Nadie se va antes del último plato.\"", "L'homme du Roi regarde par terre. « Personne ne part avant le dernier plat. »");
        }
        public override IEnumerator<int> Arrive() => !Party.Is(Flag.DinnerDone) ? Story2.Dinner(Field.Now, this) : Party.Is(Flag.NightBack) && !Party.Is(Flag.Reported) ? Story2.Report(Field.Now, this) : null;
        public override IEnumerator<int> LampsDone() => Party.Is(Flag.DinnerDone) ? null : Story2.AfterDark(Field.Now, this);
        public override IEnumerator<int> Talk(Npc n) => n.Id == "king" ? KingWaits() : null;
        static IEnumerator<int> KingWaits()
        {
            yield return Dialog.Say(Tr("THE KING", "EL REY", "LE ROI"), 45, !Party.Is(Flag.DinnerDone) ? Tr("The lamps! Please!", "¡Las lámparas! ¡Por favor!", "Les lampes ! S'il vous plaît !") : !Party.Is(Flag.NightBack) ?
                Tr("Is the boy with the bats here? No, no, go on. Go and measure. I only wondered.", "¿Está el chico de los murciélagos? No, no, seguid. Id a medir. Solo era por saber.", "Le garçon aux chauves-souris est là ? Non, non, allez. Allez mesurer. Je me demandais, c'est tout.") :
                Tr("I've had the sunsets crossed off up to spring. It looks better already.", "He hecho tachar las puestas de sol hasta la primavera. Ya tiene mejor pinta.", "J'ai fait barrer les couchers de soleil jusqu'au printemps. Ça a déjà meilleure allure."));
        }
    }

    public abstract class StarFloor : Area
    {
        protected override bool StartSave => true;      // a lantern on each floor, but on Hard
        protected void Look(int number)
        {
            Song = Music.tower;
            Tint = 0xFFE8C8B0;
            Wild = Dark = true;
            Number = number;
            Dungeon = 1;
        }
    }

    /// The tower's first floor: crystals that wait for the lens, rocks for the good head, a key.
    public class Star1 : StarFloor
    {
        protected override void Build()
        {
            Title = Tr("The Star Tower", "La Torre de las Estrellas", "La Tour des Étoiles");
            Look(9);
            GateWhen = "b";
            Goods = new[] { Loot.Date, 1, Loot.Key, 1, (int)Item.Honey, 1, (int)Item.Leaf, 2 };
            Loners = new[] { FoeKind.Moth, FoeKind.Moth };
            Packs = new[] { FoeKind.Spider, FoeKind.Spider, FoeKind.Moth, FoeKind.Moth, FoeKind.Sentry, FoeKind.Spider, FoeKind.Moth, FoeKind.Imp, FoeKind.Spider, FoeKind.Imp, FoeKind.Moth };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "####t##t#########t###t######t##t###",
                "##________###____>____###________##",
                "##__C_____###_________###_____C__##",
                "##________###__I___I__###________##",
                "##___2_2__###_________###__3__3__##",
                "##____2___###_________###___3____##",
                "##________###_________###________##",
                "#####L###########G###########R#####",
                "#####l###########g###########_#####",
                "###t#_#t#####t###_###t#####t#_#t###",
                "##_______________________________##",
                "##__Y___________Y____________Y___##",
                "##_______f_______________f_______##",
                "##______________*________________##",
                "##_______________________________##",
                "##_______________________________##",
                "#######X#########_#########X#######",
                "####t##_##t####t#_#t####t##_##t####",
                "##__________###_______###________##",
                "##__1____C__###_______###____4___##",
                "##____1_____###___S___###__4___C_##",
                "##__1_______###_______###________##",
                "###############___<___#############",
                "###################################",
            });
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Three crystals, three hours: the one the birds wake, the one that's too hot, and the one for sitting on the step. Light them in any order you like. The sky will.\"",
               "\"Tres cristales, tres horas: la que despierta a los pájaros, la que da demasiado calor y la de sentarse en el escalón. Encendedlos en el orden que queráis. El cielo lo hará.\"",
               "« Trois cristaux, trois heures : celle qui réveille les oiseaux, celle où il fait trop chaud, et celle où l'on s'assied sur la marche. Allumez-les dans l'ordre qui vous plaît. Le ciel fera de même. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "star2", 17, 21, Dir.Up);
            else AddWarp(x, y, 1, 1, "road", 57, 10, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenStar) ? null : Story2.TowerSeen(Field.Now);
    }

    /// The second floor: Sahar, who keeps the clock, and the chest where the night was put away.
    public class Star2 : StarFloor
    {
        protected override void Build()
        {
            Title = Tr("Sahar's Landing", "El Rellano de Sahar", "Le Palier de Sahar");
            Look(10);
            GateWhen = "o";
            Goods = new[] { Loot.Tool + (int)Flag.NightBall, 1, (int)Item.Ash, 1 };
            Loners = new[] { FoeKind.Imp };
            Packs = new[] { FoeKind.Imp, FoeKind.Imp, FoeKind.Sentry, FoeKind.Moth, FoeKind.Spider, FoeKind.Spider, FoeKind.Sentry, FoeKind.Moth, FoeKind.Spider };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "##############t#####t##############",
                "#############____>____#############",
                "#############_________#############",
                "#############_n_______#############",
                "#############_________#############",
                "#################G#################",
                "#################g#################",
                "####t##t###t#####_#####t###t##t####",
                "##________#_____________#________##",
                "##__o__o___________________2__2__##",
                "##________#_____________#________##",
                "##__B__B__#___I_____I___#__C__2__##",
                "##________#_____________#________##",
                "##________#______f______#________##",
                "#################_#################",
                "######t####t#####_#####t####t######",
                "######_______________________######",
                "######__1_____________3___C__######",
                "######___1____S______3_______######",
                "######__1_____________3______######",
                "##############___<___##############",
                "###################################",
            });
            Put(T.SCOPE, 19, 4, 2, 2, 1, 1);
            Warp up = Warps[0];
            up.Locked = true;
            up.Needs = Flag.NightBall;
            up.LockedText = Tr("The stair shakes with the turning of something enormous. Sahar shakes her head: not without the night. It's in the chest in the east room.",
                "La escalera tiembla con el girar de algo enorme. Sahar niega con la cabeza: sin la noche, no. Está en el cofre de la sala del este.", "L'escalier tremble : là-haut, quelque chose d'énorme tourne. Sahar fait non de la tête : pas sans la nuit. Elle est dans le coffre, salle de l'est.");
        }
        protected override void Person(int n, int x, int y) { AddNpc("sahar", Actor.Sahar, x, y, Dir.Down); }
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "startop", 17, 14, Dir.Up);
            else AddWarp(x, y, 1, 1, "star1", 17, 4, Dir.Down);
        }
        public override IEnumerator<int> Talk(Npc n) => Story2.SaharTalks(Field.Now, n);
    }

    /// The top, open to the sky, and the clock that cannot lie down.
    public class StarTop : StarFloor
    {
        protected override void Build()
        {
            Title = Tr("The Clock of the Sky", "El Reloj del Cielo", "L'Horloge du Ciel");
            Look(11);
            bool night = Party.Is(Flag.NightBack);
            Tint = night ? 0xFF805864 : 0xFFF4FFFF;
            Letters('_', new[] {
                "###################################",
                "###################################",
                "##########t#############t##########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "#########_________________#########",
                "##############_______##############",
                "##############_______##############",
                "##############___<___##############",
                "###################################",
            });
            Flat(T.STARP, 16, 5, 3, 3);
            if (!night) AddFoe(FoeKind.Orrery, 17, 6, 9);
            else { Rests(17 * 32 + 16, 6 * 32 + 28); Stars(); }
        }
        void Rests(float x, float y) { Npcs.Add(new Npc("orrery", 0, x, y, Dir.Down) { Statue = Gfx.Boss2, Tint = Color.White }); }
        public void Stars()
        {
            for (int i = 0; i < 22; i++) Lights.Add(new Light(9 * 32 + (i * 211 + 37) % (17 * 32), 3 * 32 + (i * 97 + 13) % (10 * 32), 0.12f + i % 3 * 0.05f, 0xFFE0D0C0));
        }
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "star2", 17, 4, Dir.Down); }
        public override IEnumerator<int> BossSpeaks(Foe boss) => Story2.OrreryWakes(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack)
        {
            if (pack != 9) return base.PackDone(pack);
            Rests(17 * 32 + 16, 6 * 32 + 28);
            return Story2.NightBack(Field.Now, this);
        }
    }
}
