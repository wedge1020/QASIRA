// People.cs -- who walks about on a map: the party, townspeople, foes. Who they are is in the other half, a game's own src/Folk.cs:
// the rows of its people, its foes and what they can do, and the pictures that only it has.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Dir
    {
        public const int Down = 0, Up = 1, Left = 2, Right = 3;
        public static readonly int[] DX = { 0, 0, -1, 1 };
        public static readonly int[] DY = { 1, -1, 0, 0 };
        public static int Of(float dx, float dy) =>
            Math.Abs(dx) > Math.Abs(dy) ? (dx < 0 ? Left : Right) : dy < 0 ? Up : Down;
    }

    public partial class Actor
    {
        public const int Attack = 12, Cast = 16, Hurt = 17, Down = 18, Cheer = 19;
        public const int NewRows = 20;          // a Row from here up is in Actors2Tex
        public const int QamarRows = 40;        // and from here up in ActorsTex again: a weaver, a merchant, Master Layl, an old man
        static readonly int[] walk = { 0, 1, 0, 2 };

        public float X, Y, Z;                   // the feet, and the height over the ground
        public int Dir;
        public int Row;                         // the People row
        public int Pose = -1;                   // a cell to hold instead of walking
        public int Steps;                       // how far it has walked, for the legs
        public int Flash;                       // frames of white blinking
        public int Emote = -1, EmoteTime;
        public bool Hidden;
        public bool Dance;                      // jumps for joy while it cheers
        // a walk that a script ordered
        public bool Walking;
        float toX, toY, pace;

        protected virtual bool Shadow => ShadowWhen(Z);

        public virtual void Draw(int camX, int camY)
        {
            int x = (int)X - camX, y = (int)Y - camY;
            if (Hidden || x < -90 || y < -20 || x > 730 || y > 520) return;
            if (Shadow) Gfx.Ui(Gfx.Shadow, x, y - 2);
            int hop = 0;
            if (Dance) {                        // up with the arms, down again; each in turn
                int t = (Game.Frame + Row * 5) % 32;
                hop = t < 16 ? t * (16 - t) / 6 : 0;
                Pose = t < 18 ? Cheer : -1;
            }
            Sprite(x, y - (int)Z - hop);
            if (EmoteTime > 0) { EmoteTime--; Gfx.Ui(Gfx.Emote + Emote, x, y - 46); }
        }

        /// The picture alone, with the feet at (x, y) of the screen: for the cast (Cast.cs), as large as Gfx.Size says.
        public virtual void Portray(int x, int y) => Sprite(x, y);

        protected virtual void Sprite(int x, int y)
        {
            if (Flash > 0 && --Flash / 3 % 2 == 1) return;
            int cell = Pose >= 0 ? Pose : Dir * 3 + walk[Steps / 8 & 3];
            if (!OwnSprite(x, y)) Cell(Row, cell, x, y);
        }

        /// One cell of a People row, wherever its picture is.
        public static void Cell(int row, int cell, int x, int y)
        {
            if (OwnCell(row, cell, x, y)) return;
            if (row >= QamarRows) Gfx.Actor(Gfx.People3 + (row - QamarRows) * 20 + cell, x, y);
            else if (row < NewRows) Gfx.Actor(Gfx.People + row * 20 + cell, x, y);
            else Gfx.Actor2(Gfx.People2 + (row - NewRows) * 20 + cell, x, y);
        }

        public void Show(int emote) { Emote = emote; EmoteTime = 60; }

        public void WalkTo(float x, float y, float pace)
        {
            toX = x; toY = y; this.pace = pace;
            Walking = true;
        }

        /// A frame of an ordered walk.
        public void StepWalk()
        {
            if (!Walking) return;
            float dx = toX - X, dy = toY - Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
            if (d <= pace) { X = toX; Y = toY; Walking = false; Steps = 0; return; }
            X += dx / d * pace;
            Y += dy / d * pace;
            Dir = Qasira.Dir.Of(dx, dy);
            Steps++;
        }

        public void Face(Actor o) { Dir = Qasira.Dir.Of(o.X - X, o.Y - Y); }
        public float Distance(Actor o) { float dx = o.X - X, dy = o.Y - Y; return (float)Math.Sqrt(dx * dx + dy * dy); }
    }

    public partial class Npc : Actor
    {
        public string Id;
        public bool Wanders;
        public int Look = -1;                   // a row of the Big foes, for one who was a foe
        public float HomeX, HomeY;
        int timer;

        public Npc(string id, int row, float x, float y, int dir)
        {
            Id = id; Row = row; X = HomeX = x; Y = HomeY = y; Dir = dir;
            timer = 60 + Game.Roll(120);
        }

        protected override void Sprite(int x, int y)
        {
            if (OwnPicture(x, y)) return;
            if (Look < 0) base.Sprite(x, y);
            else Gfx.Actor(Gfx.Big + Look * 4 + (Game.Frame / 24 & 1), x, y);
        }

        public void Idle(Area a, Actor player)
        {
            if (!Wanders || Walking || --timer > 0) return;
            timer = 80 + Game.Roll(160);
            int d = Game.Roll(4);
            float x = X + Qasira.Dir.DX[d] * 32, y = Y + Qasira.Dir.DY[d] * 32;
            Dir = d;
            if (Math.Abs(x - HomeX) > 70 || Math.Abs(y - HomeY) > 70 || !a.Free(x, y) || player.Distance(this) < 60) return;
            WalkTo(x, y, 1);
        }
    }

    /// How a foe fights when it does not just strike (Battle.FoeAct plays them).
    public enum Trick { None, Fire, Venom, Dance, Curse, Slam, Shade, Bolt, Wave, Guardian }

    /// Which pictures a foe has: sheets of ActorsTex and of Actors2Tex. (Small4 and Boss4 are Embers': Foe.OwnPicture.)
    public enum Sheet { Small, Big, Boss, Small2, Big2, Boss2, Small3, Boss3, Small4, Boss4 }

    public partial class FoeInfo
    {
        readonly string en, es, fr;
        public string Name => Tr(en, es, fr);
        public int Hp, Atk, Mag, Def, Spd, Xp, Gold;
        public Element Weak, Resist;
        public float Speed;                     // walking, in the field
        public int Drop = -1;                   // an item, one time in six
        public Sheet Sheet;
        public int Row, Tint = Color.White;
        public Trick Trick;
        public bool Woven;                      // made of thread: what a blade cuts, closes again; magic does not (Battle.Phys)
        public bool Calm;                       // nobody can hurt it (Battle: Unit.Safe); it is still when the others are gone
        public bool Still;                      // it never moves from its place
        public bool Guardian;                   // counts as a boss for the difficulty, though it has not got a boss's picture
        public bool Stays;                      // beaten, it can still be seen: it only stops, or sits down
        public bool Flies, Hovers;              // it is in the air: high and quick, or low and slow
        public int Every = 2;                   // the trick comes each so many turns
        readonly string trickEn, trickEs, trickFr;
        public string TrickName => Tr(trickEn, trickEs, trickFr);
        public bool IsBig => Sheet == Sheet.Big || Sheet == Sheet.Big2;
        public bool IsBoss => Sheet == Sheet.Boss || Sheet == Sheet.Boss2 || Sheet == Sheet.Boss3 || Sheet == Sheet.Boss4;

        public FoeInfo(string en, string es, string fr, int hp, int atk, int mag, int def, int spd, int xp, int gold, float speed,
                       Element weak, Element resist, int drop,
                       Sheet sheet, int row, int tint, Trick trick, int every, string trickEn, string trickEs, string trickFr)
        {
            this.en = en; this.es = es; this.fr = fr; Hp = hp; Atk = atk; Mag = mag; Def = def; Spd = spd; Xp = xp; Gold = gold; Speed = speed;
            Weak = weak; Resist = resist; Drop = drop;
            Sheet = sheet; Row = row; Tint = tint; Trick = trick; Every = every; this.trickEn = trickEn; this.trickEs = trickEs; this.trickFr = trickFr;
        }
    }

    public partial class Foe : Actor
    {
        public FoeKind Kind;
        public FoeInfo Info;
        public int Hp;
        public int Pack;                        // foes of a pack fight together; 0: a loner, for the sabre
        public float HomeX, HomeY;
        public int Stun;
        public bool Dead;
        public float PushX, PushY;
        int timer;
        float vx, vy;

        public int MaxHp;
        public bool IsBig => Info.IsBig;
        public bool IsBoss => Info.IsBoss;
        /// Counts as a boss for the difficulty.
        public bool IsGuardian => IsBoss || Info.Guardian;
        public int Height => IsBoss ? 130 : IsBig ? 74 : 40;

        public Foe(FoeKind k, float x, float y, int pack)
        {
            Kind = k;
            Info = FoeInfo.Of[(int)k];
            Hp = MaxHp = (int)(Info.Hp * Party.FoeHealth(IsGuardian));
            X = HomeX = x; Y = HomeY = y;
            Pack = pack;
            Dir = Game.Roll(2) + 2;
            timer = Game.Roll(60);
        }

        public override void Draw(int camX, int camY) => DrawAtFrame(camX, camY, Game.Frame, false);

        public void DrawInactive(int camX, int camY, int frame) => DrawAtFrame(camX, camY, frame, true);

        void DrawAtFrame(int camX, int camY, int frame, bool inactive)
        {
            int x = (int)X - camX, y = (int)Y - camY;
            if (Hidden || x < -90 || y < -20 || x > 730 || y > 500) return;
            if (Info.Sheet != Sheet.Boss4) {
                int shadow = IsBig || IsBoss ? Gfx.BigShadow : Gfx.Shadow;
                if (inactive) Gfx.UiTinted(shadow, x, y - 2, 0xFFFFFF | Gfx.InactiveFoeAlpha);
                else Gfx.Ui(shadow, x, y - 2);
            }
            SpriteAtFrame(x, y - (int)Z - Lift(frame), frame, inactive);
        }

        public override void Portray(int x, int y) => Sprite(x, y - Lift(Game.Frame) * Gfx.Size);

        /// How high it floats now, if it is one that does.
        int Lift(int frame)
        {
            return Info.Flies ? 12 + (int)(Math.Sin(frame * 0.12 + HomeX) * 4) : Info.Hovers ? 4 + (int)(Math.Sin(frame * 0.05) * 5) : 0;
        }

        protected override void Sprite(int x, int y) => SpriteAtFrame(x, y, Game.Frame, false);

        void SpriteAtFrame(int x, int y, int frame, bool inactive)
        {
            if (Dead && BeatenPicture(x, y, frame, inactive)) return;
            if (!inactive && Flash > 0) Flash--;
            int beat = frame / 14 + (int)HomeX & 1;
            bool hurt = !inactive && (Flash > 0 && Flash / 3 % 2 == 1 || Pose == Hurt);
            int c = hurt ? 3 : !inactive && Pose == Attack ? 2 : IsBig || IsBoss || Dir != Qasira.Dir.Right ? beat : 4 + beat;
            Video.SetMultiplyColor(inactive ? (Info.Tint & 0xFFFFFF) | Gfx.InactiveFoeAlpha : Info.Tint);
            if (!OwnPicture(c, x, y)) switch (Info.Sheet) {
            case Sheet.Small: Gfx.Actor(Gfx.Small + Info.Row * 6 + c, x, y); break;
            case Sheet.Big: Gfx.Actor(Gfx.Big + Info.Row * 4 + c, x, y); break;
            case Sheet.Boss: Gfx.Actor(Gfx.Boss + c, x, y); break;
            case Sheet.Small2: Gfx.Actor2(Gfx.Small2 + Info.Row * 6 + c, x, y); break;
            case Sheet.Big2: Gfx.Actor2(Gfx.Big2 + Info.Row * 4 + c, x, y); break;
            case Sheet.Boss2: Gfx.Actor2(Gfx.Boss2 + Info.Row * 4 + c, x, y); break;
            case Sheet.Small3: Gfx.Actor2(Gfx.Small3 + c, x, y); break;
            case Sheet.Boss3: Gfx.Actor2(Gfx.Boss3 + c, x, y); break;
            }
            Video.SetMultiplyColor(Color.White);
        }

        /// A frame in the field: loners hunt whoever comes near, packs keep their ground.
        public void Think(Area a, Actor player)
        {
            if (PushX != 0 || PushY != 0) {
                if (a.Free(X + PushX, Y + PushY)) { X += PushX; Y += PushY; }
                PushX *= 0.8f; PushY *= 0.8f;
                if (Math.Abs(PushX) + Math.Abs(PushY) < 0.5f) PushX = PushY = 0;
            }
            if (Stun > 0) { Stun--; return; }
            float d = Distance(player);
            if (Info.Calm || Info.Still) return;
            if (Pack == 0 && d < 150) {
                vx = (player.X - X) / (d + 0.1f) * Info.Speed;
                vy = (player.Y - Y) / (d + 0.1f) * Info.Speed;
            } else if (--timer <= 0) {
                timer = 40 + Game.Roll(80);
                vx = vy = 0;
                if (!IsBoss && Game.Roll(3) != 0) {
                    vx = (Game.Roll(201) - 100) * 0.006f;
                    vy = (Game.Roll(201) - 100) * 0.006f;
                    float range = Pack > 0 ? 24 : 90;
                    if (X < HomeX - range) vx = 0.5f;
                    if (X > HomeX + range) vx = -0.5f;
                    if (Y < HomeY - range) vy = 0.5f;
                    if (Y > HomeY + range) vy = -0.5f;
                }
            }
            if (vx != 0) Dir = vx < 0 ? Qasira.Dir.Left : Qasira.Dir.Right;
            if (a.Free(X + vx, Y)) X += vx;
            if (a.Free(X, Y + vy)) Y += vy;
        }
    }
}
