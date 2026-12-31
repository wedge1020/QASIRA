// Vignette.cs -- the opening vignette of both games: some pictures, each with a text, between
// the title's New Game and the first scene. A game's own src/Opening.cs has its pages. A shows all of a
// page's text, then turns the page; a page also turns by itself 16 seconds after its text is shown (Wait), the last one too.
// START skips to the game. An ending can show some of the pictures again, between its scenes (Interlude, below).
// The pictures are in StoryTex, three in a row: 320x180 each, drawn at 2x.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class VignetteScene : Scene
    {
        const int Width = 56, Line = 24, Wait = 960;     // a page stays 16 seconds once its text is all there
        int page, t, shown;                     // shown: letters of the page's text on screen
        string[] lines = new string[6];
        int lineCount, letters;
        bool leaving;

        public override void Enter()
        {
            Pictures();
            Open(0);
        }

        /// The regions of the pictures (the cast stands in front of them too).
        public static void Pictures()
        {
            Video.SelectTexture(StoryTex);
            for (int i = 0; i < Pages; i++) {
                Video.SelectRegion(i);
                int x = i % 3 * 320, y = i / 3 * 180;
                Video.DefineRegionTopLeft(x, y, x + 319, y + 179);
            }
        }

        void Open(int p)
        {
            page = p;
            t = shown = 0;
            letters = Lines(Tr(en[p], es[p], fr[p]), lines, out lineCount);
        }

        /// A text cut into the lines of the dark band; the letters in them.
        public static int Lines(string text, string[] lines, out int lineCount)
        {
            int letters = 0, from = 0;
            lineCount = 0;
            while (from < text.Length && lineCount < lines.Length) {
                int cut = text.Length;
                if (cut - from > Width) {
                    cut = from + Width;
                    while (cut > from && !Gap(text, cut)) cut--;
                    if (cut == from) cut = from + Width;
                }
                lines[lineCount++] = text.Substring(from, cut - from);
                letters += cut - from;
                from = cut;
                while (from < text.Length && text[from] == ' ') from++;
            }
            return letters;
        }

        void Finish()
        {
            if (leaving) return;
            leaving = true;
#if T_VIGNETTE
            // tests/play.sh reads the text screen at the end: stop here, with this on it
            Console.WriteLine($"the vignette was told, {page + 1} of {Pages} pages, in {(Fr ? "French" : Es ? "Spanish" : "English")}");
            while (true) Time.EndFrame();
#endif
            Game.Go(FirstScene());
        }

        public override bool Played => true;
        public override void Update()
        {
            t++;
            if (leaving || Game.Fading) return;
            if (In.IsPressed(Button.Start)) { Synth.Sfx(Music.cancel); Finish(); return; }
            if (t > 24 && shown < letters) shown = Math.Min(letters, shown + 2);
            bool next = Pad.Ok && shown >= letters;
            if (Pad.Ok && shown < letters && t > 24) shown = letters;
            if (shown >= letters && t > 24 + letters / 2 + Wait) next = true;
            if (!next) return;
            Synth.Sfx(Music.cursor);
            if (page + 1 >= Pages) Finish();
            else Game.Blink(() => Open(page + 1));
        }

        public override void Draw()
        {
            Page(page, lines, lineCount, shown);
            bool low = page == LowPage;
            string hint = Tr("START: skip", "START: saltar", "START : passer");
            Gfx.Text(630 - hint.Length * 10, low ? 8 : 338, hint, Gfx.Dim);
        }

        /// A picture, and the letters of its text that are shown so far.
        public static void Page(int page, string[] lines, int lineCount, int shown)
        {
            Video.SelectTexture(StoryTex);
            Video.SelectRegion(page);
            Video.SetDrawingScale(2, 2);
            Video.DrawRegionZoomedAt(0, 0);
            Lights(page);
            // the text: in a dark band over the sky, or at the bottom (LowPage)
            bool low = page == LowPage;
            int h = 20 + lineCount * Line, top = low ? 360 - h : 0;
            Video.FillRect(0, top, 640, h, 0xB0180A10);
            Video.FillRect(0, low ? top - 6 : h, 640, 6, 0x60180A10);
            int left = shown;
            for (int i = 0; i < lineCount && left > 0; i++) {
                string s = lines[i];
                int x = 320 - s.Length * 5;
                Gfx.Text(x, top + 12 + i * Line, left >= s.Length ? s : s.Substring(0, left), Gfx.Ink);
                left -= s.Length;
            }
        }

    }

    /// A page between two scenes of the ending (in Embers, Sea.Between): one of the opening's pictures, and what happened in the meantime.
    /// It is a curtain in front of the field (Field.Curtain). A shows all of the text, then goes on; it goes on by itself too.
    public class Interlude
    {
        readonly int picture, lineCount, letters;
        readonly string[] lines = new string[6];
        int t, shown, read;                     // read: frames since the text is all there
        public bool Over { get; private set; }

        public Interlude(int picture, string text)
        {
            VignetteScene.Pictures();
            this.picture = picture;
            letters = VignetteScene.Lines(text, lines, out lineCount);
        }

        public void Update()
        {
            if (Game.Fading || Over) return;
            if (++t < 20) return;
            if (shown < letters) {
                shown = Pad.Ok ? letters : Math.Min(letters, shown + 2);
                return;
            }
            read++;
            if (Pad.Ok || read > 180 + letters * 5) Over = true;
        }

        public void Draw()
        {
            VignetteScene.Page(picture, lines, lineCount, shown);
            if (shown >= letters && !Over) Gfx.Ui(Gfx.Arrow, 616, (picture == VignetteScene.LowPage ? 30 : 352) + (Game.Frame / 16 & 1) * 2);
        }
    }
}
