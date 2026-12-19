// People.cs -- who walks about on a map: the party, townspeople, foes.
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

    public class Actor
    {
        public const int Attack = 12, Cast = 16, Hurt = 17, Down = 18, Cheer = 19;
        static readonly int[] walk = { 0, 1, 0, 2 };

        public float X, Y, Z;                   // the feet, and the height over the ground
        public int Dir;
        public int Row;                         // the People row
        public int Pose = -1;                   // a cell to hold instead of walking
        public int Steps;                       // how far it has walked, for the legs
        public int Flash;                       // frames of white blinking
        public int Emote = -1, EmoteTime;
        public bool Hidden;
        // a walk that a script ordered
        public bool Walking;
        float toX, toY, pace;

        public virtual void Draw(int camX, int camY)
        {
            int x = (int)X - camX, y = (int)Y - camY;
            if (Hidden || x < -90 || y < -20 || x > 730 || y > 470) return;
            Gfx.Ui(Gfx.Shadow, x, y - 2);
            Sprite(x, y - (int)Z);
            if (EmoteTime > 0) { EmoteTime--; Gfx.Ui(Gfx.Emote + Emote, x, y - 46); }
        }

        protected virtual void Sprite(int x, int y)
        {
            if (Flash > 0 && --Flash / 3 % 2 == 1) return;
            int cell = Pose >= 0 ? Pose : Dir * 3 + walk[Steps / 8 & 3];
            Gfx.Actor(Gfx.People + Row * 20 + cell, x, y);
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

    public class Npc : Actor
    {
        public string Id;
        public bool Wanders;
        public float HomeX, HomeY;
        int timer;

        public Npc(string id, int row, float x, float y, int dir)
        {
            Id = id; Row = row; X = HomeX = x; Y = HomeY = y; Dir = dir;
            timer = 60 + Game.Roll(120);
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

    public enum FoeKind { Jelly, Scorp, Batty, Cobra, Jackal, Wisp, Skel, Bandit, Mummy, Golem, Shade }

    public class FoeInfo
    {
        readonly string en, es;
        public string Name => Tr(en, es);
        public int Hp, Atk, Mag, Def, Spd, Xp, Gold;
        public Element Weak, Resist;
        public float Speed;                     // walking, in the field
        public int Drop = -1;                   // an item, one time in six

        public FoeInfo(string en, string es, int hp, int atk, int mag, int def, int spd, int xp, int gold, float speed,
                       Element weak, Element resist, int drop)
        {
            this.en = en; this.es = es; Hp = hp; Atk = atk; Mag = mag; Def = def; Spd = spd; Xp = xp; Gold = gold; Speed = speed;
            Weak = weak; Resist = resist; Drop = drop;
        }

        public static readonly FoeInfo[] Of = {
            new FoeInfo("Sand Jelly", "Gelatina", 20, 11, 4, 3, 6, 8, 7, 0.7f, Element.Ice, Element.None, 0),
            new FoeInfo("Scorpion", "Escorpión", 28, 14, 4, 6, 8, 12, 10, 1.1f, Element.Ice, Element.None, 0),
            new FoeInfo("Cave Bat", "Murciélago", 26, 17, 6, 4, 13, 14, 9, 1.5f, Element.Light, Element.None, 0),
            new FoeInfo("Cobra", "Cobra", 40, 18, 7, 6, 9, 18, 14, 1.2f, Element.Ice, Element.None, 2),
            new FoeInfo("Jackal", "Chacal", 30, 15, 4, 4, 11, 14, 11, 1.6f, Element.Fire, Element.None, 0),
            new FoeInfo("Night Wisp", "Fuego Fatuo", 40, 12, 18, 4, 10, 22, 14, 1.0f, Element.Light, Element.Fire, 2),
            new FoeInfo("Rust Skeleton", "Esqueleto", 60, 25, 6, 10, 9, 28, 20, 1.0f, Element.Light, Element.Ice, 1),
            new FoeInfo("Zahir the Veil", "Zahir el Velado", 190, 18, 10, 7, 10, 110, 130, 1.0f, Element.None, Element.None, -1),
            new FoeInfo("Mummy King", "Rey Momia", 210, 30, 17, 11, 8, 95, 100, 0.8f, Element.Fire, Element.Ice, 1),
            new FoeInfo("Sand Golem", "Gólem de Arena", 250, 33, 6, 17, 6, 105, 90, 0.7f, Element.Spark, Element.Fire, 3),
            new FoeInfo("Shade, Lamp-Eater", "Sombra Devoralámparas", 1150, 46, 33, 12, 12, 900, 500, 0f, Element.Light, Element.None, -1),
        };
    }

    public class Foe : Actor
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

        public bool IsBig => Kind >= FoeKind.Bandit && Kind < FoeKind.Shade;
        public int Height => Kind == FoeKind.Shade ? 130 : IsBig ? 74 : 40;

        public Foe(FoeKind k, float x, float y, int pack)
        {
            Kind = k;
            Info = FoeInfo.Of[(int)k];
            Hp = Info.Hp;
            X = HomeX = x; Y = HomeY = y;
            Pack = pack;
            Dir = Game.Roll(2) + 2;
            timer = Game.Roll(60);
        }

        public override void Draw(int camX, int camY)
        {
            int x = (int)X - camX, y = (int)Y - camY;
            if (Hidden || x < -90 || y < -20 || x > 730 || y > 500) return;
            Gfx.Ui(Kind >= FoeKind.Bandit ? Gfx.BigShadow : Gfx.Shadow, x, y - 2);
            int lift = Kind == FoeKind.Batty || Kind == FoeKind.Wisp ? 12 + (int)(Math.Sin(Game.Frame * 0.12 + HomeX) * 4) :
                       Kind == FoeKind.Shade ? 4 + (int)(Math.Sin(Game.Frame * 0.05) * 5) : 0;
            Sprite(x, y - (int)Z - lift);
        }

        protected override void Sprite(int x, int y)
        {
            if (Flash > 0) Flash--;
            int beat = Game.Frame / 14 + (int)HomeX & 1;
            bool hurt = Flash > 0 && Flash / 3 % 2 == 1 || Pose == Hurt;
            if (Kind >= FoeKind.Bandit) {
                int cell = hurt ? 3 : Pose == Attack ? 2 : beat;
                if (Kind == FoeKind.Shade) Gfx.Actor(Gfx.Boss + cell, x, y);
                else Gfx.Actor(Gfx.Big + ((int)Kind - (int)FoeKind.Bandit) * 4 + cell, x, y);
                return;
            }
            int c = hurt ? 3 : Pose == Attack ? 2 : Dir == Qasira.Dir.Right ? 4 + beat : beat;
            Gfx.Actor(Gfx.Small + (int)Kind * 6 + c, x, y);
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
            if (Pack == 0 && d < 150) {
                vx = (player.X - X) / (d + 0.1f) * Info.Speed;
                vy = (player.Y - Y) / (d + 0.1f) * Info.Speed;
            } else if (--timer <= 0) {
                timer = 40 + Game.Roll(80);
                vx = vy = 0;
                if (Kind != FoeKind.Shade && Game.Roll(3) != 0) {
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
