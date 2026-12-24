// Chapters.cs -- the title's list of chapters: where each begins, and what the party has by then.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Chapters
    {
        public const int Count = 3;
        public static string Name(int i) => i == 0 ? Tr("1  Number Seven", "1  El Número Siete", "1  Le Numéro Sept") : i == 1 ? Tr("2  The King's Road", "2  El Camino del Rey", "2  La Route du Roi") :
            Tr("   The Star Tower", "   La Torre de Estrellas", "   La Tour des Étoiles");

        /// The party as the story has it at the start of chapter i (after Party.NewGame).
        public static Field Start(int i)
        {
            if (i == 0) return Story.Begin();
            Party.Join(1);
            Party.Join(2);
            int level = i == 1 ? 7 : 8;
            foreach (Hero h in Party.Members) {
                while (h.Level < level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
                h.Weapon = h.Armor = 1;
            }
            Party.RestAll();
            Party.Gold = i == 1 ? 300 : 500;
            Party.Bag[(int)Item.Honey] = 1; Party.Bag[(int)Item.Leaf] = 2; Party.Bag[(int)Item.Ash] = 1;
            for (int f = (int)Flag.Woke; f <= (int)Flag.ChapterDone; f++) Party.Set((Flag)f);
            foreach (Flag f in new[] { Flag.OneHolds, Flag.SeenTown, Flag.SeenDunes, Flag.WhiteSand, Flag.GlassEyes, Flag.HomeFlame }) Party.Set(f);
            for (int n = 4 * Party.PerMap; n < 6 * Party.PerMap; n++) Party.SetDone(n);      // the cellar is behind them
            if (i == 1) return new Field("workshop", 9, 7, Dir.Up);
            foreach (Flag f in new[] { Flag.Summoned, Flag.SeenRoad, Flag.SeenCourt, Flag.AtTable, Flag.StarKey, Flag.DinnerDone }) Party.Set(f);
            return new Field("workshop", 9, 8, Dir.Up);
        }
    }
}
