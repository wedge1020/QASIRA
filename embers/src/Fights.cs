// Fights.cs -- what only Embers of Qasira does in a battle: the other half of ../engine/Battle.cs, which calls all of this.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public partial class Battle
    {
        static Tone SongOf(Field f, Foe first, bool guardian) =>
            !guardian ? Music.battle : first.Kind == FoeKind.Shade ? Music.boss : Music.guardian;

        /// Beaten, this one has a scene of its own: it does not vanish, and there is no victory dance. (Its Gold and Xp are not given.)
        static bool OwnEnd(Foe f) => f.Kind == FoeKind.Shade;

        /// How a guardian (Trick.Guardian) fights, and in what words: see FoeAct.
        static int LookOf(Foe f) => f.Kind == FoeKind.Weeper ? 5 : f.Kind == FoeKind.LongVeil ? 4 : f.Kind == FoeKind.OldRoot ? 3 : f.Info.Row;

        /// A foe has just been beaten.
        void Fell(Unit t)
        {
            if (t.F.Kind != FoeKind.Goad) return;
            float gx = t.A.X;
            field.Map.Lights.RemoveAll(l => Math.Abs(l.X - gx) < 20);
            int n = Goads;
            Say(n > 1 ? Tr("A goad goes out. The Weeper is quieter.", "Se apaga un aguijón. La Que Llora se calma un poco.", "Un aiguillon s'éteint. La Pleureuse se calme un peu.") :
                n == 1 ? Tr("One goad left.", "Queda un solo aguijón.", "Il ne reste qu'un aiguillon.") : Tr("It's dark.", "Está oscuro.", "Il fait noir."));
        }
    }
}
