// Area.cs -- a map: built in code from rooms, patches and stamps of tiles into three layers
// (ground, things under the people, things over them) and a table of where one can walk. The
// people, foes, chests and ways out that belong to it are lists the field works with.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    public class Warp
    {
        public int X, Y, W, H;                  // tiles
        public string To;
        public int ToX, ToY, Dir;
        public Flag Needs;
        public bool Locked;                     // until Needs is set
        public string LockedText;
    }

    public class Chest
    {
        public int X, Y, Id;
        public int Item = -1, Count = 1;        // an Item, or gold when Item is -1
    }

    /// A brazier that a spark from the rod can light.
    public class Lamp
    {
        public int X, Y;
        public bool Lit;
    }

    public class Light
    {
        public int X, Y, Color;                 // pixels
        public float Size;
        public Light(int x, int y, float size, int color) { X = x; Y = y; Size = size; Color = color; }
    }

    public abstract class Area
    {
        public static readonly string[] Names = { "town", "inn", "shop", "guild", "dunes", "cistern", "deep" };
        public static int IndexOf(string name)
        {
            int i = Array.IndexOf(Names, name);
            if (i < 0) throw new ArgumentException("There is no area called " + name);
            return i;
        }

        public static Area Make(string name)
        {
            Area a = name switch {
                "town" => new Town(),
                "inn" => new Inn(),
                "shop" => new Shop(),
                "guild" => new Guild(),
                "dunes" => new Dunes(),
                "cistern" => new Cistern(),
                "deep" => new Deep(),
                _ => throw new ArgumentException("There is no area called " + name)
            };
            a.Name = name;
            a.Build();
            a.Paint();
            return a;
        }

        public string Name, Title;
        public int W, H;
        public int[] Ground, Deco, Over;
        public bool[] Solid;
        public Tone Song = Music.town;
        public int Tint = Color.White;
        public bool Wild;                       // foes about: the sabre and the rod may be used
        public bool Dark;                       // light pools show
        public List<Npc> Npcs = new List<Npc>();
        public List<Foe> Foes = new List<Foe>();
        public List<Chest> Chests = new List<Chest>();
        public List<Lamp> Lamps = new List<Lamp>();
        public List<Warp> Warps = new List<Warp>();
        public List<Light> Lights = new List<Light>();

        protected char[] cells;                 // the ground's kinds: see Paint
        protected bool house;                   // '#' is a house's wall, not a dungeon's

        protected abstract void Build();
        /// What someone says; null: nothing.
        public virtual IEnumerator<int> Talk(Npc n) => null;
        /// Runs when the map is entered; null: nothing.
        public virtual IEnumerator<int> Arrive() => null;
        /// All the braziers burn.
        public virtual IEnumerator<int> LampsDone() => null;
        /// A battle with this pack was won.
        public virtual IEnumerator<int> PackDone(int pack) => null;

        // ---- building
        protected void Size(int w, int h, char fill)
        {
            W = w; H = h;
            cells = new char[w * h];
            Ground = new int[w * h];
            Deco = new int[w * h];
            Over = new int[w * h];
            Solid = new bool[w * h];
            Array.Fill(cells, fill);
            Array.Fill(Deco, -1);
            Array.Fill(Over, -1);
        }

        protected void Rect(char c, int x, int y, int w, int h)
        {
            for (int j = y; j < y + h; j++)
                for (int i = x; i < x + w; i++)
                    if (i >= 0 && j >= 0 && i < W && j < H) cells[j * W + i] = c;
        }

        /// A rounded patch; the edge wavers a little, always the same way.
        protected void Blob(char c, int cx, int cy, int rx, int ry)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
                for (int x = cx - rx; x <= cx + rx; x++) {
                    if (x < 0 || y < 0 || x >= W || y >= H) continue;
                    int dx = (x - cx) * 100 / rx, dy = (y - cy) * 100 / ry;
                    if (dx * dx + dy * dy < 9000 + (Hash(x, y) % 5 - 2) * 500) cells[y * W + x] = c;
                }
        }

        protected static int Hash(int x, int y)
        {
            int h = x * 374761393 + y * 668265263;
            h = (h ^ (h >> 13 & 0x7FFFF)) * 1274126177;
            return (h ^ (h >> 16 & 0xFFFF)) & 0x7FFFFFFF;
        }

        char At(int x, int y)
        {
            x = Math.Clamp(x, 0, W - 1);
            y = Math.Clamp(y, 0, H - 1);
            return cells[y * W + x];
        }

        int Mask(int x, int y)
        {
            char c = cells[y * W + x];
            return (At(x, y - 1) == c ? 1 : 0) | (At(x + 1, y) == c ? 2 : 0) | (At(x, y + 1) == c ? 4 : 0) |
                   (At(x - 1, y) == c ? 8 : 0);
        }

        /// Turns the kinds of ground into tiles: '.' sand, ',' paving, '"' grass, '~' water, '^' a
        /// plateau (its cliff face takes the two rows below), '_' dungeon floor, '=' dark water, '#'
        /// wall (its lowest row is the face), '-' planks, ' ' nothing.
        void Paint()
        {
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++) {
                    int i = y * W + x, h = Hash(x, y);
                    char c = cells[i];
                    int t;
                    switch (c) {
                    case '.': t = T.SAND + (h % 9 < 3 ? 1 + h % 3 : 0); break;
                    case ',': {
                        int m = Mask(x, y);
                        t = m == 15 ? T.PAVE + h / 7 % 4 : T.PAVE_A + m;
                        break;
                    }
                    case '"': t = T.GRASS_A + Mask(x, y); break;
                    case '~': t = T.WATER_A + Mask(x, y); Solid[i] = true; break;
                    case '=': t = T.DWATER_A + Mask(x, y); Solid[i] = true; break;
                    case '^': t = T.CLIFF_A + Mask(x, y); Solid[i] = true; break;
                    case '_': t = T.FLOOR + (h % 7 == 0 ? 1 + h / 7 % 3 : 0); break;
                    case '-': t = T.WOOD + h % 2; break;
                    case '#': {
                        Solid[i] = true;
                        bool face = y + 1 < H && cells[i + W] != '#' && cells[i + W] != ' ';
                        if (house) t = face ? T.HWALL + (At(x - 1, y) != '#' || At(x - 1, y + 1) == '#' ? 0 :
                                                         At(x + 1, y + 1) == '#' ? 2 : 1) : T.HTOP;
                        else t = face ? T.DWALL_F + (h % 11 == 0 ? 2 : h % 13 == 0 ? 3 : h % 2) : T.DWALL_A + WallMask(x, y);
                        break;
                    }
                    default: t = T.VOID; Solid[i] = true; break;
                    }
                    Ground[i] = t;
                }
            // the cliffs' faces
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++) {
                    if (cells[y * W + x] != '^' || At(x, y + 1) == '^') continue;
                    int part = At(x - 1, y) != '^' || At(x - 1, y + 1) == '^' ? 0 : At(x + 1, y) != '^' || At(x + 1, y + 1) == '^' ? 2 : 1;
                    for (int k = 0; k < 2 && y + 1 + k < H; k++) {
                        int i = (y + 1 + k) * W + x;
                        if (cells[i] == '^') break;
                        Ground[i] = T.CLIFF_F + k * 32 + part;
                        Solid[i] = true;
                    }
                }
            cells = null;                       // the tiles are all the game needs now
        }

        // a wall top's neighbours count only when they are tops too
        bool Top(int x, int y) => At(x, y) == '#' && (y + 1 >= H || At(x, y + 1) == '#');
        int WallMask(int x, int y) =>
            (Top(x, y - 1) ? 1 : 0) | (Top(x + 1, y) ? 2 : 0) | (Top(x, y + 1) ? 4 : 0) | (Top(x - 1, y) ? 8 : 0);

        /// Puts a block of tiles; its upper `over` rows go over the people, and its lowest `solid`
        /// rows cannot be walked on.
        protected void Put(int tile, int x, int y, int w, int h, int over, int solid)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++) {
                    int at = (y + j) * W + x + i;
                    if (x + i < 0 || x + i >= W || y + j < 0 || y + j >= H) continue;
                    if (j < over) Over[at] = tile + j * 32 + i;
                    else Deco[at] = tile + j * 32 + i;
                    if (j >= h - solid) Solid[at] = true;
                }
        }
        protected void Put(int tile, int x, int y) => Put(tile, x, y, 1, 1, 0, 1);
        protected void Flat(int tile, int x, int y, int w, int h) => Put(tile, x, y, w, h, 0, 0);

        /// A palm whose trunk stands at x, y.
        protected void Palm(int x, int y)
        {
            Put(T.PALM, x - 1, y - 2, 3, 3, 2, 0);
            Block(x, y, 1, 1);
        }

        protected void Block(int x, int y, int w, int h)
        {
            for (int j = y; j < y + h; j++)
                for (int i = x; i < x + w; i++)
                    if (i >= 0 && j >= 0 && i < W && j < H) Solid[j * W + i] = true;
        }

        public void Open(int x, int y) { Solid[y * W + x] = false; }

        protected void Lantern(int x, int y, bool lit)
        {
            Put(lit ? T.LANTERN_L : T.LANTERN, x, y - 1, 1, 2, 1, 1);
            if (lit) Lights.Add(new Light(x * 32 + 16, y * 32 - 18, 1.4f, 0xFF285078));
        }

        protected void Torch(int x, int y)
        {
            Deco[y * W + x] = T.TORCH;
            Lights.Add(new Light(x * 32 + 16, y * 32 + 14, 1.6f, 0xFF183C60));
        }

        /// A house w tiles wide: two rows of roof, two of wall, and a door; its sign hangs beside it.
        protected void House(int x, int y, int w, bool teal, int door, int sign)
        {
            int roof = teal ? T.ROOF2 : T.ROOF;
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < w; i++) {
                    int part = i == 0 ? 0 : i == w - 1 ? 2 : 1;
                    int up = (y + j) * W + x + i, low = (y + j + 2) * W + x + i;
                    if (j == 0) Over[up] = roof + part;
                    else { Deco[up] = roof + 32 + part; Solid[up] = true; }
                    Deco[low] = T.WALL + j * 32 + part;
                    Solid[low] = true;
                }
            for (int i = 1; i < w - 1; i++)
                if (i != door && i % 2 == 1) {
                    Deco[(y + 2) * W + x + i] = T.WIN;
                    Lights.Add(new Light((x + i) * 32 + 16, (y + 2) * 32 + 16, 0.7f, 0xFF204060));
                }
            if (door >= 0) {
                Flat(sign >= 0 ? T.DOORO : T.DOOR, x + door, y + 2, 1, 2);
                if (sign >= 0) {
                    Deco[(y + 2) * W + x + door + 1] = sign;
                    Solid[(y + 3) * W + x + door] = false;
                }
            }
        }

        protected void AddWarp(int x, int y, int w, int h, string to, int toX, int toY, int dir)
        {
            Warps.Add(new Warp { X = x, Y = y, W = w, H = h, To = to, ToX = toX, ToY = toY, Dir = dir });
        }

        protected Npc AddNpc(string id, int row, int x, int y, int dir)
        {
            var n = new Npc(id, row, x * 32 + 16, y * 32 + 28, dir);
            Npcs.Add(n);
            return n;
        }

        protected void AddFoe(FoeKind k, int x, int y, int pack)
        {
            Foes.Add(new Foe(k, x * 32 + 16, y * 32 + 28, pack));
        }

        protected void AddChest(int id, int x, int y, int item, int count)
        {
            Chests.Add(new Chest { Id = id, X = x, Y = y, Item = item, Count = count });
            Put(Party.IsChest(id) ? T.CHESTO : T.CHEST, x, y);
        }

        protected void AddLamp(int x, int y, bool lit)
        {
            Lamps.Add(new Lamp { X = x, Y = y, Lit = lit });
            Put(lit ? T.BRAZ_L : T.BRAZ, x, y);
            if (lit) Lights.Add(new Light(x * 32 + 16, y * 32 + 8, 2.2f, 0xFF184470));
        }

        public void LightLamp(Lamp l)
        {
            l.Lit = true;
            Deco[l.Y * W + l.X] = T.BRAZ_L;
            Lights.Add(new Light(l.X * 32 + 16, l.Y * 32 + 8, 2.2f, 0xFF184470));
        }

        /// Scatters small things on open sand, the same every time.
        protected void Scatter(int tile, int every, int salt, bool solid)
        {
            for (int y = 2; y < H - 2; y++)
                for (int x = 1; x < W - 1; x++) {
                    int i = y * W + x;
                    if (Hash(x + salt, y - salt) % every != 0 || cells[i] != '.' || Deco[i] >= 0 || Solid[i]) continue;
                    if (At(x, y - 1) == '^' || At(x, y - 2) == '^' || At(x - 1, y) == ',' || At(x + 1, y) == ',') continue;
                    Deco[i] = tile;
                    if (solid) Solid[i] = true;
                }
        }

        public bool Blocked(int px, int py)
        {
            if (px < 0 || py < 0) return true;
            int x = px / 32, y = py / 32;
            return x >= W || y >= H || Solid[y * W + x];
        }

        /// Can someone's feet (20 x 10 pixels, hung from the point) be there?
        public bool Free(float fx, float fy)
        {
            int x = (int)fx, y = (int)fy;
            return !(Blocked(x - 10, y) || Blocked(x + 9, y) || Blocked(x - 10, y - 10) || Blocked(x + 9, y - 10));
        }
    }
}
