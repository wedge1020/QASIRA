// Scenes.cs -- the title, the pause menu, the shop, the ending.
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
        static bool languageKnown;              // chosen here, or read from the saved game

        public override void Enter()
        {
            Synth.Play(Music.title);
            hasSave = Party.HasSave();
            if (!languageKnown) { Party.PeekLanguage(); languageKnown = true; }
            at = hasSave ? 1 : 0;
        }

        public override void Update()
        {
            t++;
            if (noteTime > 0) noteTime--;
            if (t < 30 || Game.Fading) return;
            at = Pad.Move(at, 3, 1);
            if (at == 2 && (Pad.Ok || Pad.Left || Pad.Right)) { Es = !Es; Synth.Sfx(Music.confirm); return; }
            if (!Pad.Ok && !Gamepad.IsPressed(Button.Start)) return;
            if (at == 0) {
                Synth.Sfx(Music.confirm);
                Party.NewGame();
                Game.Go(new Field("town", 21, 12, Dir.Up));
                return;
            }
            try {
                Party.Load();
                Synth.Sfx(Music.confirm);
                Game.Go(Field.Wake(Party.AreaName));
            } catch (SaveException e) {
                Synth.Sfx(Music.buzz);
                note = e.Message;
                noteTime = 180;
            }
        }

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
            Gfx.Ui(Gfx.Logo, 320, 22 - Math.Max(0, 40 - t));
            Gfx.Window(212, 264, 216, 86);
            Gfx.Text(256, 275, Tr("New Game", "Nueva partida"), at == 0 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(256, 297, Tr("Continue", "Continuar"), !hasSave ? Gfx.Dim : at == 1 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(256, 319, Tr("< English >", "< Español >"), at == 2 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Ui(Gfx.Hand, 250 + (Game.Frame / 12 & 1) * 2, 285 + at * 22);
            if (noteTime > 0) Gfx.Centered(320, 238, note, Gfx.Ink);
        }
    }

    /// Start: the party, its techs and its bag.
    public class PauseMenu : Scene
    {
        readonly Field field;
        int page;                               // 0 party, 1 gear, 2 bag, 3 techs
        int at, who;
        bool choosing;
        const int PartyPage = 0, GearPage = 1, BagPage = 2, TechPage = 3, Pages = 4;
        static readonly string[,] pages = { { "Party", "Gear", "Bag", "Techs" }, { "Grupo", "Equipo", "Bolsa", "Técnicas" } };

        public PauseMenu(Field f) { field = f; }

        public override void Update()
        {
            if (choosing) {
                who = Pad.Move(who, Party.Members.Count, 1);
                if (Pad.Back) { choosing = false; Synth.Sfx(Music.cancel); return; }
                if (Pad.Ok) Use(Party.Members[who]);
                return;
            }
            if (Pad.Back || Gamepad.IsPressed(Button.Start)) { Synth.Sfx(Music.cancel); Game.Current = field; return; }
            if (Pad.Left || Pad.Right) {
                page = (page + (Pad.Right ? 1 : Pages - 1)) % Pages;
                at = 0;
                Synth.Sfx(Music.cursor);
            }
            if (page == BagPage) {
                at = Pad.Move(at, Items.Count, 1);
                if (Pad.Ok) {
                    if (Party.Bag[at] > 0) { choosing = true; who = 0; Synth.Sfx(Music.confirm); }
                    else Synth.Sfx(Music.buzz);
                }
            } else if (page == TechPage) {
                who = Pad.Move(who, Party.Members.Count, 1);
            }
        }

        void Use(Hero h)
        {
            bool ok = (Item)at switch {
                Item.Potion => h.Hp < h.MaxHp,
                Item.Honey => h.Hp < h.MaxHp,
                Item.Leaf => h.Mp < h.MaxMp,
                _ => false
            };
            if (!ok) { Synth.Sfx(Music.buzz); return; }
            Party.Bag[at]--;
            if ((Item)at == Item.Leaf) h.Heal(0, 25);
            else h.Heal((Item)at == Item.Potion ? 60 : 200, 0);
            Synth.Sfx(Music.heal);
            if (Party.Bag[at] == 0) choosing = false;
        }

        public override void Draw()
        {
            field.Draw();
            Video.FillRect(0, 0, 640, 360, 0xA0180A10);
            Gfx.Window(16, 12, 608, 40);
            for (int i = 0; i < Pages; i++) Gfx.Text(36 + i * 84, 22, pages[Es ? 1 : 0, i], i == page ? Gfx.GoldInk : Gfx.Dim);
            Gfx.Ui(Gfx.Coin, 420, 32);
            Gfx.Text(434, 22, $"{Party.Gold}", Gfx.GoldInk);
            int sec = Game.PlayFrames / 60;
            Gfx.Text(530, 22, $"{sec / 3600:D2}:{sec / 60 % 60:D2}:{sec % 60:D2}", Gfx.Dim);

            if (page == GearPage) { DrawGear(); return; }
            if (page == BagPage) {
                Gfx.Window(16, 60, 270, 130);
                for (int i = 0; i < Items.Count; i++) {
                    Gfx.Ui(Gfx.Icon + Items.Icon[i], 56, 76 + i * 26);
                    Gfx.Text(80, 74 + i * 26, Items.Name(i), Party.Bag[i] == 0 ? Gfx.Dim : i == at ? Gfx.GoldInk : Gfx.Ink);
                    Gfx.Text(244, 74 + i * 26, $"{Party.Bag[i],2}");
                }
                Gfx.Ui(Gfx.Hand, 50, 84 + at * 26);
                Gfx.Window(16, 198, 270, 152);
                Gfx.Text(32, 210, Items.Name(at), Gfx.GoldInk);
                Help(32, 234, 24, Items.Help(at));
                if (at != (int)Item.Ash) Gfx.Text(32, 320, choosing ? Tr("A: give   B: back", "A: dar   B: volver") : Tr("A: use", "A: usar"), Gfx.Dim);
            }
            int x = page == BagPage ? 296 : 16, w = page == BagPage ? 328 : 608;
            for (int i = 0; i < Party.Members.Count; i++) {
                Hero h = Party.Members[i];
                int y = 60 + i * 98;
                if (page == TechPage && i != who) continue;
                if (page == TechPage) y = 60;
                Gfx.Window(x, y, w, 94);
                Gfx.UiZoom(Gfx.Port + h.Id, x + 8, y + 8, 0.81f, 0.81f);
                int tx = x + 100;
                Gfx.Text(tx, y + 10, h.Name, Gfx.GoldInk);
                Gfx.Text(tx + 60, y + 10, h.Id == 0 ? Party.ClassName : h.Id == 1 ? Tr("Lamp-mage", "Maga") : Tr("Knight", "Caballero"));
                Gfx.Text(tx, y + 32, $"{Tr("Level", "Nivel")} {h.Level}");
                Gfx.Text(tx, y + 52, $"{Tr("HP", "PV")} {h.Hp,3}/{h.MaxHp,3}", h.Hp * 4 < h.MaxHp ? Gfx.RedInk : Gfx.Ink);
                Gfx.Text(tx + 120, y + 52, $"{Tr("MP", "PM")} {h.Mp,2}/{h.MaxMp,2}", Gfx.BlueInk);
                Gfx.Text(tx + 100, y + 32, $"{Tr("Next", "Faltan")} {Hero.XpFor(h.Level) - h.Xp}", Gfx.Dim);
                if (page == PartyPage) {
                    Gfx.Text(tx + 240, y + 10, $"{Tr("Attack ", "Ataque ")} {h.Attack,3}");
                    Gfx.Text(tx + 240, y + 32, $"{Tr("Magic  ", "Magia  ")} {h.Magic,3}");
                    Gfx.Text(tx + 240, y + 52, $"{Tr("Defense", "Defensa")} {h.Defense,3}");
                    Gfx.Text(tx + 380, y + 10, $"{Tr("Speed", "Rapidez")} {h.Spd,2}");
                }
                if (choosing && i == who) Gfx.Ui(Gfx.Hand, x + 4, y + 46);
            }
            if (page == TechPage) {
                Gfx.Window(16, 160, 608, 190);
                int n = 0;
                foreach (Tech k in Party.Techs) {
                    Hero h = Party.Members[who];
                    if (!Party.Knows(h, k) || n >= 7) continue;
                    int y = 172 + n * 24;
                    Gfx.Text(36, y, k.Name, k.Partner >= 0 ? Gfx.GreenInk : Gfx.Ink);
                    Gfx.Text(156, y, $"{k.Mp,2}", Gfx.BlueInk);
                    Gfx.Text(192, y, k.Help, Gfx.Dim);
                    n++;
                }
                Gfx.Text(400, 70, Tr("Up, Down: who", "Arriba, Abajo: quién"), Gfx.Dim);
                Gfx.Text(400, 92, Tr("Green: both friends", "Verde: entre dos"), Gfx.GreenInk);
            }
        }

        /// What everybody carries, what it adds, and a word about it.
        void DrawGear()
        {
            for (int i = 0; i < Party.Members.Count; i++) {
                Hero h = Party.Members[i];
                int y = 60 + i * 98;
                Gfx.Window(16, y, 608, 94);
                Gfx.UiZoom(Gfx.Port + h.Id, 24, y + 8, 0.81f, 0.81f);
                Gfx.Ui(Gfx.Icon + (h.Id == 1 ? 1 : 0), 114, y + 10);
                Gfx.Text(136, y + 8, Items.Weapon(h, h.Weapon), Gfx.GoldInk);
                Gfx.Text(330, y + 8, $"{Tr("Attack", "Ataque")} +{h.Weapon * 6}  {Tr("Magic", "Magia")} +{h.Weapon * 4}");
                Gfx.Text(136, y + 28, Items.WeaponWord(h, h.Weapon), Gfx.Dim);
                Gfx.Ui(Gfx.Icon + 2, 114, y + 58);
                Gfx.Text(136, y + 56, Items.Armor(h, h.Armor), Gfx.GoldInk);
                Gfx.Text(330, y + 56, $"{Tr("Defense", "Defensa")} +{h.Armor * 4}");
            }
        }

        public static void Help(int x, int y, int width, string s)
        {
            while (s.Length > width) {
                int cut = width;
                while (cut > 0 && s[cut] != ' ') cut--;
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

        public ShopMenu(Field f) { field = f; }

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
            icon = arm ? 2 : h.Id == 1 ? 1 : 0;
            if (next > 3) { name = Tr("the finest there is", "lo mejor que hay"); price = 0; return; }
            name = arm ? Items.Armor(h, next) : Items.Weapon(h, next);
            price = Items.GearPrice[next];
        }

        // what the gear under the cursor changes
        string Gain()
        {
            Hero h = Wearer;
            return IsArmor ? $"{h.Name}: {Tr("Defense", "Defensa")} {h.Defense} > {h.Defense + 4}"
                           : $"{h.Name}: {Tr("Attack", "Ataque")} {h.Attack} > {h.Attack + 6}, {Tr("Magic", "Magia")} {h.Magic} > {h.Magic + 4}";
        }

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
                note = Es ? $"¡{Wearer.Name} estrena {name}!" : $"{Wearer.Name} now has the {name}!";
                return;
            }
            int was = at;
            at = Pad.Move(at, Count, 1);
            if (at != was) { note = ""; return; }
            if (Pad.Back || Gamepad.IsPressed(Button.Start)) { Synth.Sfx(Music.cancel); Game.Current = field; return; }
            if (!Pad.Ok) return;
            if (price == 0 || Party.Gold < price) {
                note = price == 0 ? Tr("Yusuf bows. He has nothing better.", "Yusuf se inclina. No tiene nada mejor.") : Tr("Not enough rupees.", "No te alcanza.");
                Synth.Sfx(Music.buzz);
                return;
            }
            if (IsGear) { asking = true; yes = 0; Synth.Sfx(Music.confirm); return; }
            Party.Gold -= price;
            Party.Bag[at]++;
            Synth.Sfx(Music.coin);
            note = Es ? $"{name}: tienes {Party.Bag[at]}." : $"{name}: you have {Party.Bag[at]}.";
        }

        public override void Draw()
        {
            field.Draw();
            Video.FillRect(0, 0, 640, 360, 0xA0180A10);
            Gfx.Window(40, 8, 560, 38);
            Gfx.Text(64, 17, Tr("Yusuf's Wares", "La Tienda de Yusuf"), Gfx.GoldInk);
            Gfx.Ui(Gfx.Coin, 490, 27);
            Gfx.Text(504, 17, $"{Party.Gold}", Gfx.GoldInk);
            int n = Count;
            Gfx.Window(40, 48, 560, n * 23 + 20);
            for (int i = 0; i < n; i++) {
                int y = 58 + i * 23;
                Goods(i, out string name, out int price, out int icon);
                Gfx.Ui(Gfx.Icon + icon, 84, y + 2);
                Gfx.Text(108, y, name, i == at ? Gfx.GoldInk : price > Party.Gold || price == 0 ? Gfx.Dim : Gfx.Ink);
                if (i < Items.Count) Gfx.Text(340, y, $"{Tr("have", "tienes")} {Party.Bag[i]}", Gfx.Dim);
                else Gfx.Text(340, y, $"{Tr("for", "para")} {Party.Members[(i - Items.Count) / 2].Name}", Gfx.Dim);
                if (price > 0) Gfx.Text(530, y, $"{price,4}", price > Party.Gold ? Gfx.RedInk : Gfx.Ink);
            }
            Gfx.Ui(Gfx.Hand, 78, 68 + at * 23);
            Gfx.Window(40, 300, 560, 56);
            if (note.Length > 0) Gfx.Text(56, 308, note, Gfx.GoldInk);
            else if (!IsGear) PauseMenu.Help(56, 308, 52, Items.Help(at));
            else {
                Goods(at, out _, out int price, out _);
                if (price == 0) return;
                Gfx.Text(56, 308, Gain());
                // what it will replace, said before it is bought
                int tier = IsArmor ? Wearer.Armor : Wearer.Weapon;
                Gfx.Text(56, 329, Tr("Now: ", "Ahora: ") + (IsArmor ? Items.Armor(Wearer, tier) : Items.Weapon(Wearer, tier)), Gfx.Dim);
            }
            if (asking) DrawQuestion();
        }

        void DrawQuestion()
        {
            Goods(at, out string name, out int price, out _);
            Hero h = Wearer;
            string old = IsArmor ? Items.Armor(h, h.Armor) : Items.Weapon(h, h.Weapon);
            Gfx.Window(110, 98, 420, 166);
            Gfx.Text(134, 110, Es ? $"¿Cambiar el equipo de {h.Name}?" : $"Replace {h.Name}'s gear?", Gfx.GoldInk);
            Gfx.Text(134, 134, $"{old} >");
            Gfx.Text(134, 155, $"  {name}");
            Gfx.Text(134, 179, Es ? $"Cuesta {price}. Te quedan {Party.Gold - price}." : $"Costs {price}. Leaves you {Party.Gold - price}.", Gfx.Dim);
            Gfx.Text(174, 206, Tr("No, keep the old one", "No, dejarlo así"), yes == 0 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Text(174, 228, Tr("Yes, buy it", "Sí, comprar"), yes == 1 ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Ui(Gfx.Hand, 168, 216 + yes * 22);
        }
    }

    public class EndScene : Scene
    {
        int t;
        static readonly string[,] credits = {
            { "EMBERS OF QASIRA", "", "", "written in C# for the Vircon32", "with v32cs, v32cc, v32opt and v32as", "", "",
              "the music is notes, played by V32SYNTH", "\"Town\" was first heard in Hullabahue", "", "", "Thank you for playing." },
            { "EMBERS OF QASIRA", "", "", "escrito en C# para la Vircon32", "con v32cs, v32cc, v32opt y v32as", "", "",
              "la música son notas que toca V32SYNTH", "\"Town\" sonó primero en Hullabahue", "", "", "Gracias por jugar." }
        };
        const int Lines = 12;

        public override void Update()
        {
            t++;
#if T_AUTO
            Console.WriteLine("the ending was reached");
            while (true) Time.EndFrame();
#endif
            if (t > 900 && (Pad.Ok || Gamepad.IsPressed(Button.Start))) Game.Go(new TitleScene());
        }

        public override void Draw()
        {
            Video.SelectTexture(TitleTex);
            Video.SelectRegion(0);
            Video.DrawRegionAt(0, 0);
            Gfx.Glow(320, 148, 1.3f + (Game.Frame / 5 % 3) * 0.05f, 0xFF40A0F0);
            Gfx.Glow(320, 148, 4f, 0xFF204060);
            Video.FillRect(0, 0, 640, 360, 0x60180A10);
            int up = Math.Min(t / 2, 330);
            for (int i = 0; i < Lines; i++) {
                int y = 370 + i * 26 - up;
                if (y > -20 && y < 360) Gfx.Centered(320, y, credits[Es ? 1 : 0, i], i == 0 ? Gfx.GoldInk : Gfx.Ink);
            }
            if (t > 900) {
                int sec = Game.PlayFrames / 60;
                Gfx.Centered(320, 16, $"Rafi: {Tr("level", "nivel")} {Party.All[0].Level}    {Tr("time", "tiempo")} {sec / 3600}:{sec / 60 % 60:D2}:{sec % 60:D2}", Gfx.Dim);
            }
        }
    }
}
