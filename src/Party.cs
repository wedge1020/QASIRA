// Party.cs -- the heroes, their classes and techs, items, gear, and the save file.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public enum Element { None, Fire, Ice, Spark, Light }
    public enum Aim { Foe, Circle, Line, AllFoes, Ally, Party, Self }
    public enum Role { Fighter, Magician, Saint }
    public enum Anim { Slash, Leap, Spin, Fire, Ice, Spark, Heal, Shield, Quake, Ember, Toss, Steam }

    public class Tech
    {
        public string En, Es, HelpEn, HelpEs;   // its name and what it does
        public string Name => Tr(En, Es);
        public string Help => Tr(HelpEn, HelpEs);
        public int Mp, Power, Level;
        public Element El;
        public Aim Aim;
        public Anim Anim;
        public bool Magic;                      // Mag against half the target's Def; else Str
        public int User, Partner = -1;          // heroes; a dual tech needs both
        public int Role = -1;                   // Rafi's techs of one class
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
        readonly int hp0, mp0, str0, mag0, def0, spd0;     // at level 1

        public Hero(int id, string name, int hp, int mp, int str, int mag, int def, int spd,
                    int gHp, int gMp, int gStr, int gMag, int gDef)
        {
            Id = id; Name = name;
            Hp = MaxHp = hp; Mp = MaxMp = mp; Str = str; Mag = mag; Def = def; Spd = spd;
            hp0 = hp; mp0 = mp; str0 = str; mag0 = mag; def0 = def; spd0 = spd;
            this.gHp = gHp; this.gMp = gMp; this.gStr = gStr; this.gMag = gMag; this.gDef = gDef;
        }

        public static int XpFor(int level) =>
            14 * level * level + 6 * level + (level > 6 ? 22 * (level - 6) * (level - 6) * (level - 6) : 0);
        public bool Alive => Hp > 0;
        /// Its People row (Actor.Row) and its portrait (Gfx.Portrait): Samira's are in Actors2Tex.
        public int Row => Id == 3 ? Actor.NewRows + 2 : Id;
        public int Portrait => Id == 3 ? 22 : Id;
        /// Rods for the magicians, sabres and fists for the others.
        public bool Mage => Id == 1 || Id == 3;

        /// Samira: blows mostly pass through her, and hers through them; her strength is in her magic.
        public bool Ghost => Id == 3;

        int RoleBonus(Role r, int stat) => Id == 0 && Party.Class == r ? stat / 4 + 2 : 0;
        public int WeaponAttack => Weapon * (Ghost ? 1 : 6);
        public int WeaponMagic => Weapon * (Ghost ? 5 : 4);
        public int Attack => Str + WeaponAttack + RoleBonus(Role.Fighter, Str);
        public int Magic => Mag + WeaponMagic + RoleBonus(Role.Magician, Mag) * 2;
        public int Defense => Def + Armor * 4 + RoleBonus(Role.Saint, Def);

        /// Against magic, which a ghost feels like anyone else.
        public int Ward => Ghost ? Defense / 2 : Defense;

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

        /// For a hero whose stats were changed after a save was made: those of the level, with the same share of HP and MP.
        public void Restat()
        {
            Hero h = new Hero(Id, Name, hp0, mp0, str0, mag0, def0, spd0, gHp, gMp, gStr, gMag, gDef);
            while (h.Level < Level) h.Gain(XpFor(h.Level) - h.Xp);
            Hp = Hp <= 0 ? 0 : Math.Max(1, Hp * h.MaxHp / Math.Max(1, MaxHp));
            Mp = Mp * h.MaxMp / Math.Max(1, MaxMp);
            MaxHp = h.MaxHp; MaxMp = h.MaxMp; Str = h.Str; Mag = h.Mag; Def = h.Def; Spd = h.Spd;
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
        };
        static readonly string[,] help = {
            { "Restores 60 HP to one friend.", "Restores 200 HP to one friend.", "Restores 25 MP to one friend.",
              "A fallen friend gets up with half their HP: in battle, or from the bag.",
              "Throw it in battle: fire for every foe.", "Restores 120 HP to the whole party. Tik recommends it.",
              "Ring it to be back where you last rested. In battle: run away." },
            { "Un amigo recupera 60 PV.", "Un amigo recupera 200 PV.", "Un amigo recupera 25 PM.",
              "Un amigo caído se levanta con la mitad de sus PV: en combate o desde la bolsa.",
              "Lánzalo en combate: fuego para todos los enemigos.", "Todo el grupo recupera 120 PV. Tik la recomienda.",
              "Tócala para volver a donde descansaste por última vez. En combate: huir." },
        };
        public static string Name(int i) => names[Es ? 1 : 0, i];
        public static string Help(int i) => help[Es ? 1 : 0, i];
        public static readonly int[] Price = { 10, 40, 35, 50, 45, 70, 25 };
        public static readonly int[] Icon = { 4, 4, 5, 7, 8, 9, 10 };     // 8 and up: in actors2

        // gear by hero and tier: a name and a word about it, in both languages
        static readonly string[,] weapons = {
            { "Worn Sabre", "Bronze Sabre", "Falcon Sabre", "Sunsteel Sabre", "Comet Sabre", "Dawnbringer", "Crescent" },
            { "Olive Rod", "Glass Rod", "Comet Rod", "Lampwright Rod", "Moonwater Rod", "Samira's Rod", "Keeper's Distaff" },
            { "Old Cog", "Brass Knuckle", "Ram Piston", "Titan Piston", "Orrery Fist", "Sun Hammer", "Loom Weight" },
            { "Wick Trimmer", "Brass Snuffer", "Lamplighter's Pole", "Glassblower's Pipe", "Kiln Rod", "Samira's Rod", "Silver Shuttle" },
            { "Sable Gastado", "Sable de Bronce", "Sable Halcón", "Sable Solar", "Sable Cometa", "Alba", "Creciente" },
            { "Vara de Olivo", "Vara de Vidrio", "Vara Cometa", "Vara Lamparera", "Vara de Agua", "Vara de Samira", "Rueca Guardiana" },
            { "Engranaje", "Puño de Latón", "Pistón Ariete", "Pistón Titán", "Puño Astral", "Martillo Solar", "Pesa de Telar" },
            { "Despabiladera", "Apagavelas", "Pértiga de Farolero", "Caña de Vidriero", "Vara del Horno", "Vara de Samira", "Lanzadera de Plata" },
        };
        static readonly string[,] weaponWords = {
            { "Your uncle's. It has seen better uncles.", "Heavy, honest, and properly sharp.", "Light as a wing, quick as a beak.", "Forged at noon. It never quite cooled.", "Idris swears it fell out of the sky.", "The night steps aside for it.", "Ground thin by nine hundred years of moon." },
            { "Cut from the tree behind the Lamp.", "Holds a spark the way a jar holds honey.", "Tipped with a piece of fallen star.", "It lit the Great Lamp, the first time.", "Cold to hold, kind to the hand.", "She made it for whoever came after.", "It spins light as other rods spin wool." },
            { "One tooth missing. Still turns.", "For knocking on doors. Or on jackals.", "Goes out fast. Comes back slowly.", "The lampwrights moved hills with these.", "Ticks very slightly ahead of time.", "Tik calls it Gerald.", "Kept the cloth straight. Keeps jackals flat." },
            { "Her first tool. She never lost it.", "Puts out a fire. Or a bandit.", "Long enough to reach any lamp.", "Breathes on a spark until it sings.", "Still warm from the lampwrights' kiln.", "Back in the hand that made it.", "She knows whose it was. She isn't saying." },
            { "Era de tu tío. Ha conocido mejores tíos.", "Pesado, honrado y bien afilado.", "Ligero como un ala, veloz como un pico.", "Forjado a mediodía. Aún no se ha enfriado.", "Idris jura que cayó del cielo.", "La noche se aparta a su paso.", "Afilado por novecientos años de luna." },
            { "Del árbol que crece tras la Lámpara.", "Guarda chispas como un tarro guarda miel.", "En la punta, un trozo de estrella caída.", "Encendió la Gran Lámpara la primera vez.", "Fría al tacto, amable con la mano.", "La hizo para quien viniera después.", "Hila luz como otras hilan lana." },
            { "Le falta un diente. Pero gira.", "Para llamar a puertas. O a chacales.", "Sale deprisa. Vuelve despacio.", "Los lampareros movían colinas con esto.", "Va siempre un poquito adelantado.", "Tik lo llama Gerardo.", "Enderezaba telas. Aplana chacales." },
            { "Su primera herramienta. Nunca la perdió.", "Apaga un fuego. O a un bandido.", "Llega a cualquier lámpara.", "Sopla una chispa hasta que canta.", "Aún tibia del horno de los lampareros.", "De vuelta en la mano que la hizo.", "Sabe de quién era. No lo dice." },
        };
        static readonly string[,] armors = {
            { "Tunic", "Quilted Vest", "Scale Vest", "Lion Mail", "Meteor Mail", "Sunscale Mail", "Moonthread Mail" },
            { "Robe", "Dusk Robe", "Star Robe", "Moonsilk Robe", "Heron Robe", "Keeper's Robe", "Moonthread Robe" },
            { "Dull Shell", "Waxed Shell", "Riveted Shell", "Mirror Shell", "Pearl Shell", "Lampwright Shell", "Quilted Shell" },
            { "Work Apron", "Soot Apron", "Glazier's Coat", "Kiln Coat", "Starlight Shawl", "Lampwright's Mantle", "Weaver's Veil" },
            { "Túnica", "Chaleco Acolchado", "Cota de Escamas", "Malla del León", "Malla Meteoro", "Malla Solar", "Malla Lunar" },
            { "Toga", "Toga del Ocaso", "Toga Estelar", "Toga de Luna", "Toga de Garza", "Toga Guardiana", "Toga Lunar" },
            { "Concha Mate", "Concha Encerada", "Concha Remachada", "Concha Espejo", "Concha Perla", "Concha Maestra", "Concha Guateada" },
            { "Delantal", "Delantal de Hollín", "Bata de Vidriero", "Bata del Horno", "Chal Estelar", "Manto Lamparero", "Velo de Tejedora" },
        };
        const int Heroes = 4;                   // the rows of each language in the tables above
        public static string Weapon(Hero h, int tier) => weapons[h.Id + (Es ? Heroes : 0), tier];
        public static string WeaponWord(Hero h, int tier) => weaponWords[h.Id + (Es ? Heroes : 0), tier];
        public static string Armor(Hero h, int tier) => armors[h.Id + (Es ? Heroes : 0), tier];
        public const int BestTier = 6, SamirasRod = 5;
        public static readonly int[] GearPrice = { 0, 70, 220, 480, 900, 1500, 1900 };
    }

    /// Things that have happened. The numbers are in the save file: add at the end.
    public enum Flag
    {
        MetElder, NoorJoined, KeyTaken, BanditBeaten, GateOpen, TikJoined, Lamps1, Lamps2, ShadeBeaten, LampLit, Ended,
        // what the party carries, the Tools page shows it in this order
        Ram, Keel, Lens, Whistle, CamelBell, SealStar, SealMoon, SealSun,
        // 19 to 31
        SawDoor, MetIdris, MetIbis, MetSamira, SealsSet, Swam, FigsAsked, FigsDone, BellGiven, SeenCanyon, SeenMarsh, SeenPalace, MetZahir,
        ZahirsEmber = 91, Figs = 92,
        Chest0 = 32,
        Spanish = 95,           // the language of this adventure
        // the second act: from 96 up, saves of version 0x5143 on
        LampFailed = 96, NoorStays, SamiraJoined, SeenWilds, MetBashir, ForgeLit, SeenMine, StarIron, Axe, AxeForged, WardenBeaten,
        // 107 on: 0x5144
        SamiraRests, SeenGraves, SeenHills, MineOpen, SeenWood, Heartwood, KindlingHome,
        // 114 on: 0x5145
        RootYielded,
        // the wick: the Salt, Qamar, the House of Looms
        SeenSalt, SeenQamar, MetZaynab, MetLayl, SeenLoom, MothHealed, VeilBeaten, Wick, WickHome
    }

    public class SaveException : Exception
    {
        public SaveException(string message) : base(message) { }
    }

    public static class Party
    {
        public static Hero[] All;
        public static List<Hero> Members = new List<Hero>();
        public static Role Class;
        static readonly string[,] classes = { { "Fighter", "Magician", "Saint" }, { "Luchador", "Mago", "Santo" } };
        public static string ClassName => classes[Es ? 1 : 0, (int)Class];
        /// Where the party last slept or sat by a lantern: where it wakes after a defeat (an area).
        public static string Rested = "inn";
        public static int Gold;
        public static int[] Bag;
        public static Difficulty Mode;
        public static string ModeName => ModeNames(Mode);
        public static string ModeNames(Difficulty l) => l == Difficulty.Easy ? Tr("Easy", "Fácil") : l == Difficulty.Normal ? Tr("Normal", "Normal") : Tr("Hard", "Difícil");
        // what the difficulty changes: the foes' strength and hit points, and what a defeat costs
        // (a boss is strong enough already: for it they change less)
        public static float FoeForce(bool boss) => Mode == Difficulty.Easy ? 1 : Mode == Difficulty.Normal ? (boss ? 1.12f : 1.3f) : boss ? 1.27f : 1.6f;
        public static float FoeHealth(bool boss) => Mode == Difficulty.Easy ? 1 : Mode == Difficulty.Normal ? (boss ? 1.1f : 1.25f) : boss ? 1.2f : 1.5f;
        public static int DefeatCost => Mode == Difficulty.Easy ? 4 : Mode == Difficulty.Normal ? 3 : 2;

        // doors opened, rocks broken, chests emptied on the maps that are drawn (World.cs): PerMap a map
        public const int PerMap = 32, Maps = 24;
        static bool[] done;
        public static bool IsDone(int id) => done[id];
        public static void SetDone(int id) { done[id] = true; }
        public static int[] Keys;               // small keys, by dungeon
        static bool[] flags;
        public static string AreaName;          // where the game was saved
        public static List<Tech> Techs = new List<Tech> {
            new Tech { En = "Sun Cutter", Es = "Filo Solar", HelpEn = "A wave of light along a line.", HelpEs = "Una onda de luz en línea recta.",
                       User = 0, Level = 1, Mp = 3, Power = 13,
                       El = Element.Light, Aim = Aim.Line, Anim = Anim.Slash },
            new Tech { En = "Whirlwind", Es = "Torbellino", HelpEn = "Cuts every foe near the target.", HelpEs = "Corta a todos cerca del objetivo.",
                       User = 0, Level = 3, Mp = 4, Power = 14,
                       Aim = Aim.Circle, Anim = Anim.Spin },
            new Tech { En = "Lion Leap", Es = "Salto León", HelpEn = "FIGHTER: one mighty falling blow.", HelpEs = "LUCHADOR: un gran golpe desde lo alto.",
                       User = 0, Role = 0, Level = 1, Mp = 5, Power = 26,
                       Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Star Rain", Es = "Astros", HelpEn = "MAGICIAN: sparks fall on every foe.", HelpEs = "MAGO: caen chispas sobre todos.",
                       User = 0, Role = 1, Level = 1, Mp = 7, Power = 15, Magic = true,
                       El = Element.Spark, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Blessing", Es = "Bendición", HelpEn = "SAINT: heals the whole party.", HelpEs = "SANTO: cura a todo el grupo.",
                       User = 0, Role = 2, Level = 1, Mp = 6, Power = 26, Magic = true,
                       Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Firefly", Es = "Luciérnaga", HelpEn = "Burns one foe.", HelpEs = "Quema a un enemigo.",
                       User = 1, Level = 1, Mp = 3, Power = 18, Magic = true,
                       El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Mend", Es = "Remedio", HelpEn = "Heals one friend.", HelpEs = "Cura a un amigo.",
                       User = 1, Level = 1, Mp = 3, Power = 30, Magic = true,
                       Aim = Aim.Ally, Anim = Anim.Heal },
            new Tech { En = "Frost Ring", Es = "Aro Helado", HelpEn = "Ice hits every foe near the target.", HelpEs = "Hielo alrededor del objetivo.",
                       User = 1, Level = 3, Mp = 6, Power = 17, Magic = true,
                       El = Element.Ice, Aim = Aim.Circle, Anim = Anim.Ice },
            new Tech { En = "Night Storm", Es = "Tormenta", HelpEn = "Lightning strikes every foe.", HelpEs = "Caen rayos sobre todos los enemigos.",
                       User = 1, Level = 5, Mp = 10, Power = 21, Magic = true,
                       El = Element.Spark, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Shell Wall", Es = "Caparazón", HelpEn = "The party takes half damage for a while.", HelpEs = "El grupo sufre la mitad de daño un rato.",
                       User = 2, Level = 1, Mp = 4,
                       Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "Tremor", Es = "Temblor", HelpEn = "Hits every foe near the target.", HelpEs = "Sacude el suelo junto al objetivo.",
                       User = 2, Level = 1, Mp = 5, Power = 15,
                       Aim = Aim.Circle, Anim = Anim.Quake },
            new Tech { En = "Overwind", Es = "Gran Cuerda", HelpEn = "One crushing spring-loaded punch.", HelpEs = "Un puñetazo de resorte demoledor.",
                       User = 2, Level = 5, Mp = 8, Power = 34,
                       Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Ember Blade", Es = "Filo Ígneo", HelpEn = "RAFI + NOOR: a sabre wrapped in flame.", HelpEs = "RAFI + NOOR: un sable envuelto en llamas.",
                       User = 0, Partner = 1, Level = 2, Mp = 5, Power = 38,
                       El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Comet Shell", Es = "Tik Cometa", HelpEn = "RAFI + TIK: Tik flies along a line.", HelpEs = "RAFI + TIK: Tik vuela en línea recta.",
                       User = 0, Partner = 2, Level = 3, Mp = 5, Power = 30,
                       Aim = Aim.Line, Anim = Anim.Toss },
            new Tech { En = "Steam Burst", Es = "Gran Vapor", HelpEn = "NOOR + TIK: scalds every foe.", HelpEs = "NOOR + TIK: escalda a todos.",
                       User = 1, Partner = 2, Level = 4, Mp = 7, Power = 29, Magic = true,
                       El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
            new Tech { En = "Dawn Arc", Es = "Arco del Alba", HelpEn = "A great wave of light along a line.", HelpEs = "Una gran onda de luz en línea recta.",
                       User = 0, Level = 8, Mp = 8, Power = 32, El = Element.Light, Aim = Aim.Line, Anim = Anim.Slash },
            new Tech { En = "Sirocco", Es = "Siroco", HelpEn = "A storm of cuts round the target.", HelpEs = "Un vendaval de tajos junto al objetivo.",
                       User = 0, Level = 11, Mp = 9, Power = 40, Aim = Aim.Circle, Anim = Anim.Spin },
            new Tech { En = "Lion King", Es = "Rey León", HelpEn = "FIGHTER: the mightiest falling blow.", HelpEs = "LUCHADOR: el mayor golpe desde lo alto.",
                       User = 0, Role = 0, Level = 9, Mp = 10, Power = 60, Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Star Fall", Es = "Gran Astro", HelpEn = "MAGICIAN: the sky falls on every foe.", HelpEs = "MAGO: el cielo cae sobre todos.",
                       User = 0, Role = 1, Level = 9, Mp = 13, Power = 38, Magic = true, El = Element.Spark, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Grace", Es = "Gracia", HelpEn = "SAINT: heals the whole party a lot.", HelpEs = "SANTO: cura mucho a todo el grupo.",
                       User = 0, Role = 2, Level = 9, Mp = 12, Power = 75, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Great Mend", Es = "Gran Remedio", HelpEn = "Heals the whole party.", HelpEs = "Cura a todo el grupo.",
                       User = 1, Level = 8, Mp = 9, Power = 45, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Phoenix", Es = "Fénix", HelpEn = "White fire for one foe.", HelpEs = "Fuego blanco para un enemigo.",
                       User = 1, Level = 10, Mp = 10, Power = 58, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "White Night", Es = "Noche Blanca", HelpEn = "Ice rises under every foe.", HelpEs = "Brota hielo bajo todos los enemigos.",
                       User = 1, Level = 12, Mp = 15, Power = 46, Magic = true, El = Element.Ice, Aim = Aim.AllFoes, Anim = Anim.Ice },
            new Tech { En = "Landslide", Es = "Derrumbe", HelpEn = "The ground shakes under every foe.", HelpEs = "El suelo tiembla bajo todos.",
                       User = 2, Level = 9, Mp = 8, Power = 34, Aim = Aim.AllFoes, Anim = Anim.Quake },
            new Tech { En = "Dawn Blade", Es = "Filo Alba", HelpEn = "RAFI + NOOR: the sabre burns white.", HelpEs = "RAFI + NOOR: el sable arde en blanco.",
                       User = 0, Partner = 1, Level = 9, Mp = 10, Power = 80, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Meteor Tik", Es = "Tik Meteoro", HelpEn = "RAFI + TIK: Tik flies much harder.", HelpEs = "RAFI + TIK: Tik vuela con más ganas.",
                       User = 0, Partner = 2, Level = 10, Mp = 9, Power = 66, Aim = Aim.Line, Anim = Anim.Toss },
            new Tech { En = "Geyser", Es = "Géiser", HelpEn = "NOOR + TIK: boils every foe.", HelpEs = "NOOR + TIK: hierve a todos.",
                       User = 1, Partner = 2, Level = 11, Mp = 12, Power = 62, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
            // from Qamar on
            new Tech { En = "Moon Leap", Es = "Salto Luna", HelpEn = "FIGHTER: down from the moon itself.", HelpEs = "LUCHADOR: cae desde la mismísima luna.",
                       User = 0, Role = 0, Level = 19, Mp = 16, Power = 120, Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Spun Light", Es = "Luz Hilada", HelpEn = "MAGICIAN: a thread of light sews up one foe.", HelpEs = "MAGO: un hilo de luz cose a un enemigo.",
                       User = 0, Role = 1, Level = 19, Mp = 14, Power = 118, Magic = true, El = Element.Light, Aim = Aim.Foe, Anim = Anim.Spark },
            new Tech { En = "Sanctuary", Es = "Santuario", HelpEn = "SAINT: half damage for all, for a while.", HelpEs = "SANTO: mitad de daño para todos un rato.",
                       User = 0, Role = 2, Level = 19, Mp = 8, Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "Clockwork", Es = "Relojería", HelpEn = "Every spring he has, on one foe.", HelpEs = "Todos sus resortes contra un enemigo.",
                       User = 2, Level = 19, Mp = 13, Power = 110, Aim = Aim.Foe, Anim = Anim.Leap },
            // Samira, the lampwright (the second act): she comes at about level 15, so most of these she knows at once
            new Tech { En = "Wick Flame", Es = "Pabilo", HelpEn = "Burns one foe.", HelpEs = "Quema a un enemigo.",
                       User = 3, Level = 1, Mp = 3, Power = 20, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Kindle", Es = "Avivar", HelpEn = "Heals one friend.", HelpEs = "Cura a un amigo.",
                       User = 3, Level = 1, Mp = 3, Power = 32, Magic = true, Aim = Aim.Ally, Anim = Anim.Heal },
            new Tech { En = "Glass Rain", Es = "Lluvia de Vidrio", HelpEn = "Shards of light round the target.", HelpEs = "Esquirlas de luz junto al objetivo.",
                       User = 3, Level = 4, Mp = 6, Power = 18, Magic = true, El = Element.Light, Aim = Aim.Circle, Anim = Anim.Spark },
            new Tech { En = "Lamplight", Es = "Luz de Candil", HelpEn = "Heals the whole party.", HelpEs = "Cura a todo el grupo.",
                       User = 3, Level = 8, Mp = 9, Power = 46, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Kiln Breath", Es = "Aliento del Horno", HelpEn = "The heat of a kiln on one foe.", HelpEs = "El calor de un horno sobre un enemigo.",
                       User = 3, Level = 10, Mp = 10, Power = 57, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Glazed Ward", Es = "Vidriado", HelpEn = "The party takes half damage for a while.", HelpEs = "El grupo sufre la mitad de daño un rato.",
                       User = 3, Level = 13, Mp = 5, Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "First Light", Es = "Primera Luz", HelpEn = "The light of the first Lamp on every foe.", HelpEs = "La luz de la primera Lámpara sobre todos.",
                       User = 3, Level = 17, Mp = 15, Power = 50, Magic = true, El = Element.Light, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "White Kiln", Es = "Horno Blanco", HelpEn = "The hottest fire there is, on every foe.", HelpEs = "El fuego más vivo que hay, sobre todos.",
                       User = 3, Level = 20, Mp = 20, Power = 78, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Fire },
            new Tech { En = "Lantern Blade", Es = "Filo Farol", HelpEn = "RAFI + SAMIRA: the sabre carries a lamp's fire.", HelpEs = "RAFI + SAMIRA: el sable lleva el fuego de una lámpara.",
                       User = 0, Partner = 3, Level = 15, Mp = 10, Power = 78, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Kiln Burst", Es = "Horno Abierto", HelpEn = "SAMIRA + TIK: her old kiln, opened on every foe.", HelpEs = "SAMIRA + TIK: su viejo horno, abierto sobre todos.",
                       User = 3, Partner = 2, Level = 16, Mp = 12, Power = 60, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
        };

        public static void NewGame()
        {
            All = new Hero[] {
                new Hero(0, "Rafi", 62, 12, 11, 7, 6, 10, 112, 16, 22, 14, 13),
                new Hero(1, "Noor", 44, 24, 6, 13, 4, 11, 82, 30, 9, 27, 9),
                new Hero(2, "Tik", 80, 10, 13, 5, 10, 7, 140, 11, 24, 9, 19),
                new Hero(3, "Samira", 44, 40, 3, 15, 16, 12, 74, 46, 4, 31, 24),   // she joins in the second act
            };
            Members.Clear();
            flags = new bool[FlagCount];
            done = new bool[PerMap * Maps];
            Keys = new int[4];
            Bag = new int[Items.Count];
            Bag[0] = 5;
            Bag[2] = 1;
            Gold = 40;
            Class = Role.Fighter;
            AreaName = "town";
            Rested = "inn";
            Atlas.Clear();
            Floors.Clear();
            Game.PlayFrames = 0;
            Join(0);
        }

        /// The flags kept: Spanish (95) is not the last any more, since the second act's start at 96.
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
        /// Chests from Drawn up are the ones of the drawn maps.
        public const int Drawn = 1000;
        public static bool IsChest(int n) => n >= Drawn ? done[n - Drawn] : flags[(int)Flag.Chest0 + n];
        public static void SetChest(int n) { if (n >= Drawn) done[n - Drawn] = true; else flags[(int)Flag.Chest0 + n] = true; }
        public static int Seals => (Is(Flag.SealStar) ? 1 : 0) + (Is(Flag.SealMoon) ? 1 : 0) + (Is(Flag.SealSun) ? 1 : 0);

        /// After a battle won. Easy: whoever fell gets up with a third of their HP. Normal and Hard: they
        /// stay down until Phoenix Ash or a rest, but Rafi, who walks in front, gets up with 1.
        public static void GetUp()
        {
            foreach (Hero h in Members)
                if (h.Hp <= 0) h.Hp = Mode == Difficulty.Easy ? h.MaxHp / 3 : h.Id == 0 ? 1 : 0;
        }

        public static void RestAll()
        {
            foreach (Hero h in Members) { h.Hp = h.MaxHp; h.Mp = h.MaxMp; }
        }

        /// A tech the hero knows now (level, class, and for a dual tech a partner who is here and
        /// far enough too).
        public static bool Knows(Hero h, Tech t)
        {
            if (t.User != h.Id && t.Partner != h.Id) return false;
            if (t.Role >= 0 && t.Role != (int)Class) return false;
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
        // 0x5145: what was seen of the labyrinths (Floors). 0x5144: 24 maps, and what the map page shows (Atlas). 0x5143: four heroes, 128 flags, 16 maps. 0x5142: three
        // heroes, 96 flags, 12 maps. 0x5141: as 0x5142, but four items, and no regions past the cistern
        const int Version = 0x5145, Version4 = 0x5144, Version3 = 0x5143, Version2 = 0x5142, OldVersion = 0x5141;
        static bool KnownVersion(int v) => v >= OldVersion && v <= Version;
        const string File = "game";

        static int Sum(int[] d, int n)
        {
            int s = 17;
            for (int i = 0; i < n; i++) s = s * 31 + d[i];
            return s;
        }

        public static void Save(string area)
        {
            flags[(int)Flag.Spanish] = Es;
            var d = new List<int>(200);
            d.Add(Version);
            d.Add(Area.IndexOf(area));
            d.Add(Gold);
            d.Add((int)Class);
            d.Add(Game.PlayFrames);
            foreach (int n in Bag) d.Add(n);
            foreach (Hero h in All) {
                d.Add(h.Joined ? 1 : 0);
                d.Add(h.Level); d.Add(h.Xp); d.Add(h.Hp); d.Add(h.MaxHp); d.Add(h.Mp); d.Add(h.MaxMp);
                d.Add(h.Str); d.Add(h.Mag); d.Add(h.Def); d.Add(h.Spd); d.Add(h.Weapon); d.Add(h.Armor);
            }
            d.Add((int)Mode);
            d.Add(Area.IndexOf(Rested));
            foreach (int n in Keys) d.Add(n);
            for (int i = 0; i < done.Length; i += 32) {
                int bits = 0;
                for (int j = 0; j < 32; j++) if (done[i + j]) bits |= 1 << j;
                d.Add(bits);
            }
            Atlas.Save(d);
            Floors.Save(d);
            // who walks where: the order they joined in (0x5143)
            d.Add(Members.Count);
            foreach (Hero h in Members) d.Add(h.Id);
            foreach (bool b in flags) d.Add(b ? 1 : 0);      // last: PeekLanguage counts from the end
            int[] raw = d.ToArray();
            int[] all = new int[raw.Length + 1];
            Array.Copy(raw, all, raw.Length);
            all[raw.Length] = Sum(raw, raw.Length);
            if (!MemoryCard.Save(File, all)) throw new SaveException(Tr("The game was not saved.", "La partida no se ha guardado.") + "\n" + CardTrouble(MemoryCard.Error()));
            AreaName = area;
        }

        /// Why the card would not do it, and what the player can do about it.
        public static string CardTrouble(CardError why) =>
            why == CardError.NoCard ? Tr("There is no memory card in the console. In an emulator, make or load one in its menu.", "No hay tarjeta de memoria en la consola. En un emulador, crea o carga una en su menú.") :
            why == CardError.Foreign ? Tr("This memory card belongs to another game. Please use another one.", "Esta tarjeta de memoria es de otro juego. Usa otra, por favor.") :
            why == CardError.Full ? Tr("The memory card is full.", "La tarjeta de memoria está llena.") :
            why == CardError.NoMemory ? Tr("The console ran out of working memory. The card is fine. Please try again.", "La consola se ha quedado sin memoria de trabajo. La tarjeta está bien. Inténtalo otra vez.") :
            why == CardError.NotKept ? Tr("The memory card did not keep what was written to it. It may be missing, or read-only.", "La tarjeta de memoria no ha guardado lo escrito. Puede que falte o que sea de solo lectura.") :
            (Es ? $"Fallo de la tarjeta de memoria, número {(int)why}." : $"Memory card trouble, number {(int)why}.");

        public static bool HasSave() => MemoryCard.State() == CardState.Ready && MemoryCard.Exists(File);

        /// The language the saved game was played in (the title starts in it); no save: as it is.
        public static void PeekLanguage()
        {
            int[] d = HasSave() ? MemoryCard.Load(File) : null;
            if (d != null && d.Length > 40 && KnownVersion(d[0]) && Sum(d, d.Length - 1) == d[d.Length - 1])
                Es = d[d.Length - 1 - (d[0] >= Version3 ? FlagCount : 96) + (int)Flag.Spanish] != 0;   // the flags come last
        }

        /// Reads the save; throws SaveException when it is missing or damaged, with nothing changed
        /// that NewGame does not set again.
        public static void Load()
        {
            int[] d = MemoryCard.Load(File);
            if (d == null) throw new SaveException(MemoryCard.Error() == CardError.NoCard ? Tr("There is no memory card.", "No hay tarjeta de memoria.") :
                MemoryCard.Error() == CardError.Foreign ? Tr("This card is another game's.", "La tarjeta es de otro juego.") :
                Tr("There is no saved game.", "No hay ninguna partida guardada."));
            if (d.Length < 8 || !KnownVersion(d[0]) || Sum(d, d.Length - 1) != d[d.Length - 1])
                throw new SaveException(Tr("The saved game is damaged.",
                    "La partida guardada está dañada."));
            NewGame();
            int at = 1;
            try {
                AreaName = Rested = Area.Names[d[at++]];
                Gold = d[at++];
                Class = (Role)d[at++];
                Game.PlayFrames = d[at++];
                for (int i = 0; i < (d[0] == OldVersion ? 4 : Bag.Length); i++) Bag[i] = d[at++];
                Members.Clear();
                var order = new List<Hero>();
                foreach (Hero h in All) {
                    if (h.Id == 3 && d[0] < Version3) break;       // Samira came with 0x5143
                    h.Joined = d[at++] != 0;
                    h.Level = d[at++]; h.Xp = d[at++]; h.Hp = d[at++]; h.MaxHp = d[at++]; h.Mp = d[at++]; h.MaxMp = d[at++];
                    h.Str = d[at++]; h.Mag = d[at++]; h.Def = d[at++]; h.Spd = d[at++]; h.Weapon = d[at++]; h.Armor = d[at++];
                    if (h.Joined) order.Add(h);
                    if (h.Id == 3) h.Restat();
                }
                if (d[0] != OldVersion) {
                    Mode = (Difficulty)d[at++];
                    Rested = Area.Names[d[at++]];
                    for (int i = 0; i < Keys.Length; i++) Keys[i] = d[at++];
                    for (int i = 0; i < PerMap * (d[0] >= Version4 ? Maps : d[0] == Version3 ? 16 : 12); i += 32) {
                        int bits = d[at++];
                        for (int j = 0; j < 32; j++) done[i + j] = (bits >> j & 1) != 0;
                    }
                } else Mode = Difficulty.Easy;
                if (d[0] >= Version4) at = Atlas.Load(d, at);
                if (d[0] >= Version) at = Floors.Load(d, at);
                if (d[0] >= Version3) {
                    int n = d[at++];
                    for (int i = 0; i < n; i++) Members.Add(All[d[at++]]);
                } else foreach (Hero h in order) Members.Add(h);
                for (int i = 0; i < (d[0] >= Version3 ? FlagCount : 96); i++) flags[i] = d[at++] != 0;
                if (d[0] < Version) Floors.FromStory();
                if (d[0] < Version4) {
                    Atlas.FromStory();
                    // the wilds and the mine were laid out again after 0x5143: what was opened there is shut again
                    for (int i = PerMap * 10; i < PerMap * 13; i++) done[i] = false;
                    Keys[3] = 0;
                    if (Is(Flag.SamiraJoined)) Set(Flag.SamiraRests);
                    if (Is(Flag.SeenMine)) Set(Flag.MineOpen);
                }
            } catch (IndexOutOfRangeException) {
                throw new SaveException(Tr("The saved game is from another version.",
                    "La partida guardada es de otra versión."));
            }
        }
    }
}
