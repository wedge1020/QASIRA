// Story.cs -- what people say and what happens: every scene is an iterator that the field runs,
// a step each time its wait is over.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    public static class Story
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PKeeper = 4, PMerch = 5, PMaster = 6, PShade = 7;

        // ---- the beginning
        public static IEnumerator<int> Opening(Field f)
        {
            Npc elder = Find(f, "elder"), noor = Find(f, "noor");
            yield return Wait.Fade;
            yield return Dialog.Tell("For nine hundred years the Great Lamp of Qasira has burned, and no creature of the night has dared cross the dunes.\nThis evening, between one breath and the next, it went out.");
            f.Player.WalkTo(f.Player.X, f.Player.Y - 70, 2);
            yield return Wait.Walk;
            elder.Show(0);
            elder.Face(f.Player);
            Synth.Sfx(Music.cursor);
            yield return 50;
            yield return Dialog.Say("ELDER", PElder, "Rafi! Good. You have young legs and a sabre, and tonight the town needs both.");
            yield return Dialog.Say("ELDER", PElder, "A thing of smoke came down on the Lamp and bit the ember out of it, as you would bite a date. It fled south, to the old cistern under the dunes.");
            noor.Show(3);
            yield return 40;
            yield return Dialog.Say("NOOR", PNoor, "It was no thing, Grandfather. It was a Shade, a Lamp-Eater. While it holds the ember it only grows.");
            yield return Dialog.Say("ELDER", PElder, "And without the ember the night will walk in by the gate. Bring it back, Rafi.");
            yield return Dialog.Ask("NOOR", PNoor, "He can cut smoke all night and only tire his arm. I tend that flame. I am coming too. Well?",
                                    "Glad to have you.", "It will be dangerous.");
            if (Dialog.Picked == 1)
                yield return Dialog.Say("NOOR", PNoor, "Then you had better stay behind me.");
            noor.WalkTo(f.Player.X + 26, f.Player.Y, 2);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(noor);
            Party.Join(1);
            f.Regroup(noor.X, noor.Y);
            Synth.Play(Music.join);
            yield return Dialog.Tell("Noor, keeper of the flame, has joined you!");
            yield return Dialog.Say("ELDER", PElder, "Yusuf sells what travellers need, and at the Guild of Three Roads they can teach you another way to fight. The gate is in the south.");
            Party.Set(Flag.MetElder);
            Party.Set(Flag.NoorJoined);
            f.PlayMusic();
        }

        static Npc Find(Field f, string id)
        {
            foreach (Npc n in f.Map.Npcs) if (n.Id == id) return n;
            throw new InvalidOperationException("Nobody here is called " + id);
        }

        // ---- the town
        public static IEnumerator<int> Town(Field f, Npc n)
        {
            bool lit = Party.Is(Flag.LampLit), key = Party.Is(Flag.KeyTaken), tik = Party.Is(Flag.TikJoined);
            switch (n.Id) {
            case "elder":
                if (lit) yield return Dialog.Say("ELDER", PElder, "Look at it burn! I have not seen the moths so happy since I was a boy.");
                else if (key) yield return Dialog.Say("ELDER", PElder, "The cistern was built by lampwrights. Their doors open to light, not to keys. Remember that when you run out of keys.");
                else yield return Dialog.Say("ELDER", PElder, "The cistern lies south, past the cliffs. A gate of bronze was set in front of it, and Zahir's bandits stole the key years ago. They camp in the east.");
                break;
            case "guard":
                if (lit) yield return Dialog.Say("GUARD", -1, "Quiet night. I could get used to quiet nights.");
                else yield return Dialog.Say("GUARD", -1, "Lone beasts you can drive off with a sabre (A) or a spark of your rod (X).\nBut where they gather, they fight together. Strike first and you will have the better of them.");
                break;
            case "kid":
                yield return Dialog.Say("KID", -1, lit ? "When I grow up I will be a lamp!" : "Hold B to run! I am the fastest in all Qasira. Fastest but one camel.");
                n.Show(2);
                break;
            case "lady":
                yield return Dialog.Say("LADY", -1, lit ? "I left every shutter open tonight. Let it all in, I said." :
                    "My grandmother fought beside two friends. They said the blows they struck together were worth ten apart.\nOf course both had to be ready at the same moment.");
                break;
            case "seer":
                n.Show(1);
                yield return Dialog.Ask("SEER", -1, "I see... I see... five rupees. Then I see more.", "Pay 5 rupees", "Keep walking");
                if (Dialog.Picked == 1) break;
                if (Party.Gold < 5) { Synth.Sfx(Music.buzz); yield return Dialog.Say("SEER", -1, "I see an empty purse."); break; }
                Party.Gold -= 5;
                Synth.Sfx(Music.coin);
                yield return Dialog.Say("SEER", -1, lit ? "Nothing! Blessed, boring nothing. Take back your coin, hero. No, I have spent it." :
                    !key ? "Fangs, and a man with no face. Jackals fear fire. And the man dances twice, so keep someone well enough to heal." :
                    !tik ? "A friend who has been asleep longer than I have been lying for a living. He is round. He is in the west." :
                    "Two eyes in black smoke. When the ember in its chest flares, do not strike: guard. All of you.");
                break;
            case "merch":
                yield return Dialog.Say("FRUIT SELLER", -1, "Figs! Melons! Buy them before they can see each other in the dark!");
                break;
            case "driver":
                yield return Dialog.Say("CAMEL DRIVER", -1, lit ? "She let me ride her. It must be the light." : "She will not take one step from the square. Camels know. Camels always know, and they never say.");
                break;
            }
        }

        public static IEnumerator<int> Inn(Field f)
        {
            int price = 4 + Party.All[0].Level * 2;
            yield return Dialog.Ask("KEEPER", PKeeper, $"Welcome to the Crescent Pillow, dear. A bed and lentil soup for {price} rupees, and I write your story in the house book.",
                                    "Sleep here", "Only the book (save)", "Not tonight");
            if (Dialog.Picked == 2) yield break;
            if (Dialog.Picked == 0) {
                if (Party.Gold < price) { Synth.Sfx(Music.buzz); yield return Dialog.Say("KEEPER", PKeeper, "Oh, dear. Come back when the dunes have been kinder."); yield break; }
                Party.Gold -= price;
                Synth.Play(Music.rest);
                Game.Blink(() => Party.RestAll());
                yield return 10;
                yield return Wait.Fade;
                while (Synth.IsPlaying(Music.rest)) yield return 10;
                f.PlayMusic();
            }
            Party.Save("inn");
            Synth.Sfx(Music.save);
            yield return Dialog.Say("KEEPER", PKeeper, "There, it is written. Mind the step, and mind the night.");
        }

        public static IEnumerator<int> Shop(Field f)
        {
            yield return Dialog.Ask("YUSUF", PMerch, "Yusuf has everything! And if Yusuf does not have it, you do not need it!", "Buy", "Goodbye");
            if (Dialog.Picked == 0) {
                Game.Current = new ShopMenu(f);
                yield return 2;
                yield return Dialog.Say("YUSUF", PMerch, "Come back alive! The dead are terrible customers.");
            }
        }

        public static IEnumerator<int> Guild(Field f)
        {
            yield return Dialog.Say("MASTER SAFA", PMaster, "Three roads leave this hall, and you may walk each as often as you like.\nThe FIGHTER strikes hardest. The MAGICIAN's rod and sparks bite. The SAINT endures, and heals his friends.");
            yield return Dialog.Ask("MASTER SAFA", PMaster, $"Today you walk as a {Party.Class}. And tomorrow?", "Fighter", "Magician", "Saint", "As I am");
            int p = Dialog.Picked;
            if (p > 2 || p == (int)Party.Class) { yield return Dialog.Say("MASTER SAFA", PMaster, "To know where one stands is also a road."); yield break; }
            Party.Class = (Role)p;
            Synth.Sfx(Music.levelup);
            f.Burst(Gfx.Heal, 4, f.Player.X, f.Player.Y, 8);
            f.Player.Pose = Actor.Cheer;
            yield return 50;
            f.Player.Pose = -1;
            string tech = p == 0 ? "Lion Leap" : p == 1 ? "Star Rain" : "Blessing";
            yield return Dialog.Say("MASTER SAFA", PMaster, $"Then go as a {Party.Class}, and use what that road teaches: {tech}.");
        }

        // ---- small things
        public static IEnumerator<int> OpenChest(Field f, Chest c)
        {
            Party.SetChest(c.Id);
            f.Map.Deco[c.Y * f.Map.W + c.X] = T.CHESTO;
            Synth.Sfx(Music.chest);
            yield return 16;
            string what;
            if (c.Item < 0) { Party.Gold += c.Count; what = $"{c.Count} rupees"; }
            else { Party.Bag[c.Item] += c.Count; what = c.Count > 1 ? $"{Items.Names[c.Item]} x{c.Count}" : Items.Names[c.Item]; }
            Synth.Sfx(Music.coin);
            f.Player.Pose = Actor.Cheer;
            f.Player.Dir = Dir.Down;
            yield return Dialog.Tell($"Found {what}!");
            f.Player.Pose = -1;
        }

        public static IEnumerator<int> SaveLantern(Field f)
        {
            yield return Dialog.Ask(null, -1, "A little flame that never learned to fear the dark. Its light mends you. Keep your story in it?", "Save", "Not now");
            Party.RestAll();
            Synth.Sfx(Music.heal);
            foreach (Actor a in f.Walkers) f.Burst(Gfx.Heal, 4, a.X, a.Y, 8);
            if (Dialog.Picked == 1) yield break;
            Party.Save(f.Map.Name);
            Synth.Sfx(Music.save);
            yield return Dialog.Tell("Your story is kept.");
        }

        public static IEnumerator<int> Fallen(Field f)
        {
            Synth.Play(Music.gameover);
            foreach (Actor a in f.Walkers) { a.Pose = Actor.Down; a.Flash = 0; }
            yield return 90;
            yield return Dialog.Tell("The night closes over the dunes...");
            Game.Go(new TitleScene());
            yield return 600;
        }

        // ---- the dunes
        public static IEnumerator<int> BanditBeaten(Field f, Area a)
        {
            f.PlayMusic();
            Party.Set(Flag.BanditBeaten);
            Party.Set(Flag.KeyTaken);
            yield return Dialog.Say("ZAHIR", -1, "Enough! Enough. My own jackals ran off when the Lamp went out. You think I like this dark? I trip on my tent every night!");
            Synth.Sfx(Music.treasure);
            f.Player.Pose = Actor.Cheer;
            yield return Dialog.Tell("Zahir throws down the Bronze Key!");
            f.Player.Pose = -1;
            yield return Dialog.Say("NOOR", PNoor, "The cistern's key. South, then, Rafi, where the road ends.");
        }

        // ---- the cistern
        public static IEnumerator<int> TikWakes(Field f, Area a, Npc tik)
        {
            Lamp near = a.Lamps[0];
            if (!near.Lit) {
                yield return Dialog.Tell("A tortoise of brass, as tall as a man, lies on its back. Between its plates is a wick, quite cold.");
                yield return Dialog.Say("NOOR", PNoor, "Lampwrights' work. They built helpers that ran on warmth and light... See that brazier? Give it a spark from your rod.");
                yield break;
            }
            Synth.Sfx(Music.light);
            tik.Flash = 60;
            yield return 60;
            tik.Pose = -1;
            tik.Show(0);
            yield return 40;
            yield return Dialog.Say("???", PTik, "Tik. Tik. Tik. Good morning! Is the soup ready?");
            yield return Dialog.Say("NOOR", PNoor, "It... has been about four hundred years.");
            yield return Dialog.Say("TIK", PTik, "Then it will be cold. Never mind! Tik is a knight of the cistern. Tik smells smoke where no smoke may be. Are you going to hit it?");
            yield return Dialog.Say("TIK", PTik, "Tik will also hit it.");
            a.Npcs.Remove(tik);
            Party.Join(2);
            Party.Set(Flag.TikJoined);
            f.Regroup(tik.X, tik.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Dialog.Tell("Tik, knight of the cistern, has joined you!");
            yield return Dialog.Say("TIK", PTik, "The north door opens when three fires burn. Tik remembers! One is here. One is east. One is... wet.");
            f.PlayMusic();
        }

        public static IEnumerator<int> GateOpens(Field f, Cistern a)
        {
            yield return 30;
            f.Shake = 40;
            Synth.Sfx(Music.roar);
            yield return 45;
            a.OpenGate();
            Party.Set(Flag.GateOpen);
            Synth.Sfx(Music.switchon);
            yield return Dialog.Tell("Three fires burn. Somewhere in the north a gate of bronze remembers what it is for.");
        }

        public static IEnumerator<int> ShadeSpeaks(Field f, Foe shade)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.roar);
            yield return 40;
            yield return Dialog.Say("SHADE", PShade, "Little wicks... you carry such small lights. I was cold for a thousand years. Do you know what that is?");
            yield return Dialog.Say("NOOR", PNoor, "Give it back. A whole town is sitting in the dark.");
            yield return Dialog.Say("SHADE", PShade, "Then they will learn. Come closer. I am still... so... hungry.");
            f.StartFight(shade.Pack, false);
        }

        public static IEnumerator<int> ShadeFalls(Field f)
        {
            Foe shade = null;
            foreach (Foe x in f.Map.Foes) if (x.Kind == FoeKind.Shade) shade = x;
            float sx = f.Player.X, sy = f.Player.Y - 40;
            if (shade != null) { sx = shade.X; sy = shade.Y; shade.Pose = Actor.Hurt; }
            yield return Dialog.Say("SHADE", PShade, "No... it was warm... for once, I was warm...");
            for (int i = 0; i < 16; i++) {
                f.Burst(Gfx.Smoke, 4, sx + Game.Roll(120) - 60, sy - Game.Roll(110), 5).Scale = 2;
                f.Shake = 6;
                if (i % 4 == 0) Synth.Sfx(Music.poof);
                yield return 6;
            }
            f.Map.Foes.Clear();
            Synth.Play(Music.treasure);
            for (int i = 0; i < 12; i++) { f.Burst(Gfx.Ember, 2, sx, sy - 20, 6); yield return 11; }
            yield return Dialog.Say("NOOR", PNoor, "The ember! It is hardly singed. Come here, little one.");
            yield return Dialog.Say("TIK", PTik, "Was it a bad smoke, or only a cold one?");
            yield return Dialog.Say("NOOR", PNoor, "...Let us go home, Tik.");
            Party.Set(Flag.ShadeBeaten);
            Party.RestAll();
            Game.Blink(() => f.Enter("town", 21, 10, Dir.Up));
            yield return 600;
        }

        // ---- the end
        public static IEnumerator<int> Homecoming(Field f, Town town)
        {
            Synth.StopMusic();
            yield return Wait.Fade;
            Npc elder = Find(f, "elder");
            f.Player.WalkTo(f.Player.X, f.Player.Y - 40, 1.5f);
            yield return Wait.Walk;
            elder.Face(f.Player);
            elder.Show(0);
            yield return 40;
            yield return Dialog.Say("ELDER", PElder, "You have it. You have it! Noor, quickly, before I cry on it and put it out.");
            float lx = town.LampX * 32 + 48, ly = town.LampY * 32 + 60;
            for (int i = 0; i < 40; i++) {
                float p = i / 40f;
                f.Burst(Gfx.Ember, 2, f.Player.X + (lx - f.Player.X) * p, f.Player.Y - 40 + (ly - f.Player.Y) * p - (float)Math.Sin(p * 3.14) * 60, 2);
                yield return 2;
            }
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) f.Burst(Gfx.Fire, 4, lx + (i - 2) * 18, ly, 6 + i).Scale = 2;
            yield return 20;
            Party.Set(Flag.LampLit);
            Game.Blink(() => { f.Enter("town", 21, 8, Dir.Up); f.Map.Song = Music.finale; f.PlayMusic(); });
            yield return 600;
        }

        public static IEnumerator<int> Finale(Field f)
        {
            yield return Wait.Fade;
            foreach (Actor a in f.Walkers) a.Dir = Dir.Up;
            yield return 60;
            yield return Dialog.Tell("The Great Lamp of Qasira burned again, and out in the dunes the creatures of the night turned round and went home.");
            yield return Dialog.Say("TIK", PTik, "It is warm. Is it always warm?");
            yield return Dialog.Say("NOOR", PNoor, "It is now.");
            yield return Dialog.Say("ELDER", PElder, "Rafi! You are still standing about? There is a feast. There is dancing. There is, I am told, soup.");
            foreach (Actor a in f.Walkers) { a.Pose = Actor.Cheer; a.Dir = Dir.Down; }
            f.Walkers[f.Walkers.Count - 1].Show(2);
            yield return 120;
            foreach (Actor a in f.Walkers) a.Pose = -1;
            Party.Set(Flag.Ended);
            Game.Go(new EndScene());
            yield return 600;
        }
    }
}
