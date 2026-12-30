// Stage.cs -- where a battle is fought, in both games: a piece of open ground near the spot where the two sides met, big enough for
// both, with no wall between them, and a camera that shows all of them, the numbers over their heads too. Everybody stands
// in a tile of their own. All of it is worked out in the frame a battle begins in, so it has to be cheap (the `places` test).
using System;
using System.Collections.Generic;

namespace Qasira
{
    public static class Stage
    {
        /// The answers: a place for each, the party first and then the foes, and the camera.
        public static readonly float[] X = new float[12], Y = new float[12];
        public static int CamX, CamY;

        // the ground around the meeting, W by H tiles from (left, top): what a tile is good for
        const int W = 25, H = 17, Reach = 7, Rise = 5;
        const int Shut = 0, Poor = 1, Good = 2;     // Poor: one can walk there, but a doorway, somebody's place, or under a treetop
        static readonly int[] land = new int[W * H], queue = new int[W * H];
        static readonly int[] shuts = new int[W * H + 1];                                   // how many shut tiles there are before this one
        static int left, top;

        // the places, in tiles from the middle, for a party on the left; mirrored if it is on the right
        static readonly int[] partyX = { -3, -4, -3, -4 }, partyY = { -1, 0, 1, 1 };
        static readonly int[] foeX = { 2, 4, 2, 4, 4 }, foeY = { -1, 0, 1, -1, 1 };
        static readonly int[] slotX = new int[12], slotY = new int[12], cell = new int[12];
        static readonly bool[] wide = new bool[12];
        static int count;

        // what the screen has room for: numbers rise 18 pixels over a head and stay clear of the banner; feet stay over the windows
        const int Above = 62, Below = 250, Middle = 172;

        /// Finds the places. `boss`: a guardian leads the foes; `right`: the foes are to the right of the party.
        public static void Set(Area m, Actor player, int friends, List<Foe> foes, bool boss, bool right)
        {
            int px = (int)player.X / 32, py = (int)(player.Y - 4) / 32;
            float ex = 0, ey = 0;
            int tall = 50;
            foreach (Foe e in foes) { ex += e.X; ey += e.Y; if (e.Height > tall) tall = e.Height; }
            int mx = (int)(player.X + ex / foes.Count) / 64, my = (int)(player.Y + ey / foes.Count - 8) / 64;
            left = mx - W / 2; top = my - H / 2;
            Survey(m, px, py, foes[0].Pack);

            count = friends + foes.Count;
            bool lone = foes.Count == 1;
            for (int i = 0; i < friends; i++) { slotX[i] = partyX[i & 3]; slotY[i] = partyY[i & 3]; }
            // the big ones behind, where there is room for them: one in the middle, two above each other with a small one before them
            int bigs = 0, big = 0, small = 0;
            foreach (Foe e in foes) if (e.Height > 50) bigs++;
            for (int i = 0; i < foes.Count; i++) {
                int k = friends + i;
                wide[k] = foes[i].Height > 50;
                if (lone) { slotX[k] = 3; slotY[k] = boss ? 1 : 0; }
                else if (bigs == 0) { slotX[k] = foeX[i % 5]; slotY[k] = foeY[i % 5]; }
                else if (wide[k]) { slotX[k] = 4; slotY[k] = bigs == 1 ? 0 : big++ % 2 * 2 - 1; }
                else { slotX[k] = 2; slotY[k] = bigs > 1 ? 0 : small++ % 2 * 2 - 1; }
            }

            // the middle that costs least: the nearest one where everybody has a place and nothing stands between
            int best = 1 << 30, bx = W / 2, by = H / 2, bs = right ? 1 : -1, bn = 0;
            int highest = (m.H * 32 - 360);
            for (int ring = 0; ring <= Reach && ring * 3 < best; ring++)
                for (int dy = -Math.Min(ring, Rise); dy <= ring && dy <= Rise; dy++) {
                    int step = dy == -ring || dy == ring || ring == 0 ? 1 : ring * 2;
                    for (int dx = -ring; dx <= ring; dx += step) {
                        int c = (H / 2 + dy) * W + W / 2 + dx;
                        if (land[c] == Shut) continue;
                        int near = ring * 3;
                        // where the edge of the map holds the camera, they would be under the windows or off the top
                        if (highest > 0) {
                            int cam = (my + dy) * 32 + 21 - Middle;
                            int off = cam > highest ? cam - highest - 24 : cam < 0 ? -cam - (tall > 100 ? 0 : 24) : 0;
                            if (off > 0) near += off / 2;
                        }
                        // even the narrowest line-up would have these in its way
                        int walls = (shuts[c + 3] - shuts[c - 2]) * 7 + (shuts[c + 3 - W] - shuts[c - 2 - W] + shuts[c + 3 + W] - shuts[c - 2 + W]) * 4;
                        if (near + walls >= best) continue;
                        for (int side = -1; side <= 1; side += 2)
                            for (int narrow = 0; narrow < 3; narrow++) {
                                int cost = near + (side == (right ? 1 : -1) ? 0 : 5) + narrow * 6;
                                if (cost < best) cost = Cost(c, side, narrow, cost, best);
                                if (cost < best) { best = cost; bx = W / 2 + dx; by = H / 2 + dy; bs = side; bn = narrow; }
                            }
                    }
                }

            for (int i = 0; i < count; i++) Take(i, bx, by, bs, bn);
            for (int i = 0; i < count; i++) {
                int tx = left + cell[i] % W, ty = top + cell[i] / W;
                X[i] = tx * 32 + 16;
                // not in line like chessmen: the upper ones a little higher in their tile, the lower ones lower
                Y[i] = ty * 32 + (ty < top + by ? 14 : ty > top + by ? 28 : 21);
            }
            Frame(m, friends, foes);
        }

