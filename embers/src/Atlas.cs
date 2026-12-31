// Atlas.cs -- the map page (Start, Map; or Y in the field): the whole land on one sheet, drawn only where the
// party has been, with what is known on it and a mark for where the story goes next.
//   The land is one plane of tiles, 240 by 110: each open map has its place in it (Maps below), so that they meet
// where their ways out do. What was seen is kept in cells of 2 by 2 tiles, and in the save (0x5144).
//   The picture is gfx/map.png, made from the maps themselves by tools/makemap.sh: run it after changing one.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Atlas
    {
        public const int W = 120, H = 55, Cell = 2;     // cells, and a cell's tiles
        static bool[] seen = new bool[W * H];

        // the open maps: where each one's top left tile lies in the land, and its size
        public static readonly string[] Maps = { "town", "dunes", "canyon", "marsh", "graves", "wilds", "hills", "wood", "salt", "qamar", "shore", "marsa" };
        public static readonly int[] X = { 74, 64, 128, 0, 96, 184, 184, 0, 184, 136, 131, 157 }, Y = { 0, 36, 36, 29, 84, 43, 7, 75, 85, 85, 3, 3 };
        static readonly int[] MW = { 44, 64, 56, 64, 36, 56, 56, 56, 56, 48, 26, 26 }, MH = { 36, 48, 42, 46, 26, 42, 36, 35, 25, 25, 30, 30 };

        // the maps under a roof or a hill: the way in to each, on an open one
        static readonly string[] inside = { "inn", "shop", "guild", "cistern", "deep", "tower", "orrery", "inn2", "shop2", "shrine", "pool", "palace", "throne", "mine", "mine3", "mine2", "heart", "inn3", "shop3", "guild2", "loom", "loom2", "veil", "inn4", "shop4", "stair", "black", "seabed" };
        static readonly string[] doorOn = { "town", "town", "town", "dunes", "dunes", "canyon", "canyon", "marsh", "marsh", "marsh", "marsh", "dunes", "dunes", "hills", "hills", "hills", "wood", "qamar", "qamar", "qamar", "qamar", "qamar", "qamar", "marsa", "marsa", "marsa", "marsa", "marsa" };
        static readonly int[] doorX = { 7, 36, 29, 34, 34, 42, 42, 19, 32, 9, 9, 6, 6, 45, 45, 45, 52, 7, 39, 9, 24, 24, 24, 6, 19, 13, 13, 13 };
        static readonly int[] doorY = { 15, 15, 27, 40, 40, 6, 6, 17, 17, 6, 6, 31, 31, 8, 8, 8, 31, 8, 8, 17, 5, 5, 5, 7, 7, 24, 24, 24 };

        // ---- what has been seen
        public static void Clear()
        {
            seen = new bool[W * H];
            Reveal("town");                     // Rafi grew up there
        }

        static int IndexOf(string map) => Array.IndexOf(Maps, map);

        /// All of one map.
        public static void Reveal(string map)
        {
            int m = IndexOf(map);
            if (m < 0) return;
            for (int y = Y[m] / Cell; y < (Y[m] + MH[m] + 1) / Cell; y++, Game.Breathe())
                for (int x = X[m] / Cell; x < (X[m] + MW[m]) / Cell; x++) seen[y * W + x] = true;
        }

        /// What the party sees from tile (tx, ty) of a map: an oval about as wide as half the screen.
        public static void Look(string map, int tx, int ty)
        {
            int m = IndexOf(map);
            if (m < 0) return;
            int cx = (X[m] + tx) / Cell, cy = (Y[m] + ty) / Cell;
            int x0 = Math.Max(cx - 4, X[m] / Cell), x1 = Math.Min(cx + 4, (X[m] + MW[m] - 1) / Cell);
            int y0 = Math.Max(cy - 3, Y[m] / Cell), y1 = Math.Min(cy + 3, (Y[m] + MH[m] - 1) / Cell);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if ((x - cx) * (x - cx) * 9 + (y - cy) * (y - cy) * 16 <= 150) seen[y * W + x] = true;
        }

        static bool Seen(int wx, int wy) => wx >= 0 && wy >= 0 && wx < W * Cell && wy < H * Cell && seen[wy / Cell * W + wx / Cell];

        /// For a save from before there was a map: the regions the story has been through.
        public static void FromStory()
        {
            Clear();
            if (Party.Is(Flag.KeyTaken)) Reveal("dunes");
            if (Party.Is(Flag.SealStar)) Reveal("canyon");
            if (Party.Is(Flag.SealMoon)) Reveal("marsh");
        }

        public static void Save(List<int> d)
        {
            for (int i = 0; i < seen.Length; i += 32) {
                if (i % 512 == 0) Game.Breathe();
                int bits = 0;
                for (int j = 0; j < 32 && i + j < seen.Length; j++) if (seen[i + j]) bits |= 1 << j;
                d.Add(bits);
            }
        }

        public static int Load(int[] d, int at)
        {
            for (int i = 0; i < seen.Length; i += 32) {
                if (i % 512 == 0) Game.Breathe();
                int bits = d[at++];
                for (int j = 0; j < 32 && i + j < seen.Length; j++) seen[i + j] = (bits >> j & 1) != 0;
            }
            return at;
        }

        public static int Count()
        {
            int n = 0;
            foreach (bool b in seen) if (b) n++;
            return n;
        }

        /// A tile of any map as a tile of the land: under a roof, where its door is.
        static void Place(string map, int tx, int ty, out int wx, out int wy)
        {
            int i = Array.IndexOf(inside, map);
            if (i >= 0) { map = doorOn[i]; tx = doorX[i]; ty = doorY[i]; }
            int m = IndexOf(map);
            wx = X[m] + tx; wy = Y[m] + ty;
        }

        // ---- the places with a name, each known once its spot has been seen
        const int Town = 0, Door = 1, Camp = 2, Grave = 3, Forge = 4, Tree = 5, Star = 6, Unknown = 7, You = 8, Side = 9;
        static readonly string[] placeOn = { "town", "dunes", "dunes", "dunes", "canyon", "canyon", "marsh", "marsh", "graves", "wilds", "hills", "wood", "qamar", "qamar", "marsa", "marsa" };
        static readonly int[] placeX = { 21, 34, 51, 6, 42, 35, 26, 9, 18, 46, 45, 52, 30, 24, 12, 13 }, placeY = { 13, 40, 14, 31, 6, 18, 21, 6, 19, 18, 8, 31, 14, 5, 12, 23 };
        static readonly int[] placeIcon = { Town, Door, Camp, Door, Door, Camp, Town, Door, Grave, Forge, Door, Tree, Town, Door, Town, Door };
        static readonly string[,] placeNames = {
            { "Nurabad", "The Sunken Cistern", "Zahir's camp", "The Buried Palace", "The Star Tower", "Idris's camp", "Reedhaven", "The Moon Shrine",
              "The Lampwrights' Rest", "Bashir's forge", "The Ironroot Mine", "The heart of the Whisperwood", "Qamar", "The House of Looms", "Marsa", "The Drowned Stair" },
            { "Nurabad", "La Cisterna Hundida", "El campamento de Zahir", "El Palacio Enterrado", "La Torre de las Estrellas", "El campamento de Idris", "Juncal", "El Santuario de la Luna",
              "El Descanso de los Lampareros", "La fragua de Bashir", "La Mina de Raíz de Hierro", "El corazón del Bosque Susurrante", "Qamar", "La Casa de los Telares", "Marsa", "La Escalera Hundida" },
            { "Nurabad", "La Citerne Engloutie", "Le camp de Zahir", "Le Palais Enseveli", "La Tour des Étoiles", "Le camp d'Idris", "Roselière", "Le Sanctuaire de la Lune",
              "Le Repos des Lampistes", "La forge de Bashir", "La Mine de Racine-de-Fer", "Le coeur du Bois aux Murmures", "Qamar", "La Maison des Métiers", "Marsa", "L'Escalier Noyé" },
        };

        static void Add(List<int> to, string map, int x, int y)
        {
            Place(map, x, y, out int wx, out int wy);
            to.Add(wx); to.Add(wy);
        }

        /// Where the story goes next (the first), and errands: map, x, y. Quest.Hint says it in words.
        static void Goals(List<int> to)
        {
            if (Party.Is(Flag.LampFailed)) {
                if (!Party.Is(Flag.SamiraJoined)) Add(to, "graves", 18, 19);
                else if (!Party.Is(Flag.MetBashir)) Add(to, "wilds", 46, 18);
                else if (!Party.Is(Flag.StarIron)) Add(to, "mine", 0, 0);
                else if (!Party.Is(Flag.Axe)) Add(to, "wilds", 46, 18);
                else if (!Party.Is(Flag.Heartwood)) Add(to, "heart", 0, 0);
                else if (!Party.Is(Flag.KindlingHome)) Add(to, "town", 21, 7);
                else if (!Party.Is(Flag.MetZaynab)) Add(to, "qamar", 30, 17);
                else if (!Party.Is(Flag.Wick)) Add(to, "loom", 0, 0);
                else if (!Party.Is(Flag.WickHome)) Add(to, "town", 21, 7);
                else if (!Party.Is(Flag.ShadeLamp)) Add(to, "deep", 0, 0);
                else if (!Party.Is(Flag.SeenShore)) Add(to, "salt", 54, 13);
                else if (!Party.Is(Flag.Oil)) Add(to, "marsa", 13, 22);
                else Add(to, "town", 21, 7);
            }
            else if (Party.Is(Flag.ShadeBeaten)) Add(to, "town", 21, 7);
            else if (!Party.Is(Flag.NoorJoined)) Add(to, "town", 23, 8);
            else if (!Party.Is(Flag.KeyTaken)) Add(to, "dunes", 51, 17);
            else if (!Party.Is(Flag.SawDoor) || !Party.Is(Flag.Ram)) Add(to, "cistern", 0, 0);
            else if (!Party.Is(Flag.SealStar)) Add(to, "tower", 0, 0);
            else if (!Party.Is(Flag.SealMoon)) Add(to, "shrine", 0, 0);
            else if (!Party.Is(Flag.SealSun)) Add(to, "palace", 0, 0);
            else Add(to, "cistern", 0, 0);
            if (Party.Is(Flag.CamelBell) && !Party.Is(Flag.BellGiven)) Add(to, "town", 29, 10);
            if (Party.Is(Flag.Figs) && !Party.Is(Flag.FigsDone)) Add(to, "town", 14, 17);
            else if (Party.Is(Flag.FigsAsked) && !Party.Is(Flag.FigsDone)) Add(to, "marsh", 26, 17);
            if (Party.Is(Flag.SealSun) && !Party.Is(Flag.ZahirsEmber)) Add(to, "dunes", 51, 14);
        }

        // ---- the page
        const int Left = 26, Top = 66;          // of the sheet on the screen; a tile is 2 pixels
        static readonly List<int> runs = new List<int>();       // from cell, to cell, row
        static readonly List<int> goals = new List<int>(), marks = new List<int>();     // marks: x, y, icon
        static readonly List<int> known = new List<int>();
        static int hereX, hereY, at;

        /// Works out what to draw, once, when the page is opened (it is too much for every frame).
        public static void Open(Field f)
        {
            at = 0;
            floor = indoors = Floors.Has(f.Map.Name);
            if (floor) Floors.Open(f);
            Game.Breathe();
            runs.Clear(); goals.Clear(); marks.Clear(); known.Clear();
            for (int y = 0; y < H; y++, Game.Breathe()) {
                int from = -1;
                for (int x = 0; x <= W; x++) {
                    bool on = x < W && seen[y * W + x];
                    if (on && from < 0) from = x;
                    if (!on && from >= 0) { runs.Add(from); runs.Add(x - 1); runs.Add(y); from = -1; }
                }
            }
            Place(f.Map.Name, (int)f.Player.X / 32, (int)(f.Player.Y - 4) / 32, out hereX, out hereY);
            for (int i = 0; i < placeOn.Length; i++) {
                Place(placeOn[i], placeX[i], placeY[i], out int wx, out int wy);
                if (Seen(wx, wy)) known.Add(i);
            }
            Game.Breathe();
            Goals(goals);
            for (int i = 0; i < goals.Count; i += 2) {
                int gx = goals[i], gy = goals[i + 1];
                if (Seen(gx, gy)) { marks.Add(gx); marks.Add(gy); marks.Add(i == 0 ? Star : Side); continue; }
                // not found yet: a question mark a little way past the last ground that is known, in its direction
                float dx = gx - hereX, dy = gy - hereY, len = (float)Math.Sqrt(dx * dx + dy * dy) + 0.01f, far = 0;
                while (far < len && Seen((int)(hereX + dx / len * far), (int)(hereY + dy / len * far))) far += 2;
                far = Math.Min(far + 5, len);
                marks.Add((int)(hereX + dx / len * far)); marks.Add((int)(hereY + dy / len * far)); marks.Add(Unknown);
            }
            Game.Breathe(220000);
        }

        /// Is there a map of the land to go over to, with A?
        public const bool Land = true;
        static bool floor, indoors;             // the labyrinth's own map is shown; there is one

        public static void Update()
        {
            if (indoors && Pad.Ok) { floor = !floor; Synth.Sfx(Music.cursor); return; }
            if (floor) Floors.Update();
            else at = Pad.Move(at, known.Count + 1, 1);
        }

        /// The marks that Floors.cs uses too: the party (x, y on the screen), and its line of the legend.
        public static void Here(int x, int y)
        {
            Video.SelectTexture(MapTex);
            Video.SelectRegion(2 + You);
            Video.DrawRegionAt(x, y - (Game.Frame / 12 & 1));
        }
        public static void Legend(int y, string s) { Mark(You, y, s); }

        static void Icon(int i, int wx, int wy)
        {
            Video.SelectRegion(2 + i);
            Video.DrawRegionAt(Left + wx * 2, Top + wy * 2);
        }

        public static void Draw()
        {
            if (floor) { Floors.Draw(); return; }
            Gfx.Window(16, 56, 500, 240);
            Gfx.Window(522, 56, 102, 240);
            Gfx.Window(16, 300, 608, 56);
            Video.SelectTexture(MapTex);
            Video.SelectRegion(0);
            Video.DrawRegionAt(Left, Top);
            // the sheet's drawing, where something was seen: a strip for each run of cells
            Video.SelectRegion(1);
            for (int i = 0; i < runs.Count; i += 3) {
                int x = runs[i] * 4, y = runs[i + 2] * 4;
                Video.DefineRegionTopLeft(x, 220 + y, runs[i + 1] * 4 + 3, 223 + y);
                Video.DrawRegionAt(Left + x, Top + y);
            }
            foreach (int k in known) {
                Place(placeOn[k], placeX[k], placeY[k], out int wx, out int wy);
                Icon(placeIcon[k], wx, wy);
            }
            bool blink = Game.Frame / 16 % 4 != 0;
            for (int i = marks.Count - 3; i >= 0; i -= 3) if (blink) Icon(marks[i + 2], marks[i], marks[i + 1] - (marks[i + 2] == Unknown ? 0 : 5));
            Icon(You, hereX, hereY - (Game.Frame / 12 & 1));
            // what the marks mean
            Mark(You, 74, Tr("you", "tú", "vous"));
            Mark(Star, 98, Tr("next", "ahora", "but"));
            Mark(Unknown, 122, Tr("unseen", "ignoto", "caché"));
            Mark(Side, 146, Tr("errand", "recado", "tâche"));
            Mark(Town, 178, Tr("town", "pueblo", "ville"));
            Mark(Camp, 202, Tr("camp", "campo", "camp"));
            Mark(Door, 226, Tr("way in", "puerta", "entrée"));
            Gfx.Text(536, 262, $"{known.Count}/{placeOn.Length}", Gfx.Dim);
            if (indoors) Gfx.Text(526, 242, Tr("A: floor", "A: piso", "A: étage"), Gfx.GoldInk);
            if (at > 0 && at <= known.Count) {
                int k = known[at - 1];
                Place(placeOn[k], placeX[k], placeY[k], out int wx, out int wy);
                Gfx.Glow(Left + wx * 2, Top + wy * 2, 0.35f, 0xFF60A0C0);
                Gfx.UiZoom(Gfx.Arrow, Left + wx * 2, Top + wy * 2 - 6, 0.6f, 0.6f);
                Gfx.Text(34, 308, placeNames[Now, k], Gfx.GoldInk);
                Gfx.Text(34, 329, Tr("Up and down: the places you know", "Arriba y abajo: los lugares que conoces", "Haut et bas : les lieux que vous connaissez"), Gfx.Dim);
            } else PauseMenu.Help(34, 307, 57, Quest.Hint());
        }

        static void Mark(int icon, int y, string s)
        {
            Video.SelectTexture(MapTex);
            Video.SelectRegion(2 + icon);
            Video.DrawRegionAt(539, y + 10);
            Gfx.Text(550, y, s, Gfx.Dim);
        }

#if T_ATLAS
        /// tools/makemap.sh: the open maps, one after the other, 16 pixels a tile, in screens of 640 by 352.
        public class Sheets : Scene
        {
            int t = -1, map, page, count;
            Area a;
            public override void Update()
            {
                if (++t % 3 != 0) return;
                count++;
                if (a != null && ++page < (a.W + 39) / 40 * ((a.H + 21) / 22)) return;
                if (a != null) map++;
                page = 0;
                if (map >= Atlas.Maps.Length) Debug.Stop("all the maps are drawn");
                a = Area.Make(Atlas.Maps[map]);
                if (a.W != Atlas.MW[map] || a.H != Atlas.MH[map]) Debug.Stop($"{Atlas.Maps[map]} is {a.W} by {a.H}: change Atlas.cs");
            }
            void Layer(int[] m)
            {
                int across = (a.W + 39) / 40, x0 = page % across * 40, y0 = page / across * 22;
                Video.SelectTexture(TilesTex);
                Video.SetDrawingScale(0.5f, 0.5f);
                for (int y = 0; y < 22 && y0 + y < a.H; y++)
                    for (int x = 0; x < 40 && x0 + x < a.W; x++) {
                        int c = m[(y0 + y) * a.W + x0 + x];
                        if (c < 0) continue;
                        Video.SelectRegion(c);
                        Video.DrawRegionZoomedAt(x * 16, y * 16);
                    }
            }
            public override void Draw() { 
                Video.ClearScreen(0xFF000000); Layer(a.Ground); Layer(a.Deco); Layer(a.Over);
                // last, when all of it is there: which screen this is, in the red of the bottom line
                Video.FillRect(0, 352, 640, 8, Color.RGB(count * 4, 255, 255));
            }
        }
#endif
    }
}
