// Walks.cs -- what only Kindling of Qasira does while one walks about: the other half of ../engine/Field.cs, which calls all of this.
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class Field
    {
        // where one stands at home (Party.Home): the workshop
        const int HomeX = 9, HomeY = 7;

        /// Older saves know the place, but not the spot (spot < 0).
        static void OldSpot(ref string area, ref int spot)
        {
            if (area == Party.Home && spot < 0) spot = Checkpoint.Pack(HomeX, HomeY);
        }

        /// The first time on the water; null: nothing is said. (Nobody swims yet: Flag.Keel is for a later chapter.)
        static IEnumerator<int> FirstSwim() => null;

        /// A lamp that can be put out (Lamp.Shadow) is touched: this story has none.
        IEnumerator<int> PutOut(Lamp l) => null;

        /// Does a spark from the rod begin a battle with this one's pack? Here it does, on every difficulty. (In Embers only on Easy.)
        static bool SparkBegins(Foe f) => true;

        // who rides on Tik in the water; and what carries them without him: nothing yet
        static bool Rides(Actor a) => true;
        static void OwnRaft(int x, int y) { }
    }
}
