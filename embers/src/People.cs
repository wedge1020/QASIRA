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
        public const int ShadeRow = 44, OneRow = 45;    // the Shade as a hero, and Tik's eldest brother (art/sea_art.py)
        public const int ShortRows = 50;        // people of Marsa, with the walking cells only
        public const int WeeperRow = 62;        // the Weeper at peace
        public const int LoomRow = 60, MothRow = 61;    // the great loom, which stands still; the hurt moth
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

        public virtual void Draw(int camX, int camY)
        {
            int x = (int)X - camX, y = (int)Y - camY;
            if (Hidden || x < -90 || y < -20 || x > 730 || y > 470) return;
            Gfx.Ui(Gfx.Shadow, x, y - 2);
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
            if (Row == LoomRow) Gfx.Actor2(Gfx.Loom, x, y);
            else if (Row == MothRow) Gfx.Actor2(Gfx.Small3 + (Z > 0 ? Game.Frame / 6 & 1 : 0), x, y);
            else if (Row == WeeperRow) Gfx.Actor2(Gfx.Boss4 + (Pose >= 0 ? Pose : 3), x, y + (Game.Frame / 50 & 1) * 2);
            else Cell(Row, cell, x, y);
        }

        /// One cell of a People row, wherever its picture is.
        public static void Cell(int row, int cell, int x, int y)
        {
            if (row >= ShortRows) Gfx.Actor(Gfx.People4 + (row - ShortRows) * 12 + (cell < 12 ? cell : 0), x, y);
            else if (row >= QamarRows) Gfx.Actor(Gfx.People3 + (row - QamarRows) * 20 + cell, x, y);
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

    public class Npc : Actor
    {
        public string Id;
        public bool Wanders;
        public int Look = -1;                   // a row of the Big foes, for one who was a foe
        public bool Beaten;                     // Zahir, sitting among the stars he sees
        public float HomeX, HomeY;
        int timer;

        public Npc(string id, int row, float x, float y, int dir)
        {
            Id = id; Row = row; X = HomeX = x; Y = HomeY = y; Dir = dir;
            timer = 60 + Game.Roll(120);
        }

        protected override void Sprite(int x, int y)
        {
            if (Beaten) Gfx.Actor2(Gfx.Beaten + (Game.Frame / 12 & 1), x, y);
            else if (Look < 0) base.Sprite(x, y);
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

    public enum FoeKind { Jelly, Scorp, Batty, Cobra, Jackal, Wisp, Skel, Bandit, Mummy, Golem, Shade,
        EmberJelly, StoneScorp, Vulture, Scarab, Spider, Sentry, Orrery,
        Toad, BogCobra, MarshWisp, Croc, Serpent,
        GoldSkel, Imp, SandMummy, RedGolem, SunKing,
        // the second act: the wilds, the Ironroot Mine, the Whisperwood
        DuskWolf, GloomBat, CinderWisp, OreSpider, CoalGolem, IronWarden,
        BrambleToad, MossGolem, Lantern, OldRoot,
        // the Salt and the House of Looms
        SaltScorp, Mirage, SaltGolem, ClothMoth, LoomSpider, RagKing, LongVeil,
        // the far side of the Salt, and what is under it (Sea.cs)
        BrineHound, SaltCrab, Glare, Drowned, Lampfish, BrineJelly, BlackEel, AnchorGolem, Goad, Weeper }

    /// How a foe fights when it does not just strike (Battle.FoeAct plays them).
    public enum Trick { None, Fire, Venom, Dance, Curse, Slam, Shade, Bolt, Wave, Guardian }

    /// Which pictures a foe has: sheets of ActorsTex and of Actors2Tex.
    public enum Sheet { Small, Big, Boss, Small2, Big2, Boss2, Small3, Boss3, Small4, Boss4 }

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
        public bool Calm;                       // nobody can hurt it (Battle: Unit.Safe); it is still when the others are gone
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

        public static readonly FoeInfo[] Of = {
            new FoeInfo("Sand Jelly", "Gelatina", "Gelée des Sables", 20, 11, 4, 3, 6, 8, 7, 0.7f, Element.Ice, Element.None, 0, Sheet.Small, 0, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Scorpion", "Escorpión", "Scorpion", 28, 14, 4, 6, 8, 12, 10, 1.1f, Element.Ice, Element.None, 0, Sheet.Small, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Cave Bat", "Murciélago", "Chauve-souris", 26, 17, 6, 4, 13, 14, 9, 1.5f, Element.Light, Element.None, 0, Sheet.Small, 2, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Cobra", "Cobra", "Cobra", 40, 18, 7, 6, 9, 18, 14, 1.2f, Element.Ice, Element.None, 2, Sheet.Small, 3, Color.White, Trick.Venom, 3, "Venom Spit", "Veneno", "Crachat Venimeux"),
            new FoeInfo("Jackal", "Chacal", "Chacal", 30, 15, 4, 4, 11, 14, 11, 1.6f, Element.Fire, Element.None, 0, Sheet.Small, 4, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Night Wisp", "Fuego Fatuo", "Feu Follet", 40, 12, 18, 4, 10, 22, 14, 1.0f, Element.Light, Element.Fire, 2, Sheet.Small, 5, Color.White, Trick.Fire, 2, "Blue Fire", "Fuego Azul", "Feu Bleu"),
            new FoeInfo("Rust Skeleton", "Esqueleto", "Squelette Rouillé", 60, 25, 6, 10, 9, 28, 20, 1.0f, Element.Light, Element.Ice, 1, Sheet.Small, 6, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Zahir the Veil", "Zahir el Velado", "Zahir le Voilé", 190, 18, 10, 7, 10, 110, 130, 1.0f, Element.None, Element.None, -1, Sheet.Big, 0, Color.White, Trick.Dance, 3, "Veil Dance", "Danza del Velo", "Danse du Voile"),
            new FoeInfo("Mummy King", "Rey Momia", "Roi Momie", 210, 30, 17, 11, 8, 95, 100, 0.8f, Element.Fire, Element.Ice, 1, Sheet.Big, 1, Color.White, Trick.Curse, 2, "Dry Curse", "Maldición Seca", "Malédiction Sèche"),
            new FoeInfo("Sand Golem", "Gólem de Arena", "Golem de Sable", 250, 33, 6, 17, 6, 105, 90, 0.7f, Element.Spark, Element.Fire, 3, Sheet.Big, 2, Color.White, Trick.Slam, 3, "Landslide", "Avalancha", "Avalanche"),
            new FoeInfo("Shade, Lamp-Eater", "Sombra Devoralámparas", "Ombre Mangeuse de Lampes", 2600, 70, 44, 22, 14, 900, 500, 0f, Element.Light, Element.None, -1, Sheet.Boss, 0, Color.White, Trick.Shade, 2, "Smoke Wave", "Ola de Humo", "Vague de Fumée"),
            new FoeInfo("Ember Jelly", "Gelatina Ígnea", "Gelée de Braise", 62, 34, 20, 10, 8, 34, 40, 0.8f, Element.Ice, Element.Fire, 0, Sheet.Small, 0, 0xFF70A0FF, Trick.Fire, 3, "Spit Ember", "Escupir Brasa", "Crache-Braise"),
            new FoeInfo("Stone Scorpion", "Escorpión Pétreo", "Scorpion de Pierre", 74, 38, 8, 17, 9, 40, 48, 1.1f, Element.Ice, Element.None, 0, Sheet.Small, 1, 0xFFE0B8A0, Trick.None, 0, "", "", ""),
            new FoeInfo("Vulture", "Buitre", "Vautour", 66, 37, 10, 9, 15, 40, 44, 1.8f, Element.Spark, Element.None, 0, Sheet.Small2, 2, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Scarab", "Escarabajo", "Scarabée", 80, 42, 10, 20, 10, 50, 68, 1.2f, Element.Ice, Element.None, 1, Sheet.Small2, 1, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Brass Spider", "Araña de Latón", "Araignée de Laiton", 70, 40, 22, 15, 13, 46, 56, 1.3f, Element.Spark, Element.None, 4, Sheet.Small2, 4, Color.White, Trick.Bolt, 3, "Static", "Estática", "Statique"),
            new FoeInfo("Brass Sentry", "Centinela de Latón", "Sentinelle de Laiton", 210, 46, 14, 20, 9, 120, 180, 0.8f, Element.Spark, Element.Fire, 1, Sheet.Big2, 0, Color.White, Trick.Slam, 3, "Halberd Sweep", "Barrido", "Balayage"),
            new FoeInfo("The Orrery", "El Planetario", "Le Planétaire", 1100, 50, 32, 18, 12, 520, 800, 0f, Element.Spark, Element.None, -1, Sheet.Boss2, 0, Color.White, Trick.Guardian, 2, "Falling Planets", "Caída de Planetas", "Chute de Planètes"),
            new FoeInfo("Bog Toad", "Sapo del Cenagal", "Crapaud des Marais", 108, 48, 20, 14, 8, 66, 72, 0.9f, Element.Spark, Element.None, 0, Sheet.Small2, 0, Color.White, Trick.Venom, 3, "Sticky Tongue", "Lengua Pegajosa", "Langue Collante"),
            new FoeInfo("Reed Cobra", "Cobra de Juncos", "Cobra des Roseaux", 100, 51, 26, 14, 12, 70, 80, 1.4f, Element.Ice, Element.None, 2, Sheet.Small, 3, 0xFFFFE0A0, Trick.Venom, 3, "Venom Spit", "Veneno", "Crachat Venimeux"),
            new FoeInfo("Marsh Light", "Fuego del Pantano", "Feu des Marais", 92, 30, 44, 10, 13, 74, 84, 1.1f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFF90FFA0, Trick.Fire, 2, "Green Fire", "Fuego Verde", "Feu Vert"),
            new FoeInfo("Crocodile", "Cocodrilo", "Crocodile", 320, 58, 16, 20, 9, 190, 260, 1.0f, Element.Ice, Element.None, 1, Sheet.Big2, 1, Color.White, Trick.Dance, 3, "Double Bite", "Doble Dentellada", "Double Morsure"),
            new FoeInfo("Moon Serpent", "Sierpe Lunar", "Serpent de Lune", 1700, 58, 42, 20, 14, 820, 1200, 0f, Element.Spark, Element.Ice, -1, Sheet.Boss2, 1, Color.White, Trick.Guardian, 2, "Cold Tide", "Marea Fría", "Marée Froide"),
            new FoeInfo("Gilded Bones", "Huesos Dorados", "Os Dorés", 140, 64, 16, 24, 11, 100, 120, 1.1f, Element.Light, Element.Ice, 1, Sheet.Small, 6, 0xFF80E0FF, Trick.None, 0, "", "", ""),
            new FoeInfo("Shadow Imp", "Diablillo", "Diablotin d'Ombre", 120, 52, 48, 14, 17, 100, 104, 1.5f, Element.Light, Element.None, 5, Sheet.Small2, 3, Color.White, Trick.Bolt, 2, "Dark Spark", "Chispa Oscura", "Étincelle Noire"),
            new FoeInfo("Royal Mummy", "Momia Real", "Momie Royale", 420, 68, 40, 22, 9, 260, 320, 0.8f, Element.Fire, Element.Ice, 3, Sheet.Big, 1, Color.White, Trick.Curse, 2, "Dry Curse", "Maldición Seca", "Malédiction Sèche"),
            new FoeInfo("Red Golem", "Gólem Rojo", "Golem Rouge", 440, 72, 14, 32, 7, 270, 300, 0.7f, Element.Spark, Element.Fire, 1, Sheet.Big, 2, 0xFF90A0FF, Trick.Slam, 3, "Landslide", "Avalancha", "Avalanche"),
            new FoeInfo("The Sun King", "El Rey Sol", "Le Roi Soleil", 2200, 67, 47, 24, 13, 1300, 1600, 0f, Element.Ice, Element.Fire, -1, Sheet.Boss2, 2, Color.White, Trick.Guardian, 2, "Noon Without Mercy", "Mediodía sin Piedad", "Midi sans Pitié"),
            // the second act: pictures of the first act, tinted, until they have their own
            new FoeInfo("Dusk Wolf", "Lobo del Ocaso", "Loup du Crépuscule", 165, 76, 10, 20, 17, 110, 90, 1.7f, Element.Fire, Element.None, 0, Sheet.Small, 4, 0xFFC09090, Trick.None, 0, "", "", ""),
            new FoeInfo("Gloom Bat", "Murciélago Lóbrego", "Chauve-souris Noire", 135, 72, 20, 18, 19, 100, 80, 1.6f, Element.Light, Element.None, 2, Sheet.Small, 2, 0xFFC080A0, Trick.None, 0, "", "", ""),
            new FoeInfo("Cinder Wisp", "Fuego de Ceniza", "Feu de Cendre", 145, 44, 64, 16, 15, 120, 100, 1.1f, Element.Ice, Element.Fire, 2, Sheet.Small, 5, 0xFF4080FF, Trick.Fire, 2, "Cinders", "Cenizas", "Escarbilles"),
            new FoeInfo("Ore Spider", "Araña de Mena", "Araignée de Minerai", 165, 76, 30, 26, 14, 120, 110, 1.3f, Element.Fire, Element.None, 4, Sheet.Small2, 4, 0xFF8090A0, Trick.Bolt, 3, "Iron Web", "Red de Hierro", "Toile de Fer"),
            new FoeInfo("Coal Golem", "Gólem de Carbón", "Golem de Charbon", 570, 86, 14, 34, 7, 320, 340, 0.7f, Element.Ice, Element.Fire, 3, Sheet.Big, 2, 0xFF607078, Trick.Slam, 3, "Rockfall", "Derrumbe", "Éboulis"),
            new FoeInfo("The Iron Warden", "El Guardián de Hierro", "Le Gardien de Fer", 2300, 77, 30, 28, 11, 1400, 1500, 0f, Element.Spark, Element.None, -1, Sheet.Big2, 0, 0xFF9898B0, Trick.Slam, 3, "Ironfall", "Caída de Hierro", "Chute de Fer"),
            new FoeInfo("Bramble Toad", "Sapo de Zarza", "Crapaud des Ronces", 190, 78, 34, 20, 11, 135, 110, 1.0f, Element.Fire, Element.None, 0, Sheet.Small2, 0, 0xFF80C0D0, Trick.Venom, 3, "Thorn Spit", "Escupir Espinas", "Crachat d'Épines"),
            new FoeInfo("Moss Golem", "Gólem de Musgo", "Golem de Mousse", 600, 86, 18, 34, 7, 350, 360, 0.7f, Element.Fire, Element.Ice, 3, Sheet.Big, 2, 0xFF70C080, Trick.Slam, 3, "Falling Bough", "Rama Caída", "Branche Tombante"),
            new FoeInfo("Lost Lantern", "Farol Perdido", "Lanterne Perdue", 160, 46, 66, 16, 16, 135, 120, 1.1f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFF80FFC0, Trick.Fire, 2, "False Light", "Luz Falsa", "Fausse Lumière"),
            new FoeInfo("The Old Root", "La Raíz Vieja", "La Vieille Racine", 2500, 70, 46, 24, 13, 1800, 1800, 0f, Element.Fire, Element.Ice, -1, Sheet.Boss2, 1, 0xFF60D8A0, Trick.Guardian, 2, "All the Leaves", "Todas las Hojas", "Toutes les Feuilles"),
            new FoeInfo("Salt Scorpion", "Escorpión de Sal", "Scorpion de Sel", 200, 88, 14, 28, 13, 170, 150, 1.2f, Element.Fire, Element.Ice, 0, Sheet.Small, 1, 0xFFFFE8E0, Trick.None, 0, "", "", ""),
            new FoeInfo("Mirage", "Espejismo", "Mirage", 175, 50, 74, 18, 18, 180, 170, 1.2f, Element.Light, Element.Fire, 2, Sheet.Small, 5, 0xFFFFC0E0, Trick.Bolt, 2, "Glare", "Resplandor", "Éblouissement"),
            new FoeInfo("Salt Golem", "Gólem de Sal", "Golem de Sel", 700, 94, 18, 38, 7, 420, 420, 0.7f, Element.Fire, Element.Ice, 3, Sheet.Big, 2, 0xFFFFE0E0, Trick.Slam, 3, "Crust Breaker", "Rompecostra", "Brise-Croûte"),
            new FoeInfo("Cloth Moth", "Polilla de Tela", "Mite de Toile", 170, 78, 62, 16, 19, 190, 160, 1.5f, Element.Fire, Element.None, 2, Sheet.Small3, 0, Color.White, Trick.Venom, 3, "Dust of Sleep", "Polvo de Sueño", "Poudre de Sommeil") { Woven = true },
            new FoeInfo("Loom Spider", "Araña del Telar", "Araignée du Métier", 210, 86, 50, 24, 15, 210, 190, 1.3f, Element.Spark, Element.None, 4, Sheet.Small2, 4, 0xFFFFD0C0, Trick.Bolt, 3, "Tight Thread", "Hilo Tenso", "Fil Tendu") { Woven = true },
            new FoeInfo("Patchwork King", "Rey de Retales", "Roi de Chiffons", 640, 92, 66, 26, 10, 460, 480, 0.8f, Element.Fire, Element.Ice, 3, Sheet.Big, 1, 0xFFFFD8C0, Trick.Curse, 2, "Loose Ends", "Cabos Sueltos", "Bouts de Fil") { Woven = true },
            new FoeInfo("The Long Veil", "El Velo Largo", "Le Long Voile", 2800, 78, 52, 26, 15, 2400, 2400, 0f, Element.Light, Element.Ice, -1, Sheet.Boss3, 0, Color.White, Trick.Guardian, 2, "Nine Hundred Years", "Novecientos Años", "Neuf Cents Ans") { Woven = true },
            // the far side of the Salt, and what is under it
            new FoeInfo("Brine Hound", "Can de Salmuera", "Chien de Saumure", 250, 96, 30, 24, 18, 260, 190, 1.7f, Element.Fire, Element.Ice, 0, Sheet.Small, 4, 0xFFFFE8D0, Trick.Dance, 4, "Double Bite", "Doble Dentellada", "Double Morsure"),
            new FoeInfo("Salt Crab", "Cangrejo de Sal", "Crabe de Sel", 280, 92, 20, 40, 11, 270, 220, 0.9f, Element.Spark, Element.Ice, 1, Sheet.Small4, 2, Color.White, Trick.None, 0, "", "", ""),
            new FoeInfo("Glare", "Resol", "Éclat", 210, 50, 88, 18, 17, 260, 200, 1.2f, Element.Dark, Element.Light, 2, Sheet.Small, 5, 0xFFF0FFFF, Trick.Fire, 2, "White Noon", "Mediodía Blanco", "Midi Blanc"),
            new FoeInfo("Drowned Sailor", "Marinero Ahogado", "Matelot Noyé", 300, 100, 40, 30, 13, 300, 260, 1.0f, Element.Light, Element.Ice, 1, Sheet.Small, 6, 0xFFE0E090, Trick.Venom, 4, "Old Shanty", "Vieja Saloma", "Vieille Chanson"),
            new FoeInfo("Lampfish", "Pez Farol", "Poisson-Lanterne", 260, 84, 74, 24, 15, 300, 240, 1.1f, Element.Dark, Element.Light, 2, Sheet.Small4, 0, Color.White, Trick.Bolt, 2, "Come Closer", "Acércate", "Approche Donc"),
            new FoeInfo("Brine Jelly", "Gelatina Salobre", "Gelée Saumâtre", 330, 80, 66, 20, 10, 290, 210, 0.8f, Element.Spark, Element.Ice, 0, Sheet.Small, 0, 0xFFFFC890, Trick.Venom, 3, "Sting", "Picadura", "Piqûre"),
            new FoeInfo("Black Eel", "Anguila Negra", "Anguille Noire", 270, 100, 60, 22, 19, 310, 250, 1.5f, Element.Spark, Element.Dark, 4, Sheet.Small, 3, 0xFFA07868, Trick.Bolt, 3, "Slow Lightning", "Rayo Lento", "Éclair Lent"),
            new FoeInfo("Anchor Golem", "Gólem del Ancla", "Golem à l'Ancre", 900, 112, 30, 38, 9, 700, 620, 0.7f, Element.Spark, Element.Ice, 3, Sheet.Big, 2, 0xFFD8B880, Trick.Slam, 3, "Drop Anchor", "Echar el Ancla", "Jeter l'Ancre"),
            new FoeInfo("Goad", "Aguijón", "Aiguillon", 650, 60, 44, 26, 5, 700, 400, 0f, Element.Dark, Element.Light, -1, Sheet.Small4, 1, Color.White, Trick.Bolt, 1, "Look at the Light", "Mira la Luz", "Regarde la Lumière"),
            new FoeInfo("The Weeper", "La Que Llora", "La Pleureuse", 4000, 84, 44, 30, 14, 1200, 0, 0f, Element.None, Element.None, -1, Sheet.Boss4, 0, Color.White, Trick.Guardian, 2, "The Whole Sea", "El Mar Entero", "La Mer Entière") { Calm = true },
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
        /// Counts as a boss for the difficulty: the Iron Warden too, though it has a Big foe's picture.
        public bool IsGuardian => IsBoss || Kind == FoeKind.IronWarden || Kind == FoeKind.Goad;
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
            return     Kind == FoeKind.Batty || Kind == FoeKind.Wisp || Kind == FoeKind.Vulture || Kind == FoeKind.MarshWisp || Kind == FoeKind.Imp || Kind == FoeKind.GloomBat || Kind == FoeKind.CinderWisp || Kind == FoeKind.Lantern || Kind == FoeKind.Mirage || Kind == FoeKind.ClothMoth || Kind == FoeKind.Glare || Kind == FoeKind.Lampfish ? 12 + (int)(Math.Sin(frame * 0.12 + HomeX) * 4) :
                       Kind == FoeKind.Shade || Kind == FoeKind.Orrery || Kind == FoeKind.LongVeil ? 4 + (int)(Math.Sin(frame * 0.05) * 5) : 0;
        }

        protected override void Sprite(int x, int y) => SpriteAtFrame(x, y, Game.Frame, false);

        void SpriteAtFrame(int x, int y, int frame, bool inactive)
        {
            if (Dead && Kind == FoeKind.Bandit) {
                if (inactive) Video.SetMultiplyColor(0xFFFFFF | Gfx.InactiveFoeAlpha);
                Gfx.Actor2(Gfx.Beaten + (frame / 12 & 1), x, y);
                if (inactive) Video.SetMultiplyColor(Color.White);
                return;
            }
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
            case Sheet.Big2:
                int region = Gfx.Big2 + Info.Row * 4 + c;
                if (Kind == FoeKind.Croc) {
                    // his picture is clear where the green should be: that goes behind it
                    bool right = Dir == Qasira.Dir.Right;
                    if (right) { Gfx.Actor2Mirrored(Gfx.CrocFill + c, x, y); Gfx.Actor2Mirrored(region, x, y); }
                    else { Gfx.Actor2(Gfx.CrocFill + c, x, y); Gfx.Actor2(region, x, y); }
                } else Gfx.Actor2(region, x, y);
                break;
            case Sheet.Boss2: Gfx.Actor2(Gfx.Boss2 + Info.Row * 4 + c, x, y); break;
            case Sheet.Small3: Gfx.Actor2(Gfx.Small3 + c, x, y); break;
            case Sheet.Boss3: Gfx.Actor2(Gfx.Boss3 + c, x, y); break;
            case Sheet.Small4: Gfx.Actor(Gfx.Small4 + Info.Row * 6 + c, x, y); break;
            case Sheet.Boss4: Gfx.Actor2(Gfx.Boss4 + c, x, y); break;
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
            if (Info.Calm || Kind == FoeKind.Goad) return;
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