        // which tiles can be walked to from where the party is: nobody may be put behind a wall, a lock, a tree or water,
        // where they could not walk out again after the battle, nor past a gate that only a foot on a plate holds up
        static void Survey(Area m, int px, int py, int pack)
        {
            Array.Fill(land, Shut);
            int first = (py - top) * W + px - left, n = 0;
            if (px < left || py < top || px >= left + W || py >= top + H) return;
            if (m.GatesHeld)
                foreach (Prop p in m.Props)
                    if (p.Kind == PropKind.Gate && p.When == 'o' && !p.Gone) { Mark(p.X, p.Y, -1); Mark(p.X, p.Y + 1, -1); }
            bool[] solid = m.Solid;
            int mw = m.W, mh = m.H;
            land[first] = Good;
            queue[n++] = first;
            for (int k = 0; k < n; k++) {
                int c = queue[k], x = c % W, y = c / W, at = (top + y) * mw + left + x;
                bool l = left + x <= 0 || solid[at - 1], r = left + x >= mw - 1 || solid[at + 1];
                bool u = top + y <= 0 || solid[at - mw], d = top + y >= mh - 1 || solid[at + mw];
                if (l && r || u && d || m.Over[at] >= 0) land[c] = Poor;
                if (!l && x > 0 && land[c - 1] == Shut) { land[c - 1] = Good; queue[n++] = c - 1; }
                if (!r && x < W - 1 && land[c + 1] == Shut) { land[c + 1] = Good; queue[n++] = c + 1; }
                if (!u && y > 0 && land[c - W] == Shut) { land[c - W] = Good; queue[n++] = c - W; }
                if (!d && y < H - 1 && land[c + W] == Shut) { land[c + W] = Good; queue[n++] = c + W; }
            }
            foreach (Foe e in m.Foes) if (e.Pack != pack && !e.Dead) Mark((int)e.X / 32, (int)(e.Y - 4) / 32, Poor);
            foreach (Npc e in m.Npcs) Mark((int)e.X / 32, (int)(e.Y - 4) / 32, Poor);
            // on a way out, or a step from it, nobody stands at all
            foreach (Warp w in m.Warps)
                for (int y = w.Y; y <= w.Y + w.H; y++)
                    for (int x = w.X; x < w.X + w.W; x++) Mark(x, y, -1);
            n = 0;
            for (int i = 0; i < land.Length; i++) { if (land[i] <= 0) n++; shuts[i + 1] = n; }
        }

        static void Mark(int x, int y, int what)
        {
            x -= left; y -= top;
            if (x >= 0 && y >= 0 && x < W && y < H && (land[y * W + x] > 0 || what < 0)) land[y * W + x] = what;
        }

        static int Land(int x, int y) => x < 0 || y < 0 || x >= W || y >= H ? Shut : land[y * W + x];

