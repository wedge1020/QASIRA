// Quest.cs -- what the party carries for the story (the Tools page), what to do next, and the things one touches on a map.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Quest
    {
        public static readonly Flag[] Tools = { Flag.WhiteSand, Flag.GlassEyes, Flag.HomeFlame, Flag.StarKey, Flag.Lens, Flag.Ram, Flag.NightBall, Flag.StarIron, Flag.Axe, Flag.FortyCut };
        static readonly string[,] toolNames = { { "White Sand", "Glass Eyes", "Yunus's Lamp", "Tower Key", "Dalila's Lens", "Tik's Good Head", "The Night", "Star Iron", "Star-Iron Axe", "Heartwood" }, { "Arena Blanca", "Ojos de Vidrio", "Luz de Yunus", "Llave de la Torre", "Lente de Dalila", "Cabeza Buena", "La Noche", "Hierro Estelar", "Hacha Estelar", "Madera de Corazón" }, { "Sable Blanc", "Yeux de Verre", "Lampe de Yunus", "Clé de la Tour", "Lentille de Dalila", "Bonne Tête de Tik", "La Nuit", "Fer Stellaire", "Hache Stellaire", "Bois de Coeur" } };
        static readonly string[,] toolHelp = {
            { "From the old kiln pit. Dalila wants it, to blow number seven his eyes.", "Dalila's best. They keep the first thing you show them.",
              "The flame itself, not a copy. It is blue, and warm as a hand.",
              "Opens the Star Tower, at the east end of the King's road.", "The rod's spark (X) now burns thorns and wakes crystals.",
              "Tik wears it. Face a cracked rock and press A: no more rock.", "It was taken out of the clock of the sky. It is heavy, and very quiet.",
              "It fell a long way to get here. Take it to Bashir, in the Ironroot Hills.", "Cuts heartwood. Cuts anything. Face it and press A.", "Forty trees, in four carts, for one lamp." },
            { "Del foso del horno viejo. Dalila la quiere para soplarle los ojos al número siete.", "Lo mejor de Dalila. Se quedan con lo primero que les enseñas.",
              "La llama misma, no una copia. Es azul, y tibia como una mano.",
              "Abre la Torre de las Estrellas, al este del camino del Rey.", "La chispa de la vara (X) quema zarzas y despierta cristales.",
              "La lleva Tik. Ponte ante una roca agrietada y pulsa A: adiós, roca.", "La sacaron del reloj del cielo. Pesa, y está muy callada.",
              "Ha caído de muy lejos. Llévaselo a Bashir, en las Colinas de Raíz de Hierro.", "Corta madera de corazón. Corta lo que sea. Ponte delante y pulsa A.", "Cuarenta árboles, en cuatro carros, para una lámpara." },
            { "De la fosse du vieux four. Dalila le veut, pour souffler ses yeux au numéro sept.", "Le plus bel ouvrage de Dalila. Ils gardent la première chose qu'on leur montre.",
              "La flamme elle-même, pas une copie. Elle est bleue, et tiède comme une main.",
              "Ouvre la Tour des Étoiles, à l'est de la route du Roi.", "L'étincelle du bâton (X) brûle les épines et éveille les cristaux.",
              "Tik la porte. Face à un rocher fendu, appuyez sur A : plus de rocher.", "On l'a ôtée de l'horloge du ciel. Elle est lourde, et très silencieuse.",
              "Il est tombé de très haut. À porter à Bashir, dans les Collines de Racine-de-Fer.", "Elle coupe le bois de coeur. Elle coupe tout. Mettez-vous en face et appuyez sur A.", "Quarante arbres, dans quatre charrettes, pour une lampe." },
        };
        static readonly int[] icons = { 12, 3, 16, 0, 3, 1, 12, 12, 13, 14 };
        public static string ToolName(int i) => toolNames[Now, i];
        public static string ToolHelp(int i) => toolHelp[Now, i];
        public static int Icon(int i) => icons[i];
        /// In the party's hands now: what was used up is not on the page any more.
        public static bool HasTool(int i)
        {
            Flag t = Tools[i];
            if (!Party.Is(t)) return false;
            if (i < 3) return !(t == Flag.WhiteSand && Party.Is(Flag.EyesDone)) && !Party.Is(Flag.TikWoke);
            return !(t == Flag.NightBall && Party.Is(Flag.NightBack)) && !(t == Flag.StarIron && Party.Is(Flag.Axe));
        }

        /// A tool picked on the Tools page (../engine/Scenes.cs): what using it does; null: nothing. None of these is used from there.
        public static IEnumerator<int> UseTool(Field f, int i) => null;

        /// The Tools page's "what next".
        public static string Hint()
        {
            if (!Party.Is(Flag.MetDalila)) return Tr("Number seven still needs his eyes. Ask Dalila, at her end of the workshop.", "Al número siete le faltan los ojos. Pregunta a Dalila, al fondo del taller.",
                                                     "Il manque encore ses yeux au numéro sept. Demandez à Dalila, au fond de l'atelier.");
            if (!Party.Is(Flag.SandTaken)) return Tr("White sand: the old kiln pit, in the south-west of the dunes, south of town.", "Arena blanca: el foso del horno viejo, al suroeste de las dunas, al sur del pueblo.",
                                                     "Du sable blanc : la fosse du vieux four, au sud-ouest des dunes, au sud du bourg.");
            if (!Party.Is(Flag.EyesDone)) return Tr("Take the white sand to Dalila, in the workshop.", "Lleva la arena blanca a Dalila, al taller.", "Rapportez le sable blanc à Dalila, à l'atelier.");
            if (!Party.Is(Flag.FlameTaken)) return Tr("A flame somebody is fond of: Yunus's window, the blue one, on the west side of the square.", "Una llama querida: la ventana de Yunus, la azul, al oeste de la plaza.",
                                                      "Une flamme qu'on aime : la fenêtre de Yunus, la bleue, à l'ouest de la place.");
            if (!Party.Is(Flag.ZeroBeaten)) return Tr("Number seven is at the bottom of the cellar. Something has put the lamps out.", "El número siete está al fondo del sótano. Algo ha apagado las lámparas.",
                                                      "Le numéro sept est au fond de la cave. Quelque chose a éteint les lampes.");
            if (!Party.Is(Flag.TikWoke)) return Tr("Number seven is in the room behind Number Zero's hall.", "El número siete está en el cuarto que hay tras la sala del Número Cero.", "Le numéro sept est dans la pièce derrière la salle du Numéro Zéro.");
            if (!Party.Is(Flag.Summoned)) return Tr("Morning, in the workshop.", "Por la mañana, en el taller.", "Le matin, à l'atelier.");
            if (!Party.Is(Flag.DinnerDone)) return Tr("Dinner with the King: north out of town, and west along his road.", "Cena con el Rey: al norte del pueblo, y al oeste por su camino.", "Dîner chez le Roi : au nord du bourg, puis à l'ouest par sa route.");
            if (!Party.Is(Flag.Lens)) return Tr("Dalila can make a lens to measure the sky with. She is in the workshop.", "Dalila puede hacer una lente para medir el cielo. Está en el taller.", "Dalila peut faire une lentille pour mesurer le ciel. Elle est à l'atelier.");
            if (!Party.Is(Flag.SeenStar)) return Tr("The Star Tower: east on the King's road, past the rocks, behind the thorns.", "La Torre de las Estrellas: al este del camino del Rey, tras las rocas y las zarzas.", "La Tour des Étoiles : à l'est de la route du Roi, passé les rochers et les épines.");
            if (!Party.Is(Flag.NightBall)) return Tr("The night was put away in a chest: the tower's second floor, the east room.", "La noche está guardada en un cofre: segundo piso de la torre, sala del este.", "La nuit a été rangée dans un coffre : deuxième étage de la tour, salle de l'est.");
            if (!Party.Is(Flag.NightBack)) return Tr("Take the night up to the clock of the sky, at the top of the tower.", "Sube la noche al reloj del cielo, en lo alto de la torre.", "Montez la nuit à l'horloge du ciel, tout en haut de la tour.");
            if (!Party.Is(Flag.Reported)) return Tr("Tell the King how big the sky is.", "Dile al Rey cómo es de grande el cielo.", "Dites au Roi comme le ciel est grand.");
            if (!Party.Is(Flag.StoneLaid)) return Tr("The first stone, in the square.", "La primera piedra, en la plaza.", "La première pierre, sur la place.");
            if (!Party.Is(Flag.SeenHills)) return Tr("Omar's cart, in the south-east of the square, goes to the Ironroot Hills.", "El carro de Omar, al sureste de la plaza, va a las Colinas de Raíz de Hierro.", "La charrette d'Omar, au sud-est de la place, va aux Collines de Racine-de-Fer.");
            if (!Party.Is(Flag.WardenDown)) return Tr("Star iron, from the bottom of the mine. Its door is at the top of the Ironroot Hills.", "Hierro estelar, del fondo de la mina. La puerta está en lo alto de Raíz de Hierro.", "Du fer stellaire, au fond de la mine. Sa porte est tout en haut de Racine-de-Fer.");
            if (!Party.Is(Flag.Axe)) return Tr("Take the star iron up to Bashir, at his forge by the mine.", "Lleva el hierro estelar a Bashir, a su fragua junto a la mina.", "Apportez le fer stellaire à Bashir, à sa forge près de la mine.");
            if (!Party.Is(Flag.MineShut)) return Tr("Shut the door of the mine.", "Cierra la puerta de la mina.", "Fermez la porte de la mine.");
            if (!Party.Is(Flag.SeenHeart)) return Tr("The heart of the Whisperwood. Omar has a cart; the wood will tell you the way.", "El corazón del Bosque Susurrante. Omar tiene un carro; el bosque os dirá el camino.", "Le coeur du Bois aux Murmures. Omar a une charrette ; le bois vous dira le chemin.");
            if (!Party.Is(Flag.FortyCut)) return Field.Now.Map is Heart h && h.Count == 0 ? Tr("One tree. Just the one.", "Un árbol. Solo uno.", "Un arbre. Un seul.") : Tr("One more.", "Uno más.", "Encore un.");
            if (!Party.Is(Flag.Chapter3Done)) return Tr("Home. Omar's cart is at the north end of the wood. Don't ask the wood.", "A casa. El carro de Omar está al norte del bosque. No le preguntéis al bosque.", "À la maison. La charrette d'Omar est au nord du bois. Ne demandez pas au bois.");
            return Tr("The wick, from Qamar. That part of the story is still to come.", "La mecha, de Qamar. Esa parte de la historia está por venir.", "La mèche, de Qamar. Cette partie de l'histoire reste à venir.");
        }

        static int Tell(string en, string es, string fr) => Dialog.Tell(Tr(en, es, fr));

        public static IEnumerator<int> GetTool(Field f, Flag tool)
        {
            int i = Array.IndexOf(Tools, tool);
            Party.Set(tool);
            Synth.Play(Music.tool);
            f.Player.Pose = Actor.Cheer;
            f.Player.Dir = Dir.Down;
            f.Held = Icon(i);
            yield return 20;
            yield return Dialog.Tell((Fr ? $"Vous obtenez : {ToolName(i)} !" : Es ? $"¡Consigues: {ToolName(i)}!" : $"You got: {ToolName(i)}!") + "\n" + ToolHelp(i));
            f.Held = -1;
            f.Player.Pose = -1;
            f.PlayMusic();
        }

        // ---- things one touches
        public static IEnumerator<int> Touch(Field f, Prop p)
        {
            IEnumerator<int> own = f.Map.Look(p);
            if (own != null) return own;
            switch (p.Kind) {
            case PropKind.Rock: return Smash(f, p);
            case PropKind.Thorn: return OneLine(Party.Is(Flag.Lens) ? Tr("Dry thorns. A spark from the rod (X) would do it.", "Zarzas secas. Bastará una chispa de la vara (X).", "Des épines sèches. Une étincelle du bâton (X) suffirait.") :
                Tr("Thorns as thick as a wrist. An ordinary spark won't burn these.", "Zarzas gruesas como una muñeca. Una chispa normal no las quema.", "Des épines grosses comme le poignet. Une étincelle ordinaire ne les brûlera pas."));
            case PropKind.Lock: return Unlock(f, p);
            case PropKind.Gate: return OneLine(Tr("Bars, and no keyhole. Something else must open this.", "Barrotes, y ninguna cerradura. Esto se abre de otra manera.",
                                                  "Des barreaux, et pas de serrure. Autre chose doit ouvrir ça."));
            case PropKind.Tablet: case PropKind.Post: case PropKind.Note: case PropKind.Fence: return p.Text == null ? null : OneLine(p.Text);
            }
            return null;
        }

        static IEnumerator<int> OneLine(string s) { yield return Dialog.Tell(s); }

        static IEnumerator<int> Smash(Field f, Prop p)
        {
            if (!Party.Is(Flag.Ram)) { yield return Tell("The rock is cracked right through. One good knock would do it... a much harder one than you have.", "La roca está rajada de arriba abajo. Bastaría un buen golpe... mucho mejor que los tuyos.",
                                                         "Le rocher est fendu de part en part. Un bon coup suffirait... bien plus dur que les vôtres."); yield break; }
            Actor tik = f.Player;               // Tik wears the Ram's Head, wherever he walks in the line
            foreach (Actor w in f.Walkers) if (w.Row == 2) tik = w;
            float x = p.X * 32 + 16, y = p.Y * 32 + 28, hx = tik.X, hy = tik.Y;
            Synth.Sfx(Music.run);
            tik.WalkTo(x - Dir.DX[f.Player.Dir] * 26, y - Dir.DY[f.Player.Dir] * 22, 8);
            yield return Wait.Walk;
            tik.Pose = Actor.Attack + (f.Player.Dir == Dir.Down ? 0 : f.Player.Dir == Dir.Up ? 1 : f.Player.Dir);
            Synth.Sfx(Music.smash);
            f.Shake = 12;
            f.Map.Remove(p);
            for (int i = 0; i < 4; i++) f.Burst(Gfx.Smoke, 4, x + (i - 2) * 14, y - i % 2 * 10, 4 + i);
            yield return 14;
            tik.Pose = -1;
            tik.WalkTo(hx, hy, 6);
            yield return Wait.Walk;
        }

        static IEnumerator<int> Unlock(Field f, Prop p)
        {
            int d = f.Map.Dungeon;
            if (d < 0 || Party.Keys[d] == 0) { Synth.Sfx(Music.buzz); yield return Tell("Locked. The key must be somewhere near.", "Cerrada. La llave no andará lejos.", "Fermé. La clé doit être tout près."); yield break; }
            Party.Keys[d]--;
            Synth.Sfx(Music.unlock);
            yield return 24;
            f.Map.Remove(p);
            Synth.Sfx(Music.door);
            yield return 10;
        }

        public static IEnumerator<int> GateOpens(Field f, Area a, Prop gate)
        {
            yield return 16;
            Synth.Sfx(Music.secret);
            yield return 36;
            f.Shake = 16;
            Synth.Sfx(Music.switchon);
            a.Remove(gate);
            f.Burst(Gfx.Smoke, 4, gate.X * 32 + 16, gate.Y * 32 + 60, 6);
            yield return 30;
        }
    }
}
