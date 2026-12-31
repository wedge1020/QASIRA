// Area.cs -- a map: built in code from rooms, patches and stamps of tiles into three layers
// (ground, things under the people, things over them) and a table of where one can walk. The
// people, foes, chests and ways out that belong to it are lists the field works with.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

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

    /// A brazier that a spark from the rod can light, or a crystal that needs the Sun Lens too.
    public class Lamp
    {
        public int X, Y;
        public bool Lit, Crystal;
        public int Order;                       // its turn, 1 and up; 0: any time
        // a spool: only a magician's spark turns it. One with a bridge weaves it, for good (Id: Party.IsDone)
        public bool Spool;
        // a lamp that burns already: the Shade puts it out, and where its light was a bridge of dark holds, for good
        public bool Shadow;
        public int Id = -1, BX, BY, BW, BH;
    }

    /// Fence: thorns that only Samira burns. Tree: heartwood, for the star-iron axe. Knot: cords that only a fighter
    /// cuts. Stone: a road stone, where Rafi changes his class.
    public enum PropKind { Rock, Thorn, Block, Plate, Lock, Gate, Tablet, Door, Post, Fence, Tree, Knot, Stone }

    /// A thing one can do something to: see Field.Act and Area.Remove.
    public class Prop
    {
        public PropKind Kind;
        public int X, Y, Id;                    // Id: Party.IsDone
        public bool Gone;
        public char When;                       // a gate opens for: 'o' plates, 'b' braziers, a digit: that pack
        public string Text;                     // a tablet's
        public int Under = -1;                  // a block's: the Deco beneath it
    }

    public class Light
    {
        public int X, Y, Color;                 // pixels
        public float Size;
        public Light(int x, int y, float size, int color) { X = x; Y = y; Size = size; Color = color; }
    }

    public abstract partial class Area
    {
        public static readonly string[] Names = { "town", "inn", "shop", "guild", "dunes", "cistern", "deep",
            "canyon", "tower", "orrery", "marsh", "inn2", "shop2", "shrine", "pool", "palace", "throne",
            // the second act; saves keep an area by its place here: only ever append
            "wilds", "mine", "mine2", "graves", "hills", "mine3", "wood", "heart",
            "salt", "qamar", "inn3", "shop3", "guild2", "loom", "loom2", "veil",
            // the oil (Sea.cs)
            "shore", "marsa", "inn4", "shop4", "stair", "black", "seabed",
        };
        public static int IndexOf(string name)
        {
            int i = Array.IndexOf(Names, name);
            if (i < 0) throw new ArgumentException("There is no area called " + name);
            return i;
        }

        /// What a map is called. (Here, and not in its Build: the page of the save slots names maps without making them, which takes
        /// up to ten frames.)
        public static string TitleOf(string name) => name switch {
            "town" => Tr("Nurabad, the Lamp Town", "Nurabad, la Villa de la Lámpara", "Nurabad, la Ville de la Lampe"),
            "inn" => Tr("The Crescent Pillow", "La Luna Mullida", "L'Oreiller du Croissant"),
            "shop" => Tr("Yusuf's Wares", "La Tienda de Yusuf", "Chez Yusuf"),
            "guild" => Tr("The Guild of Three Roads", "El Gremio de los Tres Caminos", "La Guilde des Trois Voies"),
            "dunes" => Tr("The Whispering Dunes", "Las Dunas Susurrantes", "Les Dunes Murmurantes"),
            "cistern" => Tr("The Sunken Cistern", "La Cisterna Hundida", "La Citerne Engloutie"),
            "deep" => Tr("Throne of Smoke", "El Trono de Humo", "Le Trône de Fumée"),
            "canyon" => Tr("The Red Canyon", "El Cañón Rojo", "Le Canyon Rouge"),
            "tower" => Tr("The Star Tower", "La Torre de las Estrellas", "La Tour des Étoiles"),
            "orrery" => Tr("The Hall of Planets", "La Sala de los Planetas", "La Salle des Planètes"),
            "marsh" => Tr("The Reed Sea", "El Mar de Juncos", "La Mer de Roseaux"),
            "inn2" => Tr("The Sleeping Heron", "La Garza Dormida", "Le Héron Endormi"),
            "shop2" => Tr("Naila's Nets and Blades", "Redes y Filos de Naila", "Naila, Filets et Lames"),
            "shrine" => Tr("The Moon Shrine", "El Santuario de la Luna", "Le Sanctuaire de la Lune"),
            "pool" => Tr("The Serpent's Pool", "El Estanque de la Sierpe", "Le Bassin du Serpent"),
            "palace" => Tr("The Buried Palace", "El Palacio Enterrado", "Le Palais Enseveli"),
            "throne" => Tr("The Endless Noon", "El Mediodía Sin Fin", "Le Midi sans Fin"),
            "wilds" => Tr("The Wilds", "Las Tierras Salvajes", "Les Terres Sauvages"),
            "mine" => Tr("The Ironroot Mine", "La Mina de Raíz de Hierro", "La Mine de Racine-de-Fer"),
            "mine2" => Tr("The Iron Vein", "La Veta de Hierro", "Le Filon de Fer"),
            "graves" => Tr("The Lampwrights' Rest", "El Descanso de los Lampareros", "Le Repos des Lampistes"),
            "hills" => Tr("The Ironroot Hills", "Las Colinas de Raíz de Hierro", "Les Collines de Racine-de-Fer"),
            "mine3" => Tr("The Flooded Galleries", "Las Galerías Inundadas", "Les Galeries Inondées"),
            "wood" => Tr("The Whisperwood", "El Bosque Susurrante", "Le Bois aux Murmures"),
            "heart" => Tr("The Heart of the Wood", "El Corazón del Bosque", "Le Coeur du Bois"),
            "salt" => Tr("The Salt", "La Sal", "Le Sel"),
            "qamar" => Tr("Qamar, Town of Weavers", "Qamar, Villa de Tejedores", "Qamar, Ville des Tisserands"),
            "inn3" => Tr("The Long Night's Rest", "El Descanso de la Noche Larga", "Le Repos de la Longue Nuit"),
            "shop3" => Tr("Nizar's Moonlit Goods", "Géneros de Luna de Nizar", "Nizar, Articles de Lune"),
            "guild2" => Tr("The Other Guild of Three Roads", "El Otro Gremio de los Tres Caminos", "L'Autre Guilde des Trois Voies"),
            "loom" => Tr("The House of Looms", "La Casa de los Telares", "La Maison des Métiers"),
            "loom2" => Tr("The Loose Ends", "Los Cabos Sueltos", "Les Bouts de Fil"),
            "veil" => Tr("Halim's Room", "El Cuarto de Halim", "La Chambre de Halim"),
            "shore" => Tr("The Far Shore", "La Otra Orilla", "L'Autre Rive"),
            "marsa" => Tr("Marsa, Harbour without a Sea", "Marsa, Puerto sin Mar", "Marsa, Port sans Mer"),
            "inn4" => Tr("The Patient Anchor", "El Ancla Paciente", "L'Ancre Patiente"),
            "shop4" => Tr("Daoud's Ship Chandlery", "Efectos Navales Daoud", "Daoud, Articles de Marine"),
            "stair" => Tr("The Drowned Stair", "La Escalera Hundida", "L'Escalier Noyé"),
            "black" => Tr("The Black Water", "El Agua Negra", "L'Eau Noire"),
            "seabed" => Tr("The Bed of the Sea", "El Lecho del Mar", "Le Lit de la Mer"),
            _ => throw new ArgumentException("There is no area called " + name)
        };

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
                "canyon" => new Canyon(),
                "tower" => new Tower(),
                "orrery" => new Orrery(),
                "marsh" => new Marsh(),
                "inn2" => new Inn(),
                "shop2" => new Shop(),
                "shrine" => new Shrine(),
                "pool" => new Pool(),
                "palace" => new Palace(),
                "throne" => new SunThrone(),
                "wilds" => new Wilds(),
                "mine" => new Mine(),
                "mine2" => new Mine2(),
                "graves" => new Graves(),
                "hills" => new Hills(),
                "mine3" => new Mine3(),
                "wood" => new Wood(),
                "heart" => new Heart(),
                "salt" => new Salt(),
                "qamar" => new QamarTown(),
                "inn3" => new Inn(),
                "shop3" => new Shop(),
                "guild2" => new Guild(),
                "loom" => new Loom(),
                "loom2" => new Loom2(),
                "veil" => new VeilHall(),
                "shore" => new Shore(),
                "marsa" => new Marsa(),
                "inn4" => new Inn(),
                "shop4" => new Shop(),
                "stair" => new DrownedStair(),
                "black" => new BlackWater(),
                "seabed" => new Seabed(),
                _ => throw new ArgumentException("There is no area called " + name)
            };
            a.Name = name;
            a.Title = TitleOf(name);
            a.Build();
            Game.Breathe();
            if (!a.house && a.Dungeon < 0) a.Edge();
            a.Paint();
            a.Painted();
            Game.Breathe();
            return a;
        }

        public string Name, Title;
        public int W, H;
        public int[] Ground, Deco, Over;
        public bool[] Solid;
        public bool[] Wall;                     // a wall, a cliff or a wood, for the map page (Floors.cs)
        public bool[] Water;                    // solid, but Tik can carry the party over it
        public Tone Song = Music.town;
        public int Tint = Color.White;
        public int Glare, GlareEast;            // light that the ground throws back (Field.Shine), at the map's west end and its east end
        public bool Wild;                       // foes about: the sabre and the rod may be used
        public bool Dark;                       // light pools show
        public List<Npc> Npcs = new List<Npc>();
        public List<Foe> Foes = new List<Foe>();
        public List<Chest> Chests = new List<Chest>();
        public List<Lamp> Lamps = new List<Lamp>();
        public List<Warp> Warps = new List<Warp>();
        public List<Light> Lights = new List<Light>();
        public List<Prop> Props = new List<Prop>();
        public int Dungeon = -1;                // whose small keys fit here
        public int Number;                      // of the drawn maps, for Party.IsDone

        protected char[] cells;                 // the ground's kinds: see Paint
        protected bool house;                   // '#' is a house's wall, not a dungeon's
        public bool Indoors => house;

        protected abstract void Build();
        /// After the ground is painted, for what Paint would undo (a way into a cliff's face).
        protected virtual void Painted() { }
        /// What someone says; null: nothing.
        public virtual IEnumerator<int> Talk(Npc n) => null;
        /// Runs when the map is entered; null: nothing.
        public virtual IEnumerator<int> Arrive() => null;
        /// Runs each frame that the player walks; null: nothing.
        public virtual IEnumerator<int> Step(Field f) => null;
        /// One brazier was lit; null: nothing but that.
        public virtual IEnumerator<int> LampLit(Lamp l) => null;
        /// All the braziers burn.
        public virtual IEnumerator<int> LampsDone() => OpenGates('b');
        /// Something rests on every plate.
        public virtual IEnumerator<int> PlatesDone() => OpenGates('o');
        /// A battle with this pack was won.
        public virtual IEnumerator<int> PackDone(int pack) => OpenGates((char)('0' + pack));
        /// Do this map's spools answer to a magician now?
        public virtual bool SpoolsTurn => true;
        /// Too deep for light: the rod gives none.
        public bool NoLight;
        /// The boss lets the party come near.
        public virtual bool CanFightBoss(Actor player) => true;
        protected bool BeyondBossGate(Actor player, int x, int y) =>
            player.Y < y * 32 && !Solid[y * W + x];
        public virtual IEnumerator<int> BossSpeaks(Foe boss) => null;

        // ---- building
        protected void Size(int w, int h, char fill)
        {
            W = w; H = h;
            cells = new char[w * h];
            Game.Breathe();
            Ground = new int[w * h];
            Deco = new int[w * h];
            Game.Breathe();
            Over = new int[w * h];
            feet = new int[w * h];
            Game.Breathe();
            Solid = new bool[w * h];
            Water = new bool[w * h];
            Game.Breathe();
            Wall = new bool[w * h];
            Game.Breathe();
            Array.Fill(cells, fill);
            Game.Breathe();
            Array.Fill(Deco, -1);
            Game.Breathe();
            Array.Fill(Over, -1);
            Game.Breathe();
        }

        protected void Rect(char c, int x, int y, int w, int h)
        {
            for (int j = y; j < y + h; j++, Game.Breathe())
                for (int i = x; i < x + w; i++)
                    if (i >= 0 && j >= 0 && i < W && j < H) cells[j * W + i] = c;
        }

        /// A rounded patch; the edge wavers a little, always the same way.
        protected void Blob(char c, int cx, int cy, int rx, int ry)
        {
            for (int y = cy - ry; y <= cy + ry; y++, Game.Breathe())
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
            x = x < 0 ? 0 : x >= W ? W - 1 : x;
            y = y < 0 ? 0 : y >= H ? H - 1 : y;
            return cells[y * W + x];
        }

        // how many cells of the same kind stand in line with this one
        int Run(int x, int y, int dx, int dy)
        {
            char c = At(x, y);
            int n = 1;
            for (int i = 1; i < 8 && At(x + dx * i, y + dy * i) == c; i++) n++;
            for (int i = 1; i < 8 && At(x - dx * i, y - dy * i) == c; i++) n++;
            return n;
        }

        int Mask(int x, int y)
        {
            char c = cells[y * W + x];
            if (c == '"' || c == 'T') return (Green(x, y - 1) ? 1 : 0) | (Green(x + 1, y) ? 2 : 0) | (Green(x, y + 1) ? 4 : 0) | (Green(x - 1, y) ? 8 : 0);
            return (At(x, y - 1) == c ? 1 : 0) | (At(x + 1, y) == c ? 2 : 0) | (At(x, y + 1) == c ? 4 : 0) |
                   (At(x - 1, y) == c ? 8 : 0);
        }

        // grass runs on under the trees
        bool Green(int x, int y) { char c = At(x, y); return c == '"' || c == 'T'; }

        // a wood: crowns joined to their neighbours, and trunks along its lower edge
        void PaintTree(int x, int y, int h)
        {
            int i = y * W + x;
            Solid[i] = true;
            if (Deco[i] >= 0) return;
            if (At(x, y + 1) != 'T') { Deco[i] = T.TRUNKS + h % 4; return; }
            int m = (At(x, y - 1) == 'T' ? 1 : 0) | (At(x + 1, y) == 'T' ? 2 : 0) |
                    4 | (At(x - 1, y) == 'T' ? 8 : 0);
            Deco[i] = CrownTile(m, h);
        }

        bool HasCrown(bool[] caps, int x, int y) =>
            At(x, y) == 'T' || (x >= 0 && x < W && y >= 0 && y < H && caps[y * W + x]);

        static int CrownTile(int mask, int h) =>
            mask == 15 && h % 3 != 0 ? T.LEAVES + h / 3 % 3 : T.TREES_A + mask;

        // A trunk above a new crown does not connect to its upper edge.
        int CrownWithCaps(int x, int y, bool[] caps) =>
            CrownTile((!caps[y * W + x] && HasCrown(caps, x, y - 1) ? 1 : 0) | (HasCrown(caps, x + 1, y) ? 2 : 0) |
                      4 | (HasCrown(caps, x - 1, y) ? 8 : 0), Hash(x, y));

        /// A single row of trunks needs a crown above it.
        void CapTreeTips()
        {
            var caps = new bool[W * H];
            for (int y = 0; y + 1 < H; y++, Game.Breathe())
                for (int x = 0; x < W; x++) {
                    int at = y * W + x;
                    int trunk = Deco[at + W];
                    if (cells[at] == '"' && !Solid[at] && Deco[at] < 0 && Over[at] < 0 &&
                        cells[at + W] == 'T' && trunk >= T.TRUNKS && trunk < T.TRUNKS + 4)
                        caps[at] = true;
                }

            for (int y = 0; y < H; y++, Game.Breathe())
                for (int x = 0; x < W; x++) {
                    int at = y * W + x;
                    if (caps[at]) {
                        PutOver(at, CrownWithCaps(x, y, caps), y + 2);
                        Solid[at] = true;
                    }
                    else if (Deco[at] >= T.TREES_A && Deco[at] < T.TRUNKS)
                        Deco[at] = CrownWithCaps(x, y, caps);
                }
        }

        protected virtual bool CapCanopy => false;

        /// Turns the kinds of ground into tiles: 'T' a wood, '.' sand, ',' paving, '"' grass, '~' water, '^' a
        /// plateau (its cliff face takes the two rows below), '_' dungeon floor, '=' dark water, '#'
        /// wall (its lowest row is the face), '-' planks, ' ' nothing.
        void Paint()
        {
            for (int y = 0; y < H; y++, Game.Breathe())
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
                    case 'T': t = T.GRASS_A + Mask(x, y); PaintTree(x, y, h); break;
                    case '~': t = T.WATER_A + Mask(x, y); Water[i] = !Solid[i]; Solid[i] = true; break;
                    case '=': t = T.DWATER_A + Mask(x, y); Water[i] = !Solid[i]; Solid[i] = true; break;
                    case '^': t = T.CLIFF_A + Mask(x, y); Solid[i] = true; break;
                    case '_': t = T.FLOOR + (h % 7 == 0 ? 1 + h / 7 % 3 : 0); break;
                    case '-': t = house ? T.WOOD + h % 2 : Run(x, y, 0, 1) > Run(x, y, 1, 0) ? T.JETTY_V : T.JETTY; break;
                    case '#': {
                        Solid[i] = true;
                        bool face = y + 1 < H && cells[i + W] != '#' && cells[i + W] != ' ';
                        if (house) t = face ? T.HWALL + (At(x - 1, y) != '#' || At(x - 1, y + 1) == '#' ? 0 :
                                                         At(x + 1, y + 1) == '#' ? 2 : 1) : T.HTOP;
                        else t = face ? T.DWALL_F + (h % 11 == 0 ? 2 : h % 13 == 0 ? 3 : h % 2) : T.DWALL_A + WallMask(x, y);
                        break;
                    }
                    case ':': t = T.SALT + (h % 3 == 0 ? 1 : 0); break;
                    default:
                        // in a labyrinth, a drop: the floor's edge shows under it, and then nothing
                        t = Dungeon >= 0 && y > 0 && cells[i - W] != ' ' && cells[i - W] != '#' ? T.DWALL_F + h % 2 : T.VOID;
                        Solid[i] = true;
                        break;
                    }
                    Ground[i] = t;
                    Wall[i] = Solid[i] && c != '.' && c != ',' && c != '"' && c != '~' && c != '=' && c != '_' && c != '-' && !(c == ' ' && Dungeon >= 0);
                }
            // the cliffs' faces
            for (int y = 0; y < H; y++, Game.Breathe())
                for (int x = 0; x < W; x++) {
                    if (cells[y * W + x] != '^' || At(x, y + 1) == '^') continue;
                    int part = At(x - 1, y) != '^' || At(x - 1, y + 1) == '^' ? 0 : At(x + 1, y) != '^' || At(x + 1, y + 1) == '^' ? 2 : 1;
                    for (int k = 0; k < 2 && y + 1 + k < H; k++) {
                        int i = (y + 1 + k) * W + x;
                        if (cells[i] == '^') break;
                        Ground[i] = T.CLIFF_F + k * 32 + part;
                        Solid[i] = Wall[i] = true;
                    }
                }
            if (CapCanopy) CapTreeTips();
            cells = null;                       // the tiles are all the game needs now
        }

        // a wall top's neighbours count only when they are tops too
        bool Top(int x, int y) => At(x, y) == '#' && (y + 1 >= H || At(x, y + 1) == '#');
        int WallMask(int x, int y) =>
            (Top(x, y - 1) ? 1 : 0) | (Top(x + 1, y) ? 2 : 0) | (Top(x, y + 1) ? 4 : 0) | (Top(x - 1, y) ? 8 : 0);

        /// Puts a block of tiles; its upper `over` rows go over the people, and its lowest `solid`
        /// rows cannot be walked on.
        /// Tiles that share a cell of a layer with another: Under is drawn before Deco, Tops after Over.
        public struct Piece { public int Tile, X, Y; }
        public readonly List<Piece> Under = new List<Piece>(), Tops = new List<Piece>();
        int[] feet;                             // for each cell of Over, the row where its thing stands

        static bool IsPalm(int t) => t % 32 >= T.PALM % 32 && t % 32 < T.PALM % 32 + 3 && t / 32 >= T.PALM / 32 && t / 32 < T.PALM / 32 + 3;

        // two tall things in one cell: the one that stands farther down is in front
        void PutOver(int at, int tile, int foot)
        {
            if (Over[at] >= 0) {
                int front = foot >= feet[at] ? tile : Over[at];
                if (foot < feet[at]) Over[at] = tile;
                Tops.Add(new Piece { Tile = front, X = at % W, Y = at / W });
                feet[at] = Math.Max(foot, feet[at]);
                return;
            }
            Over[at] = tile;
            feet[at] = foot;
        }

        protected void Put(int tile, int x, int y, int w, int h, int over, int solid)
        {
            Game.Breathe();
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++) {
                    int at = (y + j) * W + x + i;
                    if (x + i < 0 || x + i >= W || y + j < 0 || y + j >= H) continue;
                    if (j < over) PutOver(at, tile + j * 32 + i, y + h);
                    else {
                        // a palm's shadow or trunk stays behind what is put beside it, and is not cut out by it
                        if (IsPalm(Deco[at])) Under.Add(new Piece { Tile = Deco[at], X = at % W, Y = at / W });
                        else if (Deco[at] >= 0 && IsPalm(tile) && i != 1) { Under.Add(new Piece { Tile = tile + j * 32 + i, X = at % W, Y = at / W }); continue; }
                        Deco[at] = tile + j * 32 + i;
                    }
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
            Game.Breathe();
            int roof = teal ? T.ROOF2 : T.ROOF;
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < w; i++) {
                    int part = i == 0 ? 0 : i == w - 1 ? 2 : 1;
                    int up = (y + j) * W + x + i, low = (y + j + 2) * W + x + i;
                    if (j == 0) PutOver(up, roof + part, y + 4);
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
            Game.Breathe();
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

        /// A spool, and the bridge of light it weaves over a drop (bw 0: none, it is one of an order).
        protected Lamp AddSpool(int x, int y, int id, int bx, int by, int bw, int bh)
        {
            var l = new Lamp { X = x, Y = y, Spool = true, Id = id, BX = bx, BY = by, BW = bw, BH = bh };
            Lamps.Add(l);
            Put(T.SPOOL, x, y);
            return l;
        }

        /// A lamp that keeps a way shut: put out, it leaves a bridge of dark over a drop.
        protected Lamp AddShadow(int x, int y, int id, int bx, int by, int bw, int bh)
        {
            var l = new Lamp { X = x, Y = y, Shadow = true, Lit = true, Id = id, BX = bx, BY = by, BW = bw, BH = bh };
            Lamps.Add(l);
            Put(T.BRAZ_L, x, y);
            Lights.Add(new Light(x * 32 + 16, y * 32 + 8, 2.2f, 0xFF184470));
            return l;
        }

        /// The Shade drinks a lamp's light.
        public void Snuff(Lamp l)
        {
            l.Lit = false;
            Party.SetDone(l.Id);
            Deco[l.Y * W + l.X] = T.BRAZ;
            for (int i = Lights.Count - 1; i >= 0; i--) if (Lights[i].X == l.X * 32 + 16 && Lights[i].Y == l.Y * 32 + 8) Lights.RemoveAt(i);
            for (int y = l.BY; y < l.BY + l.BH; y++)
                for (int x = l.BX; x < l.BX + l.BW; x++) { Deco[y * W + x] = T.SHADEB; Solid[y * W + x] = false; }
        }

        // the lamps put out before
        protected void Darks()
        {
            foreach (Lamp l in Lamps) if (l.Shadow && Party.IsDone(l.Id)) Snuff(l);
        }

        // when the ground is there (Painted): the bridges woven before
        protected void Bridges()
        {
            foreach (Lamp l in Lamps) if (l.Spool && l.BW > 0 && Party.IsDone(l.Id)) LightLamp(l);
        }

        public void LightLamp(Lamp l)
        {
            l.Lit = true;
            if (l.Spool) {
                Deco[l.Y * W + l.X] = T.SPOOL_L;
                Lights.Add(new Light(l.X * 32 + 16, l.Y * 32 + 14, 1.5f, 0xFF806030));
                if (l.BW == 0) return;
                Party.SetDone(l.Id);
                for (int y = l.BY; y < l.BY + l.BH; y++)
                    for (int x = l.BX; x < l.BX + l.BW; x++) {
                        Deco[y * W + x] = T.LIGHTB;
                        Solid[y * W + x] = false;
                    }
                Lights.Add(new Light((l.BX * 2 + l.BW) * 16, (l.BY * 2 + l.BH) * 16, 1.2f + Math.Max(l.BW, l.BH) * 0.25f, 0xFF503818));
                return;
            }
            Deco[l.Y * W + l.X] = l.Crystal ? T.CRYS_L : T.BRAZ_L;
            Lights.Add(new Light(l.X * 32 + 16, l.Y * 32 + 8, 2.2f, l.Crystal ? 0xFF706030 : 0xFF184470));
        }

        /// Scatters small things on open sand, the same every time.
        protected void Scatter(int tile, int every, int salt, bool solid)
        {
            for (int y = 2; y < H - 2; y++, Game.Breathe())
                for (int x = 1; x < W - 1; x++) {
                    int i = y * W + x;
                    if (Hash(x + salt, y - salt) % every != 0 || cells[i] != '.' || Deco[i] >= 0 || Solid[i]) continue;
                    if (At(x, y - 1) == '^' || At(x, y - 2) == '^' || At(x - 1, y) == ',' || At(x + 1, y) == ',') continue;
                    Deco[i] = tile;
                    if (solid) Solid[i] = true;
                }
        }

        /// Something to see wherever the map ends and no way leads on: a fence, rocks, bushes, reeds.
        void Edge()
        {
            for (int y = 0; y < H; y++, Game.Breathe())
                for (int x = 0; x < W; x++) {
                    if (x > 0 && y > 0 && x < W - 1 && y < H - 1) continue;
                    int i = y * W + x, h = Hash(x + 3, y + 8);
                    char c = cells[i];
                    if (Solid[i] || (c != '.' && c != ',' && c != '"' && c != '~' && c != '-') || AtWarp(x, y)) continue;
                    if ((y > 0 && At(x, y - 1) == '^') || (y > 1 && At(x, y - 2) == '^')) continue;     // a cliff's face
                    bool level = y == 0 || y == H - 1;
                    if (c == '~') Deco[i] = T.REEDS;
                    else if (!Wild && level) {
                        bool first = x == 0 || AtWarp(x - 1, y), last = x == W - 1 || AtWarp(x + 1, y);
                        Deco[i] = T.FENCE + (first ? 0 : last ? 2 : 1);
                    }
                    else Deco[i] = c == '"' ? T.BUSH : h % 5 == 0 ? T.BUSH : T.ROCK;
                    Solid[i] = true;
                }
        }

        bool AtWarp(int x, int y)
        {
            foreach (Warp w in Warps) if (x >= w.X && y >= w.Y && x < w.X + w.W && y < w.Y + w.H) return true;
            return false;
        }

        bool Dry(int px, int py)
        {
            if (px < 0 || py < 0) return true;
            int x = px / 32, y = py / 32;
            return x >= W || y >= H || (Solid[y * W + x] && !Water[y * W + x]);
        }

        public bool IsWater(float fx, float fy)
        {
            int x = (int)fx / 32, y = (int)(fy - 4) / 32;
            return fx >= 0 && fy >= 0 && x < W && y < H && Water[y * W + x];
        }

        public bool Blocked(int px, int py)
        {
            if (px < 0 || py < 0) return true;
            int x = px / 32, y = py / 32;
            return x >= W || y >= H || Solid[y * W + x];
        }

        /// Can someone's feet (20 x 13 pixels, hung from the point) be there? A sprite reaches three
        /// pixels below its point, and must not stand over what is solid there.
        public bool Free(float fx, float fy)
        {
            int x = (int)fx, y = (int)fy;
            return !(Blocked(x - 10, y + 3) || Blocked(x + 9, y + 3) || Blocked(x - 10, y - 10) || Blocked(x + 9, y - 10));
        }

        /// The same for a party that can ride over water.
        public bool FreeAfloat(float fx, float fy)
        {
            int x = (int)fx, y = (int)fy;
            return !(Dry(x - 10, y + 3) || Dry(x + 9, y + 3) || Dry(x - 10, y - 10) || Dry(x + 9, y - 10));
        }

        // ---- things to push, break, burn and open
        /// A save lantern. Easy has them all; Normal only the one at the start of each labyrinth;
        /// Hard none (the inns still save).
        protected void SaveLamp(int x, int y, bool start)
        {
            if (Party.Mode == Difficulty.Hard || (Party.Mode == Difficulty.Normal && !start)) return;
            Put(T.SAVE, x, y);
            Lights.Add(new Light(x * 32 + 16, y * 32 + 12, 1.5f, 0xFF507828));
        }

        /// The 'S' of this map's letters is at the start of its labyrinth.
        protected virtual bool StartSave => false;

        protected Prop AddProp(PropKind k, int x, int y, int id)
        {
            var p = new Prop { Kind = k, X = x, Y = y, Id = id };
            bool lasts = k == PropKind.Rock || k == PropKind.Thorn || k == PropKind.Lock || k == PropKind.Gate || k == PropKind.Door || k == PropKind.Fence || k == PropKind.Tree || k == PropKind.Knot;
            p.Gone = lasts && Party.IsDone(id);
            int i = y * W + x;
            switch (k) {
            case PropKind.Rock: if (!p.Gone) Put(T.ROCKC, x, y); break;
            case PropKind.Thorn: case PropKind.Fence: if (!p.Gone) Put(T.THORN, x, y); break;
            case PropKind.Tree: if (p.Gone) Flat(T.STUMP, x, y, 1, 1); else Put(T.HEARTW, x, y); break;
            case PropKind.Knot: if (!p.Gone) Put(T.KNOT, x, y); break;
            case PropKind.Stone: Put(T.ROADST, x, y); Lights.Add(new Light(x * 32 + 16, y * 32 + 12, 1.1f, 0xFF605040)); break;
            case PropKind.Block: p.Under = Deco[i]; Put(T.BLOCK, x, y); break;
            case PropKind.Plate: Deco[i] = T.PLATE; break;
            case PropKind.Lock: case PropKind.Gate:
                if (p.Gone) RaiseGate(x, y);
                else Put(k == PropKind.Lock ? T.LOCK : T.GATE, x, y, 1, 2, 0, 2);
                break;
            case PropKind.Tablet: Put(T.TABLET, x, y); break;
            case PropKind.Post: Put(T.SIGNP, x, y); break;
            }
            Props.Add(p);
            return p;
        }

        public Prop PropAt(int x, int y)
        {
            foreach (Prop p in Props)
                if (!p.Gone && p.X == x && (p.Y == y || (p.Y + 1 == y && (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate)))) return p;
            return null;
        }

        /// A rock is broken, a thorn burnt, a door opened: for good.
        public void Remove(Prop p)
        {
            p.Gone = true;
            Party.SetDone(p.Id);
#if T_PLATE
            Debug.Stop($"plate: {feetSeen}and a stone keeps it open");
#endif
            if (p.Kind == PropKind.Lock || p.Kind == PropKind.Gate) {
                RaiseGate(p.X, p.Y);
            } else {
                Deco[p.Y * W + p.X] = p.Kind == PropKind.Tree ? T.STUMP : p.Kind == PropKind.Rock && !Wild ? T.RUBBLE : -1;
                Open(p.X, p.Y);
            }
        }

        IEnumerator<int> OpenGates(char when)
        {
            foreach (Prop p in Props)
                if (p.Kind == PropKind.Gate && p.When == when && !p.Gone) return Quest.GateOpens(Field.Now, this, p);
            return null;
        }

        /// Do all the plates carry something? (none: no)
        /// While someone stands where a stone should lie, the gate is up; it falls again behind them.
        public bool GatesHeld;
#if T_PLATE
        string feetSeen = "";
#endif
        public void HoldGates(Field f, bool up)
        {
            if (GatesHeld == up) return;
            GatesHeld = up;
#if T_PLATE
            feetSeen += up ? "up " : "down ";
#endif
            foreach (Prop p in Props) {
                if (p.Kind != PropKind.Gate || p.When != 'o' || p.Gone) continue;
                if (up) RaiseGate(p.X, p.Y);
                else LowerGate(p.X, p.Y);
                f.Shake = 6;
                Synth.Sfx(up ? Music.switchon : Music.door);
                if (!up) f.Burst(Gfx.Smoke, 4, p.X * 32 + 16, p.Y * 32 + 60, 5);
            }
        }

        public bool PlatesDown(int px, int py)
        {
            int n = 0;
            bool all = true;
            foreach (Prop p in Props) {
                if (p.Kind != PropKind.Plate) continue;
                n++;
                bool down = p.X == px && p.Y == py;
                foreach (Prop b in Props) if (b.Kind == PropKind.Block && b.X == p.X && b.Y == p.Y) down = true;
                if (!down) all = false;
                int i = p.Y * W + p.X;
                if (Deco[i] == T.PLATE || Deco[i] == T.PLATED) Deco[i] = down ? T.PLATED : T.PLATE;
            }
            return n > 0 && all;
        }

        public void Unlight()
        {
            foreach (Lamp l in Lamps) {
                if (!l.Lit || (l.Spool && l.BW > 0)) continue;
                l.Lit = false;
                Deco[l.Y * W + l.X] = l.Spool ? T.SPOOL : l.Crystal ? T.CRYS : T.BRAZ;
                for (int i = Lights.Count - 1; i >= 0; i--)
                    if (Lights[i].X == l.X * 32 + 16 && Lights[i].Y == l.Y * 32 + (l.Spool ? 14 : 8)) Lights.RemoveAt(i);
            }
        }

        // ---- maps drawn with letters
        int nextId;

        /// A map from rows of letters: the kinds of ground of Paint, and things on `floor`:
        /// t torch, I pillar, u rubble, r rock, s jackal, k cobra, O obelisk, q reeds, w lily, p palm, m mangrove;
        /// D a lamp for the Shade to put out; K knot, Z road stone, P spool, x lampflax, : salt; a blank is a drop; T a wood; H heartwood, a mushrooms that glow, e flowers;
        /// R cracked rock, X thorns, B block, o plate, L lock and G gate (two rows: l, g), b brazier, Y crystal,
        /// * tablet, C chest, S lantern, 1-9 packs of foes, f loners, n people, &lt; and &gt; stairs up and down.
        /// The lists say what each letter is, in reading order.
        protected void Letters(char floor, string[] rows)
        {
            Size(rows[0].Length, rows.Length, floor);
            nextId = Number * Party.PerMap;
            for (int y = 0; y < H; y++, Game.Breathe()) {
                string row = rows[y];
                for (int x = 0; x < W; x++) {
                    char c = row[x];
                    if (c == 't') c = '#';
                    else if (c == 'w') c = '~';
                    if ("#_.,\"~=^- T:".IndexOf(c) >= 0) cells[y * W + x] = c;
                }
            }
            int lamp = 0, gate = 0, tablet = 0, chest = 0, loner = 0, packed = 0, who = 0, stair = 0, spool = 0, dark = 0;
            for (int y = 0; y < H; y++, Game.Breathe()) {
                string row = rows[y];
                for (int x = 0; x < W; x++) {
                    char c = row[x];
                    switch (c) {
                    case 't': Torch(x, y); break;
                    case 'I': Put(T.PILLAR, x, y - 1, 1, 2, 1, 1); break;
                    case 's': Put(T.STATUE, x, y - 1, 1, 2, 1, 1); break;
                    case 'k': Put(T.SNAKEST, x, y - 1, 1, 2, 1, 1); break;
                    case 'O': Put(T.OBEL, x, y - 2, 1, 3, 2, 1); break;
                    case 'u': Put(T.RUBBLE, x, y); break;
                    case 'r': Put(T.ROCK, x, y); break;
                    case 'q': Deco[y * W + x] = T.REEDS; break;
                    case 'w': Deco[y * W + x] = T.LILY; break;
                    case 'p': Palm(x, y); break;
                    case 'm': Put(T.MANGRO, x - 1, y - 2, 3, 3, 2, 0); Block(x, y, 1, 1); break;
                    case 'R': AddProp(PropKind.Rock, x, y, nextId++); break;
                    case 'X': AddProp(PropKind.Thorn, x, y, nextId++); break;
                    case 'H': AddProp(PropKind.Tree, x, y, nextId++); break;
                    case 'K': AddProp(PropKind.Knot, x, y, nextId++); break;
                    case 'Z': AddProp(PropKind.Stone, x, y, 0); break;
                    case 'P': SpoolAt(spool++, x, y, nextId++); break;
                    case 'D': ShadowAt(dark++, x, y, nextId++); break;
                    case 'x': Flat(T.FLAX, x, y, 1, 1); Lights.Add(new Light(x * 32 + 16, y * 32 + 12, 0.8f, 0xFF604818)); break;
                    case 'a': Put(T.MUSH, x, y); Lights.Add(new Light(x * 32 + 16, y * 32 + 18, 1.1f, 0xFF605820)); break;
                    case 'e': Flat(T.FLOWER, x, y, 1, 1); break;
                    case 'L': AddProp(PropKind.Lock, x, y, nextId++); break;
                    case 'G': AddProp(PropKind.Gate, x, y, nextId++).When = GateWhen[gate++]; break;
                    case 'o': AddProp(PropKind.Plate, x, y, 0); break;
                    case '*': AddProp(PropKind.Tablet, x, y, 0).Text = Tablets()[tablet++]; break;
                    case 'S': SaveLamp(x, y, StartSave); break;
                    case 'C': {
                        int id = nextId++;
                        AddChest(Party.Drawn + id, x, y, Goods[chest * 2], Goods[chest * 2 + 1]);
                        chest++;
                        break;
                    }
                    case 'b': case 'Y': {
                        int n = lamp++;
                        bool lit = LampsStart();
                        var l = new Lamp { X = x, Y = y, Lit = lit, Crystal = c == 'Y', Order = LampOrder == null ? 0 : LampOrder[n] };
                        Lamps.Add(l);
                        Put(lit ? (l.Crystal ? T.CRYS_L : T.BRAZ_L) : l.Crystal ? T.CRYS : T.BRAZ, x, y);
                        if (lit) Lights.Add(new Light(x * 32 + 16, y * 32 + 8, 2.2f, l.Crystal ? 0xFF706030 : 0xFF184470));
                        break;
                    }
                    case 'f': AddFoe(Loners[loner++], x, y, 0); break;
                    case 'n': Person(who++, x, y); break;
                    case '<': Put(T.STAIRS_U, x, y, 1, 1, 0, 0); Stair(stair++, x, y); break;
                    case '>': Put(T.STAIRS_D, x, y, 1, 1, 0, 0); Stair(stair++, x, y); break;
                    default:
                        if (c >= '1' && c <= '9') AddFoe(Packs[packed++], x, y, c - '0');
                        break;
                    }
                }
            }
            // blocks last: they remember what lies beneath
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    if (rows[y][x] == 'B') AddProp(PropKind.Block, x, y, 0);
        }

        // what the letters stand for, set before Letters
        protected string GateWhen = "";
        protected int[] Goods;                  // chests: item, count
        protected int[] LampOrder;
        protected FoeKind[] Loners, Packs;
        protected virtual string[] Tablets() => null;
        protected virtual void Person(int n, int x, int y) { }
        protected virtual void Stair(int n, int x, int y) { }
        protected virtual void SpoolAt(int n, int x, int y, int id) { }
        protected virtual void ShadowAt(int n, int x, int y, int id) { }

        // the braziers burn already when the gate they open is open
        bool LampsStart()
        {
            foreach (Prop p in Props) if (p.Kind == PropKind.Gate && p.When == 'b' && p.Gone) return true;
            return false;
        }
    }
}
