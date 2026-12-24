// Kindling of Qasira: Before the Lamp -- an action RPG for Vircon32, written in C# for v32cs: nine hundred years before Embers of Qasira.
// The engine (Field, Area, Battle, Dialog, Gfx, Keys, Floors, People, Party, Scenes) is QASIRA's, in the same namespace, so
// that a fix in one game can be carried to the other.
//   make            (see the Makefile; README.md says how the game is put together)
#title "Kindling of Qasira"
#version "0.1"
#saveid "Kindling of Qasira"
#texture TilesTex "../gfx/tiles.png"
#texture ActorsTex "../gfx/actors.png"
#texture Actors2Tex "../gfx/actors2.png"
#texture UiTex "../gfx/ui.png"
#texture TitleTex "../gfx/title.png"
#texture GlowTex "../gfx/glow.png"
#texture StoryTex "../gfx/prologue.png"
#texture CastTex "../gfx/cast.png"
#tone Music "../music/kindling.tone"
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
    }

    public static class Game
    {
        public static Scene Current;
        public static int Frame;                // frames since power-on
        public static int PlayFrames;           // frames of this adventure (kept in the save)
        public static Random Rnd = new Random(Time.Seed());

        static Scene next;
        static int fade;                        // 0 clear ... 16 black
        static int fadeDir;
        static Action onBlack;                  // run when the screen is black, instead of a new scene

        public static bool Fading => fadeDir != 0;

        /// Fades out, changes scene, fades in.
        public static void Go(Scene s) { next = s; onBlack = null; fadeDir = 1; }
        /// Fades out, does something unseen (moves to another map, sleeps), fades in.
        public static void Blink(Action middle) { onBlack = middle; next = null; fadeDir = 1; }

        static void StepFade()
        {
            if (fadeDir == 0) return;
            fade += fadeDir;
            if (fade >= 16) {
                fade = 16;
                fadeDir = -1;
                if (onBlack != null) { Action a = onBlack; onBlack = null; a(); }
                else if (next != null) { Current = next; next = null; Current.Enter(); }
                // black is the moment to collect: the old map is garbage and nobody sees a pause
                v32.GCIdle(20000);
            } else if (fade <= 0) {
                fade = 0;
                fadeDir = 0;
            }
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
#if T_BOT
                Bot.Think();
#else
                Keys.Poll();                    // every frame, fades and all: one key event comes a frame
#endif
                StepFade();
                if (fadeDir <= 0) Current.Update();
#if T_BOT
                // nobody is watching: no pictures but one in 64, and no waiting
                if (Frame % 64 != 0) continue;
#endif
                Gfx.Animate();
                Current.Draw();
                if (fade > 0)
                    Video.FillRect(0, 0, 640, 360, Color.RGBA(8, 5, 18, Math.Min(255, fade * 16)));
#if PERF
                Perf.Draw();
#endif
                Time.EndFrame();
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
