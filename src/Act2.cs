// Act2.cs -- the new act (make ACT2=1): the Lamp will not take the ember, Noor stays in Nurabad to keep it
// alive, Samira the lampwright joins, and the party goes east into the wilds, where Bashir the smith can
// forge an axe of star iron for the heartwood of the Whisperwood, if someone brings him the iron from the
// Ironroot Mine. For now the act ends there, with the axe: "to be continued".
// The normal cartridge has none of this (only the save format, the fourth hero and the flags, which are
// always there: Party.cs).
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
#if ACT2
    public static class Act2
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PSamira = 22;
        /// Samira's People row, as an Npc before she joins and as a walker after.
        public const int SamiraRow = Actor.NewRows + 2;

        static int Rafi(string en, string es) => Dialog.Say("RAFI", PRafi, Tr(en, es));
        static int Noor(string en, string es) => Dialog.Say("NOOR", PNoor, Tr(en, es));
        static int Tik(string en, string es) => Dialog.Say("TIK", PTik, Tr(en, es));
        static int Elder(string en, string es) => Dialog.Say(Tr("ELDER", "ANCIANO"), PElder, Tr(en, es));
        static int Samira(string en, string es) => Dialog.Say("SAMIRA", PSamira, Tr(en, es));
        static int Bashir(string en, string es) => Dialog.Say("BASHIR", -1, Tr(en, es));
        static int Tell(string en, string es) => Dialog.Tell(Tr(en, es));

        static Npc Find(Field f, string id)
        {
            foreach (Npc n in f.Map.Npcs) if (n.Id == id) return n;
            throw new InvalidOperationException("Nobody here is called " + id);
        }

        static Actor Walker(Field f, int row)
        {
            foreach (Actor a in f.Walkers) if (a.Row == row) return a;
            return f.Player;
        }

        // ---- Homecoming: the ember is home, and the Lamp will not take it
        public static IEnumerator<int> Homecoming(Field f, Town town)
        {
            Synth.StopMusic();
            yield return Wait.Fade;
            Npc elder = Find(f, "elder");
            f.Player.WalkTo(f.Player.X, f.Player.Y - 40, 1.5f);
            yield return Wait.Walk;
            elder.Face(f.Player);
            elder.Show(0);
            yield return 40;
            yield return Elder("You did it. You really did it! Quick, Noor, before I cry on it and put it out.", "Lo habéis logrado. ¡De verdad lo habéis logrado! Rápido, Noor, antes de que llore encima y la apague.");
            float lx = town.LampX * 32 + 48, ly = town.LampY * 32 + 60;
            for (int i = 0; i < 40; i++) {
                float p = i / 40f;
                f.Burst(Gfx.Ember, 2, f.Player.X + (lx - f.Player.X) * p, f.Player.Y - 40 + (ly - f.Player.Y) * p - (float)Math.Sin(p * 3.14) * 60, 2);
                yield return 2;
            }
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) f.Burst(Gfx.Fire, 4, lx + (i - 2) * 18, ly, 6 + i).Scale = 2;
            yield return 50;
            // it leaps up, and shrinks, and goes down into the bowl
            for (int i = 0; i < 3; i++) { f.Burst(Gfx.Fire, 4, lx, ly + 6, 4).Scale = 1.4f - i * 0.4f; yield return 24; }
            Synth.Sfx(Music.fail);
            for (int i = 0; i < 4; i++) { f.Burst(Gfx.Smoke, 4, lx + (i - 2) * 14, ly - 10, 5); yield return 8; }
            yield return 30;
            yield return Tell("The flame leaps up... shrinks... and sinks into the bowl, a red glow and no more.", "La llama se alza... se encoge... y se hunde en el cuenco: un brillo rojo y nada más.");
            yield return Noor("No, no, no. Come on, little one. You're home!", "No, no, no. Vamos, pequeña. ¡Estás en casa!");
            yield return Elder("What's wrong with it? It's the right ember. I'd know it anywhere.", "¿Qué le pasa? Es la brasa buena. La reconocería en cualquier parte.");
            yield return Noor("It was away from its lamp too long. It's cold at the heart, and the old wick has gone to ash. It's like lighting a candle with a memory.", "Ha estado demasiado tiempo lejos de su lámpara. Tiene el corazón frío, y la mecha vieja se ha hecho ceniza. Es como encender una vela con un recuerdo.");
            yield return Rafi("Then we get a new wick.", "Pues buscamos una mecha nueva.");
            yield return Elder("With what? Every scrap of wick and every drop of oil in Nurabad went to the village fires while the Lamp was dark, and to that little lamp of yours down in the deep. The store rooms are bare.", "¿Con qué? Cada trozo de mecha y cada gota de aceite de Nurabad se fueron en los fuegos de las aldeas mientras la Lámpara estaba apagada, y en esa lamparita vuestra de las profundidades. Los almacenes están vacíos.");
            yield return Elder("And the beasts are bolder every night. The farms east of here have put up fences of thorn. Fences! Against jackals!", "Y las bestias se atreven más cada noche. Las granjas del este han levantado cercas de espino. ¡Cercas! ¡Contra chacales!");
            // someone the party knows comes up the street, the way the dead do
            var sam = new Npc("samira", SamiraRow, f.Player.X + 120, f.Player.Y + 10, Dir.Left);
            f.Map.Npcs.Add(sam);
            f.Burst(Gfx.Heal, 4, sam.X, sam.Y, 8);
            Synth.Sfx(Music.light);
            sam.WalkTo(f.Player.X + 46, f.Player.Y, 1);
            yield return Wait.Walk;
            foreach (Actor a in f.Walkers) a.Face(sam);
            yield return Samira("Of course it won't take. You can't put an old ember on an empty bowl and shout at it.", "Pues claro que no prende. No se puede dejar una brasa vieja en un cuenco vacío y gritarle.");
            yield return Tik("Samira! You are out of the palace!", "¡Samira! ¡Has salido del palacio!");
            yield return Samira("The King went to bed at last. Somebody had to walk out of there, and it might as well be me. Number seven, you're dented.", "El Rey se fue a dormir por fin. Alguien tenía que salir de allí, y mejor yo que nadie. Número siete, estás abollado.");
            yield return Elder("Is she... is she a ghost? In my square?", "¿Es... es un fantasma? ¿En mi plaza?");
            yield return Samira("A lampwright, sir. I built that Lamp. Listen: a Great Lamp wants three things. A wick, kindling, and oil.", "Una lamparera, señor. Yo construí esa Lámpara. Escuchad: una Gran Lámpara pide tres cosas. Mecha, astillas y aceite.");
            yield return Samira("The first wick was lampflax, woven in Qamar, far away. The kindling was heartwood from the Whisperwood, and heartwood won't take a common blade.", "La primera mecha fue de lino de lámpara, tejido en Qamar, muy lejos. Las astillas, de madera de corazón del Bosque Susurrante, y esa madera no la corta una hoja cualquiera.");
            yield return Samira("Our axes were star iron, forged by the smiths of the wilds. There's still a smith out east. I can feel his forge from here. It's gone cold.", "Nuestras hachas eran de hierro estelar, forjadas por los herreros de las tierras salvajes. Aún queda uno, al este. Desde aquí noto su fragua. Se ha enfriado.");
            yield return Rafi("And the oil?", "¿Y el aceite?");
            yield return Samira("One thing at a time, dear. I'm dead, not in a hurry.", "Cada cosa a su tiempo, cielo. Estoy muerta, no tengo prisa.");
            yield return Noor("Someone has to keep the ember alive in the bowl until then. Breathe on it, feed it, never let it sleep. That's... what I trained for.", "Alguien tiene que mantener viva la brasa en el cuenco hasta entonces. Soplarle, alimentarla, no dejar que se duerma nunca. Para eso... me formé yo.");
            yield return Dialog.Ask("RAFI", PRafi, Tr("Noor...", "Noor..."), Tr("We'll be back soon.", "Volveremos pronto."), Tr("I'll miss you.", "Te echaré de menos."));
            if (Dialog.Picked == 0) yield return Noor("You'd better. Bring a good wick.", "Más os vale. Traed una buena mecha.");
            else yield return Noor("Don't. It'll put the ember out. ...Me too.", "No digas eso, que se me apaga la brasa. ...Yo también.");
            yield return Noor("Samira, this was always yours. I only borrowed it.", "Samira, esto siempre fue tuyo. Solo te lo tomé prestado.");
            yield return Samira("Keep... no. I'll want it now. Thank you, keeper.", "Quédate... no. Ahora me hará falta. Gracias, guardiana.");
            // Noor goes to the Lamp
            Actor nw = Walker(f, 1);
            var noor = new Npc("noor", 1, nw.X, nw.Y, Dir.Up);
            f.Map.Npcs.Add(noor);
            Party.Leave(1);
            Party.All[1].Weapon = Items.BestTier - 1;           // the Moonwater Rod: Samira's goes back to her
            f.Regroup(nw.X, nw.Y);
            noor.WalkTo(town.LampX * 32 + 48, (town.LampY + 5) * 32 + 28, 1.5f);
            Party.Set(Flag.NoorStays);
            yield return Tell("Noor stays in Nurabad to keep the ember alive.", "Noor se queda en Nurabad para mantener viva la brasa.");
            // Samira takes her place
            f.Map.Npcs.Remove(sam);
            Party.Join(3);
            JoinGear();
            f.Regroup(sam.X, sam.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Tell("Samira, lampwright of the first Lamp, has joined you!", "¡Samira, lamparera de la primera Lámpara, se une a ti!");
            Party.Set(Flag.SamiraJoined);
            Party.Set(Flag.LampFailed);
            yield return Elder("The east road goes to the wilds. Take it before the wolves do. And... be quick. That glow is all the light we have.", "El camino del este lleva a las tierras salvajes. Tomadlo antes que los lobos. Y... daos prisa. Ese brillo es toda la luz que nos queda.");
            f.PlayMusic();
#if T_HOMEACT2
            string who = "";
            foreach (Hero h in Party.Members) who += (who == "" ? "" : " ") + h.Name;
            bool open = false;
            foreach (Warp w in f.Map.Warps) if (w.To == "wilds" && Party.Is(w.Needs)) open = true;
            Debug.Stop($"homecoming: {who}, {(Party.Is(Flag.NoorStays) ? "Noor stays" : "Noor left?")}, the east road is {(open ? "open" : "shut")}");
#endif
        }

        /// Samira's rod, and a coat as good as Rafi's.
        public static void JoinGear()
        {
            Hero s = Party.All[3];
            s.Weapon = Items.BestTier;
            s.Armor = Math.Max(s.Armor, Party.All[0].Armor);
        }

        // ---- Nurabad, while the ember waits
        public static IEnumerator<int> Town(Field f, Npc n)
        {
            switch (n.Id) {
            case "noor":
                yield return Noor(Party.Is(Flag.Axe) ? "A star-iron axe! Then the Whisperwood is next. The ember's fine. It purrs when I talk to it." :
                                  Party.Is(Flag.StarIron) ? "Star iron? Let me see. ...It's warm. Things that fall from the sky usually are." :
                                  "It's still glowing. I sing to it, mostly. Tik's songs. Don't tell him.",
                                  Party.Is(Flag.Axe) ? "¡Un hacha de hierro estelar! Entonces ahora toca el Bosque Susurrante. La brasa está bien. Ronronea cuando le hablo." :
                                  Party.Is(Flag.StarIron) ? "¿Hierro estelar? A ver. ...Está tibio. Lo que cae del cielo suele estarlo." :
                                  "Sigue brillando. Le canto, sobre todo. Las canciones de Tik. No se lo digáis.");
                break;
            case "elder":
                yield return Elder(!Party.Is(Flag.MetBashir) ? "East, through the gap by the shop, then on into the wilds. Bashir the smith lives out there. If anyone can make an axe for heartwood, he can." :
                                   "Noor hasn't slept. Neither have I. Neither, I think, has the ember. Go on, we're fine.",
                                   !Party.Is(Flag.MetBashir) ? "Al este, por el hueco junto a la tienda, y luego hacia las tierras salvajes. Allí vive Bashir el herrero. Si alguien puede hacer un hacha para la madera de corazón, es él." :
                                   "Noor no ha dormido. Yo tampoco. Y creo que la brasa tampoco. Seguid, aquí estamos bien.");
                break;
            case "guard":
                yield return Dialog.Say(Tr("GUARD", "GUARDIA"), -1, Tr("Wolves on the east road, and bats out of the old mine. Our beasts never used to come to the walls.", "Lobos en el camino del este, y murciélagos de la vieja mina. Antes las bestias no llegaban a las murallas."));
                break;
            default:
                yield return Tell("Everyone in the square keeps looking at the Lamp, as if it might change its mind.", "Todos en la plaza miran la Lámpara una y otra vez, por si cambia de idea.");
                break;
            }
        }

        // ---- the wilds
        public static IEnumerator<int> WildsSeen()
        {
            Party.Set(Flag.SeenWilds);
            yield return Wait.Fade;
            yield return Samira("Oh, it's gone wild out here. There used to be farms. And roads. And people who waved.", "Ay, qué salvaje se ha vuelto esto. Antes había granjas. Y caminos. Y gente que saludaba.");
            yield return Tik("Tik hears wolves. Tik waves at them anyway.", "Tik oye lobos. Tik los saluda igualmente.");
        }

        public static IEnumerator<int> Bashir(Field f, Npc n)
        {
            if (!Party.Is(Flag.MetBashir)) {
                Party.Set(Flag.MetBashir);
                yield return Bashir("Visitors! Mind the... oh. A ghost. Mind the ghost.", "¡Visitas! Cuidado con el... ah. Un fantasma. Cuidado con el fantasma.");
                yield return Samira("Samira, of the lampwrights. You'll be Bashir, of the smiths. You have your grandmother's nose.", "Samira, de los lampareros. Tú serás Bashir, de los herreros. Tienes la nariz de tu abuela.");
                yield return Bashir("My great-great... never mind. What do the lampwrights want with a smith whose forge has gone out?", "Mi tatara... da igual. ¿Qué quieren los lampareros de un herrero al que se le ha apagado la fragua?");
                yield return Rafi("An axe for heartwood. For the Great Lamp.", "Un hacha para la madera de corazón. Para la Gran Lámpara.");
                yield return Bashir("Heartwood! Then it has to be star iron, and I have none. And no fire to work it, either. That forge was lit from your Lamp, like every hearth in Qasira.", "¡Madera de corazón! Entonces tiene que ser hierro estelar, y no me queda. Ni fuego para trabajarlo. Esa fragua se encendió con vuestra Lámpara, como todos los hogares de Qasira.");
                yield return Samira("Fire I can do. Stand back, dear.", "Fuego, eso sí sé hacerlo. Apártate, cielo.");
                Actor s = Walker(f, SamiraRow);
                s.Pose = Actor.Cast;
                var w = (Wilds)f.Map;
                float fx = w.FireX * 32 + 16, fy = w.FireY * 32 + 16;
                for (int i = 0; i < 20; i++) {
                    float p = i / 20f;
                    f.Burst(Gfx.Spark, 2, s.X + (fx - s.X) * p, s.Y - 20 + (fy - s.Y + 20) * p, 2);
                    yield return 2;
                }
                Synth.Sfx(Music.burn);
                for (int i = 0; i < 4; i++) f.Burst(Gfx.Fire, 4, fx + (i - 2) * 10, fy + 6, 5 + i).Scale = 1.5f;
                w.LightForge();
                Party.Set(Flag.ForgeLit);
                s.Pose = -1;
                yield return 40;
                yield return Bashir("Ha! Look at it go! ...All right, ghost, you've got your smith. Now get me star iron.", "¡Ja! ¡Mirad cómo arde! ...Muy bien, fantasma, ya tienes herrero. Ahora consígueme hierro estelar.");
                yield return Bashir("There's a vein of it in the Ironroot Mine, in the hill north of here. My family dug there for three hundred years. Then something moved into the deep end, and since the dark came, worse things have joined it.", "Hay una veta en la Mina de Raíz de Hierro, en la colina al norte. Mi familia excavó allí trescientos años. Luego algo se instaló en el fondo, y desde que llegó la oscuridad se le han unido cosas peores.");
                yield return Tik("Tik likes mines. Mines are like cisterns, but rude.", "A Tik le gustan las minas. Son como las cisternas, pero maleducadas.");
                yield break;
            }
            if (!Party.Is(Flag.StarIron)) {
                yield return Bashir("The mine's in the hill north of here. Mind the deep end. Whatever lives there has been guarding the vein since before my grandmother.", "La mina está en la colina, al norte. Cuidado con el fondo. Lo que vive allí guarda la veta desde antes de mi abuela.");
                yield break;
            }
            if (!Party.Is(Flag.Axe)) {
                yield return Bashir("Is that... it is! Star iron, and a good lump of it. Give it here. Don't watch, it makes me nervous.", "¿Eso es...? ¡Lo es! Hierro estelar, y un buen trozo. Dámelo. No miréis, que me pongo nervioso.");
                var w = (Wilds)f.Map;
                float fx = w.FireX * 32 + 16, fy = w.FireY * 32 + 16;
                n.WalkTo(fx - 30, fy + 30, 1.5f);
                yield return Wait.Walk;
                n.Dir = Dir.Right;
                Synth.StopMusic();
                for (int i = 0; i < 8; i++) {
                    n.Pose = Actor.Attack + Dir.Right;
                    Synth.Sfx(Music.smash);
                    f.Shake = 4;
                    for (int k = 0; k < 3; k++) f.Burst(Gfx.Spark, 2, fx + Game.Roll(30) - 15, fy + Game.Roll(16) - 8, 3);
                    yield return 10;
                    n.Pose = -1;
                    yield return 14;
                }
                f.Burst(Gfx.Smoke, 4, fx, fy, 6).Scale = 1.6f;
                Synth.Sfx(Music.ice);
                yield return 40;
                yield return Bashir("There. Quenched, sharpened, and it sings when you swing it. Don't let it hear you call it a hatchet.", "Ya está. Templada, afilada, y canta cuando la blandes. Que no os oiga llamarla hachuela.");
                IEnumerator<int> got = Quest.GetTool(f, Flag.Axe);
                while (got.MoveNext()) yield return got.Current;
                Party.Set(Flag.AxeForged);
                yield return Samira("Now the Whisperwood. And then Qamar, for the wick. And then the oil, which I'll tell you about when you're both sitting down.", "Ahora, el Bosque Susurrante. Después, Qamar, por la mecha. Y después, el aceite, que os contaré cuando estéis sentados.");
                yield return Rafi("Why sitting down?", "¿Por qué sentados?");
                yield return Samira("You'll see.", "Ya lo veréis.");
                yield return 30;
                yield return Tell("TO BE CONTINUED\nThe Whisperwood, the wick of Qamar, and the oil are the next part of the story.", "CONTINUARÁ\nEl Bosque Susurrante, la mecha de Qamar y el aceite son la siguiente parte de la historia.");
                Game.Go(new EndScene());
                yield return 600;
                yield break;
            }
            yield return Bashir("Swing it at heartwood, not at my door. The Whisperwood's north-west of here, past the old road.", "Úsala contra la madera de corazón, no contra mi puerta. El Bosque Susurrante está al noroeste, pasado el camino viejo.");
        }

        // ---- the Ironroot Mine
        public static IEnumerator<int> MineSeen()
        {
            Party.Set(Flag.SeenMine);
            yield return Wait.Fade;
            yield return Rafi("Pitch black. Even the torches look frightened.", "Negro como la pez. Hasta las antorchas parecen asustadas.");
            yield return Samira("Miners used to sing down here, so they'd know where everyone was. Nobody's singing now.", "Los mineros cantaban aquí abajo, para saber dónde estaba cada uno. Ahora nadie canta.");
        }

        public static IEnumerator<int> WardenWakes(Field f, Foe warden)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.smash);
            yield return 40;
            yield return Dialog.Say(Tr("THE IRON WARDEN", "EL GUARDIÁN DE HIERRO"), -1, Tr("THE VEIN IS CLOSED. THE MINERS HAVE GONE HOME. GO HOME.", "LA VETA ESTÁ CERRADA. LOS MINEROS SE HAN IDO A CASA. IDOS A CASA."));
            yield return Samira("It's one of ours. The lampwrights made wardens to keep the mines while the miners slept. Nobody ever told it to stop.", "Es de los nuestros. Los lampareros hicieron guardianes para vigilar las minas mientras los mineros dormían. Nadie le dijo nunca que parara.");
            yield return Tik("Tik will tell it. Gently.", "Tik se lo dirá. Con cariño.");
            f.StartFight(warden.Pack, false);
        }

        public static IEnumerator<int> WardenFalls(Field f)
        {
            Party.Set(Flag.WardenBeaten);
            yield return 30;
            yield return Samira("Rest now. Your shift is over.", "Descansa ya. Tu turno ha terminado.");
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) f.Burst(Gfx.Spark, 2, f.Player.X + (i - 2) * 16, f.Player.Y - 40 - i % 2 * 12, 10);
            IEnumerator<int> got = Quest.GetTool(f, Flag.StarIron);
            while (got.MoveNext()) yield return got.Current;
            Party.RestAll();
            yield return Rafi("It's heavier than it looks.", "Pesa más de lo que parece.");
            yield return Samira("Everything from the sky is. Back to Bashir.", "Todo lo que cae del cielo pesa. Volvamos con Bashir.");
        }
    }

    // ==================================================================== the wilds, east of Nurabad
    public class Wilds : Drawn
    {
        public Wilds() : base(10) { }
        public int FireX = 31, FireY = 17;      // the forge's fire pit

        protected override void Build()
        {
            Title = Tr("The Wilds", "Las Tierras Salvajes");
            Song = Music.canyon;
            Tint = 0xFFB09898;                  // darker than it used to be
            Size(56, 40, '"');
            Rect('^', 0, 0, 56, 5);             // the hill, and in it the mine
            Rect('^', 0, 37, 56, 3);
            Rect('.', 0, 18, 22, 3);            // the road from Nurabad
            Rect('.', 20, 12, 16, 12);          // Bashir's yard
            Rect('.', 33, 7, 3, 6);             // up to the mine
            Rect('.', 9, 9, 3, 9);              // the old road north-west, overgrown
            Rect('~', 40, 7, 3, 30);            // a stream
            Rect('-', 40, 18, 3, 3);            // its footbridge
            Rect('.', 43, 18, 6, 3);
            Blob('"', 48, 30, 6, 5);
            Blob('~', 49, 30, 2, 2);
            Blob('.', 14, 29, 6, 4);

            House(24, 12, 7, false, 3, -1);     // the smithy
            Put(T.STOVE, 32, 13, 1, 2, 0, 1);
            Put(Party.Is(Flag.ForgeLit) ? T.BRAZ_L : T.BRAZ, FireX, FireY);     // the forge's hearth, cold until Samira
            if (Party.Is(Flag.ForgeLit)) Lights.Add(new Light(FireX * 32 + 16, FireY * 32 + 10, 2.4f, 0xFF184880));
            Put(T.BARREL, 21, 13); Put(T.CRATE, 22, 13); Put(T.SACK, 34, 15); Put(T.CARTW, 21, 21, 2, 2, 1, 1);
            AddNpc("bashir", 7, 28, 17, Dir.Down);
            SaveLamp(23, 19, false);
            AddProp(PropKind.Post, 4, 17, 0).Text = Tr("WEST: Nurabad. NORTH: the Ironroot Mine. NORTH-WEST: the old road to the Whisperwood, if you can find it.",
                                                    "OESTE: Nurabad. NORTE: la Mina de Raíz de Hierro. NOROESTE: el camino viejo al Bosque Susurrante, si lo encontráis.");
            AddProp(PropKind.Post, 12, 12, 0).Text = Tr("The old road is grown shut with heartwood, harder than stone. Only an axe of star iron would cut it.",
                                                     "El camino viejo está cerrado por madera de corazón, más dura que la piedra. Solo un hacha de hierro estelar podría cortarla.");
            // the heartwood across the old road
            for (int i = 0; i < 6; i++) Put(T.MANGRO, 2 + i * 3, 6, 3, 3, 2, 0);
            Block(2, 7, 18, 2);
            Put(T.CAVE, 34, 6);
            Put(T.ROCK2, 45, 9, 2, 2, 1, 1); Put(T.ROCK2, 26, 31, 2, 2, 1, 1); Put(T.ROCK2, 6, 24, 2, 2, 1, 1);
            Flat(T.BONES, 47, 25, 2, 1); Flat(T.FLOWER, 18, 24, 1, 1); Flat(T.FLOWER, 36, 27, 1, 1);
            Scatter(T.ROCK, 37, 4, true);
            Unscatter(33, 7, 3, 6); Unscatter(0, 18, 49, 3); Unscatter(9, 9, 3, 9);     // the paths stay clear
            foreach (int at in new[] { 5 + 12 * 100, 16 + 15 * 100, 37 + 9 * 100, 45 + 15 * 100, 52 + 22 * 100, 31 + 33 * 100, 9 + 33 * 100, 22 + 28 * 100, 38 + 24 * 100, 3 + 28 * 100 }) {
                int x = at % 100, y = at / 100;
                Put(T.BUSH, x, y);
            }

            AddFoe(FoeKind.DuskWolf, 26, 8, 0); AddFoe(FoeKind.GloomBat, 6, 30, 0); AddFoe(FoeKind.CinderWisp, 46, 24, 0);
            AddFoe(FoeKind.DuskWolf, 18, 33, 0); AddFoe(FoeKind.GloomBat, 52, 15, 0);
            AddFoe(FoeKind.DuskWolf, 14, 27, 1); AddFoe(FoeKind.DuskWolf, 16, 28, 1); AddFoe(FoeKind.GloomBat, 15, 26, 1);
            AddFoe(FoeKind.CoalGolem, 30, 30, 2); AddFoe(FoeKind.DuskWolf, 32, 31, 2);
            AddFoe(FoeKind.CinderWisp, 48, 12, 3); AddFoe(FoeKind.CinderWisp, 50, 13, 3); AddFoe(FoeKind.DuskWolf, 49, 11, 3);
            AddFoe(FoeKind.DuskWolf, 50, 33, 4); AddFoe(FoeKind.DuskWolf, 52, 34, 4); AddFoe(FoeKind.DuskWolf, 47, 34, 4);
            Chest(0, 54, 8, (int)Item.Honey, 2);
            Chest(1, 53, 35, -1, 400);
            Chest(2, 3, 34, Loot.Date, 1);
            Chest(3, 44, 22, (int)Item.Leaf, 3);

            AddWarp(0, 18, 1, 3, "town", 42, 17, Dir.Left);
            AddWarp(34, 6, 1, 1, "mine", 17, 18, Dir.Up);
        }

        void Unscatter(int x, int y, int w, int h)
        {
            for (int j = y; j < y + h; j++)
                for (int i = x; i < x + w; i++)
                    if (Deco[j * W + i] == T.ROCK) { Deco[j * W + i] = -1; Solid[j * W + i] = false; }
        }

        // the mine's mouth is in the cliff's face, which Paint makes solid
        protected override void Painted() { Open(34, 6); }

        public void LightForge()
        {
            Deco[FireY * W + FireX] = T.BRAZ_L;
            Lights.Add(new Light(FireX * 32 + 16, FireY * 32 + 10, 2.4f, 0xFF184880));
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenWilds) ? null : Act2.WildsSeen();
        public override IEnumerator<int> Talk(Npc n) => Act2.Bashir(Field.Now, n);
    }

    /// The Ironroot Mine: a stone on a plate, a key, and a lock.
    public class Mine : Drawn
    {
        public Mine() : base(11) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The Ironroot Mine", "La Mina de Raíz de Hierro");
            Song = Music.cistern;
            Tint = 0xFFC0B0A8;
            Dungeon = 3;
            GateWhen = "o";
            Goods = new[] { Loot.Date, 1, (int)Item.Honey, 2, Loot.Key, 1 };
            Packs = new[] { FoeKind.OreSpider, FoeKind.CoalGolem, FoeKind.GloomBat, FoeKind.GloomBat, FoeKind.OreSpider };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "############t#########t############",
                "###########_____________###########",
                "###########_I___C>____I_###########",
                "###########_____________###########",
                "###########___1___1_____###########",
                "#################L#################",
                "######t##########l##########t######",
                "####_______####_____####_________##",
                "####__C____####_____####___o_____##",
                "####_____________________________##",
                "####_2__2__####_____####___B_____##",
                "####____2__####_____####_________##",
                "####_______####__*__####___G#######",
                "###############_____#######g#######",
                "###############__S__####_______####",
                "###############_____####___C___####",
                "###############_____####_______####",
                "###############__<__###############",
                "###################################",
            });
            Put(T.CARTW, 20, 9, 2, 2, 1, 1); Put(T.CRATE, 9, 9); Put(T.BARREL, 31, 16);
            Flat(T.CRACK, 18, 11, 1, 1); Flat(T.CRACK, 6, 13, 1, 1);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Iron sleeps under weight. The door to the ore room listens for a heavy step.\" Scratched under it: \"So does the gate. Use a rock, not Hamid.\"",
               "\"El hierro duerme bajo peso. La puerta del cuarto del mineral escucha un paso pesado.\" Rayado debajo: \"La reja también. Usad una piedra, no a Hamid.\"") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "mine2", 17, 22, Dir.Up);
            else AddWarp(x, y, 1, 1, "wilds", 34, 7, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenMine) ? null : Act2.MineSeen();
    }

    /// The deep end of the mine: three fires in their order, a key, and the Iron Warden.
    public class Mine2 : Drawn
    {
        public Mine2() : base(12) { }
        bool woke;

        protected override void Build()
        {
            Title = Tr("The Iron Vein", "La Veta de Hierro");
            Song = Music.cistern;
            Tint = 0xFFB8A8A0;
            Dungeon = 3;
            GateWhen = "b";
            LampOrder = new[] { 1, 3, 2 };
            Goods = new[] { Loot.Key, 1, (int)Item.Ash, 2 };
            Packs = new[] { FoeKind.CoalGolem, FoeKind.GloomBat, FoeKind.OreSpider, FoeKind.CinderWisp, FoeKind.OreSpider, FoeKind.OreSpider };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "###########t###########t###########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "##########_______________##########",
                "#################G#################",
                "#################g#################",
                "###########_____________###########",
                "###########_b____b____b_###########",
                "###########_____________###########",
                "###########___*_____S___###########",
                "###########_____________###########",
                "#################L#################",
                "#####t###########l#########t#######",
                "####________###_____###_________###",
                "####__1_____###__2__###____C____###",
                "####____________________________###",
                "####__1__C__###__2__###___3_3___###",
                "####________###_____###_________###",
                "###############__<__###############",
                "###################################",
            });
            Put(T.PILLAR, 11, 3, 1, 2, 1, 1); Put(T.PILLAR, 23, 3, 1, 2, 1, 1);
            Put(T.PILLAR, 11, 7, 1, 2, 1, 1); Put(T.PILLAR, 23, 7, 1, 2, 1, 1);
            Flat(T.CRACK, 16, 5, 1, 1); Flat(T.CRACK, 19, 7, 1, 1);
            if (!Party.Is(Flag.WardenBeaten)) AddFoe(FoeKind.IronWarden, 17, 6, 9);
            else Lights.Add(new Light(17 * 32 + 16, 6 * 32, 2.6f, 0xFF283850));
        }
        protected override string[] Tablets() => new[] {
            Tr("\"A smith lights the kiln with the left hand, then the right, and only then the heart.\"",
               "\"El herrero enciende el horno con la mano izquierda, luego la derecha, y solo después el corazón.\"") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "mine", 17, 5, Dir.Down); }

        // the Warden is in a Big picture, not a boss's: it speaks when the party comes into its hall
        public override IEnumerator<int> Step(Field f)
        {
            if (woke || Party.Is(Flag.WardenBeaten)) return null;
            foreach (Foe e in Foes)
                // only in its hall: from the fires below, the wall is between them
                if (e.Kind == FoeKind.IronWarden && !e.Dead && (int)(f.Player.Y - 4) / 32 <= 10 && e.Distance(f.Player) < 170) { woke = true; return Act2.WardenWakes(f, e); }
            return null;
        }
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Act2.WardenFalls(Field.Now) : base.PackDone(pack);
    }
#endif
}
