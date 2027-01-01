// Folk.cs -- who is met in Embers of Qasira: the rows of its people, its foes, and the pictures that only it has.
// The other half of ../engine/People.cs. A new foe needs its name in FoeKind and its line in FoeInfo.Of, in the same place.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class Actor
    {
        public const int ShadeRow = 44, OneRow = 45;    // the Shade as a hero, and Tik's eldest brother (art/sea_art.py)
        public const int ShortRows = 50;        // people of Marsa, with separate walking and cheer cells
        public const int LoomRow = 60, MothRow = 61;    // the great loom, which stands still; the hurt moth
        public const int WeeperRow = 62;        // the Weeper at peace

        /// Has somebody at this height over the ground a shadow?
        static bool ShadowWhen(float z) => true;

        /// The pictures that are not a row of cells; false: this one is.
        bool OwnSprite(int x, int y)
        {
            if (Row < LoomRow) return false;
            if (Row == LoomRow) Gfx.Actor2(Gfx.Loom, x, y);
            else if (Row == MothRow) Gfx.Actor2(Gfx.Small3 + (Z > 0 ? Game.Frame / 6 & 1 : 0), x, y);
            else Gfx.Actor2(Gfx.Boss4 + (Pose >= 0 ? Pose : 3), x, y + (Game.Frame / 50 & 1) * 2);
            return true;
        }

        /// The rows that are only in this game's pictures; false: it is one of the engine's.
        static bool OwnCell(int row, int cell, int x, int y)
        {
            if (row < ShortRows) return false;
            int person = row - ShortRows;
            int region = cell == Cheer ? Gfx.People4Cheer + person
                : Gfx.People4 + person * 12 + (cell < 12 ? cell : 0);
            Gfx.Actor(region, x, y);
            return true;
        }
    }

    public partial class Npc
    {
        public bool Beaten;                     // Zahir, sitting among the stars he sees

        bool OwnPicture(int x, int y)
        {
            if (!Beaten) return false;
            Gfx.Actor2(Gfx.Beaten + (Game.Frame / 12 & 1), x, y);
            return true;
        }
    }

    public enum FoeKind { Jelly, Scorp, Batty, Cobra, Jackal, Wisp, Skel, Bandit, Mummy, Golem, Shade,
        EmberJelly, StoneScorp, Vulture, Scarab, Spider, Sentry, Orrery,
        Toad, BogCobra, MarshWisp, Croc, Serpent,
        GoldSkel, Imp, SandMummy, RedGolem, SunKing,
        // the second act: the wilds, the Ironroot Mine, the Whisperwood
        DuskWolf, GloomBat, CinderWisp, OreSpider, CoalGolem, IronWarden,
        BrambleToad, MossGolem, Lantern, OldRoot,
        // the Salt and the House of Looms
        SaltScorp, Mirage, SaltGolem, ClothMoth, LoomSpider, RagKing, LongVeil,
        // the far side of the Salt, and what is under it (Sea.cs)
        BrineHound, SaltCrab, Glare, Drowned, Lampfish, BrineJelly, BlackEel, AnchorGolem, Goad, Weeper }

    public partial class FoeInfo
    {
        public static readonly FoeInfo[] Of = {
            new FoeInfo("Sand Jelly", "Gelatina", "Gelée des Sables", 20, 11, 4, 3, 6, 8, 7, 0.7f, Element.Ice, Element.None, 0, Sheet.Small, 0, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Scorpion", "Escorpión", "Scorpion", 28, 14, 4, 6, 8, 12, 10, 1.1f, Element.Ice, Element.None, 0, Sheet.Small, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Cave Bat", "Murciélago", "Chauve-souris", 26, 17, 6, 4, 13, 14, 9, 1.5f, Element.Light, Element.None, 0, Sheet.Small, 2, Color.White, Trick.None, 0, "", "", "") { Flies = true },
            new FoeInfo("Cobra", "Cobra", "Cobra", 40, 18, 7, 6, 9, 18, 14, 1.2f, Element.Ice, Element.None, 2, Sheet.Small, 3, Color.White, Trick.Venom, 3, "Venom Spit", "Veneno", "Crachat Venimeux"),
            new FoeInfo("Jackal", "Chacal", "Chacal", 30, 15, 4, 4, 11, 14, 11, 1.6f, Element.Fire, Element.None, 0, Sheet.Small, 4, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Night Wisp", "Fuego Fatuo", "Feu Follet", 40, 12, 18, 4, 10, 22, 14, 1.0f, Element.Light, Element.Fire, 2, Sheet.Small, 5, Color.White, Trick.Fire, 2, "Blue Fire", "Fuego Azul", "Feu Bleu") { Flies = true },
            new FoeInfo("Rust Skeleton", "Esqueleto", "Squelette Rouillé", 60, 25, 6, 10, 9, 28, 20, 1.0f, Element.Light, Element.Ice, 1, Sheet.Small, 6, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Zahir the Veil", "Zahir el Velado", "Zahir le Voilé", 190, 18, 10, 7, 10, 110, 130, 1.0f, Element.None, Element.None, -1, Sheet.Big, 0, Color.White, Trick.Dance, 3, "Veil Dance", "Danza del Velo", "Danse du Voile") { Stays = true },
            new FoeInfo("Mummy King", "Rey Momia", "Roi Momie", 210, 30, 17, 11, 8, 95, 100, 0.8f, Element.Fire, Element.Ice, 1, Sheet.Big, 1, Color.White, Trick.Curse, 2, "Dry Curse", "Maldición Seca", "Malédiction Sèche"),
            new FoeInfo("Sand Golem", "Gólem de Arena", "Golem de Sable", 250, 33, 6, 17, 6, 105, 90, 0.7f, Element.Spark, Element.Fire, 3, Sheet.Big, 2, Color.White, Trick.Slam, 3, "Landslide", "Avalancha", "Avalanche"),
            new FoeInfo("Shade, Lamp-Eater", "Sombra Devoralámparas", "Ombre Mangeuse de Lampes", 2600, 70, 44, 22, 14, 900, 500, 0f, Element.Light, Element.None, -1, Sheet.Boss, 0, Color.White, Trick.Shade, 2, "Smoke Wave", "Ola de Humo", "Vague de Fumée") { Hovers = true },
            new FoeInfo("Ember Jelly", "Gelatina Ígnea", "Gelée de Braise", 62, 34, 20, 10, 8, 34, 40, 0.8f, Element.Ice, Element.Fire, 0, Sheet.Small, 0, 0xFF70A0FF, Trick.Fire, 3, "Spit Ember", "Escupir Brasa", "Crache-Braise"),
            new FoeInfo("Stone Scorpion", "Escorpión Pétreo", "Scorpion de Pierre", 74, 38, 8, 17, 9, 40, 48, 1.1f, Element.Ice, Element.None, 0, Sheet.Small, 1, 0xFFE0B8A0, Trick.None, 0, "", "", ""),
            new FoeInfo("Vulture", "Buitre", "Vautour", 66, 37, 10, 9, 15, 40, 44, 1.8f, Element.Spark, Element.None, 0, Sheet.Small2, 2, Color.White, Trick.None, 0, "", "", "") { Flies = true },
            new FoeInfo("Scarab", "Escarabajo", "Scarabée", 80, 42, 10, 20, 10, 50, 68, 1.2f, Element.Ice, Element.None, 1, Sheet.Small2, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Brass Spider", "Araña de Latón", "Araignée de Laiton", 70, 40, 22, 15, 13, 46, 56, 1.3f, Element.Spark, Element.None, 4, Sheet.Small2, 4, Color.White, Trick.Bolt, 3, "Static", "Estática", "Statique"),
            new FoeInfo("Brass Sentry", "Centinela de Latón", "Sentinelle de Laiton", 210, 46, 14, 20, 9, 120, 180, 0.8f, Element.Spark, Element.Fire, 1, Sheet.Big2, 0, Color.White, Trick.Slam, 3, "Halberd Sweep", "Barrido", "Balayage"),
            new FoeInfo("The Orrery", "El Planetario", "Le Planétaire", 1100, 50, 32, 18, 12, 520, 800, 0f, Element.Spark, Element.None, -1, Sheet.Boss2, 0, Color.White, Trick.Guardian, 2, "Falling Planets", "Caída de Planetas", "Chute de Planètes") { Hovers = true },
            new FoeInfo("Bog Toad", "Sapo del Cenagal", "Crapaud des Marais", 108, 48, 20, 14, 8, 66, 72, 0.9f, Element.Spark, Element.None, 0, Sheet.Small2, 0, Color.White, Trick.Venom, 3, "Sticky Tongue", "Lengua Pegajosa", "Langue Collante"),
            new FoeInfo("Reed Cobra", "Cobra de Juncos", "Cobra des Roseaux", 100, 51, 26, 14, 12, 70, 80, 1.4f, Element.Ice, Element.None, 2, Sheet.Small, 3, 0xFFFFE0A0, Trick.Venom, 3, "Venom Spit", "Veneno", "Crachat Venimeux"),
            new FoeInfo("Marsh Light", "Fuego del Pantano", "Feu des Marais", 92, 30, 44, 10, 13, 74, 84, 1.1f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFF90FFA0, Trick.Fire, 2, "Green Fire", "Fuego Verde", "Feu Vert") { Flies = true },
            new FoeInfo("Crocodile", "Cocodrilo", "Crocodile", 320, 58, 16, 20, 9, 190, 260, 1.0f, Element.Ice, Element.None, 1, Sheet.Big2, 1, Color.White, Trick.Dance, 3, "Double Bite", "Doble Dentellada", "Double Morsure"),
            new FoeInfo("Moon Serpent", "Sierpe Lunar", "Serpent de Lune", 1700, 58, 42, 20, 14, 820, 1200, 0f, Element.Spark, Element.Ice, -1, Sheet.Boss2, 1, Color.White, Trick.Guardian, 2, "Cold Tide", "Marea Fría", "Marée Froide"),
            new FoeInfo("Gilded Bones", "Huesos Dorados", "Os Dorés", 140, 64, 16, 24, 11, 100, 120, 1.1f, Element.Light, Element.Ice, 1, Sheet.Small, 6, 0xFF80E0FF, Trick.None, 0, "", "", ""),
            new FoeInfo("Shadow Imp", "Diablillo", "Diablotin d'Ombre", 120, 52, 48, 14, 17, 100, 104, 1.5f, Element.Light, Element.None, 5, Sheet.Small2, 3, Color.White, Trick.Bolt, 2, "Dark Spark", "Chispa Oscura", "Étincelle Noire") { Flies = true },
            new FoeInfo("Royal Mummy", "Momia Real", "Momie Royale", 420, 68, 40, 22, 9, 260, 320, 0.8f, Element.Fire, Element.Ice, 3, Sheet.Big, 1, Color.White, Trick.Curse, 2, "Dry Curse", "Maldición Seca", "Malédiction Sèche"),
            new FoeInfo("Red Golem", "Gólem Rojo", "Golem Rouge", 440, 72, 14, 32, 7, 270, 300, 0.7f, Element.Spark, Element.Fire, 1, Sheet.Big, 2, 0xFF90A0FF, Trick.Slam, 3, "Landslide", "Avalancha", "Avalanche"),
            new FoeInfo("The Sun King", "El Rey Sol", "Le Roi Soleil", 2200, 67, 47, 24, 13, 1300, 1600, 0f, Element.Ice, Element.Fire, -1, Sheet.Boss2, 2, Color.White, Trick.Guardian, 2, "Noon Without Mercy", "Mediodía sin Piedad", "Midi sans Pitié"),
            // the second act: pictures of the first act, tinted, until they have their own
            new FoeInfo("Dusk Wolf", "Lobo del Ocaso", "Loup du Crépuscule", 165, 76, 10, 20, 17, 110, 90, 1.7f, Element.Fire, Element.None, 0, Sheet.Small, 4, 0xFFC09090, Trick.None, 0, "", "", ""),
            new FoeInfo("Gloom Bat", "Murciélago Lóbrego", "Chauve-souris Noire", 135, 72, 20, 18, 19, 100, 80, 1.6f, Element.Light, Element.None, 2, Sheet.Small, 2, 0xFFC080A0, Trick.None, 0, "", "", "") { Flies = true },
            new FoeInfo("Cinder Wisp", "Fuego de Ceniza", "Feu de Cendre", 145, 44, 64, 16, 15, 120, 100, 1.1f, Element.Ice, Element.Fire, 2, Sheet.Small, 5, 0xFF4080FF, Trick.Fire, 2, "Cinders", "Cenizas", "Escarbilles") { Flies = true },
            new FoeInfo("Ore Spider", "Araña de Mena", "Araignée de Minerai", 165, 76, 30, 26, 14, 120, 110, 1.3f, Element.Fire, Element.None, 4, Sheet.Small2, 4, 0xFF8090A0, Trick.Bolt, 3, "Iron Web", "Red de Hierro", "Toile de Fer"),
            new FoeInfo("Coal Golem", "Gólem de Carbón", "Golem de Charbon", 570, 86, 14, 34, 7, 320, 340, 0.7f, Element.Ice, Element.Fire, 3, Sheet.Big, 2, 0xFF607078, Trick.Slam, 3, "Rockfall", "Derrumbe", "Éboulis"),
            new FoeInfo("The Iron Warden", "El Guardián de Hierro", "Le Gardien de Fer", 2300, 77, 30, 28, 11, 1400, 1500, 0f, Element.Spark, Element.None, -1, Sheet.Big2, 0, 0xFF9898B0, Trick.Slam, 3, "Ironfall", "Caída de Hierro", "Chute de Fer") { Guardian = true },
            new FoeInfo("Bramble Toad", "Sapo de Zarza", "Crapaud des Ronces", 190, 78, 34, 20, 11, 135, 110, 1.0f, Element.Fire, Element.None, 0, Sheet.Small2, 0, 0xFF80C0D0, Trick.Venom, 3, "Thorn Spit", "Escupir Espinas", "Crachat d'Épines"),
            new FoeInfo("Moss Golem", "Gólem de Musgo", "Golem de Mousse", 600, 86, 18, 34, 7, 350, 360, 0.7f, Element.Fire, Element.Ice, 3, Sheet.Big, 2, 0xFF70C080, Trick.Slam, 3, "Falling Bough", "Rama Caída", "Branche Tombante"),
            new FoeInfo("Lost Lantern", "Farol Perdido", "Lanterne Perdue", 160, 46, 66, 16, 16, 135, 120, 1.1f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFF80FFC0, Trick.Fire, 2, "False Light", "Luz Falsa", "Fausse Lumière") { Flies = true },
            new FoeInfo("The Old Root", "La Raíz Vieja", "La Vieille Racine", 2500, 70, 46, 24, 13, 1800, 1800, 0f, Element.Fire, Element.Ice, -1, Sheet.Boss2, 1, 0xFF60D8A0, Trick.Guardian, 2, "All the Leaves", "Todas las Hojas", "Toutes les Feuilles"),
            new FoeInfo("Salt Scorpion", "Escorpión de Sal", "Scorpion de Sel", 200, 88, 14, 28, 13, 170, 150, 1.2f, Element.Fire, Element.Ice, 0, Sheet.Small, 1, 0xFFFFE8E0, Trick.None, 0, "", "", ""),
            new FoeInfo("Mirage", "Espejismo", "Mirage", 175, 50, 74, 18, 18, 180, 170, 1.2f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFFFFC0E0, Trick.Bolt, 2, "Glare", "Resplandor", "Éblouissement") { Flies = true },
            new FoeInfo("Salt Golem", "Gólem de Sal", "Golem de Sel", 700, 94, 18, 38, 7, 420, 420, 0.7f, Element.Fire, Element.Ice, 3, Sheet.Big, 2, 0xFFFFE0E0, Trick.Slam, 3, "Crust Breaker", "Rompecostra", "Brise-Croûte"),
            new FoeInfo("Cloth Moth", "Polilla de Tela", "Mite de Toile", 170, 78, 62, 16, 19, 190, 160, 1.5f, Element.Fire, Element.None, 2, Sheet.Small3, 0, Color.White, Trick.Venom, 3, "Dust of Sleep", "Polvo de Sueño", "Poudre de Sommeil") { Woven = true, Flies = true },
            new FoeInfo("Loom Spider", "Araña del Telar", "Araignée du Métier", 210, 86, 50, 24, 15, 210, 190, 1.3f, Element.Spark, Element.None, 4, Sheet.Small2, 4, 0xFFFFD0C0, Trick.Bolt, 3, "Tight Thread", "Hilo Tenso", "Fil Tendu") { Woven = true },
            new FoeInfo("Patchwork King", "Rey de Retales", "Roi de Chiffons", 640, 92, 66, 26, 10, 460, 480, 0.8f, Element.Fire, Element.Ice, 3, Sheet.Big, 1, 0xFFFFD8C0, Trick.Curse, 2, "Loose Ends", "Cabos Sueltos", "Bouts de Fil") { Woven = true },
            new FoeInfo("The Long Veil", "El Velo Largo", "Le Long Voile", 2800, 78, 52, 26, 15, 2400, 2400, 0f, Element.Light, Element.Ice, -1, Sheet.Boss3, 0, Color.White, Trick.Guardian, 2, "Nine Hundred Years", "Novecientos Años", "Neuf Cents Ans") { Woven = true, Hovers = true },
            // the far side of the Salt, and what is under it
            new FoeInfo("Brine Hound", "Can de Salmuera", "Chien de Saumure", 250, 96, 30, 24, 18, 260, 190, 1.7f, Element.Fire, Element.Ice, 0, Sheet.Small, 4, 0xFFFFE8D0, Trick.Dance, 4, "Double Bite", "Doble Dentellada", "Double Morsure"),
            new FoeInfo("Salt Crab", "Cangrejo de Sal", "Crabe de Sel", 280, 92, 20, 40, 11, 270, 220, 0.9f, Element.Spark, Element.Ice, 1, Sheet.Small4, 2, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Glare", "Resol", "Éclat", 210, 50, 88, 18, 17, 260, 200, 1.2f, Element.Dark, Element.Light, 2, Sheet.Small, 5, 0xFFF0FFFF, Trick.Fire, 2, "White Noon", "Mediodía Blanco", "Midi Blanc") { Flies = true },
            new FoeInfo("Drowned Sailor", "Marinero Ahogado", "Matelot Noyé", 300, 100, 40, 30, 13, 300, 260, 1.0f, Element.Light, Element.Ice, 1, Sheet.Small, 6, 0xFFE0E090, Trick.Venom, 4, "Old Shanty", "Vieja Saloma", "Vieille Chanson"),
            new FoeInfo("Lampfish", "Pez Farol", "Poisson-Lanterne", 260, 84, 74, 24, 15, 300, 240, 1.1f, Element.Dark, Element.Light, 2, Sheet.Small4, 0, Color.White, Trick.Bolt, 2, "Come Closer", "Acércate", "Approche Donc") { Flies = true },
            new FoeInfo("Brine Jelly", "Gelatina Salobre", "Gelée Saumâtre", 330, 80, 66, 20, 10, 290, 210, 0.8f, Element.Spark, Element.Ice, 0, Sheet.Small, 0, 0xFFFFC890, Trick.Venom, 3, "Sting", "Picadura", "Piqûre"),
            new FoeInfo("Black Eel", "Anguila Negra", "Anguille Noire", 270, 100, 60, 22, 19, 310, 250, 1.5f, Element.Spark, Element.Dark, 4, Sheet.Small, 3, 0xFFA07868, Trick.Bolt, 3, "Slow Lightning", "Rayo Lento", "Éclair Lent"),
            new FoeInfo("Anchor Golem", "Gólem del Ancla", "Golem à l'Ancre", 900, 112, 30, 38, 9, 700, 620, 0.7f, Element.Spark, Element.Ice, 3, Sheet.Big, 2, 0xFFD8B880, Trick.Slam, 3, "Drop Anchor", "Echar el Ancla", "Jeter l'Ancre"),
            new FoeInfo("Goad", "Aguijón", "Aiguillon", 650, 60, 44, 26, 5, 700, 400, 0f, Element.Dark, Element.Light, -1, Sheet.Small4, 1, Color.White, Trick.Bolt, 1, "Look at the Light", "Mira la Luz", "Regarde la Lumière") { Guardian = true, Still = true },
            new FoeInfo("The Weeper", "La Que Llora", "La Pleureuse", 4000, 84, 44, 30, 14, 1200, 0, 0f, Element.None, Element.None, -1, Sheet.Boss4, 0, Color.White, Trick.Guardian, 2, "The Whole Sea", "El Mar Entero", "La Mer Entière") { Calm = true },
        };
    }

    public partial class Foe
    {
        /// Zahir only sits down among his stars.
        bool BeatenPicture(int x, int y, int frame, bool inactive)
        {
            if (Kind != FoeKind.Bandit) return false;
            if (inactive) Video.SetMultiplyColor(0xFFFFFF | Gfx.InactiveFoeAlpha);
            Gfx.Actor2(Gfx.Beaten + (frame / 12 & 1), x, y);
            if (inactive) Video.SetMultiplyColor(Color.White);
            return true;
        }

        /// The sheets that only this game has, and the Crocodile; false: the engine draws it.
        bool OwnPicture(int c, int x, int y)
        {
            if (Info.Sheet == Sheet.Small4) Gfx.Actor(Gfx.Small4 + Info.Row * 6 + c, x, y);
            else if (Info.Sheet == Sheet.Boss4) Gfx.Actor2(Gfx.Boss4 + c, x, y);
            else if (Kind == FoeKind.Croc) {
                // his picture is clear where the green should be: that goes behind it
                int region = Gfx.Big2 + Info.Row * 4 + c;
                if (Dir == Qasira.Dir.Right) { Gfx.Actor2Mirrored(Gfx.CrocFill + c, x, y); Gfx.Actor2Mirrored(region, x, y); }
                else { Gfx.Actor2(Gfx.CrocFill + c, x, y); Gfx.Actor2(region, x, y); }
            } else return false;
            return true;
        }
    }
}
