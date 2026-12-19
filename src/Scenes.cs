// Scenes.cs -- the title, the pause menu, the shop, the ending.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    public class TitleScene : Scene
    {
        int t, at;
        bool hasSave;
        string note;
        int noteTime;

        public override void Enter()
        {
            Synth.Play(Music.title);
            hasSave = Party.HasSave();
            at = hasSave ? 1 : 0;
        }

        public override void Update()
        {
            t++;
            if (noteTime > 0) noteTime--;
            if (t < 30 || Game.Fading) return;
            at = Pad.Move(at, 2, 1);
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
            string[] s = { "New Game", "Continue" };
            Gfx.Window(244, 280, 152, 64);
            for (int i = 0; i < 2; i++)
                Gfx.Text(288, 291 + i * 22, s[i], i == 1 && !hasSave ? Gfx.Dim : i == at ? Gfx.GoldInk : Gfx.Ink);
            Gfx.Ui(Gfx.Hand, 282 + (Game.Frame / 12 & 1) * 2, 301 + at * 22);
            if (noteTime > 0) Gfx.Centered(320, 250, note, Gfx.Ink);
        }
    }

    /// Start: the party, its techs and its bag.
    public class PauseMenu : Scene
    {
        readonly Field field;
        int page;                               // 0 party, 1 bag, 2 techs
        int at, who;
        bool choosing;
        static readonly string[] pages = { "Party", "Bag", "Techs" };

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
                page = (page + (Pad.Right ? 1 : 2)) % 3;
                at = 0;
                Synth.Sfx(Music.cursor);
            }
            if (page == 1) {
                at = Pad.Move(at, Items.Count, 1);
                if (Pad.Ok) {
                    if (Party.Bag[at] > 0) { choosing = true; who = 0; Synth.Sfx(Music.confirm); }
                    else Synth.Sfx(Music.buzz);
                }
            } else if (page == 2) {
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
            for (int i = 0; i < 3; i++) Gfx.Text(44 + i * 90, 22, pages[i], i == page ? Gfx.GoldInk : Gfx.Dim);
            Gfx.Ui(Gfx.Coin, 420, 32);
            Gfx.Text(434, 22, $"{Party.Gold}", Gfx.GoldInk);
            int sec = Game.PlayFrames / 60;
            Gfx.Text(530, 22, $"{sec / 3600:D2}:{sec / 60 % 60:D2}:{sec % 60:D2}", Gfx.Dim);

            if (page == 1) {
                Gfx.Window(16, 60, 270, 130);
                for (int i = 0; i < Items.Count; i++) {
                    Gfx.Ui(Gfx.Icon + Items.Icon[i], 56, 76 + i * 26);
                    Gfx.Text(80, 74 + i * 26, Items.Names[i], Party.Bag[i] == 0 ? Gfx.Dim : i == at ? Gfx.GoldInk : Gfx.Ink);
                    Gfx.Text(244, 74 + i * 26, $"{Party.Bag[i],2}");
                }
                Gfx.Ui(Gfx.Hand, 50, 84 + at * 26);
                Gfx.Window(16, 198, 270, 64);
                Help(32, 210, 24, Items.Help[at]);
            }
            int x = page == 1 ? 296 : 16, w = page == 1 ? 328 : 608;
            for (int i = 0; i < Party.Members.Count; i++) {
                Hero h = Party.Members[i];
                int y = 60 + i * 98;
                if (page == 2 && i != who) continue;
                if (page == 2) y = 60;
                Gfx.Window(x, y, w, 94);
                Gfx.UiZoom(Gfx.Port + h.Id, x + 8, y + 8, 0.81f, 0.81f);
                int tx = x + 100;
                Gfx.Text(tx, y + 10, h.Name, Gfx.GoldInk);
                Gfx.Text(tx + 60, y + 10, h.Id == 0 ? $"{Party.Class}" : h.Id == 1 ? "Lamp-mage" : "Knight");
                Gfx.Text(tx, y + 32, $"Level {h.Level}");
                Gfx.Text(tx, y + 52, $"HP {h.Hp,3}/{h.MaxHp,3}", h.Hp * 4 < h.MaxHp ? Gfx.RedInk : Gfx.Ink);
                Gfx.Text(tx + 120, y + 52, $"MP {h.Mp,2}/{h.MaxMp,2}", Gfx.BlueInk);
                Gfx.Text(tx + 100, y + 32, $"Next {Hero.XpFor(h.Level) - h.Xp}", Gfx.Dim);
                if (page == 0) {
                    Gfx.Text(tx + 240, y + 10, $"Attack  {h.Attack,3}");
                    Gfx.Text(tx + 240, y + 32, $"Magic   {h.Magic,3}");
                    Gfx.Text(tx + 240, y + 52, $"Defense {h.Defense,3}");
                    Gfx.Ui(Gfx.Icon + (h.Id == 1 ? 1 : 0), tx + 364, y + 12);
                    Gfx.Text(tx + 384, y + 10, Short(Items.WeaponNames[h.Id, h.Weapon]));
                    Gfx.Ui(Gfx.Icon + 2, tx + 364, y + 34);
                    Gfx.Text(tx + 384, y + 32, Short(Items.ArmorNames[h.Id, h.Armor]));
                }
                if (choosing && i == who) Gfx.Ui(Gfx.Hand, x + 4, y + 46);
            }
            if (page == 2) {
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
                Gfx.Text(460, 70, "Up, Down:", Gfx.Dim);
                Gfx.Text(460, 92, "who", Gfx.Dim);
            }
        }

        static string Short(string s) => s.Length > 11 ? s.Substring(0, 10) + "." : s;

        public static void Help(int x, int y, int width, string s)
        {
            if (s.Length <= width) { Gfx.Text(x, y, s); return; }
            int cut = width;
            while (cut > 0 && s[cut] != ' ') cut--;
            Gfx.Text(x, y, s.Substring(0, cut));
            Gfx.Text(x, y + 21, s.Substring(cut + 1));
        }
    }

    public class ShopMenu : Scene
    {
        readonly Field field;
        int at;
        string note = "";

        public ShopMenu(Field f) { field = f; }

        // the goods: the items, then each friend's next weapon and armour
        int Count => Items.Count + Party.Members.Count * 2;

        void Goods(int i, out string name, out string help, out int price, out int icon)
        {
            if (i < Items.Count) {
                name = Items.Names[i]; help = Items.Help[i]; price = Items.Price[i]; icon = Items.Icon[i];
                return;
            }
            i -= Items.Count;
            Hero h = Party.Members[i / 2];
            bool arm = i % 2 == 1;
            int next = (arm ? h.Armor : h.Weapon) + 1;
            icon = arm ? 2 : h.Id == 1 ? 1 : 0;
            if (next > 3) { name = $"{h.Name}: nothing finer"; help = "Yusuf bows. He has nothing better."; price = 0; return; }
            name = arm ? Items.ArmorNames[h.Id, next] : Items.WeaponNames[h.Id, next];
            price = Items.GearPrice[next];
            help = arm ? $"{h.Name}: Defense {h.Defense} > {h.Defense + 4}" : $"{h.Name}: Attack {h.Attack} > {h.Attack + 6}, Magic {h.Magic} > {h.Magic + 4}";
        }

        public override void Update()
        {
            int was = at;
            at = Pad.Move(at, Count, 1);
            if (at != was) note = "";
            if (Pad.Back || Gamepad.IsPressed(Button.Start)) { Synth.Sfx(Music.cancel); Game.Current = field; return; }
            if (!Pad.Ok) return;
            Goods(at, out string name, out _, out int price, out _);
            if (price == 0 || Party.Gold < price) {
                note = price == 0 ? "" : "Not enough rupees.";
                Synth.Sfx(Music.buzz);
                return;
            }
            Party.Gold -= price;
            Synth.Sfx(Music.coin);
            note = $"{name}: sold!";
            if (at < Items.Count) { Party.Bag[at]++; return; }
            Hero h = Party.Members[(at - Items.Count) / 2];
            if ((at - Items.Count) % 2 == 1) h.Armor++; else h.Weapon++;
        }

        public override void Draw()
        {
            field.Draw();
            Video.FillRect(0, 0, 640, 360, 0xA0180A10);
            Gfx.Window(60, 12, 520, 40);
            Gfx.Text(84, 22, "Yusuf's Wares", Gfx.GoldInk);
            Gfx.Ui(Gfx.Coin, 470, 32);
            Gfx.Text(484, 22, $"{Party.Gold}", Gfx.GoldInk);
            int n = Count;
            Gfx.Window(60, 58, 520, n * 23 + 24);
            for (int i = 0; i < n; i++) {
                int y = 70 + i * 23;
                Goods(i, out string name, out _, out int price, out int icon);
                Gfx.Ui(Gfx.Icon + icon, 104, y + 2);
                Gfx.Text(128, y, name, i == at ? Gfx.GoldInk : price > Party.Gold || price == 0 ? Gfx.Dim : Gfx.Ink);
                if (i < Items.Count) Gfx.Text(400, y, $"have {Party.Bag[i]}", Gfx.Dim);
                if (price > 0) Gfx.Text(510, y, $"{price,4}", price > Party.Gold ? Gfx.RedInk : Gfx.Ink);
            }
            Gfx.Ui(Gfx.Hand, 98, 80 + at * 23);
            Goods(at, out _, out string help, out _, out _);
            Gfx.Window(60, 314, 520, 40);
            Gfx.Text(80, 324, note.Length > 0 ? note : help);
        }
    }

    public class EndScene : Scene
    {
        int t;
        static readonly string[] credits = {
            "EMBERS OF QASIRA", "", "", "written in C# for the Vircon32", "with v32cs, v32cc and v32as", "", "",
            "the music is notes, played by V32SYNTH", "\"Town\" was first heard in Hullabahue", "", "", "Thank you for playing."
        };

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
            for (int i = 0; i < credits.Length; i++) {
                int y = 370 + i * 26 - up;
                if (y > -20 && y < 360) Gfx.Centered(320, y, credits[i], i == 0 ? Gfx.GoldInk : Gfx.Ink);
            }
            if (t > 900) {
                int sec = Game.PlayFrames / 60;
                Gfx.Centered(320, 16, $"Rafi: level {Party.All[0].Level}    time {sec / 3600}:{sec / 60 % 60:D2}:{sec % 60:D2}", Gfx.Dim);
            }
        }
    }
}
