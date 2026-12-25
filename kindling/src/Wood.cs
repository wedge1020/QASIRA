// Wood.cs -- the Whisperwood, which tells the truth until somebody has shown it how not to; and the clearing where forty trees stood.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// Five by four glades. At the forks it says where the ways go. After the cutting, one way has closed, another has opened, and
    /// whatever it says is not so.
    public class Wood : Area
    {
        protected override bool StartSave => true;
        bool cut;

        protected override void Build()
        {
            cut = Party.Is(Flag.FortyCut);
            Title = Tr("The Whisperwood", "El Bosque Susurrante", "Le Bois aux Murmures");
            Song = cut ? Music.stumps : Music.whisper;
            Tint = cut ? 0xFFB0A098 : 0xFFE4F0E8;
            Wild = Dark = true;
            Number = 16;
            Goods = new[] { (int)Item.Leaf, 2, (int)Item.Honey, 2, -1, 300, Loot.Date, 1, (int)Item.Ash, 1 };
            Loners = new[] { FoeKind.Glow, FoeKind.Toad, FoeKind.Glow };
            Packs = new[] { FoeKind.Toad, FoeKind.Glow, FoeKind.Glow, FoeKind.DuskWolf, FoeKind.Glow, FoeKind.DuskWolf, FoeKind.DuskWolf, FoeKind.MossGolem, FoeKind.DuskWolf, FoeKind.Glow, FoeKind.Glow, FoeKind.DuskWolf, FoeKind.MossGolem, FoeKind.Toad, FoeKind.Toad };
            string[] rows = {
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTT\"\"\"\"TTTT\"\"\"\"\"aTTT\"\"\"\"\"\"TTTT\"\"\"\"\"TTT\"\"\"\"\"TTTT",
                "TT\"C\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"C\"TTT",
                "TT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT",
                "TTT\"\"\"\"TTTT\"\"\"\"\"\"TTT\"\"\"\"fTTTTe\"\"\"\"\"TTTT\"\"\"\"TTTT",
                "TTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTT",
                "TTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTT",
                "TTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTT",
                "TTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTT",
                "TTT\"\"\"\"TTTTa\"\"\"\"\"TTT\"\"\"\"\"\"TTT\"\"\"\"\"TTTT\"\"\"\"\"aTTT",
                "TT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"C\"\"\"\"TTT\"1\"\"1\"\"\"\"\"\"\"\"\"\"TTT",
                "TT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"\"\"TTT\"\"\"1\"\"\"\"\"\"f\"\"\"\"TTT",
                "TT\"\"\"\"\"\"TTT\"\"\"\"f\"TTT\"\"\"\"\"\"TTT\"\"\"\"\"aTTTT\"\"\"\"TTTT",
                "TTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTT",
                "TTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTT",
                "TTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTT",
                "TTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTTTT\"\"TTTTT",
                "TT\"\"\"\"\"TTTTe\"\"\"\"TTTT\"\"\"6\"TTTTT\"\"\"\"TTTTT\"\"\"\"\"TTT",
                "TT\"3\"\"3\"TTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"2\"\"\"\"TTT\"4\"\"\"\"TTT",
                "TT\"\"\"\"\"\"TTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"2\"TTT\"\"\"\"4\"TTT",
                "TT\"\"3\"\"TTTT\"\"\"\"\"\"TTT\"\"6\"\"eTTT\"\"\"\"\"TTTTT\"\"\"\"\"TTT",
                "TTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTTiiTTTTT",
                "TTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTT\"\"\"\"TTTT\"\"\"\"\"TTTTT\"\"\"\"TTTTT\"\"\"\"\"TTTS\"\"\"\"aTTT",
                "TT\"C\"\"\"\"TTT\"5\"5\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"C\"\"\"\"jj\"\"\"\"\"\"\"TTT",
                "TT\"\"\"\"\"\"TTT\"5\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"jj\"\"\"\"\"\"\"TTT",
                "TTT\"\"\"\"\"TTT\"\"\"\"\"TTTTa\"\"\"\"TTTTT\"\"\"\"\"TTT\"\"\"\"\"\"TTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\"\"TTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\"\"TTTTT",
            };
            Letters('"', rows);
            // 'i' is open before the cutting and full of brambles after it; 'j' the other way round
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++) {
                    if (rows[y][x] == 'j' && !cut) cells[y * W + x] = 'T';
                    if (rows[y][x] == 'i' && cut) AddProp(PropKind.Fence, x, y, Number * Party.PerMap + 30).Text = Tr("Brambles, as thick as a wall. They weren't here this morning.", "Zarzas, espesas como un muro. Esta mañana no estaban.", "Des ronces, épaisses comme un mur. Elles n'étaient pas là ce matin.");
                }
            // what lies in wait on the way back was not there on the way in
            Foes.RemoveAll(e => cut ? e.Pack == 4 || e.Pack == 1 : e.Pack == 5 || e.Pack == 6);
            Put(T.CARTW, 11, 3, 2, 2, 1, 1);
            AddNpc("omar", Actor.Omar, 13, 4, Dir.Down);
            if (cut) AddProp(PropKind.Post, 15, 3, 0).Text = Tr("\"THE WHISPERWOOD. It talks at every fork, and it never tells the truth. (Signed) the lampwrights.\" The paint is still wet.", "\"EL BOSQUE SUSURRANTE. Habla en cada cruce, y nunca dice la verdad. (Firmado) los lampareros.\" La pintura aún está fresca.",
                                                               "« LE BOIS AUX MURMURES. Il parle à chaque fourche, et ne dit jamais la vérité. (Signé) les lampistes. » La peinture n'est pas sèche.");
            AddWarp(40, 35, 2, 1, "heart", 17, 27, Dir.Up);
            Warps[0].Locked = cut;
            Warps[0].Needs = Flag.Never;
            Warps[0].LockedText = Tr("There is nothing more to fetch there.", "Allí ya no queda nada que recoger.", "Il n'y a plus rien à y chercher.");
            Lights.Add(new Light(41 * 32, 35 * 32, 1.8f, 0xFF306030));
        }

        // where it speaks (the middle of a glade), and what it says: the truth, and afterwards
        static readonly int[] at = { 14, 5, 32, 5, 32, 13, 41, 13, 41, 21, 14, 13, 14, 21, 23, 21 };
        static readonly string[,] truth = {
            { "...east. the heart is east...", "...south now. there is honey in the east...", "...east. in the south, something bites...", "...south, south...", "...nearly there. mind the roots...", "...a long way round, but pretty...", "...east. watch the wolves...", "...a chest, north. nobody wants it..." },
            { "...al este. el corazón está al este...", "...ahora al sur. al este hay miel...", "...al este. al sur hay algo que muerde...", "...al sur, al sur...", "...ya casi estáis. cuidado con las raíces...", "...da mucha vuelta, pero es bonito...", "...al este. ojo con los lobos...", "...un cofre, al norte. nadie lo quiere..." },
            { "...à l'est. le coeur est à l'est...", "...au sud maintenant. à l'est, il y a du miel...", "...à l'est. au sud, quelque chose mord...", "...au sud, au sud...", "...presque arrivés. attention aux racines...", "...un long détour, mais joli...", "...à l'est. gare aux loups...", "...un coffre, au nord. personne n'en veut..." },
        };
        static readonly int[] after = { 32, 29, 23, 29, 23, 21, 14, 21, 14, 13 };
        static readonly string[,] lies = {
            { "...stop. there is no way west...", "...west. the way out is west...", "...north. it is quicker...", "...go back, go back...", "...not north. there is nothing north..." },
            { "...alto. al oeste no hay paso...", "...al oeste. se sale por el oeste...", "...al norte. se acorta...", "...volved atrás, volved atrás...", "...al norte no. al norte no hay nada..." },
            { "...halte. rien ne passe à l'ouest...", "...à l'ouest. on sort par l'ouest...", "...au nord. c'est plus court...", "...demi-tour, demi-tour...", "...pas au nord. il n'y a rien au nord..." },
        };
        int last = -1, quiet = 200;

        public override IEnumerator<int> Step(Field f)
        {
            if (quiet > 0) quiet--;
            if (Game.Frame % 8 != 0) return null;
            int[] where = cut ? after : at;
            int x = (int)f.Player.X / 32, y = (int)f.Player.Y / 32;
            for (int i = 0; i < where.Length / 2; i++) {
                if (Math.Abs(x - where[i * 2]) > 2 || Math.Abs(y - where[i * 2 + 1]) > 2 || (i == last && quiet > 0) || (last < 0 && quiet > 0)) continue;
                last = i; quiet = 500;
                f.Float(cut ? lies[Now, i] : truth[Now, i], where[i * 2] * 32, where[i * 2 + 1] * 32 - 60, Gfx.GreenInk).Slow = 4;
                Synth.Sfx(Music.text);
                break;
            }
            return null;
        }

        public override IEnumerator<int> Arrive() => !Party.Is(Flag.SeenWood) ? Story3.WoodSeen(Field.Now) : cut && !Party.Is(Flag.HeardLie) ? Story3.FirstLie(Field.Now) : null;
        public override IEnumerator<int> Talk(Npc n) => Story3.Cart(Field.Now);
    }

    /// The clearing: the oldest tree, and forty red ones round it. How many are down is not kept in the save: nobody leaves before it is done.
    public class Heart : Area
    {
        public const int StoneX = 14, StoneY = 7;
        public int Count;
        // in the order that Omar's men take them; the last one stands beside the old tree
        static readonly int[] trees = { 5, 14, 5, 10, 27, 16, 5, 12, 27, 12, 23, 20, 9, 18, 23, 6, 25, 8, 7, 8, 13, 4, 9, 6, 25, 16, 11, 20, 7, 16, 23, 18, 25, 18, 7, 10, 27, 10, 21, 20, 27, 14, 13, 20, 7, 14, 7, 12, 11, 6, 9, 8, 25, 12, 25, 14, 11, 18, 13, 6, 9, 16, 23, 16, 23, 8, 9, 14, 21, 18, 25, 10, 11, 8, 11, 16, 23, 14, 21, 6 };
        readonly List<Prop> red = new List<Prop>();

        protected override void Build()
        {
            bool cut = Party.Is(Flag.FortyCut);
            Title = Tr("The Heart of the Wood", "El Corazón del Bosque", "Le Coeur du Bois");
            Song = cut ? Music.stumps : Music.whisper;
            Tint = cut ? 0xFFB0A098 : 0xFFE8F4EC;
            Wild = Dark = true;
            Number = 17;
            Letters('"', new[] {
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTT\"\"\"\"\"\"\"\"\"\"TTTTTTTTTTTT",
                "TTTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTTT",
                "TTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTT",
                "TTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTT",
                "TTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTT",
                "TTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTT",
                "TTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT",
                "TTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTT",
                "TTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTT",
                "TTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTT",
                "TTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTT",
                "TTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTT",
                "TTTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTTT",
                "TTTTTTTTTTTT\"\"\"\"\"\"\"\"\"\"TTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
            });
            // (these are not kept: AddProp's Tree would be, by its number)
            for (int i = 0; i < trees.Length / 2; i++) {
                int x = trees[i * 2], y = trees[i * 2 + 1];
                Put(T.HEARTW, x, y);
                var p = new Prop { Kind = PropKind.Tree, X = x, Y = y, Id = Number * Party.PerMap };
                Props.Add(p);
                red.Add(p);
            }
            AddProp(PropKind.Tablet, StoneX, StoneY, 0);
            Put(T.MANGRO, 16, 3, 3, 3, 2, 1);
            Npcs.Add(new Npc("root", 0, 17 * 32 + 16, 5 * 32 + 28, Dir.Down) { Hidden = true });      // the tree itself is one of the tiles
            Lights.Add(new Light(17 * 32 + 16, 5 * 32, 4f, 0xFF204030));
            Lights.Add(new Light(17 * 32, 28 * 32, 1.6f, 0xFF306030));
            if (cut) while (Count < 40) Fell(Next());
            else {
                Put(T.CARTW, 13, 18, 2, 2, 1, 1); Put(T.CARTW, 19, 18, 2, 2, 1, 1);
                AddNpc("omar", Actor.Omar, 20, 16, Dir.Up);
                AddNpc("lad", 20, 9, 12, Dir.Left); AddNpc("lad", 23, 24, 12, Dir.Right); AddNpc("lad", 20, 22, 7, Dir.Up);
                if (Party.Is(Flag.WoodStirs)) { while (Count < 31) Fell(Next()); Stir(); }
            }
            AddWarp(15, 28, 4, 1, "wood", 41, 29, Dir.Up);
            Warps[0].Locked = !cut;
            Warps[0].Needs = Flag.FortyCut;
            Warps[0].LockedText = Tr("OMAR: Where are you off to? We can't go home with the cart half empty!", "OMAR: ¿Adónde vais? ¡No vamos a volver con el carro medio vacío!", "OMAR : Où allez-vous ? On ne va pas rentrer avec la charrette à moitié vide !");
        }

        public Prop Next()
        {
            foreach (Prop p in red) if (!p.Gone) return p;
            throw new InvalidOperationException("no tree is left");
        }

        public void Fell(Prop p)
        {
            p.Gone = true;
            Deco[p.Y * W + p.X] = T.STUMP;
            Open(p.X, p.Y);
            Count++;
        }

        /// Omar takes his carts home.
        public void CartsGo()
        {
            foreach (int x in new[] { 13, 14, 19, 20 })
                for (int y = 18; y < 20; y++) { Deco[y * W + x] = Over[y * W + x] = -1; Open(x, y); }
        }

        /// What had held on to the trees gets up.
        public void Stir()
        {
            AddFoe(FoeKind.MossGolem, 13, 10, 8); AddFoe(FoeKind.MossGolem, 21, 10, 8); AddFoe(FoeKind.Toad, 17, 9, 8);
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.FortyCut) ? null : Story3.HeartSeen(Field.Now, this);
        public override IEnumerator<int> PackDone(int pack) => pack == 8 ? Story3.Quiet(Field.Now) : base.PackDone(pack);
        public override IEnumerator<int> Look(Prop p) => p.Kind == PropKind.Tree ? Story3.Cut(Field.Now, this, p) : p.Kind == PropKind.Tablet ? Marks() : null;
        IEnumerator<int> Marks()
        {
            yield return Dialog.Tell(Count >= 40 ? Tr("Forty small marks, in rows of five. The last is pressed in much harder than the rest.", "Cuarenta rayitas, en filas de cinco. La última está mucho más apretada que las demás.", "Quarante petites marques, par rangées de cinq. La dernière est bien plus appuyée que les autres.") :
                Count == 0 ? Tr("A flat stone. Tik has cleaned it, and is ready.", "Una piedra plana. Tik la ha limpiado, y está listo.", "Une pierre plate. Tik l'a nettoyée, et il est prêt.") : Tr("Small marks, very straight. Tik leaves a gap after each, in case it's the last.", "Rayitas muy rectas. Tik deja un hueco tras cada una, por si es la última.", "De petites marques bien droites. Tik laisse un blanc après chacune, au cas où ce serait la dernière."));
        }
        public override IEnumerator<int> Talk(Npc n) => n.Id == "root" ? Old() : n.Id == "omar" ? Waits() : null;
        IEnumerator<int> Old()
        {
            if (Party.Is(Flag.FortyCut)) yield return Dialog.Tell(Tr("The old tree doesn't answer.", "El viejo árbol no responde.", "Le vieil arbre ne répond pas."));
            else yield return Dialog.Say(Tr("THE OLD ROOT", "LA RAÍZ VIEJA", "LA VIEILLE RACINE"), -1, Count == 0 ? Tr("ANY OF THE RED. THEY SAY YOU ARE WELCOME.", "CUALQUIERA DE LOS ROJOS. DICEN QUE SOIS BIENVENIDOS.", "N'IMPORTE LEQUEL DES ROUGES. ILS DISENT QUE VOUS ÊTES LES BIENVENUS.") :
                Count < 4 ? Tr("IS THAT STILL ONE?", "¿ESO SIGUE SIENDO UNO?", "EST-CE ENCORE UN ?") : Tr("WE DO NOT UNDERSTAND.", "NO LO ENTENDEMOS.", "NOUS NE COMPRENONS PAS."));
        }
        static IEnumerator<int> Waits()
        {
            yield return Dialog.Say("OMAR", 43, Tr("One more, and we're done!", "¡Uno más, y acabamos!", "Encore un, et on a fini !"));
        }
    }
}
