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

        static int Rafi(string en, string es) => Dialog.Say("RAFI", PRafi, Tr(en, es));
        static int Noor(string en, string es) => Dialog.Say("NOOR", PNoor, Tr(en, es));
        static int Tik(string en, string es) => Dialog.Say("TIK", PTik, Tr(en, es));
        static int IdrisSays(string en, string es) => Dialog.Say("IDRIS", PIdris, Tr(en, es));
        static int Ibis(string en, string es) => Dialog.Say(Tr("MOTHER IBIS", "MADRE IBIS"), PIbis, Tr(en, es));
        static int SamiraSays(string en, string es) => Dialog.Say("SAMIRA", PSamira, Tr(en, es));
        static int Zahir(string en, string es) => Dialog.Say("ZAHIR", PZahir, Tr(en, es));
        static int Tell(string en, string es) => Dialog.Tell(Tr(en, es));

        // ---- the tools
        public static readonly Flag[] Tools = { Flag.KeyTaken, Flag.Ram, Flag.Keel, Flag.Lens, Flag.Whistle, Flag.CamelBell,
                                                Flag.SealStar, Flag.SealMoon, Flag.SealSun, Flag.StarIron, Flag.Axe, Flag.Heartwood, Flag.Wick };
        /// A tool's picture (Gfx.ToolIcon): the second act's come after the key, the date and the fig.
        public static int Icon(int i) => i < 9 ? i : 12 + i - 9;
        static readonly string[,] toolNames = {
            { "Bronze Key", "Ram's Head", "Cork Keel", "Sun Lens", "Bone Whistle", "Camel Bell", "Star Seal", "Moon Seal", "Sun Seal", "Star Iron", "Star-Iron Axe", "Heartwood", "The Wick" },
            { "Llave de Bronce", "Testuz", "Quilla de Corcho", "Lente Solar", "Silbato", "Cencerro", "Sello Estelar", "Sello Lunar", "Sello Solar", "Hierro Estelar", "Hacha Estelar", "Madera de Corazón", "La Mecha" },
        };
        static readonly string[,] toolHelp = {
            { "Opens the gate of the cistern, south in the dunes.", "Tik wears it. Face cracked rock and press A: no more rock.",
              "Tik floats! Walk into water and he carries everyone.", "Makes the spark of the rod (X) hot enough to burn thorns and wake crystals.",
              "The camel comes to it. Press A here, outdoors, to ride to a place you know.", "It has a name on it: Duchess. Somebody in town must miss it.",
              "One of the three seals of the lampwrights' door.", "One of the three seals of the lampwrights' door.", "One of the three seals of the lampwrights' door.",
              "A lump of iron that fell from the sky. Bashir the smith can make an axe of it.", "Forged by Bashir from star iron. It cuts heartwood, which nothing else will. Face it and press A.",
              "One branch from the oldest tree in the Whisperwood. It is warm, and it smells of summer.",
              "The last thread of lampflax, spun from light by Rafi's own hand. It hums a little." },
            { "Abre la puerta de la cisterna, al sur de las dunas.", "Lo lleva Tik. Ponte ante una roca agrietada y pulsa A: adiós, roca.",
              "¡Tik flota! Entra en el agua y os lleva a todos.", "La chispa de la vara (X) quema zarzas y despierta cristales.",
              "Acude el camello. Pulsa A aquí, al aire libre, para ir a un lugar conocido.", "Lleva un nombre: Duquesa. Alguien en el pueblo lo echará de menos.",
              "Uno de los tres sellos de la puerta de los lampareros.", "Uno de los tres sellos de la puerta de los lampareros.", "Uno de los tres sellos de la puerta de los lampareros.",
              "Un trozo de hierro caído del cielo. Bashir el herrero puede hacer un hacha con él.", "Forjada por Bashir con hierro estelar. Corta la madera de corazón, que nada más corta. Ponte delante y pulsa A.",
              "Una rama del árbol más viejo del Bosque Susurrante. Está tibia y huele a verano.",
              "El último hilo de lino de lámpara, hilado con luz por la mano de Rafi. Tararea un poco." },
        };
        public static string ToolName(int i) => toolNames[Es ? 1 : 0, i];
        public static string ToolHelp(int i) => toolHelp[Es ? 1 : 0, i];
        /// In the party's hands now: what was given away or used up is not on the page any more.
        public static bool HasTool(int i)
        {
            Flag t = Tools[i];
            return Party.Is(t) && !(t == Flag.CamelBell && Party.Is(Flag.BellGiven)) && !(t == Flag.StarIron && Party.Is(Flag.Axe)) &&
                   !(t == Flag.Heartwood && Party.Is(Flag.KindlingHome)) && !(t == Flag.Wick && Party.Is(Flag.WickHome)) && !(t >= Flag.SealStar && t <= Flag.SealSun && Party.Is(Flag.SealsSet));
        }

        /// What to do next, for the Tools page.
        public static string Hint()
        {
            if (Party.Is(Flag.LampFailed)) {
                if (!Party.Is(Flag.SamiraJoined)) return Tr("Wake Samira. She lies in the lampwrights' graveyard, in the dunes: past the cistern, then south-east.", "Despierta a Samira. Está en el cementerio de los lampareros, en las dunas: pasada la cisterna, al sureste.");
                if (!Party.Is(Flag.MetBashir)) return Tr("Bashir the smith: the road to the wilds starts at the Bone Yard, in the far south-east of the Red Canyon.", "Bashir el herrero: el camino a las tierras salvajes sale del Osario, al sureste del Cañón Rojo.");
                if (!Party.Is(Flag.StarIron)) return Party.Is(Flag.MineOpen) ? Tr("Star iron: three floors down in the Ironroot Mine, past whatever guards the vein.", "Hierro estelar: tres pisos abajo en la Mina de Raíz de Hierro, pasado lo que guarda la veta.") :
                    Tr("Star iron: the old mine, at the top of the Ironroot Hills, north of the wilds. Samira can open it.", "Hierro estelar: la vieja mina, en lo alto de las Colinas de Raíz de Hierro, al norte. Samira puede abrirla.");
                if (!Party.Is(Flag.Axe)) return Tr("Take the star iron to Bashir's forge, in the east of the wilds.", "Llevad el hierro estelar a la fragua de Bashir, al este de las tierras salvajes.");
                if (!Party.Is(Flag.Heartwood) && Party.Is(Flag.RootYielded)) return Tr("The oldest tree holds a bough down for you. Face it and press A.", "El árbol más viejo os tiende una rama. Ponte delante y pulsa A.");
                if (!Party.Is(Flag.Heartwood)) return !Party.Is(Flag.SeenWood) ? Tr("Heartwood: the Whisperwood lies south of the Reed Sea, past its south-west island.", "Madera de corazón: el Bosque Susurrante está al sur del Mar de Juncos, pasada la isla del suroeste.") :
                    Tr("Heartwood: the oldest tree stands in the far south-east of the Whisperwood. Don't listen to the rest of them.", "Madera de corazón: el árbol más viejo está al sureste del Bosque Susurrante. No hagáis caso a los demás.");
                if (!Party.Is(Flag.KindlingHome)) return Tr("Take the heartwood home to Noor.", "Lleva la madera de corazón a casa, con Noor.");
                if (!Party.Is(Flag.SeenQamar)) return Tr("The wick is woven in Qamar. The salt road leads there: south from Bashir's yard in the wilds, then west.", "La mecha se teje en Qamar. El camino de la sal lleva allí: al sur desde el patio de Bashir, y luego al oeste.");
                if (!Party.Is(Flag.MetZaynab)) return Tr("Ask about lampflax in Qamar. An old weaver sits by the dry flax beds.", "Pregunta por el lino de lámpara en Qamar. Junto a los bancales secos hay una vieja tejedora.");
                if (!Party.Is(Flag.VeilBeaten)) return Tr("The House of Looms, north in Qamar. Its spools turn for a Magician, its knots give way to a Fighter. A road stone lets Rafi change.", "La Casa de los Telares, al norte de Qamar. Los carretes giran para un Mago, los nudos ceden ante un Luchador. En una piedra se cambia.");
                if (!Party.Is(Flag.Wick)) return Tr("Spin the wick at the great loom: as a Magician, wake the three spools in their order. The verse is on the stone.", "Hila la mecha en el gran telar: como Mago, despierta los tres carretes en su orden. El verso está en la piedra.");
                if (!Party.Is(Flag.WickHome)) return Tr("Take the wick home to Noor.", "Lleva la mecha a casa, con Noor.");
                return Tr("The oil. Samira says you already know who to ask. That part of the story is still to come.", "El aceite. Samira dice que ya sabéis a quién preguntar. Esa parte de la historia está por venir.");
            }
            if (!Party.Is(Flag.KeyTaken)) return Tr("Zahir camps in the east of the dunes. He has the key to the cistern.", "Zahir acampa al este de las dunas. Él tiene la llave de la cisterna.");
            if (!Party.Is(Flag.TikJoined)) return Tr("The cistern is at the south end of the road. Something sleeps in its west wing.", "La cisterna está al sur, donde acaba el camino. Algo duerme en su ala oeste.");
            if (!Party.Is(Flag.GateOpen)) return Tr("Light the three braziers of the cistern with the rod (X): west, east, and by the water.", "Enciende con la vara (X) los tres braseros de la cisterna: oeste, este y junto al agua.");
            if (!Party.Is(Flag.SawDoor) || !Party.Is(Flag.Ram)) return Tr("See what is behind the bronze gate, north in the cistern.", "Mira qué hay tras la puerta de bronce, al norte de la cisterna.");
            if (!Party.Is(Flag.SealStar)) return !Party.Is(Flag.SeenCanyon) ? Tr("Star Seal: break the cracked rocks at the east edge of the dunes.", "Sello Estelar: rompe las rocas agrietadas del borde este de las dunas.") :
                !Party.Is(Flag.Keel) ? Tr("Star Seal: the tower stands north-east in the Red Canyon.", "Sello Estelar: la torre está al noreste del Cañón Rojo.") :
                Tr("Star Seal: cross the flooded hall of the tower and go up.", "Sello Estelar: cruza la sala inundada de la torre y sube.");
            if (!Party.Is(Flag.SealMoon)) return !Party.Is(Flag.SeenMarsh) ? Tr("Moon Seal: let Tik swim west from the oasis in the dunes.", "Sello Lunar: deja que Tik nade hacia el oeste desde el oasis de las dunas.") :
                !Party.Is(Flag.Lens) ? Tr("Moon Seal: the shrine is in the north-west of the Reed Sea.", "Sello Lunar: el santuario está al noroeste del Mar de Juncos.") :
                Tr("Moon Seal: wake the shrine's crystals with the rod, and go down.", "Sello Lunar: despierta con la vara los cristales del santuario y baja.");
            if (!Party.Is(Flag.SealSun)) return !Party.Is(Flag.SeenPalace) ? Tr("Sun Seal: a ruin in the west of the dunes is overgrown with thorns. Burn them.", "Sello Solar: al oeste de las dunas hay una ruina cubierta de zarzas. Quémalas.") :
                Tr("Sun Seal: find the King at the bottom of the buried palace.", "Sello Solar: busca al Rey en el fondo del palacio enterrado.");
            if (!Party.Is(Flag.ShadeBeaten)) return Tr("Three seals! Back to the great door, north in the cistern.", "¡Tres sellos! De vuelta a la gran puerta, al norte de la cisterna.");
            return Tr("Take the ember home.", "Lleva la brasa a casa.");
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
            yield return Dialog.Tell((Es ? $"¡Consigues: {ToolName(i)}!" : $"You got the {ToolName(i)}!") + "\n" + ToolHelp(i));
            f.Held = -1;
            f.Player.Pose = -1;
            f.PlayMusic();
        }

        // ---- things one touches
        public static IEnumerator<int> Touch(Field f, Prop p)
        {
            switch (p.Kind) {
            case PropKind.Rock: return Smash(f, p);
            case PropKind.Thorn: return OneLine(Party.Is(Flag.Lens) ? Tr("Dry thorns. A spark from the rod (X) would do it.", "Zarzas secas. Bastará una chispa de la vara (X).") :
                Tr("Thorns as thick as a wrist, and green inside. An ordinary spark won't burn these.", "Zarzas gruesas como una muñeca, y verdes por dentro. Una chispa normal no las quema."));
            case PropKind.Lock: return Unlock(f, p);
            case PropKind.Gate: return OneLine(Tr("Bars, and no keyhole. Something else must open this.", "Barrotes, y ninguna cerradura. Esto se abre de otra manera."));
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
            if (!Party.Is(Flag.Ram)) { yield return Tell("The rock is cracked right through. One good knock would do it... a much harder one than you have.", "La roca está rajada de arriba abajo. Bastaría un buen golpe... mucho mejor que los tuyos."); yield break; }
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
            if (d < 0 || Party.Keys[d] == 0) { Synth.Sfx(Music.buzz); yield return Tell("Locked. The key must be somewhere near.", "Cerrada. La llave no andará lejos."); yield break; }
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
            yield return Tik("Tik is a boat! Tik has always suspected this.", "¡Tik es un barco! Tik siempre lo había sospechado.");
            yield return Noor("Nobody stand up.", "Que nadie se ponga de pie.");
        }

        // ---- the great door of the cistern
        public static IEnumerator<int> DoorSeen(Field f)
        {
            Party.Set(Flag.SawDoor);
            yield return Noor("The smoke went under there. I can feel the ember. It's right behind this door!", "El humo pasó por debajo. Siento la brasa. ¡Está justo detrás de esta puerta!");
            yield return Dialog.Say(Tr("SHADE", "SOMBRA"), PShade, Tr("Knock, knock, little wicks. You cannot. I know. I tried it from this side... for a thousand years.", "Llamad, llamad, mechitas. No podéis. Lo sé. Yo lo intenté desde este lado... durante mil años."));
            yield return Rafi("It was locked in there? Who locks up smoke?", "¿Estaba encerrada ahí? ¿Quién encierra humo?");
            yield return Tik("Lampwrights! Three seals on the door: Star, Moon, Sun. Smoke goes under doors. Knights do not.", "¡Los lampareros! Tres sellos en la puerta: Estrella, Luna y Sol. El humo pasa por debajo. Los caballeros, no.");
            yield return Tik("Tik remembers where! Star: the tower in the Red Canyon, east of the dunes. Rocks fell on the road. But Tik left his good head in that chest!", "¡Tik recuerda dónde! La Estrella, en la torre del Cañón Rojo, al este de las dunas. Cayeron rocas en el camino. ¡Pero Tik dejó su cabeza buena en ese cofre!");
            yield return Noor("...Your good head.", "...Tu cabeza buena.");
            yield return Tik("For rocks!", "¡Para las rocas!");
        }

        static IEnumerator<int> GreatDoor(Field f, Prop p)
        {
            if (Party.Seals < 3) {
                yield return Dialog.Tell(Es ? $"Tres huecos redondos: una estrella, una luna y un sol. Tenéis {Party.Seals} de los tres sellos." : $"Three round sockets: a star, a moon and a sun. You have {Party.Seals} of the three seals.");
                yield break;
            }
            yield return Noor("All three. Before we do this... Samira said they swept up every small light to make the great one. And what was left over was put behind this door.", "Los tres. Antes de seguir... Samira dijo que barrieron todas las luces pequeñas para hacer la grande. Y lo que sobró lo metieron tras esta puerta.");
            yield return Rafi("It still took the ember. The town's still dark.", "Aun así, se llevó la brasa. El pueblo sigue a oscuras.");
            yield return Noor("I know. I only want us to remember it when we're in there.", "Lo sé. Solo quiero que lo recordemos ahí dentro.");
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
            yield return Tik("It smells of cold soup in there.", "Ahí dentro huele a sopa fría.");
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
                yield return IdrisSays("People! Real ones! Wait, don't tell me. Two hunters and a... samovar?", "¡Gente! ¡De verdad! No, no me digáis. Dos cazadores y un... ¿samovar?");
                yield return Tik("Knight.", "Caballero.");
                yield return IdrisSays("Idris, counter of stars. That's my tower up there. When your Lamp went out, the stars got so bright that the old Orrery woke up, decided I was a planet, and threw me out. The same night, something ate the canyon's beacon.", "Idris, contador de estrellas. Esa de ahí arriba es mi torre. Cuando se apagó vuestra Lámpara, las estrellas brillaron tanto que el viejo Planetario despertó, decidió que yo era un planeta y me echó. Esa misma noche, algo se comió el faro del cañón.");
                yield return Noor("We need the Star Seal. Is it in there?", "Necesitamos el Sello Estelar. ¿Está ahí dentro?");
                yield return IdrisSays("It's what makes the thing go round! Take it, please. Half the tower is flooded, mind you. There's a cork keel in a store room, if one of you can be a boat.", "¡Es lo que hace girar el cacharro! Lleváoslo, por favor. Ojo, media torre está inundada. En un almacén hay una quilla de corcho, por si alguno sabe hacer de barco.");
                yield break;
            }
            if (!Party.Is(Flag.SealStar)) {
                yield return IdrisSays(Party.Is(Flag.Keel) ? "A floating samovar! Cross the flooded hall, then up the stairs. The fires on the top floor go in the order the sun does." : "The store room is behind a gate. It opens when something heavy stands on the plate. I used to use a student.",
                                       Party.Is(Flag.Keel) ? "¡Un samovar flotante! Cruzad la sala inundada y subid la escalera. Los fuegos de arriba van en el mismo orden que el sol." : "El almacén está tras una reja. Se abre cuando hay algo pesado sobre la placa. Yo usaba a un alumno.");
            } else if (!Party.Is(Flag.SealMoon)) {
                yield return IdrisSays("The beacon's burning, and I'm still not a planet! The Moon Seal? The reed people keep it, over the water. Swim west from the oasis and ask for Mother Ibis.", "¡El faro arde otra vez, y sigo sin ser un planeta! ¿El Sello Lunar? Lo guarda la gente de los juncos, al otro lado del agua. Nadad al oeste desde el oasis y preguntad por Madre Ibis.");
            } else if (!Party.Is(Flag.SealSun)) {
                yield return IdrisSays("The Sun Seal went down with its king. His palace is under the dunes, west of the road. If you see thorns where no thorns should be, someone planted them.", "El Sello Solar se hundió con su rey. Su palacio está bajo las dunas, al oeste del camino. Si veis zarzas donde no debería haberlas, es que alguien las plantó.");
            } else yield return IdrisSays("When the Lamp burns again I'll lose a third of my stars. Do it anyway.", "Cuando vuelva a arder la Lámpara perderé un tercio de mis estrellas. Hacedlo igual.");
        }

        public static IEnumerator<int> OrreryWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 20;
            Synth.Sfx(Music.switchon);
            yield return 40;
            yield return Dialog.Say(Tr("THE ORRERY", "EL PLANETARIO"), -1, Tr("COUNT: THREE NEW BODIES. ORBITS: UNTIDY. CORRECTING.", "RECUENTO: TRES CUERPOS NUEVOS. ÓRBITAS: DESORDENADAS. CORRIGIENDO."));
            yield return Tik("It is only clockwork! ...Tik takes that back.", "¡Si solo es un mecanismo de relojería! ...Tik retira lo dicho.");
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
                yield return Noor("Wait. Behind the eye, look: an ember! That's what woke it. The Shade has been hiding them.", "Esperad. Detrás del ojo, mirad: ¡una brasa! Eso fue lo que lo despertó. La Sombra las ha ido escondiendo.");
                yield return Ember(f, "The canyon's ember is found. Its beacon can burn again!", "Aparece la brasa del cañón. ¡Su faro puede volver a arder!");
                yield return Noor("Look at the window. With no Lamp, you can see every star there is.", "Mira por la ventana. Sin la Lámpara se ven todas las estrellas que hay.");
                yield return Tik("Smoke must like that. It is nice and dark.", "Al humo le gustará. Está bien oscuro.");
                yield return Rafi("Next one. Idris will know where.", "A por el siguiente. Idris sabrá dónde.");
            } else if (seal == Flag.SealMoon) {
                yield return Ember(f, "In the pool, under the last coil, lies the ember of the Reed Sea!", "En el estanque, bajo el último anillo, ¡está la brasa del Mar de Juncos!");
                yield return Noor("She wasn't guarding it from us. She was guarding us from what it opens.", "No lo protegía de nosotros. Nos protegía a nosotros de lo que abre.");
                yield return Rafi("One left. The Sun.", "Queda uno. El Sol.");
            } else {
                yield return Ember(f, "In the King's cold hand is the ember of the dune folk. Zahir's people!", "En la mano fría del Rey está la brasa de la gente de las dunas. ¡La de Zahir!");
                yield return Rafi("A whole kingdom, so that one man would never have to see it get dark.", "Todo un reino, para que un solo hombre no tuviera que ver caer la noche.");
                IEnumerator<int> rest = Act2.SamiraRests(f);
                while (rest.MoveNext()) yield return rest.Current;
                yield return Noor("That's three. Back to the cistern, then. To the great door.", "Con este son tres. Volvamos a la cisterna, a la gran puerta.");
            }
        }

        // an ember of one of the villages, found again
        static int Ember(Field f, string en, string es)
        {
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) f.Burst(Gfx.Ember, 2, f.Player.X + (i - 2) * 16, f.Player.Y - 40 - i % 2 * 12, 14);
            return Tell(en, es);
        }

        // ---- the Reed Sea
        public static IEnumerator<int> MarshSeen()
        {
            Party.Set(Flag.SeenMarsh);
            yield return Wait.Fade;
            yield return Noor("The Reed Sea! I thought it was only in songs.", "¡El Mar de Juncos! Creía que solo existía en las canciones.");
        }

        public static IEnumerator<int> Reedhaven(Field f, Npc n)
        {
            bool seal = Party.Is(Flag.SealMoon);
            switch (n.Id) {
            case "ibis":
                if (Party.Is(Flag.LampLit)) { yield return Ibis("We can see your Lamp from here again. The herons have started complaining about it. All is well.", "Desde aquí volvemos a ver vuestra Lámpara. Las garzas ya se quejan de ella. Todo va bien."); break; }
                if (!Party.Is(Flag.MetIbis)) {
                    Party.Set(Flag.MetIbis);
                    yield return Ibis("You came over the water on a tortoise. I've waited eighty years for something new to happen, and it's that.", "Habéis venido por el agua montados en una tortuga. Llevo ochenta años esperando que pase algo nuevo, y es eso.");
                    yield return Noor("Mother Ibis? We're looking for the Moon Seal. We want to open the lampwrights' door.", "¿Madre Ibis? Buscamos el Sello Lunar. Queremos abrir la puerta de los lampareros.");
                    yield return Ibis("Do you. My grandmother's grandmother was told: keep it, and never say why. So I'll tell you the part that slipped out.", "Conque sí. A la abuela de mi abuela le dijeron: guárdalo y no digas nunca por qué. Así que os contaré lo que se le escapó a alguien.");
                    yield return Ibis("Before the Great Lamp, every house had its own small light, and every night its own small dark. Nobody minded. Then someone wanted the dark gone altogether.", "Antes de la Gran Lámpara, cada casa tenía su lucecita, y cada noche su oscuridad pequeña. A nadie le molestaba. Luego alguien quiso acabar con toda la oscuridad.");
                    yield return Rafi("And where did they put it?", "¿Y dónde la metieron?");
                    yield return Ibis("Clever boy. The shrine's in the north-west. Mind the Serpent: she's older than I am, and worse tempered.", "Chico listo. El santuario está al noroeste. Cuidado con la Sierpe: es más vieja que yo y tiene peor genio.");
                } else if (!seal) yield return Ibis(Party.Is(Flag.Lens) ? "That lens belonged to the shrine's keepers. It makes a small light carry far. Show it to the crystals." : "The shrine is a place of water. If you find a glass in there that makes your spark sing, keep it.",
                                                    Party.Is(Flag.Lens) ? "Esa lente era de los guardianes del santuario. Hace que una luz pequeña llegue lejos. Enseñádsela a los cristales." : "El santuario es un lugar de agua. Si encontráis un cristal que haga cantar a vuestra chispa, quedáoslo.");
                else if (!Party.Is(Flag.SealSun)) yield return Ibis("Our lamps are lit! Did you see? The children won't go to bed. She let you have the seal too? Then be careful what you do with it, and be kind if you can.", "¡Nuestras lámparas arden! ¿Lo habéis visto? Los niños no quieren acostarse. ¿Y os dejó llevar el sello? Entonces cuidado con lo que hacéis, y sed amables si podéis.");
                else yield return Ibis("She let you have it? Then be careful what you do with it, and be kind if you can. It costs less than people think.", "¿Os lo ha dejado llevar? Entonces cuidado con lo que hacéis, y sed amables si podéis. Cuesta menos de lo que la gente cree.");
                break;
            case "fisher":
                yield return Dialog.Say(Tr("FISHER", "PESCADOR"), -1, Tr("Toads: hit them with lightning. Crocodiles: hit them with ice. Aunt Salma's cooking: you're on your own.", "A los sapos, rayos. A los cocodrilos, hielo. Con los guisos de la tía Salma, que cada cual se apañe."));
                break;
            case "fisher2":
                yield return Dialog.Say(Tr("FISHER", "PESCADOR"), -1, seal ? Tr("The water's gone quiet. I don't trust quiet water. But I like it.", "El agua se ha calmado. No me fío del agua en calma. Pero me gusta.") :
                    Tr("There are chests on the little islands. The crocodiles know that too.", "En los islotes hay cofres. Los cocodrilos también lo saben."));
                break;
            case "cook":
                if (Party.Is(Flag.FigsAsked) && !Party.Is(Flag.FigsDone)) {
                    if (Party.Bag[(int)Item.Soup] > 0) { yield return Dialog.Say(Tr("AUNT SALMA", "TÍA SALMA"), -1, Tr("The fruit seller in Nurabad wants blue figs? Take this crate. He still owes me for the last one.", "¿El frutero de Nurabad quiere higos azules? Llevaos esta caja. Aún me debe la anterior.")); }
                    else yield return Dialog.Say(Tr("AUNT SALMA", "TÍA SALMA"), -1, Tr("Blue figs, for that old crook in Nurabad? Fine, take a crate. He still owes me for the last one.", "¿Higos azules para ese granuja de Nurabad? Bueno, llevaos una caja. Aún me debe la anterior."));
                    if (!Party.Is(Flag.Figs)) { Party.Set(Flag.Figs); Synth.Sfx(Music.coin); yield return Tell("You take a crate of blue figs for the fruit seller.", "Os lleváis una caja de higos azules para el frutero."); }
                    break;
                }
                yield return Dialog.Ask(Tr("AUNT SALMA", "TÍA SALMA"), -1, Tr("Lentil soup! Heals the whole party, and it's 50 rupees a pot for you.", "¡Sopa de lentejas! Cura a todo el grupo, y para vosotros son 50 rupias la olla."), Tr("One, please", "Una, por favor"), Tr("No, thanks", "No, gracias"));
                if (Dialog.Picked == 1) break;
                if (Party.Gold < 50) { Synth.Sfx(Music.buzz); yield return Dialog.Say(Tr("AUNT SALMA", "TÍA SALMA"), -1, Tr("Soup costs money, love. So do lentils.", "La sopa cuesta dinero, cielo. Y las lentejas también.")); break; }
                Party.Gold -= 50;
                Party.Bag[(int)Item.Soup]++;
                Synth.Sfx(Music.coin);
                yield return Tik("SOUP.", "SOPA.");
                break;
            }
        }

        public static IEnumerator<int> SerpentWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 16;
            Synth.Sfx(Music.splash);
            yield return 50;
            yield return Dialog.Say(Tr("THE SERPENT", "LA SIERPE"), -1, Tr("Every hundred years, someone comes for the seal. They all say it is important.", "Cada cien años viene alguien por el sello. Todos dicen que es importante."));
            yield return Noor("It is. Everyone is in the dark. Your own reed folk too.", "Lo es. Todo el mundo está a oscuras. También tu gente de los juncos.");
            yield return Dialog.Say(Tr("THE SERPENT", "LA SIERPE"), -1, Tr("So is the thing behind the door. Nobody ever comes about that. Show me you can carry what you are asking for.", "También lo que hay tras la puerta. Nadie viene nunca por eso. Demostradme que podéis cargar con lo que pedís."));
            f.StartFight(boss.Pack, false);
        }

        // ---- the buried palace
        public static IEnumerator<int> PalaceSeen()
        {
            Party.Set(Flag.SeenPalace);
            yield return Wait.Fade;
            yield return Rafi("All this was under our feet, and I used to race camels on top of it.", "Todo esto estaba bajo nuestros pies, y yo hacía carreras de camellos encima.");
            yield return Noor("It's hot. Underground, at night. Nothing should be hot here.", "Hace calor. Bajo tierra y de noche. Aquí nada debería estar caliente.");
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
                yield return SamiraSays("Is that... number seven? You kept your wick dry!", "¿Eres... el número siete? ¡Has mantenido seca la mecha!");
                yield return Tik("Samira! Tik's lampwright! You are... very see-through.", "¡Samira! ¡La lamparera de Tik! Estás... muy transparente.");
                yield return SamiraSays("I'm very dead, dear. I stayed to tell somebody something, and nobody came. The King wanted a day without evening. We built him the Great Lamp.", "Estoy muy muerta, cielo. Me quedé para contarle algo a alguien, y no vino nadie. El Rey quería un día sin atardecer. Le hicimos la Gran Lámpara.");
                yield return SamiraSays("But light has to come from somewhere. We swept up every little warmth in the desert. And what we'd taken it from was still there, after. Cold. And awake.", "Pero la luz tiene que salir de algún sitio. Barrimos todo el calor del desierto, hasta el último poquito. Y aquello a lo que se lo quitamos seguía allí, después. Frío. Y despierto.");
                yield return Noor("The Shade.", "La Sombra.");
                yield return SamiraSays("We were ashamed, so we locked it up and called it a monster. If you get to that door, do one thing for me: don't leave it in the dark again.", "Nos dio vergüenza, así que la encerramos y la llamamos monstruo. Si llegáis a esa puerta, haced una cosa por mí: no volváis a dejarla a oscuras.");
                if (Party.All[1].Weapon < Items.SamirasRod) {
                    yield return SamiraSays("And you, keeper: that rod's a toy. Take mine.", "Y tú, guardiana: esa vara es de juguete. Toma la mía.");
                    Party.All[1].Weapon = Items.SamirasRod;
                    Synth.Play(Music.tool);
                    yield return Tell("Noor now has Samira's Rod!", "¡Noor empuña la Vara de Samira!");
                    f.PlayMusic();
                }
                yield break;
            }
            if (!Party.Is(Flag.SealSun)) yield return SamiraSays("The King is past the four lamps. He still thinks it's noon. He isn't wicked, he just never learned to go to bed.", "El Rey está más allá de las cuatro lámparas. Aún cree que es mediodía. No es malvado, es que nunca aprendió a irse a dormir.");
            else yield return SamiraSays("It's getting cool in here at last. Thank you. Number seven? Look after them.", "Por fin refresca aquí dentro. Gracias. ¿Número siete? Cuida de ellos.");
        }

        public static IEnumerator<int> KingWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 20;
            Synth.Sfx(Music.burn);
            yield return 40;
            yield return Dialog.Say(Tr("THE SUN KING", "EL REY SOL"), -1, Tr("Who opened the shutters? It is noon. It is always noon. I decreed it.", "¿Quién ha abierto los postigos? Es mediodía. Siempre es mediodía. Lo decreté yo."));
            yield return Rafi("Majesty, it's been night for nine hundred years.", "Majestad, hace novecientos años que es de noche.");
            yield return Dialog.Say(Tr("THE SUN KING", "EL REY SOL"), -1, Tr("Then you are the evening. I SENT THE EVENING AWAY.", "Entonces vosotros sois el atardecer. ¡YO EXPULSÉ AL ATARDECER!"));
            f.StartFight(boss.Pack, false);
        }

        // ---- the dunes: Zahir again
        public static IEnumerator<int> ZahirSulks()
        {
            yield return Zahir("Ow. You've got the key, you've got my pride. The cistern's south, go and bother somebody else.", "Ay. Ya tenéis la llave y tenéis mi orgullo. La cisterna está al sur, id a molestar a otro.");
        }

        public static IEnumerator<int> ZahirsTent(Field f)
        {
            if (!Party.Is(Flag.MetZahir)) {
                Party.Set(Flag.MetZahir);
                yield return Zahir("Don't hit me! I'm honest now. Well. I sell things, and some of them are mine.", "¡No me pegues! Ahora soy honrado. Bueno. Vendo cosas, y algunas son mías.");
                yield return Rafi("You're a merchant?", "¿Eres mercader?");
                yield return Zahir("The finest steel in the dunes, at prices that will make you cry. It's just like banditry, but people say thank you!", "El mejor acero de las dunas, a precios de llorar. ¡Es igual que ser bandido, pero la gente te da las gracias!");
            }
            if (Party.Is(Flag.SealSun) && !Party.Is(Flag.ZahirsEmber)) {
                Party.Set(Flag.ZahirsEmber);
                yield return Rafi("This is yours. We promised.", "Esto es vuestro. Lo prometimos.");
                yield return Zahir("Our ember! I'm not crying. It's the smoke. ...Take these, and don't tell anybody I gave something away.", "¡Nuestra brasa! No estoy llorando. Es el humo. ...Tomad esto, y no le digáis a nadie que he regalado algo.");
                Party.Bag[(int)Item.Honey] += 3;
                Party.Bag[(int)Item.Ash] += 2;
                Synth.Sfx(Music.coin);
                yield return Tell("You get 3 Royal Honey and 2 Phoenix Ash!", "¡Recibís 3 de Jalea Real y 2 de Ceniza Fénix!");
            }
            yield return Dialog.Ask("ZAHIR", PZahir, Tr("Looking, or buying?", "¿Mirando o comprando?"), Tr("Show me", "A ver"), Tr("Goodbye", "Adiós"));
            if (Dialog.Picked == 0) {
                Game.Current = new ShopMenu(f, Tr("Zahir's Honest Goods", "Géneros Honrados de Zahir"), 5);
                yield return 2;
                yield return Zahir("No refunds. Old habits.", "No se admiten devoluciones. Viejas costumbres.");
            }
        }

        // ---- the whistle
        static readonly string[] places = { "town", "dunes", "canyon", "marsh", "wilds", "qamar" };
        public static IEnumerator<int> Whistle(Field f)
        {
            if (f.Map.Indoors || f.Map.Dungeon >= 0 || f.Map is Cistern || f.Map is Deep || f.Afloat) {
                Synth.Sfx(Music.buzz);
                yield return Tell("No camel is going to come in here.", "Aquí no va a entrar ningún camello.");
                yield break;
            }
            var names = new List<string>();
            var where = new List<string>();
            foreach (string p in places) {
                if (p == f.Map.Name || (p == "canyon" && !Party.Is(Flag.SeenCanyon)) || (p == "marsh" && !Party.Is(Flag.SeenMarsh)) || (p == "wilds" && !Party.Is(Flag.MetBashir)) || (p == "qamar" && !Party.Is(Flag.SeenQamar))) continue;
                where.Add(p);
                names.Add(p == "town" ? "Nurabad" : p == "dunes" ? Tr("The oasis", "El oasis") : p == "canyon" ? Tr("Idris's camp", "El campamento de Idris") : p == "wilds" ? Tr("Bashir's forge", "La fragua de Bashir") : p == "qamar" ? "Qamar" : Tr("The Reed Sea", "El Mar de Juncos"));
            }
            names.Add(Tr("Stay here", "Quedarse"));
            Synth.Sfx(Music.ready);
            yield return Dialog.Ask(null, -1, Tr("Duchess comes trotting up, looking as if it was her idea. Where to?", "Duquesa llega al trote, como si la idea hubiera sido suya. ¿Adónde?"), names.ToArray());
            if (Dialog.Picked >= where.Count) yield break;
            string to = where[Dialog.Picked];
            Synth.Sfx(Music.run);
            Game.Blink(() => {
                switch (to) {
                case "town": f.Enter("town", 29, 12, Dir.Down); break;
                case "dunes": f.Enter("dunes", 18, 17, Dir.Down); break;
                case "canyon": f.Enter("canyon", 31, 21, Dir.Down); break;
                case "wilds": f.Enter("wilds", 45, 22, Dir.Up); break;
                case "qamar": f.Enter("qamar", 24, 17, Dir.Up); break;
                default: f.Enter("marsh", 49, 22, Dir.Left); break;
                }
            });
            yield return Wait.Fade;
        }
    }
}
