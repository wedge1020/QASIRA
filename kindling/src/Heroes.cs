// Heroes.cs -- who walks through Kindling of Qasira, what they carry and what they can do, what can happen (Flag), and how its saved
// games are laid out: the other half of ../engine/Party.cs, which calls all of this.
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class Hero
    {
        string NameNow => name;
        /// Its People row (Actor.Row) and its portrait (Gfx.Portrait): Samira's and Yunus's are in CastTex.
        public int Row => Id == 0 ? Actor.Samira : Id == 1 ? Actor.Yunus : 2;
        public int Portrait => Id == 0 ? 40 : Id == 1 ? 41 : 2;
        /// Rods for the magicians, poles and fists for the others.
        public bool Mage => Id == 0;
        public string Trade => Id == 0 ? Tr("Lampwright", "Lamparera", "Lampiste") : Id == 1 ? Tr("Apprentice", "Aprendiz", "Apprenti") : Tr("Number seven", "Número siete", "Numéro sept");

        public int WeaponAttack => Weapon * 6;
        public int WeaponMagic => Weapon * 4;
        public int Attack => Str + WeaponAttack;
        public int Magic => Mag + WeaponMagic;
        public int Defense => Def + Armor * 4;
        public int Ward => Defense;             // against magic

        // what a class gives in Embers, in a battle: nobody has one here
        public bool Sparks => false;            // throws a spark for a plain blow, and gets some MP back after every action
        public bool Fierce => false;            // strikes true twice as often
        public bool Kind => false;              // heals a quarter more
    }

    public static partial class Items
    {
        // gear by hero and tier: a name and a word about it, in all three languages
        static readonly string[,] weapons = {
            { "Wick Trimmer", "Brass Snuffer", "Lamplighter's Pole", "Glassblower's Cane" },
            { "Shutter Pole", "Good Broom", "Iron Crowbar", "Miner's Pick" },
            { "New Cog", "Brass Knuckle", "Ram Piston", "Pump Fist" },
            { "Despabiladera", "Apagavelas", "Pértiga de Farolero", "Caña de Soplar" },
            { "Palo de Postigos", "Escoba Buena", "Palanca de Hierro", "Pico de Minero" },
            { "Engranaje Nuevo", "Puño de Latón", "Pistón Ariete", "Puño de Bomba" },
            { "Mouchettes", "Éteignoir", "Perche d'Allumeur", "Canne à Souffler" },
            { "Perche à Volets", "Bon Balai", "Pied-de-Biche", "Pic de Mineur" },
            { "Rouage Neuf", "Poing de Laiton", "Piston Bélier", "Poing de Pompe" },
        };
        static readonly string[,] weaponWords = {
            { "Her first tool. She has never lost it.", "Puts out a fire. Or a jackal.", "Long enough to reach any lamp in town.", "Dalila's second best. She has counted them." },
            { "Opens every shutter on the street.", "The other one is for floors.", "Omar has been looking for it since spring.", "It goes in. Getting it out is the work." },
            { "Every tooth in place. He is very proud.", "For knocking on doors. Or on jackals.", "Goes out fast. Comes back slowly.", "Up, down, up, down. He hums along." },
            { "Su primera herramienta. Nunca la ha perdido.", "Apaga un fuego. O a un chacal.", "Llega a cualquier lámpara del pueblo.", "La segunda mejor de Dalila. Las tiene contadas." },
            { "Abre todos los postigos de la calle.", "La otra es para los suelos.", "Omar la busca desde la primavera.", "Clavarlo es fácil. Lo que cuesta es sacarlo." },
            { "Con todos sus dientes. Está muy orgulloso.", "Para llamar a puertas. O a chacales.", "Sale deprisa. Vuelve despacio.", "Arriba, abajo, arriba, abajo. Y él tararea." },
            { "Son premier outil. Elle ne l'a jamais perdu.", "Éteint un feu. Ou un chacal.", "Assez longue pour toutes les lampes de la ville.", "La deuxième de Dalila. Elle les a comptées." },
            { "Ouvre tous les volets de la rue.", "L'autre, c'est pour les sols.", "Omar le cherche depuis le printemps.", "Il entre bien. C'est le ressortir qui est dur." },
            { "Toutes ses dents. Il en est très fier.", "Pour frapper aux portes. Ou aux chacals.", "Part vite. Revient lentement.", "En haut, en bas, en haut. Et il fredonne." },
        };
        static readonly string[,] armors = {
            { "Work Apron", "Soot Apron", "Glazier's Coat", "Smith's Apron" },
            { "Hand-me-down Coat", "Quilted Vest", "Leather Jerkin", "Miner's Jacket" },
            { "Bright Shell", "Waxed Shell", "Riveted Shell", "Star-Iron Shell" },
            { "Delantal", "Delantal de Hollín", "Bata de Vidriero", "Mandil de Herrero" },
            { "Abrigo Heredado", "Chaleco Acolchado", "Jubón de Cuero", "Chaqueta Minera" },
            { "Concha Brillante", "Concha Encerada", "Concha Remachada", "Concha Estelar" },
            { "Tablier", "Tablier de Suie", "Blouse de Verrier", "Tablier de Forge" },
            { "Manteau Hérité", "Gilet Matelassé", "Pourpoint de Cuir", "Veste de Mineur" },
            { "Coque Brillante", "Coque Cirée", "Coque Rivetée", "Coque Stellaire" },
        };
        const int Heroes = 3;                   // the rows of each language in the tables above
        public const int BestTier = 3;
        public static readonly int[] GearPrice = { 0, 70, 220, 480 };

        // whose dish the soup is: the end of its help
        static readonly string[] soup = { "Samira's one recipe.", "La única receta de Samira.", "La seule recette de Samira." };
    }

    /// Things that have happened. The numbers are in the save file: add at the end.
    public enum Flag
    {
        Woke, MetDalila, SandTaken, EyesDone, FlameTaken, SeenCellar, SeenDeep, ZeroBeaten, TikWoke, OmarCame, ChapterDone,
        // small things
        Pegs, OneHolds, Relit, SeenTown, SeenDunes, SawSmoke,
        // what the party carries: the Tools page shows it in the order of Quest.Tools
        WhiteSand = 32, GlassEyes, HomeFlame,
        // Tik's own, for later chapters (the field knows what they do): the good head, the keel; and Dalila's lens
        Ram = 40, Keel, Lens,
        // chapter two
        Summoned, SeenRoad, SeenCourt, AtTable, StarKey, DinnerDone, SeenStar, MetSahar, NightBall, NightBack, Reported, StoneLaid, Chapter2Done,
        // chapter three
        CartReady, SeenHills, MetBashir, SeenMine, HamidFree, Scratched, Pumped, SeenDry, WardenDown, StarIron, Axe, MineShut,
        SeenWood, SeenHeart, WoodStirs, FortyCut, HeardLie, Chapter3Done,
        // nobody sets this one: a way that is shut for good needs it
        Never = 125,
        // the language of this adventure (neither: English)
        Spanish = 126, French = 127
    }

    public static partial class Party
    {
        /// Where the party wakes when there is nowhere else (an area), and where the story begins.
        public const string Home = "workshop", First = "workshop";

        // a word of the save that is free: Embers has the class there
        static int OwnWord { get => 0; set { } }
        static bool OfOther(Tech t) => false;
        /// Can the one in front light a spool (Lamp.Spool)?
        public static bool Weaves => true;

        public static List<Tech> Techs = new List<Tech> {
            new Tech { En = "Wick Flame", Es = "Pabilo", Fr = "Flammèche", HelpEn = "Burns one foe.", HelpEs = "Quema a un enemigo.",
                       HelpFr = "Brûle un ennemi.",
                       User = 0, Level = 1, Mp = 3, Power = 18, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Glass Rain", Es = "Lluvia Vítrea", Fr = "Pluie Vitrée", HelpEn = "Shards of light round the target.", HelpEs = "Esquirlas de luz junto al objetivo.",
                       HelpFr = "Des éclats de lumière autour de la cible.",
                       User = 0, Level = 3, Mp = 6, Power = 16, Magic = true, El = Element.Light, Aim = Aim.Circle, Anim = Anim.Spark },
            new Tech { En = "Glazed Ward", Es = "Vidriado", Fr = "Garde Vernie", HelpEn = "The party takes half damage for a while.", HelpEs = "El grupo sufre la mitad de daño un rato.",
                       HelpFr = "Moitié moins de dégâts, un moment.",
                       User = 0, Level = 5, Mp = 5, Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "Warm Bread", Es = "Pan Caliente", Fr = "Pain Chaud", HelpEn = "Heals one friend. He always has some.", HelpEs = "Cura a un amigo. Siempre lleva encima.",
                       HelpFr = "Soigne un ami. Il en a toujours sur lui.",
                       User = 1, Level = 1, Mp = 3, Power = 26, Magic = true, Aim = Aim.Ally, Anim = Anim.Heal },
            new Tech { En = "Open Shutter", Es = "Postigos", Fr = "Grand Volet", HelpEn = "Good morning, everyone: light on all foes.", HelpEs = "Buenos días: luz sobre todos.",
                       HelpFr = "Bonjour tout le monde : lumière sur tous.",
                       User = 1, Level = 2, Mp = 5, Power = 12, Magic = true, El = Element.Light, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Clean Sweep", Es = "Barrido", Fr = "Coup de Balai", HelpEn = "Sweeps up every foe near the target.", HelpEs = "Barre a todos cerca del objetivo.",
                       HelpFr = "Balaie tous les ennemis près de la cible.",
                       User = 1, Level = 4, Mp = 4, Power = 14, Aim = Aim.Circle, Anim = Anim.Spin },
            new Tech { En = "Shell Wall", Es = "Caparazón", Fr = "Carapace", HelpEn = "The party takes half damage for a while.", HelpEs = "El grupo sufre la mitad de daño un rato.",
                       HelpFr = "Moitié moins de dégâts, un moment.",
                       User = 2, Level = 1, Mp = 4, Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "Tremor", Es = "Temblor", Fr = "Secousse", HelpEn = "Hits every foe near the target.", HelpEs = "Sacude el suelo junto al objetivo.",
                       HelpFr = "Frappe tous les ennemis près de la cible.",
                       User = 2, Level = 1, Mp = 5, Power = 15, Aim = Aim.Circle, Anim = Anim.Quake },
            new Tech { En = "Kiln Breath", Es = "Horno Ígneo", Fr = "Four Ardent", HelpEn = "The heat of a kiln on one foe.", HelpEs = "El calor de un horno sobre un enemigo.",
                       HelpFr = "La chaleur d'un four sur un ennemi.",
                       User = 0, Level = 7, Mp = 7, Power = 40, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Lamplight", Es = "Luz de Candil", Fr = "Douce Lueur", HelpEn = "Heals the whole party.", HelpEs = "Cura a todo el grupo.",
                       HelpFr = "Soigne tout le groupe.",
                       User = 0, Level = 9, Mp = 9, Power = 34, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Bat Story", Es = "Murciélagos", Fr = "Histoires", HelpEn = "The one with the bats. Heals everybody.", HelpEs = "El de los murciélagos. Cura a todos.",
                       HelpFr = "Celle des chauves-souris. Soigne tous.",
                       User = 1, Level = 7, Mp = 7, Power = 22, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "First Up", Es = "Madrugón", Fr = "Lève-tôt", HelpEn = "Down from on high, before the birds.", HelpEs = "Cae desde lo alto, antes que los pájaros.",
                       HelpFr = "Tombe de très haut, avant les oiseaux.",
                       User = 1, Level = 9, Mp = 7, Power = 38, Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Overwind", Es = "Gran Cuerda", Fr = "Ressort Tendu", HelpEn = "One crushing spring-loaded punch.", HelpEs = "Un puñetazo de resorte demoledor.",
                       HelpFr = "Un coup de poing à ressort, écrasant.",
                       User = 2, Level = 8, Mp = 8, Power = 38, Aim = Aim.Foe, Anim = Anim.Leap },
            // from chapter three
            new Tech { En = "Daybreak", Es = "Alborada", Fr = "Point du Jour", HelpEn = "Morning, all at once, on every foe.", HelpEs = "La mañana, de golpe, sobre todos.",
                       HelpFr = "Le matin, d'un coup, sur tous.",
                       User = 0, Level = 12, Mp = 12, Power = 40, Magic = true, El = Element.Light, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Whole Loaf", Es = "Pan Entero", Fr = "Pain Entier", HelpEn = "Heals one friend, a great deal.", HelpEs = "Cura muchísimo a un amigo.",
                       HelpFr = "Soigne énormément un ami.",
                       User = 1, Level = 11, Mp = 8, Power = 80, Magic = true, Aim = Aim.Ally, Anim = Anim.Heal },
            new Tech { En = "Rockfall", Es = "Derrumbe", Fr = "Éboulement", HelpEn = "The roof comes down round the target.", HelpEs = "El techo cae alrededor del objetivo.",
                       HelpFr = "Le plafond tombe autour de la cible.",
                       User = 2, Level = 12, Mp = 9, Power = 34, Aim = Aim.Circle, Anim = Anim.Quake },
            // two together: the one who swings, and the one who lights it
            new Tech { En = "Lamplighter", Es = "Farolero", Fr = "Allumeur", HelpEn = "YUNUS + SAMIRA: his pole, her flame.", HelpEs = "YUNUS + SAMIRA: su palo, la llama de ella.",
                       HelpFr = "YUNUS + SAMIRA : sa perche, sa flamme.",
                       User = 1, Partner = 0, Level = 2, Mp = 4, Power = 24, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Piggyback", Es = "A Cuestas", Fr = "Boulet Tik", HelpEn = "YUNUS + TIK: Tik flies along a line.", HelpEs = "YUNUS + TIK: Tik vuela en línea recta.",
                       HelpFr = "YUNUS + TIK : Tik file en ligne droite.",
                       User = 1, Partner = 2, Level = 7, Mp = 5, Power = 34, Aim = Aim.Line, Anim = Anim.Toss },
            new Tech { En = "Open Kiln", Es = "Horno Abierto", Fr = "Four Ouvert", HelpEn = "SAMIRA + TIK: steam and sparks for all.", HelpEs = "SAMIRA + TIK: vapor y chispas para todos.",
                       HelpFr = "SAMIRA + TIK : vapeur et feu pour tous.",
                       User = 0, Partner = 2, Level = 8, Mp = 7, Power = 32, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
        };

        static Hero[] Cast() => new Hero[] {
            new Hero(0, "Samira", 54, 24, 10, 12, 6, 10, 92, 30, 14, 24, 11),
            new Hero(1, "Yunus", 60, 14, 11, 8, 6, 12, 100, 18, 21, 15, 12),
            new Hero(2, "Tik", 80, 10, 13, 5, 10, 7, 140, 11, 24, 9, 19),
        };

        /// Every chest is one of a map's things (Area.Number * PerMap + n).
        public static bool IsChest(int n) => done[n - Drawn];
        public static void SetChest(int n) { done[n - Drawn] = true; }

        // ---- how the saved games are laid out
        const int Version = 0x4C02, OldVersion = 0x4C01;     // 0x4C02: RestSpot
        const int SaveRoom = 2048;              // more words than a save has
        public const int Maps = 32, Dungeons = 4, FlagCount = 128;

        static Layout LayoutOf(int v) => new Layout {
            Items = Items.Count, Heroes = 3, Places = true, Keys = 4, Maps = Maps, Atlas = true, Floors = true, Order = true,
            Spot = v >= Version, Flags = FlagCount, French = true
        };

        /// A hero was read from a save.
        static void Read(Hero h) { }

        /// A save was read: what an older one does not say. Nothing yet.
        static void CatchUp(int version) { }
    }
}
