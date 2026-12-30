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
        public const int NewRows = 20;          // a Row from here up is in Actors2Tex
        public const int QamarRows = 40;        // and from here up in ActorsTex again: a weaver, a merchant, Master Layl, an old man
        public const int LoomRow = 60, MothRow = 61;    // the great loom, which stands still; the hurt moth
        /// From here up in CastTex: the people of this story.
        public const int CastRows = 80, Samira = 80, Yunus = 81, Dalila = 82, Omar = 83, Herald = 84, One = 85, Zara = 86, King = 87, Sahar = 88;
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

        /// Things on a bench or a bed throw no shadow of their own.
        protected virtual bool Shadow => Z == 0;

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
            if (Row >= CastRows) Gfx.ActorC((Row - CastRows) * 20 + cell, x, y);
            else if (Row == LoomRow) Gfx.Actor2(Gfx.Loom, x, y);
            else if (Row == MothRow) Gfx.Actor2(Gfx.Small3 + (Z > 0 ? Game.Frame / 6 & 1 : 0), x, y);
            else if (Row >= QamarRows) Gfx.Actor(Gfx.People3 + (Row - QamarRows) * 20 + cell, x, y);
            else if (Row < NewRows) Gfx.Actor(Gfx.People + Row * 20 + cell, x, y);
            else Gfx.Actor2(Gfx.People2 + (Row - NewRows) * 20 + cell, x, y);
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
        public int Look = -1;                   // a row of the Big foes, for one who was a foe
        public bool Big;                        // (the smoke) it has grown
        public bool Smoke;                      // the small cold thing: a wisp the colour of an empty hearth
        public int Pic = -1;                    // a picture of CastTex that stands still: a thing, not a person
        public int Statue = -1;                 // a cell of the guardians' pictures, in stone
        public bool Zero;                       // Number Zero, who has stopped
        public int Tint = Color.White;          // (of a statue)
        public float HomeX, HomeY;
        int timer;

        public Npc(string id, int row, float x, float y, int dir)
        {
            Id = id; Row = row; X = HomeX = x; Y = HomeY = y; Dir = dir;
            timer = 60 + Game.Roll(120);
        }

        protected override bool Shadow => Z == 0 && Pic < 0 && Statue < 0;

        protected override void Sprite(int x, int y)
        {
            if (Pic >= 0) Gfx.ActorC(Pic, x, y);
            else if (Statue >= 0) {
                Video.SetMultiplyColor(Tint);
                Gfx.Actor2(Statue, x, y);
                Video.SetMultiplyColor(Color.White);
            } else if (Smoke) {
                Video.SetMultiplyColor(0xFF6C4858);
                int by = y - 6 - (int)(Math.Sin(Game.Frame * 0.08) * 3);
                if (Big) Gfx.ActorBig(Gfx.Small + 5 * 6 + (Game.Frame / 16 & 1), x, by, 1.5f);
                else Gfx.Actor(Gfx.Small + 5 * 6 + (Game.Frame / 16 & 1), x, by);
                Video.SetMultiplyColor(Color.White);
            } else if (Zero) {
                Video.SetMultiplyColor(FoeInfo.Of[(int)FoeKind.NumberZero].Tint);
                Gfx.Actor2(Gfx.Big2, x, y);
                Video.SetMultiplyColor(Color.White);
            } else if (Look < 0) base.Sprite(x, y);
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

    public enum FoeKind { Jelly, Scorp, Jackal, GlassScorp, Bat, Draught, Cog, Boiler, NumberZero,
        // chapter two: the King's road, the Star Tower
        Vulture, Scarab, Dust, Spider, Sentry, Moth, Imp, Orrery,
        // chapter three: the Ironroot Mine, the Whisperwood
        GloomBat, OreSpider, Cinder, CoalGolem, Warden, DuskWolf, Toad, Glow, MossGolem }

    /// How a foe fights when it does not just strike (Battle.FoeAct plays them).
    public enum Trick { None, Fire, Venom, Dance, Curse, Slam, Shade, Bolt, Wave, Guardian }

    /// Which pictures a foe has: sheets of ActorsTex and of Actors2Tex.
    public enum Sheet { Small, Big, Boss, Small2, Big2, Boss2, Small3, Boss3 }

    public class FoeInfo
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
        public int Every = 2;                   // the trick comes each so many turns
        readonly string trickEn, trickEs, trickFr;
        public string TrickName => Tr(trickEn, trickEs, trickFr);
        public bool IsBig => Sheet == Sheet.Big || Sheet == Sheet.Big2;
        public bool IsBoss => Sheet == Sheet.Boss || Sheet == Sheet.Boss2 || Sheet == Sheet.Boss3;

        public FoeInfo(string en, string es, string fr, int hp, int atk, int mag, int def, int spd, int xp, int gold, float speed,
                       Element weak, Element resist, int drop,
                       Sheet sheet, int row, int tint, Trick trick, int every, string trickEn, string trickEs, string trickFr)
        {
            this.en = en; this.es = es; this.fr = fr; Hp = hp; Atk = atk; Mag = mag; Def = def; Spd = spd; Xp = xp; Gold = gold; Speed = speed;
            Weak = weak; Resist = resist; Drop = drop;
            Sheet = sheet; Row = row; Tint = tint; Trick = trick; Every = every; this.trickEn = trickEn; this.trickEs = trickEs; this.trickFr = trickFr;
        }

        public static readonly FoeInfo[] Of = {
            // name, hp, attack, magic, defense, speed, xp, gold, pace, weak, resists, drop, picture, trick
            new FoeInfo("Sand Jelly", "Gelatina", "Gelée des Sables", 20, 11, 4, 3, 6, 8, 7, 0.7f, Element.Ice, Element.None, 0, Sheet.Small, 0, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Scorpion", "Escorpión", "Scorpion", 28, 14, 4, 6, 8, 12, 10, 1.1f, Element.Ice, Element.None, 0, Sheet.Small, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Jackal", "Chacal", "Chacal", 28, 14, 4, 4, 11, 13, 11, 1.6f, Element.Fire, Element.None, 0, Sheet.Small, 4, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Glass Scorpion", "Escorpión de Vidrio", "Scorpion de Verre", 74, 17, 6, 8, 9, 40, 40, 1.0f, Element.Fire, Element.Ice, 1, Sheet.Small, 1, 0xFFFFE8C8, Trick.Venom, 3, "Splinter", "Esquirla", "Éclat"),
            new FoeInfo("Cellar Bat", "Murciélago de Sótano", "Chauve-souris de Cave", 30, 16, 6, 4, 13, 14, 9, 1.5f, Element.Light, Element.None, 0, Sheet.Small, 2, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Cold Draught", "Corriente Fría", "Courant d'Air", 36, 12, 16, 4, 10, 20, 12, 1.0f, Element.Fire, Element.Ice, 2, Sheet.Small, 5, 0xFFE8C8B8, Trick.Fire, 2, "Cold Breath", "Aliento Frío", "Souffle Froid"),
            new FoeInfo("Runaway Cog", "Engranaje Suelto", "Rouage en Fuite", 40, 17, 10, 9, 11, 22, 18, 1.3f, Element.Spark, Element.Fire, 0, Sheet.Small2, 4, Color.White, Trick.Bolt, 3, "Static", "Estática", "Statique"),
            new FoeInfo("Old Boiler", "Caldera Vieja", "Vieille Chaudière", 170, 24, 8, 11, 6, 70, 70, 0.7f, Element.Ice, Element.Fire, 3, Sheet.Big, 2, 0xFF90A0C8, Trick.Slam, 3, "Blown Lid", "Tapa Volada", "Couvercle Sauté"),
            new FoeInfo("Number Zero", "Número Cero", "Numéro Zéro", 420, 25, 12, 10, 8, 180, 120, 0f, Element.Spark, Element.Fire, -1, Sheet.Big2, 0, 0xFF7088B8, Trick.Slam, 3, "Lights Out", "Apagón", "Extinction"),
            new FoeInfo("Vulture", "Buitre", "Vautour", 62, 25, 8, 7, 15, 34, 24, 1.8f, Element.Spark, Element.None, 0, Sheet.Small2, 2, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Scarab", "Escarabajo", "Scarabée", 72, 27, 8, 14, 10, 38, 30, 1.2f, Element.Ice, Element.None, 0, Sheet.Small2, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Dust Devil", "Remolino", "Tourbillon de Sable", 64, 20, 24, 6, 13, 40, 28, 1.2f, Element.Light, Element.None, 2, Sheet.Small, 5, 0xFF80C0FF, Trick.Bolt, 3, "Grit", "Arenilla", "Sable aux Yeux"),
            new FoeInfo("Brass Spider", "Araña de Latón", "Araignée de Laiton", 70, 28, 20, 11, 13, 42, 34, 1.3f, Element.Spark, Element.None, 4, Sheet.Small2, 4, Color.White, Trick.Bolt, 3, "Static", "Estática", "Statique"),
            new FoeInfo("Brass Sentry", "Centinela de Latón", "Sentinelle de Laiton", 230, 34, 12, 15, 9, 100, 90, 0.8f, Element.Spark, Element.Fire, 1, Sheet.Big2, 0, Color.White, Trick.Slam, 3, "Halberd Sweep", "Barrido", "Balayage"),
            new FoeInfo("Lost Moth", "Polilla Perdida", "Papillon Perdu", 58, 24, 22, 6, 16, 42, 30, 1.5f, Element.Fire, Element.None, 2, Sheet.Small3, 0, Color.White, Trick.Venom, 3, "Wing Dust", "Polvo de Alas", "Poudre d'Ailes"),
            new FoeInfo("Homeless Dark", "Oscuridad sin Casa", "Noir sans Logis", 74, 24, 26, 8, 15, 48, 38, 1.4f, Element.Light, Element.None, 5, Sheet.Small2, 3, Color.White, Trick.Bolt, 2, "Dark Spark", "Chispa Oscura", "Étincelle Noire"),
            new FoeInfo("The Orrery", "El Planetario", "Le Planétaire", 1150, 34, 24, 13, 12, 480, 400, 0f, Element.Spark, Element.None, -1, Sheet.Boss2, 0, Color.White, Trick.Guardian, 2, "Falling Planets", "Caída de Planetas", "Chute de Planètes"),
            new FoeInfo("Gloom Bat", "Murciélago Lóbrego", "Chauve-souris Noire", 96, 36, 12, 10, 18, 62, 42, 1.6f, Element.Light, Element.None, 2, Sheet.Small, 2, 0xFFC080A0, Trick.None, 0, "", "", ""),
            new FoeInfo("Ore Spider", "Araña de Mena", "Araignée de Minerai", 122, 38, 24, 16, 14, 70, 52, 1.3f, Element.Fire, Element.None, 4, Sheet.Small2, 4, 0xFF8090A0, Trick.Bolt, 3, "Iron Web", "Red de Hierro", "Toile de Fer"),
            new FoeInfo("Cinder Wisp", "Fuego de Ceniza", "Feu de Cendre", 104, 28, 36, 10, 15, 72, 50, 1.1f, Element.Ice, Element.Fire, 2, Sheet.Small, 5, 0xFF4080FF, Trick.Fire, 2, "Cinders", "Cenizas", "Escarbilles"),
            new FoeInfo("Coal Golem", "Gólem de Carbón", "Golem de Charbon", 380, 46, 12, 20, 8, 170, 150, 0.7f, Element.Ice, Element.Fire, 3, Sheet.Big, 2, 0xFF607078, Trick.Slam, 3, "Rockfall", "Derrumbe", "Éboulis"),
            new FoeInfo("The Warden", "El Guardián", "Le Gardien", 1950, 60, 20, 18, 12, 760, 600, 0f, Element.Spark, Element.None, -1, Sheet.Big2, 0, 0xFF9898B0, Trick.Slam, 3, "Ironfall", "Caída de Hierro", "Chute de Fer"),
            new FoeInfo("Dusk Wolf", "Lobo del Ocaso", "Loup du Crépuscule", 132, 43, 10, 13, 17, 80, 56, 1.7f, Element.Fire, Element.None, 0, Sheet.Small, 4, 0xFFC09090, Trick.None, 0, "", "", ""),
            new FoeInfo("Bramble Toad", "Sapo de Zarza", "Crapaud des Ronces", 148, 42, 26, 14, 11, 84, 60, 1.0f, Element.Fire, Element.None, 0, Sheet.Small2, 0, 0xFF80C0D0, Trick.Venom, 3, "Thorn Spit", "Escupir Espinas", "Crachat d'Épines"),
            new FoeInfo("Marsh Glow", "Luz del Pantano", "Lueur des Marais", 118, 28, 40, 11, 16, 86, 62, 1.1f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFF80FFC0, Trick.Fire, 2, "Green Fire", "Fuego Verde", "Feu Vert"),
            new FoeInfo("Moss Golem", "Gólem de Musgo", "Golem de Mousse", 460, 57, 14, 21, 8, 210, 170, 0.7f, Element.Fire, Element.Ice, 3, Sheet.Big, 2, 0xFF70C080, Trick.Slam, 3, "Falling Bough", "Rama Caída", "Branche Tombante"),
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

        public int MaxHp;
        public bool IsBig => Info.IsBig;
        public bool IsBoss => Info.IsBoss;
        /// Counts as a boss for the difficulty, though it has a Big foe's picture.
        public bool IsGuardian => IsBoss || Kind == FoeKind.NumberZero || Kind == FoeKind.Warden;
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
            int shadow = IsBig || IsBoss ? Gfx.BigShadow : Gfx.Shadow;
            if (inactive) Gfx.UiTinted(shadow, x, y - 2, 0xFFFFFF | Gfx.InactiveFoeAlpha);
            else Gfx.Ui(shadow, x, y - 2);
            SpriteAtFrame(x, y - (int)Z - Lift(frame), frame, inactive);
        }

        public override void Portray(int x, int y) => Sprite(x, y - Lift(Game.Frame) * Gfx.Size);

        /// How high it floats now, if it is one that does.
        int Lift(int frame)
        {
            return Kind == FoeKind.Bat || Kind == FoeKind.Draught || Kind == FoeKind.Vulture || Kind == FoeKind.Dust || Kind == FoeKind.Moth || Kind == FoeKind.Imp || Kind == FoeKind.GloomBat || Kind == FoeKind.Cinder || Kind == FoeKind.Glow ? 12 + (int)(Math.Sin(frame * 0.12 + HomeX) * 4) : Kind == FoeKind.Orrery ? 4 + (int)(Math.Sin(frame * 0.05) * 5) : 0;
        }

        protected override void Sprite(int x, int y) => SpriteAtFrame(x, y, Game.Frame, false);

        void SpriteAtFrame(int x, int y, int frame, bool inactive)
        {
            if (!inactive && Flash > 0) Flash--;
            int beat = frame / 14 + (int)HomeX & 1;
            bool hurt = !inactive && (Flash > 0 && Flash / 3 % 2 == 1 || Pose == Hurt);
            int c = hurt ? 3 : !inactive && Pose == Attack ? 2 : IsBig || IsBoss || Dir != Qasira.Dir.Right ? beat : 4 + beat;
            Video.SetMultiplyColor(inactive ? (Info.Tint & 0xFFFFFF) | Gfx.InactiveFoeAlpha : Info.Tint);
            switch (Info.Sheet) {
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
