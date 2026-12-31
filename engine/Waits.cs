// Waits.cs -- a test (tests/play.sh: waits and slotpage, with -DT_WAITS): is a WAIT ever missed, that is, does the work of a frame ever run past
// its end? Then the console shows a frame twice and the music stumbles. Nothing of this is in the cartridge.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
#if T_WAITS
    public static class Waits
    {
        public static int Missed;
        static int began;

        public static void Begin() { began = Time.FrameCounter(); }
        public static void Count() { Missed += Time.FrameCounter() - began; }

        // through every door of the game; behind each the story is saved, loaded, and goes on there
        static List<Warp> doors;
        static int door, turn, before, bad, chapter;
        static string what = "";

        public static Field Start()
        {
            var all = new List<Warp>();
            foreach (string name in Area.Names) {
                foreach (Warp w in Area.Make(name).Warps) all.Add(w);
                v32.GCCollect();
            }
            Field f = new Field(all[0].To, all[0].ToX, all[0].ToY, all[0].Dir);
            f.Run(null);
            doors = all;
            Begin();
            before = Missed;
            return f;
        }

        // for so many frames of whatever goes on (-DT_PAUSE: a battle)
        static int left;
        public static void Watch(int frames) { left = frames; v32.GCCollect(); collections = v32.GCCount(); Time.EndFrame(); Begin(); before = Missed; }
        static int collections;

        static void Tell(string did, Warp w)
        {
            if (Missed == before) return;
            if (++bad < 12) what += $"{w.To} {w.ToX},{w.ToY}, {did}: {Missed - before} missed\n";
            before = Missed;
        }

        static void TellOf(string did)
        {
            if (Missed == before) return;
            if (++bad < 12) what += $"{did}: {Missed - before} missed\n";
            before = Missed;
        }

        public static void Step()
        {
            if (left > 0 && --left == 0) Debug.Stop($"{Missed - before} WAITs missed, {(v32.GCCount() > collections ? "garbage collected" : "nothing collected")}");
            if (doors == null || Game.Fading) return;
            turn++;
            if (door == doors.Count) {
                // then every chapter is begun from the title's list
                if (turn == 10 && chapter < Chapters.Count) Game.Blink(() => { Game.Current = Chapters.Begin(chapter, Difficulty.Normal); });
                if (turn == 20) { TellOf($"chapter {chapter}"); chapter++; turn = 0; }
                if (chapter == Chapters.Count) Debug.Stop(what + (bad == 0 ? $"no WAIT is missed ({door} doors, {chapter} chapters)" : $"WAITs are missed {bad} times"));
                return;
            }
            Warp w = doors[door];
            if (turn == 10) Game.Blink(() => { Field.Now.Enter(w.To, w.ToX, w.ToY, w.Dir); Field.Now.Run(null); });
            else if (turn == 20) { Tell("the door", w); Floors.Reveal(w.To); Party.Rest(w.To, Checkpoint.Under(Field.Now.Player)); Party.Save(w.To, door % Slots.Count); }
            else if (turn == 23) { Tell("saving", w); Party.Load(door % Slots.Count); }
            else if (turn == 26) { Tell("loading", w); Checkpoint.GoOn(w.To, Party.RestSpot); }
            else if (turn == 27) { Tell("going on", w); Field.Now.Run(null); Game.Current = new PauseMenu(Field.Now, PauseMenu.MapPage); }
            else if (turn == 30) { Tell("the map", w); Game.Current = Field.Now; turn = 0; door++; }
        }
    }
#endif
}
