// Atlas.cs -- the map page. This story has no painted map of the land yet (Embers' src/Atlas.cs): the page is always the one of
// ../engine/Floors.cs, for the town and the dunes too, drawn from the map itself. This is all that the engine asks of an Atlas.
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    public static class Atlas
    {
        /// Is there a map of the land to go over to, with A?
        public const bool Land = false;

        public static void Open(Field f) { Floors.Open(f); }
        public static void Update() { Floors.Update(); }
        public static void Draw() { Floors.Draw(); }

        /// The party's mark, and its line of the legend.
        public static void Here(int x, int y)
        {
            int r = 3 + (Game.Frame / 16 & 1);
            Video.FillRect(x - r - 1, y - r - 1, r * 2 + 3, r * 2 + 3, Color.RGB(30, 16, 20));
            Video.FillRect(x - r, y - r, r * 2 + 1, r * 2 + 1, Color.White);
        }
        public static void Legend(int y, string s)
        {
            Here(538, y + 10);
            Gfx.Text(550, y, s, Gfx.Dim);
        }

        // nothing of the land is kept, in memory or in the save
        public static void Look(string map, int x, int y) { }
        public static void Clear() { }
        public static void Save(List<int> d) { }
        public static int Load(int[] d, int at) => at;
    }
}
