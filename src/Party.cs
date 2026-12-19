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

        public Hero(int id, string name, int hp, int mp, int str, int mag, int def, int spd,
                    int gHp, int gMp, int gStr, int gMag, int gDef)
        {
            Id = id; Name = name;
            Hp = MaxHp = hp; Mp = MaxMp = mp; Str = str; Mag = mag; Def = def; Spd = spd;
            this.gHp = gHp; this.gMp = gMp; this.gStr = gStr; this.gMag = gMag; this.gDef = gDef;
        }

        public static int XpFor(int level) => 14 * level * level + 6 * level;
        public bool Alive => Hp > 0;

        int RoleBonus(Role r, int stat) => Id == 0 && Party.Class == r ? stat / 4 + 2 : 0;
        public int Attack => Str + Weapon * 6 + RoleBonus(Role.Fighter, Str);
        public int Magic => Mag + Weapon * 4 + RoleBonus(Role.Magician, Mag) * 2;
        public int Defense => Def + Armor * 4 + RoleBonus(Role.Saint, Def);

        /// Adds experience; the number of levels gained.
        public int Gain(int xp)
        {
            int ups = 0;
            Xp += xp;
            while (Level < 30 && Xp >= XpFor(Level)) {
                Level++;
                ups++;
                int L = Level;
                MaxHp += gHp / 10 + (L * gHp % 10 < gHp % 10 ? 1 : 0);
                MaxMp += gMp / 10 + (L * gMp % 10 < gMp % 10 ? 1 : 0);
                Str += (L * gStr) / 10 - ((L - 1) * gStr) / 10;
                Mag += (L * gMag) / 10 - ((L - 1) * gMag) / 10;
                Def += (L * gDef) / 10 - ((L - 1) * gDef) / 10;
                if (L % 3 == 0) Spd++;
                Hp = MaxHp;
                Mp = MaxMp;
            }
            return ups;
        }

        public void Heal(int hp, int mp)
        {
            Hp = Math.Min(MaxHp, Hp + hp);
            Mp = Math.Min(MaxMp, Mp + mp);
        }
    }

    public enum Item { Potion, Honey, Leaf, Ash }

    public static class Items
    {
        public const int Count = 4;
        static readonly string[,] names = {
            { "Dew Vial", "Royal Honey", "Moon Leaf", "Phoenix Ash" },
            { "Rocío", "Jalea Real", "Hoja Lunar", "Ceniza Fénix" },
        };
        static readonly string[,] help = {
            { "Restores 60 HP to one friend.", "Restores 200 HP to one friend.", "Restores 25 MP to one friend.",
              "Use it in battle: a fallen friend gets up with half their HP." },
            { "Un amigo recupera 60 PV.", "Un amigo recupera 200 PV.", "Un amigo recupera 25 PM.",
              "Úsala en combate: un amigo caído se levanta con la mitad de sus PV." },
        };
        public static string Name(int i) => names[Es ? 1 : 0, i];
        public static string Help(int i) => help[Es ? 1 : 0, i];
        public static readonly int[] Price = { 10, 40, 35, 50 };
        public static readonly int[] Icon = { 4, 4, 5, 7 };

        // gear by hero and tier: a name and a word about it, in both languages
        static readonly string[,] weapons = {
            { "Worn Sabre", "Bronze Sabre", "Falcon Sabre", "Sunsteel Sabre" },
            { "Olive Rod", "Glass Rod", "Comet Rod", "Lampwright Rod" },
            { "Old Cog", "Brass Knuckle", "Ram Piston", "Titan Piston" },
            { "Sable Gastado", "Sable de Bronce", "Sable Halcón", "Sable Solar" },
            { "Vara de Olivo", "Vara de Vidrio", "Vara Cometa", "Vara Lamparera" },
            { "Engranaje", "Puño de Latón", "Pistón Ariete", "Pistón Titán" },
        };
        static readonly string[,] weaponWords = {
            { "Your uncle's. It has seen better uncles.", "Heavy, honest, and properly sharp.", "Light as a wing, quick as a beak.", "Forged at noon. It never quite cooled." },
            { "Cut from the tree behind the Lamp.", "Holds a spark the way a jar holds honey.", "Tipped with a piece of fallen star.", "It lit the Great Lamp, the first time." },
            { "One tooth missing. Still turns.", "For knocking on doors. Or on jackals.", "Goes out fast. Comes back slowly.", "The lampwrights moved hills with these." },
            { "Era de tu tío. Ha conocido mejores tíos.", "Pesado, honrado y bien afilado.", "Ligero como un ala, veloz como un pico.", "Forjado a mediodía. Aún no se ha enfriado." },
            { "Del árbol que crece tras la Lámpara.", "Guarda chispas como un tarro guarda miel.", "En la punta, un trozo de estrella caída.", "Encendió la Gran Lámpara la primera vez." },
            { "Le falta un diente. Pero gira.", "Para llamar a puertas. O a chacales.", "Sale deprisa. Vuelve despacio.", "Los lampareros movían colinas con esto." },
        };
        static readonly string[,] armors = {
            { "Tunic", "Quilted Vest", "Scale Vest", "Lion Mail" },
            { "Robe", "Dusk Robe", "Star Robe", "Moonsilk Robe" },
            { "Dull Shell", "Waxed Shell", "Riveted Shell", "Mirror Shell" },
            { "Túnica", "Chaleco Acolchado", "Cota de Escamas", "Malla del León" },
            { "Toga", "Toga del Ocaso", "Toga Estelar", "Toga de Luna" },
            { "Concha Mate", "Concha Encerada", "Concha Remachada", "Concha Espejo" },
        };
        public static string Weapon(Hero h, int tier) => weapons[h.Id + (Es ? 3 : 0), tier];
        public static string WeaponWord(Hero h, int tier) => weaponWords[h.Id + (Es ? 3 : 0), tier];
        public static string Armor(Hero h, int tier) => armors[h.Id + (Es ? 3 : 0), tier];
        public static readonly int[] GearPrice = { 0, 70, 220, 480 };
    }

    /// Things that have happened. The numbers are in the save file: add at the end.
    public enum Flag
    {
        MetElder, NoorJoined, KeyTaken, BanditBeaten, GateOpen, TikJoined, Lamps1, Lamps2, ShadeBeaten, LampLit, Ended,
        Chest0 = 32,
        Spanish = 95            // the language of this adventure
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
        };

        public static void NewGame()
        {
            All = new Hero[] {
                new Hero(0, "Rafi", 62, 12, 11, 7, 6, 10, 112, 16, 22, 14, 13),
                new Hero(1, "Noor", 44, 24, 6, 13, 4, 11, 82, 30, 9, 27, 9),
                new Hero(2, "Tik", 80, 10, 13, 5, 10, 7, 140, 11, 24, 9, 19),
            };
            Members.Clear();
            flags = new bool[96];
            Bag = new int[Items.Count];
            Bag[0] = 5;
            Bag[2] = 1;
            Gold = 40;
            Class = Role.Fighter;
            AreaName = "town";
            Rested = "inn";
            Game.PlayFrames = 0;
            Join(0);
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
        public static bool IsChest(int n) => flags[(int)Flag.Chest0 + n];
        public static void SetChest(int n) { flags[(int)Flag.Chest0 + n] = true; }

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
        const int Version = 0x5141;
        const string File = "game";

        static int Sum(int[] d, int n)
        {
            int s = 17;
            for (int i = 0; i < n; i++) s = s * 31 + d[i];
            return s;
        }

        public static void Save(string area)
        {
            CardState st = MemoryCard.State();
            if (st == CardState.None) throw new SaveException(Tr("There is no memory card in the console.",
                    "No hay tarjeta de memoria en la consola."));
            if (st == CardState.Foreign) throw new SaveException(Tr("That memory card belongs to another game.",
                    "Esa tarjeta de memoria es de otro juego."));
            flags[(int)Flag.Spanish] = Es;
            var d = new List<int>(160);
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
            foreach (bool b in flags) d.Add(b ? 1 : 0);
            int[] raw = d.ToArray();
            int[] all = new int[raw.Length + 1];
            Array.Copy(raw, all, raw.Length);
            all[raw.Length] = Sum(raw, raw.Length);
            if (!MemoryCard.Save(File, all)) throw new SaveException(Tr("The memory card is full.",
                    "La tarjeta de memoria está llena."));
            AreaName = area;
        }

        public static bool HasSave() => MemoryCard.State() == CardState.Ready && MemoryCard.Exists(File);

        /// The language the saved game was played in (the title starts in it); no save: as it is.
        public static void PeekLanguage()
        {
            int[] d = HasSave() ? MemoryCard.Load(File) : null;
            if (d != null && d.Length > 8 && d[0] == Version && Sum(d, d.Length - 1) == d[d.Length - 1])
                Es = d[d.Length - 2] != 0;      // Flag.Spanish is the last flag
        }

        /// Reads the save; throws SaveException when it is missing or damaged, with nothing changed
        /// that NewGame does not set again.
        public static void Load()
        {
            int[] d = MemoryCard.Load(File);
            if (d == null) throw new SaveException(Tr("There is no saved game.",
                    "No hay ninguna partida guardada."));
            if (d.Length < 8 || d[0] != Version || Sum(d, d.Length - 1) != d[d.Length - 1])
                throw new SaveException(Tr("The saved game is damaged.",
                    "La partida guardada está dañada."));
            NewGame();
            int at = 1;
            try {
                AreaName = Rested = Area.Names[d[at++]];
                Gold = d[at++];
                Class = (Role)d[at++];
                Game.PlayFrames = d[at++];
                for (int i = 0; i < Bag.Length; i++) Bag[i] = d[at++];
                Members.Clear();
                foreach (Hero h in All) {
                    h.Joined = d[at++] != 0;
                    h.Level = d[at++]; h.Xp = d[at++]; h.Hp = d[at++]; h.MaxHp = d[at++]; h.Mp = d[at++]; h.MaxMp = d[at++];
                    h.Str = d[at++]; h.Mag = d[at++]; h.Def = d[at++]; h.Spd = d[at++]; h.Weapon = d[at++]; h.Armor = d[at++];
                    if (h.Joined) Members.Add(h);
                }
                for (int i = 0; i < flags.Length; i++) flags[i] = d[at++] != 0;
            } catch (IndexOutOfRangeException) {
                throw new SaveException(Tr("The saved game is from another version.",
                    "La partida guardada es de otra versión."));
            }
        }
    }
}
