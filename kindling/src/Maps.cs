// Maps.cs -- the places of chapter one, one class each: the workshop, old Nurabad, a shop, the near dunes, the cellar.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Loot
    {
        public const int Key = 50, Date = 51, Tool = 100;       // Tool + a Flag
    }

    /// The houses one can enter.
    public abstract class Room : Area
    {
        protected void Shell(int w, int h, int backX, int backY, string to = "town")
        {
            house = true;
            Size(w, h, ' ');
            Rect('#', 1, 0, w - 2, h - 1);
            Rect('-', 2, 3, w - 4, h - 5);
            Flat(T.MAT, w / 2, h - 2, 1, 1);
            cells[(h - 2) * W + w / 2] = '-';
            AddWarp(w / 2, h - 2, 1, 1, to, backX, backY, Dir.Down);
        }

        protected void Rug(int x, int y, int w, int h)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                    Deco[(y + j) * W + x + i] = T.RUG + (j == 0 ? 0 : j == h - 1 ? 64 : 32) + (i == 0 ? 0 : i == w - 1 ? 2 : 1);
        }
    }

    /// The lampwrights' workshop: the shutters in the north wall, the kiln, a bed, and the cellar stairs.
    public class Workshop : Room
    {
        /// The room's light, by the hour of the story.
        public static int Shade()
        {
            int h = Story.Hour;
            return !Party.Is(Flag.Woke) ? 0xFF8C6058 : h == 0 ? 0xFFE8D8E8 : h == 1 ? Color.White : h == 2 ? 0xFFA0B4F0 : 0xFFC09CA0;
        }

        protected override void Build()
        {
            Title = Tr("The Lampwrights' Workshop", "El Taller de los Lampareros", "L'Atelier des Lampistes");
            Shell(19, 13, 14, 8);
            Number = 1;
            Song = Music.workshop;
            Dark = true;
            Tint = Shade();
            // the wall: shelves, two windows, the kiln
            Put(T.SHELF, 2, 2, 2, 2, 0, 1); Put(T.SHELF, 5, 2, 2, 2, 0, 1);
            Flat(T.WIN, 8, 2, 1, 1); Flat(T.WIN, 10, 2, 1, 1);
            Put(T.STOVE, 13, 2, 1, 2, 0, 1);
            Kiln(1.4f);
            if (Party.Is(Flag.Woke) && Story.Hour < 3) { Beam(0); Beam(1); }
            // Samira's bench, Dalila's end, a bed, and what there is no other place for
            Put(T.COUNTER, 6, 6, 3, 1, 0, 1);
            Put(T.TABLE, 13, 8, 2, 1, 0, 1);
            // Dalila's bench, across from the kiln: she stands behind it, her glass in front of her
            Put(T.COUNTER, 11, 5, 3, 1, 0, 1);
            Npcs.Add(new Npc("glass", 0, 12 * 32 + 20, 5 * 32 + 14, Dir.Down) { Pic = Gfx.Glassware });
            Put(T.ANVIL, 10, 9);
            Put(T.BED, 2, 7, 1, 2, 0, 2);
            Put(T.CRATE, 2, 10); Put(T.SACK, 3, 10); Put(T.BARREL, 16, 10); Put(T.POT, 15, 10); Put(T.STOOL, 5, 7);
            Put(T.STAIRS_D, 15, 4, 1, 1, 0, 0);
            AddProp(PropKind.Note, 8, 6, 0).Text = Tr("A letter from Qamar, read so often that it is coming apart at the folds. \"The flax is up. The bed is made. Come in the spring. H.\"",
                "Una carta de Qamar, leída tantas veces que se deshace por los dobleces. \"El lino ha brotado. La cama está hecha. Ven en primavera. H.\"",
                "Une lettre de Qamar, lue si souvent qu'elle se défait aux plis. « Le lin a levé. Le lit est fait. Viens au printemps. H. »");
            AddProp(PropKind.Note, 6, 6, 0).Text = Tr("Drawings of a tortoise, front, back and upside down. In the corner, very small: \"What if he didn't just do things?\"",
                "Dibujos de una tortuga, por delante, por detrás y boca arriba. En la esquina, muy pequeño: \"¿Y si no se limitara a hacer cosas?\"",
                "Des dessins de tortue, de face, de dos et à l'envers. Dans un coin, tout petit : « Et s'il ne faisait pas que faire des choses ? »");
            AddProp(PropKind.Note, 2, 8, 1); AddProp(PropKind.Note, 2, 7, 1);
            AddProp(PropKind.Note, 5, 3, 0).Text = Tr("A note pinned to the shelf: \"I'm on my way. OMAR.\" The paper has gone yellow.", "Una nota clavada en el estante: \"Ya voy. OMAR.\" El papel se ha puesto amarillo.",
                "Un mot épinglé à l'étagère : « J'arrive. OMAR. » Le papier a jauni.");
            AddProp(PropKind.Note, 13, 3, 0).Text = Tr("The kiln. It has not been out since they built it. Somebody small has left half a bun on top, to keep warm.",
                "El horno. No se ha apagado desde que lo construyeron. Alguien pequeño ha dejado encima medio bollo, para que no se enfríe.", "Le four. Il ne s'est pas éteint depuis qu'on l'a bâti. Quelqu'un de petit a laissé une moitié de brioche dessus, au chaud.");
            AddProp(PropKind.Note, 13, 8, 0).Text = Tr("Dalila's bread. There is a string tied round it, and the string is tied to a bell.", "El pan de Dalila. Tiene un cordel atado, y el cordel está atado a una campanilla.",
                "Le pain de Dalila. Il y a une ficelle autour, et la ficelle est attachée à une clochette.");

            Npc one = AddNpc("one", Actor.One, 7, 10, Dir.Down);
            one.HomeX = one.X;
            if (!Party.Is(Flag.Woke)) {
                AddNpc("yunus", Actor.Yunus, 9, 9, Dir.Up);
                Npcs.Add(new Npc("abed", 0, 2 * 32 + 16, 8 * 32 + 28, Dir.Down) { Pic = Gfx.Abed });
            }
            else AddNpc("dalila", Actor.Dalila, 12, 4, Dir.Down);
            if (Party.Is(Flag.ChapterDone)) {
                if (!Party.Is(Flag.CartReady) || Party.Is(Flag.Chapter3Done)) AddNpc("omar", Actor.Omar, 4, 9, Dir.Right);
                Npcs.Add(new Npc("smoke", 0, 16 * 32 + 16, 4 * 32 + 28, Dir.Left) { Smoke = true, Big = Party.Is(Flag.Chapter3Done) });     // on the cellar stairs, where it is dark
            }
            AddWarp(15, 4, 1, 1, "cellar", 5, 5, Dir.Down);
            Warp w = Warps[1];
            w.Locked = true;
            w.Needs = Flag.FlameTaken;
            w.LockedText = Tr("The cellar. Number seven is down there in the dark. No sense in waking him before he has something to see with, and something to see by.",
                "El sótano. Ahí abajo, a oscuras, está el número siete. No tiene sentido despertarlo sin nada con que ver, ni luz con que verlo.",
                "La cave. Le numéro sept est en bas, dans le noir. Inutile de le réveiller tant qu'il n'a rien pour voir, et rien pour y voir clair.");
        }

        public void Kiln(float size) { Lights.Add(new Light(13 * 32 + 16, 3 * 32 + 10, size, 0xFF184878)); }

        void Beam(int i)
        {
            int c = Story.Hour == 2 ? 0xFF183860 : 0xFF584838;
            Lights.Add(new Light((8 + i * 2) * 32 + 16, 2 * 32 + 16, 0.9f, c));
            Lights.Add(new Light((8 + i * 2) * 32 + 10, 5 * 32, 2.2f, c));
        }

        /// Yunus opens a shutter: the morning comes in.
        public void Shutter(int i) { Beam(i); Tint = i == 0 ? 0xFFB88C90 : 0xFFE8D8E8; }
        public void Close(int i) { Flat(T.HWALL + 1, 8 + i * 2, 2, 1, 1); }
        public void Evening() { Lights.Clear(); Kiln(1.6f); Beam(0); Beam(1); }

        public override IEnumerator<int> Arrive() => !Party.Is(Flag.Woke) ? Story.Opening(Field.Now, this) :
            Party.Is(Flag.SandTaken) && !Party.Is(Flag.EyesDone) ? Story.EyesMade(Field.Now) :
            Party.Is(Flag.TikWoke) && !Party.Is(Flag.OmarCame) ? Story.Upstairs(Field.Now, this) :
            Party.Is(Flag.ChapterDone) && !Party.Is(Flag.Summoned) ? Story2.Morning(Field.Now, this) :
            Party.Is(Flag.DinnerDone) && !Party.Is(Flag.Lens) ? Story2.Fitting(Field.Now) :
            Party.Is(Flag.StoneLaid) && !Party.Is(Flag.Chapter2Done) ? Story2.Letter(Field.Now, this) :
            Party.Is(Flag.Chapter2Done) && !Party.Is(Flag.CartReady) ? Story3.Morning(Field.Now) :
            Party.Is(Flag.FortyCut) && !Party.Is(Flag.Chapter3Done) ? Story3.Night(Field.Now, this) : null;
        public override IEnumerator<int> Talk(Npc n) => n.Id == "one" ? Story.OneTalks(Field.Now, n) : n.Id == "dalila" ? Story.DalilaTalks(Field.Now, n) : n.Id == "omar" ? OmarTalks() : n.Id == "smoke" ? Story2.SmokeTalks(Field.Now, n) : null;
        static IEnumerator<int> OmarTalks()
        {
            yield return Dialog.Say("OMAR", 43, !Party.Is(Flag.DinnerDone) ? Tr("Eleven courses! I'm not bitter. If there's a twelfth, put it in your sleeve.", "¡Once platos! No me da envidia. Si hay un duodécimo, metéoslo en la manga.", "Onze plats ! Je ne suis pas jaloux. S'il y en a un douzième, mettez-le dans votre manche.") : Tr("A tower! I've always said we needed a tower. I'll be there first thing. Well. I'll be there.", "¡Una torre! Siempre he dicho que nos hacía falta una torre. Allí estaré a primera hora. Bueno. Allí estaré.",
                                                   "Une tour ! J'ai toujours dit qu'il nous fallait une tour. J'y serai à la première heure. Enfin. J'y serai."));
        }
        public override IEnumerator<int> Look(Prop p) => p.Id == 1 ? Story.Bed(Field.Now) : null;
    }

    /// Nurabad before there was a Lamp to call it after: a small town, a lamp in every window and no two alike.
    public class Town : Area
    {
        int homeLights;

        /// A house, its lamps of one colour.
        void Home(int x, int y, int w, bool teal, int door, int sign, int color)
        {
            int n = Lights.Count;
            House(x, y, w, teal, door, sign);
            for (int i = n; i < Lights.Count; i++) { Lights[i].Color = color; Lights[i].Size = Story.Hour == 1 ? 0.35f : 0.9f; }
        }

        protected override void Build()
        {
            int hour = Story.Hour;
            Title = Tr("Nurabad, a Small Town", "Nurabad, un Pueblo Pequeño", "Nurabad, un Petit Bourg");
            Song = Music.hearths;
            Tint = hour == 0 ? 0xFFE8D4E0 : hour == 1 ? 0xFFF4F8FF : hour == 2 ? 0xFF9484C4 : 0xFFA87C84;
            Dark = true;
            Number = 2;
            Size(40, 32, '.');
            Rect(',', 10, 8, 20, 12);
            Rect(',', 18, 0, 4, 8);
            Rect(',', 18, 20, 4, 12);
            Rect(',', 3, 16, 7, 2); Rect(',', 30, 16, 6, 2); Rect(',', 3, 24, 15, 2); Rect(',', 22, 27, 9, 2);
            Blob('"', 6, 28, 5, 2); Blob('"', 35, 27, 4, 4); Blob('"', 4, 6, 4, 3);
            // where the Great Lamp will stand (QASIRA's Town.LampX, LampY): four pegs, and somebody's washing
            for (int i = 0; i < 4; i++) Put(T.STUMP, 18 + i % 2 * 3, 4 + i / 2 * 3);
            AddProp(PropKind.Post, 22, 6, 1);
            Put(T.WELL, 19, 12, 2, 2, 1, 1);

            Home(11, 4, 6, false, 3, T.SIGN_GUILD, 0xFF184878);         // the workshop
            Home(24, 4, 6, true, 2, -1, 0xFF402078);                    // pink: they have decided they like it
            Home(31, 12, 6, false, 1, T.SIGN_SHOP, 0xFF186068);
            homeLights = Lights.Count;
            Home(3, 12, 5, true, 2, -1, 0xFFA04008);                    // Yunus's: blue
            if (Party.Is(Flag.FlameTaken)) Dark6();
            Home(3, 20, 5, false, 2, -1, 0xFF207028);                   // Zara's: green, a bit wrong
            Home(23, 23, 7, true, 3, -1, 0xFF183078);
            Home(33, 4, 5, false, 2, -1, 0xFF602858);
            Home(10, 20, 6, true, 4, -1, 0xFF405070);
            for (int i = 4; i <= 6; i++) AddProp(PropKind.Note, i, 15, 2);
            for (int i = 4; i <= 6; i++) AddProp(PropKind.Note, i, 23, 0).Text = Tr("Zara's window, green as a pond. The lamp is older than the house.", "La ventana de Zara, verde como un estanque. La lámpara es más vieja que la casa.",
                                                                                   "La fenêtre de Zara, verte comme une mare. La lampe est plus vieille que la maison.");
            Put(T.STALL, 12, 16, 3, 2, 1, 1);
            Put(T.STALL2, 25, 16, 3, 2, 1, 1);
            Put(T.CAMEL, 25, 9, 2, 2, 1, 1);
            Put(T.POT, 11, 12); Put(T.BARREL, 10, 9); Put(T.CRATE, 28, 17); Put(T.SACK, 29, 17); Put(T.POT, 30, 19); Put(T.CARTW, 32, 24, 2, 2, 1, 1);
            Flat(T.FLOWER, 5, 28, 1, 1); Flat(T.FLOWER, 35, 28, 1, 1); Put(T.BUSH, 3, 29); Put(T.BUSH, 37, 29);
            Palm(9, 28); Palm(34, 26); Palm(2, 6); Palm(37, 11); Palm(16, 28); Palm(29, 21);
            Lantern(17, 21, hour != 1); Lantern(22, 21, hour != 1); Lantern(17, 3, hour > 1); Lantern(23, 3, hour > 1);
            AddChest(Party.Drawn + 2 * Party.PerMap, 36, 30, (int)Item.Potion, 2);

            if (Party.Is(Flag.Summoned)) AddNpc("guard", 7, 22, 3, Dir.Left);
            else AddNpc("guard", 7, 20, 2, Dir.Down);
            if (Party.Is(Flag.StoneLaid)) Stone();
            AddNpc("zara", Actor.Zara, 8, 18, Dir.Right);
            AddNpc("kid", 8, 15, 13, Dir.Right).Wanders = true;
            AddNpc("lady", 9, 26, 14, Dir.Left).Wanders = true;
            AddNpc("driver", 5, 24, 10, Dir.Left);
            AddNpc("seller", 5, 13, 15, Dir.Down);

            if (Party.Is(Flag.CartReady) && !Party.Is(Flag.Chapter3Done)) AddNpc("omar", Actor.Omar, 31, 26, Dir.Left);
            AddWarp(14, 7, 1, 1, "workshop", 9, 10, Dir.Up);
            AddWarp(32, 15, 1, 1, "shop", 7, 8, Dir.Up);
            AddWarp(18, 31, 4, 1, "dunes", 24, 2, Dir.Down);
            Warp out_ = Warps[2];
            out_.Locked = true;
            out_.Needs = Flag.MetDalila;
            out_.LockedText = Tr("The dunes. There's no need to go out there before breakfast. See what number seven still needs: ask Dalila, in the workshop.",
                "Las dunas. No hay por qué salir antes de desayunar. Mira qué le falta al número siete: pregunta a Dalila, en el taller.",
                "Les dunes. Inutile d'y aller avant le petit déjeuner. Voyez ce qui manque au numéro sept : demandez à Dalila, à l'atelier.");
            AddWarp(18, 0, 4, 1, "road", 31, 29, Dir.Up);
            Warp road = Warps[3];
            road.Locked = true;
            road.Needs = Flag.Summoned;         // chapter two
            road.LockedText = Tr("The King's road, swept twice a day. You haven't been sent for.", "El camino del Rey, barrido dos veces al día. Nadie te ha llamado.", "La route du Roi, balayée deux fois par jour. On ne vous a pas appelée.");
        }

        /// The first stone, between the pegs.
        public void Stone() { Put(T.BLOCK, 19, 5); }

        /// The blue window goes dark.
        public void Dark6()
        {
            for (int i = 0; i < 2; i++) Lights[homeLights + i].Size = 0;
        }

        public override IEnumerator<int> Arrive() => !Party.Is(Flag.SeenTown) ? Story.TownSeen(Field.Now) : Party.Is(Flag.Reported) && !Party.Is(Flag.StoneLaid) ? Story2.FirstStone(Field.Now, this) : null;
        public override IEnumerator<int> Talk(Npc n) => n.Id == "omar" ? Story3.Cart(Field.Now) : Story.Town(Field.Now, n);
        public override IEnumerator<int> Look(Prop p) => p.Id == 1 ? Story.Pegs(Field.Now) : p.Id == 2 ? Story.Window(Field.Now, this) : null;
    }

    public class Shop : Room
    {
        protected override void Build()
        {
            Title = Tr("Hadi's, Nearly Everything", "Casa Hadi, Casi de Todo", "Chez Hadi, Presque Tout");
            Shell(15, 11, 32, 16);
            Song = Music.inn;
            Put(T.SHELF, 2, 2, 2, 2, 0, 1); Put(T.SHELF, 10, 2, 2, 2, 0, 1); Put(T.SHELF, 4, 2, 2, 2, 0, 1);
            Put(T.COUNTER, 6, 4, 3, 1, 0, 1);
            Rug(6, 5, 3, 3);
            Put(T.CRATE, 12, 8); Put(T.BARREL, 12, 7); Put(T.POT, 2, 8); Put(T.SACK, 3, 8);
            AddNpc("merch", 5, 7, 3, Dir.Down);
        }
        public override IEnumerator<int> Talk(Npc n) => Story.Shop(Field.Now);
    }

    public class Dunes : Area
    {
        protected override void Build()
        {
            int hour = Story.Hour;
            Title = Tr("The Near Dunes", "Las Dunas Cercanas", "Les Dunes Proches");
            Song = Music.dunes;
            Tint = hour == 0 ? 0xFFF0E0E8 : hour == 1 ? Color.White : hour == 2 ? 0xFF9C94D4 : 0xFFB89098;
            Wild = Dark = true;
            Number = 3;
            Size(48, 40, '.');
            Rect(',', 23, 0, 4, 12);
            Rect(',', 20, 12, 7, 3);
            Rect(',', 20, 15, 3, 16);
            Rect('^', 0, 0, 21, 4);
            Rect('^', 29, 0, 19, 4);
            Rect('^', 0, 13, 13, 4);
            Rect('^', 27, 20, 13, 4);
            Rect('^', 0, 23, 17, 3);            // over the kiln pit
            Rect('^', 0, 37, 48, 3);
            Rect('^', 43, 6, 5, 5); Rect('^', 43, 27, 5, 10);
            Blob('"', 36, 12, 6, 4);
            Blob('~', 36, 12, 3, 2);
            Palm(31, 10); Palm(40, 14); Palm(33, 16);
            Flat(T.REEDS, 33, 10, 1, 1); Flat(T.FLOWER, 38, 15, 1, 1);
            // the pit, and what is left of the old kiln
            Blob(':', 8, 32, 6, 3);
            Put(T.RUIN, 2, 29, 3, 3, 2, 1);
            Block(2, 30, 3, 2);
            Put(T.POT, 6, 29); Put(T.RUBBLE, 5, 31); Put(T.CRATE, 7, 35);
            Flat(T.CRACK, 9, 33, 1, 1);
            AddProp(PropKind.Note, 7, 32, 1);
            Put(T.CRYS, 7, 32);                 // the seam of white, where it comes up out of the ground
            Lights.Add(new Light(7 * 32 + 16, 32 * 32 + 12, 0.9f, 0xFF504840));
            // a hole that is going to be a cistern
            Rect(',', 23, 29, 8, 2);
            Flat(T.STAIRS_D, 33, 30, 1, 1); Block(33, 30, 1, 1);
            Put(T.CRATE, 32, 29); Put(T.CARTW, 34, 28, 2, 2, 1, 1); Put(T.BARREL, 34, 31); Put(T.RUBBLE, 32, 31);
            AddProp(PropKind.Post, 31, 28, 0).Text = Tr("THE NEW CISTERN. A work of the lampwrights. Finished by the summer. (Which summer is not said.) MIND THE HOLE.",
                "LA CISTERNA NUEVA. Obra de los lampareros. Acabada para el verano. (No dice cuál.) CUIDADO CON EL HOYO.", "LA NOUVELLE CITERNE. Ouvrage des lampistes. Finie pour l'été. (On ne dit pas lequel.) ATTENTION AU TROU.");
            AddProp(PropKind.Post, 19, 11, 0).Text = Tr("NORTH: Nurabad. SOUTH: the new cistern. SOUTH-WEST: the old kiln pit. EAST: water, and whoever got there first.",
                "NORTE: Nurabad. SUR: la cisterna nueva. SUROESTE: el foso del horno viejo. ESTE: agua, y quien haya llegado antes.", "NORD : Nurabad. SUD : la nouvelle citerne. SUD-OUEST : la fosse du vieux four. EST : de l'eau, et celui qui y était avant vous.");
            SaveLamp(28, 7, true);
            Put(T.ROCK2, 14, 9, 2, 2, 1, 1); Put(T.ROCK2, 38, 33, 2, 2, 1, 1); Put(T.ROCK2, 15, 19, 2, 2, 1, 1);
            Flat(T.BONES, 29, 26, 2, 1); Flat(T.BONES, 5, 9, 2, 1);
            Scatter(T.ROCK, 47, 9, true);
            Scatter(T.BUSH, 83, 4, true);

            AddFoe(FoeKind.Jelly, 18, 8, 0); AddFoe(FoeKind.Jelly, 32, 8, 0); AddFoe(FoeKind.Jelly, 26, 17, 0);
            AddFoe(FoeKind.Scorp, 8, 8, 0); AddFoe(FoeKind.Scorp, 10, 21, 0); AddFoe(FoeKind.Jackal, 42, 18, 0); AddFoe(FoeKind.Scorp, 26, 34, 0);
            AddFoe(FoeKind.Jelly, 21, 20, 1); AddFoe(FoeKind.Jelly, 23, 21, 1);
            AddFoe(FoeKind.Jackal, 35, 26, 2); AddFoe(FoeKind.Jackal, 37, 27, 2);
            if (!Party.Is(Flag.SandTaken)) { AddFoe(FoeKind.Scorp, 11, 31, 3); AddFoe(FoeKind.GlassScorp, 10, 32, 3); AddFoe(FoeKind.Scorp, 11, 34, 3); }
            AddChest(Party.Drawn + 3 * Party.PerMap, 3, 10, (int)Item.Leaf, 1);
            AddChest(Party.Drawn + 3 * Party.PerMap + 1, 40, 17, -1, 60);
            AddChest(Party.Drawn + 3 * Party.PerMap + 2, 41, 34, (int)Item.Honey, 1);
            AddChest(Party.Drawn + 3 * Party.PerMap + 3, 3, 21, (int)Item.Flask, 1);
            AddWarp(23, 0, 4, 1, "town", 19, 29, Dir.Up);
        }
        public override IEnumerator<int> Look(Prop p) => p.Id == 1 ? Story.Sand(Field.Now) : null;
    }

    /// The cellar under the workshop, first floor: the lamps, a key, two stones.
    public class Cellar : Area
    {
        protected override void Build()
        {
            Title = Tr("The Cellar", "El Sótano", "La Cave");
            Song = Music.cellar;
            Tint = 0xFFC0A8A8;
            Wild = Dark = true;
            Number = 4;
            Dungeon = 0;
            GateWhen = "bo";
            Goods = new[] { Loot.Key, 1, (int)Item.Potion, 2, -1, 80 };
            Packs = new[] { FoeKind.Bat, FoeKind.Draught, FoeKind.Cog, FoeKind.Bat, FoeKind.Cog };
            Loners = new[] { FoeKind.Draught, FoeKind.Bat };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "####t#t########t###t########t#t####",
                "##________####________####_______##",
                "##__u_<___####_b____b_####_______##",
                "##________####________####___C___##",
                "##_____________________________1_##",
                "##_____________________________1_##",
                "##_b______####_____*__####_______##",
                "##________####________####_______##",
                "################G##################",
                "################g##################",
                "####t##t######________#####t##t####",
                "##________####________####_______##",
                "##_C_________________________f___##",
                "##____________2__2_____________C_##",
                "##____f___####___2____####_______##",
                "##_u______####________####______u##",
                "#################L#################",
                "#################l#################",
                "############___________############",
                "############_o____o____############",
                "############_________*_############",
                "############_B____B____############",
                "############___________############",
                "############___________############",
                "################G##################",
                "################g##################",
                "##############_____################",
                "##############__>__################",
                "###################################",
            });
            SaveLamp(9, 3, true);
        }
        protected override string[] Tablets() => new[] {
            Tr("Chalked on a slate: \"IF A LAMP GOES OUT, LIGHT IT. If you don't know why it went out, light it anyway. S.\"", "Con tiza, en una pizarra: \"SI UNA LÁMPARA SE APAGA, ENCIÉNDELA. Si no sabes por qué se ha apagado, enciéndela igual. S.\"",
               "À la craie, sur une ardoise : « SI UNE LAMPE S'ÉTEINT, RALLUME-LA. Si tu ne sais pas pourquoi elle s'est éteinte, rallume-la quand même. S. »"),
            Tr("\"Two stones on two plates, and the grating goes up. Omar tried it with one stone and his foot. It works until you want your foot back.\"", "\"Dos piedras en dos placas, y la reja sube. Omar probó con una piedra y un pie. Funciona hasta que quieres recuperar el pie.\"",
               "« Deux pierres sur deux plaques, et la grille se lève. Omar a essayé avec une pierre et son pied. Ça marche jusqu'à ce qu'on veuille récupérer son pied. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "workshop", 14, 5, Dir.Down);
            else AddWarp(x, y, 1, 1, "cellar2", 17, 23, Dir.Up);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenCellar) ? null : Story.CellarSeen(Field.Now);
    }

    /// The deep cellar: Number Zero's hall, and behind it the room where number seven lies.
    public class Cellar2 : Area
    {
        bool woke;
        /// Where he stops for good: beside the way, not in it.
        public const int PostX = 20 * 32 + 16, PostY = 13 * 32 + 28;

        protected override void Build()
        {
            Title = Tr("The Deep Cellar", "El Sótano Hondo", "La Cave du Fond");
            Song = Music.cellar;
            Tint = 0xFFB89CA4;
            Wild = Dark = true;
            Number = 5;
            Dungeon = 0;
            GateWhen = "9";
            Goods = new[] { Loot.Date, 1, (int)Item.Ash, 1 };
            Packs = new[] { FoeKind.Draught, FoeKind.Cog, FoeKind.Boiler, FoeKind.Bat, FoeKind.Bat, FoeKind.Draught };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "##############t###t################",
                "#############_______###############",
                "#############_______###############",
                "#############_______###############",
                "#############_______###############",
                "#############_______###############",
                "################_##################",
                "################G##################",
                "##########t#####g#####t############",
                "########_________________##########",
                "########_b_____________b_##########",
                "########_________________##########",
                "########_________________##########",
                "########_________________##########",
                "########_b_____________b_##########",
                "########_________________##########",
                "#################_#################",
                "####t##t#########_########t##t#####",
                "##________#####_____#####________##",
                "##_____________________________3_##",
                "##_C__1_2____________________3_C_##",
                "##______2_#####_____#####____3___##",
                "##________#####__<__#####________##",
                "###################################",
            });
            // number seven, on the bench where he was made
            Put(T.COUNTER, 15, 5, 3, 1, 0, 1);
            if (!Party.Is(Flag.TikWoke)) { Npc tik = AddNpc("tik", 2, 16, 5, Dir.Down); tik.Pose = Actor.Down; tik.Z = 16; }
            SaveLamp(19, 21, true);
            if (!Party.Is(Flag.ZeroBeaten)) AddFoe(FoeKind.NumberZero, 16, 13, 9);
            else AddZero(PostX, PostY);
        }

        void AddZero(float x, float y) { Npcs.Add(new Npc("zero", 0, x, y, Dir.Down) { Zero = true }); }

        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "cellar", 15, 29, Dir.Left); }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenDeep) ? null : Story.DeepSeen(Field.Now);
        public override IEnumerator<int> Step(Field f)
        {
            if (!woke)
                foreach (Foe e in Foes)
                    if (e.Kind == FoeKind.NumberZero && !e.Dead && f.Player.Y < 18 * 32 && e.Distance(f.Player) < 190) { woke = true; return Story.ZeroWakes(f, e); }
            return null;
        }
        /// (the lamps of the hall are his: they open nothing)
        public override IEnumerator<int> LampsDone() => null;
        public override IEnumerator<int> PackDone(int pack)
        {
            if (pack != 9) return base.PackDone(pack);
            AddZero(Field.Now.LastX, Field.Now.LastY);
            return Story.ZeroFalls(Field.Now, this);
        }
        public override IEnumerator<int> Talk(Npc n) => n.Id == "tik" ? Story.TikWakes(Field.Now, this, n) : n.Id == "zero" ? ZeroRests() : null;
        static IEnumerator<int> ZeroRests() { yield return Dialog.Tell(Tr("He has stopped. Somebody has hung a small lamp on his hammer.", "Se ha parado. Alguien le ha colgado una lamparita del martillo.", "Il s'est arrêté. Quelqu'un a accroché une petite lampe à son marteau.")); }
    }
}
