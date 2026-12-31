// Quest.cs -- the story past the first cistern: the three seals, their guardians, the people on the
// way, and what happens when one touches a rock, a lock or a tablet.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Quest
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PShade = 7, PIbis = 20, PIdris = 21, PSamira = 22, PZahir = 23;

        static int Rafi(string en, string es, string fr) => Dialog.Say("RAFI", PRafi, Tr(en, es, fr));
        static int Noor(string en, string es, string fr) => Dialog.Say("NOOR", PNoor, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Party.Is(Flag.TikStays) ? 0 : Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int IdrisSays(string en, string es, string fr) => Dialog.Say("IDRIS", PIdris, Tr(en, es, fr));
        static int Ibis(string en, string es, string fr) => Dialog.Say(Tr("MOTHER IBIS", "MADRE IBIS", "MÈRE IBIS"), PIbis, Tr(en, es, fr));
        static int SamiraSays(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Zahir(string en, string es, string fr) => Dialog.Say("ZAHIR", PZahir, Tr(en, es, fr));
        static int Tell(string en, string es, string fr) => Dialog.Tell(Tr(en, es, fr));

        // ---- the tools
        public static readonly Flag[] Tools = { Flag.KeyTaken, Flag.Ram, Flag.Keel, Flag.Lens, Flag.Whistle, Flag.CamelBell,
                                                Flag.SealStar, Flag.SealMoon, Flag.SealSun, Flag.StarIron, Flag.Axe, Flag.Heartwood, Flag.Wick, Flag.ShadeLamp, Flag.Oil };
        /// A tool's picture (Gfx.ToolIcon): the second act's come after the key, the date and the fig.
        public static int Icon(int i) => i < 9 ? i : 12 + i - 9;
        static readonly string[,] toolNames = {
            { "Bronze Key", "Ram's Head", "Cork Keel", "Sun Lens", "Bone Whistle", "Camel Bell", "Star Seal", "Moon Seal", "Sun Seal", "Star Iron", "Star-Iron Axe", "Heartwood", "The Wick", "The Small Lamp", "One Tear" },
            { "Llave de Bronce", "Testuz", "Quilla de Corcho", "Lente Solar", "Silbato", "Cencerro", "Sello Estelar", "Sello Lunar", "Sello Solar", "Hierro Estelar", "Hacha Estelar", "Madera de Corazón", "La Mecha", "La Lamparita", "Una Lágrima" },
            { "Clé de Bronze", "Tête de Bélier", "Quille de Liège", "Lentille Solaire", "Sifflet d'Os", "Cloche de Chameau", "Sceau de l'Étoile", "Sceau de la Lune", "Sceau du Soleil", "Fer Stellaire", "Hache Stellaire", "Bois de Coeur", "La Mèche", "La Petite Lampe", "Une Larme" },
        };
        static readonly string[,] toolHelp = {
            { "Opens the gate of the cistern, south in the dunes.", "Tik wears it. Face cracked rock and press A: no more rock.",
              "Tik floats! Walk into water and he carries everyone.", "Makes the spark of the rod (X) hot enough to burn thorns and wake crystals.",
              "The camel comes to it. Press A here, outdoors, to ride to a place you know.", "It has a name on it: Duchess. Somebody in town must miss it.",
              "One of the three seals of the lampwrights' door.", "One of the three seals of the lampwrights' door.", "One of the three seals of the lampwrights' door.",
              "A lump of iron that fell from the sky. Bashir the smith can make an axe of it.", "Forged by Bashir from star iron. It cuts heartwood, which nothing else will. Face it and press A.",
              "One branch from the oldest tree in the Whisperwood. It is warm, and it smells of summer.",
              "The last thread of lampflax, spun from light by Rafi's own hand. It hums a little.",
              "Noor lit it for him. He travels in it, curled up at the bottom, where it's warm.", "It wasn't fetched. It was given. It weighs nothing, and nobody wants to put it down." },
            { "Abre la puerta de la cisterna, al sur de las dunas.", "Lo lleva Tik. Ponte ante una roca agrietada y pulsa A: adiós, roca.",
              "¡Tik flota! Entra en el agua y os lleva a todos.", "La chispa de la vara (X) quema zarzas y despierta cristales.",
              "Acude el camello. Pulsa A aquí, al aire libre, para ir a un lugar conocido.", "Lleva un nombre: Duquesa. Alguien en el pueblo lo echará de menos.",
              "Uno de los tres sellos de la puerta de los lampareros.", "Uno de los tres sellos de la puerta de los lampareros.", "Uno de los tres sellos de la puerta de los lampareros.",
              "Un trozo de hierro caído del cielo. Bashir el herrero puede hacer un hacha con él.", "Forjada por Bashir con hierro estelar. Corta la madera de corazón, que nada más corta. Ponte delante y pulsa A.",
              "Una rama del árbol más viejo del Bosque Susurrante. Está tibia y huele a verano.",
              "El último hilo de lino de lámpara, hilado con luz por la mano de Rafi. Tararea un poco.",
              "Noor la encendió para él. Viaja dentro, acurrucado al fondo, donde hace calor.", "Nadie la ha sacado. La han dado. No pesa nada, y nadie quiere soltarla." },
            { "Ouvre la grille de la citerne, au sud des dunes.", "Tik la porte. Face à un rocher fendu, appuyez sur A : plus de rocher.",
              "Tik flotte ! Entrez dans l'eau, et il porte tout le monde.", "L'étincelle du bâton (X) brûle les épines et éveille les cristaux.",
              "Le chameau y accourt. Appuyez sur A ici, dehors, pour aller en un lieu connu.", "Un nom est gravé dessus : Duchesse. Elle doit manquer à quelqu'un en ville.",
              "Un des trois sceaux de la porte des lampistes.", "Un des trois sceaux de la porte des lampistes.", "Un des trois sceaux de la porte des lampistes.",
              "Un morceau de fer tombé du ciel. Bashir le forgeron peut en faire une hache.", "Forgée par Bashir en fer stellaire. Rien d'autre ne coupe le bois de coeur. Mettez-vous en face et appuyez sur A.",
              "Une branche du plus vieil arbre du Bois aux Murmures. Elle est tiède, et sent l'été.",
              "Le dernier fil de lin de lampe, filé avec de la lumière par la main de Rafi. Elle fredonne un peu.",
              "Noor l'a allumée pour lui. Il voyage dedans, roulé en boule au fond, au chaud.", "On ne l'a pas prise. On nous l'a donnée. Elle ne pèse rien, et personne ne veut la poser." },
        };
        public static string ToolName(int i) => toolNames[Now, i];
        public static string ToolHelp(int i) => toolHelp[Now, i];
        /// In the party's hands now: what was given away or used up is not on the page any more.
        public static bool HasTool(int i)
        {
            Flag t = Tools[i];
            return Party.Is(t) && !(t == Flag.CamelBell && Party.Is(Flag.BellGiven)) && !(t == Flag.StarIron && Party.Is(Flag.Axe)) &&
                   !(t == Flag.Heartwood && Party.Is(Flag.KindlingHome)) && !(t == Flag.Wick && Party.Is(Flag.WickHome)) && !(t == Flag.ShadeLamp && Party.Is(Flag.ShadeJoined)) && !(t == Flag.Oil && Party.Is(Flag.OilHome)) &&
                   !((t == Flag.Ram || t == Flag.Keel) && Party.Is(Flag.TikStays)) && !(t >= Flag.SealStar && t <= Flag.SealSun && Party.Is(Flag.SealsSet));
        }

        /// A tool picked on the Tools page (../engine/Scenes.cs): what using it does; null: nothing.
        public static IEnumerator<int> UseTool(Field f, int i) => Tools[i] == Flag.Whistle ? Whistle(f) : null;

        /// What to do next, for the Tools page.
        public static string Hint()
        {
            if (Party.Is(Flag.LampFailed)) {
                if (!Party.Is(Flag.SamiraJoined)) return Tr("Wake Samira. She lies in the lampwrights' graveyard, in the dunes: past the cistern, then south-east.", "Despierta a Samira. Está en el cementerio de los lampareros, en las dunas: pasada la cisterna, al sureste.",
                                                            "Réveiller Samira. Elle repose au cimetière des lampistes, dans les dunes : passé la citerne, puis au sud-est.");
                if (!Party.Is(Flag.MetBashir)) return Tr("Bashir the smith: the road to the wilds starts at the Bone Yard, in the far south-east of the Red Canyon.", "Bashir el herrero: el camino a las tierras salvajes sale del Osario, al sureste del Cañón Rojo.",
                                                         "Bashir le forgeron : le chemin des terres sauvages part du Champ d'Os, tout au sud-est du Canyon Rouge.");
                if (!Party.Is(Flag.StarIron)) return Party.Is(Flag.MineOpen) ? Tr("Star iron: three floors down in the Ironroot Mine, past whatever guards the vein.", "Hierro estelar: tres pisos abajo en la Mina de Raíz de Hierro, pasado lo que guarda la veta.",
                                                            "Fer stellaire : trois niveaux plus bas dans la Mine de Racine-de-Fer, passé ce qui garde le filon.") :
                    Tr("Star iron: the old mine, at the top of the Ironroot Hills, north of the wilds. Samira can open it.", "Hierro estelar: la vieja mina, en lo alto de las Colinas de Raíz de Hierro, al norte. Samira puede abrirla.",
                       "Fer stellaire : la vieille mine, en haut des Collines de Racine-de-Fer, au nord. Samira peut l'ouvrir.");
                if (!Party.Is(Flag.Axe)) return Tr("Take the star iron to Bashir's forge, in the east of the wilds.", "Llevad el hierro estelar a la fragua de Bashir, al este de las tierras salvajes.",
                                                   "Porter le fer stellaire à la forge de Bashir, à l'est des terres sauvages.");
                if (!Party.Is(Flag.Heartwood) && Party.Is(Flag.RootYielded)) return Tr("The oldest tree holds a bough down for you. Face it and press A.", "El árbol más viejo os tiende una rama. Ponte delante y pulsa A.",
                                                            "Le plus vieil arbre vous tend une branche. Mettez-vous en face et appuyez sur A.");
                if (!Party.Is(Flag.Heartwood)) return !Party.Is(Flag.SeenWood) ? Tr("Heartwood: the Whisperwood lies south of the Reed Sea, past its south-west island.", "Madera de corazón: el Bosque Susurrante está al sur del Mar de Juncos, pasada la isla del suroeste.",
                                                            "Bois de coeur : le Bois aux Murmures est au sud de la Mer de Roseaux, passé son île du sud-ouest.") :
                    Tr("Heartwood: the oldest tree stands in the far south-east of the Whisperwood. Don't listen to the rest of them.", "Madera de corazón: el árbol más viejo está al sureste del Bosque Susurrante. No hagáis caso a los demás.",
                       "Bois de coeur : le plus vieil arbre est tout au sud-est du Bois aux Murmures. N'écoutez pas les autres.");
                if (!Party.Is(Flag.KindlingHome)) return Tr("Take the heartwood home to Noor.", "Lleva la madera de corazón a casa, con Noor.", "Rapporter le bois de coeur à Noor.");
                if (!Party.Is(Flag.SeenQamar)) return Tr("The wick is woven in Qamar. The salt road leads there: south from Bashir's yard in the wilds, then west.", "La mecha se teje en Qamar. El camino de la sal lleva allí: al sur desde el patio de Bashir, y luego al oeste.",
                                                         "La mèche se tisse à Qamar. La route du sel y mène : au sud de la cour de Bashir, puis à l'ouest.");
                if (!Party.Is(Flag.MetZaynab)) return Tr("Ask about lampflax in Qamar. An old weaver sits by the dry flax beds.", "Pregunta por el lino de lámpara en Qamar. Junto a los bancales secos hay una vieja tejedora.",
                                                         "Se renseigner sur le lin de lampe à Qamar. Une vieille tisserande est assise près des carrés de lin.");
                if (!Party.Is(Flag.VeilBeaten)) return Tr("The House of Looms, north in Qamar. Spools: a Magician. Knots: a Fighter. Rafi changes at a stone.", "La Casa de los Telares, al norte de Qamar. Carretes: un Mago. Nudos: un Luchador. Rafi cambia en una piedra.",
                                                          "La Maison des Métiers, au nord de Qamar. Bobines : un Mage. Noeuds : un Guerrier. Rafi change à une pierre.");
                if (!Party.Is(Flag.Wick)) return Tr("Spin the wick at the great loom: as a Magician, wake the three spools in their order. The verse is on the stone.", "Hila la mecha en el gran telar: como Mago, despierta los tres carretes en su orden. El verso está en la piedra.",
                                                    "Filer la mèche au grand métier : en Mage, éveillez les trois bobines dans l'ordre. Les vers sont sur la pierre.");
                if (!Party.Is(Flag.WickHome)) return Tr("Take the wick home to Noor.", "Lleva la mecha a casa, con Noor.", "Rapporter la mèche à Noor.");
                if (!Party.Is(Flag.ShadeLamp)) return Tr("The oil. Ask the Shade: he's where you left him, behind the great door, north in the cistern.", "El aceite. Preguntad a la Sombra: sigue tras la gran puerta, al norte de la cisterna.",
                                                         "L'huile. Demandez à l'Ombre : derrière la grande porte, au nord de la citerne.");
                if (!Party.Is(Flag.SeenMarsa)) return !Party.Is(Flag.SeenShore) ? Tr("East over the Salt, past the last sign, into the white. The Shade will lead you.", "Al este por la Sal, pasado el último cartel, hacia lo blanco. La Sombra os guiará.",
                                                            "À l'est par le Sel, passé le dernier écriteau, dans le blanc. L'Ombre vous guidera.") :
                    Tr("Marsa, east along the far shore. There's something with teeth in front of the gate.", "Marsa, al este por la otra orilla. Delante de la puerta hay algo con dientes.",
                       "Marsa, à l'est le long de l'autre rive. Devant la porte, il y a quelque chose avec des dents.");
                if (!Party.Is(Flag.TikStays)) return Tr("The lampwrights' stair, at the old harbour in Marsa. Somebody is holding the door.", "La escalera de los lampareros, en el puerto viejo de Marsa. Alguien sujeta la puerta.",
                                                        "L'escalier des lampistes, au vieux port de Marsa. Quelqu'un tient la porte.");
                if (!Party.Is(Flag.BeastCalm)) return !Party.Is(Flag.SeenBlack) ? Tr("Down the stair. Where a lamp burns, face it and press A: the Shade puts it out, and the dark makes a bridge.", "Escaleras abajo. Ante una lámpara encendida, pulsa A: la Sombra la apaga, y la oscuridad hace de puente.",
                                                            "Descendre l'escalier. Face à une lampe allumée, appuyez sur A : l'Ombre l'éteint, et le noir fait un pont.") :
                    Tr("Over the black water. The Shade carries you. The way on is in the south-east, behind a lock.", "Por el agua negra. La Sombra os lleva. El camino sigue al sureste, tras una cerradura.",
                       "Par l'eau noire. L'Ombre vous porte. La suite est au sud-est, derrière une serrure.");
                return Tr("Take the tear home to Noor. Duchess comes to the whistle.", "Llevad la lágrima a casa, con Noor. Duquesa acude al silbato.", "Rapporter la larme à Noor. Duchesse accourt au sifflet.");
            }
            if (!Party.Is(Flag.KeyTaken)) return Tr("Zahir camps in the east of the dunes. He has the key to the cistern.", "Zahir acampa al este de las dunas. Él tiene la llave de la cisterna.",
                                                    "Zahir campe à l'est des dunes. Il a la clé de la citerne.");
            if (!Party.Is(Flag.TikJoined)) return Tr("The cistern is at the south end of the road. Something sleeps in its west wing.", "La cisterna está al sur, donde acaba el camino. Algo duerme en su ala oeste.",
                                                     "La citerne est au bout de la route, au sud. Quelque chose dort dans son aile ouest.");
            if (!Party.Is(Flag.GateOpen)) return Tr("Light the three braziers of the cistern with the rod (X): west, east, and by the water.", "Enciende con la vara (X) los tres braseros de la cisterna: oeste, este y junto al agua.",
                                                    "Allumer les trois braseros de la citerne avec le bâton (X) : à l'ouest, à l'est et près de l'eau.");
            if (!Party.Is(Flag.SawDoor) || !Party.Is(Flag.Ram)) return Tr("See what is behind the bronze gate, north in the cistern.", "Mira qué hay tras la puerta de bronce, al norte de la cisterna.",
                                                            "Voir ce qu'il y a derrière la grille de bronze, au nord de la citerne.");
            if (!Party.Is(Flag.SealStar)) return !Party.Is(Flag.SeenCanyon) ? Tr("Star Seal: break the cracked rocks at the east edge of the dunes.", "Sello Estelar: rompe las rocas agrietadas del borde este de las dunas.",
                                                            "Sceau de l'Étoile : brisez les rochers fendus au bord est des dunes.") :
                !Party.Is(Flag.Keel) ? Tr("Star Seal: the tower stands north-east in the Red Canyon.", "Sello Estelar: la torre está al noreste del Cañón Rojo.",
                                          "Sceau de l'Étoile : la tour se dresse au nord-est du Canyon Rouge.") :
                Tr("Star Seal: cross the flooded hall of the tower and go up.", "Sello Estelar: cruza la sala inundada de la torre y sube.",
                   "Sceau de l'Étoile : traversez la salle inondée de la tour et montez.");
            if (!Party.Is(Flag.SealMoon)) return !Party.Is(Flag.SeenMarsh) ? Tr("Moon Seal: let Tik swim west from the oasis in the dunes.", "Sello Lunar: deja que Tik nade hacia el oeste desde el oasis de las dunas.",
                                                            "Sceau de la Lune : que Tik nage vers l'ouest depuis l'oasis des dunes.") :
                !Party.Is(Flag.Lens) ? Tr("Moon Seal: the shrine is in the north-west of the Reed Sea.", "Sello Lunar: el santuario está al noroeste del Mar de Juncos.",
                                          "Sceau de la Lune : le sanctuaire est au nord-ouest de la Mer de Roseaux.") :
                Tr("Moon Seal: wake the shrine's crystals with the rod, and go down.", "Sello Lunar: despierta con la vara los cristales del santuario y baja.",
                   "Sceau de la Lune : éveillez les cristaux du sanctuaire avec le bâton, et descendez.");
            if (!Party.Is(Flag.SealSun)) return !Party.Is(Flag.SeenPalace) ? Tr("Sun Seal: a ruin in the west of the dunes is overgrown with thorns. Burn them.", "Sello Solar: al oeste de las dunas hay una ruina cubierta de zarzas. Quémalas.",
                                                            "Sceau du Soleil : à l'ouest des dunes, une ruine est envahie d'épines. Brûlez-les.") :
                Tr("Sun Seal: find the King at the bottom of the buried palace.", "Sello Solar: busca al Rey en el fondo del palacio enterrado.",
                   "Sceau du Soleil : trouvez le Roi au fond du palais enseveli.");
            if (!Party.Is(Flag.ShadeBeaten)) return Tr("Three seals! Back to the great door, north in the cistern.", "¡Tres sellos! De vuelta a la gran puerta, al norte de la cisterna.",
                                                       "Trois sceaux ! Retour à la grande porte, au nord de la citerne.");
            return Tr("Take the ember home.", "Lleva la brasa a casa.", "Rapporter la braise à la maison.");
        }

        /// Holds a tool up for everyone to see.
        public static IEnumerator<int> GetTool(Field f, Flag tool)
        {
            int i = Array.IndexOf(Tools, tool);
            Party.Set(tool);
            Synth.Play(tool >= Flag.SealStar ? Music.seal : Music.tool);
            f.Player.Pose = Actor.Cheer;
            f.Player.Dir = Dir.Down;
            f.Held = Icon(i);
            yield return 20;
            yield return Dialog.Tell((Fr ? $"Vous obtenez : {ToolName(i)} !" : Es ? $"¡Consigues: {ToolName(i)}!" : $"You got the {ToolName(i)}!") + "\n" + ToolHelp(i));
            f.Held = -1;
            f.Player.Pose = -1;
            f.PlayMusic();
        }

        // ---- things one touches
        public static IEnumerator<int> Touch(Field f, Prop p)
        {
            switch (p.Kind) {
            case PropKind.Rock: return Smash(f, p);
            case PropKind.Thorn: return OneLine(Party.Is(Flag.Lens) ? Tr("Dry thorns. A spark from the rod (X) would do it.", "Zarzas secas. Bastará una chispa de la vara (X).",
                                                            "Des épines sèches. Une étincelle du bâton (X) suffirait.") :
                Tr("Thorns as thick as a wrist, and green inside. An ordinary spark won't burn these.", "Zarzas gruesas como una muñeca, y verdes por dentro. Una chispa normal no las quema.",
                   "Des épines grosses comme le poignet, et vertes dedans. Une étincelle ordinaire ne les brûlera pas."));
            case PropKind.Lock: return Unlock(f, p);
            case PropKind.Gate: return OneLine(Tr("Bars, and no keyhole. Something else must open this.", "Barrotes, y ninguna cerradura. Esto se abre de otra manera.",
                                                  "Des barreaux, et pas de serrure. Autre chose doit ouvrir ça."));
            case PropKind.Tablet: case PropKind.Post: return OneLine(p.Text);
            case PropKind.Door: return (f.Map is Hills) ? Act2.MineDoor(f, p) : GreatDoor(f, p);
            case PropKind.Fence: return Act2.Fence(f);
            case PropKind.Tree: return Act2.HeartwoodProp(f, p);
            case PropKind.Knot: return Qamar.Knot(f, p);
            case PropKind.Stone: return Qamar.RoadStone(f);
            }
            return null;
        }

        static IEnumerator<int> OneLine(string s) { yield return Dialog.Tell(s); }

        static IEnumerator<int> Smash(Field f, Prop p)
        {
            if (!Party.Is(Flag.Ram)) { yield return Tell("The rock is cracked right through. One good knock would do it... a much harder one than you have.", "La roca está rajada de arriba abajo. Bastaría un buen golpe... mucho mejor que los tuyos.",
                                                         "Le rocher est fendu de part en part. Un bon coup suffirait... bien plus dur que les vôtres."); yield break; }
            Actor tik = f.Player;               // Tik wears the Ram's Head, wherever he walks in the line
            foreach (Actor w in f.Walkers) if (w.Row == 2 || w.Row == Actor.ShadeRow) tik = w;     // or the Shade goes in by the crack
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

        public static IEnumerator<int> FirstSwim()
        {
            yield return 20;
            yield return Tik("Tik is a boat! Tik has always suspected this.", "¡Tik es un barco! Tik siempre lo había sospechado.", "Tik est un bateau ! Tik s'en est toujours douté.");
            yield return Noor("Nobody stand up.", "Que nadie se ponga de pie.", "Que personne ne se lève.");
        }

        // ---- the great door of the cistern
        public static IEnumerator<int> DoorSeen(Field f)
        {
            Party.Set(Flag.SawDoor);
            yield return Noor("The smoke went under there. I can feel the ember. It's right behind this door!", "El humo pasó por debajo. Siento la brasa. ¡Está justo detrás de esta puerta!",
                              "La fumée est passée là-dessous. Je sens la braise. Elle est juste derrière cette porte !");
            yield return Dialog.Say(Tr("SHADE", "SOMBRA", "OMBRE"), PShade, Tr("Knock, knock, little wicks. You cannot. I know. I tried it from this side... for a thousand years.", "Llamad, llamad, mechitas. No podéis. Lo sé. Yo lo intenté desde este lado... durante mil años.",
                                                            "Toc, toc, petites mèches. Vous ne pouvez pas. Je le sais. J'ai essayé de ce côté-ci... pendant mille ans."));
            yield return Rafi("It was locked in there? Who locks up smoke?", "¿Estaba encerrada ahí? ¿Quién encierra humo?",
                              "On l'avait enfermée là ? Qui enferme de la fumée ?");
            yield return Tik("Lampwrights! Three seals on the door: Star, Moon, Sun. Smoke goes under doors. Knights do not.", "¡Los lampareros! Tres sellos en la puerta: Estrella, Luna y Sol. El humo pasa por debajo. Los caballeros, no.",
                             "Les lampistes ! Trois sceaux sur la porte : Étoile, Lune, Soleil. La fumée passe sous les portes. Pas les chevaliers.");
            yield return Tik("Tik remembers where! Star: the tower in the Red Canyon, east of the dunes. Rocks fell on the road. But Tik left his good head in that chest!", "¡Tik recuerda dónde! La Estrella, en la torre del Cañón Rojo, al este de las dunas. Cayeron rocas en el camino. ¡Pero Tik dejó su cabeza buena en ese cofre!",
                             "Tik se rappelle où ! Étoile : la tour du Canyon Rouge, à l'est des dunes. Des rochers sont tombés sur la route. Mais Tik a laissé sa bonne tête dans ce coffre !");
            yield return Noor("...Your good head.", "...Tu cabeza buena.", "...Ta bonne tête.");
            yield return Tik("For rocks!", "¡Para las rocas!", "Pour les rochers !");
        }

        static IEnumerator<int> GreatDoor(Field f, Prop p)
        {
            if (Party.Seals < 3) {
                yield return Dialog.Tell(Fr ? $"Trois creux ronds : une étoile, une lune et un soleil. Vous avez {Party.Seals} des trois sceaux." : Es ? $"Tres huecos redondos: una estrella, una luna y un sol. Tenéis {Party.Seals} de los tres sellos." : $"Three round sockets: a star, a moon and a sun. You have {Party.Seals} of the three seals.");
                yield break;
            }
            yield return Noor("All three. Before we do this... Samira said they swept up every small light to make the great one. And what was left over was put behind this door.", "Los tres. Antes de seguir... Samira dijo que barrieron todas las luces pequeñas para hacer la grande. Y lo que sobró lo metieron tras esta puerta.",
                              "Les trois. Avant de le faire... Samira a dit qu'ils avaient balayé toutes les petites lumières pour en faire une grande. Et ce qui restait, ils l'ont mis derrière cette porte.");
            yield return Rafi("It still took the ember. The town's still dark.", "Aun así, se llevó la brasa. El pueblo sigue a oscuras.",
                              "Elle a quand même pris la braise. La ville est toujours dans le noir.");
            yield return Noor("I know. I only want us to remember it when we're in there.", "Lo sé. Solo quiero que lo recordemos ahí dentro.",
                              "Je sais. Je veux juste qu'on s'en souvienne, une fois là-dedans.");
            for (int i = 0; i < 3; i++) {
                Synth.Sfx(Music.light);
                f.Burst(Gfx.Heal, 4, (p.X - 1 + i) * 32 + 16, p.Y * 32 - 30, 8).Scale = 1.4f;
                yield return 34;
            }
            Synth.Sfx(Music.roar);
            f.Shake = 50;
            yield return 50;
            Party.Set(Flag.SealsSet);
            p.Gone = true;
            Party.SetDone(p.Id);
            ((Cistern)f.Map).OpenDoor();
            Synth.Play(Music.treasure);
            yield return 40;
            yield return Tik("It smells of cold soup in there.", "Ahí dentro huele a sopa fría.", "Ça sent la soupe froide, là-dedans.");
            f.PlayMusic();
        }

        // ---- the Red Canyon
        public static IEnumerator<int> Idris(Field f)
        {
            if (!Party.Is(Flag.MetIdris)) {
                Party.Set(Flag.MetIdris);
                Party.Set(Flag.SeenCanyon);
                foreach (Npc n in f.Map.Npcs) if (n.Id == "idris") { n.Show(0); n.Face(f.Player); }
                yield return 30;
                yield return IdrisSays("People! Real ones! Wait, don't tell me. Two hunters and a... samovar?", "¡Gente! ¡De verdad! No, no me digáis. Dos cazadores y un... ¿samovar?",
                                       "Des gens ! Des vrais ! Attendez, ne dites rien. Deux chasseurs et un... samovar ?");
                yield return Tik("Knight.", "Caballero.", "Chevalier.");
                yield return IdrisSays("Idris, counter of stars. That's my tower up there. When your Lamp went out, the stars got so bright that the old Orrery woke up, decided I was a planet, and threw me out. The same night, something ate the canyon's beacon.", "Idris, contador de estrellas. Esa de ahí arriba es mi torre. Cuando se apagó vuestra Lámpara, las estrellas brillaron tanto que el viejo Planetario despertó, decidió que yo era un planeta y me echó. Esa misma noche, algo se comió el faro del cañón.",
                                       "Idris, compteur d'étoiles. C'est ma tour, là-haut. Quand votre Lampe s'est éteinte, les étoiles sont devenues si vives que le vieux Planétaire s'est réveillé, m'a pris pour une planète et m'a jeté dehors. La même nuit, quelque chose a mangé le phare du canyon.");
                yield return Noor("We need the Star Seal. Is it in there?", "Necesitamos el Sello Estelar. ¿Está ahí dentro?",
                                  "Il nous faut le Sceau de l'Étoile. Il est là-dedans ?");
                yield return IdrisSays("It's what makes the thing go round! Take it, please. Half the tower is flooded, mind you. There's a cork keel in a store room, if one of you can be a boat.", "¡Es lo que hace girar el cacharro! Lleváoslo, por favor. Ojo, media torre está inundada. En un almacén hay una quilla de corcho, por si alguno sabe hacer de barco.",
                                       "C'est lui qui fait tourner la machine ! Prenez-le, je vous en prie. Mais la moitié de la tour est inondée. Il y a une quille de liège dans une réserve, si l'un de vous veut bien être un bateau.");
                yield break;
            }
            if (!Party.Is(Flag.SealStar)) {
                yield return IdrisSays(Party.Is(Flag.Keel) ? "A floating samovar! Cross the flooded hall, then up the stairs. The fires on the top floor go in the order the sun does." : "The store room is behind a gate. It opens when something heavy stands on the plate. I used to use a student.",
                                       Party.Is(Flag.Keel) ? "¡Un samovar flotante! Cruzad la sala inundada y subid la escalera. Los fuegos de arriba van en el mismo orden que el sol." : "El almacén está tras una reja. Se abre cuando hay algo pesado sobre la placa. Yo usaba a un alumno.",
                                       Party.Is(Flag.Keel) ? "Un samovar flottant ! Traversez la salle inondée, puis montez. Les feux du dernier étage s'allument dans l'ordre du soleil." : "La réserve est derrière une grille. Elle s'ouvre quand quelque chose de lourd se pose sur la dalle. Avant, je prenais un étudiant.");
            } else if (!Party.Is(Flag.SealMoon)) {
                yield return IdrisSays("The beacon's burning, and I'm still not a planet! The Moon Seal? The reed people keep it, over the water. Swim west from the oasis and ask for Mother Ibis.", "¡El faro arde otra vez, y sigo sin ser un planeta! ¿El Sello Lunar? Lo guarda la gente de los juncos, al otro lado del agua. Nadad al oeste desde el oasis y preguntad por Madre Ibis.",
                                       "Le phare brûle, et je ne suis toujours pas une planète ! Le Sceau de la Lune ? Le peuple des roseaux le garde, de l'autre côté de l'eau. Nagez vers l'ouest depuis l'oasis et demandez Mère Ibis.");
            } else if (!Party.Is(Flag.SealSun)) {
                yield return IdrisSays("The Sun Seal went down with its king. His palace is under the dunes, west of the road. If you see thorns where no thorns should be, someone planted them.", "El Sello Solar se hundió con su rey. Su palacio está bajo las dunas, al oeste del camino. Si veis zarzas donde no debería haberlas, es que alguien las plantó.",
                                       "Le Sceau du Soleil a sombré avec son roi. Son palais est sous les dunes, à l'ouest de la route. Si vous voyez des épines là où il n'en faudrait pas, c'est qu'on les a plantées.");
            } else yield return IdrisSays("When the Lamp burns again I'll lose a third of my stars. Do it anyway.", "Cuando vuelva a arder la Lámpara perderé un tercio de mis estrellas. Hacedlo igual.",
                                          "Quand la Lampe brûlera de nouveau, je perdrai un tiers de mes étoiles. Faites-le quand même.");
        }

        public static IEnumerator<int> OrreryWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 20;
            Synth.Sfx(Music.switchon);
            yield return 40;
            yield return Dialog.Say(Tr("THE ORRERY", "EL PLANETARIO", "LE PLANÉTAIRE"), -1, Tr("COUNT: THREE NEW BODIES. ORBITS: UNTIDY. CORRECTING.", "RECUENTO: TRES CUERPOS NUEVOS. ÓRBITAS: DESORDENADAS. CORRIGIENDO.",
                                                            "DÉCOMPTE : TROIS NOUVEAUX CORPS. ORBITES : EN DÉSORDRE. CORRECTION."));
            yield return Tik("It is only clockwork! ...Tik takes that back.", "¡Si solo es un mecanismo de relojería! ...Tik retira lo dicho.",
                             "Ce n'est que de l'horlogerie ! ...Tik retire ce qu'il a dit.");
            f.StartFight(boss.Pack, false);
        }

        /// A guardian is beaten: its seal, and where to look for the next one.
        public static IEnumerator<int> SealWon(Field f, Flag seal)
        {
            yield return 30;
            IEnumerator<int> got = GetTool(f, seal);
            while (got.MoveNext()) yield return got.Current;
            Party.RestAll();
            if (seal == Flag.SealStar) {
                yield return Noor("Wait. Behind the eye, look: an ember! That's what woke it. The Shade has been hiding them.", "Esperad. Detrás del ojo, mirad: ¡una brasa! Eso fue lo que lo despertó. La Sombra las ha ido escondiendo.",
                                  "Attends. Derrière l'oeil, regarde : une braise ! C'est ça qui l'a réveillé. L'Ombre les a cachées.");
                yield return Ember(f, "The canyon's ember is found. Its beacon can burn again!", "Aparece la brasa del cañón. ¡Su faro puede volver a arder!",
                                   "La braise du canyon est retrouvée. Son phare peut brûler de nouveau !");
                yield return Noor("Look at the window. With no Lamp, you can see every star there is.", "Mira por la ventana. Sin la Lámpara se ven todas las estrellas que hay.",
                                  "Regarde par la fenêtre. Sans la Lampe, on voit toutes les étoiles qui existent.");
                yield return Tik("Smoke must like that. It is nice and dark.", "Al humo le gustará. Está bien oscuro.", "La fumée doit aimer ça. Il fait bien noir.");
                yield return Rafi("Next one. Idris will know where.", "A por el siguiente. Idris sabrá dónde.", "La suivante. Idris saura où.");
            } else if (seal == Flag.SealMoon) {
                yield return Ember(f, "In the pool, under the last coil, lies the ember of the Reed Sea!", "En el estanque, bajo el último anillo, ¡está la brasa del Mar de Juncos!",
                                   "Dans le bassin, sous le dernier anneau, repose la braise de la Mer de Roseaux !");
                yield return Noor("She wasn't guarding it from us. She was guarding us from what it opens.", "No lo protegía de nosotros. Nos protegía a nosotros de lo que abre.",
                                  "Elle ne le gardait pas contre nous. Elle nous gardait, nous, de ce qu'il ouvre.");
                yield return Rafi("One left. The Sun.", "Queda uno. El Sol.", "Plus qu'un. Le Soleil.");
            } else {
                yield return Ember(f, "In the King's cold hand is the ember of the dune folk. Zahir's people!", "En la mano fría del Rey está la brasa de la gente de las dunas. ¡La de Zahir!",
                                   "Dans la main froide du Roi se trouve la braise du peuple des dunes. Celui de Zahir !");
                yield return Rafi("A whole kingdom, so that one man would never have to see it get dark.", "Todo un reino, para que un solo hombre no tuviera que ver caer la noche.",
                                  "Tout un royaume, pour qu'un seul homme n'ait jamais à voir la nuit tomber.");
                IEnumerator<int> rest = Act2.SamiraRests(f);
                while (rest.MoveNext()) yield return rest.Current;
                yield return Noor("That's three. Back to the cistern, then. To the great door.", "Con este son tres. Volvamos a la cisterna, a la gran puerta.",
                                  "Et de trois. Retour à la citerne, donc. À la grande porte.");
            }
        }

        // an ember of one of the villages, found again
        static int Ember(Field f, string en, string es, string fr)
        {
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) f.Burst(Gfx.Ember, 2, f.Player.X + (i - 2) * 16, f.Player.Y - 40 - i % 2 * 12, 14);
            return Tell(en, es, fr);
        }

        // ---- the Reed Sea
        public static IEnumerator<int> MarshSeen()
        {
            Party.Set(Flag.SeenMarsh);
            yield return Wait.Fade;
            yield return Noor("The Reed Sea! I thought it was only in songs.", "¡El Mar de Juncos! Creía que solo existía en las canciones.",
                              "La Mer de Roseaux ! Je croyais qu'elle n'existait que dans les chansons.");
        }

        public static IEnumerator<int> Reedhaven(Field f, Npc n)
        {
            bool seal = Party.Is(Flag.SealMoon);
            switch (n.Id) {
            case "ibis":
                if (Party.Is(Flag.LampLit)) { yield return Ibis("We can see your Lamp from here again. The herons have started complaining about it. All is well.", "Desde aquí volvemos a ver vuestra Lámpara. Las garzas ya se quejan de ella. Todo va bien.",
                                                            "D'ici, on revoit votre Lampe. Les hérons ont déjà commencé à s'en plaindre. Tout va bien."); break; }
                if (!Party.Is(Flag.MetIbis)) {
                    Party.Set(Flag.MetIbis);
                    yield return Ibis("You came over the water on a tortoise. I've waited eighty years for something new to happen, and it's that.", "Habéis venido por el agua montados en una tortuga. Llevo ochenta años esperando que pase algo nuevo, y es eso.",
                                      "Vous avez passé l'eau sur une tortue. J'attends depuis quatre-vingts ans qu'il arrive quelque chose de nouveau, et c'est ça.");
                    yield return Noor("Mother Ibis? We're looking for the Moon Seal. We want to open the lampwrights' door.", "¿Madre Ibis? Buscamos el Sello Lunar. Queremos abrir la puerta de los lampareros.",
                                      "Mère Ibis ? Nous cherchons le Sceau de la Lune. Nous voulons ouvrir la porte des lampistes.");
                    yield return Ibis("Do you. My grandmother's grandmother was told: keep it, and never say why. So I'll tell you the part that slipped out.", "Conque sí. A la abuela de mi abuela le dijeron: guárdalo y no digas nunca por qué. Así que os contaré lo que se le escapó a alguien.",
                                      "Voyez-vous ça. On a dit à la grand-mère de ma grand-mère : garde-le, et ne dis jamais pourquoi. Alors je vais vous dire ce qui lui a échappé.");
                    yield return Ibis("Before the Great Lamp, every house had its own small light, and every night its own small dark. Nobody minded. Then someone wanted the dark gone altogether.", "Antes de la Gran Lámpara, cada casa tenía su lucecita, y cada noche su oscuridad pequeña. A nadie le molestaba. Luego alguien quiso acabar con toda la oscuridad.",
                                      "Avant la Grande Lampe, chaque maison avait sa petite lumière et, chaque nuit, son petit bout de noir. Ça ne gênait personne. Puis quelqu'un a voulu faire disparaître le noir pour de bon.");
                    yield return Rafi("And where did they put it?", "¿Y dónde la metieron?", "Et où l'ont-ils mis ?");
                    yield return Ibis("Clever boy. The shrine's in the north-west. Mind the Serpent: she's older than I am, and worse tempered.", "Chico listo. El santuario está al noroeste. Cuidado con la Sierpe: es más vieja que yo y tiene peor genio.",
                                      "Petit malin. Le sanctuaire est au nord-ouest. Gare au Serpent : elle est plus vieille que moi, et plus mal lunée.");
                } else if (!seal) yield return Ibis(Party.Is(Flag.Lens) ? "That lens belonged to the shrine's keepers. It makes a small light carry far. Show it to the crystals." : "The shrine is a place of water. If you find a glass in there that makes your spark sing, keep it.",
                                                    Party.Is(Flag.Lens) ? "Esa lente era de los guardianes del santuario. Hace que una luz pequeña llegue lejos. Enseñádsela a los cristales." : "El santuario es un lugar de agua. Si encontráis un cristal que haga cantar a vuestra chispa, quedáoslo.",
                                                    Party.Is(Flag.Lens) ? "Cette lentille était aux gardiens du sanctuaire. Elle porte loin une petite lumière. Montrez-la aux cristaux." : "Le sanctuaire est un lieu d'eau. Si vous y trouvez un verre qui fait chanter votre étincelle, gardez-le.");
                else if (!Party.Is(Flag.SealSun)) yield return Ibis("Our lamps are lit! Did you see? The children won't go to bed. She let you have the seal too? Then be careful what you do with it, and be kind if you can.", "¡Nuestras lámparas arden! ¿Lo habéis visto? Los niños no quieren acostarse. ¿Y os dejó llevar el sello? Entonces cuidado con lo que hacéis, y sed amables si podéis.",
                                                            "Nos lampes sont allumées ! Vous avez vu ? Les enfants ne veulent plus aller au lit. Elle vous a laissé le sceau, aussi ? Alors prenez garde à ce que vous en ferez, et soyez bons si vous le pouvez.");
                else yield return Ibis("She let you have it? Then be careful what you do with it, and be kind if you can. It costs less than people think.", "¿Os lo ha dejado llevar? Entonces cuidado con lo que hacéis, y sed amables si podéis. Cuesta menos de lo que la gente cree.",
                                       "Elle vous l'a laissé ? Alors prenez garde à ce que vous en ferez, et soyez bons si vous le pouvez. Ça coûte moins cher qu'on ne croit.");
                break;
            case "fisher":
                yield return Dialog.Say(Tr("FISHER", "PESCADOR", "PÊCHEUR"), -1, Tr("Toads: hit them with lightning. Crocodiles: hit them with ice. Aunt Salma's cooking: you're on your own.", "A los sapos, rayos. A los cocodrilos, hielo. Con los guisos de la tía Salma, que cada cual se apañe.",
                                                            "Les crapauds : à la foudre. Les crocodiles : à la glace. La cuisine de tante Salma : débrouillez-vous."));
                break;
            case "fisher2":
                yield return Dialog.Say(Tr("FISHER", "PESCADOR", "PÊCHEUR"), -1, seal ? Tr("The water's gone quiet. I don't trust quiet water. But I like it.", "El agua se ha calmado. No me fío del agua en calma. Pero me gusta.",
                                                            "L'eau s'est calmée. Je me méfie de l'eau calme. Mais j'aime bien.") :
                    Tr("There are chests on the little islands. The crocodiles know that too.", "En los islotes hay cofres. Los cocodrilos también lo saben.",
                       "Il y a des coffres sur les petites îles. Les crocodiles le savent aussi."));
                break;
            case "cook":
                if (Party.Is(Flag.FigsAsked) && !Party.Is(Flag.FigsDone)) {
                    if (Party.Bag[(int)Item.Soup] > 0) { yield return Dialog.Say(Tr("AUNT SALMA", "TÍA SALMA", "TANTE SALMA"), -1, Tr("The fruit seller in Nurabad wants blue figs? Take this crate. He still owes me for the last one.", "¿El frutero de Nurabad quiere higos azules? Llevaos esta caja. Aún me debe la anterior.",
                                                            "Le marchand de fruits de Nurabad veut des figues bleues ? Prenez ce cageot. Il me doit encore le dernier.")); }
                    else yield return Dialog.Say(Tr("AUNT SALMA", "TÍA SALMA", "TANTE SALMA"), -1, Tr("Blue figs, for that old crook in Nurabad? Fine, take a crate. He still owes me for the last one.", "¿Higos azules para ese granuja de Nurabad? Bueno, llevaos una caja. Aún me debe la anterior.",
                                                            "Des figues bleues, pour ce vieux filou de Nurabad ? Soit, prenez un cageot. Il me doit encore le dernier."));
                    if (!Party.Is(Flag.Figs)) { Party.Set(Flag.Figs); Synth.Sfx(Music.coin); yield return Tell("You take a crate of blue figs for the fruit seller.", "Os lleváis una caja de higos azules para el frutero.",
                                                            "Vous prenez un cageot de figues bleues pour le marchand de fruits."); }
                    break;
                }
                yield return Dialog.Ask(Tr("AUNT SALMA", "TÍA SALMA", "TANTE SALMA"), -1, Tr("Lentil soup! Heals the whole party, and it's 50 rupees a pot for you.", "¡Sopa de lentejas! Cura a todo el grupo, y para vosotros son 50 rupias la olla.",
                                                            "Soupe aux lentilles ! Elle soigne tout le groupe, et pour vous c'est 50 roupies la marmite."), Tr("One, please", "Una, por favor", "Une, s'il vous plaît"), Tr("No, thanks", "No, gracias", "Non merci"));
                if (Dialog.Picked == 1) break;
                if (Party.Gold < 50) { Synth.Sfx(Music.buzz); yield return Dialog.Say(Tr("AUNT SALMA", "TÍA SALMA", "TANTE SALMA"), -1, Tr("Soup costs money, love. So do lentils.", "La sopa cuesta dinero, cielo. Y las lentejas también.",
                                                            "La soupe, ça se paie, mon chou. Les lentilles aussi.")); break; }
                Party.Gold -= 50;
                Party.EatSoup();
                Synth.Sfx(Music.heal);
                for (int i = 0; i < f.Walkers.Count; i++)
                    if (Party.Members[i].Hp > 0) f.Burst(Gfx.Heal, 4, f.Walkers[i].X, f.Walkers[i].Y, 8);
                yield return 32;
                yield return Tik("SOUP.", "SOPA.", "SOUPE.");
                break;
            }
        }

        public static IEnumerator<int> SerpentWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 16;
            Synth.Sfx(Music.splash);
            yield return 50;
            yield return Dialog.Say(Tr("THE SERPENT", "LA SIERPE", "LE SERPENT"), -1, Tr("Every hundred years, someone comes for the seal. They all say it is important.", "Cada cien años viene alguien por el sello. Todos dicen que es importante.",
                                                            "Tous les cent ans, quelqu'un vient pour le sceau. Tous disent que c'est important."));
            yield return Noor("It is. Everyone is in the dark. Your own reed folk too.", "Lo es. Todo el mundo está a oscuras. También tu gente de los juncos.",
                              "Ça l'est. Tout le monde est dans le noir. Ton peuple des roseaux aussi.");
            yield return Dialog.Say(Tr("THE SERPENT", "LA SIERPE", "LE SERPENT"), -1, Tr("So is the thing behind the door. Nobody ever comes about that. Show me you can carry what you are asking for.", "También lo que hay tras la puerta. Nadie viene nunca por eso. Demostradme que podéis cargar con lo que pedís.",
                                                            "Ce qui est derrière la porte aussi. Personne ne vient jamais pour cela. Montrez-moi que vous pouvez porter ce que vous demandez."));
            f.StartFight(boss.Pack, false);
        }

        // ---- the buried palace
        public static IEnumerator<int> PalaceSeen()
        {
            Party.Set(Flag.SeenPalace);
            yield return Wait.Fade;
            yield return Rafi("All this was under our feet, and I used to race camels on top of it.", "Todo esto estaba bajo nuestros pies, y yo hacía carreras de camellos encima.",
                              "Tout ça était sous nos pieds, et moi, je faisais des courses de chameaux par-dessus.");
            yield return Noor("It's hot. Underground, at night. Nothing should be hot here.", "Hace calor. Bajo tierra y de noche. Aquí nada debería estar caliente.",
                              "Il fait chaud. Sous terre, la nuit. Rien ne devrait être chaud, ici.");
        }

        public static IEnumerator<int> Samira(Field f)
        {
            if (!Party.Is(Flag.MetSamira)) {
                Party.Set(Flag.MetSamira);
                yield return Wait.Fade;
                foreach (Npc n in f.Map.Npcs) {
                    if (n.Id != "samira") continue;
                    f.Player.WalkTo(f.Player.X, f.Player.Y - 30, 2);
                    yield return Wait.Walk;
                    n.X = f.Player.X + 100; n.Y = f.Player.Y - 10;
                    f.Burst(Gfx.Heal, 4, n.X, n.Y, 8);
                    Synth.Sfx(Music.light);
                    n.WalkTo(f.Player.X + 36, f.Player.Y, 1);
                    yield return Wait.Walk;
                }
                yield return SamiraSays("Is that... number seven? You kept your wick dry!", "¿Eres... el número siete? ¡Has mantenido seca la mecha!",
                                        "Mais c'est... numéro sept ? Tu as gardé ta mèche au sec !");
                yield return Tik("Samira! Tik's lampwright! You are... very see-through.", "¡Samira! ¡La lamparera de Tik! Estás... muy transparente.",
                                 "Samira ! La lampiste de Tik ! Tu es... très transparente.");
                yield return SamiraSays("I'm very dead, dear. I stayed to tell somebody something, and nobody came. The King wanted a day without evening. We built him the Great Lamp.", "Estoy muy muerta, cielo. Me quedé para contarle algo a alguien, y no vino nadie. El Rey quería un día sin atardecer. Le hicimos la Gran Lámpara.",
                                        "Je suis très morte, mon grand. Je suis restée pour dire quelque chose à quelqu'un, et personne n'est venu. Le Roi voulait un jour sans soir. Nous lui avons bâti la Grande Lampe.");
                yield return SamiraSays("But light has to come from somewhere. We swept up every little warmth in the desert. And what we'd taken it from was still there, after. Cold. And awake.", "Pero la luz tiene que salir de algún sitio. Barrimos todo el calor del desierto, hasta el último poquito. Y aquello a lo que se lo quitamos seguía allí, después. Frío. Y despierto.",
                                        "Mais la lumière doit bien venir de quelque part. Nous avons balayé toutes les petites chaleurs du désert. Et ce à quoi nous les avions prises était encore là, après. Froid. Et éveillé.");
                yield return Noor("The Shade.", "La Sombra.", "L'Ombre.");
                yield return SamiraSays("We were ashamed, so we locked it up and called it a monster. If you get to that door, do one thing for me: don't leave it in the dark again.", "Nos dio vergüenza, así que la encerramos y la llamamos monstruo. Si llegáis a esa puerta, haced una cosa por mí: no volváis a dejarla a oscuras.",
                                        "Nous avions honte, alors nous l'avons enfermée et traitée de monstre. Si vous arrivez à cette porte, faites une chose pour moi : ne la laissez pas dans le noir une fois de plus.");
                if (Party.All[1].Weapon < Items.SamirasRod) {
                    yield return SamiraSays("And you, keeper: that rod's a toy. Take mine.", "Y tú, guardiana: esa vara es de juguete. Toma la mía.",
                                            "Et toi, gardienne : ce bâton est un jouet. Prends le mien.");
                    Party.All[1].Weapon = Items.SamirasRod;
                    Synth.Play(Music.tool);
                    yield return Tell("Noor now has Samira's Rod!", "¡Noor empuña la Vara de Samira!", "Noor a maintenant le Bâton de Samira !");
                    f.PlayMusic();
                }
                yield break;
            }
            if (!Party.Is(Flag.SealSun)) yield return SamiraSays("The King is past the four lamps. He still thinks it's noon. He isn't wicked, he just never learned to go to bed.", "El Rey está más allá de las cuatro lámparas. Aún cree que es mediodía. No es malvado, es que nunca aprendió a irse a dormir.",
                                                            "Le Roi est au-delà des quatre lampes. Il croit encore qu'il est midi. Il n'est pas méchant, il n'a juste jamais appris à aller se coucher.");
            else yield return SamiraSays("It's getting cool in here at last. Thank you. Number seven? Look after them.", "Por fin refresca aquí dentro. Gracias. ¿Número siete? Cuida de ellos.",
                                         "Il commence enfin à faire frais, ici. Merci. Numéro sept ? Veille sur eux.");
        }

        public static IEnumerator<int> KingWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 20;
            Synth.Sfx(Music.burn);
            yield return 40;
            yield return Dialog.Say(Tr("THE SUN KING", "EL REY SOL", "LE ROI SOLEIL"), -1, Tr("Who opened the shutters? It is noon. It is always noon. I decreed it.", "¿Quién ha abierto los postigos? Es mediodía. Siempre es mediodía. Lo decreté yo.",
                                                            "Qui a ouvert les volets ? Il est midi. Il est toujours midi. Je l'ai décrété."));
            yield return Rafi("Majesty, it's been night for nine hundred years.", "Majestad, hace novecientos años que es de noche.", "Majesté, il fait nuit depuis neuf cents ans.");
            yield return Dialog.Say(Tr("THE SUN KING", "EL REY SOL", "LE ROI SOLEIL"), -1, Tr("Then you are the evening. I SENT THE EVENING AWAY.", "Entonces vosotros sois el atardecer. ¡YO EXPULSÉ AL ATARDECER!", "Alors c'est vous, le soir. J'AI CHASSÉ LE SOIR."));
            f.StartFight(boss.Pack, false);
        }

        // ---- the dunes: Zahir again
        public static IEnumerator<int> ZahirSulks()
        {
            yield return Zahir("Ow. You've got the key, you've got my pride. The cistern's south, go and bother somebody else.", "Ay. Ya tenéis la llave y tenéis mi orgullo. La cisterna está al sur, id a molestar a otro.",
                               "Aïe. Vous avez la clé, vous avez ma fierté. La citerne est au sud, allez embêter quelqu'un d'autre.");
        }

        public static IEnumerator<int> ZahirsTent(Field f)
        {
            if (!Party.Is(Flag.MetZahir)) {
                Party.Set(Flag.MetZahir);
                yield return Zahir("Don't hit me! I'm honest now. Well. I sell things, and some of them are mine.", "¡No me pegues! Ahora soy honrado. Bueno. Vendo cosas, y algunas son mías.",
                                   "Ne me frappez pas ! Je suis honnête, maintenant. Enfin. Je vends des choses, et certaines sont à moi.");
                yield return Rafi("You're a merchant?", "¿Eres mercader?", "Tu es marchand ?");
                yield return Zahir("The finest steel in the dunes, at prices that will make you cry. It's just like banditry, but people say thank you!", "El mejor acero de las dunas, a precios de llorar. ¡Es igual que ser bandido, pero la gente te da las gracias!",
                                   "Le meilleur acier des dunes, à des prix à pleurer. C'est comme le brigandage, sauf que les gens disent merci !");
            }
            if (Party.Is(Flag.SealSun) && !Party.Is(Flag.ZahirsEmber)) {
                Party.Set(Flag.ZahirsEmber);
                yield return Rafi("This is yours. We promised.", "Esto es vuestro. Lo prometimos.", "C'est à vous. On avait promis.");
                yield return Zahir("Our ember! I'm not crying. It's the smoke. ...Take these, and don't tell anybody I gave something away.", "¡Nuestra brasa! No estoy llorando. Es el humo. ...Tomad esto, y no le digáis a nadie que he regalado algo.",
                                   "Notre braise ! Je ne pleure pas. C'est la fumée. ...Prenez ça, et ne dites à personne que j'ai fait un cadeau.");
                Party.Bag[(int)Item.Honey] += 3;
                Party.Bag[(int)Item.Ash] += 2;
                Synth.Sfx(Music.coin);
                yield return Tell("You get 3 Royal Honey and 2 Phoenix Ash!", "¡Recibís 3 de Jalea Real y 2 de Ceniza Fénix!",
                                  "Vous recevez 3 Miels Royaux et 2 Cendres Phénix !");
            }
            yield return Dialog.Ask("ZAHIR", PZahir, Tr("Looking, or buying?", "¿Mirando o comprando?", "On regarde, ou on achète ?"), Tr("Show me", "A ver", "Montrez-moi"), Tr("Goodbye", "Adiós", "Au revoir"));
            if (Dialog.Picked == 0) {
                Game.Current = new ShopMenu(f, Tr("Zahir's Honest Goods", "Géneros Honrados de Zahir", "Zahir, Articles Honnêtes"), 5);
                yield return 2;
                yield return Zahir("No refunds. Old habits.", "No se admiten devoluciones. Viejas costumbres.", "Ni repris, ni échangé. Vieille habitude.");
            }
        }

        // ---- the whistle
        static readonly string[] places = { "town", "dunes", "canyon", "marsh", "wilds", "qamar", "marsa" };
        public static IEnumerator<int> Whistle(Field f)
        {
            if (f.Map.Indoors || f.Map.Dungeon >= 0 || f.Map is Cistern || f.Map is Deep || f.Afloat) {
                Synth.Sfx(Music.buzz);
                yield return Tell("No camel is going to come in here.", "Aquí no va a entrar ningún camello.", "Aucun chameau ne viendra ici.");
                yield break;
            }
            var names = new List<string>();
            var where = new List<string>();
            foreach (string p in places) {
                if (p == f.Map.Name || (p == "canyon" && !Party.Is(Flag.SeenCanyon)) || (p == "marsh" && !Party.Is(Flag.SeenMarsh)) || (p == "wilds" && !Party.Is(Flag.MetBashir)) || (p == "qamar" && !Party.Is(Flag.SeenQamar)) || (p == "marsa" && !Party.Is(Flag.SeenMarsa))) continue;
                where.Add(p);
                names.Add(p == "town" ? "Nurabad" : p == "dunes" ? Tr("The oasis", "El oasis", "L'oasis") : p == "canyon" ? Tr("Idris's camp", "El campamento de Idris", "Le camp d'Idris") : p == "marsa" ? "Marsa" : p == "wilds" ? Tr("Bashir's forge", "La fragua de Bashir", "La forge de Bashir") : p == "qamar" ? "Qamar" : Tr("The Reed Sea", "El Mar de Juncos", "La Mer de Roseaux"));
            }
            names.Add(Tr("Stay here", "Quedarse", "Rester ici"));
            Synth.Sfx(Music.ready);
            yield return Dialog.Ask(null, -1, Tr("Duchess comes trotting up, looking as if it was her idea. Where to?", "Duquesa llega al trote, como si la idea hubiera sido suya. ¿Adónde?",
                                                 "Duchesse arrive au trot, l'air de dire que c'était son idée. On va où ?"), names.ToArray());
            if (Dialog.Picked >= where.Count) yield break;
            string to = where[Dialog.Picked];
            Synth.Sfx(Music.run);
            Game.Blink(() => {
                switch (to) {
                case "town": f.Enter("town", 29, 12, Dir.Down); break;
                case "dunes": f.Enter("dunes", 18, 17, Dir.Down); break;
                case "canyon": f.Enter("canyon", 31, 21, Dir.Down); break;
                case "wilds": f.Enter("wilds", 45, 22, Dir.Up); break;
                case "marsa": f.Enter("marsa", 20, 13, Dir.Left); break;
                case "qamar": f.Enter("qamar", 24, 17, Dir.Up); break;
                default: f.Enter("marsh", 49, 22, Dir.Left); break;
                }
            });
            yield return Wait.Fade;
        }
    }
}