        // how far along the row somebody stands: a tile nearer in a narrower place, and in the narrowest each side in one column
        static int Along(int i, int side, int narrow) => slotX[i] > 0 ? side * (narrow == 2 ? (wide[i] && count > 4 ? 3 : 2) : slotX[i] - narrow) : side * (narrow == 2 ? -2 : slotX[i] + narrow);

        // what is wrong with this middle: whatever stands between the two sides, and places that are missing or poor
        static int Cost(int c, int side, int narrow, int cost, int best)
        {
            int far = 4 - narrow;
            if (c < W + far || c >= W * (H - 1) - far || c % W < far || c % W >= W - far) return best;
            int lo = c - far, hi = c + far + 1;
            cost += (shuts[hi] - shuts[lo]) * 7 + (shuts[hi - W] - shuts[lo - W] + shuts[hi + W] - shuts[lo + W]) * 4;
            for (int i = 0; i < count && cost < best; i++) {
                int at = c + slotY[i] * W + Along(i, side, narrow), k = land[at];
                if (k <= 0) cost += 8;
                else if (k == Poor) cost += 5;
                if (wide[i] && land[at + side] == Shut) cost += 3;      // half in the wall
            }
            return cost;
        }

        // a place for one: the slot itself, or the best tile near it from where the middle is in sight
        static void Take(int i, int bx, int by, int side, int narrow)
        {
            int wx = bx + Along(i, side, narrow), wy = by + slotY[i], best = 1 << 30, found = by * W + bx;
            for (int r = 0; r <= 8 && r * 4 < best; r++)
                for (int y = wy - r; y <= wy + r; y++) {
                    int step = y == wy - r || y == wy + r || r == 0 ? 1 : r * 2;
                    for (int x = wx - r; x <= wx + r; x += step) {
                        int k = Land(x, y);
                        if (k <= 0) continue;
                        int dx = Math.Abs(x - wx), dy = Math.Abs(y - wy);
                        int cost = (dx + dy) * 4 + (k == Poor ? 6 : 0);
                        if (Math.Abs(y - by) > 2) cost += 12;               // off the screen, or nearly
                        if (cost >= best || Taken(i, y * W + x)) continue;
                        if ((x - bx) * Along(i, side, narrow) <= 0) cost += 10;     // on the wrong side
                        if (cost >= best || !Sees(x, y, bx, by)) continue;
                        best = cost; found = y * W + x;
                    }
                }
            cell[i] = found;
        }

        static bool Taken(int n, int c)
        {
            for (int i = 0; i < n; i++) if (cell[i] == c) return true;
            return false;
        }

        static bool Sees(int x, int y, int bx, int by)
        {
            int n = Math.Max(Math.Abs(x - bx), Math.Abs(y - by)) * 2;
            for (int i = 1; i < n; i++)
                if (land[(y * n * 2 + (by - y) * i * 2 + n) / (n * 2) * W + (x * n * 2 + (bx - x) * i * 2 + n) / (n * 2)] == Shut) return false;
            return true;
        }

        /// The camera for the places as they are: everybody between the banner and the windows. Past the edge of the map only as far
        /// as it takes for that.
        public static void Frame(Area m, int friends, List<Foe> foes)
        {
            int l = 1 << 30, r = 0, head = 1 << 30, feet = 0;
            for (int i = 0; i < friends + foes.Count; i++) {
                int x = (int)X[i], y = (int)Y[i], tall = i < friends ? 50 : foes[i - friends].Height;
                if (x < l) l = x;
                if (x > r) r = x;
                if (y > feet) feet = y;
                if (y - tall < head) head = y - tall;
            }
            int mw = m.W * 32 - 640, mh = m.H * 32 - 360;
            CamX = (l + r) / 2 - 320;
            CamX = mw < 0 ? mw / 2 : Math.Clamp(CamX, 0, mw);
            int low = feet - Below, high = head - Above;        // no less than low, or feet are hidden; no more than high, or heads
            CamY = (low + high) / 2;
            CamY = mh < 0 ? mh / 2 : Math.Clamp(CamY, 0, mh);
            if (CamY < low) CamY = low;
            if (CamY > high) CamY = low <= high ? high : Math.Max(high, Math.Min(low, head - 20));
        }
    }
}
