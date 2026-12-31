// Fights.cs -- what only Kindling of Qasira does in a battle: the other half of ../engine/Battle.cs, which calls all of this.
using Vircon32;

namespace Qasira
{
    public partial class Battle
    {
        static Tone SongOf(Field f, Foe first, bool guardian) =>
            !guardian ? (f.Map.Dungeon >= 0 || f.Map.Indoors ? Music.scuffle : Music.skirmish) : first.Kind == FoeKind.Orrery ? Music.nonight : Music.zero;

        /// Beaten, this one has a scene of its own: nobody here yet.
        static bool OwnEnd(Foe f) => false;

        /// How a guardian (Trick.Guardian) fights, and in what words: see FoeAct.
        static int LookOf(Foe f) => f.Info.Row;

        /// A foe has just been beaten.
        void Fell(Unit t) { }
    }
}
