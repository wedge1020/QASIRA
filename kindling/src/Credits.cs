// Credits.cs -- the end credits, which roll up over the title picture after the last chapter there is (EndScene in
// Scenes.cs). One string a line, "" for an empty one; the first line is drawn in gold, and so is a line that
// begins with "*", which says what the names under it did. The languages need not have the same number of lines, and
// nothing else needs changing when a line is added or removed: the roll goes on until the last line has come up. The
// BIOS font is cp1252.
using static Qasira.Lang;

namespace Qasira
{
    public static class Credits
    {
        static readonly string[] en = {
            "KINDLING OF QASIRA",
            "Before the Lamp",
            "",
            "",
            "*Creative Director",
            "Matthew Haas",
            "",
            "*Story Editor",
            "Matthew Haas",
            "",
            "*From EMBERS OF QASIRA",
            "the pictures, the engine and the battles",
            "",
            "*Creator of the Vircon32 fantasy console",
            "Carra",
            "",
            "*Written in C#",
            "for v32csharp, the C# compiler",
            "for the Vircon32 fantasy console,",
            "and built with v32cc, v32opt and v32as",
            "",
            "*Music",
            "is all notes, played by V32SYNTH",
            "",
            "",
            "End of chapter three. Thank you for playing.",
        };

        static readonly string[] es = {
            "KINDLING OF QASIRA",
            "Before the Lamp",
            "",
            "",
            "*Director creativo",
            "Matthew Haas",
            "",
            "*Editor de la historia",
            "Matthew Haas",
            "",
            "*De EMBERS OF QASIRA",
            "los dibujos, el motor y los combates",
            "",
            "*Creador de la consola de fantasía Vircon32",
            "Carra",
            "",
            "*Escrito en C#",
            "para v32csharp, el compilador de C#",
            "para la consola de fantasía Vircon32,",
            "y construido con v32cc, v32opt y v32as",
            "",
            "*La música",
            "son notas que toca V32SYNTH",
            "",
            "",
            "Fin del capítulo tres. Gracias por jugar.",
        };

        static readonly string[] fr = {
            "KINDLING OF QASIRA",
            "Before the Lamp",
            "",
            "",
            "*Directeur créatif",
            "Matthew Haas",
            "",
            "*Direction du scénario",
            "Matthew Haas",
            "",
            "*Tirés de EMBERS OF QASIRA",
            "les images, le moteur et les combats",
            "",
            "*Créateur de la console fantasy Vircon32",
            "Carra",
            "",
            "*Écrit en C#",
            "pour v32csharp, le compilateur C#",
            "de la console fantasy Vircon32,",
            "et construit avec v32cc, v32opt et v32as",
            "",
            "*La musique",
            "n'est que des notes, jouées par V32SYNTH",
            "",
            "",
            "Fin du chapitre trois. Merci d'avoir joué.",
        };

        /// What burns in the title picture behind the roll: nothing, before the Lamp.
        public static void Lights() { }

        /// The lines in the language being played.
        public static string[] Lines => Now == 0 ? en : Now == 1 ? es : fr;
    }
}
