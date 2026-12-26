// Vignette.cs -- the opening vignette: the evenings before the Great Lamp, in four pictures, between
// the title's New Game and the first scene. A shows all of a page's text, then turns the page;
// a page also turns by itself 16 seconds after its text is shown (Wait), the last one too.
// START skips to the game.
// The pictures are gfx/prologue.png: 320x180 each, drawn at 2x (stand-ins, cut from QASIRA's story.png).
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public class VignetteScene : Scene
    {
        const int Pages = 4, Width = 56, Line = 24, Wait = 960;     // a page stays 16 seconds once its text is all there
        static readonly string[] en = {
            "Before the Great Lamp, night came to Qasira every evening, and nobody thought to mind. Every house kept a flame of its own.",
            "No two were alike. You could find your way home in the dark by the colour of your own window.",
            "Then the lampwrights came to Nurabad. There were three of them and an apprentice, they mended lamps, and they were always behind.",
            "The King had four hundred lamps, a very long table, and everything else he had ever asked for. That spring, he had started to notice the sunset.",
        };
        static readonly string[] es = {
            "Antes de la Gran Lámpara, la noche llegaba a Qasira cada tarde, y a nadie se le ocurría que eso fuera malo. Cada casa guardaba su propia llama.",
            "No había dos iguales. En la oscuridad, uno encontraba el camino a casa por el color de su propia ventana.",
            "Entonces llegaron a Nurabad los lampareros. Eran tres y un aprendiz, arreglaban lámparas, y siempre iban con retraso.",
            "El Rey tenía cuatrocientas lámparas, una mesa larguísima y todo lo demás que había pedido en su vida. Aquella primavera había empezado a fijarse en la puesta de sol.",
        };
        static readonly string[] fr = {
            "Avant la Grande Lampe, la nuit tombait chaque soir sur Qasira, et personne ne songeait à s'en plaindre. Chaque maison gardait sa propre flamme.",
            "Il n'y en avait pas deux pareilles. Dans le noir, on retrouvait son chemin à la couleur de sa fenêtre.",
            "Puis les lampistes arrivèrent à Nurabad. Ils étaient trois, plus un apprenti, ils réparaient les lampes, et ils étaient toujours en retard.",
            "Le Roi avait quatre cents lampes, une très longue table, et tout ce qu'il avait jamais demandé. Ce printemps-là, il s'était mis à remarquer le coucher du soleil.",
        };

        int page, t, shown;                     // shown: letters of the page's text on screen
        string[] lines = new string[6];
        int lineCount, letters;
        bool leaving;

        public override void Enter()
        {
            Pictures();
            Open(0);
        }

        /// The regions of the pictures (four of the six places are used).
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
            string text = Tr(en[p], es[p], fr[p]);
            lineCount = letters = 0;
            int from = 0;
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
            Game.Go(Story.Begin());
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
            Video.SelectTexture(StoryTex);
            Video.SelectRegion(page);
            Video.SetDrawingScale(2, 2);
            Video.DrawRegionZoomedAt(0, 0);
            Lights();
            // the text: in a dark band over the sky, or under the ledge for the keepers' room
            bool low = page == 2;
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
            string hint = Tr("START: skip", "START: saltar", "START : passer");
            Gfx.Text(630 - hint.Length * 10, low ? 8 : 338, hint, Gfx.Dim);
        }

        // what moves over the pictures: stars, flames, and the embers going home
        void Lights()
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
                Gfx.Glow(272, 304, 1.5f + flick * 2, 0xFF2050A0);
                // the windows on the hills, each with a light of its own
                Gfx.Glow(26, 90, 0.35f + flick, 0xFF2060C0); Gfx.Glow(202, 68, 0.35f, 0xFF60A040);
                Gfx.Glow(470, 48, 0.35f + flick, 0xFFA05030); Gfx.Glow(576, 86, 0.35f, 0xFF7030A0);
            } else if (page == 2) {
                Gfx.Glow(240, 128, 1.1f + flick * 2, 0xFF2058A0);
            }
        }
    }
}
