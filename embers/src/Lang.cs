// Lang.cs -- the game's languages. Every text is written once in each, side by side, where it is used:
// Tr("The gate", "La puerta", "La porte"). The title screen chooses, and the save file remembers.
// French is written with ordinary spaces before ! ? : ; and inside its quotation marks; Gap keeps lines from
// being broken there.
namespace Qasira
{
    public static class Lang
    {
        public const int Count = 3;
        public static int Now;                  // 0 English, 1 Spanish, 2 French: the rows of the tables of names, too
        public static bool Es => Now == 1;
        public static bool Fr => Now == 2;
        public static string Tr(string en, string es, string fr) => Now == 0 ? en : Now == 1 ? es : fr;

        /// On to the next language (by: 1), or back to the one before (-1).
        public static void Turn(int by) { Now = (Now + by + Count) % Count; }

        /// Is there a space at i where a line may end? (tests/textcheck.py has the same rule)
        public static bool Gap(string s, int i)
        {
            if (s[i] != ' ') return false;
            if (i > 0 && s[i - 1] == '«') return false;
            if (i + 1 >= s.Length) return true;
            char c = s[i + 1];
            return c != '!' && c != '?' && c != ':' && c != ';' && c != '»';
        }
    }
}
