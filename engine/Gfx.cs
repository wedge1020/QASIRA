// Gfx.cs -- regions of the textures, tiles, windows, gauges and text: what both games draw with. Each game adds the pictures only it
// has in its own src/Pictures.cs, the other half of this class: OwnRegions, OwnFace, OwnTool.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    public static partial class Gfx
    {
        // TilesTex: a raised gate spans its two existing tiles.
        public const int OpenGate = 512;

        // ActorsTex: region numbers
        public const int People = 0, Small = 240, Big = 300, Boss = 320;
        public const int People3 = 330;         // six rows more, up to 449; a game's own begin at 450
        // Actors2Tex: region numbers
        public const int People2 = 0, Small2 = 80, Big2 = 110, Boss2 = 118, Port2 = 130, Tool = 134, Icon2 = 146, Btn = 154, Beaten = 156,
            Tool2 = 158,                        // four more tools, after the twelve of Tool
            Boss3 = 162, Small3 = 166, Loom = 172;                // a game's own begin at 176
        // UiTex: region numbers
        public const int Port = 0, Slash = 10, Bolt = 14, Fire = 18, Ice = 22, Spark = 26, Heal = 30, Smoke = 34, Shield = 38,
            Win = 40, Hand = 50, Arrow = 51, Shadow = 52, BigShadow = 53, Coin = 54, Heart = 56, Orb = 57, Emote = 58,
            Ember = 62, Logo = 64, Icon = 66;                            // a game's own begin at 80

        public const int Ink = 0xFFE8F4FF;          // warm white, for text
        public const int InactiveFoeAlpha = 0x4D000000; // 30% opacity, rounded to the nearest byte
        public const int Dim = 0xFFB09890;
        public const int GoldInk = 0xFF6CDCFC;
        public const int RedInk = 0xFF6E78F0;
        public const int GreenInk = 0xFF7EE0A8;
        public const int BlueInk = 0xFFF8C890;

        public static void Init()
        {
            Video.SelectTexture(TilesTex);
            Video.DefineRegionMatrix(0, 0, 0, 31, 31, 0, 0, 32, 16, 0);
            Matrix(OpenGate, T.GATEO % 32 * 32, T.GATEO / 32 * 32, 32, 64, 0, 62, 1, 1);

            Video.SelectTexture(ActorsTex);
            Matrix(People, S.PEOPLE_X, S.PEOPLE_Y, S.PEOPLE_W, S.PEOPLE_H, S.PEOPLE_W / 2, S.PEOPLE_H - 4, 20, 11);
            Matrix(Small, S.SMALL_X, S.SMALL_Y, S.SMALL_W, S.SMALL_H, S.SMALL_W / 2, S.SMALL_H - 4, 6, 7);
            Matrix(Big, S.BIG_X, S.BIG_Y, S.BIG_W, S.BIG_H, S.BIG_W / 2, S.BIG_H - 4, 4, 3);
            Matrix(People3, 0, 704, S.PEOPLE_W, S.PEOPLE_H, S.PEOPLE_W / 2, S.PEOPLE_H - 4, 20, 6);
            Matrix(Boss, S.BOSS_X, S.BOSS_Y, S.BOSS_W, S.BOSS_H, S.BOSS_W / 2, S.BOSS_H - 10, 4, 1);

            Video.SelectTexture(Actors2Tex);
            Matrix(People2, S2.PEOPLE_X, S2.PEOPLE_Y, S2.PEOPLE_W, S2.PEOPLE_H, S2.PEOPLE_W / 2, S2.PEOPLE_H - 4, 20, 4);
            Matrix(Small2, S2.SMALL_X, S2.SMALL_Y, S2.SMALL_W, S2.SMALL_H, S2.SMALL_W / 2, S2.SMALL_H - 4, 6, 5);
            Matrix(Big2, S2.BIG_X, S2.BIG_Y, S2.BIG_W, S2.BIG_H, S2.BIG_W / 2, S2.BIG_H - 4, 4, 2);
            Matrix(Boss2, S2.BOSS_X, S2.BOSS_Y, S2.BOSS_W, S2.BOSS_H, S2.BOSS_W / 2, S2.BOSS_H - 10, 4, 3);
            Matrix(Port2, S2.PORT_X, S2.PORT_Y, 96, 96, 0, 0, 4, 1);
            Matrix(Tool, S2.TOOL_X, S2.TOOL_Y, 32, 32, 16, 16, 12, 1);
            Matrix(Icon2, S2.ICON_X, S2.ICON_Y, 16, 16, 0, 0, 8, 1);
            Matrix(Beaten, S2.BEATEN_X, S2.BEATEN_Y, S2.BIG_W, S2.BIG_H, S2.BIG_W / 2, S2.BIG_H - 4, 2, 1);
            Matrix(Btn, S2.BTN_X, S2.BTN_Y, 32, 32, 16, 16, 2, 1);
            Matrix(Tool2, ToolsX2, ToolsY2, 32, 32, 16, 16, 4, 1);
            Matrix(Boss3, 0, 832, 160, 160, 80, 150, 4, 1);
            Matrix(Small3, 640, 832, 48, 48, 24, 44, 6, 1);
            Matrix(Loom, 640, 896, 96, 96, 48, 92, 1, 1);

            Video.SelectTexture(UiTex);
            Matrix(Port, S.PORT_X, S.PORT_Y, 96, 96, 0, 0, 4, 2);
            Matrix(Slash, S.SLASH_X, S.SLASH_Y, 48, 48, 24, 24, 3, 1);
            Matrix(Bolt, S.BOLT_X, S.BOLT_Y, 48, 48, 24, 24, 2, 1);
            Matrix(Fire, S.FIRE_X, S.FIRE_Y, 48, 48, 24, 40, 4, 1);
            Matrix(Ice, S.ICE_X, S.ICE_Y, 48, 48, 24, 40, 4, 1);
            Matrix(Spark, S.SPARK_X, S.SPARK_Y, 48, 48, 24, 40, 4, 1);
            Matrix(Heal, S.HEAL_X, S.HEAL_Y, 48, 48, 24, 40, 4, 1);
            Matrix(Smoke, S.SMOKE_X, S.SMOKE_Y, 48, 48, 24, 36, 4, 1);
            Matrix(Shield, S.GUARDFX_X, S.GUARDFX_Y, 48, 48, 24, 40, 1, 1);
            Matrix(Win, S.WINDOW_X, S.WINDOW_Y, 16, 16, 0, 0, 3, 3);
            Matrix(Hand, S.HAND_X, S.HAND_Y, 32, 32, 28, 16, 1, 1);
            Matrix(Arrow, S.ARROW_X, S.ARROW_Y, 32, 32, 16, 30, 1, 1);
            Matrix(Shadow, S.SHADOW_X, S.SHADOW_Y, 32, 16, 16, 8, 1, 1);
            Matrix(BigShadow, S.BIGSHADOW_X, S.BIGSHADOW_Y, 80, 32, 40, 16, 1, 1);
            Matrix(Coin, S.COIN_X, S.COIN_Y, 16, 16, 8, 8, 2, 1);
            Matrix(Heart, S.HEART_X, S.HEART_Y, 16, 16, 0, 0, 1, 1);
            Matrix(Orb, S.ORB_X, S.ORB_Y, 16, 16, 0, 0, 1, 1);
            Matrix(Emote, S.EMO_EXCL_X, S.EMO_EXCL_Y, 32, 32, 16, 30, 1, 1);
            Matrix(Emote + 1, S.EMO_QUES_X, S.EMO_QUES_Y, 32, 32, 16, 30, 1, 1);
            Matrix(Emote + 2, S.EMO_HEART_X, S.EMO_HEART_Y, 32, 32, 16, 30, 1, 1);
            Matrix(Emote + 3, S.EMO_DOTS_X, S.EMO_DOTS_Y, 32, 32, 16, 30, 1, 1);
            Matrix(Ember, S.EMBER_X, S.EMBER_Y, 32, 32, 16, 16, 2, 1);
            Matrix(Logo, S.LOGO_X, S.LOGO_Y, S.LOGO_W, S.LOGO_H, S.LOGO_W / 2, 0, 1, 1);
            Matrix(Icon, S.ICON_SWORD_X, S.ICON_SWORD_Y, 16, 16, 0, 0, 8, 1);

            Video.SelectTexture(TitleTex);
            Video.SelectRegion(0);
            Video.DefineRegionTopLeft(0, 0, 639, 359);
            Video.SelectTexture(GlowTex);
            Video.SelectRegion(0);
            Video.DefineRegionCenter(0, 0, 127, 127);
            OwnRegions();
        }

        static void Matrix(int first, int x, int y, int w, int h, int hx, int hy, int across, int down)
        {
            Video.DefineRegionMatrix(first, x, y, x + w - 1, y + h - 1, x + hx, y + hy, across, down, 0);
        }

        // ---- animated tiles: the region of the first frame is pointed at the other frame's pixels,
        // so the maps never change
        static int tileFrame = -1;

        static void Point(int region, int tile)
        {
            int x = tile % 32 * 32, y = tile / 32 * 32;
            Video.SelectRegion(region);
            Video.DefineRegionTopLeft(x, y, x + 31, y + 31);
        }

        static void Row(int region, int tile, int count)
        {
            for (int i = 0; i < count; i++) Point(region + i, tile + i);
        }

        public static void Animate()
        {
            int f = Game.Frame / 10;
            if (f == tileFrame) return;
            tileFrame = f;
            Video.SelectTexture(TilesTex);
            int fast = f & 1;
            Point(T.BRAZ_L, T.BRAZ_L + fast);
            Point(T.TORCH, T.TORCH + fast);
            Point(T.SAVE, T.SAVE + (f / 2 & 1));
            if (f % 3 == 0) {
                int slow = f / 3 & 1;
                Row(T.WATER_A, slow == 0 ? T.WATER_A : T.WATER_B, 16);
                Row(T.DWATER_A, slow == 0 ? T.DWATER_A : T.DWATER_B, 16);
                for (int i = 0; i < 3; i++) Row(T.FOUNT + i * 32, (slow == 0 ? T.FOUNT : T.FOUNT2) + i * 32, 3);
            }
        }

        // ---- pieces
        /// How large Actor and Actor2 draw: 1, but for the cast (Cast.cs).
        public static int Size = 1;

        public static void Actor(int region, int x, int y)
        {
            Video.SelectTexture(ActorsTex);
            Video.SelectRegion(region);
            if (Size == 1) Video.DrawRegionAt(x, y);
            else { Video.SetDrawingScale(Size, Size); Video.DrawRegionZoomedAt(x, y); }
        }

        public static void Actor2(int region, int x, int y)
        {
            Video.SelectTexture(Actors2Tex);
            Video.SelectRegion(region);
            if (Size == 1) Video.DrawRegionAt(x, y);
            else { Video.SetDrawingScale(Size, Size); Video.DrawRegionZoomedAt(x, y); }
        }

        /// Selects a portrait's picture: 0 to 7 in UiTex, 20 to 39 in Actors2Tex, the others are the game's own.
        static void Face(int p)
        {
            if (p < 8) { Video.SelectTexture(UiTex); Video.SelectRegion(Port + p); }
            else if (p >= 20 && p < 40) { Video.SelectTexture(Actors2Tex); Video.SelectRegion(Port2 + p - 20); }
            else OwnFace(p);
        }

        public static void Portrait(int p, int x, int y)
        {
            Face(p);
            Video.DrawRegionAt(x, y);
        }

        /// Where the pictures of Tool2 are in Actors2Tex (screen pixels).
        public const int ToolsX2 = 640, ToolsY2 = 576;

        /// A tool's picture: 0 to 11 the first twelve (Quest.Icon), 12 to 15 the four after them, 16 and up the game's own.
        public static void ToolIcon(int i, int x, int y)
        {
            if (i < 16) Actor2(i < 12 ? Tool + i : Tool2 + i - 12, x, y);
            else OwnTool(i, x, y);
        }

        /// A portrait made smaller, for the party pages.
        public static void PortraitZoom(int p, int x, int y, float s)
        {
            Face(p);
            Video.SetDrawingScale(s, s);
            Video.DrawRegionZoomedAt(x, y);
        }

        /// The icon of something in the bag or the shop.
        public static void ItemIcon(int icon, int x, int y)
        {
            if (icon >= 8) Actor2(Icon2 + icon - 8, x, y);
            else Ui(Icon + icon, x, y);
        }

        public static void Ui(int region, int x, int y)
        {
            Video.SelectTexture(UiTex);
            Video.SelectRegion(region);
            Video.DrawRegionAt(x, y);
        }

        /// One of UiTex in another color: the picture's own colors, multiplied.
        public static void UiTinted(int region, int x, int y, int color)
        {
            Video.SetMultiplyColor(color);
            Ui(region, x, y);
            Video.SetMultiplyColor(Color.White);
        }

        public static void UiZoom(int region, int x, int y, float sx, float sy)
        {
            Video.SelectTexture(UiTex);
            Video.SelectRegion(region);
            Video.SetDrawingScale(sx, sy);
            Video.DrawRegionZoomedAt(x, y);
        }

        public static void UiTurned(int region, int x, int y, float angle, float scale)
        {
            Video.SelectTexture(UiTex);
            Video.SelectRegion(region);
            Video.SetDrawingAngle(angle);
            Video.SetDrawingScale(scale, scale);
            Video.DrawRegionRotozoomedAt(x, y);
        }

        /// A pool of light, added to what is there.
        public static void Glow(int x, int y, float size, int color)
        {
            Video.SetBlendingMode(Blending.Add);
            Video.SetMultiplyColor(color);
            Video.SelectTexture(GlowTex);
            Video.SelectRegion(0);
            Video.SetDrawingScale(size, size);
            Video.DrawRegionZoomedAt(x, y);
            Video.SetMultiplyColor(Color.White);
            Video.SetBlendingMode(Blending.Alpha);
        }

        public static void Window(int x, int y, int w, int h)
        {
            float mw = (w - 32) / 16f, mh = (h - 32) / 16f;
            UiZoom(Win + 4, x + 16, y + 16, mw, mh);
            UiZoom(Win + 1, x + 16, y, mw, 1);
            UiZoom(Win + 7, x + 16, y + h - 16, mw, 1);
            UiZoom(Win + 3, x, y + 16, 1, mh);
            UiZoom(Win + 5, x + w - 16, y + 16, 1, mh);
            Ui(Win, x, y);
            Ui(Win + 2, x + w - 16, y);
            Ui(Win + 6, x, y + h - 16);
            Ui(Win + 8, x + w - 16, y + h - 16);
        }

        public static void Text(int x, int y, string s, int color)
        {
            Video.SetMultiplyColor(0xFF281018);
            Video.Print(x + 2, y + 2, s);
            Video.SetMultiplyColor(color);
            Video.Print(x, y, s);
            Video.SetMultiplyColor(Color.White);
        }

        public static void Text(int x, int y, string s) => Text(x, y, s, Ink);

        public static void Centered(int x, int y, string s, int color) => Text(x - s.Length * 5, y, s, color);

        public static void Gauge(int x, int y, int w, int h, float part, int color)
        {
            if (part < 0) part = 0;
            if (part > 1) part = 1;
            Video.FillRect(x - 2, y - 2, w + 4, h + 4, 0xFF281018);
            Video.FillRect(x, y, w, h, 0xFF583840);
            int n = (int)(w * part);
            if (n > 0) Video.FillRect(x, y, n, h, color);
        }
    }

#if PERF
    /// A frame's cost in the corner (-DPERF).
    static class Perf
    {
        static int worst, shown, n;
        public static void Draw()
        {
            int c = Time.CycleCounter();
            if (c > worst) worst = c;
            if (++n % 60 == 0) { shown = worst; worst = 0; }
            Video.Print(440, 340, $"cpu {shown / 2500,3}% gc {v32.GCCount()}");
        }
    }
#endif
}
