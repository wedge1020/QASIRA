// Keys.cs -- play by keyboard: a v32kbd (the v32io project's keyboard adapter) on gamepad port 3
// works as a second pad. It is read once a frame (Main.cs) and its keys become the pad's buttons
// (In and Pad, in Bot.cs and Main.cs), so the gamepad on port 0 works as before, and both can be
// used at once. The keys are listed on the Options page (Start, Options), while it is
// plugged in, and in README.md.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Keys
    {
        /// The gamepad port of the keyboard: the third of four, counting from 1.
        public const int Port = 2;

        // v32kbd key codes (v32io's keyboard.h): letters, digits and space are their own
        // unshifted ASCII character; these are the others the game uses
        const int KUp = 1, KDown = 2, KLeft = 3, KRight = 4, KLShift = 6, KRShift = 7, KBackspace = 8, KTab = 9,
            KEnter = 13, KEscape = 27, KPageHigh = 30, KPageLow = 31, PageWait = 30;

        /// Key, button, key, button...: which keys stand for which of the pad's buttons.
        static readonly int[] Map = {
            KUp, (int)Button.Up, 'w', (int)Button.Up,
            KDown, (int)Button.Down, 's', (int)Button.Down,
            KLeft, (int)Button.Left, 'a', (int)Button.Left,
            KRight, (int)Button.Right, 'd', (int)Button.Right,
            'z', (int)Button.A, 'j', (int)Button.A, ' ', (int)Button.A, KEnter, (int)Button.A,
            'x', (int)Button.B, 'k', (int)Button.B, KLShift, (int)Button.B, KRShift, (int)Button.B, KBackspace, (int)Button.B,
            'c', (int)Button.X, 'l', (int)Button.X,
            'v', (int)Button.Y, 'i', (int)Button.Y,
            'q', (int)Button.L,
            'e', (int)Button.R, KTab, (int)Button.R,
            KEscape, (int)Button.Start, 'p', (int)Button.Start,
        };

        static readonly bool[] down = new bool[128];    // keys held now
        static readonly int[] held = new int[11];       // by Button: frames held, or 0
        static readonly bool[] on = new bool[11];       // by Button: some key of it is down
        static bool connected, started;
        static int strobe, page, pageFrame;

        /// A keyboard (or something) is plugged into the port.
        public static bool Connected => connected;

        /// Frames the keys of button b have been held (1: pressed this frame), or 0.
        public static int Frames(Button b) => held[(int)b];
        public static bool IsHeld(Button b) => held[(int)b] > 0;
        public static bool IsPressed(Button b) => held[(int)b] == 1;

        /// Reads the keyboard: once every frame, or key events are lost (one comes each frame).
        public static void Poll()
        {
            Gamepad.Select(Port);
            bool now = Gamepad.IsConnected();
            int raw = 0;
            if (now) {
                // the 11 controls packed as v32io does: Left Right Up Down Start A B X Y L R
                if (Gamepad.Left() > 0) raw |= 1;
                if (Gamepad.Right() > 0) raw |= 2;
                if (Gamepad.Up() > 0) raw |= 4;
                if (Gamepad.Down() > 0) raw |= 8;
                if (Gamepad.ButtonStart() > 0) raw |= 16;
                if (Gamepad.ButtonA() > 0) raw |= 32;
                if (Gamepad.ButtonB() > 0) raw |= 64;
                if (Gamepad.ButtonX() > 0) raw |= 128;
                if (Gamepad.ButtonY() > 0) raw |= 256;
                if (Gamepad.ButtonL() > 0) raw |= 512;
                if (Gamepad.ButtonR() > 0) raw |= 1024;
            }
            Gamepad.Select(0);

            if (!started) {
                // the adapter keeps its last event across a reset: that one is old news
                started = true;
                strobe = raw & 3;
            } else if (now != connected) {
                // plugged in or pulled out: what was held is forgotten, the strobe starts over
                for (int k = 0; k < 128; k++) down[k] = false;
                strobe = 0;
                page = 0;
            }
            connected = now;

            // a new event each time the strobe (Left or Right) changes sides
            int side = raw & 3;
            if (connected && side != 0 && side != strobe) {
                strobe = side;
                int code = (raw >> 4) & 127;
                if (page != 0 && Game.Frame - pageFrame <= PageWait) {
                    // the payload of a typed character (an accented letter...): not a key
                    page = 0;
                } else {
                    page = 0;
                    if (code == KPageHigh || code == KPageLow) { page = code; pageFrame = Game.Frame; }
                    else if (code > 0) down[code] = (raw & 4) != 0;     // Up: pressed, Down: released
                }
            }

            for (int b = 0; b < 11; b++) on[b] = false;
            if (connected)
                for (int i = 0; i < Map.Length; i += 2)
                    if (down[Map[i]]) on[Map[i + 1]] = true;
            for (int b = 0; b < 11; b++) held[b] = on[b] ? held[b] + 1 : 0;
        }

        /// The keys, for the Options page: a window at (x, y), 608 by 142. Nothing while no keyboard is plugged in.
        public static void DrawHelp(int x, int y)
        {
            if (!connected) return;
            Gfx.Window(x, y, 608, 142);
            Gfx.Text(x + 20, y + 6, Tr("Keyboard (v32kbd on gamepad port 3):", "Teclado (v32kbd en el puerto 3):", "Clavier (v32kbd sur le port 3) :"), Gfx.GoldInk);
            Gfx.Text(x + 400, y + 6, Tr("connected", "conectado", "branché"), Gfx.GreenInk);
            string[] rows = {
                Tr("Walk, choose", "Andar, elegir", "Marcher, choisir"), Tr("arrows or W A S D", "flechas o W A S D", "flèches ou W A S D"),
                Tr("Talk, sabre, OK (A)", "Hablar, sable, aceptar (A)", "Parler, sabre, OK (A)"), Tr("Z, J, Space, Enter", "Z, J, Espacio, Intro", "Z, J, Espace, Entrée"),
                Tr("Run, back (B)", "Correr, volver (B)", "Courir, retour (B)"), Tr("X, K, Shift, Backspace", "X, K, Mayús, Retroceso", "X, K, Maj, Retour arrière"),
                Tr("Spark from the rod (X)", "Chispa de la vara (X)", "Étincelle du bâton (X)"), "C, L",
                Tr("Menu (Start), map (Y)", "Menú (Start), mapa (Y)", "Menu (Start), carte (Y)"), Tr("Esc, P; V, I", "Esc, P; V, I", "Échap, P ; V, I"),
                Tr("Next friend (R)", "Otro amigo (R)", "Ami suivant (R)"), "E, Tab",
            };
            for (int i = 0; i < rows.Length; i += 2) {
                int ty = y + 26 + i / 2 * 18;
                Gfx.Text(x + 20, ty, rows[i], Gfx.Dim);
                Gfx.Text(x + 316, ty, rows[i + 1]);
            }
        }
    }
}
