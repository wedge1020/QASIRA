// Chapters.cs -- the title's list of chapters: where each begins, and what the party has by then.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Chapters
    {
        public const int Count = 5;
        public static string Name(int i) => i == 0 ? Tr("1  Number Seven", "1  El Número Siete", "1  Le Numéro Sept") : i == 1 ? Tr("2  The King's Road", "2  El Camino del Rey", "2  La Route du Roi") :
            i == 2 ? Tr("   The Star Tower", "   La Torre de Estrellas", "   La Tour des Étoiles") : i == 3 ? Tr("3  Just the One", "3  Solo Uno", "3  Un Seul") : Tr("   The Whisperwood", "   El Bosque Susurrante", "   Le Bois aux Murmures");

        public static int LevelOf(int i) => 0;          // the title does not say it
        public const int ListX = 178, ListW = 294;      // where the title's list stands (../engine/Scenes.cs)

        /// A chapter picked on the title. The first is a new game, pictures and all.
        public static Scene Begin(int i, Difficulty mode)
        {
            Party.NewGame();
            Party.Mode = mode;
            return i == 0 ? new VignetteScene() : Start(i);
        }

        /// The party as the story has it at the start of chapter i (after Party.NewGame).
        public static Field Start(int i)
        {
            if (i == 0) return Story.Begin();
            Party.Join(1);
            Party.Join(2);
            int level = i == 1 ? 7 : i == 2 ? 8 : i == 3 ? 11 : 13;
            foreach (Hero h in Party.Members) {
                while (h.Level < level) h.Gain(Hero.XpFor(h.Level) - h.Xp);
                h.Weapon = h.Armor = i < 3 ? 1 : i - 1;
            }
            Party.RestAll();
            Party.Gold = i == 1 ? 300 : i == 2 ? 500 : 900;
            Party.Bag[(int)Item.Honey] = 1; Party.Bag[(int)Item.Leaf] = 2; Party.Bag[(int)Item.Ash] = 1;
            for (int f = (int)Flag.Woke; f <= (int)Flag.ChapterDone; f++) Party.Set((Flag)f);
            foreach (Flag f in new[] { Flag.OneHolds, Flag.SeenTown, Flag.SeenDunes, Flag.WhiteSand, Flag.GlassEyes, Flag.HomeFlame }) Party.Set(f);
            for (int n = 4 * Party.PerMap; n < 6 * Party.PerMap; n++) Party.SetDone(n);      // the cellar is behind them
            if (i == 1) return new Field("workshop", 9, 7, Dir.Up);
            foreach (Flag f in new[] { Flag.Summoned, Flag.SeenRoad, Flag.SeenCourt, Flag.AtTable, Flag.StarKey, Flag.DinnerDone }) Party.Set(f);
            if (i == 2) return new Field("workshop", 9, 8, Dir.Up);
            for (Flag f = Flag.StarKey; f <= Flag.Chapter2Done; f++) Party.Set(f);
            Party.Set(Flag.Lens); Party.Set(Flag.Ram);
            for (int n = 9 * Party.PerMap; n < 12 * Party.PerMap; n++) Party.SetDone(n);     // the tower too
            Party.Bag[(int)Item.Honey] = 3;
            if (i == 3) return new Field("workshop", 9, 8, Dir.Up);
            for (Flag f = Flag.CartReady; f <= Flag.MineShut; f++) Party.Set(f);
            for (int n = 13 * Party.PerMap; n < 16 * Party.PerMap; n++) Party.SetDone(n);    // and the mine
            return new Field("wood", 14, 5, Dir.Down);
        }
    }
}
