// Folk.cs -- who is met in Kindling of Qasira: the rows of its people, its foes, and the pictures that only it has.
// The other half of ../engine/People.cs. A new foe needs its name in FoeKind and its line in FoeInfo.Of, in the same place.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class Actor
    {
        /// From here up in CastTex: the people of this story.
        public const int CastRows = 80, Samira = 80, Yunus = 81, Dalila = 82, Omar = 83, Herald = 84, One = 85, Zara = 86, King = 87, Sahar = 88;

        /// Has somebody at this height over the ground a shadow? Things on a bench or a bed throw none of their own.
        static bool ShadowWhen(float z) => z == 0;

        /// The pictures that are not a row of cells: there are none.
        bool OwnSprite(int x, int y) => false;

        /// The rows that are only in this game's pictures; false: it is one of the engine's.
        static bool OwnCell(int row, int cell, int x, int y)
        {
            if (row < CastRows) return false;
            Gfx.ActorC((row - CastRows) * 20 + cell, x, y);
            return true;
        }
    }

    public partial class Npc
    {
        public bool Big;                        // (the smoke) it has grown
        public bool Smoke;                      // the small cold thing: a wisp the colour of an empty hearth
        public int Pic = -1;                    // a picture of CastTex that stands still: a thing, not a person
        public int Statue = -1;                 // a cell of the guardians' pictures, in stone
        public bool Zero;                       // Number Zero, who has stopped
        public int Tint = Color.White;          // (of a statue)

        protected override bool Shadow => Z == 0 && Pic < 0 && Statue < 0;

        bool OwnPicture(int x, int y)
        {
            if (Pic >= 0) Gfx.ActorC(Pic, x, y);
            else if (Statue >= 0) {
                Video.SetMultiplyColor(Tint);
                Gfx.Actor2(Statue, x, y);
                Video.SetMultiplyColor(Color.White);
            } else if (Smoke) {
                Video.SetMultiplyColor(0xFF6C4858);
                int by = y - 6 - (int)(Math.Sin(Game.Frame * 0.08) * 3);
                if (Big) Gfx.ActorBig(Gfx.Small + 5 * 6 + (Game.Frame / 16 & 1), x, by, 1.5f);
                else Gfx.Actor(Gfx.Small + 5 * 6 + (Game.Frame / 16 & 1), x, by);
                Video.SetMultiplyColor(Color.White);
            } else if (Zero) {
                Video.SetMultiplyColor(FoeInfo.Of[(int)FoeKind.NumberZero].Tint);
                Gfx.Actor2(Gfx.Big2, x, y);
                Video.SetMultiplyColor(Color.White);
            } else return false;
            return true;
        }
    }

    public enum FoeKind { Jelly, Scorp, Jackal, GlassScorp, Bat, Draught, Cog, Boiler, NumberZero,
        // chapter two: the King's road, the Star Tower
        Vulture, Scarab, Dust, Spider, Sentry, Moth, Imp, Orrery,
        // chapter three: the Ironroot Mine, the Whisperwood
        GloomBat, OreSpider, Cinder, CoalGolem, Warden, DuskWolf, Toad, Glow, MossGolem }

    public partial class FoeInfo
    {
        public static readonly FoeInfo[] Of = {
            // name, hp, attack, magic, defense, speed, xp, gold, pace, weak, resists, drop, picture, trick
            new FoeInfo("Sand Jelly", "Gelatina", "Gelée des Sables", 20, 11, 4, 3, 6, 8, 7, 0.7f, Element.Ice, Element.None, 0, Sheet.Small, 0, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Scorpion", "Escorpión", "Scorpion", 28, 14, 4, 6, 8, 12, 10, 1.1f, Element.Ice, Element.None, 0, Sheet.Small, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Jackal", "Chacal", "Chacal", 28, 14, 4, 4, 11, 13, 11, 1.6f, Element.Fire, Element.None, 0, Sheet.Small, 4, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Glass Scorpion", "Escorpión de Vidrio", "Scorpion de Verre", 74, 17, 6, 8, 9, 40, 40, 1.0f, Element.Fire, Element.Ice, 1, Sheet.Small, 1, 0xFFFFE8C8, Trick.Venom, 3, "Splinter", "Esquirla", "Éclat"),
            new FoeInfo("Cellar Bat", "Murciélago de Sótano", "Chauve-souris de Cave", 30, 16, 6, 4, 13, 14, 9, 1.5f, Element.Light, Element.None, 0, Sheet.Small, 2, Color.White, Trick.None, 0, "", "", "") { Flies = true },
            new FoeInfo("Cold Draught", "Corriente Fría", "Courant d'Air", 36, 12, 16, 4, 10, 20, 12, 1.0f, Element.Fire, Element.Ice, 2, Sheet.Small, 5, 0xFFE8C8B8, Trick.Fire, 2, "Cold Breath", "Aliento Frío", "Souffle Froid") { Flies = true },
            new FoeInfo("Runaway Cog", "Engranaje Suelto", "Rouage en Fuite", 40, 17, 10, 9, 11, 22, 18, 1.3f, Element.Spark, Element.Fire, 0, Sheet.Small2, 4, Color.White, Trick.Bolt, 3, "Static", "Estática", "Statique"),
            new FoeInfo("Old Boiler", "Caldera Vieja", "Vieille Chaudière", 170, 24, 8, 11, 6, 70, 70, 0.7f, Element.Ice, Element.Fire, 3, Sheet.Big, 2, 0xFF90A0C8, Trick.Slam, 3, "Blown Lid", "Tapa Volada", "Couvercle Sauté"),
            new FoeInfo("Number Zero", "Número Cero", "Numéro Zéro", 420, 25, 12, 10, 8, 180, 120, 0f, Element.Spark, Element.Fire, -1, Sheet.Big2, 0, 0xFF7088B8, Trick.Slam, 3, "Lights Out", "Apagón", "Extinction") { Guardian = true, Stays = true },
            new FoeInfo("Vulture", "Buitre", "Vautour", 62, 25, 8, 7, 15, 34, 24, 1.8f, Element.Spark, Element.None, 0, Sheet.Small2, 2, Color.White, Trick.None, 0, "", "", "") { Flies = true },
            new FoeInfo("Scarab", "Escarabajo", "Scarabée", 72, 27, 8, 14, 10, 38, 30, 1.2f, Element.Ice, Element.None, 0, Sheet.Small2, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Dust Devil", "Remolino", "Tourbillon de Sable", 64, 20, 24, 6, 13, 40, 28, 1.2f, Element.Light, Element.None, 2, Sheet.Small, 5, 0xFF80C0FF, Trick.Bolt, 3, "Grit", "Arenilla", "Sable aux Yeux") { Flies = true },
            new FoeInfo("Brass Spider", "Araña de Latón", "Araignée de Laiton", 70, 28, 20, 11, 13, 42, 34, 1.3f, Element.Spark, Element.None, 4, Sheet.Small2, 4, Color.White, Trick.Bolt, 3, "Static", "Estática", "Statique"),
            new FoeInfo("Brass Sentry", "Centinela de Latón", "Sentinelle de Laiton", 230, 34, 12, 15, 9, 100, 90, 0.8f, Element.Spark, Element.Fire, 1, Sheet.Big2, 0, Color.White, Trick.Slam, 3, "Halberd Sweep", "Barrido", "Balayage"),
            new FoeInfo("Lost Moth", "Polilla Perdida", "Papillon Perdu", 58, 24, 22, 6, 16, 42, 30, 1.5f, Element.Fire, Element.None, 2, Sheet.Small3, 0, Color.White, Trick.Venom, 3, "Wing Dust", "Polvo de Alas", "Poudre d'Ailes") { Flies = true },
            new FoeInfo("Homeless Dark", "Oscuridad sin Casa", "Noir sans Logis", 74, 24, 26, 8, 15, 48, 38, 1.4f, Element.Light, Element.None, 5, Sheet.Small2, 3, Color.White, Trick.Bolt, 2, "Dark Spark", "Chispa Oscura", "Étincelle Noire") { Flies = true },
            new FoeInfo("The Orrery", "El Planetario", "Le Planétaire", 1150, 34, 24, 13, 12, 480, 400, 0f, Element.Spark, Element.None, -1, Sheet.Boss2, 0, Color.White, Trick.Guardian, 2, "Falling Planets", "Caída de Planetas", "Chute de Planètes") { Hovers = true },
            new FoeInfo("Gloom Bat", "Murciélago Lóbrego", "Chauve-souris Noire", 96, 36, 12, 10, 18, 62, 42, 1.6f, Element.Light, Element.None, 2, Sheet.Small, 2, 0xFFC080A0, Trick.None, 0, "", "", "") { Flies = true },
            new FoeInfo("Ore Spider", "Araña de Mena", "Araignée de Minerai", 122, 38, 24, 16, 14, 70, 52, 1.3f, Element.Fire, Element.None, 4, Sheet.Small2, 4, 0xFF8090A0, Trick.Bolt, 3, "Iron Web", "Red de Hierro", "Toile de Fer"),
            new FoeInfo("Cinder Wisp", "Fuego de Ceniza", "Feu de Cendre", 104, 28, 36, 10, 15, 72, 50, 1.1f, Element.Ice, Element.Fire, 2, Sheet.Small, 5, 0xFF4080FF, Trick.Fire, 2, "Cinders", "Cenizas", "Escarbilles") { Flies = true },
            new FoeInfo("Coal Golem", "Gólem de Carbón", "Golem de Charbon", 380, 46, 12, 20, 8, 170, 150, 0.7f, Element.Ice, Element.Fire, 3, Sheet.Big, 2, 0xFF607078, Trick.Slam, 3, "Rockfall", "Derrumbe", "Éboulis"),
            new FoeInfo("The Warden", "El Guardián", "Le Gardien", 1950, 60, 20, 18, 12, 760, 600, 0f, Element.Spark, Element.None, -1, Sheet.Big2, 0, 0xFF9898B0, Trick.Slam, 3, "Ironfall", "Caída de Hierro", "Chute de Fer") { Guardian = true, Stays = true },
            new FoeInfo("Dusk Wolf", "Lobo del Ocaso", "Loup du Crépuscule", 132, 43, 10, 13, 17, 80, 56, 1.7f, Element.Fire, Element.None, 0, Sheet.Small, 4, 0xFFC09090, Trick.None, 0, "", "", ""),
            new FoeInfo("Bramble Toad", "Sapo de Zarza", "Crapaud des Ronces", 148, 42, 26, 14, 11, 84, 60, 1.0f, Element.Fire, Element.None, 0, Sheet.Small2, 0, 0xFF80C0D0, Trick.Venom, 3, "Thorn Spit", "Escupir Espinas", "Crachat d'Épines"),
            new FoeInfo("Marsh Glow", "Luz del Pantano", "Lueur des Marais", 118, 28, 40, 11, 16, 86, 62, 1.1f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFF80FFC0, Trick.Fire, 2, "Green Fire", "Fuego Verde", "Feu Vert") { Flies = true },
            new FoeInfo("Moss Golem", "Gólem de Musgo", "Golem de Mousse", 460, 57, 14, 21, 8, 210, 170, 0.7f, Element.Fire, Element.Ice, 3, Sheet.Big, 2, 0xFF70C080, Trick.Slam, 3, "Falling Bough", "Rama Caída", "Branche Tombante"),
        };
    }

    public partial class Foe
    {
        // none of them has a picture of its own: the engine draws them all
        bool BeatenPicture(int x, int y, int frame, bool inactive) => false;
        bool OwnPicture(int c, int x, int y) => false;
    }
}
