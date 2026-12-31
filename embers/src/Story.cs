// Story.cs -- what people say and what happens: every scene is an iterator that the field runs,
// a step each time its wait is over.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Story
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PKeeper = 4, PMerch = 5, PMaster = 6, PShade = 7;

        // who says it, in each language
        static int Rafi(string en, string es, string fr) => Dialog.Say("RAFI", PRafi, Tr(en, es, fr));
        static int Noor(string en, string es, string fr) => Dialog.Say("NOOR", PNoor, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Party.Is(Flag.TikStays) ? 0 : Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int Elder(string en, string es, string fr) => Dialog.Say(Tr("ELDER", "ANCIANO", "ANCIEN"), PElder, Tr(en, es, fr));
        static int Keeper(int portrait, string en, string es, string fr) => Dialog.Say(Tr("KEEPER", "POSADERA", "AUBERGISTE"), portrait, Tr(en, es, fr));
        static int Yusuf(string en, string es, string fr) => Dialog.Say("YUSUF", PMerch, Tr(en, es, fr));
        static int Safa(string en, string es, string fr) => Dialog.Say(Tr("MASTER SAFA", "MAESTRA SAFA", "MAÎTRESSE SAFA"), PMaster, Tr(en, es, fr));
        static int Shade(string en, string es, string fr) => Dialog.Say(Tr("SHADE", "SOMBRA", "OMBRE"), PShade, Tr(en, es, fr));
        static int Tell(string en, string es, string fr) => Dialog.Tell(Tr(en, es, fr));

        // ---- the beginning
        public static IEnumerator<int> Opening(Field f)
        {
            Npc elder = Find(f, "elder"), noor = Find(f, "noor");
            yield return Wait.Fade;
            yield return Tell("For nine hundred years the Great Lamp of Nurabad burned, and every hearth in the land of Qasira was lit from it.\nThis evening, between one breath and the next, it went out.",
                              "Durante novecientos años ardió la Gran Lámpara de Nurabad, y de ella se encendió cada hogar de la tierra de Qasira.\nEsta tarde, entre un suspiro y el siguiente, se apagó.",
                              "Pendant neuf cents ans, la Grande Lampe de Nurabad a brûlé, et tous les foyers de Qasira y ont été allumés.\nCe soir, entre un souffle et le suivant, elle s'est éteinte.");
            f.Player.WalkTo(f.Player.X, f.Player.Y - 70, 2);
            yield return Wait.Walk;
            elder.Show(0);
            elder.Face(f.Player);
            Synth.Sfx(Music.cursor);
            yield return 50;
            yield return Elder("Rafi! There you are. Tell me you still have that sabre.",
                               "¡Rafi! Por fin. Dime que aún tienes ese sable.",
                               "Rafi ! Te voilà. Dis-moi que tu as toujours ce sabre.");
            yield return Rafi("Right here. What happened to the Lamp?",
                              "Aquí está. ¿Qué le ha pasado a la Lámpara?",
                              "Il est là. Qu'est-il arrivé à la Lampe ?");
            yield return Elder("Something made of smoke came down on it, bit out the ember, and was gone. South, to the old cistern under the dunes. I watched it happen. I could not even shout.",
                               "Algo hecho de humo cayó sobre ella, le arrancó la brasa de un mordisco y se fue. Al sur, a la vieja cisterna bajo las dunas. Lo vi todo, y no pude ni gritar.",
                               "Une chose faite de fumée s'est abattue dessus, a croqué la braise et a filé. Au sud, vers la vieille citerne sous les dunes. J'ai tout vu. Je n'ai même pas pu crier.");
            yield return Elder("And not only ours. I stood here and counted. The beacon on the canyon, the lamps on the Reed Sea, the fires in the dunes... one after another, all along the sky, dark.",
                               "Y no solo la nuestra. Me quedé aquí contando. El faro del cañón, las lámparas del Mar de Juncos, los fuegos de las dunas... uno tras otro, por todo el horizonte, a oscuras.",
                               "Et pas seulement la nôtre. Je suis resté ici, et j'ai compté. Le phare du canyon, les lampes de la Mer de Roseaux, les feux des dunes... l'un après l'autre, tout le long du ciel, éteints.");
            noor.Show(3);
            yield return 40;
            yield return Noor("That was a Shade, Grandfather. A lamp-eater. Every village in Qasira has one ember of the Lamp, and it took them all. The longer it keeps them, the stronger it gets.",
                              "Eso era una Sombra, abuelo. Una devoralámparas. Cada pueblo de Qasira guarda una brasa de la Lámpara, y se las ha llevado todas. Cuanto más tiempo las tenga, más fuerte será.",
                              "C'était une Ombre, grand-père. Une mangeuse de lampes. Chaque village de Qasira a une braise de la Lampe, et elle les a toutes prises. Plus elle les garde, plus elle devient forte.");
            yield return Elder("And the longer we're without them, the bolder the beasts. Someone has to bring them back, Rafi. Tonight.",
                               "Y cuanto más tiempo estemos sin ellas, más osadas serán las bestias. Alguien tiene que traerlas, Rafi. Esta noche.",
                               "Et plus nous en sommes privés, plus les bêtes s'enhardissent. Quelqu'un doit les rapporter, Rafi. Cette nuit.");
            yield return Dialog.Ask("NOOR", PNoor, Tr("You can't cut smoke, you know. Not with just a sabre. But I've tended that flame my whole life, and I know what it does to shadows. Take me with you.",
                                                      "El humo no se corta, ¿sabes? No con un sable y nada más. Pero llevo toda la vida cuidando esa llama, y sé lo que les hace a las sombras. Llévame contigo.",
                                                      "On ne coupe pas la fumée, tu sais. Pas avec un simple sabre. Mais je m'occupe de cette flamme depuis toujours, et je sais ce qu'elle fait aux ombres. Emmène-moi."),
                                    Tr("I'd be glad to.", "Encantado.", "Avec plaisir."), Tr("It's dangerous out there.", "Es peligroso.", "C'est dangereux, dehors."));
            if (Dialog.Picked == 1)
                yield return Noor("Then it's lucky you'll have me there.", "Entonces menos mal que estaré yo.", "Alors tu as de la chance, je serai là.");
            noor.WalkTo(f.Player.X + 26, f.Player.Y, 2);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(noor);
            Party.Join(1);
            f.Regroup(noor.X, noor.Y);
            Synth.Play(Music.join);
            yield return Tell("Noor, keeper of the flame, has joined you!", "¡Noor, guardiana de la llama, se une a ti!", "Noor, gardienne de la flamme, se joint à vous !");
            yield return Elder("Before you go: take these rupees and see Yusuf, east of the square. Good steel is worth more than good luck. And the Guild of Three Roads can teach you new ways to fight.",
                               "Antes de irte: toma estas rupias y visita a Yusuf, al este de la plaza. Más vale buen acero que buena suerte. Y en el Gremio de los Tres Caminos aprenderás otras formas de luchar.",
                               "Avant de partir : prends ces roupies et va voir Yusuf, à l'est de la place. Bon acier vaut mieux que bonne chance. Et la Guilde des Trois Voies peut t'apprendre de nouvelles façons de combattre.");
            Party.Gold += 60;
            Synth.Sfx(Music.coin);
            yield return Tell("Received 60 rupees!\nPress START at any time to see your party, your gear, your techs, and what each item in your bag does, or Y to see the map.",
                              "¡Recibes 60 rupias!\nPulsa START cuando quieras para ver tu grupo, tu equipo, tus técnicas y para qué sirve cada objeto de la bolsa, o Y para ver el mapa.",
                              "Vous recevez 60 roupies !\nAppuyez sur START à tout moment pour voir votre groupe, votre équipement, vos techniques et l'effet de chaque objet du sac, ou sur Y pour voir la carte.");
            Party.Set(Flag.MetElder);
            Party.Set(Flag.NoorJoined);
            f.PlayMusic();
        }

        static Npc Find(Field f, string id)
        {
            foreach (Npc n in f.Map.Npcs) if (n.Id == id) return n;
            throw new InvalidOperationException("Nobody here is called " + id);
        }

        /// What the seer sees for five rupees: always the next trouble on the road, and a true word about it
        /// (the weak spots are those of FoeInfo; tests/play.sh, seer).
        public static string Fortune()
        {
            if (Party.Is(Flag.OilHome)) return Tr("I see... oh. Oh, look at that. No charge.", "Veo... oh. Oh, mirad eso. Invita la casa.", "Je vois... oh. Oh, regardez ça. C'est offert.");
            if (Party.Is(Flag.Oil)) return Tr("Something very sad that somebody gave you, and it isn't sad any more. Hurry home, dear. She's burning the last of the kindling.", "Algo muy triste que alguien os ha dado, y ya no es triste. Corred a casa. La chica está quemando las últimas astillas.",
                                              "Quelque chose de très triste, qu'on vous a donné, et qui n'est plus triste. Rentrez vite. Elle brûle le dernier petit bois.");
            if (Party.Is(Flag.TikStays)) return Tr("Four little lights at the bottom of everything. They bite. Lights hate the dark, dear, so take some with you. Oh. You have. Good evening, sir.", "Cuatro lucecitas en el fondo de todo. Muerden. Las luces odian la oscuridad, así que lleva un poco contigo. Ah. Ya la llevas. Buenas noches, señor.",
                                                   "Quatre petites lumières au fond de tout. Elles mordent. Les lumières détestent le noir, alors emportes-en un peu. Oh. C'est fait. Bonsoir, monsieur.");
            if (Party.Is(Flag.ShadeLamp)) return Tr("White. Just white. I'm not being mysterious, that's all there is. Follow the only thing in it that isn't.", "Blanco. Solo blanco. No me hago la misteriosa, es que no hay más. Seguid lo único que no lo sea.",
                                                    "Du blanc. Rien que du blanc. Je ne fais pas de mystères, il n'y a que ça. Suivez la seule chose qui n'est pas blanche.");
            if (Party.Is(Flag.WickHome)) return Tr("I see... a chair. Three chairs. Sit down before she tells you. That's all I'm saying. That's all I CAN say. Off you go.", "Veo... una silla. Tres sillas. Sentaos antes de que os lo cuente. No digo más. No PUEDO decir más. Hala, marchaos.",
                                                   "Je vois... une chaise. Trois chaises. Asseyez-vous avant qu'elle parle. Je n'en dis pas plus. Je ne PEUX pas en dire plus. Allez, filez.");
            if (Party.Is(Flag.Wick)) return Tr("Something in your pocket is humming. That's not a vision. I can hear it from here. Take it to the girl at the Lamp!", "Algo tararea en vuestro bolsillo. No es una visión, lo oigo desde aquí. ¡Llevádselo a la chica de la Lámpara!",
                                               "Quelque chose fredonne dans ta poche. Ce n'est pas une vision. Je l'entends d'ici. Porte-le à la fille de la Lampe !");
            if (Party.Is(Flag.VeilBeaten)) return Tr("Three spools, and an order to them. Read the stone, dear. I don't do puzzles. I have my pride.", "Tres carretes, y tienen su orden. Lee la piedra, cielo. Yo no hago acertijos. Tengo mi orgullo.",
                                                     "Trois bobines, et un ordre. Lis la pierre, mon petit. Moi, je ne fais pas les énigmes. J'ai ma fierté.");
            if (Party.Is(Flag.SeenLoom)) return Tr("Somebody waiting, wrapped up in it, wings and all. A blade goes in and comes out, and nothing's changed. It has waited so long in the dark that it can't bear light. When the threads pull tight, guard.", "Alguien que espera, envuelto en su espera, con alas y todo. El acero entra y sale, y nada cambia. Lleva tanto esperando a oscuras que no soporta la luz. Cuando los hilos se tensen, defendeos.",
                                                   "Quelqu'un qui attend, enveloppé dedans, avec les ailes et tout. Une lame entre et ressort, et rien n'a changé. À force d'attendre dans le noir, il ne supporte plus la lumière. Quand les fils se tendent, garde.");
            if (Party.Is(Flag.SeenQamar)) return Tr("A house full of thread. It asks who you are, and one answer isn't enough. Can you be three people, dear? You've got the hair for it.", "Una casa llena de hilo. Pregunta quién eres, y no le basta una respuesta. ¿Sabrías ser tres personas, cielo? El pelo lo tienes.",
                                                    "Une maison pleine de fil. Elle demande qui tu es, et une seule réponse ne suffit pas. Tu peux être trois personnes, mon petit ? Tu as la coiffure pour.");
            if (Party.Is(Flag.KindlingHome)) return Tr("Threads. Blue ones, on a loom a very long way from here, and white ground all the way to it. Take water. Is your ghost well? Give her my best.", "Hilos. Azules, en un telar muy lejos de aquí, y suelo blanco hasta llegar. Llevad agua. ¿Está bien vuestra fantasma? Dadle recuerdos.",
                                                       "Des fils. Bleus, sur un métier très loin d'ici, et du sol blanc tout du long. Emporte de l'eau. Ton fantôme va bien ? Donne-lui le bonjour.");
            if (Party.Is(Flag.Heartwood)) return Tr("A keeper by a cold lamp, pretending she isn't waiting. Go home. That one was free, really, but I've already put the money away.", "Una guardiana junto a una lámpara fría, haciendo como que no espera. Volved a casa. Esta era gratis, la verdad, pero ya he guardado el dinero.",
                                                    "Une gardienne près d'une lampe froide, qui fait semblant de ne pas attendre. Rentre chez toi. Celle-là était gratuite, en vrai, mais j'ai déjà rangé l'argent.");
            if (Party.Is(Flag.SeenWood) && Party.Is(Flag.Axe)) return Tr("Roots, and more roots, and all of them talking. The oldest one is afraid of fire. When it takes a deep breath, so should you: guard.", "Raíces y más raíces, y todas hablan. La más vieja teme al fuego. Cuando tome aliento, defendeos.",
                                                            "Des racines, encore des racines, et toutes qui parlent. La plus vieille a peur du feu. Quand elle prend une grande inspiration, fais pareil : garde.");
            if (Party.Is(Flag.Axe)) return Tr("A forest, and somebody in it giving directions. Whatever it tells you, it's lying. I'd know. Professionally.", "Un bosque, y alguien dentro que da indicaciones. Os diga lo que os diga, miente. Yo de eso entiendo. Por mi oficio.",
                                              "Une forêt, et quelqu'un dedans qui indique le chemin. Quoi qu'on t'y dise, c'est un mensonge. Je m'y connais. C'est mon métier.");
            if (Party.Is(Flag.StarIron)) return Tr("A hammer coming down on a star. Ooh, and the smith's hitting his thumb. No, wait, that's next week. Don't tell him.", "Un martillo que golpea una estrella. Uy, y el herrero se da en el pulgar. No, esperad, eso es la semana que viene. No se lo digáis.",
                                                   "Un marteau qui s'abat sur une étoile. Ouh, et le forgeron se tape sur le pouce. Non, attends, ça, c'est la semaine prochaine. Ne lui dis pas.");
            if (Party.Is(Flag.MetBashir)) return Tr("Iron, standing in the dark, on guard. It's been there so long that it's forgotten why. It's slow, and it can't stand sparks.", "Hierro, de pie en la oscuridad, montando guardia. Lleva tanto tiempo que ha olvidado por qué. Es lento, y no soporta las chispas.",
                                                    "Du fer, debout dans le noir, qui monte la garde. Il est là depuis si longtemps qu'il a oublié pourquoi. Il est lent, et il ne supporte pas les étincelles.");
            if (Party.Is(Flag.SamiraJoined)) return Tr("A hammer hanging on a wall. A cold forge. And who's that behind you? ...Oh! Good evening, madam. I didn't see you. That's embarrassing, in my line of work.", "Un martillo colgado en la pared. Una fragua fría. ¿Y quién es esa de ahí detrás? ...¡Ah! Buenas noches, señora. No la había visto. En mi oficio, qué vergüenza.",
                                                       "Un marteau accroché au mur. Une forge froide. Et qui est-ce, derrière toi ? ...Oh ! Bonsoir, madame. Je ne vous avais pas vue. C'est gênant, dans mon métier.");
            if (Party.Is(Flag.LampFailed)) return Tr("I saw the Lamp lit. I did! I just didn't look at what came after. I'm sorry. ...I see a woman asleep under a stone, in the dunes. She has the answer. Knock politely.", "Vi la Lámpara encendida. ¡La vi! Pero no miré lo que venía después. Lo siento. ...Veo a una mujer dormida bajo una piedra, en las dunas. Ella tiene la respuesta. Llamad con educación.",
                                                     "J'ai vu la Lampe allumée. Si, si ! Je n'ai juste pas regardé la suite. Pardon. ...Je vois une femme endormie sous une pierre, dans les dunes. Elle a la réponse. Frappe poliment.");
            if (Party.Is(Flag.SealsSet) || Party.Seals == 3) return Tr("Two eyes in black smoke. It hates light. When the ember in its chest flares up, stop attacking and guard. All of you.", "Dos ojos en humo negro. Odia la luz. Cuando la brasa de su pecho se avive, dejad de atacar y defendeos. Todos.",
                                                            "Deux yeux dans une fumée noire. Elle déteste la lumière. Quand la braise s'embrase dans sa poitrine, arrêtez d'attaquer et mettez-vous en garde. Tous.");
            if (Party.Is(Flag.SealMoon)) return !Party.Is(Flag.SeenPalace) ? Tr("Thorns in the west, and a house under them. A very grand one. I'd wear something that doesn't burn.", "Zarzas al oeste, y una casa debajo. Una muy señorial. Yo no llevaría nada que arda.",
                                                            "Des épines à l'ouest, et une maison dessous. Très chic. Moi, je mettrais quelque chose qui ne brûle pas.") :
                Tr("A king made of noon. Fire only cheers him up, so bring him something cold. He's been hot for nine hundred years.", "Un rey hecho de mediodía. El fuego solo lo anima, así que llevadle algo frío. Lleva novecientos años pasando calor.",
                   "Un roi fait de midi. Le feu ne fait que le réjouir, alors apporte-lui du froid. Il a chaud depuis neuf cents ans.");
            if (Party.Is(Flag.SealStar)) return !Party.Is(Flag.SeenMarsh) ? Tr("Water, to the west. A lot of it. And you, sitting on... is that the tortoise? He looks so proud.", "Agua, al oeste. Muchísima. Y vosotros sentados encima de... ¿eso es la tortuga? Qué orgullosa va.",
                                                            "De l'eau, à l'ouest. Beaucoup d'eau. Et toi, assis sur... c'est la tortue ? Il a l'air si fier.") :
                Tr("The moon at the bottom of a well, with something long curled around it. Ice won't trouble it. Sparks will. It lives in water, after all.", "La luna en el fondo de un pozo, y algo muy largo enroscado en ella. El hielo no le molesta. Las chispas sí. Al fin y al cabo, vive en el agua.",
                   "La lune au fond d'un puits, avec quelque chose de long enroulé autour. La glace ne lui fera rien. Les étincelles, si. Elle vit dans l'eau, après tout.");
            if (Party.Is(Flag.SeenCanyon)) return Tr("Planets, going round and round indoors. They're brass, and brass is no friend of sparks. When they all line up, guard.", "Planetas que dan vueltas bajo techo. Son de latón, y al latón no le gustan las chispas. Cuando se alineen todos, defendeos.",
                                                     "Des planètes qui tournent en rond à l'intérieur. Elles sont en laiton, et le laiton n'aime pas les étincelles. Quand elles s'alignent toutes, garde.");
            if (Party.Is(Flag.SawDoor)) return Tr("A door with three empty eyes. And red cliffs, east of here, behind a wall that's mostly cracks. Your round friend has a hard head, hasn't he?", "Una puerta con tres ojos vacíos. Y riscos rojos, al este, tras un muro lleno de grietas. Vuestro amigo redondo tiene la cabeza dura, ¿no?",
                                                  "Une porte aux trois yeux vides. Et des falaises rouges, à l'est, derrière un mur qui est surtout fait de fentes. Ton ami tout rond a la tête dure, non ?");
            if (Party.Is(Flag.TikJoined)) return Tr("Three little fires in a wet place, and a gate that's waiting for all of them. That's you with the matches, isn't it?", "Tres fuegos pequeños en un sitio húmedo, y una puerta que los espera a todos. El de las cerillas eres tú, ¿verdad?",
                                                    "Trois petits feux dans un endroit humide, et une grille qui les attend tous. C'est toi qui as les allumettes, non ?");
            if (Party.Is(Flag.KeyTaken)) return Tr("I see a friend you haven't met. He's been asleep for a very long time. He's... round? Look in the west.", "Veo a un amigo que aún no conoces. Lleva muchísimo tiempo dormido. Es... ¿redondo? Busca en el oeste.",
                                                   "Je vois un ami que tu ne connais pas encore. Il dort depuis très longtemps. Il est... rond ? Cherche à l'ouest.");
            return Tr("I see fangs, and a man in a veil. Jackals hate fire. And every so often the man strikes twice, so stay healthy.", "Veo colmillos, y a un hombre con velo. Los chacales odian el fuego. Y el hombre a veces golpea dos veces: no descuides tus heridas.",
                      "Je vois des crocs, et un homme voilé. Les chacals détestent le feu. Et de temps en temps, l'homme frappe deux fois, alors reste en forme.");
        }

        // ---- the town
        public static IEnumerator<int> Town(Field f, Npc n)
        {
            bool lit = Party.Is(Flag.LampLit), key = Party.Is(Flag.KeyTaken), tik = Party.Is(Flag.TikJoined);
            string who;
            switch (n.Id) {
            case "elder":
                if (lit) yield return Elder("Look at it burn! Even the moths are celebrating.", "¡Mira cómo arde! Hasta las polillas están de fiesta.",
                                            "Regardez-la brûler ! Même les papillons de nuit font la fête.");
                else if (Party.Seals == 3) yield return Elder("All three seals! Then go, before I start making a speech.", "¡Los tres sellos! Pues id, antes de que empiece a dar un discurso.",
                                                            "Les trois sceaux ! Alors partez, avant que je me lance dans un discours.");
                else if (Party.Is(Flag.SealSun) || Party.Is(Flag.MetSamira)) yield return Elder("So that's what we've been living on. My father made me promise never to ask where the flame came from. I should have asked.", "Así que de eso vivíamos. Mi padre me hizo prometer que nunca preguntaría de dónde salió la llama. Debí preguntar.",
                                                            "Voilà donc de quoi nous vivions. Mon père m'a fait promettre de ne jamais demander d'où venait la flamme. J'aurais dû demander.");
                else if (Party.Is(Flag.SawDoor)) yield return Elder("Three seals... We had a nursery rhyme about them. \"Star on the tower, Moon on the water, Sun in the sand where the King lies down.\" I thought it was about bedtime.", "Tres sellos... Había una nana sobre ellos. \"La Estrella en la torre, la Luna en el agua, el Sol en la arena donde duerme el Rey.\" Yo creía que era para ir a la cama.",
                                                            "Trois sceaux... Nous avions une comptine là-dessus. « Étoile sur la tour, Lune sur l'eau qui dort, Soleil dans le sable où le Roi dort encore. » Moi qui croyais que ça parlait juste d'aller au lit.");
                else if (tik) yield return Elder("Is that a tortoise? ...Good evening, sir. Any friend of Rafi's.", "¿Eso es una tortuga? ...Buenas noches, caballero. Los amigos de Rafi son mis amigos.",
                                                 "C'est une tortue ? ...Bonsoir, monsieur. Les amis de Rafi sont les miens.");
                else if (key) yield return Elder("You have the key? Good. Lampwrights built that cistern, and their doors open to light. If you find one with no keyhole, look for something to set on fire.",
                                                 "¿Tienes la llave? Bien. Esa cisterna la hicieron los lampareros, y sus puertas se abren con luz. Si encuentras una sin cerradura, busca algo que encender.",
                                                 "Vous avez la clé ? Bien. Les lampistes ont bâti cette citerne, et leurs portes s'ouvrent à la lumière. Si vous en trouvez une sans serrure, cherchez quelque chose à allumer.");
                else yield return Elder("The cistern is south, past the cliffs, behind a bronze gate. Zahir's bandits stole the key years ago. They camp in the east of the dunes.\nDon't rush at him. Fight a few beasts first, buy some decent gear, and rest at the inn.",
                                        "La cisterna está al sur, pasados los riscos, tras una puerta de bronce. Los bandidos de Zahir robaron la llave hace años. Acampan al este de las dunas.\nNo te lances a por él. Lucha antes con unas cuantas bestias, compra buen equipo y descansa en la posada.",
                                        "La citerne est au sud, passé les falaises, derrière une grille de bronze. Les bandits de Zahir ont volé la clé il y a des années. Ils campent à l'est des dunes.\nNe lui fonce pas dessus. Combats d'abord quelques bêtes, achète du bon matériel, et repose-toi à l'auberge.");
                break;
            case "guard":
                who = Tr("GUARD", "GUARDIA", "GARDE");
                yield return Dialog.Say(who, -1, lit ? Tr("Quiet night. I could get used to these.", "Noche tranquila. Podría acostumbrarme.", "Une nuit calme. Je pourrais m'y habituer.") :
                    Tr("A beast on its own? Use your sabre (A), or a spark from your rod (X) if you'd rather keep your distance.\nA pack is another matter. Hit them before they notice you and you'll get the first move.",
                       "¿Una bestia sola? Usa el sable (A), o una chispa de la vara (X) si prefieres no acercarte.\nUna manada es otra cosa. Golpea antes de que te vean y tendrás el primer turno.",
                       "Une bête toute seule ? Prends ton sabre (A), ou une étincelle du bâton (X) si tu préfères garder tes distances.\nUne meute, c'est autre chose. Frappe avant qu'elle te voie, et tu joueras en premier."));
                break;
            case "kid":
                yield return Dialog.Say(Tr("KID", "NIÑO", "ENFANT"), -1, lit ? Tr("When I grow up, I'm going to be a lamp!", "¡De mayor quiero ser lámpara!", "Quand je serai grand, je serai une lampe !") :
                    Tr("Hold B to run! I'm the fastest in all Qasira. Except for one camel.", "¡Mantén B para correr! Soy el más rápido de Qasira. Bueno, menos un camello.",
                       "Reste sur B pour courir ! Je cours plus vite que tout Qasira. Sauf un chameau."));
                n.Show(2);
                break;
            case "lady":
                yield return Dialog.Say(Tr("LADY", "SEÑORA", "DAME"), -1, lit ? Tr("I've left every shutter open tonight. Let it all in, I say.", "Hoy he dejado abiertas todas las ventanas. Que entre la luz.",
                                                            "J'ai laissé tous les volets ouverts, ce soir. Que ça entre, moi je dis.") :
                    Tr("My grandmother was an adventurer. She always said two friends striking together are worth ten striking alone.\nYou both have to be ready, though. That was the hard part, she said.",
                       "Mi abuela fue aventurera. Decía que dos amigos que golpean juntos valen por diez que golpean solos.\nEso sí, los dos tienen que estar listos. Esa era la parte difícil, decía.",
                       "Ma grand-mère était aventurière. Elle disait que deux amis qui frappent ensemble en valent dix qui frappent seuls.\nMais il faut être prêts tous les deux. C'était le plus dur, disait-elle."));
                break;
            case "seer":
                who = Tr("SEER", "VIDENTE", "VOYANTE");
                n.Show(1);
                yield return Dialog.Ask(who, -1, Tr("I see... I see... five rupees. After that I'll see a lot more.", "Veo... veo... cinco rupias. Después veré mucho más.",
                                                    "Je vois... je vois... cinq roupies. Après, j'en verrai bien davantage."),
                                        Tr("Pay 5 rupees", "Pagar 5 rupias", "Payer 5 roupies"), Tr("No, thanks", "No, gracias", "Non merci"));
                if (Dialog.Picked == 1) break;
                if (Party.Gold < 5) { Synth.Sfx(Music.buzz); yield return Dialog.Say(who, -1, Tr("I see an empty purse.", "Veo una bolsa vacía.", "Je vois une bourse vide.")); break; }
                Party.Gold -= 5;
                Synth.Sfx(Music.coin);
                yield return Dialog.Say(who, -1, Fortune());
                break;
            case "merch":
                who = Tr("FRUIT SELLER", "FRUTERO", "MARCHAND DE FRUITS");
                if (Party.Is(Flag.Figs) && !Party.Is(Flag.FigsDone)) {
                    Party.Set(Flag.FigsDone);
                    yield return Dialog.Say(who, -1, Tr("Blue figs! Do you know what these are worth? ...No? Good. Here, take something for your trouble.", "¡Higos azules! ¿Sabéis lo que valen? ...¿No? Mejor. Tomad, por las molestias.",
                                                        "Des figues bleues ! Vous savez ce que ça vaut ? ...Non ? Tant mieux. Tenez, pour votre peine."));
                    foreach (Hero h in Party.All) { h.MaxMp += 6; h.Mp += 6; }
                    Party.Gold += 200;
                    Synth.Sfx(Music.levelup);
                    yield return Tell("You get 200 rupees and one blue fig to share. Everyone's MP goes up by 6 for good.", "Recibís 200 rupias y un higo azul para compartir. Los PM de todos suben 6 para siempre.",
                                      "Vous recevez 200 roupies et une figue bleue à partager. Chacun gagne 6 PM pour toujours.");
                    break;
                }
                if (Party.Is(Flag.SealStar) && !Party.Is(Flag.FigsDone)) {
                    Party.Set(Flag.FigsAsked);
                    yield return Dialog.Say(who, -1, Tr("You travel now, I hear! If you're ever across the water, a woman called Salma grows blue figs. Bring me a crate and I'll make it worth your while.", "¡He oído que ahora viajáis! Si algún día cruzáis el agua, una mujer llamada Salma cultiva higos azules. Traedme una caja y os compensaré.",
                                                        "Vous voyagez, à ce qu'on dit ! Si un jour vous passez l'eau, une certaine Salma fait pousser des figues bleues. Rapportez-m'en un cageot, vous ne le regretterez pas."));
                    break;
                }
                yield return Dialog.Say(who, -1, Tr("Figs! Melons! In this light you can't even see the bruises!", "¡Higos! ¡Melones! ¡Con esta luz ni se les ven los arañazos!",
                                                    "Des figues ! Des melons ! Avec cette lumière, on ne voit même pas les coups !"));
                break;
            case "driver":
                if (Party.Is(Flag.CamelBell) && !Party.Is(Flag.BellGiven)) {
                    who = Tr("CAMEL DRIVER", "CAMELLERO", "CHAMELIER");
                    yield return Dialog.Say(who, -1, Tr("That's Duchess's bell! She lost it in the Red Canyon, and she hasn't left the square since. Look at her, she's smiling. That's smiling.", "¡Es el cencerro de Duquesa! Lo perdió en el Cañón Rojo, y desde entonces no ha salido de la plaza. Mírala, está sonriendo. Eso es sonreír.",
                                                        "C'est la cloche de Duchesse ! Elle l'a perdue dans le Canyon Rouge, et depuis elle n'a plus quitté la place. Regarde-la, elle sourit. Ça, c'est un sourire."));
                    Party.Set(Flag.BellGiven);
                    yield return Dialog.Say(who, -1, Tr("Take this whistle. Blow it anywhere under the sky, and she'll carry you wherever you've already been.", "Toma este silbato. Sóplalo en cualquier sitio a cielo abierto y te llevará a donde ya hayas estado.",
                                                        "Prends ce sifflet. Souffle dedans n'importe où à ciel ouvert, et elle te portera partout où tu es déjà allé."));
                    IEnumerator<int> got = Quest.GetTool(f, Flag.Whistle);
                    while (got.MoveNext()) yield return got.Current;
                    break;
                }
                yield return Dialog.Say(Tr("CAMEL DRIVER", "CAMELLERO", "CHAMELIER"), -1, lit ? Tr("She let me ride her today! It must be the light.", "¡Hoy me ha dejado montarla! Debe de ser la luz.",
                                                            "Elle m'a laissé la monter, aujourd'hui ! Ça doit être la lumière.") :
                    Tr("She won't take one step out of the square. Camels know things. They just never tell you what.", "No quiere dar ni un paso fuera de la plaza. Los camellos saben cosas. Lo que pasa es que nunca te las cuentan.",
                       "Elle ne veut pas faire un pas hors de la place. Les chameaux savent des choses. Seulement, ils ne disent jamais quoi."));
                break;
            }
        }

        public static IEnumerator<int> Inn(Field f, Npc keeper)
        {
            int portrait = f.Map.Name == "inn4" ? Gfx.MarsaKeeperPortrait
                : keeper.Row == Qamar.Weaver ? Gfx.QamarKeeperPortrait : PKeeper;
            int price = 4 + Party.All[0].Level * 2;
            yield return Dialog.Ask(Tr("KEEPER", "POSADERA", "AUBERGISTE"), portrait,
                                    Lang.Fr ? $"{f.Map.Title}, bienvenue, mon petit ! Le lit et la soupe aux lentilles, c'est {price} roupies. Et si tu veux, je note ton histoire dans le livre de la maison." : Lang.Es ? $"¡Bienvenido a {f.Map.Title}, cielo! Cama y sopa de lentejas por {price} rupias. Y si quieres, anoto tu historia en el libro de la casa."
                                            : $"Welcome to {f.Map.Title}, dear! A bed and lentil soup is {price} rupees. And I can write your story in the house book, if you like.",
                                    Tr("Sleep and save", "Dormir y guardar", "Dormir et sauvegarder"), Tr("Just save", "Solo guardar", "Juste sauvegarder"), Tr("Not tonight", "Esta noche no", "Pas ce soir"));
            if (Dialog.Picked == 2) yield break;
            if (Dialog.Picked == 0) {
                if (Party.Gold < price) { Synth.Sfx(Music.buzz); yield return Keeper(portrait, "Oh, dear, that's not quite enough. Come back when you've had better luck out there.", "Ay, cielo, no te llega. Vuelve cuando hayas tenido más suerte ahí fuera.",
                                                            "Oh, mon petit, ça ne fait pas le compte. Reviens quand tu auras eu plus de chance dehors."); yield break; }
                Party.Gold -= price;
                Synth.Play(Music.rest);
                Game.Blink(() => Party.RestAll());
                yield return 10;
                yield return Wait.Fade;
                while (Synth.IsPlaying(Music.rest)) yield return 10;
                f.PlayMusic();
            }
            Party.Rest(f.Map.Name, Checkpoint.Under(f.Player));
            yield return SlotMenu.Save();
            if (SlotMenu.Picked < 0) yield break;
            Party.Save(f.Map.Name, SlotMenu.Picked);
            Synth.Sfx(Music.save);
            yield return Keeper(portrait, "There, all written down. Mind the step on your way out!", "Listo, todo anotado. ¡Cuidado con el escalón al salir!",
                                "Voilà, tout est noté. Attention à la marche en sortant !");
        }

        public static IEnumerator<int> Shop(Field f)
        {
            if (f.Map.Name == "shop2") {
                yield return Dialog.Ask("NAILA", -1, Tr("Everything here floats, except the swords. Careful with the swords.", "Aquí todo flota, menos las espadas. Cuidado con las espadas.",
                                                        "Ici, tout flotte, sauf les épées. Attention aux épées."), Tr("Show me", "A ver", "Montrez-moi"), Tr("Goodbye", "Adiós", "Au revoir"));
                if (Dialog.Picked == 0) {
                    Game.Current = new ShopMenu(f, f.Map.Title, 4);
                    yield return 2;
                    yield return Dialog.Say("NAILA", -1, Tr("Dry your gear before you sleep. People never do.", "Secad el equipo antes de dormir. Nadie lo hace nunca.",
                                                            "Séchez votre équipement avant de dormir. Personne ne le fait jamais."));
                }
                yield break;
            }
            if (f.Map.Name == "shop4") {
                IEnumerator<int> daoud = Sea.Shop(f);
                while (daoud.MoveNext()) yield return daoud.Current;
                yield break;
            }
            if (f.Map.Name == "shop3") {
                IEnumerator<int> nizar = Qamar.Nizar(f);
                while (nizar.MoveNext()) yield return nizar.Current;
                yield break;
            }
            yield return Dialog.Ask("YUSUF", PMerch, Tr("Yusuf has everything! And if Yusuf doesn't have it, you don't need it!", "¡Yusuf lo tiene todo! ¡Y si Yusuf no lo tiene, es que no hace falta!",
                                                        "Yusuf a tout ! Et si Yusuf ne l'a pas, c'est que tu n'en as pas besoin !"),
                                    Tr("Show me", "A ver", "Montrez-moi"), Tr("Goodbye", "Adiós", "Au revoir"));
            if (Dialog.Picked == 0) {
                Game.Current = new ShopMenu(f, f.Map.Title, 3);
                yield return 2;
                yield return Yusuf("Come back alive! Dead customers never buy anything.", "¡Vuelve con vida! Los muertos no compran nada.",
                                   "Reviens vivant ! Les clients morts n'achètent jamais rien.");
                // (the author's idea)
                if (Party.All[3].Joined && !Party.Is(Flag.YusufTold)) {
                    Party.Set(Flag.YusufTold);
                    foreach (Actor a in f.Walkers) if (a.Row == Act2.SamiraRow) a.Dir = Dir.Up;
                    yield return 30;
                    yield return Dialog.Say("SAMIRA", 22, Tr("About that, dear...", "Sobre eso, cielo...", "À ce propos, mon cher..."));
                    yield return 50;
                    yield return Yusuf("...For madam, Yusuf makes an exception.", "...Con la señora, Yusuf hace una excepción.", "...Pour madame, Yusuf fait une exception.");
                }
            }
        }

        public static IEnumerator<int> Guild(Field f)
        {
            if (f.Map.Name == "guild2") {
                IEnumerator<int> layl = Qamar.MasterLayl(f);
                while (layl.MoveNext()) yield return layl.Current;
                yield break;
            }
            yield return Safa("Three roads start in this hall, and you can change from one to another whenever you like.\nThe FIGHTER hits hardest, and finds the weak spot twice as often. The MAGICIAN throws sparks, and gets some MP back every turn. The SAINT is tough, and heals everyone best.",
                              "De esta sala salen tres caminos, y puedes cambiar de uno a otro cuando quieras.\nEl LUCHADOR es quien más fuerte pega, y acierta en lo blando el doble de veces. El MAGO lanza chispas y recupera PM cada turno. El SANTO aguanta mucho y es quien mejor cura.",
                              "Trois voies partent de cette salle, et tu peux passer de l'une à l'autre quand tu veux.\nLe GUERRIER frappe le plus fort, et trouve le point faible deux fois plus souvent. Le MAGE lance des étincelles, et regagne des PM à chaque tour. Le SAINT est solide, et soigne mieux que personne.");
            IEnumerator<int> road = ChooseRoad(f, Tr("MASTER SAFA", "MAESTRA SAFA", "MAÎTRESSE SAFA"), PMaster,
                Tr("Happy where you are? Good. Not everyone can say that.", "¿Contento donde estás? Bien. No todos pueden decirlo.",
                   "Heureux où tu es ? Bien. Tout le monde ne peut pas en dire autant."));
            while (road.MoveNext()) yield return road.Current;
        }

        /// Rafi changes his class, or not: at the guild, in Qamar, at a road stone (who: null).
        public static IEnumerator<int> ChooseRoad(Field f, string who, int face, string stay)
        {
            yield return Dialog.Ask(who, face, Lang.Fr ? $"Pour l'instant, tu es {Party.ClassName}. Quelle voie veux-tu suivre ?" : Lang.Es ? $"Ahora mismo eres {Party.ClassName}. ¿Qué camino quieres seguir?" : $"Right now you're a {Party.ClassName}. Which road will you take?",
                                    Tr("Fighter", "Luchador", "Guerrier"), Tr("Magician", "Mago", "Mage"), Tr("Saint", "Santo", "Saint"), Tr("Stay as I am", "Me quedo así", "Rester comme ça"));
            int p = Dialog.Picked;
            if (p > 2 || p == (int)Party.Class) { if (stay != null) yield return Dialog.Say(who, face, stay); yield break; }
            Hero h = Party.All[0];
            int atk = h.Attack, mag = h.Magic, def = h.Defense;
            Party.Class = (Role)p;
            Synth.Sfx(Music.levelup);
            f.Burst(Gfx.Heal, 4, f.Player.X, f.Player.Y, 8);
            f.Player.Pose = Actor.Cheer;
            yield return 50;
            f.Player.Pose = -1;
            string tech = "";
            foreach (Tech k in Party.Techs) if (k.Role == p && (tech == "" || k.Level <= h.Level)) tech = k.Name;
            string line = Lang.Fr ? $"Te voilà {Party.ClassName} ! La meilleure technique de cette voie, pour l'instant : {tech}." : Lang.Es ? $"¡Pues ya eres {Party.ClassName}! La mejor técnica de ese camino, por ahora: {tech}." : $"A {Party.ClassName} it is! That road's best tech, for now: {tech}.";
            string gain = Lang.Fr ? $"Attaque {atk} > {h.Attack}, Magie {mag} > {h.Magic}, Défense {def} > {h.Defense}." : Lang.Es ? $"Ataque {atk} > {h.Attack}, Magia {mag} > {h.Magic}, Defensa {def} > {h.Defense}." : $"Attack {atk} > {h.Attack}, Magic {mag} > {h.Magic}, Defense {def} > {h.Defense}.";
            if (who == null) { yield return Dialog.Tell(line + "\n" + gain); yield break; }
            yield return Dialog.Say(who, face, line);
            yield return Dialog.Tell(gain + "\n" + Tr("A road's own techs work only while you walk it.", "Las técnicas de un camino solo valen mientras lo sigues.",
                                                      "Les techniques d'une voie ne servent que tant qu'on la suit."));
        }

        // ---- small things
        public static IEnumerator<int> OpenChest(Field f, Chest c)
        {
            Party.SetChest(c.Id);
            f.Map.Deco[c.Y * f.Map.W + c.X] = T.CHESTO;
            Synth.Sfx(Music.chest);
            yield return 16;
            string what;
            if (c.Item >= Loot.Tool) {
                IEnumerator<int> got = Quest.GetTool(f, (Flag)(c.Item - Loot.Tool));
                while (got.MoveNext()) yield return got.Current;
                yield break;
            }
            if (c.Item >= Loot.Key) {
                f.Player.Pose = Actor.Cheer;
                f.Player.Dir = Dir.Down;
                f.Held = c.Item >= Loot.Gear ? -1 : c.Item == Loot.Key ? 9 : c.Item == Loot.Date ? 10 : 11;
                Synth.Sfx(c.Item == Loot.Key ? Music.coin : Music.levelup);
                if (c.Item == Loot.Key) { Party.Keys[f.Map.Dungeon]++; yield return Tell("A small key! It opens one locked door here.", "¡Una llave pequeña! Abre una puerta cerrada de este lugar.",
                                                            "Une petite clé ! Elle ouvre une porte fermée, ici."); }
                else if (c.Item >= Loot.Gear) {
                    Hero h = Party.All[(c.Item - Loot.Gear) / 2];
                    bool arm = (c.Item - Loot.Gear) % 2 == 1;
                    int tier = f.Map.Number >= 23 ? Items.BestTier : Items.QamarTier;       // the far side of the Salt has better
                    if ((arm ? h.Armor : h.Weapon) >= tier) {
                        Party.Gold += Items.GearPrice[tier];
                        yield return Dialog.Tell((Fr ? $"La même chose que ce que porte déjà {h.Name}. Ça se vendra {Items.GearPrice[tier]} roupies." : Es ? $"Lo mismo que ya lleva {h.Name}. Lo venderéis por {Items.GearPrice[tier]} rupias." : $"The same as {h.Name} has on already. It'll sell for {Items.GearPrice[tier]} rupees."));
                        f.Player.Pose = -1;
                        yield break;
                    }
                    int was = arm ? h.Defense : h.Attack, magic = h.Magic;
                    if (arm) h.Armor = tier; else h.Weapon = tier;
                    string g = arm ? Items.Armor(h, tier) : Items.Weapon(h, tier);
                    yield return Dialog.Tell((Fr ? $"{g}, pour {h.Name} !" : Es ? $"¡{g}, para {h.Name}!" : $"The {g}, for {h.Name}!") + "\n" + (arm ? $"{Tr("Defense", "Defensa", "Défense")} {was} > {h.Defense}." : $"{Tr("Attack", "Ataque", "Attaque")} {was} > {h.Attack}, {Tr("Magic", "Magia", "Magie")} {magic} > {h.Magic}. {Items.WeaponWord(h, tier)}"));
                }
                else if (c.Item == Loot.Date) { foreach (Hero h in Party.All) { h.MaxHp += 12; h.Hp += 12; } yield return Tell("A Golden Date! You share it. Everyone's HP goes up by 12 for good.", "¡Un Dátil Dorado! Lo compartís. Los PV de todos suben 12 para siempre.",
                                                            "Une Datte Dorée ! Vous la partagez. Chacun gagne 12 PV pour toujours."); }
                else { foreach (Hero h in Party.All) { h.MaxMp += 6; h.Mp += 6; } yield return Tell("A Star Fig! You share it. Everyone's MP goes up by 6 for good.", "¡Un Higo Estelar! Lo compartís. Los PM de todos suben 6 para siempre.",
                                                            "Une Figue Étoilée ! Vous la partagez. Chacun gagne 6 PM pour toujours."); }
                f.Held = -1;
                f.Player.Pose = -1;
                yield break;
            }
            if (c.Item < 0) { Party.Gold += c.Count; what = $"{c.Count} " + Tr("rupees", "rupias", "roupies"); }
            else { Party.Bag[c.Item] += c.Count; what = c.Count > 1 ? $"{Items.Name(c.Item)} x{c.Count}" : Items.Name(c.Item); }
            Synth.Sfx(Music.coin);
            f.Player.Pose = Actor.Cheer;
            f.Player.Dir = Dir.Down;
            yield return Dialog.Tell((Lang.Fr ? $"Vous trouvez : {what} !" : Lang.Es ? $"¡Encuentras {what}!" : $"Found {what}!") + (c.Item < 0 ? "" : "\n" + Items.Help(c.Item)));
            f.Player.Pose = -1;
        }

        public static IEnumerator<int> SaveLantern(Field f)
        {
            Party.RestAll();
            Party.Rest(f.Map.Name, Checkpoint.Under(f.Player));
            Synth.Sfx(Music.heal);
            foreach (Actor a in f.Walkers) f.Burst(Gfx.Heal, 4, a.X, a.Y, 8);
            yield return Dialog.Ask(null, -1, Tr("A small flame, still burning out here on its own. Its warmth heals everyone.\nSave your story?", "Una pequeña llama que sigue ardiendo aquí sola. Su calor os cura a todos.\n¿Guardar tu historia?",
                                                 "Une petite flamme, qui brûle encore ici toute seule. Sa chaleur soigne tout le monde.\nSauvegarder votre histoire ?"),
                                    Tr("Save", "Guardar", "Sauvegarder"), Tr("Not now", "Ahora no", "Pas maintenant"));
            if (Dialog.Picked == 1) yield break;
            yield return SlotMenu.Save();
            if (SlotMenu.Picked < 0) yield break;
            Party.Save(f.Map.Name, SlotMenu.Picked);
            Synth.Sfx(Music.save);
            yield return Tell("Your story is saved.", "Tu historia está guardada.", "Votre histoire est sauvegardée.");
        }

        /// Everyone is down: they wake where they last rested, a quarter of their rupees lighter.
        public static IEnumerator<int> Fallen(Field f)
        {
            Synth.Play(Music.gameover);
            foreach (Actor a in f.Walkers) { a.Pose = Actor.Down; a.Flash = 0; }
            yield return 90;
            int lost = Party.Gold / Party.DefeatCost;
            yield return Dialog.Ask(null, -1, Lang.Fr ? $"La nuit se referme sur les dunes... mais elle n'est pas encore finie.\nVous réveiller là où vous avez dormi en dernier ? (Vous perdez {lost} roupies, rien d'autre.)" : Lang.Es ? $"La noche se cierra sobre las dunas... pero aún no ha terminado.\n¿Despertar donde descansaste por última vez? (Pierdes {lost} rupias, nada más.)"
                                                      : $"The night closes over the dunes... but it isn't over yet.\nWake up where you last rested? (You lose {lost} rupees, nothing else.)",
                                    Tr("Try again", "Volver a intentarlo", "Réessayer"), Tr("To the title", "Ir al título", "Retour au titre"));
            if (Dialog.Picked == 1) Game.Go(new TitleScene());
            else {
                Party.Gold -= lost;
                Party.RestAll();
                Checkpoint.GoOn(Party.Rested, Party.RestSpot);
            }
            yield return 600;
        }

        // ---- the dunes
        public static IEnumerator<int> BanditBeaten(Field f, Area a)
        {
            f.PlayMusic();
            Party.Set(Flag.BanditBeaten);
            Party.Set(Flag.KeyTaken);
            f.Player.Pose = -1;
            yield return Dialog.Say("ZAHIR", 23, Tr("Enough! I give up! You think I like it dark? Our ember's gone too! We had one fire, ONE, and something came and ate it!", "¡Basta! ¡Me rindo! ¿Crees que me gusta esta oscuridad? ¡También se llevó nuestra brasa! Teníamos un fuego, UNO, ¡y vino algo y se lo comió!",
                                                    "Assez ! Je me rends ! Vous croyez que j'aime le noir ? Notre braise a disparu aussi ! On avait un feu, UN SEUL, et quelque chose est venu le manger !"));
            yield return Rafi("Then give us the key. We'll get yours back with the rest.", "Pues danos la llave. Recuperaremos la vuestra con las demás.",
                              "Alors donne-nous la clé. On rapportera la vôtre avec les autres.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.KeyTaken);
            while (got.MoveNext()) yield return got.Current;
            yield return Noor("That's the key to the cistern. It's at the south end of the road.", "Es la llave de la cisterna. Está al sur, donde acaba el camino.",
                              "C'est la clé de la citerne. Elle est au bout de la route, au sud.");
        }

        // ---- the cistern
        public static IEnumerator<int> TikWakes(Field f, Area a, Npc tik)
        {
            Lamp near = a.Lamps[0];
            if (!near.Lit && !Party.Is(Flag.GateOpen)) {
                yield return Tell("A brass tortoise as tall as a man is lying on its back. There's a wick between its plates, stone cold.", "Una tortuga de latón, alta como un hombre, yace panza arriba. Entre sus placas hay una mecha, helada.",
                                  "Une tortue de laiton, haute comme un homme, est couchée sur le dos. Il y a une mèche entre ses plaques, froide comme la pierre.");
                yield return Noor("The lampwrights made this! Their helpers ran on warmth and light... See that brazier? Try a spark from your rod (X).", "¡Esto lo hicieron los lampareros! Sus ayudantes funcionaban con calor y luz... ¿Ves ese brasero? Prueba con una chispa de la vara (X).",
                                  "Ce sont les lampistes qui l'ont faite ! Leurs aides marchaient à la chaleur et à la lumière... Tu vois ce brasero ? Essaie une étincelle du bâton (X).");
                yield break;
            }
            Party.Set(Flag.TikJoined);          // whatever happens, he is awake now
            Synth.Sfx(Music.light);
            tik.Flash = 60;
            yield return 60;
            tik.Pose = -1;
            tik.Show(0);
            yield return 40;
            yield return Dialog.Say("???", PTik, Tr("Tik. Tik. Tik. Good morning! Is the soup ready?", "Tik. Tik. Tik. ¡Buenos días! ¿Está lista la sopa?", "Tik. Tik. Tik. Bonjour ! La soupe est prête ?"));
            // he comes to them, wherever they stand
            float near1 = f.Player.X + (tik.X < f.Player.X ? -34 : 34);
            if (Math.Abs(tik.X - f.Player.X) > 60 || Math.Abs(tik.Y - f.Player.Y) > 60) {
                if (Math.Abs(tik.X - f.Player.X) > 400) { tik.X = near1; tik.Y = f.Player.Y - 60; }
                tik.WalkTo(near1, f.Player.Y, 3);
                yield return Wait.Walk;
            }
            tik.Face(f.Player);
            f.Player.Face(tik);
            yield return Noor("Um. I think you've been asleep for about nine hundred years.", "Eh... Creo que llevas unos novecientos años dormido.",
                              "Euh. Je crois que tu as dormi environ neuf cents ans.");
            yield return Tik("Then it's cold. Never mind! Tik is knight of this cistern, and Tik smells smoke where there should be no smoke. Are you here to hit it?", "Entonces estará fría. ¡No importa! Tik es el caballero de esta cisterna, y Tik huele humo donde no debe haber humo. ¿Venís a pegarle?",
                             "Alors elle est froide. Tant pis ! Tik est chevalier de cette citerne, et Tik sent de la fumée là où il ne devrait pas y en avoir. Vous venez pour taper dessus ?");
            yield return Rafi("That's the plan.", "Ese es el plan.", "C'est l'idée.");
            yield return Tik("Good plan! Tik will help.", "¡Buen plan! Tik ayuda.", "Bonne idée ! Tik va aider.");
            a.Npcs.Remove(tik);
            Party.Join(2);
            f.Regroup(tik.X, tik.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Tell("Tik, knight of the cistern, has joined you!", "¡Tik, caballero de la cisterna, se une a ti!", "Tik, chevalier de la citerne, se joint à vous !");
            if (Party.Is(Flag.GateOpen)) { f.PlayMusic(); yield break; }
            yield return Tik("The north gate opens when three fires burn. Tik remembers! One is here. One is east. One is... somewhere wet.", "La puerta norte se abre cuando arden tres fuegos. ¡Tik se acuerda! Uno está aquí. Otro, al este. Y otro... donde hay agua.",
                             "La grille du nord s'ouvre quand trois feux brûlent. Tik se rappelle ! Un ici. Un à l'est. Un... quelque part où c'est mouillé.");
            f.PlayMusic();
            foreach (Lamp l in a.Lamps) if (!l.Lit) yield break;
            IEnumerator<int> open = GateOpens(f, (Cistern)a);
            while (open.MoveNext()) yield return open.Current;
        }

        public static IEnumerator<int> GateOpens(Field f, Cistern a)
        {
            yield return 30;
            f.Shake = 40;
            Synth.Sfx(Music.roar);
            yield return 45;
            a.OpenGate();
            Party.Set(Flag.GateOpen);
            Synth.Sfx(Music.switchon);
            yield return Tell("All three fires are burning. Somewhere to the north, a bronze gate grinds open.", "Los tres fuegos arden. En algún lugar del norte, una puerta de bronce se abre con un chirrido.",
                              "Les trois feux brûlent. Quelque part au nord, une grille de bronze s'ouvre en grinçant.");
        }

        public static IEnumerator<int> ShadeSpeaks(Field f, Foe shade)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.roar);
            yield return 40;
            yield return Shade("Little wicks... with such little lights. I was cold for a thousand years. Can you imagine that?", "Pequeñas mechas... con luces tan pequeñas. Pasé frío mil años. ¿Os lo podéis imaginar?",
                               "Petites mèches... avec de si petites lumières. J'ai eu froid pendant mille ans. Pouvez-vous l'imaginer ?");
            yield return Noor("We know what they did to you. We met Samira. But a whole country is sitting in the dark.", "Sabemos lo que te hicieron. Conocimos a Samira. Pero hay un país entero a oscuras.",
                              "Nous savons ce qu'ils t'ont fait. Nous avons rencontré Samira. Mais tout un pays est dans le noir.");
            yield return Shade("One evening. They have had ONE EVENING of it. Come closer. I am still... so... hungry.", "Una noche. Llevan UNA NOCHE así. Acercaos. Aún tengo... tanta... hambre.",
                               "Un soir. Ils en ont eu UN SEUL SOIR. Approchez. J'ai encore... si... faim...");
            f.StartFight(shade.Pack, false);
        }

        public static IEnumerator<int> ShadeFalls(Field f)
        {
            Foe shade = null;
            foreach (Foe x in f.Map.Foes) if (x.Kind == FoeKind.Shade) shade = x;
            float sx = f.Player.X, sy = f.Player.Y - 40;
            if (shade != null) { sx = shade.X; sy = shade.Y; shade.Pose = Actor.Hurt; }
            yield return Shade("No... I was warm... just this once, I was warm...", "No... Tenía calor... por una vez, tenía calor...",
                               "Non... j'avais chaud... pour une fois, j'avais chaud...");
            for (int i = 0; i < 16; i++) {
                f.Burst(Gfx.Smoke, 4, sx + Game.Roll(120) - 60, sy - Game.Roll(110), 5).Scale = 2;
                f.Shake = 6;
                if (i % 4 == 0) Synth.Sfx(Music.poof);
                yield return 6;
            }
            f.Map.Foes.Clear();
            Synth.Play(Music.treasure);
            for (int i = 0; i < 12; i++) { f.Burst(Gfx.Ember, 2, sx, sy - 20, 6); yield return 11; }
            yield return Noor("The ember! It's still glowing. Come here, little one.", "¡La brasa! Todavía brilla. Ven aquí, pequeña.",
                              "La braise ! Elle luit encore. Viens là, ma petite.");
            yield return Tik("Was it a bad smoke? Or only a cold one?", "¿Era un humo malo? ¿O solo tenía frío?",
                             "C'était une fumée méchante ? Ou juste une fumée froide ?");
            yield return Noor("Cold, Tik. Only cold.", "Tenía frío, Tik. Solo frío.", "Froide, Tik. Juste froide.");
            yield return Rafi("What are you doing?", "¿Qué haces?", "Qu'est-ce que tu fais ?");
            yield return Noor("Keeping a promise. One small lamp, for this room. It won't go out, I'll see to that.", "Cumplir una promesa. Una lamparita para esta sala. No se apagará, de eso me encargo yo.",
                              "Je tiens une promesse. Une petite lampe, pour cette pièce. Elle ne s'éteindra pas, j'y veillerai.");
            Synth.Sfx(Music.light);
            f.Map.Lights.Add(new Light((int)sx, (int)sy - 10, 3f, 0xFF306898));
            for (int i = 0; i < 6; i++) { f.Burst(Gfx.Ember, 2, sx, sy, 10); yield return 18; }
            yield return Shade("...oh.", "...ah.", "...oh.");
            yield return 60;
            yield return Noor("Let's go home.", "Vámonos a casa.", "Rentrons.");
            Party.Set(Flag.ShadeBeaten);
            Party.RestAll();
            Game.Blink(() => f.Enter("town", 21, 10, Dir.Up));
            yield return 600;
        }
    }
}
