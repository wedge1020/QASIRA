// Pictures.cs -- the pictures that only this game has: the other half of ../engine/Gfx.cs, which calls the three methods below.
using Vircon32;

namespace Qasira
{
    public static partial class Gfx
    {
        // CastTex (art/stand_ins.py): the people of this story, 20 cells a row, and their faces
        public const int CastRows = 10, CastPort = 240, Abed = 248, Glassware = 249;

        static void OwnRegions()
        {
            Video.SelectTexture(CastTex);
            Matrix(0, 0, 0, 32, 48, 16, 44, 20, CastRows);
            Matrix(CastPort, 640, 0, 96, 96, 0, 0, 4, 2);
            Matrix(Abed, 640, 192, 32, 64, 16, 60, 1, 1);
            Matrix(Glassware, 680, 192, 48, 24, 24, 20, 1, 1);
        }

        /// One of ActorsTex, larger.
        public static void ActorBig(int region, int x, int y, float size)
        {
            Video.SelectTexture(ActorsTex);
            Video.SelectRegion(region);
            Video.SetDrawingScale(size, size);
            Video.DrawRegionZoomedAt(x, y);
        }

        public static void ActorC(int region, int x, int y)
        {
            Video.SelectTexture(CastTex);
            Video.SelectRegion(region);
            Video.DrawRegionAt(x, y);
        }

        /// Portraits 40 and up: the people of this story.
        static void OwnFace(int p)
        {
            Video.SelectTexture(CastTex);
            Video.SelectRegion(CastPort + p - 40);
        }

        /// The face on a page of the menu: the ordinary portrait, a little smaller.
        public static void MenuPortrait(Hero h, int x, int y) { PortraitZoom(h.Portrait, x, y, 0.81f); }

        /// Tool 16: a flame, carried.
        static void OwnTool(int i, int x, int y) => Ui(Ember + (Game.Frame / 8 & 1), x, y);
    }
}
