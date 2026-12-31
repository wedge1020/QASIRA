// Opening.cs -- the pages of the opening vignette: the evenings before the Great Lamp, in four pictures
// (gfx/prologue.png: stand-ins, cut from QASIRA's story.png).
// The other half of ../engine/Vignette.cs, which shows them.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class VignetteScene
    {
        /// How many pages; the one with its text at the bottom, because the top of its picture is needed.
        const int Pages = 4;
        public const int LowPage = 2;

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

        /// Where the story begins, after the last page.
        static Scene FirstScene() => Story.Begin();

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
