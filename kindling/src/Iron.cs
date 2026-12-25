// Iron.cs -- the places of chapter three where the axe comes from: the Ironroot Hills and the three floors of the mine. They are laid out
// as in QASIRA, which comes back nine hundred years later: here the torches burn, the pump runs, and people sing.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// Up to the mine's door, with Bashir's forge beside it.
    public class Hills : Area
    {
        public const int DoorX = 45, DoorY = 8, FireX = 37, FireY = 9;
        void Carve(int x, int y, int w, int h) { Rect('.', x, y - 2, w, h + 2); }
        int Id(int n) => Number * Party.PerMap + n;

        protected override void Build()
        {
            Title = Tr("The Ironroot Hills", "Las Colinas de Raíz de Hierro", "Les Collines de Racine-de-Fer");
            Song = Music.ironroot;
            Tint = Party.Is(Flag.MineShut) ? 0xFFC8D0F4 : Color.White;
            Wild = Dark = true;
            Number = 12;
            Size(56, 36, '^');
            Carve(9, 28, 9, 7);                 // where the road from the west comes in
            Carve(9, 22, 4, 9);
            Carve(9, 20, 19, 3);
            Carve(24, 20, 4, 10);
            Carve(24, 27, 20, 3);
            Carve(40, 16, 4, 13);
            Carve(30, 16, 14, 3);
            Carve(30, 8, 7, 10);
            Carve(30, 8, 20, 4);
            Carve(35, 8, 16, 6);                // the yard before the door
            Carve(2, 23, 5, 4); Carve(7, 24, 3, 2);
            Carve(47, 21, 7, 5); Carve(44, 22, 4, 2);
            for (int i = 0; i < 2; i++) AddProp(PropKind.Rock, 45, 22 + i, Id(i));

            bool shut = Party.Is(Flag.MineShut);
            Put(shut ? T.SEALD : T.SEALDO, DoorX - 1, DoorY - 2, 3, 3, 0, 3);
            if (!shut) Open(DoorX, DoorY);
            AddProp(PropKind.Note, DoorX, DoorY + (shut ? 0 : 1), 1);
            if (shut) Props[Props.Count - 1].Text = Tr("Shut, and sealed, and very neat. If you put your ear to it, there is a sound like a clock.", "Cerrada, sellada y muy pulcra. Si acercas el oído, se oye algo como un reloj.", "Fermée, scellée, et très soignée. L'oreille contre la porte, on entend comme une horloge.");
            Put(T.PILLAR, 42, 8, 1, 2, 1, 1); Put(T.PILLAR, 48, 8, 1, 2, 1, 1);
            // the forge
            Put(T.BRAZ_L, FireX, FireY); Lights.Add(new Light(FireX * 32 + 16, FireY * 32 + 10, 2.4f, 0xFF184880));
            Put(T.ANVIL, FireX + 1, FireY + 1);
            Put(T.STOVE, 35, 7, 1, 2, 0, 1); Put(T.BARREL, 35, 11); Put(T.SACK, 35, 12); Put(T.CRATE, 50, 10); Put(T.BARREL, 50, 11);
            AddNpc("bashir", 7, 40, 10, Dir.Down);
            Lantern(43, 12, true); Lantern(33, 14, true); Lantern(12, 21, true); Lantern(41, 26, true);
            AddProp(PropKind.Post, 13, 29, 0).Text = shut ? Tr("UP: the Ironroot Mine. Closed until further notice. (The paint is still wet.)", "ARRIBA: la Mina de Raíz de Hierro. Cerrada hasta nuevo aviso. (La pintura aún está fresca.)", "EN HAUT : la Mine de Racine-de-Fer. Fermée jusqu'à nouvel ordre. (La peinture n'est pas sèche.)") :
                Tr("UP: the Ironroot Mine. Open. If you can hear singing, it's all right.", "ARRIBA: la Mina de Raíz de Hierro. Abierta. Si se oye cantar, todo va bien.", "EN HAUT : la Mine de Racine-de-Fer. Ouverte. Si vous entendez chanter, tout va bien.");
            AddProp(PropKind.Post, 33, 16, 0).Text = Tr("Nearly there. If you brought a cart, we're sorry.", "Ya casi estáis. Si habéis traído un carro, lo sentimos.", "Vous y êtes presque. Si vous avez amené un chariot, nous sommes désolés.");
            Put(T.CARTW, 14, 31, 2, 2, 1, 1);
            AddNpc("omar", Actor.Omar, 13, 32, Dir.Left);
            Put(T.CARTW, 26, 27, 2, 2, 1, 1); Put(T.ROCK2, 41, 16, 2, 2, 1, 1);
            Flat(T.BONES, 18, 21, 2, 1);
            SaveLamp(11, 28, true);
            Scatter(T.ROCK, 43, 9, true);
            Scatter(T.BUSH, 71, 5, true);
            AddFoe(FoeKind.Vulture, 10, 23, 0); AddFoe(FoeKind.GloomBat, 26, 24, 0); AddFoe(FoeKind.OreSpider, 35, 28, 0);
            AddFoe(FoeKind.Vulture, 20, 20, 1); AddFoe(FoeKind.Vulture, 21, 21, 1); AddFoe(FoeKind.GloomBat, 22, 20, 1);
            AddFoe(FoeKind.OreSpider, 41, 21, 2); AddFoe(FoeKind.OreSpider, 42, 23, 2);
            AddChest(Party.Drawn + Id(3), 3, 25, (int)Item.Honey, 1);
            AddChest(Party.Drawn + Id(4), 52, 23, Loot.Date, 1);
            AddWarp(DoorX, DoorY, 1, 1, "mine", 17, 18, Dir.Up);
            Warps[0].Locked = shut;
            Warps[0].Needs = Flag.Never;
        }

        /// The seal goes on.
        public void Shut()
        {
            Put(T.SEALD, DoorX - 1, DoorY - 2, 3, 3, 0, 3);
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenHills) ? null : Story3.HillsSeen(Field.Now);
        public override IEnumerator<int> Talk(Npc n) => n.Id == "omar" ? Story3.Cart(Field.Now) : n.Id == "bashir" ? Story3.Smith(Field.Now, this, n) : null;
        public override IEnumerator<int> Look(Prop p) => p.Id == 1 && p.Kind == PropKind.Note && Party.Is(Flag.Axe) && !Party.Is(Flag.MineShut) ? Story3.ShutMine(Field.Now, this) : null;
        // with the axe in hand, nobody goes in again: the door is there to be shut
        public override IEnumerator<int> Step(Field f) => Party.Is(Flag.Axe) && !Party.Is(Flag.MineShut) && (int)f.Player.X / 32 == DoorX && (int)(f.Player.Y - 4) / 32 == DoorY + 1 ? Story3.ShutMine(f, this) : null;
    }

    public abstract class MineFloor : Area
    {
        protected override bool StartSave => true;
        protected void Look(int number)
        {
            Song = Music.gallery;
            Tint = 0xFFD8D0D8;
            Wild = Dark = true;
            Number = number;
            Dungeon = 2;
        }
    }

    /// The first floor: a gate that wants two weights, and has a stone and Hamid.
    public class Mine : MineFloor
    {
        public const int HamidX = 30, HamidY = 10;

        protected override void Build()
        {
            Title = Tr("The Ironroot Mine", "La Mina de Raíz de Hierro", "La Mine de Racine-de-Fer");
            Look(13);
            GateWhen = "o";
            Goods = new[] { Loot.Date, 1, (int)Item.Honey, 2, Loot.Key, 1 };
            Packs = new[] { FoeKind.OreSpider, FoeKind.Cinder, FoeKind.GloomBat, FoeKind.GloomBat, FoeKind.OreSpider };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "############t####t####t############",
                "###########_____________###########",
                "###########_I___C>____I_###########",
                "###########_1___________###########",
                "###########__1__________###########",
                "#################L#################",
                "######t##########l##########t######",
                "####_______####_____####_________##",
                "####__C____##t#_____#t##___o_____##",
                "####_____________________________##",
                "####_2__2__####_____####___B_____##",
                "####____2__####_____####_________##",
                "####_______####__*__####___G#######",
                "###############_____#######g#t#####",
                "###############__S__####_______####",
                "###############_____####___C___####",
                "###############_____####_______####",
                "###############__<__###############",
                "###################################",
            });
            Put(T.CARTW, 18, 13, 2, 2, 1, 1); Put(T.CRATE, 4, 9); Put(T.BARREL, 30, 16);
            AddNpc("miner", 20, 16, 15, Dir.Right);
            Deco[HamidY * W + HamidX] = T.PLATED;
            if (Party.Is(Flag.HamidFree)) Rock();
            else AddNpc("hamid", 23, HamidX, HamidY, Dir.Left);
        }
        /// A perfectly good rock, on the plate where Hamid was.
        public void Rock() { Put(T.BLOCK, HamidX, HamidY); }
        public IEnumerator<int> OpenPlates() => base.PlatesDone();
        public override IEnumerator<int> PlatesDone() => Party.Is(Flag.HamidFree) ? base.PlatesDone() : Story3.HamidFree(Field.Now, this);
        protected override string[] Tablets() => new string[] { null };
        public override IEnumerator<int> Look(Prop p) => p.Kind == PropKind.Tablet ? Tablet() : null;
        static IEnumerator<int> Tablet()
        {
            yield return Dialog.Tell(Tr("\"Iron sleeps under weight. The door to the ore room listens for a heavy step.\"", "\"El hierro duerme bajo peso. La puerta del cuarto del mineral escucha un paso pesado.\"", "« Le fer dort sous le poids. La porte de la salle du minerai guette un pas lourd. »"));
            if (!Party.Is(Flag.HamidFree) || Party.Is(Flag.Scratched)) {
                if (Party.Is(Flag.Scratched)) yield return Dialog.Tell(Tr("Under it, scratched: \"So does the gate. Use a rock, not Hamid.\"", "Debajo, rayado: \"La reja también. Usad una piedra, no a Hamid.\"", "Dessous, griffonné : « La grille aussi. Prenez un rocher, pas Hamid. »"));
                yield break;
            }
            Party.Set(Flag.Scratched);
            Synth.Sfx(Music.ticks);
            yield return Dialog.Tell(Tr("Yunus gets out a nail, and adds a line of his own: \"So does the gate. Use a rock, not Hamid.\"", "Yunus saca un clavo y añade una línea: \"La reja también. Usad una piedra, no a Hamid.\"", "Yunus sort un clou, et ajoute une ligne à lui : « La grille aussi. Prenez un rocher, pas Hamid. »"));
        }
        public override IEnumerator<int> Talk(Npc n) => n.Id == "hamid" ? Story3.HamidTalks() : Story3.Miner(n);
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "galleries", 21, 29, Dir.Up);
            else AddWarp(x, y, 1, 1, "hills", 45, 11, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenMine) ? null : Story3.MineSeen(Field.Now);
    }

    /// The second floor: the pump has stopped, and the hall is a lake until both its boilers burn.
    public class Galleries : MineFloor
    {
        protected override void Build()
        {
            Title = Tr("The Long Galleries", "Las Galerías Largas", "Les Longues Galeries");
            Look(14);
            GateWhen = "o";
            Goods = new[] { Loot.Key, 1, (int)Item.Soup, 1, (int)Item.Flask, 2, (int)Item.Ash, 1, (int)Item.Honey, 1, Loot.Key, 1 };
            Loners = new[] { FoeKind.GloomBat, FoeKind.OreSpider };
            Packs = new[] { FoeKind.OreSpider, FoeKind.GloomBat, FoeKind.OreSpider, FoeKind.CoalGolem, FoeKind.GloomBat, FoeKind.Cinder, FoeKind.OreSpider, FoeKind.Cinder, FoeKind.Cinder, FoeKind.GloomBat, FoeKind.OreSpider };
            Letters('_', new[] {
                "############################################",
                "############################################",
                "######t###t#######t#####t#########t####t####",
                "####________###_____________####_________###",
                "####________###__I_C_____I__####__C___C__###",
                "####_I____I_#t#_______3_____####_________###",
                "####________________3_______####_________###",
                "####___________________3____####_________###",
                "####________###__I_______I__####_________###",
                "#######L#######_____________########G#######",
                "#####t#l##t##########L###########t##g###t###",
                "###_________#####t###l###t######__________##",
                "###_C_______###_________f___####__________##",
                "###___2_____###_____________####__o____o__##",
                "###_2___2___###=============####__________##",
                "###_________###=============####____4_____##",
                "###_________###=============####__________##",
                "###_________###=============#t##__B____B__##",
                "###______>__###_______________R______4____##",
                "###_________###_______________R___________##",
                "###############_____________####_u________##",
                "####################___#####################",
                "#####t###t##########___#####################",
                "###_________#####t##___##t########t####t####",
                "###_________###_____________####__________##",
                "###__Cb_____#t#_____________####____b__1__##",
                "###_________R_____*_________#t##____1_____##",
                "###_________R_____________________________##",
                "###_____f___###_______________________1___##",
                "###_________###_____________####________C_##",
                "###############______<______####__________##",
                "############################################",
                "############################################",
            });
            Put(T.CARTW, 25, 24, 2, 2, 1, 1); Put(T.BARREL, 15, 30); Put(T.CRATE, 15, 29); Put(T.BARREL, 41, 24); Put(T.CRATE, 11, 3);
            if (Party.Is(Flag.Pumped)) {
                Rect('_', 15, 14, 13, 4);
                foreach (Lamp l in Lamps) LightLamp(l);
            }
            AddNpc("pump", 20, 23, 28, Dir.Left);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"THE PUMP. Two boilers: one west, behind the fall of rock, one east. If you are reading this under water, light them.\" Below: \"East for the key.\"",
               "\"LA BOMBA. Dos calderas: una al oeste, tras el derrumbe, y otra al este. Si lees esto bajo el agua, enciéndelas.\" Debajo: \"La llave, al este.\"",
               "« LA POMPE. Deux chaudières : l'une à l'ouest, derrière l'éboulis, l'autre à l'est. Si vous lisez ceci sous l'eau, allumez-les. » Dessous : « La clé est à l'est. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "vein", 17, 22, Dir.Up);
            else AddWarp(x, y, 1, 1, "mine", 17, 5, Dir.Down);
        }
        public override IEnumerator<int> LampsDone() => Party.Is(Flag.Pumped) ? null : Story3.PumpStarts(Field.Now);
        public override IEnumerator<int> Talk(Npc n) => Story3.Miner(n);
        public override IEnumerator<int> Arrive() => Party.Is(Flag.Pumped) && !Party.Is(Flag.SeenDry) ? Story3.Dry(Field.Now) : null;
    }

    /// The deep end: three fires in their order, a key, and the warden of the night shift.
    public class Vein : MineFloor
    {
        bool woke;

        protected override void Build()
        {
            Title = Tr("The Iron Vein", "La Veta de Hierro", "Le Filon de Fer");
            Look(15);
            GateWhen = "b";
            LampOrder = new[] { 1, 3, 2 };
            Goods = new[] { Loot.Key, 1, (int)Item.Ash, 1 };
            Packs = new[] { FoeKind.CoalGolem, FoeKind.GloomBat, FoeKind.OreSpider, FoeKind.Cinder, FoeKind.OreSpider, FoeKind.Cinder };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "###########t#####t#####t###########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "#################G#################",
                "#############t###g###t#############",
                "###########_____________###########",
                "###########_b____b____b_###########",
                "###########_____________###########",
                "###########___*_____S___###########",
                "###########_____________###########",
                "#################L#################",
                "#####t###t#######l#########t#######",
                "####________###_2_2_###_________###",
                "####__1_____#t#_____#t#____C____###",
                "####____________________________###",
                "####__1__C__###_____###___3_3___###",
                "####________###_____###_________###",
                "###############__<__###############",
                "###################################",
            });
            Put(T.PILLAR, 11, 3, 1, 2, 1, 1); Put(T.PILLAR, 23, 3, 1, 2, 1, 1);
            Put(T.PILLAR, 11, 7, 1, 2, 1, 1); Put(T.PILLAR, 23, 7, 1, 2, 1, 1);
            Lights.Add(new Light(17 * 32 + 16, 3 * 32, 2.8f, 0xFF503828));       // the vein, blue in the wall
            if (!Party.Is(Flag.WardenDown)) AddFoe(FoeKind.Warden, 17, 6, 9);
            else Npcs.Add(new Npc("warden", 0, 17 * 32 + 16, 6 * 32 + 28, Dir.Down) { Statue = Gfx.Big2, Tint = 0xFF9898B0 });
        }
        public Npc Kneel()
        {
            foreach (Npc n in Npcs) if (n.Id == "warden") return n;
            var w = new Npc("warden", 0, 17 * 32 + 16, 6 * 32 + 28, Dir.Down) { Statue = Gfx.Beaten, Tint = 0xFF9898B0 };
            Npcs.Add(w);
            return w;
        }
        protected override string[] Tablets() => new[] {
            Tr("\"A smith lights the kiln with the left hand, then the right, and only then the heart.\"", "\"El herrero enciende el horno con la mano izquierda, luego la derecha, y solo después el corazón.\"",
               "« Un forgeron allume son four de la main gauche, puis de la droite, et le coeur seulement après. »") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "galleries", 7, 18, Dir.Left); }
        public override IEnumerator<int> Step(Field f)
        {
            if (woke || Party.Is(Flag.WardenDown)) return null;
            foreach (Foe e in Foes)
                if (e.Kind == FoeKind.Warden && !e.Dead && (int)(f.Player.Y - 4) / 32 <= 7 && e.Distance(f.Player) < 170) { woke = true; return Story3.WardenWakes(f, e); }
            return null;
        }
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Story3.WardenFalls(Field.Now, this) : base.PackDone(pack);
        public override IEnumerator<int> Talk(Npc n) => Minds();
        static IEnumerator<int> Minds() { yield return Dialog.Tell(Tr("The warden is standing where it was told to stand. It has begun on tonight.", "El guardián está de pie donde le dijeron. Ya ha empezado con la noche de hoy.", "Le gardien se tient là où on lui a dit. Il a déjà commencé la nuit.")); }
    }
}
