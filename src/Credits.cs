// Credits.cs -- the end credits, which roll up over the title picture after the ending (EndScene in
// Scenes.cs). One string a line, "" for an empty one; the first line is drawn in gold. The two
// languages need not have the same number of lines, and nothing else needs changing when a line is
// added or removed: the roll goes on until the last line has come up. The BIOS font is cp1252.
using static Qasira.Lang;

namespace Qasira
{
    public static class Credits
    {
        static readonly string[] en = {
            "EMBERS OF QASIRA",
            "",
            "",
            "written in C# for the Vircon32",
            "with v32cs, v32cc, v32opt and v32as",
            "",
            "",
            "Graphics Touch-up Director",
            "Carra",
            "",
            "",
            "the music is notes, played by V32SYNTH",
            "\"Town\" was first heard in Hullabahue",
            "",
            "",
            "Special thanks to Carra,",
            "for creating the Vircon32",
            "",
            "",
            "Thank you for playing.",
        };

        static readonly string[] es = {
            "EMBERS OF QASIRA",
            "",
            "",
            "escrito en C# para la Vircon32",
            "con v32cs, v32cc, v32opt y v32as",
            "",
            "",
            "Director de Retoque Gráfico",
            "Carra",
            "",
            "",
            "la música son notas que toca V32SYNTH",
            "\"Town\" sonó primero en Hullabahue",
            "",
            "",
            "Un agradecimiento especial a Carra,",
            "por crear la Vircon32",
            "",
            "",
            "Gracias por jugar.",
        };

        /// The lines in the language being played.
        public static string[] Lines => Es ? es : en;
    }
}
