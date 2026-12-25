// Pictures.cs -- the pictures that only this game has: the other half of ../engine/Gfx.cs, which calls the three methods below.
using Vircon32;

namespace Qasira
{
    public static partial class Gfx
    {
        // TilesTex: a second region over the two existing open-gate tiles.
        public const int CisternGate = 512;

        // ActorsTex: people of Marsa (12 cells each), foes of the deep (art/sea_art.py)
        public const int People4 = 450, Small4 = 486;
        // Actors2Tex: the Weeper, and the oil's tools (art/sea_art.py)
        public const int Boss4 = 176, Tool3 = 180, MenuPort = 184;
        // UiTex: Number One's portrait
        public const int PortOne = 80;

        static void OwnRegions()
        {
            Video.SelectTexture(TilesTex);
            Matrix(CisternGate, T.GATEO % 32 * 32, T.GATEO / 32 * 32, 32, 64, 0, 62, 1, 1);
            Video.SelectTexture(ActorsTex);
            Matrix(People4, 640, 576, S.PEOPLE_W, S.PEOPLE_H, S.PEOPLE_W / 2, S.PEOPLE_H - 4, 12, 3);
            Matrix(Small4, 640, 720, 48, 48, 24, 44, 6, 3);
            Video.SelectTexture(Actors2Tex);
            Matrix(Boss4, 640, 608, 192, 112, 96, 104, 2, 2);
            Matrix(Tool3, 768, 576, 32, 32, 16, 16, 4, 1);
            Matrix(MenuPort, 640, 480, 39, 39, 0, 0, 5, 1);
            Video.SelectTexture(UiTex);
            Matrix(PortOne, 400, 288, 96, 96, 0, 0, 1, 1);
            // the map page (Atlas.cs): 0 the empty sheet, 1 a strip of the drawn one, 2 and up the marks
            Video.SelectTexture(MapTex);
            Video.SelectRegion(0);
            Video.DefineRegionTopLeft(0, 0, 479, 219);
            Matrix(2, 480, 0, 20, 20, 10, 10, 1, 10);
        }

        /// Menu portraits in hero ID order, drawn at two screen pixels per art pixel.
        public static void MenuPortrait(Hero hero, int x, int y)
        {
            Video.SelectTexture(Actors2Tex);
            Video.SelectRegion(MenuPort + hero.Id);
            Video.SetDrawingScale(2, 2);
            Video.DrawRegionZoomedAt(x, y);
        }

        /// Portrait 8: Number One.
        static void OwnFace(int p)
        {
            Video.SelectTexture(UiTex);
            Video.SelectRegion(PortOne);
        }

        /// Tools 16 and up: the small lamp, the tear.
        static void OwnTool(int i, int x, int y) => Actor2(Tool3 + i - 16, x, y);
    }
}
