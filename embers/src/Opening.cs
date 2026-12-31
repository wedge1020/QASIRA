// Opening.cs -- the pages of the opening vignette: the story of the lamps of Qasira, in five pictures
// (art/vignette.py's gfx/story.png).
// The other half of ../engine/Vignette.cs, which shows them.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class VignetteScene
    {
        /// How many pages; the one with its text at the bottom, because the top of its picture is needed.
        const int Pages = 5;
        public const int LowPage = 3;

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

        /// Where the story begins, after the last page.
        static Scene FirstScene() => new Field("town", 21, 12, Dir.Up);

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
}
