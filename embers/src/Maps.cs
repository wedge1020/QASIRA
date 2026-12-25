// Maps.cs -- the places of the game, one class each.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public class Town : Area
    {
        const int Night = 0xFFB88C90, Day = 0xFFF4F8FF;
        public int LampX, LampY;
        public int FlameX => LampX * 32 + 7;    // the tip of the Lamp's spout
        public int FlameY => LampY * 32 + 36;

        /// The ember in the spout, red and small; brighter once it has its kindling.
        public void Glow()
        {
            Lights.Add(new Light(FlameX, FlameY, Party.Is(Flag.WickHome) ? 4f : Party.Is(Flag.KindlingHome) ? 2.6f : 1.2f, Party.Is(Flag.KindlingHome) ? 0xFF183870 : 0xFF102058));
        }

        protected override void Build()
        {
            bool lit = Party.Is(Flag.LampLit);
            Title = Tr("Nurabad, the Lamp Town", "Nurabad, la Villa de la Lámpara", "Nurabad, la Ville de la Lampe");
            Song = Music.town;
            Tint = lit ? Day : Night;
            Dark = true;
            Size(44, 36, '.');
            // the square, its streets, the gardens
            Rect(',', 10, 9, 24, 14);
            Rect(',', 19, 5, 6, 5);
            Rect(',', 20, 23, 4, 13);
            Rect(',', 4, 16, 6, 3);
            Rect(',', 34, 16, 6, 3);
            Rect(',', 28, 23, 3, 5);
            Blob('"', 5, 27, 5, 4);
            Blob('"', 38, 28, 5, 5);
            Blob('~', 38, 28, 2, 2);
            Blob('"', 3, 4, 3, 3);
            Blob('"', 40, 4, 3, 3);

            LampX = 20; LampY = 2;
            Put(lit ? T.GLAMP_L : T.GLAMP, LampX, LampY, 3, 4, 2, 2);
            if (lit) {
                Lights.Add(new Light(LampX * 32 + 16, LampY * 32 + 16, 5f, 0xFF286078));
                Lights.Add(new Light(LampX * 32 + 48, LampY * 32 + 60, 8f, 0xFF142838));
            }
            Put(T.FOUNT, 20, 13, 3, 3, 1, 2);

            House(4, 12, 7, false, 3, T.SIGN_INN);              // the inn
            House(33, 12, 7, true, 3, T.SIGN_SHOP);             // the shop
            House(26, 24, 7, true, 3, T.SIGN_GUILD);            // the guild
            Put(T.DOME, 27, 22, 4, 3, 2, 0);
            House(8, 2, 6, false, 2, -1);
            House(29, 2, 6, true, 3, -1);
            House(10, 25, 6, false, 2, -1);
            House(36, 20, 5, false, 1, -1);
            House(2, 20, 5, true, 2, -1);
            Put(T.BANNER, 18, 6, 1, 2, 1, 1);
            Put(T.BANNER, 25, 6, 1, 2, 1, 1);
            Put(T.STALL, 13, 18, 3, 2, 1, 1);
            Put(T.STALL2, 28, 17, 3, 2, 1, 1);
            Put(T.WELL, 12, 10, 2, 2, 1, 1);
            Put(T.CAMEL, 30, 9, 2, 2, 1, 1);
            Put(T.POT, 11, 16); Put(T.BARREL, 16, 19); Put(T.CRATE, 32, 18); Put(T.SACK, 31, 18);
            Put(T.POT, 33, 28); Put(T.CRATE, 16, 28); Put(T.BARREL, 17, 28);
            Put(T.BUSH, 3, 25); Put(T.BUSH, 41, 31);
            Flat(T.FLOWER, 6, 25, 1, 1); Flat(T.FLOWER, 7, 29, 1, 1); Flat(T.FLOWER, 35, 30, 1, 1);
            Flat(T.REEDS, 36, 26, 1, 1);
            Palm(4, 28); Palm(8, 26); Palm(35, 26); Palm(41, 27); Palm(2, 5); Palm(41, 5); Palm(17, 9); Palm(26, 9);
            Palm(17, 25); Palm(26, 32);
            for (int i = 0; i < 6; i++) { Put(T.FENCE, 1 + i * 3, 34, 3, 1, 0, 1); Put(T.FENCE, 25 + i * 3, 34, 3, 1, 0, 1); }
            Lantern(19, 11, true); Lantern(24, 11, true); Lantern(12, 21, lit); Lantern(31, 21, true);
            Lantern(19, 24, lit); Lantern(24, 24, true); Lantern(19, 32, true); Lantern(24, 32, lit);

            AddNpc("elder", 3, 24, 7, Dir.Down);
            if (!Party.Is(Flag.NoorJoined)) AddNpc("noor", 1, 23, 8, Dir.Left);
            AddNpc("guard", 7, 24, 33, Dir.Down);
            AddNpc("kid", 8, 17, 14, Dir.Right).Wanders = true;
            AddNpc("lady", 9, 26, 17, Dir.Left).Wanders = true;
            AddNpc("seer", 10, 10, 20, Dir.Right);
            AddNpc("merch", 5, 14, 17, Dir.Down);
            AddNpc("driver", 7, 29, 10, Dir.Left).Row = 5;

            AddWarp(7, 15, 1, 1, "inn", 7, 8, Dir.Up);
            AddWarp(36, 15, 1, 1, "shop", 7, 8, Dir.Up);
            AddWarp(29, 27, 1, 1, "guild", 7, 8, Dir.Up);
            AddWarp(19, 35, 6, 1, "dunes", 31, 2, Dir.Down);
            Warp gate = Warps[Warps.Count - 1];
            gate.Locked = true;
            gate.Needs = Flag.NoorJoined;
            gate.LockedText = Tr("You should talk to the Elder before heading into the dunes. He's by the Great Lamp, at the north end of the square.",
                "Antes de salir a las dunas deberías hablar con el Anciano. Está junto a la Gran Lámpara, al norte de la plaza.",
                "Tu devrais parler à l'Ancien avant de partir dans les dunes. Il est près de la Grande Lampe, au nord de la place.");
            AddChest(0, 2, 30, (int)Item.Potion, 2);
            if (Party.Is(Flag.NoorStays) && !lit) {
                // the second act: Noor at the Lamp, keeping the ember
                AddNpc("noor", 1, 21, 7, Dir.Up);
                Glow();
            }
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.LampLit) && !Party.Is(Flag.Spring) ? Sea.Finale(Field.Now) :
            Party.Is(Flag.ShadeBeaten) && !Party.Is(Flag.LampFailed) ? Act2.Homecoming(Field.Now, this) :
            Party.Is(Flag.MetElder) ? null : Story.Opening(Field.Now);
        // with the heartwood in hand, before the Lamp
        public override IEnumerator<int> Step(Field f)
        {
            if (Party.Is(Flag.NoorStays) && Game.Frame % 20 == 0 && f.CamY < FlameY + 20) {
                if (Party.Is(Flag.KindlingHome)) f.Burst(Gfx.Fire, 4, FlameX, FlameY - 4, 5).Scale = Party.Is(Flag.WickHome) ? 1.2f : 0.6f;
                else f.Burst(Gfx.Ember, 2, FlameX, FlameY, 10);
            }
            if (f.Player.Y >= 12 * 32) return null;
            return Party.Is(Flag.Heartwood) && !Party.Is(Flag.KindlingHome) ? Act2.Kindling(f, this) : Party.Is(Flag.Wick) && !Party.Is(Flag.WickHome) ? Qamar.WickHome(f, this) :
                   Party.Is(Flag.Oil) && !Party.Is(Flag.OilHome) ? Sea.Home(f, this) : null;
        }
        public override IEnumerator<int> Talk(Npc n) => Party.Is(Flag.LampFailed) && (n.Id == "noor" || n.Id == "elder" || n.Id == "guard" || n.Id == "lady") ? Act2.Town(Field.Now, n) : Story.Town(Field.Now, n);
    }

    /// The three houses one can enter share a room.
    public abstract class Room : Area
    {
        protected void Shell(int backX, int backY)
        {
            house = true;
            Song = Music.inn;
            Size(15, 11, ' ');
            Rect('#', 1, 0, 13, 10);
            Rect('-', 2, 3, 11, 6);
            Flat(T.MAT, 7, 9, 1, 1);
            cells[9 * W + 7] = '-';
            AddWarp(7, 9, 1, 1, Name == "inn4" || Name == "shop4" ? "marsa" : Name == "inn3" || Name == "shop3" || Name == "guild2" ? "qamar" : Name == "inn2" || Name == "shop2" ? "marsh" : "town", backX, backY, Dir.Down);
        }

        protected void Rug(int x, int y, int w, int h)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                    Deco[(y + j) * W + x + i] = T.RUG + (j == 0 ? 0 : j == h - 1 ? 64 : 32) + (i == 0 ? 0 : i == w - 1 ? 2 : 1);
        }
    }

    public class Inn : Room
    {
        protected override void Build()
        {
            bool reeds = Name == "inn2";
            bool qamar = Name == "inn3", marsa = Name == "inn4";
            Title = marsa ? Tr("The Patient Anchor", "El Ancla Paciente", "L'Ancre Patiente") : qamar ? Tr("The Long Night's Rest", "El Descanso de la Noche Larga", "Le Repos de la Longue Nuit") : reeds ? Tr("The Sleeping Heron", "La Garza Dormida", "Le Héron Endormi") : Tr("The Crescent Pillow", "La Luna Mullida", "L'Oreiller du Croissant");
            Shell(marsa ? 6 : reeds ? 19 : 7, marsa ? 8 : qamar ? 9 : reeds ? 18 : 16);
            Rug(6, 5, 3, 3);
            Put(T.BED, 2, 3, 1, 2, 0, 2); Put(T.BED, 4, 3, 1, 2, 0, 2); Put(T.BED, 2, 6, 1, 2, 0, 2);
            Put(T.STOVE, 12, 2, 1, 2, 0, 1);
            Put(T.COUNTER, 9, 4, 3, 1, 0, 1);
            Put(T.PLANT, 12, 8); Put(T.TABLE, 10, 7, 2, 1, 0, 1);
            AddNpc("keeper", marsa ? Sea.Keeper : qamar ? Qamar.Weaver : 4, 10, 3, Dir.Down);
        }
        public override IEnumerator<int> Talk(Npc n) => Story.Inn(Field.Now);
    }

    public class Shop : Room
    {
        protected override void Build()
        {
            bool reeds = Name == "shop2";
            bool qamar = Name == "shop3", marsa = Name == "shop4";
            Title = marsa ? Tr("Daoud's Ship Chandlery", "Efectos Navales Daoud", "Daoud, Articles de Marine") : qamar ? Tr("Nizar's Moonlit Goods", "Géneros de Luna de Nizar", "Nizar, Articles de Lune") : reeds ? Tr("Naila's Nets and Blades", "Redes y Filos de Naila", "Naila, Filets et Lames") : Tr("Yusuf's Wares", "La Tienda de Yusuf", "Chez Yusuf");
            Shell(marsa ? 19 : qamar ? 39 : reeds ? 32 : 36, marsa ? 8 : qamar ? 9 : reeds ? 18 : 16);
            Put(T.SHELF, 2, 2, 2, 2, 0, 1); Put(T.SHELF, 10, 2, 2, 2, 0, 1); Put(T.SHELF, 4, 2, 2, 2, 0, 1);
            Put(T.COUNTER, 6, 4, 3, 1, 0, 1);
            Rug(6, 5, 3, 3);
            Put(T.CRATE, 12, 8); Put(T.BARREL, 12, 7); Put(T.POT, 2, 8); Put(T.SACK, 3, 8);
            AddNpc("merch", marsa ? Sea.Fisher : qamar ? Qamar.Merchant : reeds ? Actor.NewRows + 3 : 5, 7, 3, Dir.Down);
        }
        public override IEnumerator<int> Talk(Npc n) => Story.Shop(Field.Now);
    }

    public class Guild : Room
    {
        protected override void Build()
        {
            bool qamar = Name == "guild2";
            Title = qamar ? Tr("The Other Guild of Three Roads", "El Otro Gremio de los Tres Caminos", "L'Autre Guilde des Trois Voies") : Tr("The Guild of Three Roads", "El Gremio de los Tres Caminos", "La Guilde des Trois Voies");
            Shell(qamar ? 9 : 29, qamar ? 18 : 28);
            Rug(5, 4, 5, 4);
            Put(T.SHELF, 2, 2, 2, 2, 0, 1); Put(T.SHELF, 11, 2, 2, 2, 0, 1);
            Put(T.CUSHION, 3, 6); Put(T.CUSHION, 11, 6); Put(T.PLANT, 2, 8); Put(T.PLANT, 12, 8);
            AddNpc("master", qamar ? Qamar.Layl : 6, 7, 4, Dir.Down);
        }
        public override IEnumerator<int> Talk(Npc n) => Story.Guild(Field.Now);
    }

    public class Dunes : Area
    {
        protected override void Build()
        {
            Title = Tr("The Whispering Dunes", "Las Dunas Susurrantes", "Les Dunes Murmurantes");
            Song = Music.dunes;
            Tint = Party.Is(Flag.LampLit) ? Color.White : 0xFFD8B8C0;
            Wild = Dark = true;
            Size(64, 48, '.');
            // the road from the town to the ruin
            Rect(',', 30, 0, 4, 12);
            Rect(',', 22, 12, 12, 3);
            Rect(',', 22, 15, 3, 10);
            Rect(',', 22, 25, 14, 3);
            Rect(',', 33, 28, 3, 12);
            Rect(',', 37, 42, 15, 2);            // from there, to the lampwrights' graveyard
            // plateaus shut the sides in and part the ways
            Rect('^', 0, 0, 27, 5);
            Rect('^', 37, 0, 27, 4);
            Rect('^', 28, 17, 18, 5);
            Rect('^', 0, 22, 14, 4);
            Rect('^', 40, 28, 14, 4);
            Rect('^', 10, 34, 18, 4);
            Rect('^', 0, 45, 64, 3);
            Rect(',', 49, 42, 3, 6);
            Rect('^', 58, 6, 6, 12);
            Rect('^', 58, 23, 6, 13);            // between them, behind cracked rocks, the way to the Red Canyon
            for (int i = 0; i < 3; i++) AddProp(PropKind.Rock, 59, 20 + i, 9 * Party.PerMap + i);
            // the oasis
            Blob('"', 11, 14, 9, 5);
            Blob('~', 11, 14, 4, 2);
            Rect('~', 0, 13, 9, 3);              // it flows out to the west: the Reed Sea
            Palm(5, 12); Palm(17, 12); Palm(10, 19); Palm(15, 18); Palm(10, 11);
            Flat(T.REEDS, 7, 12, 1, 1); Flat(T.REEDS, 15, 15, 1, 1); Flat(T.FLOWER, 13, 17, 1, 1); Flat(T.FLOWER, 8, 17, 1, 1);
            SaveLamp(18, 15, false);
            // the bandits' camp
            Put(T.TENT, 49, 11, 3, 2, 1, 1);
            Put(T.TENT, 53, 14, 3, 2, 1, 1);
            Put(T.CRATE, 47, 12); Put(T.BARREL, 48, 13); Put(T.SACK, 52, 16);
            AddLamp(50, 15, Party.Is(Flag.ZahirsEmber));
            // the ruin
            Put(T.RUIN, 33, 38, 3, 3, 2, 1);
            Open(34, 40);
            Put(T.COLUMN, 31, 39, 1, 2, 1, 1); Put(T.COLUMN, 37, 39, 1, 2, 1, 1); Put(T.COLUMN, 30, 35, 1, 2, 1, 1);
            Block(33, 39, 1, 2); Block(35, 39, 1, 2); Block(34, 39, 1, 1);
            // another ruin, shut by thorns: the buried palace
            Put(T.RUIN, 5, 29, 3, 3, 2, 1);
            Open(6, 31);
            Block(5, 30, 1, 2); Block(7, 30, 1, 2); Block(6, 30, 1, 1);
            AddProp(PropKind.Thorn, 5, 32, 9 * Party.PerMap + 5); AddProp(PropKind.Thorn, 6, 32, 9 * Party.PerMap + 4); AddProp(PropKind.Thorn, 7, 32, 9 * Party.PerMap + 6);
            Put(T.STATUE, 3, 31, 1, 2, 1, 1); Put(T.STATUE, 9, 31, 1, 2, 1, 1);
            Rect('-', 6, 15, 1, 2);              // a landing stage, and what it is for
            AddProp(PropKind.Post, 7, 16, 0).Text = Tr("WEST, along the water: the REED SEA. No bridge, no boat. Bring something that floats.", "OESTE, por el agua: el MAR DE JUNCOS. Ni puente ni barca. Traed algo que flote.",
                                                       "OUEST, le long de l'eau : la MER DE ROSEAUX. Ni pont, ni bateau. Apportez quelque chose qui flotte.");
            AddProp(PropKind.Post, 27, 22, 0).Text = Tr("NORTH: Nurabad. EAST: bandits, sorry. SOUTH: the old cistern, closed, and the graveyard, quiet. WEST: the oasis, and by water the Reed Sea.", "NORTE: Nurabad. ESTE: bandidos, lo sentimos. SUR: la vieja cisterna, cerrada, y el cementerio, tranquilo. OESTE: el oasis y, por agua, el Mar de Juncos.",
                                                        "NORD : Nurabad. EST : des bandits, pardon. SUD : la vieille citerne, fermée, et le cimetière, calme. OUEST : l'oasis et, par l'eau, la Mer de Roseaux.");
            AddProp(PropKind.Post, 38, 41, 0).Text = Tr("EAST: the Lampwrights' Rest. Please keep your voice down.", "ESTE: el Descanso de los Lampareros. Por favor, hablad bajito.",
                                                        "EST : le Repos des Lampistes. Parlez à voix basse, s'il vous plaît.");
            Lantern(48, 44, false); Lantern(52, 44, false);
            Put(T.ROCK2, 39, 8, 2, 2, 1, 1); Put(T.ROCK2, 17, 29, 2, 2, 1, 1); Put(T.ROCK2, 44, 37, 2, 2, 1, 1);
            Put(T.ROCK2, 26, 41, 2, 2, 1, 1);
            Flat(T.BONES, 41, 13, 2, 1); Flat(T.BONES, 26, 31, 2, 1); Flat(T.BONES, 8, 40, 2, 1);
            Scatter(T.ROCK, 47, 3, true);
            Scatter(T.BUSH, 83, 11, true);
            CactusField(61);

            AddFoe(FoeKind.Jelly, 28, 9, 0); AddFoe(FoeKind.Jelly, 36, 9, 0); AddFoe(FoeKind.Jelly, 19, 10, 0);
            AddFoe(FoeKind.Scorp, 38, 14, 0); AddFoe(FoeKind.Scorp, 16, 28, 0); AddFoe(FoeKind.Jackal, 30, 31, 0);
            AddFoe(FoeKind.Jelly, 13, 30, 0); AddFoe(FoeKind.Cobra, 5, 41, 0); AddFoe(FoeKind.Jackal, 47, 25, 0);
            AddFoe(FoeKind.Scorp, 52, 36, 0); AddFoe(FoeKind.Cobra, 46, 41, 0); AddFoe(FoeKind.Scorp, 4, 20, 0);
            // packs
            AddFoe(FoeKind.Jelly, 23, 19, 1); AddFoe(FoeKind.Jelly, 21, 20, 1); AddFoe(FoeKind.Scorp, 24, 21, 1);
            AddFoe(FoeKind.Jackal, 43, 9, 2); AddFoe(FoeKind.Jackal, 45, 11, 2);
            AddFoe(FoeKind.Scorp, 34, 33, 3); AddFoe(FoeKind.Cobra, 36, 34, 3); AddFoe(FoeKind.Scorp, 35, 36, 3);
            AddFoe(FoeKind.Cobra, 17, 41, 4); AddFoe(FoeKind.Cobra, 19, 42, 4); AddFoe(FoeKind.Jackal, 20, 40, 4);
            if (!Party.Is(Flag.BanditBeaten)) {
                AddFoe(FoeKind.Bandit, 51, 18, 5); AddFoe(FoeKind.Jackal, 49, 19, 5); AddFoe(FoeKind.Jackal, 53, 19, 5);
            }
            else if (Party.Is(Flag.SealStar)) AddNpc("zahir", Actor.NewRows + 3, 51, 14, Dir.Down).Look = 0;
            else SitZahir(51 * 32 + 16, 17 * 32 + 28);
            AddChest(1, 3, 18, (int)Item.Leaf, 2);
            AddChest(2, 55, 18, -1, 120);
            AddChest(3, 3, 43, (int)Item.Honey, 1);
            AddChest(4, 22, 43, (int)Item.Ash, 1);
            AddChest(5, 56, 42, -1, 80);

            AddWarp(30, 0, 4, 1, "town", 21, 33, Dir.Up);
            AddWarp(34, 40, 1, 1, "cistern", 22, 36, Dir.Up);
            AddWarp(63, 20, 1, 3, "canyon", 2, 21, Dir.Right);
            AddWarp(0, 13, 1, 3, "marsh", 61, 22, Dir.Left);
            AddWarp(6, 31, 1, 1, "palace", 17, 22, Dir.Up);
            AddWarp(49, 47, 3, 1, "graves", 18, 2, Dir.Down);
            Warp rest = Warps[Warps.Count - 1];
            rest.Locked = true;
            rest.Needs = Flag.LampFailed;
            rest.LockedText = Tr("A path between two dead lanterns: THE LAMPWRIGHTS' REST. A graveyard. You have nobody to visit there, and it's very dark.",
                "Un sendero entre dos faroles apagados: EL DESCANSO DE LOS LAMPAREROS. Un cementerio. No tienes a quién visitar, y está muy oscuro.",
                "Un sentier entre deux lanternes mortes : LE REPOS DES LAMPISTES. Un cimetière. Vous n'avez personne à y visiter, et il fait très noir.");
            Warp ruin = Warps[1];
            ruin.Locked = true;
            ruin.Needs = Flag.KeyTaken;
            ruin.LockedText = Tr("A locked bronze gate. Someone has scratched ZAHIR WAS HERE above the keyhole. His bandits camp in the east of the dunes.",
                "Una puerta de bronce cerrada. Sobre la cerradura alguien ha rayado: AQUÍ ESTUVO ZAHIR. Sus bandidos acampan al este de las dunas.",
                "Une grille de bronze verrouillée. Quelqu'un a gravé ZAHIR ÉTAIT ICI au-dessus de la serrure. Ses bandits campent à l'est des dunes.");
        }

        void CactusField(int every)
        {
            for (int y = 3; y < H - 4; y++)
                for (int x = 1; x < W - 1; x++) {
                    if (Hash(x + 5, y * 3) % every != 0 || Deco[y * W + x] >= 0 || Solid[y * W + x]) continue;
                    if (cells[y * W + x] != '.' || cells[(y - 1) * W + x] != '.' || cells[(y - 2) * W + x] != '.' || cells[(y - 3) * W + x] == '^') continue;
                    Put(T.CACTUS, x, y - 1, 1, 2, 1, 1);
                }
        }

        void SitZahir(float x, float y)
        {
            Npcs.Add(new Npc("zahir", Actor.NewRows + 3, x, y, Dir.Down) { Beaten = true });
        }

        public override IEnumerator<int> Talk(Npc n) => n.Beaten ? Quest.ZahirSulks() : Quest.ZahirsTent(Field.Now);
        public override IEnumerator<int> PackDone(int pack)
        {
            if (pack != 5) return null;
            SitZahir(Field.Now.ZahirX, Field.Now.ZahirY);
            return Story.BanditBeaten(Field.Now, this);
        }
    }

    public class Cistern : Area
    {
        const int GateX = 22, GateY = 11;

        public sealed class GatePicture : Actor
        {
            public int Tint;

            public GatePicture()
            {
                X = GateX * 32;
                Y = GateY * 32 + 62;  // the base of the posts, just above the threshold
            }

            public override void Draw(int camX, int camY)
            {
                Video.SelectTexture(TilesTex);
                Video.SelectRegion(Gfx.CisternGate);
                Video.SetMultiplyColor(Tint);
                Video.DrawRegionAt((int)X - camX, (int)Y - camY);
                Video.SetMultiplyColor(Color.White);
            }
        }

        public GatePicture RaisedGate { get; private set; }

        protected override void Build()
        {
            Title = Tr("The Sunken Cistern", "La Cisterna Hundida", "La Citerne Engloutie");
            Song = Music.cistern;
            Tint = 0xFFC8B0A8;
            Wild = Dark = true;
            Size(46, 42, '#');
            Rect('_', 18, 33, 9, 6);            // the way in
            Rect('_', 21, 26, 3, 8);
            Rect('_', 14, 14, 17, 12);          // the hall
            Rect('=', 16, 17, 4, 6);
            Rect('=', 25, 17, 4, 6);
            Rect('_', 10, 19, 5, 3);            // west
            Rect('_', 2, 15, 9, 10);
            Rect('_', 31, 19, 5, 3);            // east
            Rect('_', 35, 15, 9, 10);
            Rect('_', 5, 25, 3, 6);             // south-west
            Rect('_', 3, 31, 12, 7);
            Rect('=', 6, 33, 4, 3);
            Rect('_', 22, 9, 1, 6);             // north
            Rect('_', 17, 3, 11, 6);

            Put(T.STAIRS_U, 22, 38, 1, 1, 0, 0);
            AddWarp(22, 38, 1, 1, "dunes", 34, 41, Dir.Down);
            // the lampwrights' door, in the north wall
            bool through = Party.Is(Flag.SealsSet);
            Put(through ? T.SEALDO : T.SEALD, 21, 0, 3, 3, 0, 3);
            AddProp(PropKind.Door, 22, 2, 8 * Party.PerMap + 1);
            if (through) { Open(22, 2); Rect('_', 22, 2, 1, 1); }
            AddWarp(22, 2, 1, 1, "deep", 18, 40, Dir.Up);
            AddChest(Party.Drawn + 8 * Party.PerMap, 20, 5, Loot.Tool + (int)Flag.Ram, 1);
            foreach (int x in new[] { 20, 24 }) Torch(x, 32);
            foreach (int x in new[] { 16, 28, 20, 24 }) Torch(x, 13);
            Torch(4, 14); Torch(8, 14); Torch(37, 14); Torch(41, 14); Torch(5, 30); Torch(12, 30); Torch(18, 2); Torch(26, 2);
            for (int i = 0; i < 4; i++) { Put(T.PILLAR, 15 + i * 5, 15, 1, 2, 1, 1); }
            Put(T.RUBBLE, 17, 25); Put(T.RUBBLE, 43, 16); Put(T.RUBBLE, 3, 24); Put(T.RUBBLE, 26, 37);
            Flat(T.CRACK, 22, 21, 1, 1); Flat(T.CRACK, 38, 20, 1, 1); Flat(T.BONES, 11, 32, 2, 1); Flat(T.BONES, 39, 23, 2, 1);

            bool open = Party.Is(Flag.GateOpen);
            if (open) OpenGate();
            else Put(T.GATE, GateX, GateY, 1, 2, 0, 2);
            AddLamp(6, 17, open); AddLamp(39, 17, open); AddLamp(12, 35, open);

            if (!Party.Is(Flag.TikJoined)) {
                Npc tik = AddNpc("tik", 2, 6, 20, Dir.Down);
                tik.Pose = Actor.Down;
            }
            if (Party.Mode == Difficulty.Easy) SaveLamp(26, 6, false);
            else SaveLamp(25, 35, true);        // Normal: by the way in

            AddFoe(FoeKind.Batty, 22, 28, 0); AddFoe(FoeKind.Batty, 21, 31, 0); AddFoe(FoeKind.Batty, 22, 16, 0);
            AddFoe(FoeKind.Wisp, 12, 20, 0); AddFoe(FoeKind.Batty, 33, 20, 0); AddFoe(FoeKind.Skel, 6, 27, 0);
            AddFoe(FoeKind.Skel, 22, 23, 1); AddFoe(FoeKind.Batty, 20, 22, 1); AddFoe(FoeKind.Batty, 24, 22, 1);
            AddFoe(FoeKind.Skel, 39, 20, 2); AddFoe(FoeKind.Wisp, 37, 21, 2); AddFoe(FoeKind.Wisp, 41, 21, 2);
            AddFoe(FoeKind.Skel, 10, 37, 3); AddFoe(FoeKind.Skel, 12, 32, 3); AddFoe(FoeKind.Cobra, 13, 36, 3);
            AddChest(6, 42, 23, (int)Item.Honey, 2);
            AddChest(7, 4, 36, -1, 150);
            AddChest(8, 18, 4, (int)Item.Leaf, 2);
        }

        public void OpenGate()
        {
            Deco[GateY * W + GateX] = Deco[(GateY + 1) * W + GateX] = -1;
            RaisedGate = new GatePicture();
            Open(GateX, GateY);
            Open(GateX, GateY + 1);
        }

        public void OpenDoor()
        {
            Put(T.SEALDO, 21, 0, 3, 3, 0, 0);
            Open(22, 2);
            Lights.Add(new Light(22 * 32 + 16, 2 * 32, 2f, 0xFF204060));
        }

        // Tik wakes when his brazier burns, whoever is looking; and the gate does not open without him
        public override IEnumerator<int> LampLit(Lamp l)
        {
            if (l == Lamps[0] && !Party.Is(Flag.TikJoined))
                foreach (Npc n in Npcs) if (n.Id == "tik") return Story.TikWakes(Field.Now, this, n);
            return null;
        }
        public override IEnumerator<int> Arrive()
        {
            // a game saved when one could still go by without him
            if (!Party.Is(Flag.GateOpen) || Party.Is(Flag.TikJoined)) return null;
            foreach (Npc n in Npcs) if (n.Id == "tik") return Story.TikWakes(Field.Now, this, n);
            return null;
        }
        public override IEnumerator<int> Step(Field f) => f.Player.Y < 8 * 32 && f.Player.X > 17 * 32 && !Party.Is(Flag.SawDoor) ? Quest.DoorSeen(f) : null;

        public override IEnumerator<int> Talk(Npc n) => n.Id == "tik" ? Story.TikWakes(Field.Now, this, n) : null;
        public override IEnumerator<int> LampsDone() => Party.Is(Flag.GateOpen) ? null : Story.GateOpens(Field.Now, this);
    }

    public class Deep : Area
    {
        protected override void Build()
        {
            Title = Tr("Throne of Smoke", "El Trono de Humo", "Le Trône de Fumée");
            Song = Music.cistern;
            Tint = 0xFFC898A0;
            Wild = Dark = true;
            Size(38, 46, '#');
            Rect('_', 14, 37, 9, 6);
            Rect('_', 17, 31, 3, 7);
            Rect('_', 6, 19, 26, 12);
            Rect('=', 6, 19, 4, 12);
            Rect('=', 28, 19, 4, 12);
            Rect('=', 13, 23, 3, 4);
            Rect('=', 22, 23, 3, 4);
            Rect('_', 17, 13, 3, 7);
            Rect('_', 14, 14, 9, 3);
            Rect('_', 7, 3, 24, 10);
            Put(T.STAIRS_U, 18, 42, 1, 1, 0, 0);
            AddWarp(18, 42, 1, 1, "cistern", 22, 4, Dir.Down);
            Torch(15, 36); Torch(21, 36); Torch(12, 18); Torch(25, 18); Torch(15, 18); Torch(22, 18);
            foreach (int x in new[] { 9, 13, 24, 28 }) Torch(x, 2);
            for (int i = 0; i < 2; i++) {
                Put(T.PILLAR, 11 + i * 15, 20, 1, 2, 1, 1);
                Put(T.PILLAR, 11 + i * 15, 27, 1, 2, 1, 1);
                Put(T.PILLAR, 9 + i * 19, 5, 1, 2, 1, 1);
                Put(T.PILLAR, 9 + i * 19, 9, 1, 2, 1, 1);
            }
            Put(T.SARC, 11, 24, 2, 1, 0, 1); Put(T.SARC, 25, 24, 2, 1, 0, 1);
            Flat(T.RUNE, 17, 6, 3, 3);
            Flat(T.CRACK, 18, 28, 1, 1); Flat(T.CRACK, 19, 10, 1, 1); Put(T.RUBBLE, 22, 41); Put(T.RUBBLE, 8, 11);
            SaveLamp(21, 15, false);

            AddFoe(FoeKind.Imp, 16, 39, 0); AddFoe(FoeKind.Imp, 18, 33, 0);
            AddFoe(FoeKind.SandMummy, 13, 29, 1); AddFoe(FoeKind.Imp, 11, 30, 1); AddFoe(FoeKind.Imp, 15, 30, 1);
            AddFoe(FoeKind.RedGolem, 24, 21, 2); AddFoe(FoeKind.Imp, 22, 20, 2); AddFoe(FoeKind.Imp, 26, 22, 2);
            if (!Party.Is(Flag.ShadeBeaten)) AddFoe(FoeKind.Shade, 18, 5, 9);
            // the small lamp that Noor lit, and who sleeps beside it (Sea.cs)
            if (Party.Is(Flag.ShadeBeaten) && !Party.Is(Flag.ShadeLamp)) {
                Flat(T.SMALLLAMP, 19, 5, 1, 1);
                Lights.Add(new Light(19 * 32 + 16, 5 * 32 + 16, 3f, 0xFF306898));
                if (Party.Is(Flag.LampFailed)) AddNpc("shade", Actor.ShadeRow, 18, 5, Dir.Down);
            }
            AddChest(9, 12, 26, (int)Item.Ash, 2);
            AddChest(10, 25, 26, (int)Item.Honey, 2);
        }

        /// The Shade took his lamp with him.
        public void LampGone() { Deco[5 * W + 19] = -1; Lights.RemoveAt(Lights.Count - 1); }
        public override IEnumerator<int> Talk(Npc n) => n.Id != "shade" ? null : Party.Is(Flag.WickHome) ? Sea.Awake(Field.Now, n) : Sea.Asleep();
        public override IEnumerator<int> BossSpeaks(Foe boss) => Story.ShadeSpeaks(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Story.ShadeFalls(Field.Now) : null;
    }
}
