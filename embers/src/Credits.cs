// Credits.cs -- the end credits, which roll up over the title picture after the ending and the cast (EndScene in
// Scenes.cs, Cast.cs). One string a line, "" for an empty one; the first line is drawn in gold, and so is a line that
// begins with "*", which says what the names under it did. The languages need not have the same number of lines, and
// nothing else needs changing when a line is added or removed: the roll goes on until the last line has come up. The
// BIOS font is cp1252.
using static Qasira.Lang;

namespace Qasira
{
    public static class Credits
    {
        static readonly string[] en = {
            "EMBERS OF QASIRA",
            "",
            "",
            "*Creative Director",
            "Matthew Haas",
            "",
            "*Story Editor",
            "Matthew Haas",
            "",
            "*Programming and Debugging",
            "Matthew Haas, with the use of Claude Opus",
            "Carra, with the use of OpenAI Codex",
            "",
            "*Graphics Enhancement",
            "Carra",
            "",
            "*Spanish Dialog Enhancement",
            "Carra",
            "",
            "*Gameplay Consultant",
            "Carra",
            "",
            "*Play Testers",
            "Matthew Haas",
            "Carra",
            "",
            "*Creator of the Vircon32 fantasy console",
            "Carra",
            "",
            "",
            "*Written in C#",
            "for v32csharp, the C# compiler",
            "for the Vircon32 fantasy console,",
            "and built with v32cc, v32opt and v32as",
            "",
            "*Music",
            "is all notes, played by V32SYNTH",
            "\"Town\" was first heard in Hullabahue",
            "",
            "",
            "Thank you for playing.",
        };

        static readonly string[] es = {
            "EMBERS OF QASIRA",
            "",
            "",
            "*Director creativo",
            "Matthew Haas",
            "",
            "*Editor de la historia",
            "Matthew Haas",
            "",
            "*Programación y depuración",
            "Matthew Haas, con el uso de Claude Opus",
            "Carra, con el uso de OpenAI Codex",
            "",
            "*Mejora de los gráficos",
            "Carra",
            "",
            "*Mejora de los diálogos en español",
            "Carra",
            "",
            "*Consultor de jugabilidad",
            "Carra",
            "",
            "*Probadores",
            "Matthew Haas",
            "Carra",
            "",
            "*Creador de la consola de fantasía Vircon32",
            "Carra",
            "",
            "",
            "*Escrito en C#",
            "para v32csharp, el compilador de C#",
            "para la consola de fantasía Vircon32,",
            "y construido con v32cc, v32opt y v32as",
            "",
            "*La música",
            "son notas que toca V32SYNTH",
            "\"Town\" sonó primero en Hullabahue",
            "",
            "",
            "Gracias por jugar.",
        };

        static readonly string[] fr = {
            "EMBERS OF QASIRA",
            "",
            "",
            "*Directeur créatif",
            "Matthew Haas",
            "",
            "*Direction du scénario",
            "Matthew Haas",
            "",
            "*Programmation et débogage",
            "Matthew Haas, avec l'aide de Claude Opus",
            "Carra, avec l'aide d'OpenAI Codex",
            "",
            "*Amélioration des graphismes",
            "Carra",
            "",
            "*Amélioration des dialogues espagnols",
            "Carra",
            "",
            "*Consultant en jouabilité",
            "Carra",
            "",
            "*Testeurs",
            "Matthew Haas",
            "Carra",
            "",
            "*Créateur de la console fantasy Vircon32",
            "Carra",
            "",
            "",
            "*Écrit en C#",
            "pour v32csharp, le compilateur C#",
            "de la console fantasy Vircon32,",
            "et construit avec v32cc, v32opt et v32as",
            "",
            "*La musique",
            "n'est que des notes, jouées par V32SYNTH",
            "« Town » vient de Hullabahue",
            "",
            "",
            "Merci d'avoir joué.",
        };

        /// What burns in the title picture behind the roll: the Lamp's tower over the gate.
        public static void Lights()
        {
            Gfx.Glow(320, 148, 1.3f + (Game.Frame / 5 % 3) * 0.05f, 0xFF40A0F0);
            Gfx.Glow(320, 148, 4f, 0xFF204060);
        }

        /// The lines in the language being played.
        public static string[] Lines => Now == 0 ? en : Now == 1 ? es : fr;
    }
}
