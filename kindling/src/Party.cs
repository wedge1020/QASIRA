// Party.cs -- the heroes, their techs, items, gear, and the save file.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public enum Element { None, Fire, Ice, Spark, Light }
    public enum Aim { Foe, Circle, Line, AllFoes, Ally, Party, Self }
    public enum Anim { Slash, Leap, Spin, Fire, Ice, Spark, Heal, Shield, Quake, Ember, Toss, Steam }

    public class Tech
    {
        public string En, Es, Fr, HelpEn, HelpEs, HelpFr;   // its name and what it does
        public string Name => Tr(En, Es, Fr);
        public string Help => Tr(HelpEn, HelpEs, HelpFr);
        public int Mp, Power, Level;
        public Element El;
        public Aim Aim;
        public Anim Anim;
        public bool Magic;                      // Mag against half the target's Def; else Str
        public int User, Partner = -1;          // heroes; a dual tech needs both
    }

    public class Hero
    {
        public string Name;
        public int Id;
        public int Level = 1, Xp;
        public int Hp, MaxHp, Mp, MaxMp, Str, Mag, Def, Spd;
        public int Weapon, Armor;               // tiers: Gear names them
        public bool Joined;

        // growth a level, in tenths
        readonly int gHp, gMp, gStr, gMag, gDef;

        public Hero(int id, string name, int hp, int mp, int str, int mag, int def, int spd,
                    int gHp, int gMp, int gStr, int gMag, int gDef)
        {
            Id = id; Name = name;
            Hp = MaxHp = hp; Mp = MaxMp = mp; Str = str; Mag = mag; Def = def; Spd = spd;
            this.gHp = gHp; this.gMp = gMp; this.gStr = gStr; this.gMag = gMag; this.gDef = gDef;
        }

        public static int XpFor(int level) =>
            14 * level * level + 6 * level + (level > 6 ? 22 * (level - 6) * (level - 6) * (level - 6) : 0);
        public bool Alive => Hp > 0;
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

        /// Adds experience; the number of levels gained.
        public int Gain(int xp)
        {
            int ups = 0;
            Xp += xp;
            while (Level < 30 && Xp >= XpFor(Level)) {
                Level++;
                ups++;
                int L = Level, hp = MaxHp, mp = MaxMp;
                MaxHp += gHp / 10 + (L * gHp % 10 < gHp % 10 ? 1 : 0);
                MaxMp += gMp / 10 + (L * gMp % 10 < gMp % 10 ? 1 : 0);
                Str += (L * gStr) / 10 - ((L - 1) * gStr) / 10;
                Mag += (L * gMag) / 10 - ((L - 1) * gMag) / 10;
                Def += (L * gDef) / 10 - ((L - 1) * gDef) / 10;
                if (L % 3 == 0) Spd++;
                // Easy: a new level heals. Normal and Hard: the damage and the spent MP stay, and only
                // what the level adds comes on top
                if (Party.Mode == Difficulty.Easy) { Hp = MaxHp; Mp = MaxMp; }
                else { Hp += MaxHp - hp; Mp += MaxMp - mp; }
            }
            return ups;
        }

        public void Heal(int hp, int mp)
        {
            Hp = Math.Min(MaxHp, Hp + hp);
            Mp = Math.Min(MaxMp, Mp + mp);
        }
    }

    public enum Item { Potion, Honey, Leaf, Ash, Flask, Soup, Bell }
    public enum Difficulty { Easy, Normal, Hard }

    public static class Items
    {
        public const int Count = 7;
        static readonly string[,] names = {
            { "Dew Vial", "Royal Honey", "Moon Leaf", "Phoenix Ash", "Fire Flask", "Lentil Soup", "Homeward Bell" },
            { "Rocío", "Jalea Real", "Hoja Lunar", "Ceniza Fénix", "Frasco Ígneo", "Sopa Lentejas", "Campanilla" },
            { "Rosée", "Miel Royal", "Feuille Lunaire", "Cendre Phénix", "Fiole de Feu", "Soupe Lentilles", "Clochette" },
        };
        static readonly string[,] help = {
            { "Restores 60 HP to one friend.", "Restores 200 HP to one friend.", "Restores 25 MP to one friend.",
              "A fallen friend gets up with half their HP: in battle, or from the bag.",
              "Throw it in battle: fire for every foe.", "Restores 120 HP to the whole party. Samira's one recipe.",
              "Ring it to be back where you last rested. In battle: run away." },
            { "Un amigo recupera 60 PV.", "Un amigo recupera 200 PV.", "Un amigo recupera 25 PM.",
              "Un amigo caído se levanta con la mitad de sus PV: en combate o desde la bolsa.",
              "Lánzalo en combate: fuego para todos los enemigos.", "Todo el grupo recupera 120 PV. La única receta de Samira.",
              "Tócala para volver a donde descansaste por última vez. En combate: huir." },
            { "Rend 60 PV à un ami.", "Rend 200 PV à un ami.", "Rend 25 PM à un ami.",
              "Un ami tombé se relève avec la moitié de ses PV : au combat, ou depuis le sac.",
              "À lancer au combat : du feu pour tous les ennemis.", "Rend 120 PV à tout le groupe. La seule recette de Samira.",
              "Sonnez-la pour revenir où vous avez dormi en dernier. Au combat : fuir." },
        };
        public static string Name(int i) => names[Now, i];
        public static string Help(int i) => help[Now, i];
        public static readonly int[] Price = { 10, 40, 35, 50, 45, 70, 25 };
        public static readonly int[] Icon = { 4, 4, 5, 7, 8, 9, 10 };     // 8 and up: in actors2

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
        public static string Weapon(Hero h, int tier) => weapons[h.Id + Now * Heroes, tier];
        public static string WeaponWord(Hero h, int tier) => weaponWords[h.Id + Now * Heroes, tier];
        public static string Armor(Hero h, int tier) => armors[h.Id + Now * Heroes, tier];
        public const int BestTier = 3;
        public static readonly int[] GearPrice = { 0, 70, 220, 480 };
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

    public class SaveException : Exception
    {
        public SaveException(string message) : base(message) { }
    }

    public static class Party
    {
        public static Hero[] All;
        public static List<Hero> Members = new List<Hero>();
        /// Where the party last slept or sat by a lantern: where it wakes after a defeat (an area).
        public static string Rested = "workshop";
        public static int RestSpot = -1;        // the tile there (Checkpoint.cs)
        /// The party rested here: this is where a defeat, the bell and Continue take it. No spot: wherever one stands in that room.
        public static void Rest(string area, int spot) { Rested = area; RestSpot = spot; }
        public static int Gold;
        public static int[] Bag;
        public static Difficulty Mode;
        public static string ModeName => ModeNames(Mode);
        public static string ModeNames(Difficulty l) => l == Difficulty.Easy ? Tr("Easy", "Fácil", "Facile") : l == Difficulty.Normal ? Tr("Normal", "Normal", "Normal") : Tr("Hard", "Difícil", "Difficile");
        // what the difficulty changes: the foes' strength and hit points, and what a defeat costs
        // (a boss is strong enough already: for it they change less)
        public static float FoeForce(bool boss) => Mode == Difficulty.Easy ? 1 : Mode == Difficulty.Normal ? (boss ? 1.12f : 1.3f) : boss ? 1.27f : 1.6f;
        public static float FoeHealth(bool boss) => Mode == Difficulty.Easy ? 1 : Mode == Difficulty.Normal ? (boss ? 1.1f : 1.25f) : boss ? 1.2f : 1.5f;
        public static int DefeatCost => Mode == Difficulty.Easy ? 4 : Mode == Difficulty.Normal ? 3 : 2;

        // doors opened, rocks broken, chests emptied on the maps that are drawn (World.cs): PerMap a map
        public const int PerMap = 32, Maps = 32;
        static bool[] done;
        public static bool IsDone(int id) => done[id];
        public static void SetDone(int id) { done[id] = true; }
        public static int[] Keys;               // small keys, by dungeon
        static bool[] flags;
        public static string AreaName;          // where the game was saved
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

        public static void NewGame()
        {
            All = new Hero[] {
                new Hero(0, "Samira", 54, 24, 10, 12, 6, 10, 92, 30, 14, 24, 11),
                new Hero(1, "Yunus", 60, 14, 11, 8, 6, 12, 100, 18, 21, 15, 12),
                new Hero(2, "Tik", 80, 10, 13, 5, 10, 7, 140, 11, 24, 9, 19),
            };
            Members.Clear();
            flags = new bool[FlagCount];
            done = new bool[PerMap * Maps];
            Keys = new int[4];
            Bag = new int[Items.Count];
            Bag[0] = 5;
            Bag[2] = 1;
            Gold = 40;
            AreaName = "workshop"; Rest("workshop", -1);
            Floors.Clear();
            Game.PlayFrames = 0;
            Slots.Now = -1;
            Join(0);
        }

        /// The two flags that say the language, not the story.
        public static bool IsLanguage(int flag) => flag == (int)Flag.Spanish || flag == (int)Flag.French;

        public const int FlagCount = 128;

        /// Someone stays behind: they keep their level and gear, and can join again.
        public static void Leave(int id)
        {
            Hero h = All[id];
            if (!h.Joined) return;
            h.Joined = false;
            Members.Remove(h);
        }

        public static void Join(int id)
        {
            Hero h = All[id];
            if (h.Joined) return;
            h.Joined = true;
            // a newcomer keeps up with the others
            while (id != 0 && h.Level < All[0].Level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
            Members.Add(h);
        }

        public static bool Is(Flag f) => flags[(int)f];
        public static void Set(Flag f) { flags[(int)f] = true; }
#if DEBUGSTART
        public static void Unset(Flag f) { flags[(int)f] = false; }
        public static void Undo(int id) { done[id] = false; }
#endif
        /// Every chest is one of a map's things (Area.Number * PerMap + n).
        public const int Drawn = 1000;
        public static bool IsChest(int n) => done[n - Drawn];
        public static void SetChest(int n) { done[n - Drawn] = true; }

        /// After a battle won. Easy: whoever fell gets up with a third of their HP. Normal and Hard: they
        /// stay down until Phoenix Ash or a rest, but Samira, who walks in front, gets up with 1.
        public static void GetUp()
        {
            foreach (Hero h in Members)
                if (h.Hp <= 0) h.Hp = Mode == Difficulty.Easy ? h.MaxHp / 3 : h.Id == 0 ? 1 : 0;
        }

        public static void RestAll()
        {
            foreach (Hero h in Members) { h.Hp = h.MaxHp; h.Mp = h.MaxMp; }
        }

        /// A tech the hero knows now (level, and for a dual tech a partner who is here and
        /// far enough too).
        public static bool Knows(Hero h, Tech t)
        {
            if (t.User != h.Id && t.Partner != h.Id) return false;
            if (All[t.User].Level < t.Level || !All[t.User].Joined) return false;
            return t.Partner < 0 || (All[t.Partner].Joined && All[t.Partner].Level >= t.Level);
        }

        public static List<Tech> Known(Hero h)
        {
            var l = new List<Tech>();
            foreach (Tech t in Techs)
                if (Knows(h, t)) l.Add(t);
            return l;
        }

        // ---- the save file: one int[], its first word a version and its last a checksum
        // (when the layout changes, change Version, and go on reading the older ones)
        const int Version = 0x4C02, OldVersion = 0x4C01;     // 0x4C02: RestSpot
        static bool KnownVersion(int v) => v >= OldVersion && v <= Version;

        static int Sum(int[] d, int n)
        {
            int s = 17;
            for (int i = 0; i < n; i++) {
                s = s * 31 + d[i];
                if ((i & 511) == 511) Game.Breathe();
            }
            return s;
        }

        /// In one of the four slots, from 0 (Slots, SlotMenu).
        public static void Save(string area, int slot)
        {
            flags[(int)Flag.Spanish] = Es;
            flags[(int)Flag.French] = Fr;
            var d = new List<int>(2048);         // room for all of it: growing would copy it again and again
            d.Add(Version);
            d.Add(Area.IndexOf(area));
            d.Add(Gold);
            d.Add(0);                           // free
            d.Add(Game.PlayFrames);
            Game.Breathe();
            foreach (int n in Bag) d.Add(n);
            foreach (Hero h in All) {
                d.Add(h.Joined ? 1 : 0);
                d.Add(h.Level); d.Add(h.Xp); d.Add(h.Hp); d.Add(h.MaxHp); d.Add(h.Mp); d.Add(h.MaxMp);
                d.Add(h.Str); d.Add(h.Mag); d.Add(h.Def); d.Add(h.Spd); d.Add(h.Weapon); d.Add(h.Armor);
            }
            d.Add((int)Mode);
            d.Add(Area.IndexOf(Rested));
            foreach (int n in Keys) d.Add(n);
            Game.Breathe();
            for (int i = 0; i < done.Length; i += 32) {
                int bits = 0;
                for (int j = 0; j < 32; j++) if (done[i + j]) bits |= 1 << j;
                d.Add(bits);
            }
            Game.Breathe();
            Floors.Save(d);
            // who walks where: the order they joined in
            d.Add(Members.Count);
            foreach (Hero h in Members) d.Add(h.Id);
            d.Add(RestSpot);
            Game.Breathe();
            foreach (bool b in flags) d.Add(b ? 1 : 0);      // last: PeekLanguage counts from the end
            d.Add(0);                           // the checksum's place
            Game.Breathe();
            int[] all = d.ToArray();
            Game.Breathe();
            all[all.Length - 1] = Sum(all, all.Length - 1);
            Game.Breathe();
            if (!Slots.Write(slot, all)) throw new SaveException(Tr("The game was not saved.", "La partida no se ha guardado.", "La partie n'a pas été sauvegardée.") + "\n" + CardTrouble(MemoryCard.Error()));
            AreaName = area;
        }

        /// Why the card would not do it, and what the player can do about it.
        public static string CardTrouble(CardError why) =>
            why == CardError.NoCard ? Tr("There is no memory card in the console. In an emulator, make or load one in its menu.", "No hay tarjeta de memoria en la consola. En un emulador, crea o carga una en su menú.",
                                         "Il n'y a pas de carte mémoire dans la console. Dans un émulateur, créez-en ou chargez-en une depuis son menu.") :
            why == CardError.Foreign ? Tr("This memory card belongs to another game. Please use another one.", "Esta tarjeta de memoria es de otro juego. Usa otra, por favor.",
                                          "Cette carte mémoire appartient à un autre jeu. Utilisez-en une autre, s'il vous plaît.") :
            why == CardError.Full ? Tr("The memory card is full.", "La tarjeta de memoria está llena.", "La carte mémoire est pleine.") :
            why == CardError.NoMemory ? Tr("The console ran out of working memory. The card is fine. Please try again.", "La consola se ha quedado sin memoria de trabajo. La tarjeta está bien. Inténtalo otra vez.",
                                           "La console n'a plus de mémoire de travail. La carte n'a rien. Réessayez, s'il vous plaît.") :
            why == CardError.NotKept ? Tr("The memory card did not keep what was written to it. It may be missing, or read-only.", "La tarjeta de memoria no ha guardado lo escrito. Puede que falte o que sea de solo lectura.",
                                          "La carte mémoire n'a pas gardé ce qu'on y a écrit. Elle est peut-être absente, ou en lecture seule.") :
            (Fr ? $"Problème de carte mémoire, numéro {(int)why}." : Es ? $"Fallo de la tarjeta de memoria, número {(int)why}." : $"Memory card trouble, number {(int)why}.");

        /// Is this a saved game that this version can read?
        static bool Whole(int[] d) => d != null && d.Length > 40 && KnownVersion(d[0]) && Sum(d, d.Length - 1) == d[d.Length - 1];

        /// The language the game saved last was played in (the title starts in it); no save: as it is.
        public static void PeekLanguage()
        {
            int[] d = Slots.Any() ? Slots.Read(Slots.Last()) : null;
            if (Whole(d)) {
                int first = d.Length - 1 - FlagCount;       // the flags come last
                Now = d[first + (int)Flag.Spanish] != 0 ? 1 : d[first + (int)Flag.French] != 0 ? 2 : 0;
            }
        }

        /// What the page of the slots shows of a saved game (../engine/Slots.cs); no Area: it cannot be loaded.
        public static SlotInfo Info(int slot)
        {
            var s = new SlotInfo();
            int[] d = Slots.Read(slot);
            if (!Whole(d)) return s;
            // as Save writes them: the heroes come after five numbers and the bag, 13 numbers each, and then the difficulty
            int hero = 5 + Bag.Length, at = hero + 13 * All.Length;
            if (at >= d.Length || d[1] < 0 || d[1] >= Area.Names.Length) return s;
            s.Level = d[hero + 1];
            s.Frames = d[4];
            s.Mode = (Difficulty)d[at];
            s.Area = Area.Names[d[1]];
            return s;
        }

        /// Reads the save; throws SaveException when it is missing or damaged, with nothing changed
        /// that NewGame does not set again.
        public static void Load(int slot)
        {
            int[] d = Slots.Read(slot);
            if (d == null) throw new SaveException(MemoryCard.Error() == CardError.NoCard ? Tr("There is no memory card.", "No hay tarjeta de memoria.", "Il n'y a pas de carte mémoire.") :
                MemoryCard.Error() == CardError.Foreign ? Tr("This card is another game's.", "La tarjeta es de otro juego.", "Cette carte est celle d'un autre jeu.") :
                Tr("There is no saved game.", "No hay ninguna partida guardada.", "Il n'y a pas de partie sauvegardée."));
            if (!Whole(d))
                throw new SaveException(Tr("The saved game is damaged.",
                    "La partida guardada está dañada.",
                    "La sauvegarde est abîmée."));
            Game.Breathe();
            NewGame();
            Game.Breathe();
            int at = 1;
            try {
                AreaName = Area.Names[d[at++]];
                Gold = d[at++];
                at++;
                Game.PlayFrames = d[at++];
                for (int i = 0; i < Bag.Length; i++) Bag[i] = d[at++];
                Members.Clear();
                foreach (Hero h in All) {
                    h.Joined = d[at++] != 0;
                    h.Level = d[at++]; h.Xp = d[at++]; h.Hp = d[at++]; h.MaxHp = d[at++]; h.Mp = d[at++]; h.MaxMp = d[at++];
                    h.Str = d[at++]; h.Mag = d[at++]; h.Def = d[at++]; h.Spd = d[at++]; h.Weapon = d[at++]; h.Armor = d[at++];
                }
                Mode = (Difficulty)d[at++];
                Rested = Area.Names[d[at++]];
                for (int i = 0; i < Keys.Length; i++) Keys[i] = d[at++];
                for (int i = 0; i < PerMap * Maps; i += 32) {
                    int bits = d[at++];
                    for (int j = 0; j < 32; j++) done[i + j] = (bits >> j & 1) != 0;
                }
                at = Floors.Load(d, at);
                int n = d[at++];
                for (int i = 0; i < n; i++) Members.Add(All[d[at++]]);
                RestSpot = d[0] >= Version ? d[at++] : -1;
                Game.Breathe();
                for (int i = 0; i < FlagCount; i++) flags[i] = d[at++] != 0;
                Slots.Now = slot;
            } catch (IndexOutOfRangeException) {
                throw new SaveException(Tr("The saved game is from another version.",
                    "La partida guardada es de otra versión.",
                    "La sauvegarde vient d'une autre version."));
            }
        }
    }
}
