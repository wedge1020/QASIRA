// Party.cs -- what the heroes of both games have in common: levels, techs, items, and the save file. Who they are, their techs, gear and
// stats, the flags of the story and the layout of the saves are each game's own: src/Heroes.cs, the other half of these classes.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public enum Element { None, Fire, Ice, Spark, Light, Dark }
    public enum Aim { Foe, Circle, Line, AllFoes, Ally, Party, Self }
    public enum Anim { Slash, Leap, Spin, Fire, Ice, Spark, Heal, Shield, Quake, Ember, Toss, Steam, Dark, Drain, Hush }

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
        public int Role = -1;                   // only for one class of the leader's (Party.OfOther)
    }

    public partial class Hero
    {
        readonly string name;
        public string Name => NameNow;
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
            Id = id; this.name = name;
            Hp = MaxHp = hp; Mp = MaxMp = mp; Str = str; Mag = mag; Def = def; Spd = spd;
            hp0 = hp; mp0 = mp; str0 = str; mag0 = mag; def0 = def; spd0 = spd;
            this.gHp = gHp; this.gMp = gMp; this.gStr = gStr; this.gMag = gMag; this.gDef = gDef;
        }

        public static int XpFor(int level) =>
            14 * level * level + 6 * level + (level > 6 ? 22 * (level - 6) * (level - 6) * (level - 6) : 0);
        public bool Alive => Hp > 0;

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
            Hero h = new Hero(Id, name, hp0, mp0, str0, mag0, def0, spd0, gHp, gMp, gStr, gMag, gDef);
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

    public static partial class Items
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
              "Throw it in battle: fire for every foe.", "Restores 120 HP to the whole party.",
              "Ring it to be back where you last rested. In battle: run away." },
            { "Un amigo recupera 60 PV.", "Un amigo recupera 200 PV.", "Un amigo recupera 25 PM.",
              "Un amigo caído se levanta con la mitad de sus PV: en combate o desde la bolsa.",
              "Lánzalo en combate: fuego para todos los enemigos.", "Todo el grupo recupera 120 PV.",
              "Tócala para volver a donde descansaste por última vez. En combate: huir." },
            { "Rend 60 PV à un ami.", "Rend 200 PV à un ami.", "Rend 25 PM à un ami.",
              "Un ami tombé se relève avec la moitié de ses PV : au combat, ou depuis le sac.",
              "À lancer au combat : du feu pour tous les ennemis.", "Rend 120 PV à tout le groupe.",
              "Sonnez-la pour revenir où vous avez dormi en dernier. Au combat : fuir." },
        };
        public static string Name(int i) => names[Now, i];
        public static string Help(int i) => i == (int)Item.Soup ? help[Now, i] + " " + soup[Now] : help[Now, i];
        public static readonly int[] Price = { 10, 40, 35, 50, 45, 70, 25 };
        public static readonly int[] Icon = { 4, 4, 5, 7, 8, 9, 10 };     // 8 and up: in actors2

        public static string Weapon(Hero h, int tier) => weapons[h.Id + Now * Heroes, tier];
        public static string WeaponWord(Hero h, int tier) => weaponWords[h.Id + Now * Heroes, tier];
        public static string Armor(Hero h, int tier) => armors[h.Id + Now * Heroes, tier];
    }

    public class SaveException : Exception
    {
        public SaveException(string message) : base(message) { }
    }

    /// What a saved game of some version holds (Party.LayoutOf), in the order of the file.
    public class Layout
    {
        public int Items, Heroes;
        public bool Places;                     // the difficulty, where the party rested, the keys, what was opened on the maps
        public int Keys, Maps;
        public bool Atlas, Floors, Order, Spot; // the land seen, the floors seen, who walks where, the tile of the rest
        public int Flags;
        public bool French;                     // could it be played in French?
    }

    public static partial class Party
    {
        public static Hero[] All;
        public static List<Hero> Members = new List<Hero>();
        /// Where the party last slept or sat by a lantern: where it wakes after a defeat (an area).
        public static string Rested = Home;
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
        public const int PerMap = 32;
        static bool[] done;
        public static bool IsDone(int id) => done[id];
        public static void SetDone(int id) { done[id] = true; }
        public static int[] Keys;               // small keys, by dungeon
        static bool[] flags;
        public static string AreaName;          // where the game was saved

        public static void NewGame()
        {
            All = Cast();
            Members.Clear();
            flags = new bool[FlagCount];
            done = new bool[PerMap * Maps];
            Keys = new int[Dungeons];
            Bag = new int[Items.Count];
            Bag[0] = 5;
            Bag[2] = 1;
            Gold = 40;
            OwnWord = 0;
            AreaName = First;
            Rest(Home, -1);
            Atlas.Clear();
            Floors.Clear();
            Game.PlayFrames = 0;
            Slots.Now = -1;
            Join(0);
        }

        /// The two flags that say the language, not the story.
        public static bool IsLanguage(int flag) => flag == (int)Flag.Spanish || flag == (int)Flag.French;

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
        /// Chests from Drawn up are the ones of the drawn maps (IsChest, SetChest).
        public const int Drawn = 1000;

        /// After a battle won. Easy: whoever fell gets up with a third of their HP. Normal and Hard: they
        /// stay down until Phoenix Ash or a rest, but the hero who walks in front, gets up with 1.
        public static void GetUp()
        {
            foreach (Hero h in Members)
                if (h.Hp <= 0) h.Hp = Mode == Difficulty.Easy ? h.MaxHp / 3 : h.Id == 0 ? 1 : 0;
        }

        public static void RestAll()
        {
            foreach (Hero h in Members) { h.Hp = h.MaxHp; h.Mp = h.MaxMp; }
        }

        public static void EatSoup()
        {
            foreach (Hero h in Members) if (h.Hp > 0) h.Heal(120, 0);
        }

        /// A tech the hero knows now (level, class, and for a dual tech a partner who is here and
        /// far enough too).
        public static bool Knows(Hero h, Tech t)
        {
            if (t.User != h.Id && t.Partner != h.Id) return false;
            if (OfOther(t)) return false;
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
        // (when the layout changes, change Version and LayoutOf, and go on reading the older ones: src/Heroes.cs)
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
            var d = new List<int>(SaveRoom);         // room for all of it: growing would copy it again and again
            d.Add(Version);
            d.Add(Area.IndexOf(area));
            d.Add(Gold);
            d.Add(OwnWord);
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
            Atlas.Save(d);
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
                Layout l = LayoutOf(d[0]);
                int first = d.Length - 1 - l.Flags;     // the flags come last
                Now = d[first + (int)Flag.Spanish] != 0 ? 1 : l.French && d[first + (int)Flag.French] != 0 ? 2 : 0;
            }
        }

        /// What the page of the slots shows of a saved game (../engine/Slots.cs); no Area: it cannot be loaded.
        public static SlotInfo Info(int slot)
        {
            var s = new SlotInfo();
            int[] d = Slots.Read(slot);
            if (!Whole(d)) return s;
            // as Save writes them: the heroes come after five numbers and the bag, 13 numbers each, and then the difficulty
            Layout l = LayoutOf(d[0]);
            int hero = 5 + l.Items, at = hero + 13 * l.Heroes;
            if (at >= d.Length || d[1] < 0 || d[1] >= Area.Names.Length) return s;
            s.Level = d[hero + 1];
            s.Frames = d[4];
            s.Mode = l.Places ? (Difficulty)d[at] : Difficulty.Easy;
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
            Layout l = LayoutOf(d[0]);
            int at = 1;
            try {
                AreaName = Rested = Area.Names[d[at++]];
                Gold = d[at++];
                OwnWord = d[at++];
                Game.PlayFrames = d[at++];
                for (int i = 0; i < l.Items; i++) Bag[i] = d[at++];
                Members.Clear();
                var order = new List<Hero>();
                for (int i = 0; i < l.Heroes; i++) {
                    Hero h = All[i];
                    h.Joined = d[at++] != 0;
                    h.Level = d[at++]; h.Xp = d[at++]; h.Hp = d[at++]; h.MaxHp = d[at++]; h.Mp = d[at++]; h.MaxMp = d[at++];
                    h.Str = d[at++]; h.Mag = d[at++]; h.Def = d[at++]; h.Spd = d[at++]; h.Weapon = d[at++]; h.Armor = d[at++];
                    if (h.Joined) order.Add(h);
                    Read(h);
                }
                Mode = Difficulty.Easy;
                if (l.Places) {
                    Mode = (Difficulty)d[at++];
                    Rested = Area.Names[d[at++]];
                    for (int i = 0; i < l.Keys; i++) Keys[i] = d[at++];
                    for (int i = 0; i < PerMap * l.Maps; i += 32) {
                        int bits = d[at++];
                        for (int j = 0; j < 32; j++) done[i + j] = (bits >> j & 1) != 0;
                    }
                }
                if (l.Atlas) at = Atlas.Load(d, at);
                if (l.Floors) at = Floors.Load(d, at);
                if (l.Order) {
                    int n = d[at++];
                    for (int i = 0; i < n; i++) Members.Add(All[d[at++]]);
                } else foreach (Hero h in order) Members.Add(h);
                RestSpot = l.Spot ? d[at++] : -1;
                Game.Breathe();
                for (int i = 0; i < l.Flags; i++) flags[i] = d[at++] != 0;
                CatchUp(d[0]);
                Slots.Now = slot;
            } catch (IndexOutOfRangeException) {
                throw new SaveException(Tr("The saved game is from another version.",
                    "La partida guardada es de otra versión.",
                    "La sauvegarde vient d'une autre version."));
            }
        }
    }
}
