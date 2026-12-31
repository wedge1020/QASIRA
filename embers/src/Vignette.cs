// Vignette.cs -- the opening vignette: the story of the lamps of Qasira, in five pictures, between
// the title's New Game and the first scene. A shows all of a page's text, then turns the page;
// a page also turns by itself 16 seconds after its text is shown (Wait), the last one too.
// START skips to the game. The ending shows some of the pictures again, between its scenes (Interlude, below).
// The pictures are art/vignette.py's gfx/story.png: 320x180 each, drawn at 2x.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public class VignetteScene : Scene
    {
        const int Pages = 5, Width = 56, Line = 24, Wait = 960;     // a page stays 16 seconds once its text is all there
        static readonly string[] en = {
            "Long ago, the land of Qasira had no great light. Each house kept its own small flame, and the desert nights were long and deep.",
            "Then the lampwrights came to Nurabad. They raised a tower and lit the Great Lamp, and the night drew back from the whole land.",
            "Every village carried home one ember of its flame: the beacon of the Red Canyon, the lamps of the Reed Sea, the fires of the dune folk.",
            "In Nurabad, the keepers tended the Lamp. Every evening they trimmed its wick and poured its oil, and they never once let it go dark.",
            "The years went by, hundreds of them. Towns grew, caravans filled the roads, and the people of Qasira forgot what the dark was like.",
        };
        static readonly string[] es = {
            "Hace mucho tiempo, la tierra de Qasira no tenía ninguna gran luz. Cada casa guardaba su propia llamita, y las noches del desierto eran largas y hondas.",
            "Entonces llegaron a Nurabad los lampareros. Alzaron una torre y encendieron la Gran Lámpara, y la noche se retiró de toda la tierra.",
            "Cada pueblo se llevó a casa una brasa de su llama: el faro del Cañón Rojo, las lámparas del Mar de Juncos, los fuegos de la gente de las dunas.",
            "En Nurabad, los guardianes cuidaban la Lámpara. Cada tarde recortaban su mecha y le echaban aceite, y jamás la dejaron apagarse.",
            "Pasaron los años, cientos de ellos. Crecieron los pueblos, las caravanas llenaron los caminos, y la gente de Qasira olvidó cómo era la oscuridad.",
        };
        static readonly string[] fr = {
            "Il y a bien longtemps, le pays de Qasira n'avait pas de grande lumière. Chaque maison gardait sa petite flamme, et les nuits du désert étaient longues et profondes.",
            "Puis les lampistes arrivèrent à Nurabad. Ils bâtirent une tour et allumèrent la Grande Lampe, et la nuit recula dans tout le pays.",
            "Chaque village emporta une braise de sa flamme : le phare du Canyon Rouge, les lampes de la Mer de Roseaux, les feux du peuple des dunes.",
            "À Nurabad, les gardiens veillaient sur la Lampe. Chaque soir, ils taillaient sa mèche et versaient son huile, et jamais ils ne la laissèrent s'éteindre.",
            "Les années passèrent, des centaines d'années. Les villes grandirent, les caravanes emplirent les routes, et le peuple de Qasira oublia ce qu'était le noir.",
        };
        // where the lights are, in picture pixels (art/vignette.py: LAMP1, LAMP2, DEST2, FLAME3, LAMP4)
        static readonly int[] destX = { 266, 54, 230, 84 }, destY = { 70, 104, 150, 152 };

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
            Game.Go(new Field("town", 21, 12, Dir.Up));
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
            bool low = page == 3;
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
            // the text: in a dark band over the sky, or under the ledge for the keepers' room
            bool low = page == 3;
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

        // what moves over the pictures: stars, flames, and the embers going home
        static void Lights(int page)
        {
            int f = Game.Frame;
            float flick = (f / 4 % 3) * 0.04f;
            if (page == 0) {
                for (int i = 0; i < 12; i++) {
                    int x = (i * 211 + 37) % 640, y = 100 + (i * 67 + 13) % 120;
                    if ((f / 8 + i * 7) % 29 < 2) Gfx.Glow(x, y, 0.1f, 0xFFB0A0A0);
                }
                Gfx.Glow(452, 330, 0.7f + flick, 0xFF2050A0);
            } else if (page == 1) {
                Gfx.Glow(320, 112, 1.4f + flick + (float)Math.Sin(f * 0.05) * 0.1f, 0xFF3070A0);
            } else if (page == 2) {
                Gfx.Glow(320, 132, 0.9f + flick, 0xFF3070A0);
                // one ember at a time leaves the Lamp for a village
                int i = f / 120 % 4;
                float p = (f % 120) / 100f;
                if (p <= 1) {
                    float sx = 160, sy = 64, x = sx + (destX[i] - sx) * p, y = sy + (destY[i] - sy) * p - (float)Math.Sin(p * Math.PI) * 26;
                    Gfx.Glow((int)(x * 2), (int)(y * 2), 0.3f + flick, 0xFF2060C0);
                    Gfx.Glow((int)(x * 2), (int)(y * 2), 0.08f, 0xFF90E0FF);
                }
            } else if (page == 3) {
                Gfx.Glow(240, 128, 1.1f + flick * 2, 0xFF2058A0);
            } else {
                Gfx.Glow(320, 148, 1.2f + flick, 0xFF3070A0);
            }
        }
    }

    /// A page between two scenes of the ending (Sea.Between): one of the opening's pictures, and what happened in the meantime.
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
            if (shown >= letters && !Over) Gfx.Ui(Gfx.Arrow, 616, (picture == 3 ? 30 : 352) + (Game.Frame / 16 & 1) * 2);
        }
    }
}
