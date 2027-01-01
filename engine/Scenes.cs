// Scenes.cs -- the title, the pause menu, the shop and the credits of both games. What they show of one game comes from its own
// Chapters (the title's list), Quest (the tools), Atlas (the map page), Credits, and the tables in src/Heroes.cs.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public class TitleScene : Scene
    {
        int t, at;
        bool hasSave;
        string note;
        int noteTime;
        bool choosing;                          // New Game was picked: how hard?
        int level;
        static bool languageKnown;              // chosen here, or read from the saved game
        int chapter = -1;                       // a chapter picked (a game's own Chapters.cs), -1: from the start
        static bool opened;                     // the code was entered since power-on: the menu has Chapters
        static readonly Button[] code = { Button.Up, Button.Up, Button.Down, Button.Down, Button.Left, Button.Right, Button.Left, Button.Right, Button.B, Button.A };
        int entered;                            // how much of it, so far
        int fanfare;                            // frames until the title's song goes on
        const int ChapterRow = 2, FanfareTime = 200;
        static int Rows => opened ? 4 : 3;
        static int LanguageRow => Rows - 1;
        bool listing;                           // Chapters was picked: which one?
        int pick;

        public override void Enter()
        {
            Synth.Play(Music.title);
            hasSave = Slots.Any();
            if (!languageKnown) { Party.PeekLanguage(); languageKnown = true; }
            at = hasSave ? 1 : 0;
#if T_SPANISH
            Lang.Now = 1;
#elif T_FRENCH
            Lang.Now = 2;
#endif
        }

        /// Follows the code, button by button; true when its last one has just been pressed.
        bool CodeDone()
        {
            for (int b = 0; b < 11; b++) {
                if (!In.IsPressed((Button)b)) continue;
                if ((Button)b == code[entered]) entered++;
                else entered = (Button)b != Button.Up ? 0 : entered == 2 ? 2 : 1;      // one Up too many is still two
                if (entered == code.Length) { entered = 0; return true; }
            }
            return false;
        }

        public override void Update()
        {
            t++;
            if (noteTime > 0) noteTime--;
            if (t < 30 || Game.Fading) return;
            if (fanfare > 0 && --fanfare == 0) Synth.Play(Music.title);
            if (choosing) {
                level = Pad.Move(level, 3, 1);
                if (Pad.Back) { choosing = false; Synth.Sfx(Music.cancel); return; }
                if (!Pad.Ok) return;
                Synth.Sfx(Music.confirm);
                if (chapter >= 0) {
                    // the walk through the maps before it takes some seconds in the last chapters: in the dark
                    int n = chapter;
                    Difficulty mode = (Difficulty)level;
                    Game.Blink(() => {
                        Game.Current = Chapters.Begin(n, mode);
#if T_MENU
                        // the test (tests/play.sh, menu): the text screen keeps what nothing draws over
                        Console.WriteLine($"chapter {n} starts: {Chapters.Name(n)}, level {Party.All[0].Level}");
                        while (true) Time.EndFrame();
#endif
                        Game.Current.Enter();
                    });
                    return;
                }
                Party.NewGame();
                Party.Mode = (Difficulty)level;
                Game.Go(new VignetteScene());       // the opening's pictures, then the first scene
                return;
            }
            if (listing) {
                pick = Pad.Move(pick, Chapters.Count, 1);
                if (Pad.Back) { listing = false; Synth.Sfx(Music.cancel); return; }
                if (!Pad.Ok) return;
                Synth.Sfx(Music.confirm);
                listing = false;
                chapter = pick;
                choosing = true;
                level = 1;
                return;
            }
            if (!opened && CodeDone()) {
                // (the A that ends it picks nothing)
                opened = true;
                at = ChapterRow;
                Synth.Play(Music.tool);
                fanfare = FanfareTime;
                note = Tr("The chapters are open!", "¡Los capítulos están abiertos!", "Les chapitres sont ouverts !");
                noteTime = FanfareTime;
                return;
            }
            at = Pad.Move(at, Rows, 1);
            if (at == LanguageRow && (Pad.Ok || Pad.Left || Pad.Right)) { Turn(Pad.Left ? -1 : 1); Synth.Sfx(Music.confirm); return; }
            if (!Pad.Ok && (fanfare > 0 || !In.IsPressed(Button.Start))) return;       // many end the code with START: not a pick
            if (at == 0) {
                Synth.Sfx(Music.confirm);
                choosing = true;
                chapter = -1;
                level = 1;
                return;
            }
            if (opened && at == ChapterRow) {
                Synth.Sfx(Music.confirm);
                listing = true;
                return;
            }
            if (hasSave) { Synth.Sfx(Music.confirm); SlotMenu.Load(this); return; }
            // nothing to continue: why?
            try { Party.Load(0); }
            catch (SaveException e) {
                Synth.Sfx(Music.buzz);
                note = e.Message;
                noteTime = 180;
            }
        }

        public static string OptionsHelp(int level) => level == 0 ? Tr("For the story. Foes are gentle.", "Para disfrutar la historia.", "Pour l'histoire. Des ennemis doux.") :
            level == 1 ? Tr("Foes hit harder. Bring vials.", "Pegan más fuerte. Trae rocío.", "Ils cognent plus. Prévoyez la rosée.") : Tr("No mercy, and time never waits.", "Sin piedad, y el tiempo no espera.", "Sans pitié, et le temps n'attend pas.");

        public override void Draw()
        {
            Video.SelectTexture(TitleTex);
            Video.SelectRegion(0);
            Video.DrawRegionAt(0, 0);
            // the stars of the upper sky twinkle
            for (int i = 0; i < 14; i++) {
                int x = (i * 197 + 41) % 640, y = (i * 53 + 17) % 110;
                if ((t / 9 + i * 5) % 23 < 2) Gfx.Glow(x, y, 0.12f, 0xFFB0A0A0);
            }
            // ... and all of it does for the fanfare
            if (fanfare > 0)
                for (int i = 0; i < 48; i++)
                    if ((t / 4 + i * 7) % 12 < 4) Gfx.Glow((i * 211 + 29) % 640, (i * 67 + 11) % 190, 0.2f, 0xFF90E0FF);
            Gfx.Ui(Gfx.Logo, 320, 22 - Math.Max(0, 40 - t));
            if (choosing) {
                Gfx.Window(100, 240, 440, 112);
                for (int i = 0; i < 3; i++)
                    Gfx.Text(144, 251 + i * 22, Party.ModeNames((Difficulty)i), i == level ? Gfx.GoldInk : Gfx.Ink);
                Gfx.Ui(Gfx.Hand, 138 + (Game.Frame / 12 & 1) * 2, 261 + level * 22);
                Gfx.Text(120, 322, OptionsHelp(level), Gfx.Dim);
                return;
            }
            if (listing) {
                const int Shown = 14;
                int n = Math.Min(Chapters.Count, Shown), x = Chapters.ListX, top = 340 - n * 22, first = Math.Clamp(pick - Shown / 2, 0, Chapters.Count - n);
                Gfx.Window(x, top - 12, Chapters.ListW, n * 22 + 18);
                if (first > 0) Gfx.Text(x + Chapters.ListW - 20, top, "^", Gfx.GoldInk);
                if (first + n < Chapters.Count) Gfx.UiZoom(Gfx.Arrow, x + Chapters.ListW - 16, top + n * 22 - 2, 0.6f, 0.6f);
                for (int j = 0; j < n; j++) {
                    int i = first + j;
                    Gfx.Text(x + 44, top + j * 22, Chapters.Name(i), i == pick ? Gfx.GoldInk : Gfx.Ink);
                    if (Chapters.LevelOf(i) > 0) Gfx.Text(x + 316, top + j * 22, $"{Tr("Lv", "Nv", "Nv")} {Chapters.LevelOf(i)}", Gfx.Dim);
                }
                Gfx.Ui(Gfx.Hand, x + 38 + (Game.Frame / 12 & 1) * 2, top + 10 + (pick - first) * 22);
                return;
            }
            int y0 = 341 - Rows * 22;
            Gfx.Window(212, y0 - 11, 216, Rows * 22 + 20);
            Gfx.Text(256, y0, Tr("New Game", "Nueva partida", "Nouvelle partie"), at == 0 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(256, y0 + 22, Tr("Continue", "Continuar", "Continuer"), !hasSave ? Gfx.Dim : at == 1 ? Gfx.GoldInk : Gfx.Ink);
            if (opened) Gfx.Text(256, y0 + ChapterRow * 22, Tr("Chapters", "Capítulos", "Chapitres"), at == ChapterRow ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(256, y0 + LanguageRow * 22, Tr("< English >", "< Español >", "< Français >"), at == LanguageRow ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Ui(Gfx.Hand, 250 + (Game.Frame / 12 & 1) * 2, y0 + 10 + at * 22);
            if (noteTime > 0) Gfx.Centered(320, y0 - 37, note, Gfx.Ink);
        }
    }

    /// Start: the party, its gear, its bag and tools, its techs, the options.
    public class PauseMenu : Scene
    {
        readonly Field field;
        int page;
        int at, who;
        bool choosing;
        const int PartyPage = 0, GearPage = 1, BagPage = 2, ToolPage = 3, TechPage = 4, OptionPage = 6, Pages = 7;
        public const int MapPage = 5;
        static readonly string[,] pages = { { "Party", "Gear", "Bag", "Tools", "Techs", "Map", "Options" }, { "Grupo", "Equipo", "Bolsa", "Útiles", "Técnicas", "Mapa", "Opciones" }, { "Groupe", "Équipement", "Sac", "Outils", "Techs", "Carte", "Options" } };
        int scroll;                             // of the techs

        public PauseMenu(Field f) : this(f, PartyPage) { }
        public PauseMenu(Field f, int page)
        {
            field = f;
            this.page = page;
            if (page == MapPage) Atlas.Open(f);
        }

        public override bool Played => true;
        public override void Update()
        {
            if (choosing) {
                who = Pad.Move(who, Party.Members.Count, 1);
                if (Pad.Back) { choosing = false; Synth.Sfx(Music.cancel); return; }
                if (Pad.Ok) Use(Party.Members[who]);
                return;
            }
            if (Game.Fading) return;
            if (Pad.Back || In.IsPressed(Button.Start) || (page == MapPage && In.IsPressed(Button.Y))) { Synth.Sfx(Music.cancel); Game.Current = field; return; }
            if (Pad.Left || Pad.Right) {
                page = (page + (Pad.Right ? 1 : Pages - 1)) % Pages;
                at = scroll = 0;
                Synth.Sfx(Music.cursor);
                if (page == MapPage) Atlas.Open(field);
                return;
            }
            if (page == MapPage) { Atlas.Update(); return; }
            if (page == ToolPage) {
                int n = 0, pick = -1;
                for (int i = 0; i < Quest.Tools.Length; i++) if (Quest.HasTool(i)) { if (n == at) pick = i; n++; }
                at = Pad.Move(at, n, 1);
                IEnumerator<int> use = Pad.Ok && pick >= 0 ? Quest.UseTool(field, pick) : null;
                if (use != null) { Game.Current = field; field.Run(use); }
                return;
            }
            if (page == OptionPage) {
                at = Pad.Move(at, 2, 1);
                if (!Pad.Ok) return;
                Synth.Sfx(Music.confirm);
                if (at == 0) Party.Mode = (Difficulty)(((int)Party.Mode + 1) % 3);
                else Turn(1);
                return;
            }
            if (page == BagPage) {
                at = Pad.Move(at, Items.Count, 1);
                if (Pad.Ok) {
                    if (Party.Bag[at] > 0 && at == (int)Item.Bell) { RingBell(); return; }
                    if (Party.Bag[at] > 0 && at == (int)Item.Soup) {
                        Party.Bag[at]--;
                        Party.EatSoup();
                        Synth.Sfx(Music.heal);
                        return;
                    }
                    if (Party.Bag[at] > 0 && at != (int)Item.Flask) { choosing = true; who = 0; Synth.Sfx(Music.confirm); }
                    else Synth.Sfx(Music.buzz);
                }
            } else if (page == TechPage) {
                if (Pad.Ok) { who = (who + 1) % Party.Members.Count; scroll = 0; Synth.Sfx(Music.cursor); }
                int n = Party.Known(Party.Members[who]).Count;
                if (Pad.Down && scroll < n - TechRows) scroll++;
                if (Pad.Up && scroll > 0) scroll--;
            }
        }
        const int TechRows = 7;

        void RingBell()
        {
            if (field.Map.Name == Party.Rested) { Synth.Sfx(Music.buzz); return; }
            Party.Bag[(int)Item.Bell]--;
            Synth.Sfx(Music.save);
            Checkpoint.GoOn(Party.Rested, Party.RestSpot);
        }

        void Use(Hero h)
        {
            // as in battle: only Phoenix Ash gets a fallen friend up, and the rest is for the living
            bool ok = (Item)at switch {
                Item.Potion => h.Hp > 0 && h.Hp < h.MaxHp,
                Item.Honey => h.Hp > 0 && h.Hp < h.MaxHp,
                Item.Leaf => h.Hp > 0 && h.Mp < h.MaxMp,
                Item.Ash => h.Hp <= 0,
                _ => false
            };
            if (!ok) { Synth.Sfx(Music.buzz); return; }
            Party.Bag[at]--;
            if ((Item)at == Item.Ash) h.Hp = Math.Max(1, h.MaxHp / 2);
            else if ((Item)at == Item.Leaf) h.Heal(0, 25);
            else h.Heal((Item)at == Item.Potion ? 60 : 200, 0);
            Synth.Sfx(Music.heal);
            if (Party.Bag[at] == 0) choosing = false;
        }

        public override void Draw()
        {
            field.Draw();
            Video.FillRect(0, 0, 640, 360, 0xA0180A10);
            Gfx.Window(16, 12, 608, 40);
            int tab = 34;
            for (int i = 0; i < Pages; i++) {
                string name = pages[Now, i];
                Gfx.Text(tab, 22, name, i == page ? Gfx.GoldInk : Gfx.Dim);
                tab += name.Length * 10 + (Now == 0 ? 22 : 11);
            }
            Gfx.Ui(Gfx.Coin, 552, 32);
            Gfx.Text(564, 22, $"{Party.Gold}", Gfx.GoldInk);
            if (page == MapPage) { Atlas.Draw(); return; }
            if (page == ToolPage) { DrawTools(); return; }
            if (page == OptionPage) { DrawOptions(); return; }
            if (page == GearPage) { DrawGear(); return; }
            if (page == BagPage) {
                Gfx.Window(16, 60, 270, 174);
                for (int i = 0; i < Items.Count; i++) {
                    Gfx.ItemIcon(Items.Icon[i], 56, 72 + i * 22);
                    Gfx.Text(80, 70 + i * 22, Items.Name(i), Party.Bag[i] == 0 ? Gfx.Dim : i == at ? Gfx.GoldInk : Gfx.Ink);
                    Gfx.Text(244, 70 + i * 22, $"{Party.Bag[i],2}");
                }
                Gfx.Ui(Gfx.Hand, 50, 80 + at * 22);
                Gfx.Window(16, 240, 270, 112);
                Help(32, 250, 24, Items.Help(at));
                if (at != (int)Item.Flask) Gfx.Text(32, 326, choosing ? Tr("A: give   B: back", "A: dar   B: volver", "A : donner  B : retour") : Tr("A: use", "A: usar", "A : utiliser"), Gfx.Dim);
            }
            int x = page == BagPage ? 296 : 16, w = page == BagPage ? 328 : 608;
            for (int i = 0; i < Party.Members.Count; i++) {
                Hero h = Party.Members[i];
                int y = 60 + i * 98;
                if (page == TechPage && i != who) continue;
                if (page == TechPage) y = 60;
                Gfx.Window(x, y, w, 94);
                Gfx.MenuPortrait(h, x + 8, y + 8);
                int tx = x + 100;
                Gfx.Text(tx, y + 10, h.Name, Gfx.GoldInk);
                Gfx.Text(tx + 72, y + 10, h.Trade);
                Gfx.Text(tx, y + 32, $"{Tr("Level", "Nivel", "Niveau")} {h.Level}");
                Gfx.Text(tx, y + 52, $"{Tr("HP", "PV", "PV")} {h.Hp,3}/{h.MaxHp,3}", h.Hp * 4 < h.MaxHp ? Gfx.RedInk : Gfx.Ink);
                Gfx.Text(tx + 120, y + 52, $"{Tr("MP", "PM", "PM")} {h.Mp,2}/{h.MaxMp,2}", Gfx.BlueInk);
                Gfx.Text(tx + 100, y + 32, $"{Tr("Next", "Faltan", "Reste")} {Hero.XpFor(h.Level) - h.Xp}", Gfx.Dim);
                if (page == PartyPage) {
                    Gfx.Text(tx + 240, y + 10, $"{Tr("Attack ", "Ataque ", "Attaque")} {h.Attack,3}");
                    Gfx.Text(tx + 240, y + 32, $"{Tr("Magic  ", "Magia  ", "Magie  ")} {h.Magic,3}");
                    Gfx.Text(tx + 240, y + 52, $"{Tr("Defense", "Defensa", "Défense")} {h.Defense,3}");
                    Gfx.Text(tx + 380, y + 10, $"{Tr("Speed", "Rapidez", "Vitesse")} {h.Spd,2}");
                }
                if (choosing && i == who) Gfx.Ui(Gfx.Hand, x + 4, y + 46);
            }
            if (page == TechPage) {
                Gfx.Window(16, 160, 608, 190);
                List<Tech> known = Party.Known(Party.Members[who]);
                for (int i = scroll; i < known.Count && i < scroll + TechRows; i++) {
                    Tech k = known[i];
                    int y = 172 + (i - scroll) * 24;
                    Gfx.Text(30, y, k.Name, k.Partner >= 0 ? Gfx.GreenInk : Gfx.Ink);
                    Gfx.Text(162, y, $"{k.Mp,2}", Gfx.BlueInk);
                    Gfx.Text(190, y, k.Help, Gfx.Dim);
                }
                if (scroll + TechRows < known.Count) Gfx.UiZoom(Gfx.Arrow, 606, 346, 0.6f, 0.6f);
                Gfx.Text(400, 70, Tr("A: next friend", "A: otro amigo", "A : ami suivant"), Gfx.Dim);
                Gfx.Text(400, 92, Tr("Green: both friends", "Verde: entre dos", "Vert : à deux"), Gfx.GreenInk);
            }
        }

        void DrawTools()
        {
            Gfx.Window(16, 60, 270, 230);
            Gfx.Window(292, 60, 332, 230);
            int n = 0;
            for (int i = 0; i < Quest.Tools.Length; i++) {
                if (!Quest.HasTool(i)) continue;
                Gfx.Text(64, 72 + n * 22, Quest.ToolName(i), n == at ? Gfx.GoldInk : Gfx.Ink);
                if (n == at) {
                    Gfx.Glow(458, 106, 1f, 0xFF403828);
                    Gfx.ToolIcon(Quest.Icon(i), 458, 106);
                    Help(310, 146, 30, Quest.ToolHelp(i));
                }
                n++;
            }
            if (n > 0) Gfx.Ui(Gfx.Hand, 56, 82 + at * 22);
            else Gfx.Text(40, 72, Tr("Nothing yet.", "Nada todavía.", "Encore rien."), Gfx.Dim);
            Gfx.Window(16, 296, 608, 58);
            Help(34, 304, 57, Quest.Hint());
        }

        void DrawOptions()
        {
            Gfx.Window(16, 60, 608, 150);
            Gfx.Text(72, 78, $"{Tr("Difficulty", "Dificultad", "Difficulté ")}: < {Party.ModeName} >", at == 0 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(72, 102, TitleScene.OptionsHelp((int)Party.Mode), Gfx.Dim);
            Gfx.Text(72, 136, Tr("Language: < English >", "Idioma: < Español >", "Langue : < Français >"), at == 1 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Ui(Gfx.Hand, 64, at == 0 ? 88 : 146);
            Gfx.Text(72, 176, Tr("Time played: ", "Tiempo de juego: ", "Temps de jeu : ") + Game.PlayTime());
            Keys.DrawHelp(16, 212);
        }

        /// What everybody carries, what it adds, and a word about it.
        void DrawGear()
        {
            for (int i = 0; i < Party.Members.Count; i++) {
                Hero h = Party.Members[i];
                int y = 60 + i * 98;
                Gfx.Window(16, y, 608, 94);
                Gfx.MenuPortrait(h, 24, y + 8);
                Gfx.Ui(Gfx.Icon + (h.Mage ? 1 : 0), 114, y + 10);
                Gfx.Text(136, y + 8, Items.Weapon(h, h.Weapon), Gfx.GoldInk);
                Gfx.Text(330, y + 8, $"{Tr("Attack", "Ataque", "Attaque")} +{h.WeaponAttack}  {Tr("Magic", "Magia", "Magie")} +{h.WeaponMagic}");
                Gfx.Text(136, y + 28, Items.WeaponWord(h, h.Weapon), Gfx.Dim);
                Gfx.Ui(Gfx.Icon + 2, 114, y + 58);
                Gfx.Text(136, y + 56, Items.Armor(h, h.Armor), Gfx.GoldInk);
                Gfx.Text(330, y + 56, $"{Tr("Defense", "Defensa", "Défense")} +{h.Armor * 4}");
            }
        }

        public static void Help(int x, int y, int width, string s)
        {
            while (s.Length > width) {
                int cut = width;
                while (cut > 0 && !Gap(s, cut)) cut--;
                if (cut == 0) break;
                Gfx.Text(x, y, s.Substring(0, cut));
                s = s.Substring(cut + 1);
                y += 21;
            }
            Gfx.Text(x, y, s);
        }
    }

    public class ShopMenu : Scene
    {
        readonly Field field;
        int at;
        bool asking;                            // gear is paid for only after a yes
        int yes;                                // the cursor of that question: 0 no, 1 yes
        string note = "";

        readonly string title;
        readonly int best;                      // the finest gear sold here
        const int Rows = 10;

        public ShopMenu(Field f, string title, int best) { field = f; this.title = title; this.best = best; }

        // the goods: the items, then each friend's next weapon and armour
        int Count => Items.Count + Party.Members.Count * 2;
        bool IsGear => at >= Items.Count;
        Hero Wearer => Party.Members[(at - Items.Count) / 2];
        bool IsArmor => (at - Items.Count) % 2 == 1;

        void Goods(int i, out string name, out int price, out int icon)
        {
            if (i < Items.Count) { name = Items.Name(i); price = Items.Price[i]; icon = Items.Icon[i]; return; }
            i -= Items.Count;
            Hero h = Party.Members[i / 2];
            bool arm = i % 2 == 1;
            int next = (arm ? h.Armor : h.Weapon) + 1;
            icon = arm ? 2 : h.Mage ? 1 : 0;
            if (next > best) { name = best < Items.BestTier ? Tr("nothing better here", "aquí no hay nada mejor", "rien de mieux ici") : Tr("the finest there is", "lo mejor que hay", "le meilleur qui soit"); price = 0; return; }
            name = arm ? Items.Armor(h, next) : Items.Weapon(h, next);
            price = Items.GearPrice[next];
        }

        // what the gear under the cursor changes
        string Gain()
        {
            Hero h = Wearer;
            return IsArmor ? $"{h.Name}: {Tr("Defense", "Defensa", "Défense")} {h.Defense} > {h.Defense + 4}"
                           : $"{h.Name}: {Tr("Attack", "Ataque", "Attaque")} {h.Attack} > {h.Attack + 6}, {Tr("Magic", "Magia", "Magie")} {h.Magic} > {h.Magic + 4}";
        }

        public override bool Played => true;
        public override void Update()
        {
            Goods(at, out string name, out int price, out _);
            if (asking) {
                yes = Pad.Move(yes, 2, 1);
                if (Pad.Back || (Pad.Ok && yes == 0)) { asking = false; Synth.Sfx(Music.cancel); return; }
                if (!Pad.Ok) return;
                asking = false;
                Party.Gold -= price;
                if (IsArmor) Wearer.Armor++; else Wearer.Weapon++;
                Synth.Sfx(Music.coin);
                note = Fr ? $"{Wearer.Name} porte maintenant : {name} !" : Es ? $"¡{Wearer.Name} estrena {name}!" : $"{Wearer.Name} now has the {name}!";
                return;
            }
            int was = at;
            at = Pad.Move(at, Count, 1);
            if (at != was) { note = ""; return; }
            if (Pad.Back || In.IsPressed(Button.Start)) { Synth.Sfx(Music.cancel); Game.Current = field; return; }
            if (!Pad.Ok) return;
            if (price == 0 || Party.Gold < price) {
                note = price == 0 ? (best < Items.BestTier ? Tr("Someone else may have better.", "Quizá otro tenga algo mejor.", "Quelqu'un d'autre a peut-être mieux.") : Tr("There is nothing better.", "No hay nada mejor.", "Il n'y a rien de mieux.")) : Tr("Not enough rupees.", "No te alcanza.", "Pas assez de roupies.");
                Synth.Sfx(Music.buzz);
                return;
            }
            if (IsGear) { asking = true; yes = 0; Synth.Sfx(Music.confirm); return; }
            Party.Gold -= price;
            Party.Bag[at]++;
            Synth.Sfx(Music.coin);
            note = Fr ? $"{name} : vous en avez {Party.Bag[at]}." : Es ? $"{name}: tienes {Party.Bag[at]}." : $"{name}: you have {Party.Bag[at]}.";
        }

        public override void Draw()
        {
            field.Draw();
            Video.FillRect(0, 0, 640, 360, 0xA0180A10);
            Gfx.Window(40, 8, 560, 38);
            Gfx.Text(64, 17, title, Gfx.GoldInk);
            Gfx.Ui(Gfx.Coin, 490, 27);
            Gfx.Text(504, 17, $"{Party.Gold}", Gfx.GoldInk);
            int n = Count, top = Math.Max(0, Math.Min(at - Rows / 2, n - Rows));
            Gfx.Window(40, 48, 560, Rows * 23 + 20);
            for (int i = top; i < n && i < top + Rows; i++) {
                int y = 58 + (i - top) * 23;
                Goods(i, out string name, out int price, out int icon);
                Gfx.ItemIcon(icon, 84, y + 2);
                Gfx.Text(108, y, name, i == at ? Gfx.GoldInk : price > Party.Gold || price == 0 ? Gfx.Dim : Gfx.Ink);
                if (i < Items.Count) Gfx.Text(340, y, $"{Tr("have", "tienes", "déjà")} {Party.Bag[i]}", Gfx.Dim);
                else Gfx.Text(340, y, $"{Tr("for", "para", "pour")} {Party.Members[(i - Items.Count) / 2].Name}", Gfx.Dim);
                if (price > 0) Gfx.Text(530, y, $"{price,4}", price > Party.Gold ? Gfx.RedInk : Gfx.Ink);
            }
            if (top > 0) Gfx.Text(584, 58, "^", Gfx.GoldInk);
            if (top + Rows < n) Gfx.UiZoom(Gfx.Arrow, 586, 294, 0.6f, 0.6f);
            Gfx.Ui(Gfx.Hand, 78, 68 + (at - top) * 23);
            Gfx.Window(40, 300, 560, 56);
            if (note.Length > 0) Gfx.Text(56, 308, note, Gfx.GoldInk);
            else if (!IsGear) PauseMenu.Help(56, 308, 52, Items.Help(at));
            else {
                Goods(at, out _, out int price, out _);
                if (price == 0) return;
                Gfx.Text(56, 308, Gain());
                // what it will replace, said before it is bought
                int tier = IsArmor ? Wearer.Armor : Wearer.Weapon;
                Gfx.Text(56, 329, Tr("Now: ", "Ahora: ", "Avant : ") + (IsArmor ? Items.Armor(Wearer, tier) : Items.Weapon(Wearer, tier)), Gfx.Dim);
            }
            if (asking) DrawQuestion();
        }

        void DrawQuestion()
        {
            Goods(at, out string name, out int price, out _);
            Hero h = Wearer;
            string old = IsArmor ? Items.Armor(h, h.Armor) : Items.Weapon(h, h.Weapon);
            Gfx.Window(110, 98, 420, 166);
            Gfx.Text(134, 110, Fr ? $"Changer l'équipement de {h.Name} ?" : Es ? $"¿Cambiar el equipo de {h.Name}?" : $"Replace {h.Name}'s gear?", Gfx.GoldInk);
            Gfx.Text(134, 134, $"{old} >");
            Gfx.Text(134, 155, $"  {name}");
            Gfx.Text(134, 179, Fr ? $"Coûte {price}. Il vous restera {Party.Gold - price}." : Es ? $"Cuesta {price}. Te quedan {Party.Gold - price}." : $"Costs {price}. Leaves you {Party.Gold - price}.", Gfx.Dim);
            Gfx.Text(174, 206, Tr("No, keep the old one", "No, dejarlo así", "Non, garder l'ancien"), yes == 0 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(174, 228, Tr("Yes, buy it", "Sí, comprar", "Oui, acheter"), yes == 1 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Ui(Gfx.Hand, 168, 216 + yes * 22);
        }
    }

    public class EndScene : Scene
    {
        int t;                                  // the credits themselves are in Credits.cs
        // they roll up until the last line stands at 326 (and the first at 40 or higher); then the time
        // played shows, and A or START goes back to the title
        static int Roll => Math.Max(330, Credits.Lines.Length * 26 + 18);
        static int Done => Math.Max(900, Roll * 2 + 240);

        public override void Update()
        {
            t++;
#if T_CAST
            if (t == 60) { Console.WriteLine(CastScene.Bowed); while (true) Time.EndFrame(); }      // (only Embers has a cast)
#endif
#if T_AUTO
            Console.WriteLine("the ending was reached");
#if T_BOT
            if (!Bot.MetEveryGuardian()) Console.WriteLine("a guardian was never fought");      // a short cut past one is a bug
#endif
#if T_SAVES
            Console.WriteLine($"{Field.saves} saves, none failed, {MemoryCard.FreeWords()} words free");
#endif
            Console.WriteLine($"{Game.PlayFrames / 3600} minutes, level {Party.All[0].Level}");
            while (true) Time.EndFrame();
#endif
            if (t > Done && (Pad.Ok || In.IsPressed(Button.Start))) Game.Go(new TitleScene());
        }

        public override void Draw()
        {
            Video.SelectTexture(TitleTex);
            Video.SelectRegion(0);
            Video.DrawRegionAt(0, 0);
            Credits.Lights();
            Video.FillRect(0, 0, 640, 360, 0x60180A10);
            string[] lines = Credits.Lines;
            int up = Math.Min(t / 2, Roll);
            for (int i = 0; i < lines.Length; i++) {
                int y = 370 + i * 26 - up;
                // (a long roll leaves the top free for the time played)
                if (y > (t > Done ? 34 : -20) && y < 360) {
                    bool head = lines[i].Length > 0 && lines[i][0] == '*';
                    Gfx.Centered(320, y, head ? lines[i].Substring(1) : lines[i], i == 0 || head ? Gfx.GoldInk : Gfx.Ink);
                }
            }
            if (t > Done) {
                Gfx.Centered(320, 16, $"{Party.All[0].Name}: {Tr("level", "nivel", "niveau")} {Party.All[0].Level}    {Tr("time", "tiempo", "temps")} {Game.PlayTime()}", Gfx.Dim);
            }
        }
    }
}
