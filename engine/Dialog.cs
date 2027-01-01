// Dialog.cs -- the talk window: portraits, typed-out text, choices. Scripts (IEnumerator<int>
// methods) open it and yield Wait.Talk until the player has read it.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    /// What a script yields: a number of frames, or one of these.
    public static class Wait
    {
        public const int Talk = -1;             // until the dialog closes
        public const int Walk = -2;             // until everyone has arrived
        public const int Fade = -3;             // until the screen is clear
    }

    public static class Dialog
    {
        const int Rows = 4;
        static string speaker;
        static int portrait;
        static List<string> lines = new List<string>();
        static readonly List<int> pages = new List<int>();     // the first line of each
        static int page, typed;                 // the page shown, letters of it shown so far
        static int top => pages[page];
        static string[] options;
        static int at;
        public static int Picked;
        public static bool Open { get; private set; }

        /// portrait: a Gfx.Port index, or -1.
        public static int Say(string who, int portrait, string text)
        {
            speaker = who;
            Dialog.portrait = portrait;
            Wrap(text, portrait >= 0 ? 47 : 56);
            page = typed = 0;
            options = null;
            Open = true;
            return Wait.Talk;
        }

        public static int Tell(string text) => Say(null, -1, text);

        /// The text with a choice under it; Picked is the answer (B picks the last).
        public static int Ask(string who, int portrait, string text, params string[] choices)
        {
            Say(who, portrait, text);
            options = choices;
            at = 0;
            return Wait.Talk;
        }

        // ---- pages: a text that does not fit in the four lines goes on in another window, which begins with a
        // whole sentence, and never holds just the tail of one. The fourth line stops short of the A button.
        // tests/textcheck.py does the same sums over every text of the game, and says which are too long
        const int ButtonRoom = 4;               // letters

        // lays the text out from line `first` of a page; adds the lines to `to`; true if it fits the page
        static bool Lay(string text, int width, List<string> to)
        {
            int start = to.Count;
            foreach (string para in text.Split('\n')) {
                int from = 0;
                while (true) {
                    int w = to.Count - start == Rows - 1 ? width - ButtonRoom : width;
                    if (para.Length - from <= w) break;
                    int cut = from + w;
                    while (cut > from && !Lang.Gap(para, cut)) cut--;
                    if (cut == from) cut = from + w;
                    to.Add(para.Substring(from, cut - from));
                    from = cut;
                    while (from < para.Length && para[from] == ' ') from++;
                }
                to.Add(para.Substring(from));
            }
            return to.Count - start <= Rows;
        }

        static bool Fits(string text, int width) => Lay(text, width, new List<string>());

        /// Where the sentence that begins at `from` ends (the index after its last space or line end).
        static int SentenceEnd(string s, int from)
        {
            for (int i = from; i < s.Length; i++) {
                if (s[i] == '\n') return i + 1;
                if (!Lang.Gap(s, i) || i == from) continue;
                int k = i - 1;
                if (s[k] == '"' && k > from) k--;
                else if (s[k] == '»' && k > from + 1) k -= 2;       // French puts a space before it
                if (s[k] == '.' || s[k] == '!' || s[k] == '?') return i + 1;
            }
            return s.Length;
        }

        static void Wrap(string text, int width)
        {
            lines.Clear();
            pages.Clear();
            pages.Add(0);
            if (Lay(text, width, lines)) return;
            // sentence by sentence into as few pages as it takes
            lines.Clear();
            var cuts = new List<int>();         // where each sentence begins, and the end
            for (int i = 0; i < text.Length; i = SentenceEnd(text, i)) cuts.Add(i);
            cuts.Add(text.Length);
            var begin = new List<int>();        // the first sentence of each page
            int at = 0, n = cuts.Count - 1;
            while (at < n) {
                begin.Add(at);
                int to = at + 1;
                while (to < n && Fits(Piece(text, cuts, at, to + 1), width)) to++;
                at = to;
            }
            // a short last page takes sentences from the one before, while that evens them out
            int last = begin.Count - 1;
            while (last > 0 && begin[last] - 1 > begin[last - 1]) {
                int b = begin[last], prev = cuts[b] - cuts[begin[last - 1]], tail = text.Length - cuts[b], moved = cuts[b] - cuts[b - 1];
                if (tail + moved > prev - moved + 40 || !Fits(Piece(text, cuts, b - 1, n), width)) break;
                begin[last] = b - 1;
            }
            pages.Clear();
            for (int p = 0; p < begin.Count; p++) {
                pages.Add(lines.Count);
                int first = lines.Count;
                Lay(Piece(text, cuts, begin[p], p + 1 < begin.Count ? begin[p + 1] : n), width, lines);
                // one sentence longer than a page: it has to be cut somewhere
                while (lines.Count - first > Rows) { first += Rows; pages.Add(first); }
            }
        }

        static string Piece(string text, List<int> cuts, int a, int b) => text.Substring(cuts[a], cuts[b] - cuts[a]).TrimEnd();

        static int Bottom => page + 1 < pages.Count ? pages[page + 1] : lines.Count;

        static int PageLetters()
        {
            int n = 0;
            for (int i = top; i < Bottom; i++) n += lines[i].Length;
            return n;
        }

        static bool LastPage => page + 1 >= pages.Count;

        public static void Update()
        {
#if T_BALANCE || T_STAIRS
            if (options == null) { Close(0); return; }
#endif
            int all = PageLetters();
            if (typed < all) {
                typed += 2;
                if (Game.Frame % 4 == 0) Synth.Sfx(Music.text);
                if (Pad.Ok || Pad.Back) typed = all;
                return;
            }
            if (LastPage && options != null) {
                at = Pad.Move(at, options.Length, 1);
                if (Pad.Ok) Close(at);
                else if (Pad.Back) Close(options.Length - 1);
                return;
            }
            if (!Pad.Ok && !Pad.Back) return;
            if (LastPage) Close(0);
            else { page++; typed = 0; }
        }

        static void Close(int picked)
        {
            if (options != null) Synth.Sfx(picked == options.Length - 1 && picked > 0 ? Music.cancel : Music.confirm);
            Picked = picked;
            Open = false;
            options = null;
        }

        /// A line of its own that begins with a dash and a capital is who wrote the text above it ("...\"\n-Y."): gold and bold, as names are, or
        /// a lone initial reads as a word (Y and O are words in Spanish, and Y sounds like "why").
        static bool Signature(string line) => line.Length > 2 && line[0] == '-' && line[1] >= 'A' && line[1] <= 'Z';

        public static void Draw()
        {
            int x = 20, y = 236, tx = x + 20;
            Gfx.Window(x, y, 600, 112);
            if (portrait >= 0) {
                Gfx.Portrait(portrait, x + 8, y + 8);
                tx = x + 116;
            }
            if (speaker != null) {
                int w = speaker.Length * 10 + 28;
                Gfx.Window(x + 8, y - 26, w < 48 ? 48 : w, 36);
                Gfx.Text(x + 22, y - 18, speaker, Gfx.GoldInk);
            }
            int left = typed;
            for (int i = 0; top + i < Bottom; i++) {
                string s = lines[top + i];
                if (left <= 0) break;
                if (left < s.Length) s = s.Substring(0, left);
                left -= lines[top + i].Length;
                if (!Signature(lines[top + i])) { Gfx.Text(tx, y + 14 + i * 21, s); continue; }
                Gfx.Text(tx + 40, y + 14 + i * 21, s, Gfx.GoldInk);
                Gfx.Text(tx + 41, y + 14 + i * 21, s, Gfx.GoldInk);         // twice: the font has no bold
            }
            if (typed < PageLetters()) return;
            if (LastPage && options != null) {
                int w = 0;
                foreach (string o in options) w = Math.Max(w, o.Length);
                int bw = w * 10 + 60, bh = options.Length * 22 + 24, bx = 612 - bw, by = y - 4 - bh;
                Gfx.Window(bx, by, bw, bh);
                for (int i = 0; i < options.Length; i++)
                    Gfx.Text(bx + 40, by + 12 + i * 22, options[i], i == at ? Gfx.GoldInk : Gfx.Ink);
                Gfx.Ui(Gfx.Hand, bx + 34 + (Game.Frame / 12 & 1) * 2, by + 22 + at * 22);
            } else Gfx.Actor2(Gfx.Btn + (Game.Frame / 24 & 1), x + 576, y + 92);
        }
    }
}
