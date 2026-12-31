// Game.cs -- the frame loop, fades and the menu pad of both games. A game's own src/Main.cs has the cartridge lines (its name, its
// pictures, its songs); its TitleScene (Scenes.cs) is where the loop begins.
using System;
using System.Collections.Generic;
using Vircon32;

namespace Qasira
{
    /// One screen of the game: the title, the field (battles are part of it), the ending.
    public abstract class Scene
    {
        public virtual void Enter() { }
        public abstract void Update();
        public abstract void Draw();
        /// Does the time on this screen count as play (Game.PlayFrames)? The title, the cast and the credits do not.
        public virtual bool Played => false;
    }

    public static class Game
    {
        public static Scene Current;
        public static int Frame;                // frames since power-on
        public static int PlayFrames;           // sixtieths of a second played in this adventure (kept in the save; Clock)
        public static Random Rnd = new Random(Time.Seed());

        static Scene next;
        const int Dark = 64;
        static int fade;                        // 0 clear ... Dark black
        static int fadeDir, step;               // what a frame adds to it, and the same without its sign
        static Action onBlack;                  // run when the screen is black, instead of a new scene

        public static bool Fading => fadeDir != 0;

        /// How fast a fade is: a door's takes a quarter of a second each way, a slow one (between the scenes of an ending) a second.
        public const int Quick = 4, Slow = 1;

        /// Fades out, changes scene, fades in.
        public static void Go(Scene s, int pace = Quick) { next = s; onBlack = null; fadeDir = step = pace; }
        /// Fades out, does something unseen (moves to another map, sleeps), fades in.
        public static void Blink(Action middle, int pace = Quick) { onBlack = middle; next = null; fadeDir = step = pace; }

        static void StepFade()
        {
            if (fadeDir == 0) return;
            fade += fadeDir;
            if (fade >= Dark) {
                fade = Dark;
                fadeDir = -step;
                Video.FillRect(0, 0, 640, 360, Black);          // what stays on the screen while the next map is made
                if (onBlack != null) { Action a = onBlack; onBlack = null; a(); }
                else if (next != null) { Current = next; next = null; Current.Enter(); }
                // black is the moment to collect: the old map is garbage and nobody sees a pause
                Breathe();
                while (v32.GCIdle(20000)) Breathe(250000);      // so much in each frame as there is room for
            } else if (fade <= 0) {
                fade = 0;
                fadeDir = 0;
            }
        }

        static readonly int Black = Color.RGBA(8, 5, 18, 255);

        /// Long work that nobody watches (a map being made, a story being saved) calls this now and then, from Update and never from
        /// Draw: when fewer than `room` of the frame's 250000 cycles are left, the frame ends here and the work goes on in the next. What was
        /// on the screen stays there, and the music keeps its time. Without it such work runs past the end of the frame: a
        /// missed WAIT. What comes before the next call has to fit in `room`. The `waits` test looks for places that need one.
        public static void Breathe(int room = 150000)
        {
#if !T_BOT
            if (Time.CycleCounter() < 250000 - room) return;
            EndFrame();
            Keys.Poll();                        // every frame has its key event
#endif
        }

        static void EndFrame()
        {
#if T_WAITS
            Waits.Count();
#endif
            Time.EndFrame();
#if T_WAITS
            Waits.Begin();
#endif
        }

        static int clock;                       // the console's frame counter, the last time Clock looked
        /// Counts the time that really went by, dropped frames too, on every screen that is part of the adventure.
        static void Clock()
        {
#if T_BOT
            int gone = 1;                       // it does not wait for frames: each step is one
#else
            int now = Time.FrameCounter(), gone = now - clock;
            clock = now;
#endif
            if (Current.Played && gone > 0) PlayFrames += gone;
        }

        /// The time played, for a page: 12:34:56.
        public static string PlayTime() => PlayTime(PlayFrames);
        public static string PlayTime(int frames)
        {
            int s = frames / 60;
            return $"{s / 3600}:{s / 60 % 60:D2}:{s % 60:D2}";
        }

        static void Main()
        {
            Gfx.Init();
            Gamepad.Select(0);
#if DEBUGSTART
            Debug.Start();
#else
            Current = new TitleScene();
            Current.Enter();
#endif
            while (true) {
                Frame++;
                Clock();
#if T_CLOCK
                if (Frame == 900) Debug.Stop("played " + PlayTime());       // most of it in the pause menu
#endif
#if T_BOT
                Bot.Think();
#else
                Keys.Poll();                    // every frame, fades and all: one key event comes a frame
#endif
#if T_WAITS
                Waits.Step();
#endif
                StepFade();
                if (fadeDir <= 0) Current.Update();
#if T_BOT
                // nobody is watching: no pictures but one in 64, and no waiting
                if (Frame % 64 != 0) continue;
#endif
#if !T_ATLAS
                Gfx.Animate();                  // (still water for tools/makemap.sh)
#endif
                Current.Draw();
                if (fade > 0)
                    Video.FillRect(0, 0, 640, 360, Color.RGBA(8, 5, 18, Math.Min(255, fade * 4)));
#if PERF
                Perf.Draw();
#endif
                EndFrame();
            }
        }

        public static int Roll(int n) => Rnd.Next(n);
    }

    /// Menu sounds, and directions that repeat while they are held (on the pad or the keyboard).
    public static class Pad
    {
        static bool Rep(int held) => held == 1 || (held > 18 && held % 5 == 0);
        public static bool Up => Rep(Math.Max(Gamepad.Up(), Keys.Frames(Button.Up)));
        public static bool Down => Rep(Math.Max(Gamepad.Down(), Keys.Frames(Button.Down)));
        public static bool Left => Rep(Math.Max(Gamepad.Left(), Keys.Frames(Button.Left)));
        public static bool Right => Rep(Math.Max(Gamepad.Right(), Keys.Frames(Button.Right)));
        public static bool Ok => In.IsPressed(Button.A);
        public static bool Back => In.IsPressed(Button.B);

        /// Moves a menu's cursor and plays the sounds; the new position.
        public static int Move(int at, int count, int columns)
        {
            int was = at;
            if (count < 1) return 0;
            if (Up) at -= columns;
            if (Down) at += columns;
            if (columns > 1 && Left) at--;
            if (columns > 1 && Right) at++;
            if (at < 0) at += columns > 1 ? columns : count;
            if (at >= count) at = columns > 1 ? was : 0;
            if (at != was) Synth.Sfx(Music.cursor);
            return at;
        }
    }
}
