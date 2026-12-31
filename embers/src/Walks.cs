// Walks.cs -- what only Embers of Qasira does while one walks about: the other half of ../engine/Field.cs, which calls all of this.
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class Field
    {
        // where one stands at home (Party.Home): the inn, before the counter
        const int HomeX = 8, HomeY = 6;

        /// Older saves know the place, but not the spot (spot < 0).
        static void OldSpot(ref string area, ref int spot)
        {
            // the inns: before the counter
            if (area == "marsa") area = "inn4";
            if (area == "inn2" || area == "inn3" || area == "inn4") { if (spot < 0) spot = Checkpoint.Pack(8, 6); }
            if (area == "inn" && spot < 0) spot = Checkpoint.Pack(8, 6);
        }

        /// The first time on the water, on Tik, and later on the Shade; null: it is not the first.
        static IEnumerator<int> FirstSwim()
        {
            if (!Party.Is(Flag.Swam)) { Party.Set(Flag.Swam); return Quest.FirstSwim(); }
            if (Party.Is(Flag.TikStays) && !Party.Is(Flag.ShadeSwam)) { Party.Set(Flag.ShadeSwam); return Sea.FirstSwim(); }
            return null;
        }

        /// A lamp that can be put out (Lamp.Shadow) is touched.
        IEnumerator<int> PutOut(Lamp l) => Sea.Snuff(this, l);

        /// Does a spark from the rod begin a battle with this one's pack? Only on Easy: on Normal and Hard one has to walk up to
        /// them (the author, 2026-12-31). Never with a guardian or Zahir.
        static bool SparkBegins(Foe f) => Party.Mode == Difficulty.Easy && !f.IsGuardian && f.Kind != FoeKind.Bandit;

        // on the water without Tik: the Shade spreads out on it, and keeps an eye on them
        static bool Rides(Actor a) => a.Row != Actor.ShadeRow;
        static void OwnRaft(int x, int y)
        {
            Video.SetMultiplyColor(0xFF603040);
            Gfx.UiZoom(Gfx.BigShadow, x, y + 4, 1.1f, 1.2f);
            Gfx.UiZoom(Gfx.BigShadow, x, y + 4, 0.9f, 1f);
            Video.SetMultiplyColor(Color.White);
            Gfx.Glow(x - 24, y + 6, 0.07f, 0xFF60C0FF); Gfx.Glow(x - 14, y + 7, 0.07f, 0xFF60C0FF);
        }
    }
}
