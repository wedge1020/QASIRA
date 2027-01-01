// Pictures.cs -- the pictures that only this game has: the other half of ../engine/Gfx.cs, which calls the three methods below.
using Vircon32;

namespace Qasira
{
    public static partial class Gfx
    {
        // ActorsTex: people of Marsa (12 walking cells each), foes of the deep, and Marsa's cheers
        public const int People4 = 450, Small4 = 486, People4Cheer = 504;
        // Actors2Tex: the Weeper, and the oil's tools (art/sea_art.py)
        public const int Boss4 = 176, Tool3 = 180, MenuPort = 184, CrocFill = 189;     // CrocFill: art/croc_fill.py
        // UiTex: Number One and the innkeepers of Qamar and Marsa
        public const int PortOne = 80, PortQamarKeeper = 81, PortMarsaKeeper = 82;
        public const int QamarKeeperPortrait = 9, MarsaKeeperPortrait = 10;
        // TilesTex: the complete mangrove at the heart of the forest.
        public const int HeartTree = 513;

        static void OwnRegions()
        {
            Video.SelectTexture(TilesTex);
            Matrix(HeartTree, T.MANGRO % 32 * 32, T.MANGRO / 32 * 32, 96, 96, 48, 95, 1, 1);
            Video.SelectTexture(ActorsTex);
            Matrix(People4, 640, 576, S.PEOPLE_W, S.PEOPLE_H, S.PEOPLE_W / 2, S.PEOPLE_H - 4, 12, 3);
            Matrix(Small4, 640, 720, 48, 48, 24, 44, 6, 3);
            Matrix(People4Cheer, 640, 864, S.PEOPLE_W, S.PEOPLE_H, S.PEOPLE_W / 2, S.PEOPLE_H - 4, 3, 1);
            PronePoses(People, 0, 0, 11);
            PronePoses(People3, 704, 720, 6);
            Video.SelectTexture(Actors2Tex);
            PronePoses(People2, 0, 0, S2.PEOPLE_ROWS);
            Matrix(Boss4, 640, 608, 192, 112, 96, 104, 2, 2);
            Matrix(Tool3, 768, 576, 32, 32, 16, 16, 4, 1);
            Matrix(CrocFill, 320, 272, 80, 80, 40, 76, 4, 1);
            Matrix(MenuPort, 640, 480, 39, 39, 0, 0, 5, 1);
            Video.SelectTexture(UiTex);
            Matrix(PortOne, 400, 288, 96, 96, 0, 0, 1, 1);
            Matrix(PortQamarKeeper, 400, 384, 96, 96, 0, 0, 1, 1);
            Matrix(PortMarsaKeeper, 400, 192, 96, 96, 0, 0, 1, 1);
            // the map page (Atlas.cs): 0 the empty sheet, 1 a strip of the drawn one, 2 and up the marks
            Video.SelectTexture(MapTex);
            Video.SelectRegion(0);
            Video.DefineRegionTopLeft(0, 0, 479, 219);
            Matrix(2, 480, 0, 20, 20, 10, 10, 1, 10);
        }

        // The last two poses keep their IDs. The prone pose is wider, and the
        // celebration goes in a spare column beyond the neighboring sprites.
        static void PronePoses(int first, int y, int cheerY, int rows)
        {
            for (int row = 0; row < rows; row++) {
                int region = first + row * S.PEOPLE_CELLS;
                Matrix(region + S.PC_KO, 576, y + row * 48 + 12, 48, 36, 24, 32, 1, 1);
                Matrix(region + S.PC_CHEER, 960, cheerY + row * 48, 32, 48, 16, 44, 1, 1);
            }
        }

        /// Menu portraits in hero ID order, drawn at two screen pixels per art pixel.
        public static void MenuPortrait(Hero hero, int x, int y)
        {
            Video.SelectTexture(Actors2Tex);
            Video.SelectRegion(MenuPort + hero.Id);
            Video.SetDrawingScale(2, 2);
            Video.DrawRegionZoomedAt(x, y);
        }

        public static void Actor2Mirrored(int region, int x, int y)
        {
            Video.SelectTexture(Actors2Tex);
            Video.SelectRegion(region);
            Video.SetDrawingScale(-Size, Size);
            // Negative X scale adds one screen pixel to the draw point.
            Video.DrawRegionZoomedAt(x - 1, y);
        }

        /// Embers-specific dialogue portraits.
        static void OwnFace(int p)
        {
            Video.SelectTexture(UiTex);
            Video.SelectRegion(p switch {
                QamarKeeperPortrait => PortQamarKeeper,
                MarsaKeeperPortrait => PortMarsaKeeper,
                _ => PortOne,
            });
        }

        /// Tools 16 and up: the small lamp, the tear.
        static void OwnTool(int i, int x, int y) => Actor2(Tool3 + i - 16, x, y);
    }
}
