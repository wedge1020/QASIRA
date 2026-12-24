// Act2.cs -- the second act: the Lamp will not take the ember, and nobody left alive knows why. Noor stays in
// Nurabad to keep the ember alive; Rafi and Tik go to the lampwrights' graveyard and wake Samira, who built the
// Lamp. She joins them and says what it needs: wick, kindling and oil. For the kindling, heartwood, one needs an
// axe of star iron: Bashir the smith (the wilds, past the Red Canyon) forges it from the iron of the Ironroot Mine
// (the Ironroot Hills, north of the wilds; the lampwrights sealed it, and Samira opens it). The heartwood grows deep in
// the Whisperwood, across the land, south of the Reed Sea. When it is home the way goes on to Qamar, for the wick (Qamar.cs).
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Act2
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PSamira = 22;
        /// Samira's People row, as an Npc before she joins and as a walker after.
        public const int SamiraRow = Actor.NewRows + 2;

        static int Rafi(string en, string es, string fr) => Dialog.Say("RAFI", PRafi, Tr(en, es, fr));
        static int Noor(string en, string es, string fr) => Dialog.Say("NOOR", PNoor, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int Elder(string en, string es, string fr) => Dialog.Say(Tr("ELDER", "ANCIANO", "ANCIEN"), PElder, Tr(en, es, fr));
        static int Samira(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Bashir(string en, string es, string fr) => Dialog.Say("BASHIR", -1, Tr(en, es, fr));
        static int Tell(string en, string es, string fr) => Dialog.Tell(Tr(en, es, fr));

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

        // ---- the buried palace, when the King has gone to bed: Samira's watch is over (Quest.SealWon)
        public static IEnumerator<int> SamiraRests(Field f)
        {
            Npc sam = null;
            foreach (Npc n in f.Map.Npcs) if (n.Id == "samira") sam = n;
            if (sam == null) { sam = new Npc("samira", SamiraRow, 0, 0, Dir.Left); f.Map.Npcs.Add(sam); }
            sam.X = f.Player.X + 100; sam.Y = f.Player.Y + 4;
            f.Burst(Gfx.Heal, 4, sam.X, sam.Y, 8);
            Synth.Sfx(Music.light);
            sam.WalkTo(f.Player.X + 46, f.Player.Y, 1);
            yield return Wait.Walk;
            foreach (Actor a in f.Walkers) a.Face(sam);
            yield return Samira("He's gone to bed. Nine hundred years late, but he's gone.", "Se ha ido a la cama. Con novecientos años de retraso, pero se ha ido.",
                                "Il est allé se coucher. Avec neuf cents ans de retard, mais il y est allé.");
            yield return Tik("Then Samira is finished here! Samira can come with Tik!", "¡Entonces Samira ha terminado aquí! ¡Samira puede venir con Tik!",
                             "Alors Samira a fini, ici ! Samira peut venir avec Tik !");
            yield return Samira("Not this time, dear. I've stood watch since the day I died, and my feet hurt, and I haven't got any. I'm going to lie down with the others.", "Esta vez no, cielo. Llevo de guardia desde el día en que me morí. Me duelen los pies, y ni siquiera tengo. Me voy a acostar con los demás.",
                                "Pas cette fois, mon grand. Je monte la garde depuis le jour de ma mort, et j'ai mal aux pieds, et je n'en ai plus. Je vais m'étendre auprès des autres.");
            yield return Samira("The lampwrights' graveyard, in the dunes, south-east past the cistern. If that Lamp ever gives you trouble, come and wake me. I sleep heavily.", "En el cementerio de los lampareros, en las dunas, al sureste, pasada la cisterna. Si esa Lámpara os da guerra, venid a despertarme. Tengo el sueño pesado.",
                                "Le cimetière des lampistes, dans les dunes, au sud-est, passé la citerne. Si cette Lampe vous fait des misères, venez me réveiller. J'ai le sommeil lourd.");
            yield return Noor("Rest well, Samira.", "Que descanses, Samira.", "Repose-toi bien, Samira.");
            f.Burst(Gfx.Heal, 4, sam.X, sam.Y, 10);
            Synth.Sfx(Music.light);
            f.Map.Npcs.Remove(sam);
            Party.Set(Flag.SamiraRests);
            yield return 50;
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
            yield return Elder("You did it. You really did it! Quick, Noor, before I cry on it and put it out.", "Lo habéis logrado. ¡De verdad lo habéis logrado! Rápido, Noor, antes de que llore encima y la apague.",
                               "Vous avez réussi. Vous avez vraiment réussi ! Vite, Noor, avant que je pleure dessus et que je l'éteigne.");
            float lx = town.FlameX, ly = town.FlameY;
            f.LookUp = 200;                     // the whole Lamp, for once
            yield return 40;
            for (int i = 0; i < 40; i++) {
                float p = i / 40f;
                f.Burst(Gfx.Ember, 2, f.Player.X + (lx - f.Player.X) * p, f.Player.Y - 40 + (ly - f.Player.Y + 40) * p - (float)Math.Sin(p * 3.14) * 40, 2);
                yield return 2;
            }
            Synth.Sfx(Music.light);
            for (int i = 0; i < 4; i++) { f.Burst(Gfx.Fire, 4, lx, ly - 8, 5).Scale = 1.5f; yield return 12; }
            // it leaps up at the spout, and shrinks, and goes down into it
            for (int i = 0; i < 3; i++) { f.Burst(Gfx.Fire, 4, lx, ly - 6 + i * 3, 5).Scale = 1.1f - i * 0.35f; yield return 20; }
            Synth.Sfx(Music.fail);
            for (int i = 0; i < 4; i++) { f.Burst(Gfx.Smoke, 4, lx + i * 3 - 4, ly - 8 - i * 7, 5).Scale = 0.7f; yield return 8; }
            yield return 30;
            yield return Tell("The flame leaps up... shrinks... and sinks back into the spout, a red glow and no more.", "La llama se alza... se encoge... y se hunde en el pico de la lámpara: un brillo rojo y nada más.",
                              "La flamme bondit... rétrécit... et retombe dans le bec. Une lueur rouge, et rien de plus.");
            f.LookUp = 0;
            yield return Noor("No, no, no. Come on, little one. You're home!", "No, no, no. Vamos, pequeña. ¡Estás en casa!", "Non, non, non. Allez, ma petite. Tu es rentrée !");
            yield return Elder("What's wrong with it? It's the right ember. I'd know it anywhere.", "¿Qué le pasa? Es la brasa buena. La reconocería en cualquier parte.",
                               "Qu'est-ce qu'elle a ? C'est la bonne braise. Je la reconnaîtrais n'importe où.");
            yield return Noor("It was away from its lamp too long. It's cold at the heart, and the old wick has gone to ash. It's like lighting a candle with a memory.", "Ha estado demasiado tiempo lejos de su lámpara. Tiene el corazón frío, y la mecha vieja se ha hecho ceniza. Es como encender una vela con un recuerdo.",
                              "Elle est restée trop longtemps loin de sa lampe. Elle est froide au coeur, et la vieille mèche est en cendres. Autant allumer une bougie avec un souvenir.");
            yield return Rafi("Then we get a new wick.", "Pues buscamos una mecha nueva.", "Alors trouvons une nouvelle mèche.");
            yield return Elder("With what? Every scrap of wick and drop of oil we had went to the village fires, and to that little lamp of yours in the deep.", "¿Con qué? Toda la mecha y todo el aceite se fueron en los fuegos de las aldeas, y en esa lamparita vuestra de las profundidades.",
                               "Avec quoi ? Le moindre bout de mèche et la moindre goutte d'huile sont partis aux feux des villages, et à cette petite lampe que vous avez laissée au fond.");
            yield return Elder("And the beasts are bolder every night. The farms east of here have put up fences of thorn. Fences! Against jackals!", "Y las bestias se atreven más cada noche. Las granjas del este han levantado cercas de espino. ¡Cercas! ¡Contra chacales!",
                               "Et les bêtes s'enhardissent chaque nuit. Les fermes de l'est ont dressé des haies d'épines. Des haies ! Contre des chacals !");
            // who would know? somebody built it
            yield return Noor("The keepers' book has one page about it. It says KEEP IT LIT. Nobody ever wrote down how it was made.", "El libro de los guardianes le dedica una página. Dice: QUE NO SE APAGUE. Nadie apuntó nunca cómo se hizo.",
                              "Le livre des gardiens a une seule page là-dessus. Elle dit : GARDEZ-LA ALLUMÉE. Personne n'a jamais noté comment on l'avait faite.");
            yield return Rafi("Somebody knew. Somebody built it.", "Alguien lo sabía. Alguien la construyó.", "Quelqu'un le savait. Quelqu'un l'a construite.");
            Walker(f, 2).Show(0);
            yield return 30;
            yield return Tik("Tik knows who! Tik held the ladder!", "¡Tik sabe quién! ¡Tik sujetaba la escalera!", "Tik sait qui ! Tik tenait l'échelle !");
            yield return Noor("Samira!", "¡Samira!", "Samira !");
            yield return Elder("The Samira who built the Lamp? She'd be nine hundred years old by now.", "¿La Samira que construyó la Lámpara? Tendría ya novecientos años.",
                               "La Samira qui a bâti la Lampe ? Elle aurait neuf cents ans, à l'heure qu'il est.");
            yield return Rafi("She's dead. She's very nice about it.", "Está muerta. Lo lleva muy bien.", "Elle est morte. Elle le prend très bien.");
            if (Party.Is(Flag.SamiraRests)) yield return Tik("Samira said: if the Lamp gives trouble, wake Samira. This is trouble. She is in the lampwrights' graveyard, south-east in the dunes, past the cistern.", "Samira dijo: si la Lámpara da guerra, despertad a Samira. Esto es guerra. Está en el cementerio de los lampareros, al sureste de las dunas, pasada la cisterna.",
                                                            "Samira a dit : si la Lampe fait des misères, réveillez Samira. C'est une misère. Elle est au cimetière des lampistes, au sud-est des dunes, passé la citerne.");
            else yield return Tik("When the King went to bed, Samira went to lie down with the other lampwrights. Tik knows the place: south-east in the dunes, past the cistern.", "Cuando el Rey se acostó, Samira se fue a dormir con los demás lampareros. Tik conoce el sitio: al sureste de las dunas, pasada la cisterna.",
                                  "Quand le Roi est allé se coucher, Samira est allée s'étendre auprès des autres lampistes. Tik connaît l'endroit : au sud-est des dunes, passé la citerne.");
            yield return Elder("The old graveyard! My father told me never to light the lamps there. He never told me why. I'm starting to see a pattern with my father.", "¡El viejo cementerio! Mi padre me dijo que nunca encendiera sus lámparas. Nunca me dijo por qué. Empiezo a ver una costumbre en mi padre.",
                               "Le vieux cimetière ! Mon père m'a dit de ne jamais y allumer les lampes. Il ne m'a jamais dit pourquoi. Avec mon père, je commence à voir une tendance.");
            yield return Noor("Someone has to keep the ember alive in the bowl until then. Breathe on it, feed it, never let it sleep. That's... what I trained for.", "Alguien tiene que mantener viva la brasa hasta entonces. Soplarle, alimentarla, no dejar que se duerma. Para eso... me formé yo.",
                              "D'ici là, quelqu'un doit garder la braise en vie dans la coupe. Souffler dessus, la nourrir, ne jamais la laisser dormir. C'est... ce que j'ai appris à faire.");
            yield return Dialog.Ask("RAFI", PRafi, Tr("Noor...", "Noor...", "Noor..."), Tr("We'll be back soon.", "Volveremos pronto.", "On revient vite."), Tr("I'll miss you.", "Te echaré de menos.", "Tu vas me manquer."));
            if (Dialog.Picked == 0) yield return Noor("You'd better. Bring a good wick.", "Más os vale. Traed una buena mecha.", "Vous avez intérêt. Rapportez une bonne mèche.");
            else yield return Noor("Don't. It'll put the ember out. ...Me too.", "No digas eso, que se me apaga la brasa. ...Yo también.",
                                   "Arrête. Tu vas éteindre la braise. ...À moi aussi.");
            yield return Noor("And give Samira her rod back. I only borrowed it.", "Y devolvedle su vara a Samira. Solo la tomé prestada.",
                              "Et rends son bâton à Samira. Je l'avais seulement emprunté.");
            Synth.Sfx(Music.coin);
            yield return Tell("Rafi takes Samira's Rod, to give it back to her.", "Rafi se guarda la Vara de Samira, para devolvérsela.",
                              "Rafi prend le Bâton de Samira, pour le lui rendre.");
            // Noor goes to the Lamp
            Actor nw = Walker(f, 1);
            var noor = new Npc("noor", 1, nw.X, nw.Y, Dir.Up);
            f.Map.Npcs.Add(noor);
            Party.Leave(1);
            Party.All[1].Weapon = Items.SamirasRod - 1;           // the Moonwater Rod
            f.Regroup(nw.X, nw.Y);
            f.FillTrail();
            noor.WalkTo(town.LampX * 32 + 48, (town.LampY + 5) * 32 + 28, 1.5f);
            yield return Wait.Walk;
            noor.Dir = Dir.Up;
            Party.Set(Flag.NoorStays);
            Party.Set(Flag.LampFailed);
            town.Glow();
            yield return Tell("Noor stays in Nurabad to keep the ember alive.\nPress Y at any time to see the map.", "Noor se queda en Nurabad para mantener viva la brasa.\nPulsa Y cuando quieras para ver el mapa.",
                              "Noor reste à Nurabad pour garder la braise en vie.\nAppuyez sur Y à tout moment pour voir la carte.");
            yield return Elder("Be quick, you two. That glow is all the light we have.", "Daos prisa los dos. Ese brillo es toda la luz que nos queda.",
                               "Faites vite, tous les deux. Cette lueur est la seule lumière qui nous reste.");
            f.PlayMusic();
#if T_HOMEACT2
            string who = "";
            foreach (Hero h in Party.Members) who += (who == "" ? "" : " ") + h.Name;
            Debug.Stop($"homecoming: {who}, {(Party.Is(Flag.NoorStays) ? "Noor stays" : "Noor left?")}, next {Quest.Hint()}");
#endif
        }

        /// Samira's rod, and a coat as good as Rafi's.
        public static void JoinGear()
        {
            Hero s = Party.All[3];
            s.Weapon = Math.Max(s.Weapon, Items.SamirasRod);
            s.Armor = Math.Max(s.Armor, Party.All[0].Armor);
        }

        // ---- the lampwrights' graveyard
        public static IEnumerator<int> GravesSeen()
        {
            Party.Set(Flag.SeenGraves);
            yield return Wait.Fade;
            yield return Tik("They worked hard. Now they sleep. Tik is whispering. This is Tik whispering.", "Trabajaron mucho. Ahora duermen. Tik está susurrando. Así susurra Tik.",
                             "Ils ont beaucoup travaillé. Maintenant, ils dorment. Tik chuchote. Ça, c'est Tik qui chuchote.");
            yield return Rafi("A lamp on every grave, and none of them lit. Let's read the stones.", "Una lámpara en cada tumba, y ninguna encendida. Vamos a leer las lápidas.",
                              "Une lampe sur chaque tombe, et pas une d'allumée. Lisons les pierres.");
        }

        public static IEnumerator<int> SamiraWakes(Field f, Graves g)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            yield return 40;
            float x = g.SamX * 32 + 16, y = g.SamY * 32 + 28;
            for (int i = 0; i < 3; i++) { f.Burst(Gfx.Heal, 4, x + (i - 1) * 16, y - 6, 8 + i); yield return 14; }
            yield return Samira("...five more minutes.", "...cinco minutitos más.", "...encore cinq minutes.");
            Synth.Sfx(Music.light);
            var sam = new Npc("samira", SamiraRow, x, y, Dir.Down);
            f.Map.Npcs.Add(sam);
            f.Burst(Gfx.Heal, 4, x, y, 8);
            yield return 40;
            foreach (Actor a in f.Walkers) a.Face(sam);
            sam.Face(f.Player);
            yield return Tik("Samira! Good morning! It is not morning. But good morning!", "¡Samira! ¡Buenos días! No es de día. ¡Pero buenos días!",
                             "Samira ! Bonjour ! Il ne fait pas jour. Mais bonjour !");
            yield return Samira("Number seven. I'd only just got comfortable. What have you broken?", "Número siete. Justo ahora que había cogido postura. ¿Qué habéis roto?",
                                "Numéro sept. Je venais juste de trouver la bonne position. Qu'est-ce que vous avez cassé ?");
            yield return Rafi("The Lamp won't take its ember. It just sinks into the bowl and glows.", "La Lámpara no prende con su brasa. Se hunde en el cuenco y solo brilla.",
                              "La Lampe ne prend pas sa braise. Elle s'enfonce dans la coupe, et elle luit.");
            yield return Samira("Of course it won't take. You can't put an old ember on an empty bowl and shout at it.", "Pues claro que no prende. No se puede dejar una brasa vieja en un cuenco vacío y gritarle.",
                                "Bien sûr qu'elle ne prend pas. On ne pose pas une vieille braise dans une coupe vide en lui criant dessus.");
            yield return Samira("I built that Lamp, so listen. A Great Lamp wants three things: a wick, kindling, and oil.", "Esa Lámpara la construí yo, así que escuchad. Una Gran Lámpara pide tres cosas: mecha, astillas y aceite.",
                                "C'est moi qui ai bâti cette Lampe, alors écoutez. Une Grande Lampe veut trois choses : une mèche, du petit bois et de l'huile.");
            yield return Samira("The wick was lampflax, woven in Qamar, far away. The kindling was heartwood, from deep in the Whisperwood, and heartwood won't take a common blade.", "La mecha era de lino de lámpara, tejido en Qamar, muy lejos. Las astillas, madera de corazón, de lo hondo del Bosque Susurrante. No la corta una hoja cualquiera.",
                                "La mèche était en lin de lampe, tissée à Qamar, loin d'ici. Le petit bois, c'était du bois de coeur, du fond du Bois aux Murmures, et aucune lame ordinaire n'en vient à bout.");
            yield return Samira("Our axes were star iron, forged by the smiths of the wilds, past the Red Canyon. There's one left out there. I can feel his forge from here. It's gone cold.", "Nuestras hachas eran de hierro estelar, de los herreros de las tierras salvajes, pasado el Cañón Rojo. Aún queda uno. Noto su fragua desde aquí. Se ha enfriado.",
                                "Nos haches étaient en fer stellaire, forgées par les forgerons des terres sauvages, passé le Canyon Rouge. Il en reste un, là-bas. Je sens sa forge d'ici. Elle est froide.");
            yield return Rafi("And the oil?", "¿Y el aceite?", "Et l'huile ?");
            yield return Samira("One thing at a time, dear. I'm dead, not in a hurry.", "Cada cosa a su tiempo, cielo. Estoy muerta, no tengo prisa.",
                                "Une chose à la fois, mon petit. Je suis morte, pas pressée.");
            yield return Rafi("Noor sent you this. She says she only borrowed it.", "Noor te manda esto. Dice que solo la tomó prestada.",
                              "Noor t'envoie ceci. Elle dit qu'elle l'avait seulement emprunté.");
            sam.Show(2);
            yield return Samira("Did she. That's a good keeper you've got. ...It still fits my hand.", "Conque sí. Tenéis una buena guardiana. ...Aún me queda bien en la mano.",
                                "Ah oui ? C'est une bonne gardienne que vous avez là. ...Il va encore bien à ma main.");
            yield return Samira("Well, I'm up now. Come on. The smiths' road starts at the Bone Yard, in the far south-east of the canyon.", "Bueno, ya estoy levantada. Vamos. El camino de los herreros sale del Osario, al sureste del cañón.",
                                "Bon, me voilà debout. En route. Le chemin des forgerons part du Champ d'Os, tout au sud-est du canyon.");
            f.Map.Npcs.Remove(sam);
            Party.Join(3);
            JoinGear();
            foreach (Hero h in Party.Members) if (h.Id == 3) { h.Hp = h.MaxHp; h.Mp = h.MaxMp; }
            f.Regroup(sam.X, sam.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Tell("Samira, lampwright of the Great Lamp, has joined you!", "¡Samira, lamparera de la Gran Lámpara, se une a ti!",
                              "Samira, lampiste de la Grande Lampe, se joint à vous !");
            Party.Set(Flag.SamiraJoined);
            f.PlayMusic();
#if T_WAKE
            string who = "";
            foreach (Hero h in Party.Members) who += (who == "" ? "" : " ") + h.Name;
            Debug.Stop($"awake: {who}, next {Quest.Hint()}");
#endif
        }

        // ---- the smiths' road, in the Red Canyon
        public static IEnumerator<int> Fence(Field f)
        {
            if (!Party.Is(Flag.SamiraJoined)) {
                yield return Tell("The old smiths' road, shut with a hedge of thorn as thick as your arm. It has been soaked, so that it won't burn. A board says: BEASTS PAST HERE. GO HOME.",
                                  "El viejo camino de los herreros, cerrado con un seto de espino grueso como un brazo. Lo han empapado para que no arda. Un cartel dice: AQUÍ HAY BESTIAS. A CASA.",
                                  "Le vieux chemin des forgerons, barré d'une haie d'épines grosses comme le bras. On l'a trempée pour qu'elle ne brûle pas. Un écriteau dit : BÊTES AU-DELÀ. RENTREZ CHEZ VOUS.");
                yield break;
            }
            yield return Samira("Who puts a hedge across a road? Stand back, dears.", "¿A quién se le ocurre poner un seto en un camino? Apartaos, cielos.",
                                "Qui plante une haie en travers d'une route ? Reculez, mes petits.");
            Actor s = Walker(f, SamiraRow);
            s.Pose = Actor.Cast;
            yield return 20;
            foreach (Prop p in f.Map.Props) {
                if (p.Kind != PropKind.Fence || p.Gone) continue;
                Synth.Sfx(Music.burn);
                for (int k = 0; k < 3; k++) f.Burst(Gfx.Fire, 4, p.X * 32 + 6 + k * 10, p.Y * 32 + 28, 5 + k).Scale = 1.4f;
                f.Map.Remove(p);
                yield return 12;
            }
            yield return 20;
            s.Pose = -1;
        }

        // ---- Nurabad, while the ember waits
        public static IEnumerator<int> Town(Field f, Npc n)
        {
            switch (n.Id) {
            case "noor":
                yield return Party.Is(Flag.WickHome) ? Noor("It stands up by itself now! I caught it leaning over to look at the square.", "¡Ya se tiene en pie sola! La he pillado asomándose a mirar la plaza.",
                                                            "Elle tient debout toute seule, maintenant ! Je l'ai surprise à se pencher pour regarder la place.") :
                    Party.Is(Flag.SeenQamar) && !Party.Is(Flag.Wick) ? Noor("Is it true about Qamar? That it's always night? I'd never get anything done. Or I'd get everything done.", "¿Es verdad lo de Qamar? ¿Que siempre es de noche? Yo no haría nada. O lo haría todo.",
                                                            "C'est vrai, pour Qamar ? Qu'il y fait toujours nuit ? Je n'y ferais jamais rien. Ou alors j'y ferais tout.") :
                    Party.Is(Flag.KindlingHome) ? Noor("It crackles now. Listen! That's a good sound. I'd missed it.", "Ahora crepita. ¡Escucha! Es un buen sonido. Lo echaba de menos.",
                                                       "Elle crépite, maintenant. Écoute ! C'est un joli bruit. Il m'avait manqué.") :
                    Party.Is(Flag.Axe) ? Noor("A star-iron axe! Then the Whisperwood is next. The ember's fine. It purrs when I talk to it.", "¡Un hacha de hierro estelar! Entonces ahora toca el Bosque Susurrante. La brasa está bien. Ronronea cuando le hablo.",
                                              "Une hache en fer stellaire ! Alors en route pour le Bois aux Murmures. La braise va bien. Elle ronronne quand je lui parle.") :
                    Party.Is(Flag.StarIron) ? Noor("Star iron? Let me see. ...It's warm. Things that fall from the sky usually are.", "¿Hierro estelar? A ver. ...Está tibio. Lo que cae del cielo suele estarlo.",
                                                   "Du fer stellaire ? Fais voir. ...Il est tiède. Ce qui tombe du ciel l'est souvent.") :
                    !Party.Is(Flag.SamiraJoined) ? Noor("Go and wake Samira. If anyone knows what's wrong with it, she does.", "Id a despertar a Samira. Si alguien sabe lo que le pasa, es ella.",
                                                        "Va réveiller Samira. Si quelqu'un sait ce qu'elle a, c'est elle.") :
                    Noor("It's still glowing. I sing to it, mostly. Tik's songs. Don't tell him.", "Sigue brillando. Le canto, sobre todo. Las canciones de Tik. No se lo digáis.",
                         "Elle luit toujours. Je lui chante des choses, surtout. Les chansons de Tik. Ne lui dis pas.");
                break;
            case "elder":
                yield return !Party.Is(Flag.SamiraJoined) ? Elder("The lampwrights' graveyard is in the dunes: past the cistern, then south-east. Be polite. They've been asleep a long time.", "El cementerio de los lampareros está en las dunas: pasada la cisterna, al sureste. Sed educados. Llevan mucho tiempo dormidos.",
                                                            "Le cimetière des lampistes est dans les dunes : passé la citerne, puis au sud-est. Soyez polis. Ils dorment depuis longtemps.") :
                    !Party.Is(Flag.MetBashir) ? Elder("Bashir's forge? East through the Red Canyon, then out past the Bone Yard. My father told me never to... never mind what my father told me.", "¿La fragua de Bashir? Al este por el Cañón Rojo, y luego más allá del Osario. Mi padre me dijo que nunca... qué más da lo que me dijera mi padre.",
                                                      "La forge de Bashir ? À l'est par le Canyon Rouge, puis passé le Champ d'Os. Mon père m'a dit de ne jamais... enfin, peu importe ce que mon père m'a dit.") :
                    Party.Is(Flag.WickHome) ? Elder("I've stopped promising my father things. He's been dead for forty years, and he's still wrong.", "He dejado de prometerle cosas a mi padre. Lleva cuarenta años muerto y sigue sin tener razón.",
                                                    "J'ai cessé de faire des promesses à mon père. Il est mort depuis quarante ans, et il a encore tort.") :
                    Party.Is(Flag.KindlingHome) ? Elder("Qamar! My father said never to buy cloth there. He never said why. I expect they beat him at cards.", "¡Qamar! Mi padre me dijo que nunca comprara tela allí. No dijo por qué. Supongo que le ganaron a las cartas.",
                                                        "Qamar ! Mon père disait de ne jamais y acheter de tissu. Il n'a jamais dit pourquoi. Ils ont dû le battre aux cartes.") :
                    Elder("Noor hasn't slept. Neither have I. Neither, I think, has the ember. Go on, we're fine.", "Noor no ha dormido. Yo tampoco. Y creo que la brasa tampoco. Seguid, aquí estamos bien.",
                          "Noor n'a pas dormi. Moi non plus. La braise non plus, je crois. Allez, filez, tout va bien.");
                break;
            case "guard":
                yield return Dialog.Say(Tr("GUARD", "GUARDIA", "GARDE"), -1, Tr("Something howls out east every night now, past the canyon. Our beasts never used to come to the walls.", "Ahora cada noche algo aúlla al este, más allá del cañón. Antes las bestias no llegaban a las murallas.",
                                                            "Quelque chose hurle à l'est toutes les nuits, maintenant, passé le canyon. Avant, nos bêtes ne venaient jamais jusqu'aux murs."));
                break;
            default:
                yield return Tell("Everyone in the square keeps looking at the Lamp, as if it might change its mind.", "Todos en la plaza miran la Lámpara una y otra vez, por si cambia de idea.",
                                  "Sur la place, tout le monde regarde la Lampe, comme si elle pouvait changer d'avis.");
                break;
            }
        }

        /// The heartwood is home: the first of the three. The act ends here for now.
        public static IEnumerator<int> Kindling(Field f, Town town)
        {
            Npc noor = Find(f, "noor"), elder = Find(f, "elder");
            noor.Face(f.Player);
            noor.Show(0);
            yield return 40;
            yield return Noor("You're back! Is that it? It's warm already. Come here, all of you, quick!", "¡Habéis vuelto! ¿Es eso? Ya está tibia. ¡Venid aquí todos, deprisa!",
                              "Vous revoilà ! C'est ça ? C'est déjà tiède. Venez tous ici, vite !");
            f.Player.WalkTo(town.LampX * 32 + 48, 10 * 32 + 12, 2);
            yield return Wait.Walk;
            f.Player.Dir = Dir.Up;
            f.FillTrail();
            f.LookUp = 200;
            yield return 40;
            float lx = town.FlameX, ly = town.FlameY;
            for (int i = 0; i < 40; i++) {
                float p = i / 40f;
                f.Burst(Gfx.Ember, 2, f.Player.X + (lx - f.Player.X) * p, f.Player.Y - 40 + (ly - f.Player.Y + 40) * p - (float)Math.Sin(p * 3.14) * 40, 2);
                yield return 2;
            }
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) { f.Burst(Gfx.Fire, 4, lx, ly - 4, 5).Scale = 0.6f + i * 0.12f; yield return 12; }
            Party.Set(Flag.Heartwood);
            Party.Set(Flag.KindlingHome);
            town.Glow();
            yield return 40;
            yield return Tell("The ember takes hold of the heartwood. It isn't a flame yet. But it's awake.", "La brasa prende en la madera de corazón. Aún no es una llama. Pero ha despertado.",
                              "La braise s'accroche au bois de coeur. Ce n'est pas encore une flamme. Mais elle est réveillée.");
            f.LookUp = 0;
            elder.Face(f.Player);
            yield return Elder("I can see my own hands! I'd forgotten how old they are.", "¡Me veo las manos! Se me había olvidado lo viejas que son.",
                               "Je vois mes propres mains ! J'avais oublié comme elles sont vieilles.");
            yield return Samira("That will hold it. So: kindling, done. Now the wick, from Qamar.", "Con eso aguantará. Bien: las astillas, listas. Ahora la mecha, de Qamar.",
                                "Ça va la tenir. Bien : le petit bois, c'est fait. Maintenant la mèche, à Qamar.");
            yield return Noor("And then the oil?", "¿Y después el aceite?", "Et ensuite l'huile ?");
            yield return Samira("Are you sitting down?", "¿Estáis sentados?", "Vous êtes assis ?");
            yield return Rafi("No.", "No.", "Non.");
            yield return Samira("Then the wick.", "Entonces, la mecha.", "Alors la mèche.");
            yield return Samira("Qamar. South of Bashir's yard, over the Salt, and then west until you can't. It's a long walk. ...I said I'd go back, once.", "Qamar. Al sur del patio de Bashir, por la Sal, y luego al oeste hasta que no haya más. Es una caminata. ...Una vez dije que volvería.",
                                "Qamar. Au sud de la cour de Bashir, à travers le Sel, puis à l'ouest jusqu'au bout. C'est une longue marche. ...J'avais dit que j'y retournerais, un jour.");
            yield return Noor("Samira? Are you all right?", "¿Samira? ¿Estás bien?", "Samira ? Ça va ?");
            yield return Samira("I'm dead, dear. Off we go.", "Estoy muerta, cielo. En marcha.", "Je suis morte, ma petite. Allez, en route.");
            Synth.Play(Music.treasure);
            yield return Tell("The kindling is home. Two to go: the wick, and the oil.", "Las astillas están en casa. Faltan dos: la mecha y el aceite.",
                              "Le petit bois est arrivé. Plus que deux choses : la mèche et l'huile.");
            f.PlayMusic();
#if T_KINDLING
            Debug.Stop($"the kindling is home, next {Quest.Hint()}");
#endif
        }

        /// The end of what there is of the story: save, then the credits.
        public static IEnumerator<int> ToBeContinued(Field f, string words)
        {
            yield return 30;
            Synth.Play(Music.treasure);
            yield return Dialog.Tell(words);
            yield return Dialog.Ask(null, -1, Tr("Save your story here, so that it can go on from this point?", "¿Guardar aquí tu historia, para que pueda seguir desde este punto?",
                                                 "Sauvegarder votre histoire ici, pour qu'elle reprenne de ce point ?"), Tr("Save", "Guardar", "Sauvegarder"), Tr("Not now", "Ahora no", "Pas maintenant"));
            if (Dialog.Picked == 0) {
                Party.RestAll();
                Party.Rested = "inn";
                string wrong = TrySave();
                Synth.Sfx(wrong == null ? Music.save : Music.buzz);
                yield return Dialog.Tell(wrong ?? Tr("Your story is saved.", "Tu historia está guardada.", "Votre histoire est sauvegardée."));
            }
            Game.Go(new CastScene());
            yield return 600;
        }

        // null, or what went wrong (the credits roll all the same)
        static string TrySave()
        {
            try { Party.Save("inn"); return null; }
            catch (SaveException e) { return e.Message; }
        }

        // ---- the wilds
        public static IEnumerator<int> WildsSeen()
        {
            Party.Set(Flag.SeenWilds);
            yield return Wait.Fade;
            yield return Samira("Oh, it's gone wild out here. There used to be farms. And people who waved.", "Ay, qué salvaje se ha vuelto esto. Antes había granjas. Y gente que saludaba.",
                                "Oh, comme c'est redevenu sauvage, par ici. Il y avait des fermes. Et des gens qui faisaient signe.");
            yield return Tik("Tik hears wolves. Tik waves at them anyway.", "Tik oye lobos. Tik los saluda igualmente.",
                             "Tik entend des loups. Tik leur fait signe quand même.");
        }

        public static IEnumerator<int> Bashir(Field f, Npc n)
        {
            if (!Party.Is(Flag.MetBashir)) {
                Party.Set(Flag.MetBashir);
                yield return Bashir("Visitors! Mind the... oh. A ghost. Mind the ghost.", "¡Visitas! Cuidado con el... ah. Un fantasma. Cuidado con el fantasma.",
                                    "Des visiteurs ! Attention au... oh. Un fantôme. Attention au fantôme.");
                yield return Samira("Samira, of the lampwrights. You'll be Bashir, of the smiths. You have your grandmother's nose.", "Samira, de los lampareros. Tú serás Bashir, de los herreros. Tienes la nariz de tu abuela.",
                                    "Samira, des lampistes. Et toi, tu dois être Bashir, des forgerons. Tu as le nez de ta grand-mère.");
                yield return Bashir("My great-great... never mind. What do the lampwrights want with a smith whose forge has gone out?", "Mi tatara... da igual. ¿Qué quieren los lampareros de un herrero al que se le ha apagado la fragua?",
                                    "Mon arrière-arrière... laissez tomber. Que veulent les lampistes à un forgeron dont la forge est éteinte ?");
                yield return Rafi("An axe for heartwood. For the Great Lamp.", "Un hacha para la madera de corazón. Para la Gran Lámpara.",
                                  "Une hache pour le bois de coeur. Pour la Grande Lampe.");
                yield return Bashir("Heartwood! Then it has to be star iron, and I have none. And no fire to work it, either. That forge was lit from your Lamp, like every hearth in Qasira.", "¡Madera de corazón! Entonces tiene que ser hierro estelar, y no me queda. Ni fuego para trabajarlo. Esa fragua se encendió con vuestra Lámpara, como todos los hogares de Qasira.",
                                    "Du bois de coeur ! Alors il faut du fer stellaire, et je n'en ai pas. Ni de feu pour le travailler, d'ailleurs. Cette forge a été allumée à votre Lampe, comme tous les foyers de Qasira.");
                yield return Samira("Fire I can do. Stand back, dear.", "Fuego, eso sí sé hacerlo. Apártate, cielo.", "Le feu, ça, je sais faire. Recule, mon petit.");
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
                yield return Bashir("Ha! Look at it go! ...All right, ghost, you've got your smith. Now get me star iron.", "¡Ja! ¡Mirad cómo arde! ...Muy bien, fantasma, ya tienes herrero. Ahora consígueme hierro estelar.",
                                    "Ha ! Regardez-la partir ! ...C'est bon, fantôme, vous avez votre forgeron. Maintenant, trouvez-moi du fer stellaire.");
                yield return Bashir("There's a vein of it in the old mine, up in the Ironroot Hills: back over the bridge, north along the stream, and then climb until you run out of hill. We liked it far away. Nobody complained about the hammers.",
                                    "Hay una veta en la vieja mina, allá en las Colinas de Raíz de Hierro: volved a cruzar el puente, al norte siguiendo el arroyo, y luego subid hasta que se acabe la colina. Nos gustaba así de lejos. Nadie se quejaba de los martillos.",
                                    "Il y en a un filon dans la vieille mine, là-haut dans les Collines de Racine-de-Fer : repassez le pont, suivez le ruisseau au nord, et grimpez jusqu'à ne plus avoir de colline. On l'aimait bien loin. Personne ne se plaignait des marteaux.");
                yield return Bashir("But the lampwrights sealed the door, and it hasn't opened since. My family has been pushing on it for nine hundred years.", "Pero los lampareros sellaron la puerta, y no se ha vuelto a abrir. Mi familia lleva novecientos años empujándola.",
                                    "Mais les lampistes ont scellé la porte, et elle ne s'est jamais rouverte. Ma famille pousse dessus depuis neuf cents ans.");
                yield return Samira("Oh dear. That was me. I'll see to it.", "Ay, madre. Fui yo. Ya me encargo.", "Oh là là. C'était moi. Je m'en occupe.");
                yield return Tik("Tik likes mines. Mines are like cisterns, but rude.", "A Tik le gustan las minas. Son como las cisternas, pero maleducadas.",
                                 "Tik aime les mines. Les mines sont comme les citernes, mais malpolies.");
                yield break;
            }
            if (!Party.Is(Flag.StarIron)) {
                yield return Bashir(Party.Is(Flag.MineOpen) ? "You got the door open? Then mind the deep end. Whatever's down there has been guarding the vein since before my grandmother." :
                                                              "The mine is up in the Ironroot Hills. Over the bridge, north along the stream, and keep climbing. The door's at the very top.",
                                    Party.Is(Flag.MineOpen) ? "¿Habéis abierto la puerta? Pues cuidado con el fondo. Lo que haya allí guarda la veta desde antes de mi abuela." :
                                                              "La mina está en las Colinas de Raíz de Hierro. Cruzad el puente, al norte siguiendo el arroyo, y no dejéis de subir. La puerta está arriba del todo.",
                                    Party.Is(Flag.MineOpen) ? "Vous avez ouvert la porte ? Alors gare au fond. Ce qu'il y a en bas garde le filon depuis bien avant ma grand-mère." :
                                                              "La mine est là-haut, dans les Collines de Racine-de-Fer. Passez le pont, suivez le ruisseau au nord, et continuez à grimper. La porte est tout en haut.");
                yield break;
            }
            if (!Party.Is(Flag.Axe)) {
                yield return Bashir("Is that... it is! Star iron, and a good lump of it. Give it here. Don't watch, it makes me nervous.", "¿Eso es...? ¡Lo es! Hierro estelar, y un buen trozo. Dámelo. No miréis, que me pongo nervioso.",
                                    "C'est... mais oui ! Du fer stellaire, et un beau morceau. Donnez-moi ça. Ne regardez pas, ça me rend nerveux.");
                var w = (Wilds)f.Map;
                float fx = w.FireX * 32 + 16, fy = w.FireY * 32 + 16;
                float ax = fx + 32, ay = fy + 32;           // the anvil: he works on its right, clear of the hearth
                n.WalkTo(fx - 28, fy + 10, 1.5f);           // into the fire with it first
                yield return Wait.Walk;
                n.Dir = Dir.Right;
                Synth.StopMusic();
                n.Pose = Actor.Cast;
                for (int i = 0; i < 3; i++) {
                    Synth.Sfx(Music.burn);
                    for (int k = 0; k < 3; k++) f.Burst(Gfx.Fire, 4, fx + (k - 1) * 9, fy + 2, 5 + k).Scale = 1.3f;
                    yield return 26;
                }
                n.Pose = -1;
                n.WalkTo(fx - 28, ay + 30, 1.5f);           // round the front of the anvil
                yield return Wait.Walk;
                n.WalkTo(ax + 28, ay + 30, 1.5f);
                yield return Wait.Walk;
                n.WalkTo(ax + 28, ay + 8, 1.5f);
                yield return Wait.Walk;
                n.Dir = Dir.Left;
                for (int i = 0; i < 8; i++) {
                    n.Pose = Actor.Attack + Dir.Left;
                    Synth.Sfx(Music.smash);
                    f.Shake = 4;
                    for (int k = 0; k < 4; k++) f.Burst(Gfx.Spark, 2, ax + Game.Roll(24) - 12, ay - 6 + Game.Roll(12) - 6, 3);
                    yield return 10;
                    n.Pose = -1;
                    yield return 14;
                }
                f.Burst(Gfx.Smoke, 4, ax, ay - 8, 6).Scale = 1.6f;
                Synth.Sfx(Music.ice);
                yield return 40;
                n.Dir = Dir.Down;
                yield return Bashir("There. Quenched, sharpened, and it sings when you swing it. Don't let it hear you call it a hatchet.", "Ya está. Templada, afilada, y canta cuando la blandes. Que no os oiga llamarla hachuela.",
                                    "Voilà. Trempée, affûtée, et elle chante quand on la manie. Ne l'appelez pas hachette devant elle.");
                IEnumerator<int> got = Quest.GetTool(f, Flag.Axe);
                while (got.MoveNext()) yield return got.Current;
                Party.Set(Flag.AxeForged);
                yield return Samira("Now the Whisperwood. And then Qamar, for the wick. And then the oil, which I'll tell you about when you're both sitting down.", "Ahora, el Bosque Susurrante. Después, Qamar, por la mecha. Y después, el aceite, que os contaré cuando estéis sentados.",
                                    "Maintenant, le Bois aux Murmures. Puis Qamar, pour la mèche. Et puis l'huile, dont je vous parlerai quand vous serez assis tous les deux.");
                yield return Rafi("Why sitting down?", "¿Por qué sentados?", "Pourquoi assis ?");
                yield return Samira("You'll see.", "Ya lo veréis.", "Vous verrez.");
                yield return Bashir("The Whisperwood? That's clear across Qasira! Over the Reed Sea, and south from its last island. Don't believe a word it says.", "¿El Bosque Susurrante? ¡Eso está en la otra punta de Qasira! Al otro lado del Mar de Juncos, al sur de su última isla. No os creáis nada de lo que diga.",
                                    "Le Bois aux Murmures ? C'est à l'autre bout de Qasira ! Passé la Mer de Roseaux, au sud de sa dernière île. Ne croyez pas un mot de ce qu'il raconte.");
                yield break;
            }
            yield return Party.Is(Flag.Heartwood) || Party.Is(Flag.KindlingHome) ? Bashir("You cut heartwood with it? And it's still sharp? Ha! Tell everyone. No, really, tell everyone.", "¿Habéis cortado madera de corazón con ella? ¿Y sigue afilada? ¡Ja! Contádselo a todos. En serio, a todos.",
                                                            "Vous avez coupé du bois de coeur avec ? Et elle coupe encore ? Ha ! Dites-le à tout le monde. Non, vraiment, à tout le monde.") :
                Bashir("Swing it at heartwood, not at my door. The Whisperwood is south of the Reed Sea, off the last island.", "Úsala contra la madera de corazón, no contra mi puerta. El Bosque Susurrante está al sur del Mar de Juncos, pasada la última isla.",
                       "Maniez-la sur le bois de coeur, pas sur ma porte. Le Bois aux Murmures est au sud de la Mer de Roseaux, passé la dernière île.");
        }

        // ---- the Ironroot Hills, and the door that Samira sealed
        public static IEnumerator<int> HillsSeen()
        {
            Party.Set(Flag.SeenHills);
            yield return Wait.Fade;
            yield return Tik("Up. Tik is not built for up.", "Cuesta arriba. A Tik no lo hicieron para cuesta arriba.", "Ça monte. Tik n'est pas fait pour monter.");
            yield return Samira("You were built in a cellar, dear. Everything is up.", "Te hicimos en un sótano, cielo. Todo es cuesta arriba.",
                                "On t'a construit dans une cave, mon grand. Tout monte.");
        }

        public static IEnumerator<int> MineDoor(Field f, Prop door)
        {
            if (!Party.Is(Flag.SamiraJoined)) { yield return Tell("A door of the lampwrights, shut fast. There is no keyhole and no handle, only a seal.", "Una puerta de los lampareros, cerrada a cal y canto. No hay cerradura ni tirador, solo un sello.",
                                                            "Une porte des lampistes, bien fermée. Pas de serrure, pas de poignée, rien qu'un sceau."); yield break; }
            Actor s = Walker(f, SamiraRow);
            s.WalkTo(door.X * 32 + 16 + 30, door.Y * 32 + 56, 2);
            yield return Wait.Walk;
            s.Dir = Dir.Up;
            yield return Samira("My own seal. Look how neat it is. I was so young.", "Mi propio sello. Mirad qué pulcro. Qué joven era.",
                                "Mon propre sceau. Regardez comme il est soigné. J'étais si jeune.");
            yield return Rafi("Why did you shut it?", "¿Por qué la cerraste?", "Pourquoi l'as-tu fermée ?");
            yield return Samira("We had all the iron we wanted, and we didn't care to share. I'm not proud of it. Mind your eyes.", "Ya teníamos todo el hierro que queríamos, y no nos apetecía compartirlo. No estoy orgullosa. Cuidado con los ojos.",
                                "Nous avions tout le fer que nous voulions, et pas envie de partager. Je n'en suis pas fière. Attention les yeux.");
            s.Pose = Actor.Cast;
            for (int i = 0; i < 3; i++) {
                Synth.Sfx(Music.light);
                f.Burst(Gfx.Heal, 4, (door.X - 1 + i) * 32 + 16, door.Y * 32 - 30, 8).Scale = 1.4f;
                yield return 30;
            }
            Synth.Sfx(Music.roar);
            f.Shake = 40;
            yield return 40;
            Party.Set(Flag.MineOpen);
            ((Hills)f.Map).OpenDoor(door);
            s.Pose = -1;
            Synth.Sfx(Music.door);
            yield return 20;
            yield return Samira("Nine hundred years, and it still smells of somebody's lunch.", "Novecientos años, y aún huele al almuerzo de alguien.",
                                "Neuf cents ans, et ça sent encore le déjeuner de quelqu'un.");
            f.FillTrail();
        }

        // ---- the Ironroot Mine
        public static IEnumerator<int> MineSeen()
        {
            Party.Set(Flag.SeenMine);
            yield return Wait.Fade;
            yield return Rafi("Pitch black. Even the torches look frightened.", "Negro como la pez. Hasta las antorchas parecen asustadas.",
                              "Il fait noir comme dans un four. Même les torches ont l'air d'avoir peur.");
            yield return Samira("Miners used to sing down here, so they'd know where everyone was. Nobody's singing now.", "Los mineros cantaban aquí abajo, para saber dónde estaba cada uno. Ahora nadie canta.",
                                "Les mineurs chantaient, ici, pour savoir où était chacun. Plus personne ne chante.");
        }

        public static IEnumerator<int> WardenWakes(Field f, Foe warden)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.smash);
            yield return 40;
            yield return Dialog.Say(Tr("THE IRON WARDEN", "EL GUARDIÁN DE HIERRO", "LE GARDIEN DE FER"), -1, Tr("THE VEIN IS CLOSED. THE MINERS HAVE GONE HOME. GO HOME.", "LA VETA ESTÁ CERRADA. LOS MINEROS SE HAN IDO A CASA. IDOS A CASA.",
                                                            "LE FILON EST FERMÉ. LES MINEURS SONT RENTRÉS. RENTREZ CHEZ VOUS."));
            yield return Samira("It's one of ours. The lampwrights made wardens to keep the mines while the miners slept. Nobody ever told it to stop.", "Es de los nuestros. Los lampareros hicieron guardianes para vigilar las minas mientras los mineros dormían. Nadie le dijo nunca que parara.",
                                "C'est un des nôtres. Les lampistes faisaient des gardiens pour les mines, pendant que les mineurs dormaient. Personne ne lui a jamais dit d'arrêter.");
            yield return Tik("Tik will tell it. Gently.", "Tik se lo dirá. Con cariño.", "Tik va lui dire. Gentiment.");
            f.StartFight(warden.Pack, false);
        }

        public static IEnumerator<int> WardenFalls(Field f)
        {
            Party.Set(Flag.WardenBeaten);
            yield return 30;
            yield return Samira("Rest now. Your shift is over.", "Descansa ya. Tu turno ha terminado.", "Repose-toi. Ton service est fini.");
            Synth.Sfx(Music.light);
            for (int i = 0; i < 5; i++) f.Burst(Gfx.Spark, 2, f.Player.X + (i - 2) * 16, f.Player.Y - 40 - i % 2 * 12, 10);
            yield return 40;
            // the other six: one of them is still at its post, further on (docs/PREQUEL.md)
            yield return Tik("Tik is number seven. Nobody ever says where one to six are.", "Tik es el número siete. Nadie dice nunca dónde están del uno al seis.",
                             "Tik est le numéro sept. Personne ne dit jamais où sont les numéros un à six.");
            yield return Samira("At their posts, dear, the last I saw. I never told them to stop, either.", "En sus puestos, cielo, la última vez que los vi. Tampoco a ellos les dije que pararan.",
                                "À leur poste, mon grand, la dernière fois que je les ai vus. À eux non plus, je n'ai jamais dit d'arrêter.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.StarIron);
            while (got.MoveNext()) yield return got.Current;
            Party.RestAll();
            yield return Rafi("It's heavier than it looks.", "Pesa más de lo que parece.", "C'est plus lourd que ça en a l'air.");
            yield return Samira("Everything from the sky is. Back to Bashir.", "Todo lo que cae del cielo pesa. Volvamos con Bashir.",
                                "Tout ce qui vient du ciel l'est. Retournons voir Bashir.");
        }

        // ---- the Whisperwood
        public static IEnumerator<int> HeartwoodProp(Field f, Prop p)
        {
            if (!Party.Is(Flag.Axe)) {
                yield return Tell("Heartwood, grown right across the way, red as a coal and harder than stone. A sabre only rings on it. This wants a very particular axe.", "Madera de corazón, atravesada en el camino, roja como un ascua y más dura que la piedra. El sable solo le saca un tintineo. Esto pide un hacha muy especial.",
                                  "Du bois de coeur, poussé en travers du chemin, rouge comme un charbon et plus dur que la pierre. Un sabre ne fait qu'y tinter. Il faut une hache très particulière.");
                yield break;
            }
            // (the heartwood on the way to the clearing is only in the way: the branch is the one the Root holds down)
            if (f.Map is Heart heart && heart.IsBough(p)) {
                IEnumerator<int> cut = CutBranch(f, p);
                while (cut.MoveNext()) yield return cut.Current;
                yield break;
            }
            float x = p.X * 32 + 16, y = p.Y * 32 + 28;
            for (int i = 0; i < 2; i++) {
                f.Player.Pose = Actor.Attack + f.Player.Dir;
                Synth.Sfx(i == 0 ? Music.hit : Music.smash);
                f.Shake = 5;
                for (int k = 0; k < 3; k++) f.Burst(Gfx.Spark, 2, x + Game.Roll(24) - 12, y - Game.Roll(20), 3).Tint = 0xFF60A0FF;
                yield return 10;
                f.Player.Pose = -1;
                yield return 8;
            }
            f.Map.Remove(p);
            f.Burst(Gfx.Smoke, 4, x, y, 4).Tint = 0xFF90B0E0;
            yield return 8;
        }

        public static IEnumerator<int> WoodSeen()
        {
            Party.Set(Flag.SeenWood);
            yield return Wait.Fade;
            yield return Rafi("Did somebody say something?", "¿Alguien ha dicho algo?", "Quelqu'un a parlé ?");
            yield return Samira("It's the wood, dear. It's been talking to itself since we left. Don't answer, it only encourages it.", "Es el bosque, cielo. Habla solo desde que nos fuimos. No le contestes, que se anima.",
                                "C'est le bois, mon petit. Il parle tout seul depuis notre départ. Ne réponds pas, ça l'encourage.");
        }

        static int Root(string en, string es, string fr) => Dialog.Say(Tr("THE OLD ROOT", "LA RAÍZ VIEJA", "LA VIEILLE RACINE"), -1, Tr(en, es, fr));

        public static IEnumerator<int> RootWakes(Field f, Foe root)
        {
            Synth.StopMusic();
            f.Shake = 20;
            Synth.Sfx(Music.roar);
            yield return 40;
            yield return Root("LITTLE LIGHTS. LITTLE AXE. THE LAST ONES WITH AN AXE SAID THEY ONLY NEEDED ONE TREE.", "LUCECITAS. HACHITA. LOS ÚLTIMOS QUE TRAJERON UN HACHA DIJERON QUE SOLO QUERÍAN UN ÁRBOL.",
                              "PETITES LUMIÈRES. PETITE HACHE. LES DERNIERS VENUS AVEC UNE HACHE DISAIENT N'AVOIR BESOIN QUE D'UN ARBRE.");
            yield return Samira("That was us. We took forty. ...I'm sorry. I should have come and said so nine hundred years ago.", "Éramos nosotros. Nos llevamos cuarenta. ...Lo siento. Debí venir a decirlo hace novecientos años.",
                                "C'était nous. Nous en avons pris quarante. ...Je suis désolée. J'aurais dû venir le dire il y a neuf cents ans.");
            yield return Root("SORRY IS A SMALL WORD. SHOW ME THAT IT HAS ROOTS.", "PERDÓN ES UNA PALABRA PEQUEÑA. ENSEÑADME SI TIENE RAÍCES.",
                              "DÉSOLÉE EST UN PETIT MOT. MONTRE-MOI QU'IL A DES RACINES.");
            f.StartFight(root.Pack, false);
        }

        public static IEnumerator<int> RootYields(Field f)
        {
            yield return 30;
            yield return Root("ENOUGH. YOU STAND WHERE YOU ARE PLANTED. TAKE ONE BRANCH. ONE.", "BASTA. AGUANTÁIS DONDE OS PLANTAN. TOMAD UNA RAMA. UNA.",
                              "ASSEZ. VOUS TENEZ LÀ OÙ L'ON VOUS PLANTE. PRENEZ UNE BRANCHE. UNE SEULE.");
            yield return Rafi("Just one. We promise.", "Solo una. Lo prometemos.", "Une seule. C'est promis.");
            yield return Root("THEN CUT IT YOURSELVES. I WANT TO SEE HOW YOU HOLD THE AXE.", "PUES CORTADLA VOSOTROS. QUIERO VER CÓMO SUJETÁIS EL HACHA.",
                              "ALORS COUPEZ-LA VOUS-MÊMES. JE VEUX VOIR COMMENT VOUS TENEZ LA HACHE.");
            f.Shake = 20;
            Synth.Sfx(Music.roar);
            yield return 24;
            ((Heart)f.Map).Bough();
            for (int i = 0; i < 3; i++) f.Burst(Gfx.Smoke, 4, Heart.BoughX * 32 + 4 + i * 12, Heart.BoughY * 32 + 26, 5 + i).Tint = 0xFF90B0E0;
            Party.Set(Flag.RootYielded);
#if T_ROOTGATE
            Debug.Stop($"the Root has fought and yields, the branch is cut: {Party.Is(Flag.Heartwood)}");
#endif
            yield return 30;
            yield return Tell("The oldest tree lowers a bough to the ground, red as a coal.", "El árbol más viejo baja una rama hasta el suelo, roja como un ascua.",
                              "Le plus vieil arbre abaisse une branche jusqu'à terre, rouge comme un charbon.");
        }

        /// The star-iron axe does what it was made for: one branch, cut by the one who asked for it.
        static IEnumerator<int> CutBranch(Field f, Prop p)
        {
            yield return Samira("Go on, then. It's what you carried it across Qasira for. Where will you cut?", "Venga. Para eso la has traído desde la otra punta de Qasira. ¿Por dónde cortas?",
                                "Eh bien, vas-y. C'est pour ça que tu l'as portée à travers tout Qasira. Où vas-tu couper ?");
            yield return Dialog.Ask("RAFI", PRafi, Tr("Let's see...", "A ver...", "Voyons..."), Tr("Where it's thickest", "Por lo más grueso", "Là où c'est le plus épais"), Tr("Close to the tip", "Cerca de la punta", "Tout près du bout"), Tr("Ask the tree", "Preguntar al árbol", "Demander à l'arbre"));
            int where = Dialog.Picked;
            if (where == 0) yield return Root("...THEY ALL SAY THAT.", "...TODOS DICEN ESO.", "...ILS DISENT TOUS ÇA.");
            else if (where == 1) yield return Root("A SMALL APPETITE. GOOD.", "POCO APETITO. BIEN.", "UN PETIT APPÉTIT. C'EST BIEN.");
            else {
                yield return Rafi("Excuse me. Where would it hurt least?", "Perdona. ¿Dónde te dolería menos?", "Pardon. Où est-ce que ça ferait le moins mal ?");
                f.Shake = 10;
                yield return 40;
                yield return Root("...NOBODY EVER ASKED. THERE. BELOW THE KNOT. AND TAKE WHAT THE BEES LEFT.", "...NADIE LO HABÍA PREGUNTADO. AHÍ. DEBAJO DEL NUDO. Y LLEVAOS LO QUE DEJARON LAS ABEJAS.",
                                  "...PERSONNE N'A JAMAIS DEMANDÉ. LÀ. SOUS LE NOEUD. ET PRENEZ CE QUE LES ABEILLES ONT LAISSÉ.");
            }
            float x = p.X * 32 + 16, y = p.Y * 32 + 28;
            for (int i = 0; i < 4; i++) {
                f.Player.Pose = Actor.Attack + (f.Player.Dir == Dir.Down ? 0 : f.Player.Dir == Dir.Up ? 1 : f.Player.Dir);
                Synth.Sfx(i < 3 ? Music.hit : Music.smash);
                f.Shake = i < 3 ? 5 : 14;
                for (int k = 0; k < 4; k++) f.Burst(Gfx.Spark, 2, x + Game.Roll(24) - 12, y - Game.Roll(20), 3).Tint = 0xFF60A0FF;
                yield return 12;
                f.Player.Pose = -1;
                yield return i < 2 ? 14 : 26;
            }
            f.Map.Remove(p);
            f.Burst(Gfx.Smoke, 4, x, y, 5).Tint = 0xFF90B0E0;
            yield return 20;
            if (where == 2) {
                Party.Bag[(int)Item.Honey] += 3;
                Synth.Sfx(Music.coin);
                yield return Tell("You get 3 Royal Honey, from a hollow in the bark!", "¡Recibís 3 de Jalea Real, de un hueco en la corteza!",
                                  "Vous recevez 3 Miels Royaux, d'un creux dans l'écorce !");
            }
            IEnumerator<int> got = Quest.GetTool(f, Flag.Heartwood);
            while (got.MoveNext()) yield return got.Current;
            Party.RestAll();
            yield return Samira("One's plenty, if you light it properly. We never did learn that.", "Con una basta, si se enciende bien. Nosotros nunca lo aprendimos.",
                                "Une seule suffit, quand on l'allume bien. Ça, nous ne l'avons jamais appris.");
            yield return Root("GO THE SHORT WAY. I WILL HOLD THE BRANCHES.", "ID POR EL ATAJO. YO SUJETO LAS RAMAS.",
                              "PRENEZ PAR LE PLUS COURT. JE RETIENDRAI LES BRANCHES.");
            Synth.Sfx(Music.secret);
            Game.Blink(() => f.Enter("marsh", 10, 43, Dir.Up));
            yield return Wait.Fade;
            yield return Tik("Tik likes that tree. Home now. Noor is waiting!", "A Tik le cae bien ese árbol. Ahora, a casa. ¡Noor espera!",
                             "Tik aime bien cet arbre. À la maison, maintenant. Noor attend !");
#if T_BRANCH
            Debug.Stop($"the branch is cut: {Party.Is(Flag.Heartwood)}, in the {f.Map.Name}");
#endif
        }
    }


    // ==================================================================== the lampwrights' graveyard, south of the dunes
    /// Four graves, each with its lamp; lit in the order the lampwrights came to work, they wake the last.
    public class Graves : Drawn
    {
        public Graves() : base(13) { }
        public const int SamGraveX = 18, SamGraveY = 18;
        public int SamX = SamGraveX, SamY = SamGraveY + 1;

        protected override void Build()
        {
            Title = Tr("The Lampwrights' Rest", "El Descanso de los Lampareros", "Le Repos des Lampistes");
            Song = Music.inn;
            Tint = 0xFFC8A0A0;
            Wild = true;                        // the rod is needed; no beast comes here
            Size(36, 26, '"');
            Rect('^', 0, 0, 17, 3); Rect('^', 20, 0, 16, 3);
            Rect('^', 0, 3, 3, 23); Rect('^', 33, 3, 3, 23);
            Rect('^', 0, 23, 36, 3);
            Rect(',', 17, 0, 3, 17);
            Rect(',', 7, 10, 22, 2);
            Rect(',', 14, 16, 9, 5);
            Blob('.', 6, 18, 3, 3); Blob('.', 29, 17, 3, 4);
            AddProp(PropKind.Post, 16, 7, 0).Text = Tr("THE LAMPWRIGHTS' REST. They sleep soundly. To call one of them, light the lamps in the order they used to come to work, and hers after all the others.",
                                                      "EL DESCANSO DE LOS LAMPAREROS. Duermen profundamente. Para llamar a una, encended las lámparas en el orden en que llegaban al trabajo, y la suya después de todas.",
                                                      "LE REPOS DES LAMPISTES. Ils dorment profondément. Pour en appeler un, allumez les lampes dans l'ordre où ils arrivaient au travail, et la sienne après toutes les autres.");
            Grave(8, 8, 3, Tr("OMAR, foreman. \"I'm on my way.\" He came when the work was done, every day for thirty years.", "OMAR, capataz. \"Ya voy.\" Llegó cuando el trabajo estaba hecho, todos los días durante treinta años.",
                              "OMAR, contremaître. « J'arrive. » Il venait quand l'ouvrage était fini, tous les jours pendant trente ans."));
            Grave(24, 8, 1, Tr("YUNUS, apprentice. He had the shutters open before the birds were up. His is the oldest stone here.", "YUNUS, aprendiz. Abría los postigos antes de que se levantaran los pájaros. Su lápida es la más antigua.",
                               "YUNUS, apprenti. Il ouvrait les volets avant que les oiseaux soient levés. Sa pierre est la plus ancienne."));
            Grave(9, 14, 2, Tr("DALILA, glassblower. She came with the bread, and never once shared it.", "DALILA, vidriera. Llegaba con el pan, y no lo compartió ni una sola vez.",
                               "DALILA, souffleuse de verre. Elle arrivait avec le pain, et ne l'a jamais partagé une seule fois."));
            Grave(SamGraveX, SamGraveY, 4, Tr("SAMIRA, lampwright. \"Somewhere quiet, please.\" The grass on it is freshly flattened, as if someone had just lain down.", "SAMIRA, lamparera. \"En un sitio tranquilo, por favor.\" La hierba está recién aplastada, como si alguien se acabara de tumbar.",
                                              "SAMIRA, lampiste. « Un endroit calme, s'il vous plaît. » L'herbe vient d'être aplatie, comme si quelqu'un s'y était couché à l'instant."));
            // older stones, that nobody can read any more
            foreach (int at in new[] { 5 + 6 * 100, 12 + 6 * 100, 22 + 6 * 100, 29 + 7 * 100, 26 + 14 * 100, 28 + 14 * 100, 5 + 13 * 100, 7 + 20 * 100, 27 + 20 * 100 }) Put(T.TABLET, at % 100, at / 100);
            Palm(12, 19); Palm(25, 18); Palm(30, 11); Palm(5, 11);
            Put(T.STATUE, 16, 4, 1, 2, 1, 1); Put(T.STATUE, 20, 4, 1, 2, 1, 1);
            Put(T.BUSH, 10, 20); Put(T.BUSH, 24, 21); Put(T.BUSH, 30, 7); Put(T.BUSH, 21, 13);
            Flat(T.FLOWER, 10, 9, 1, 1); Flat(T.FLOWER, 23, 9, 1, 1); Flat(T.FLOWER, 8, 15, 1, 1); Flat(T.FLOWER, 20, 19, 1, 1); Flat(T.FLOWER, 16, 19, 1, 1); Flat(T.FLOWER, 13, 13, 1, 1); Flat(T.FLOWER, 23, 13, 1, 1);
            Lantern(15, 5, false); Lantern(21, 5, false);
            Chest(0, 31, 19, Loot.Fig, 1);
            AddWarp(17, 0, 3, 1, "dunes", 50, 44, Dir.Up);
        }

        // a stone, and beside it the lamp with its turn
        void Grave(int x, int y, int order, string text)
        {
            AddProp(PropKind.Tablet, x, y, 0).Text = text;
            AddLamp(x + 2, y, Party.Is(Flag.SamiraJoined));
            Lamps[Lamps.Count - 1].Order = order;
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenGraves) || Party.Is(Flag.SamiraJoined) ? null : Act2.GravesSeen();
        public override IEnumerator<int> LampsDone() => Party.Is(Flag.SamiraJoined) ? null : Act2.SamiraWakes(Field.Now, this);
    }

    // ==================================================================== the wilds, past the Red Canyon
    public class Wilds : Drawn
    {
        public Wilds() : base(10) { }
        public int FireX = 49, FireY = 17;      // the forge's fire pit

        protected override void Build()
        {
            Title = Tr("The Wilds", "Las Tierras Salvajes", "Les Terres Sauvages");
            Song = Music.canyon;
            Tint = 0xFFB09898;                  // darker than it used to be
            Size(56, 42, '"');
            Rect('^', 0, 0, 10, 4); Rect('^', 13, 0, 43, 4);
            Rect('^', 0, 39, 56, 3); Rect('^', 53, 4, 3, 38);
            Blob('T', 1, 14, 6, 9); Blob('T', 2, 35, 7, 4);
            Blob('T', 18, 10, 4, 5); Blob('T', 16, 21, 2, 3); Blob('T', 33, 11, 5, 6); Blob('T', 40, 29, 5, 3); Blob('T', 51, 33, 4, 5); Blob('T', 17, 36, 4, 2);
            Rect('.', 0, 26, 19, 3);            // the road in from the canyon
            Rect('.', 10, 0, 3, 28);            // north, to the Ironroot Hills
            Rect('.', 17, 26, 3, 7);            // on to the bridge
            Rect('.', 17, 30, 15, 3);
            Rect('.', 30, 20, 3, 13);           // and up to the forge
            Rect('.', 30, 20, 13, 3);
            Rect('.', 41, 13, 12, 11);          // Bashir's yard
            Rect('.', 46, 24, 3, 18);           // south of it, the salt road to Qamar
            Rect('~', 24, 4, 3, 35);            // a stream
            Rect('-', 24, 30, 3, 3);            // its footbridge
            Blob('~', 41, 35, 3, 2);

            House(42, 12, 7, false, 3, -1);     // the smithy
            Put(T.STOVE, 50, 13, 1, 2, 0, 1);
            Put(Party.Is(Flag.ForgeLit) ? T.BRAZ_L : T.BRAZ, FireX, FireY);     // the forge's hearth, cold until Samira
            if (Party.Is(Flag.ForgeLit)) Lights.Add(new Light(FireX * 32 + 16, FireY * 32 + 10, 2.4f, 0xFF184880));
            Put(T.ANVIL, FireX + 1, FireY + 1);
            Put(T.BARREL, 41, 15); Put(T.CRATE, 41, 16); Put(T.SACK, 52, 15); Put(T.CARTW, 42, 21, 2, 2, 1, 1);
            AddNpc("bashir", 7, 46, 17, Dir.Down);
            SaveLamp(44, 19, false);
            AddProp(PropKind.Post, 4, 25, 0).Text = Tr("EAST: Bashir, smith. Follow the road over the bridge. NORTH: the Ironroot Hills and the old mine. WEST: the Red Canyon.",
                                                    "ESTE: Bashir, herrero. Seguid el camino por el puente. NORTE: las Colinas de Raíz de Hierro y la vieja mina. OESTE: el Cañón Rojo.",
                                                    "EST : Bashir, forgeron. Suivez la route et passez le pont. NORD : les Collines de Racine-de-Fer et la vieille mine. OUEST : le Canyon Rouge.");
            AddProp(PropKind.Post, 9, 24, 0).Text = Tr("NORTH: the Ironroot Hills. EAST, over the bridge: Bashir, smith.", "NORTE: las Colinas de Raíz de Hierro. ESTE, por el puente: Bashir, herrero.",
                                                       "NORD : les Collines de Racine-de-Fer. EST, passé le pont : Bashir, forgeron.");
            AddProp(PropKind.Post, 29, 29, 0).Text = Tr("BASHIR, SMITH. Up this road. If the chimney isn't smoking, neither am I.", "BASHIR, HERRERO. Por este camino arriba. Si la chimenea no echa humo, yo tampoco.",
                                                        "BASHIR, FORGERON. En haut de la route. Si la cheminée ne fume pas, moi non plus.");
            Put(T.ROCK2, 21, 21, 2, 2, 1, 1); Put(T.ROCK2, 34, 34, 2, 2, 1, 1); Put(T.ROCK2, 27, 8, 2, 2, 1, 1);
            Flat(T.BONES, 14, 16, 2, 1); Flat(T.BONES, 38, 23, 2, 1); Flat(T.FLOWER, 8, 16, 1, 1); Flat(T.FLOWER, 28, 25, 1, 1); Flat(T.FLOWER, 22, 28, 1, 1); Flat(T.FLOWER, 40, 9, 1, 1);
            Put(T.FENCE, 38, 19, 3, 1, 0, 1); Put(T.FENCE, 38, 24, 3, 1, 0, 1);
            foreach (int at in new[] { 8 + 10 * 100, 14 + 12 * 100, 28 + 14 * 100, 39 + 12 * 100, 34 + 24 * 100, 12 + 33 * 100, 22 + 35 * 100, 28 + 36 * 100, 33 + 28 * 100, 51 + 26 * 100, 20 + 17 * 100 }) Put(T.BUSH, at % 100, at / 100);

            AddFoe(FoeKind.DuskWolf, 14, 30, 0); AddFoe(FoeKind.GloomBat, 21, 16, 0); AddFoe(FoeKind.CinderWisp, 28, 23, 0); AddFoe(FoeKind.GloomBat, 47, 7, 0);
            AddFoe(FoeKind.DuskWolf, 8, 13, 1); AddFoe(FoeKind.DuskWolf, 9, 15, 1); AddFoe(FoeKind.GloomBat, 8, 17, 1);
            AddFoe(FoeKind.DuskWolf, 28, 34, 2); AddFoe(FoeKind.DuskWolf, 30, 35, 2); AddFoe(FoeKind.GloomBat, 31, 34, 2);
            AddFoe(FoeKind.CinderWisp, 42, 8, 3); AddFoe(FoeKind.CinderWisp, 44, 9, 3); AddFoe(FoeKind.DuskWolf, 43, 7, 3);
            Chest(0, 51, 7, (int)Item.Honey, 2);
            Chest(1, 28, 6, -1, 400);
            Chest(2, 45, 35, Loot.Date, 1);
            Chest(3, 11, 36, (int)Item.Leaf, 3);

            AddWarp(0, 26, 1, 3, "canyon", 53, 34, Dir.Left);
            AddWarp(10, 0, 3, 1, "hills", 11, 33, Dir.Up);
            AddProp(PropKind.Post, 45, 27, 0).Text = Tr("SOUTH: the Salt, and past it Qamar. Bring water. Bring more than that.", "SUR: la Sal y, más allá, Qamar. Llevad agua. Más que eso.",
                                                        "SUD : le Sel, et au-delà Qamar. Emportez de l'eau. Emportez-en davantage.");
            AddWarp(46, 41, 3, 1, "salt", 47, 2, Dir.Down);
            Warp salt = Warps[Warps.Count - 1];
            salt.Locked = true;
            salt.Needs = Flag.KindlingHome;
            salt.LockedText = Tr("The salt road, to Qamar. One thing at a time: the Lamp needs its kindling first, or the ember won't last till you're back.",
                "El camino de la sal, a Qamar. Cada cosa a su tiempo: primero las astillas de la Lámpara, o la brasa no aguantará hasta la vuelta.",
                "La route du sel, vers Qamar. Une chose à la fois : la Lampe a d'abord besoin de son petit bois, sinon la braise ne tiendra pas jusqu'au retour.");
        }

        public void LightForge()
        {
            Deco[FireY * W + FireX] = T.BRAZ_L;
            Lights.Add(new Light(FireX * 32 + 16, FireY * 32 + 10, 2.4f, 0xFF184880));
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenWilds) ? null : Act2.WildsSeen();
        public override IEnumerator<int> Talk(Npc n) => Act2.Bashir(Field.Now, n);
    }

    /// North of the wilds: a long climb, and the mine's door at the top of it.
    public class Hills : Drawn
    {
        public Hills() : base(14) { }
        const int DoorX = 45, DoorY = 8;

        protected override void Build()
        {
            Title = Tr("The Ironroot Hills", "Las Colinas de Raíz de Hierro", "Les Collines de Racine-de-Fer");
            Song = Music.canyon;
            Tint = 0xFFC0A8A8;
            Size(56, 36, '^');
            Carve(9, 30, 6, 6);                 // up from the wilds
            Carve(9, 22, 4, 9);
            Carve(9, 20, 19, 3);
            Carve(24, 20, 4, 10);
            Carve(24, 27, 20, 3);
            Carve(40, 16, 4, 13);
            Carve(30, 16, 14, 3);
            Carve(30, 8, 4, 10);
            Carve(30, 8, 20, 4);
            Carve(40, 7, 11, 6);                // before the door
            Carve(2, 23, 5, 4); Carve(7, 24, 3, 2);         // corners off the way
            Carve(16, 28, 6, 4); Carve(22, 28, 3, 2);
            Carve(47, 21, 7, 5); Carve(44, 22, 4, 2);
            for (int i = 0; i < 2; i++) AddProp(PropKind.Rock, 45, 22 + i, Id(i));

            bool open = Party.Is(Flag.MineOpen);
            Put(open ? T.SEALDO : T.SEALD, DoorX - 1, DoorY - 2, 3, 3, 0, 3);
            Prop door = AddProp(PropKind.Door, DoorX, DoorY, Id(2));
            door.Gone = open;
            if (open) Open(DoorX, DoorY);
            Put(T.PILLAR, 42, 8, 1, 2, 1, 1); Put(T.PILLAR, 48, 8, 1, 2, 1, 1);
            AddProp(PropKind.Post, 13, 31, 0).Text = Tr("UP: the Ironroot Mine. Closed until further notice. (The notice is nine hundred years old.)", "ARRIBA: la Mina de Raíz de Hierro. Cerrada hasta nuevo aviso. (El aviso tiene novecientos años.)",
                                                        "EN HAUT : la Mine de Racine-de-Fer. Fermée jusqu'à nouvel ordre. (L'ordre a neuf cents ans.)");
            AddProp(PropKind.Post, 33, 16, 0).Text = Tr("Nearly there. If you brought a cart, we're sorry.", "Ya casi estáis. Si habéis traído un carro, lo sentimos.",
                                                        "Vous y êtes presque. Si vous avez amené un chariot, nous sommes désolés.");
            Put(T.CARTW, 26, 27, 2, 2, 1, 1); Put(T.CARTW, 36, 8, 2, 2, 1, 1);
            Put(T.CRATE, 50, 10); Put(T.BARREL, 50, 11); Put(T.ROCK2, 41, 16, 2, 2, 1, 1);
            Flat(T.BONES, 18, 21, 2, 1); Flat(T.BONES, 31, 13, 2, 1);
            Scatter(T.ROCK, 43, 9, true);
            Scatter(T.BUSH, 71, 5, true);
            AddFoe(FoeKind.DuskWolf, 10, 25, 0); AddFoe(FoeKind.GloomBat, 26, 23, 0); AddFoe(FoeKind.OreSpider, 34, 28, 0); AddFoe(FoeKind.GloomBat, 31, 11, 0);
            AddFoe(FoeKind.GloomBat, 20, 20, 1); AddFoe(FoeKind.GloomBat, 21, 21, 1); AddFoe(FoeKind.DuskWolf, 22, 20, 1);
            AddFoe(FoeKind.OreSpider, 41, 21, 2); AddFoe(FoeKind.OreSpider, 42, 23, 2);
            AddFoe(FoeKind.CoalGolem, 37, 17, 3); AddFoe(FoeKind.GloomBat, 35, 18, 3);
            Chest(3, 3, 25, (int)Item.Honey, 1);
            Chest(4, 17, 30, (int)Item.Leaf, 2);
            Chest(5, 52, 23, Loot.Fig, 1);
            AddWarp(10, 35, 3, 1, "wilds", 11, 2, Dir.Down);
            AddWarp(DoorX, DoorY, 1, 1, "mine", 17, 18, Dir.Up);
        }

        public void OpenDoor(Prop door)
        {
            door.Gone = true;
            Party.SetDone(door.Id);
            Put(T.SEALDO, DoorX - 1, DoorY - 2, 3, 3, 0, 0);
            Open(DoorX, DoorY);
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenHills) ? null : Act2.HillsSeen();
    }

    /// The Ironroot Mine, the first of three floors: a stone on a plate, a key, and a lock.
    public class Mine : Drawn
    {
        public Mine() : base(11) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The Ironroot Mine", "La Mina de Raíz de Hierro", "La Mine de Racine-de-Fer");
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
            Put(T.CARTW, 18, 13, 2, 2, 1, 1); Put(T.CRATE, 4, 9); Put(T.BARREL, 30, 16);
            Flat(T.CRACK, 18, 11, 1, 1); Flat(T.CRACK, 6, 13, 1, 1);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Iron sleeps under weight. The door to the ore room listens for a heavy step.\" Scratched under it: \"So does the gate. Use a rock, not Hamid.\"",
               "\"El hierro duerme bajo peso. La puerta del cuarto del mineral escucha un paso pesado.\" Rayado debajo: \"La reja también. Usad una piedra, no a Hamid.\"",
               "« Le fer dort sous le poids. La porte de la salle du minerai guette un pas lourd. » Griffonné dessous : « La grille aussi. Prenez un rocher, pas Hamid. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "mine3", 21, 29, Dir.Up);
            else AddWarp(x, y, 1, 1, "hills", 45, 10, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenMine) ? null : Act2.MineSeen();
    }

    /// The second floor: a flooded hall between two locks, and a store behind two stones.
    public class Mine3 : Drawn
    {
        public Mine3() : base(15) { }

        protected override void Build()
        {
            Title = Tr("The Flooded Galleries", "Las Galerías Inundadas", "Les Galeries Inondées");
            Song = Music.cistern;
            Tint = 0xFFC8B8A0;
            Dungeon = 3;
            GateWhen = "o";
            Goods = new[] { Loot.Key, 1, (int)Item.Soup, 2, Loot.Date, 1, (int)Item.Ash, 1, (int)Item.Honey, 2, Loot.Key, 1 };
            Loners = new[] { FoeKind.GloomBat, FoeKind.OreSpider };
            Packs = new[] { FoeKind.CoalGolem, FoeKind.OreSpider, FoeKind.OreSpider, FoeKind.CoalGolem, FoeKind.GloomBat, FoeKind.CinderWisp, FoeKind.OreSpider, FoeKind.CinderWisp, FoeKind.OreSpider, FoeKind.GloomBat, FoeKind.OreSpider };
            Letters('_', new[] {
                "############################################",
                "############################################",
                "######t###t#######t#####t#########t####t####",
                "####________###_____________####_________###",
                "####________###__I_C_____I__####__C___C__###",
                "####_I____I_###_______3_____####_________###",
                "####________________3_______####_________###",
                "####___________________3____####_________###",
                "####________###__I_______I__####_________###",
                "#######L#######_____________########G#######",
                "#####t#l##t##########L###########t##g###t###",
                "###_________#####t###l###t######__________##",
                "###_C_______###_________f___####__________##",
                "###_________###_____________####__o____o__##",
                "###___2_____###=============####__________##",
                "###_____2___###=============####____4_____##",
                "###__2______###=============####__________##",
                "###_________###=============####__B____B__##",
                "###______>__###_______________R______4____##",
                "###_________###_______________R___________##",
                "###############_____________####_u________##",
                "####################___#####################",
                "#####t###t##########___#####################",
                "###_________#####t##___##t########t####t####",
                "###_________###_____________####__________##",
                "###__C______###_____________####_______1__##",
                "###_________R_____*_________####____1_____##",
                "###_________R_____________________________##",
                "###_____f___###_______________________1___##",
                "###_________###_____________####________C_##",
                "###############______<______####__________##",
                "############################################",
                "############################################",
            });
            Put(T.CARTW, 25, 24, 2, 2, 1, 1); Put(T.BARREL, 15, 30); Put(T.CRATE, 15, 29); Put(T.BARREL, 41, 24); Put(T.CRATE, 11, 3);
            Flat(T.CRACK, 22, 27, 1, 1); Flat(T.CRACK, 7, 17, 1, 1); Flat(T.CRACK, 20, 8, 1, 1);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"The pumps have stopped. Bring a boat, or a friend who is one.\" Under it: \"East for the key. The store is for whoever still has the patience to push.\"",
               "\"Las bombas se han parado. Traed una barca, o un amigo que lo sea.\" Debajo: \"La llave, al este. El almacén es para quien aún tenga paciencia para empujar.\"",
               "« Les pompes se sont arrêtées. Prenez un bateau, ou un ami qui en est un. » Dessous : « À l'est pour la clé. La réserve est à qui a encore la patience de pousser. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "mine2", 17, 22, Dir.Up);
            else AddWarp(x, y, 1, 1, "mine", 17, 5, Dir.Down);
        }
    }

    /// The deep end of the mine: three fires in their order, a key, and the Iron Warden.
    public class Mine2 : Drawn
    {
        public Mine2() : base(12) { }
        protected override bool StartSave => true;      // a lantern before the Warden, on Normal too
        bool woke;

        protected override void Build()
        {
            Title = Tr("The Iron Vein", "La Veta de Hierro", "Le Filon de Fer");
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
               "\"El herrero enciende el horno con la mano izquierda, luego la derecha, y solo después el corazón.\"",
               "« Un forgeron allume son four de la main gauche, puis de la droite, et le coeur seulement après. »") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "mine3", 7, 18, Dir.Left); }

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

    // ==================================================================== the Whisperwood, south of the Reed Sea
    /// A labyrinth of trees. It whispers at the forks, and never tells the truth.
    public class Wood : Drawn
    {
        public Wood() : base(16) { }

        protected override void Build()
        {
            Title = Tr("The Whisperwood", "El Bosque Susurrante", "Le Bois aux Murmures");
            Song = Music.marsh;
            Tint = 0xFFC0B090;
            Goods = new[] { (int)Item.Leaf, 2, (int)Item.Honey, 2, (int)Item.Ash, 1, Loot.Date, 1, Loot.Fig, 1, -1, 500 };
            Loners = new[] { FoeKind.GloomBat, FoeKind.BrambleToad, FoeKind.Lantern, FoeKind.GloomBat, FoeKind.BrambleToad, FoeKind.Lantern };
            Packs = new[] { FoeKind.BrambleToad, FoeKind.BrambleToad, FoeKind.Lantern, FoeKind.Lantern, FoeKind.Lantern, FoeKind.BrambleToad, FoeKind.Lantern, FoeKind.MossGolem, FoeKind.MossGolem, FoeKind.Lantern, FoeKind.BrambleToad, FoeKind.DuskWolf, FoeKind.DuskWolf, FoeKind.Lantern, FoeKind.MossGolem, FoeKind.Lantern };
            Letters('"', new[] {
                "TTTTTTTTT\"\"\"TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTT\"\"\"TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"aTTTa\"\"\"TTT\"\"\"\"TTT\"\"\"aT",
                "TTC\"\"\"\"\"\"\"\"\"\"TTT\"\"f\"\"\"\"\"2\"\"\"\"\"\"\"\"\"TT\"\"\"\"\"\"H\"\"\"6\"\"\"\"\"\"\"\"T",
                "TT\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"\"H\"\"\"\"\"\"\"\"\"\"\"\"T",
                "TT\"\"\"\"T\"T\"\"\"*TTT\"\"\"\"T\"T\"\"\"2TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"6TTT\"\"\"\"T",
                "TTTTTTT\"TT\"\"TTTTT\"\"TTTTTTT\"TTTT\"\"TTTTT\"\"TTTTTTT\"TTTT\"\"TT",
                "TTTTTTTTT\"HH\"\"TTT\"\"TTTTTTTTTTTT\"\"TTTTT\"\"TTTTTTTTTTT\"\"\"TT",
                "TTT\"TTTTTT\"\"TTTTT\"\"TTTTTTTTTTTT\"\"TTTTT\"\"TTTTTTTTTTTT\"\"TT",
                "TT\"\"\"\"TTTa\"\"\"TTT\"\"\"\"TTTa\"\"\"TTT\"\"\"\"TTT\"\"\"CTTT\"\"\"\"TTT\"\"\"\"T",
                "TT\"1\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"\"\"\"\"\"\"\"\"TT\"\"\"\"TTT\"\"\"\"\"\"\"\"\"f\"T",
                "TT\"\"\"\"\"\"\"\"\"\"\"\"\"\"e\"\"\"TTT\"\"\"\"\"\"\"\"\"f\"TTT\"\"\"\"\"TT\"6\"\"\"\"\"\"\"\"\"T",
                "TT\"\"1\"TTT\"\"\"\"TTT\"\"\"*TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"T",
                "TTT\"\"TTTTTTTTTTT\"TTTTTTT\"\"TTTTTTT\"TTTT\"\"TTTTT\"\"TTTTTT\"TT",
                "TTTXXTTTTTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTT\"\"TTTT\"\"\"TTTTTTTTT",
                "TTT\"\"TTTTTTTTTTTTTT\"\"TTT\"\"TTTT\"TTTTTTT\"\"TTTTT\"\"TTTTTTTTT",
                "TT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"3\"\"TT\"a\"\"\"TTT\"\"\"\"TTT\"\"\"eT\"T\"\"\"\"T",
                "TT\"\"\"\"\"\"\"\"\"\"CTTT\"\"\"\"\"H\"\"\"\"\"TTT\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"\"\"\"\"7\"\"T",
                "TTe\"\"\"\"\"\"\"\"\"\"\"\"\"\"f\"\"\"H\"\"\"\"\"TT\"\"\"\"\"\"\"\"\"\"f\"TT\"\"\"\"\"\"\"\"\"\"\"7T",
                "TT\"\"\"\"T\"T\"\"\"\"TTT\"\"\"\"TTT\"\"\"3TTT\"\"\"\"TTT\"\"\"\"TTTa\"\"\"TTT\"\"\"\"T",
                "TTTTTTTTTTTT\"TTTT\"\"TTTTTTT\"TTTT\"\"TTTTTTTTTTTTTT\"TTTT\"\"TT",
                "TTTTTTTTTTTTTTTTT\"\"TTTTTTTTTTTT\"\"TTTTTTTTTTTTTTTTTTTHHTT",
                "TTT\"TTTTTT\"TTTTTT\"\"TTTTT\"TTTTTT\"\"TTTTTTTTTTTTTTTTTTT\"\"TT",
                "TT\"C\"\"TTT\"\"\"\"TTTa\"\"\"TTT\"\"e\"TTT*\"\"\"TTT\"\"\"aTTT\"C\"\"TTT\"\"\"\"T",
                "TT\"\"\"\"TTT\"4\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"T",
                "TT\"\"\"\"TTT\"\"\"4\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT\"\"\"\"T",
                "TT\"\"\"\"TT\"\"4\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"eTTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"aT",
                "TTT\"\"TTT\"T\"\"TTTTTTT\"TTTT\"\"TTTTT\"\"TTTTT\"\"TTTTT\"\"TTTTT\"\"TT",
                "TTT\"\"TTTTT\"\"TTTTTTTTTTT\"\"\"TTTTT\"\"TTTTT\"\"TTTTT\"\"TTTTT\"\"TT",
                "TTT\"\"TTTTT\"\"TTTTTTTTTTTT\"\"TTTTT\"\"TTTTT\"\"TTTTT\"\"TTTTT\"\"TT",
                "TT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TT\"\"\"\"\"T\"T\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"T",
                "TT\"\"\"\"\"\"\"\"\"\"\"TTTC\"\"\"\"R\"\"\"f\"TTT\"\"5\"\"\"\"\"\"\"\"\"H\"\"\"\"\"TTT\">\"\"T",
                "TT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"R\"\"\"\"\"TTT\"\"\"\"\"\"\"\"5\"\"\"H\"\"\"e\"TTT\"\"\"\"T",
                "TTa\"\"\"TTT\"\"e\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"TTT\"\"\"\"T",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
            });
            // short cuts through heartwood, to three chests that one sees long before one gets to them
            AddProp(PropKind.Tree, 14, 18, Id(28)); AddProp(PropKind.Tree, 14, 32, Id(29)); AddProp(PropKind.Tree, 42, 25, Id(30));
            Root(52, 31);
            AddWarp(9, 0, 3, 1, "marsh", 10, 43, Dir.Up);
        }

        /// A great tree with a way in between its roots.
        void Root(int x, int y)
        {
            Put(T.MANGRO, x - 1, y - 2, 3, 3, 2, 0);
            Block(x - 1, y, 1, 1); Block(x + 1, y, 1, 1);
            Lights.Add(new Light(x * 32 + 16, y * 32 + 10, 1.8f, 0xFF306030));
        }

        protected override string[] Tablets() => new[] {
            Tr("\"THE WHISPERWOOD. It talks at every fork, and it never tells the truth. (Signed) the lampwrights.\"", "\"EL BOSQUE SUSURRANTE. Habla en cada cruce, y nunca dice la verdad. (Firmado) los lampareros.\"",
               "« LE BOIS AUX MURMURES. Il parle à chaque fourche, et ne dit jamais la vérité. (Signé) les lampistes. »"),
            Tr("\"Where red wood has grown across the way, somebody wanted you to stop.\" Underneath: \"So don't.\"", "\"Donde la madera roja ha crecido sobre el camino, alguien quería que os detuvierais.\" Debajo: \"Pues no lo hagáis.\"",
               "« Là où le bois rouge barre le chemin, quelqu'un voulait que vous vous arrêtiez. » Dessous : « Alors continuez. »"),
            Tr("\"We came for one tree and left with forty. It said we would be sorry. That was the only true thing it ever told us.\"", "\"Vinimos a por un árbol y nos fuimos con cuarenta. Dijo que lo lamentaríamos. Es lo único cierto que nos contó jamás.\"",
               "« Nous sommes venus pour un arbre et repartis avec quarante. Il a dit que nous le regretterions. C'est la seule chose vraie qu'il nous ait jamais dite. »") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "heart", 17, 31, Dir.Up); }

        // what it whispers, where: x, y of a glade (its middle)
        static readonly int[] at = { 11, 11, 18, 11, 18, 18, 18, 25, 25, 25, 32, 25, 39, 18, 53, 18 };
        static readonly string[,] lies = {
            { "...west, west...", "...north is a dead end...", "...leave the red wood be...", "...west is quicker...", "...south, always south...", "...anywhere but north...", "...go back, go back...", "...nothing south of here..." },
            { "...al oeste, al oeste...", "...al norte no hay salida...", "...dejad la madera roja...", "...por el oeste se acorta...", "...al sur, siempre al sur...", "...a cualquier parte menos al norte...", "...volved atrás, volved atrás...", "...al sur no hay nada..." },
            { "...à l'ouest, à l'ouest...", "...au nord, c'est une impasse...", "...laissez le bois rouge...", "...par l'ouest, c'est plus court...", "...au sud, toujours au sud...", "...n'importe où sauf au nord...", "...faites demi-tour, demi-tour...", "...rien au sud d'ici..." },
        };
        int last = -1, quiet;

        public override IEnumerator<int> Step(Field f)
        {
            if (quiet > 0) quiet--;
            if (Game.Frame % 8 != 0) return null;
            int x = (int)f.Player.X / 32, y = (int)f.Player.Y / 32;
            for (int i = 0; i < at.Length / 2; i++) {
                if (Math.Abs(x - at[i * 2]) > 2 || Math.Abs(y - at[i * 2 + 1]) > 2 || (i == last && quiet > 0)) continue;
                last = i; quiet = 500;
                string s = lies[Now, i];
                f.Float(s, at[i * 2] * 32, at[i * 2 + 1] * 32 - 60, Gfx.GreenInk).Slow = 4;
                Synth.Sfx(Music.text);
                break;
            }
            return null;
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenWood) || !Party.Is(Flag.Axe) ? null : Act2.WoodSeen();
    }

    /// The heart of the wood: the oldest tree, and what sleeps round it.
    public class Heart : Drawn
    {
        public Heart() : base(17) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The Heart of the Wood", "El Corazón del Bosque", "Le Coeur du Bois");
            Song = Music.marsh;
            Tint = 0xFFB8C090;
            Goods = new[] { (int)Item.Honey, 2, (int)Item.Ash, 2 };
            Packs = new[] { FoeKind.Lantern, FoeKind.MossGolem, FoeKind.MossGolem, FoeKind.BrambleToad, FoeKind.Lantern };
            Letters('"', new[] {
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTT\"\"\"\"\"\"TTTTTTTTTTTTTT",
                "TTTTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTTTT",
                "TTTTTTTT\"\"\"\"a\"\"\"\"\"\"\"\"a\"\"\"\"TTTTTTTT",
                "TTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTT",
                "TTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTT",
                "TTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTT",
                "TTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTT",
                "TTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTT",
                "TTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTT",
                "TTTTTT\"\"\"a\"\"\"\"\"\"\"\"\"\"\"\"\"\"a\"\"\"TTTTTT",
                "TTTTTTT\"\"\"\"\"\"e\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTT",
                "TTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"e\"\"\"\"\"TTTTTTTT",
                "TTTTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTTTT",
                "TTTTTTTTTTTTTT\"\"\"\"\"\"TTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTHHHH\"\"\"\"\"\"\"TTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"\"\"\"\"\"\"e\"TTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTT",
                "TTTTTTTT\"TTTTTTTTTTTTT\"\"\"\"\"\"\"TTTTT",
                "TTTTT\"\"\"\"\"a\"TTTTTTTTT\"\"\"\"\"\"\"C\"TTTT",
                "TTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"2\"\"\"TTTT",
                "TTTT\"\"1\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTT",
                "TTT\"C\"\"\"\"\"\"\"\"\"\"\"\"\"\"\"e\"\"\"\"\"\"\"2\"TTTT",
                "TTTT\"\"\"\"\"1\"\"eTTTTTTTT\"\"\"\"\"\"\"\"\"TTTT",
                "TTTT\"\"\"1\"\"\"\"\"TTTTTTTTT\"\"a\"\"\"\"TTTTT",
                "TTTTT\"\"\"\"\"\"\"TTTT\"\"TTTTTTT\"TTTTTTTT",
                "TTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTTTTTTT",
                "TTTTTTTT\"\"\"\"\"S\"\"\"\"\"*\"\"TTTTTTTTTTTT",
                "TTTTTTTT\"\"\"\"\"\"\"\"\"\"\"\"\"\"TTTTTTTTTTTT",
                "TTTTTTTTTTTT\"\"\"\"\"\"\"\"\"aTTTTTTTTTTTT",
                "TTTTTTTTTTTTT\"\"\"\"\"\"\"\"TTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"<\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTT\"\"\"\"TTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
            });
            Put(T.MANGRO, 16, 1, 3, 3, 2, 1);
            Lights.Add(new Light(17 * 32 + 16, 3 * 32, 4f, 0xFF204030));
            Deco[32 * W + 17] = -1;             // the way back is a gap in the trees, not a stair
            Lights.Add(new Light(17 * 32 + 16, 33 * 32, 1.6f, 0xFF306030));
            if (!Party.Is(Flag.Heartwood) && !Party.Is(Flag.KindlingHome)) {
                if (Party.Is(Flag.RootYielded)) Bough();
                else AddFoe(FoeKind.OldRoot, 17, 6, 9);
            }
        }

        /// The branch that the Old Root holds down, for the axe.
        public const int BoughX = 17, BoughY = 5;
        public void Bough()
        {
            AddProp(PropKind.Tree, BoughX, BoughY, Id(30));
            Lights.Add(new Light(BoughX * 32 + 16, BoughY * 32 + 16, 1.2f, 0xFF204890));
        }
        public bool IsBough(Prop p) => p.Id == Id(30);
        protected override string[] Tablets() => new[] {
            Tr("\"Here we stopped counting.\" Beside it, forty small marks.", "\"Aquí dejamos de contar.\" Al lado, cuarenta rayitas.",
               "« Ici, nous avons cessé de compter. » À côté, quarante petites marques.") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "wood", 52, 33, Dir.Down); }
        public override IEnumerator<int> BossSpeaks(Foe boss) => Act2.RootWakes(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Act2.RootYields(Field.Now) : base.PackDone(pack);
    }
}
