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
        static int top, typed;                  // first line shown, letters shown so far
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
            top = typed = 0;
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

        static void Wrap(string text, int width)
        {
            lines.Clear();
            foreach (string para in text.Split('\n')) {
                int from = 0;
                while (para.Length - from > width) {
                    int cut = from + width;
                    while (cut > from && para[cut] != ' ') cut--;
                    if (cut == from) cut = from + width;
                    lines.Add(para.Substring(from, cut - from));
                    from = cut;
                    while (from < para.Length && para[from] == ' ') from++;
                }
                lines.Add(para.Substring(from));
            }
        }

        static int PageLetters()
        {
            int n = 0;
            for (int i = top; i < lines.Count && i < top + Rows; i++) n += lines[i].Length;
            return n;
        }

        static bool LastPage => top + Rows >= lines.Count;

        public static void Update()
        {
#if T_BALANCE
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
            else { top += Rows; typed = 0; }
        }

        static void Close(int picked)
        {
            if (options != null) Synth.Sfx(picked == options.Length - 1 && picked > 0 ? Music.cancel : Music.confirm);
            Picked = picked;
            Open = false;
            options = null;
        }

        public static void Draw()
        {
            int x = 20, y = 236, tx = x + 20;
            Gfx.Window(x, y, 600, 112);
            if (portrait >= 0) {
                Gfx.Ui(Gfx.Port + portrait, x + 8, y + 8);
                tx = x + 116;
            }
            if (speaker != null) {
                int w = speaker.Length * 10 + 28;
                Gfx.Window(x + 8, y - 26, w < 48 ? 48 : w, 36);
                Gfx.Text(x + 22, y - 18, speaker, Gfx.GoldInk);
            }
            int left = typed;
            for (int i = 0; i < Rows && top + i < lines.Count; i++) {
                string s = lines[top + i];
                if (left <= 0) break;
                if (left < s.Length) s = s.Substring(0, left);
                left -= lines[top + i].Length;
                Gfx.Text(tx, y + 14 + i * 21, s);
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
            } else if ((Game.Frame / 16 & 1) == 0)
                Gfx.UiZoom(Gfx.Arrow, x + 580, y + 104, 0.7f, 0.7f);
        }
    }
}
