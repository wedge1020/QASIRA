// Lang.cs -- the game's two languages. Every text is written once in each, side by side, where it
// is used: Tr("The gate", "La puerta"). The title screen chooses, and the save file remembers.
namespace Qasira
{
    public static class Lang
    {
        public static bool Es;
        public static string Tr(string en, string es) => Es ? es : en;
    }
}
