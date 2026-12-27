// Slots.cs -- the four places on the memory card where a story can be kept, and the page that picks one: at the title's Continue,
// and at the inn or a lantern. Both games use it. What a saved game holds is each game's own (Party.Save, Load and Info).
//
// Slot 1 is the file "game", the only one there was until 2026-12-26: a card from before shows its story there. The others are
// "game2" to "game4", and "last" says which was written last. (A card takes 16 files.)
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// What the page shows of a slot (Party.Info reads it).
    public class SlotInfo
    {
        public string Area = "";                // "": damaged, or from another version
        public int Level, Frames;
        public Difficulty Mode;
    }

    public static class Slots
    {
        public const int Count = 4;
        const string LastFile = "last";
        /// The slot of the story that is being played, from 0; -1: a new one, not saved yet.
        public static int Now = -1;

        static string Name(int slot) => slot == 0 ? "game" : $"game{slot + 1}";

        static bool Ready => MemoryCard.State() == CardState.Ready;
        /// A card that can be written: this game's, or a new one.
        public static bool CardFits => Ready || MemoryCard.State() == CardState.Blank;
        public static bool Used(int slot) => Ready && MemoryCard.Exists(Name(slot));
        public static bool Any()
        {
            for (int i = 0; i < Count; i++) if (Used(i)) return true;
            return false;
        }

        /// The slot written last; if that is not known, the first with a story in it; none: 0.
        public static int Last()
        {
            int[] d = Ready && MemoryCard.Exists(LastFile) ? MemoryCard.Load(LastFile) : null;
            if (d != null && d.Length == 1 && d[0] >= 0 && d[0] < Count && Used(d[0])) return d[0];
            for (int i = 0; i < Count; i++) if (Used(i)) return i;
            return 0;
        }

        public static int FirstFree()
        {
            for (int i = 0; i < Count; i++) if (!Used(i)) return i;
            return -1;
        }

        public static int[] Read(int slot)
        {
            Game.Breathe();
            return MemoryCard.Load(Name(slot));
        }

        /// False: MemoryCard.Error() says why.
        public static bool Write(int slot, int[] data)
        {
            Game.Breathe(230000);               // writing and reading back takes most of a frame
            if (!MemoryCard.Save(Name(slot), data)) return false;
            Now = slot;
            Game.Breathe();
            // the story is safe by now: when only this fails, the title's cursor starts somewhere else, and that is all
            int[] d = MemoryCard.Exists(LastFile) ? MemoryCard.Load(LastFile) : null;
            if (d == null || d.Length != 1 || d[0] != slot) MemoryCard.Save(LastFile, new int[] { slot });
            Game.Breathe();
            return true;
        }

#if T_SLOTS || T_SLOTPAGE || T_SLOTTITLE
        // ---- the tests (tests/play.sh: slots, slotpage, slottitle)
        static string Gold()
        {
            string s = "";
            for (int i = 0; i < Count; i++) {
                Party.NewGame();
                try { Party.Load(i); s += $" {Party.Gold}"; } catch (SaveException) { s += " none"; }
            }
            return s;
        }

        /// Four stories, each in its slot; one written again leaves the others alone; a damaged one is told from the rest.
        public static string Try(string area)
        {
            for (int i = 0; i < Count; i++) MemoryCard.Delete(Name(i));
            MemoryCard.Delete(LastFile);
            string s = $"none {Any()} {FirstFree()}";
            for (int i = 0; i < Count; i++) {
                Party.NewGame();
                Party.Gold = 100 + i;
                Party.All[0].Level = 3 + i;
                Party.Mode = (Difficulty)(i % 3);
                Game.PlayFrames = 3600 * 61 * i;
                Party.Save(area, i);
                if (i == 0) s += $", one {Any()} {FirstFree()}";
            }
            s += $", four {FirstFree()} last {Last()}:{Gold()}";
            Party.Load(1);
            Party.Gold = 555;
            Party.Save(area, Now);
            s += $", again {Last()}:{Gold()}";
            Write(2, new int[] { 1, 2, 3 });
            s += $", damaged{(Party.Info(2).Area == "" ? "" : " not seen")}:{Gold()}";
            SlotInfo last = Party.Info(3);
            return s + $", the fourth {last.Area} {last.Level} {last.Mode} {Game.PlayTime(last.Frames)}";
        }

#if T_SLOTPAGE && T_WAITS
        /// A new story, kept with the pad in place of an old one.
        public static System.Collections.Generic.IEnumerator<int> TryPage(Field f)
        {
            System.Collections.Generic.IEnumerator<int> lamp = Story.SaveLantern(f);
            int before = Waits.Missed;
            while (lamp.MoveNext()) yield return lamp.Current;
            int now = Now;
            int missed = Waits.Missed - before;
            Debug.Stop($"picked {SlotMenu.Picked} now {now}:{Gold()}, {missed} WAITs missed");
        }
#endif
#endif
    }

    /// The page with the four slots, over the screen that opened it.
    public class SlotMenu : Scene
    {
        /// The slot chosen to save in; -1: none, the player went back.
        public static int Picked;

        readonly Scene behind;
        readonly bool saving;
        readonly SlotInfo[] slots = new SlotInfo[Slots.Count];          // null: empty
        readonly string[] places = new string[Slots.Count];
        int read;                               // slots read so far: one a frame
        int at;
        bool asking;                            // another story is there: write over it?
        int yes;                                // the cursor of that question: 0 no, 1 yes
        string note;
        int noteTime;

        SlotMenu(Scene behind, bool saving)
        {
            this.behind = behind;
            this.saving = saving;
            if (Party.All == null) Party.NewGame();     // Draw names the hero
            int free = Slots.FirstFree();
            at = !saving ? Slots.Last() : Slots.Now >= 0 ? Slots.Now : free >= 0 ? free : Slots.Last();
        }

        public static void Load(Scene title) { Game.Current = new SlotMenu(title, false); }

        /// For a script: `yield return SlotMenu.Save();`, and then the choice is in Picked. Without a card that fits there is nothing
        /// to pick, and Party.Save says what is wrong.
        public static int Save()
        {
            Picked = 0;
            if (!Slots.CardFits) return 0;
            Picked = -1;
            Game.Current = new SlotMenu(Game.Current, true);
            return 2;
        }

        public override bool Played => saving;

        // saving there loses no other story: the slot is empty, or an earlier moment of this same one
        bool Free(int i) => slots[i] == null || i == Slots.Now && slots[i].Area != "" && slots[i].Frames <= Game.PlayFrames;

        void Close(int picked)
        {
            Picked = picked;
            Game.Current = behind;
        }

        public override void Update()
        {
            if (noteTime > 0) noteTime--;
            if (Game.Fading) return;
            if (read < Slots.Count) {
                slots[read] = Slots.Used(read) ? Party.Info(read) : null;
                if (slots[read] != null && slots[read].Area != "") places[read] = Area.TitleOf(slots[read].Area);
                read++;
                return;
            }
            if (asking) {
                yes = Pad.Move(yes, 2, 2);
                if (Pad.Back || Pad.Ok && yes == 0) { asking = false; Synth.Sfx(Music.cancel); }
                else if (Pad.Ok) Close(at);
                return;
            }
            at = Pad.Move(at, Slots.Count, 1);
            if (Pad.Back) { Synth.Sfx(Music.cancel); Close(-1); return; }
            if (!Pad.Ok) return;
            if (saving) {
                if (Free(at)) { Close(at); return; }
                Synth.Sfx(Music.confirm);
                asking = true;
                yes = 0;
                return;
            }
            if (slots[at] == null) { Synth.Sfx(Music.buzz); return; }
            try {
                Party.Load(at);
#if T_SLOTTITLE
                Console.WriteLine($"slot {at + 1} goes on: {Party.Gold} in {Party.AreaName}");
                while (true) Time.EndFrame();
#endif
                Synth.Sfx(Music.confirm);
                Checkpoint.GoOn(Party.AreaName, Party.AreaName == Party.Rested ? Party.RestSpot : -1);
            } catch (SaveException e) {
                Synth.Sfx(Music.buzz);
                note = e.Message;
                noteTime = 180;
            }
        }

        static void Right(int y, string s, int color) => Gfx.Text(600 - s.Length * 10, y, s, color);

        public override void Draw()
        {
            behind.Draw();
            Video.FillRect(0, 0, 640, 360, 0xA0180A10);
            Gfx.Window(20, 20, 600, 38);
            Gfx.Centered(320, 29, saving ? Tr("Save in which slot?", "¿Dónde quieres guardar?", "Où sauvegarder ?") : Tr("Continue which story?", "¿Qué historia continúas?", "Quelle histoire continuer ?"), Gfx.GoldInk);
            Gfx.Window(20, 64, 600, Slots.Count * 52 + 16);
            for (int i = 0; i < Slots.Count; i++) {
                int y = 76 + i * 52, ink = i == at ? Gfx.GoldInk : Gfx.Ink;
                Gfx.Text(66, y, $"{i + 1}", ink);
                if (i >= read) continue;
                SlotInfo s = slots[i];
                if (s == null) { Gfx.Text(96, y, Tr("Empty", "Vacío", "Vide"), i == at && saving ? Gfx.GoldInk : Gfx.Dim); continue; }
                if (s.Area == "") { Gfx.Text(96, y, Tr("Damaged, or from another version", "Dañada, o de otra versión", "Abîmée, ou d'une autre version"), Gfx.RedInk); continue; }
                Gfx.Text(96, y, places[i], ink);
                Right(y, Game.PlayTime(s.Frames), ink);
                Gfx.Text(96, y + 21, $"{Party.All[0].Name}, {Tr("level", "nivel", "niveau")} {s.Level}   {Party.ModeNames(s.Mode)}", Gfx.Dim);
                if (saving && i == Slots.Now) Right(y + 21, Tr("this story", "esta historia", "cette histoire"), Gfx.GreenInk);
            }
            Gfx.Ui(Gfx.Hand, 60 + (Game.Frame / 12 & 1) * 2, 86 + at * 52);
            Gfx.Window(20, 294, 600, 38);
            if (asking) {
                Gfx.Text(40, 303, Tr("Write over the story kept here?", "¿Escribir encima de esta historia?", "Écrire par-dessus cette histoire ?"));
                Gfx.Text(480, 303, Tr("No", "No", "Non"), yes == 0 ? Gfx.GoldInk : Gfx.Ink);
                Gfx.Text(560, 303, Tr("Yes", "Sí", "Oui"), yes == 1 ? Gfx.GoldInk : Gfx.Ink);
                Gfx.Ui(Gfx.Hand, 474 + yes * 80 + (Game.Frame / 12 & 1) * 2, 313);
            } else if (noteTime > 0) Gfx.Text(40, 303, note);
            else Gfx.Text(40, 303, saving ? Tr("A: save here   B: do not save", "A: guardar aquí   B: no guardar", "A : sauvegarder ici   B : ne pas sauvegarder") : Tr("A: continue   B: back", "A: continuar   B: volver", "A : continuer   B : retour"), Gfx.Dim);
        }
    }
}
