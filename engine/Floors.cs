// Floors.cs -- the map page inside a labyrinth: the floor one stands on, as far as it has been seen, with its stairs and
// ways out, shut doors, chests and lanterns. A game's own src/Atlas.cs opens it.
//   What was seen is kept tile by tile, for each floor of All (a game's own src/Lands.cs), and in the save. A new labyrinth goes at
// the end of All, its floors from the way in to the deepest, and its floors must fit in 64 by 48 tiles.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static partial class Floors
    {
        /// Saves keep a floor by its place here: only ever append.
        const int Wide = 64, High = 48, Words = Wide * High / 32;
        static int[] seen = new int[0];

        public static void Clear() { seen = new int[All.Length * Words]; todo.Clear(); }
        public static bool Has(string map) => Array.IndexOf(All, map) >= 0;

        static bool Seen(int floor, int x, int y)
        {
            if (x < 0 || y < 0 || x >= Wide || y >= High) return false;
            int n = y * Wide + x;
            return (seen[floor * Words + n / 32] >> n % 32 & 1) != 0;
        }

        static void See(int floor, int x, int y)
        {
            if (x < 0 || y < 0 || x >= Wide || y >= High) return;
            int n = y * Wide + x;
            seen[floor * Words + n / 32] |= 1 << n % 32;
        }

        /// All of one floor, for a labyrinth that was finished before there were these maps.
        public static void Reveal(string map)
        {
            int f = Array.IndexOf(All, map);
            if (f >= 0) for (int i = 0; i < Words; i++) seen[f * Words + i] = -1;
        }

        static readonly Queue<int> todo = new Queue<int>();
        static readonly int[] been = new int[Wide * High], shut = new int[Wide * High];     // the turn that came by; the turn that found it shut
        static int turn, floor, fromX, fromY;
        static Area around;

        /// What the party sees from where it stands: as far as the screen shows, but not through walls and shut doors.
        /// All at once: for a map one has just come into.
        public static void Look(Area a, int px, int py)
        {
            Begin(a, px, py);
            while (Watching) { Spread(24); Game.Breathe(); }
        }

        /// The same while one walks, for every frame: a look begins every 16 frames and goes on a few tiles at a time. (All at
        /// once it took up to 228000 cycles in the open, on the road; with the rest of the game that is over a frame, and it flickered.)
        public static void Watch(Area a, int px, int py)
        {
            if (Game.Frame % 16 == 0 && todo.Count == 0) Begin(a, px, py);
            Spread(12);         // at most some 180 tiles are in sight
        }
        public static bool Watching => todo.Count > 0;

        static void Begin(Area a, int px, int py)
        {
            todo.Clear();
            floor = Array.IndexOf(All, a.Name);
            if (floor < 0 || px < 0 || py < 0 || px >= a.W || py >= a.H) return;
            around = a; fromX = px; fromY = py;
            turn++;
            foreach (Prop p in a.Props) {
                if (p.Gone) continue;
                if (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate) { Shut(p.X, p.Y); Shut(p.X, p.Y + 1); }
                else if (p.Kind == PropKind.Rock || p.Kind == PropKind.Thorn || p.Kind == PropKind.Tree) shut[p.Y * Wide + p.X] = turn;
            }
            todo.Enqueue(py * Wide + px);
            been[py * Wide + px] = turn;
        }

        static void Shut(int x, int y)
        {
            if (y < around.H && around.Solid[y * around.W + x]) shut[y * Wide + x] = turn;
        }

        static void Spread(int tiles)
        {
            Area a = around;
            int px = fromX, py = fromY;
            while (todo.Count > 0 && tiles-- > 0) {
                int at = todo.Dequeue(), x = at % Wide, y = at / Wide;
                See(floor, x, y);
                if (a.Wall[y * a.W + x] || shut[at] == turn) continue;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++) {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= a.W || ny >= a.H || been[ny * Wide + nx] == turn) continue;
                        if ((nx - px) * (nx - px) * 4 + (ny - py) * (ny - py) * 9 > 330) continue;
                        // round a corner one sees its wall, not what is past it
                        if (dx != 0 && dy != 0 && !a.Wall[ny * a.W + nx]) continue;
                        been[ny * Wide + nx] = turn;
                        todo.Enqueue(ny * Wide + nx);
                    }
            }
        }

        public static void Save(List<int> d)
        {
            d.Add(seen.Length);
            for (int i = 0; i < seen.Length; i++) {
                if (i % Words == 0) Game.Breathe();
                d.Add(seen[i]);
            }
            Game.Breathe();
        }

        public static int Load(int[] d, int at)
        {
            Clear();
            int n = d[at++];
            for (int i = 0; i < n && i < seen.Length; i++) {
                if (i % Words == 0) Game.Breathe();
                seen[i] = d[at + i];
            }
            return at + n;
        }

        // ---- the page
        const int Way = 1, WayOut = 2, Bars = 3, Goods = 4, Lantern = 5;
        static readonly List<int> strips = new List<int>();     // x, y, width, colour
        static int[] drawn = new int[0];                        // the same: a whole wood has hundreds, and reading a List that often costs a frame
        static readonly List<int> marks = new List<int>();      // x, y, what
        static readonly List<Warp> ways = new List<Warp>();
        static Area map;
        static int size, left, top, hereX, hereY, at, floorNo;

        // of the walls, only the edge that faces a room is drawn
        static bool Near(Area a, int x, int y)
        {
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (x + dx >= 0 && y + dy >= 0 && x + dx < a.W && y + dy < a.H && !a.Wall[(y + dy) * a.W + x + dx]) return true;
            return false;
        }

        // a roof or a house wall: a stamp of tiles three wide, two rows of the sheet high
        static bool House(int t, int first) => (t / 32 == first / 32 || t / 32 == first / 32 + 1) && t % 32 >= first % 32 && t % 32 < first % 32 + 3;

        static int Tone(Area a, int i)
        {
            int d = a.Deco[i];
            if (a.Dungeon < 0 && a.Solid[i] && d >= 0 && (House(d, T.ROOF) || House(d, T.ROOF2) || House(d, T.WALL))) return Color.RGB(168, 92, 70);
            bool wood = a.Dungeon < 0 && a.Ground[i] >= T.GRASS_A && a.Ground[i] < T.GRASS_A + 16;
            if (a.Wall[i]) return wood ? Color.RGB(38, 74, 52) : Color.RGB(98, 70, 62);
            if (a.Water[i]) return Color.RGB(62, 104, 150);
            if (a.Deco[i] == T.LIGHTB) return Color.RGB(110, 220, 240);
            if (a.Dungeon >= 0 && (a.Ground[i] == T.VOID || a.Ground[i] >= T.DWALL_F && a.Ground[i] < T.DWALL_F + 4)) return Color.RGB(44, 34, 66);      // a drop
            return wood ? Color.RGB(128, 164, 104) : Color.RGB(206, 180, 140);
        }

        public static void Open(Field f)
        {
            map = f.Map;
            floorNo = Array.IndexOf(All, map.Name);
            strips.Clear(); marks.Clear(); ways.Clear();
            at = 0;
            if (floorNo < 0) { hereY = -1; return; }        // a room: there is nothing to draw
            size = Math.Min(480 / map.W, 220 / map.H);
            left = 266 - map.W * size / 2;
            top = 176 - map.H * size / 2;
            hereX = (int)f.Player.X / 32; hereY = (int)(f.Player.Y - 4) / 32;
            for (int y = 0; y < map.H; y++, Game.Breathe()) {
                int from = 0, tone = 0;
                for (int x = 0; x <= map.W; x++) {
                    int t = x < map.W && Seen(floorNo, x, y) && Near(map, x, y) ? Tone(map, y * map.W + x) : 0;
                    if (t == tone) continue;
                    if (tone != 0) { strips.Add(from); strips.Add(y); strips.Add(x - from); strips.Add(tone); }
                    from = x; tone = t;
                }
            }
            drawn = new int[strips.Count];
            for (int i = 0; i < drawn.Length; i++) {
                if (i % 256 == 0) Game.Breathe();
                drawn[i] = strips[i];
            }
            Game.Breathe();
            foreach (Prop p in map.Props) {
                if (p.Gone || !(Seen(floorNo, p.X, p.Y) || (Seen(floorNo, p.X, p.Y + 1) && (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate)))) continue;
                if (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate || p.Kind == PropKind.Rock || p.Kind == PropKind.Thorn || p.Kind == PropKind.Tree || p.Kind == PropKind.Knot || p.Kind == PropKind.Door) Mark(p.X, p.Y, Bars);
            }
            Game.Breathe();
            foreach (Chest c in map.Chests) if (!Party.IsChest(c.Id) && Seen(floorNo, c.X, c.Y)) Mark(c.X, c.Y, Goods);
            for (int i = 0; i < map.Deco.Length; i++) if (map.Deco[i] == T.SAVE && Seen(floorNo, i % map.W, i / map.W)) Mark(i % map.W, i / map.W, Lantern);
            Game.Breathe();
            foreach (Warp w in map.Warps) {
                if (!Seen(floorNo, w.X + w.W / 2, w.Y + w.H / 2)) continue;
                ways.Add(w);
                Mark(w.X + w.W / 2, w.Y + w.H / 2, Back(w) ? WayOut : Way);
            }
            Game.Breathe(220000);               // drawing it takes most of a frame
        }

        static void Mark(int x, int y, int what) { marks.Add(x); marks.Add(y); marks.Add(what); }

        /// Does it lead back towards the open air? (All has the floors from the way in to the deepest)
        static bool Back(Warp w) => Graded(map) && Array.IndexOf(All, w.To) < floorNo;

        public static void Update() { at = Pad.Move(at, ways.Count + 1, 1); }

        static void Dot(int x, int y, int what, int r)
        {
            int c = what == Way ? Color.RGB(255, 214, 90) : what == WayOut ? Color.RGB(110, 236, 130) : what == Bars ? Color.RGB(214, 66, 60) :
                    what == Goods ? Color.RGB(240, 150, 40) : Color.RGB(110, 220, 240);
            Video.FillRect(x - r - 1, y - r - 1, r * 2 + 3, r * 2 + 3, Color.RGB(30, 16, 20));
            Video.FillRect(x - r, y - r, r * 2 + 1, r * 2 + 1, c);
        }

        static int MidX(int x) => left + x * size + size / 2;
        static int MidY(int y) => top + y * size + size / 2;

        public static void Draw()
        {
            Gfx.Window(16, 56, 500, 240);
            Gfx.Window(522, 56, 102, 240);
            Gfx.Window(16, 300, 608, 56);
            int[] s = drawn;
            int l = left, t = top, z = size;
            for (int i = 0; i < s.Length; i += 4) Video.FillRect(l + s[i] * z, t + s[i + 1] * z, s[i + 2] * z, z, s[i + 3]);
            for (int i = 0; i < marks.Count; i += 3) Dot(MidX(marks[i]), MidY(marks[i + 1]), marks[i + 2], marks[i + 2] == Way || marks[i + 2] == WayOut ? 4 : 2);
            if (at > 0 && at <= ways.Count) {
                Warp w = ways[at - 1];
                Gfx.UiZoom(Gfx.Arrow, MidX(w.X + w.W / 2), MidY(w.Y + w.H / 2) - 6, 0.6f, 0.6f);
            }
            if (hereY >= 0) Atlas.Here(MidX(hereX), MidY(hereY));
            Atlas.Legend(74, Tr("you", "tú", "vous"));
            Key(WayOut, 100, Tr("out", "salida", "sortie"));
            Key(Way, 124, Tr("on", "sigue", "suite"));
            Key(Bars, 148, Tr("shut", "reja", "fermé"));
            Key(Goods, 172, Tr("chest", "cofre", "coffre"));
            Key(Lantern, 196, Tr("lamp", "farol", "lampe"));
            if (Atlas.Land) Gfx.Text(532, 240, Tr("A: land", "A: mapa", "A: carte"), Gfx.GoldInk);
            if (at > 0 && at <= ways.Count) {
                Warp w = ways[at - 1];
                Gfx.Text(34, 308, (Back(w) ? Tr("Way out, to: ", "Salida, hacia: ", "Sortie, vers ") : Tr("Way on, to: ", "Sigue hacia: ", "Suite, vers ")) + PlaceName(w.To), Gfx.GoldInk);
            } else Gfx.Text(34, 308, map.Title, Gfx.GoldInk);
            Gfx.Text(34, 329, ways.Count > 0 ? Tr("Up and down: the ways from here", "Arriba y abajo: los caminos desde aquí", "Haut et bas : les chemins d'ici") : Tr("The ways out show here once you've seen them.", "Las salidas aparecen aquí cuando las has visto.",
                                                            "Les sorties s'affichent ici une fois que vous les avez vues."), Gfx.Dim);
        }

        static void Key(int what, int y, string s)
        {
            Dot(538, y + 10, what, what == Way || what == WayOut ? 4 : 2);
            Gfx.Text(550, y, s, Gfx.Dim);
        }
    }

#if T_FLOORS
    /// A test scene: every floor's page (Embers' tests/play.sh, floors).
    public class FloorShow : Scene
    {
        int t = -1;
        PauseMenu page;
        public override void Update()
        {
            if (++t % 20 != 0) return;
            if (t / 20 == Floors.All.Length) Debug.Stop($"{Floors.All.Length} floors are drawn");
            string map = Floors.All[t / 20];
            Area a = Area.Make(map);
            if (a.W > 64 || a.H > 48) Debug.Stop($"{map} is too big for its map");
            Floors.Reveal(map);
            Warp w = a.Warps[0];
            page = new PauseMenu(new Field(map, w.X, w.Y, Dir.Down), PauseMenu.MapPage);
        }
        public override void Draw() { page.Draw(); }
    }
#endif
}
