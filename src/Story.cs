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

        // who says it, in both languages
        static int Rafi(string en, string es) => Dialog.Say("RAFI", PRafi, Tr(en, es));
        static int Noor(string en, string es) => Dialog.Say("NOOR", PNoor, Tr(en, es));
        static int Tik(string en, string es) => Dialog.Say("TIK", PTik, Tr(en, es));
        static int Elder(string en, string es) => Dialog.Say(Tr("ELDER", "ANCIANO"), PElder, Tr(en, es));
        static int Keeper(string en, string es) => Dialog.Say(Tr("KEEPER", "POSADERA"), PKeeper, Tr(en, es));
        static int Yusuf(string en, string es) => Dialog.Say("YUSUF", PMerch, Tr(en, es));
        static int Safa(string en, string es) => Dialog.Say(Tr("MASTER SAFA", "MAESTRA SAFA"), PMaster, Tr(en, es));
        static int Shade(string en, string es) => Dialog.Say(Tr("SHADE", "SOMBRA"), PShade, Tr(en, es));
        static int Tell(string en, string es) => Dialog.Tell(Tr(en, es));

        // ---- the beginning
        public static IEnumerator<int> Opening(Field f)
        {
            Npc elder = Find(f, "elder"), noor = Find(f, "noor");
            yield return Wait.Fade;
            yield return Tell("For nine hundred years the Great Lamp of Nurabad burned, and every hearth in the land of Qasira was lit from it.\nThis evening, between one breath and the next, it went out.",
                              "Durante novecientos años ardió la Gran Lámpara de Nurabad, y de ella se encendió cada hogar de la tierra de Qasira.\nEsta tarde, entre un suspiro y el siguiente, se apagó.");
            f.Player.WalkTo(f.Player.X, f.Player.Y - 70, 2);
            yield return Wait.Walk;
            elder.Show(0);
            elder.Face(f.Player);
            Synth.Sfx(Music.cursor);
            yield return 50;
            yield return Elder("Rafi! There you are. Tell me you still have that sabre.",
                               "¡Rafi! Por fin. Dime que aún tienes ese sable.");
            yield return Rafi("Right here. What happened to the Lamp?",
                              "Aquí está. ¿Qué le ha pasado a la Lámpara?");
            yield return Elder("Something made of smoke came down on it, bit out the ember, and was gone. South, to the old cistern under the dunes. I watched it happen. I could not even shout.",
                               "Algo hecho de humo cayó sobre ella, le arrancó la brasa de un mordisco y se fue. Al sur, a la vieja cisterna bajo las dunas. Lo vi todo, y no pude ni gritar.");
            yield return Elder("And not only ours. I stood here and counted. The beacon on the canyon, the lamps on the Reed Sea, the fires in the dunes... one after another, all along the sky, dark.",
                               "Y no solo la nuestra. Me quedé aquí contando. El faro del cañón, las lámparas del Mar de Juncos, los fuegos de las dunas... uno tras otro, por todo el horizonte, a oscuras.");
            noor.Show(3);
            yield return 40;
            yield return Noor("That was a Shade, Grandfather. A lamp-eater. Every village in Qasira has one ember of the Lamp, and it took them all. The longer it keeps them, the stronger it gets.",
                              "Eso era una Sombra, abuelo. Una devoralámparas. Cada pueblo de Qasira guarda una brasa de la Lámpara, y se las ha llevado todas. Cuanto más tiempo las tenga, más fuerte será.");
            yield return Elder("And the longer we're without them, the bolder the beasts. Someone has to bring them back, Rafi. Tonight.",
                               "Y cuanto más tiempo estemos sin ellas, más osadas serán las bestias. Alguien tiene que traerlas, Rafi. Esta noche.");
            yield return Dialog.Ask("NOOR", PNoor, Tr("You can't cut smoke, you know. Not with just a sabre. But I've tended that flame my whole life, and I know what it does to shadows. Take me with you.",
                                                      "El humo no se corta, ¿sabes? No con un sable y nada más. Pero llevo toda la vida cuidando esa llama, y sé lo que les hace a las sombras. Llévame contigo."),
                                    Tr("I'd be glad to.", "Encantado."), Tr("It's dangerous out there.", "Es peligroso."));
            if (Dialog.Picked == 1)
                yield return Noor("Then it's lucky you'll have me there.", "Entonces menos mal que estaré yo.");
            noor.WalkTo(f.Player.X + 26, f.Player.Y, 2);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(noor);
            Party.Join(1);
            f.Regroup(noor.X, noor.Y);
            Synth.Play(Music.join);
            yield return Tell("Noor, keeper of the flame, has joined you!", "¡Noor, guardiana de la llama, se une a ti!");
            yield return Elder("Before you go: take these rupees and see Yusuf, east of the square. Good steel is worth more than good luck. And the Guild of Three Roads can teach you new ways to fight.",
                               "Antes de irte: toma estas rupias y visita a Yusuf, al este de la plaza. Más vale buen acero que buena suerte. Y en el Gremio de los Tres Caminos aprenderás otras formas de luchar.");
            Party.Gold += 60;
            Synth.Sfx(Music.coin);
            yield return Tell("Received 60 rupees!\nPress START at any time to see your party, your gear, your techs, and what each item in your bag does, or Y to see the map.",
                              "¡Recibes 60 rupias!\nPulsa START cuando quieras para ver tu grupo, tu equipo, tus técnicas y para qué sirve cada objeto de la bolsa, o Y para ver el mapa.");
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
            if (Party.Is(Flag.WickHome)) return Tr("I see... a chair. Three chairs. Sit down before she tells you. That's all I'm saying. That's all I CAN say. Off you go.", "Veo... una silla. Tres sillas. Sentaos antes de que os lo cuente. No digo más. No PUEDO decir más. Hala, marchaos.");
            if (Party.Is(Flag.Wick)) return Tr("Something in your pocket is humming. That's not a vision. I can hear it from here. Take it to the girl at the Lamp!", "Algo tararea en vuestro bolsillo. No es una visión, lo oigo desde aquí. ¡Llevádselo a la chica de la Lámpara!");
            if (Party.Is(Flag.VeilBeaten)) return Tr("Three spools, and an order to them. Read the stone, dear. I don't do puzzles. I have my pride.", "Tres carretes, y tienen su orden. Lee la piedra, cielo. Yo no hago acertijos. Tengo mi orgullo.");
            if (Party.Is(Flag.SeenLoom)) return Tr("Somebody waiting, wrapped up in it, wings and all. A blade goes in and comes out, and nothing's changed. It has waited so long in the dark that it can't bear light. When the threads pull tight, guard.", "Alguien que espera, envuelto en su espera, con alas y todo. El acero entra y sale, y nada cambia. Lleva tanto esperando a oscuras que no soporta la luz. Cuando los hilos se tensen, defendeos.");
            if (Party.Is(Flag.SeenQamar)) return Tr("A house full of thread. It asks who you are, and one answer isn't enough. Can you be three people, dear? You've got the hair for it.", "Una casa llena de hilo. Pregunta quién eres, y no le basta una respuesta. ¿Sabrías ser tres personas, cielo? El pelo lo tienes.");
            if (Party.Is(Flag.KindlingHome)) return Tr("Threads. Blue ones, on a loom a very long way from here, and white ground all the way to it. Take water. Is your ghost well? Give her my best.", "Hilos. Azules, en un telar muy lejos de aquí, y suelo blanco hasta llegar. Llevad agua. ¿Está bien vuestra fantasma? Dadle recuerdos.");
            if (Party.Is(Flag.Heartwood)) return Tr("A keeper by a cold lamp, pretending she isn't waiting. Go home. That one was free, really, but I've already put the money away.", "Una guardiana junto a una lámpara fría, haciendo como que no espera. Volved a casa. Esta era gratis, la verdad, pero ya he guardado el dinero.");
            if (Party.Is(Flag.SeenWood) && Party.Is(Flag.Axe)) return Tr("Roots, and more roots, and all of them talking. The oldest one is afraid of fire. When it takes a deep breath, so should you: guard.", "Raíces y más raíces, y todas hablan. La más vieja teme al fuego. Cuando tome aliento, defendeos.");
            if (Party.Is(Flag.Axe)) return Tr("A forest, and somebody in it giving directions. Whatever it tells you, it's lying. I'd know. Professionally.", "Un bosque, y alguien dentro que da indicaciones. Os diga lo que os diga, miente. Yo de eso entiendo. Por mi oficio.");
            if (Party.Is(Flag.StarIron)) return Tr("A hammer coming down on a star. Ooh, and the smith's hitting his thumb. No, wait, that's next week. Don't tell him.", "Un martillo que golpea una estrella. Uy, y el herrero se da en el pulgar. No, esperad, eso es la semana que viene. No se lo digáis.");
            if (Party.Is(Flag.MetBashir)) return Tr("Iron, standing in the dark, on guard. It's been there so long that it's forgotten why. It's slow, and it can't stand sparks.", "Hierro, de pie en la oscuridad, montando guardia. Lleva tanto tiempo que ha olvidado por qué. Es lento, y no soporta las chispas.");
            if (Party.Is(Flag.SamiraJoined)) return Tr("A hammer hanging on a wall. A cold forge. And who's that behind you? ...Oh! Good evening, madam. I didn't see you. That's embarrassing, in my line of work.", "Un martillo colgado en la pared. Una fragua fría. ¿Y quién es esa de ahí detrás? ...¡Ah! Buenas noches, señora. No la había visto. En mi oficio, qué vergüenza.");
            if (Party.Is(Flag.LampFailed)) return Tr("I saw the Lamp lit. I did! I just didn't look at what came after. I'm sorry. ...I see a woman asleep under a stone, in the dunes. She has the answer. Knock politely.", "Vi la Lámpara encendida. ¡La vi! Pero no miré lo que venía después. Lo siento. ...Veo a una mujer dormida bajo una piedra, en las dunas. Ella tiene la respuesta. Llamad con educación.");
            if (Party.Is(Flag.SealsSet) || Party.Seals == 3) return Tr("Two eyes in black smoke. It hates light. When the ember in its chest flares up, stop attacking and guard. All of you.", "Dos ojos en humo negro. Odia la luz. Cuando la brasa de su pecho se avive, dejad de atacar y defendeos. Todos.");
            if (Party.Is(Flag.SealMoon)) return !Party.Is(Flag.SeenPalace) ? Tr("Thorns in the west, and a house under them. A very grand one. I'd wear something that doesn't burn.", "Zarzas al oeste, y una casa debajo. Una muy señorial. Yo no llevaría nada que arda.") :
                Tr("A king made of noon. Fire only cheers him up, so bring him something cold. He's been hot for nine hundred years.", "Un rey hecho de mediodía. El fuego solo lo anima, así que llevadle algo frío. Lleva novecientos años pasando calor.");
            if (Party.Is(Flag.SealStar)) return !Party.Is(Flag.SeenMarsh) ? Tr("Water, to the west. A lot of it. And you, sitting on... is that the tortoise? He looks so proud.", "Agua, al oeste. Muchísima. Y vosotros sentados encima de... ¿eso es la tortuga? Qué orgullosa va.") :
                Tr("The moon at the bottom of a well, with something long curled around it. Ice won't trouble it. Sparks will. It lives in water, after all.", "La luna en el fondo de un pozo, y algo muy largo enroscado en ella. El hielo no le molesta. Las chispas sí. Al fin y al cabo, vive en el agua.");
            if (Party.Is(Flag.SeenCanyon)) return Tr("Planets, going round and round indoors. They're brass, and brass is no friend of sparks. When they all line up, guard.", "Planetas que dan vueltas bajo techo. Son de latón, y al latón no le gustan las chispas. Cuando se alineen todos, defendeos.");
            if (Party.Is(Flag.SawDoor)) return Tr("A door with three empty eyes. And red cliffs, east of here, behind a wall that's mostly cracks. Your round friend has a hard head, hasn't he?", "Una puerta con tres ojos vacíos. Y riscos rojos, al este, tras un muro lleno de grietas. Vuestro amigo redondo tiene la cabeza dura, ¿no?");
            if (Party.Is(Flag.TikJoined)) return Tr("Three little fires in a wet place, and a gate that's waiting for all of them. That's you with the matches, isn't it?", "Tres fuegos pequeños en un sitio húmedo, y una puerta que los espera a todos. El de las cerillas eres tú, ¿verdad?");
            if (Party.Is(Flag.KeyTaken)) return Tr("I see a friend you haven't met. He's been asleep for a very long time. He's... round? Look in the west.", "Veo a un amigo que aún no conoces. Lleva muchísimo tiempo dormido. Es... ¿redondo? Busca en el oeste.");
            return Tr("I see fangs, and a man in a veil. Jackals hate fire. And every so often the man strikes twice, so stay healthy.", "Veo colmillos, y a un hombre con velo. Los chacales odian el fuego. Y el hombre a veces golpea dos veces: no descuides tus heridas.");
        }

        // ---- the town
        public static IEnumerator<int> Town(Field f, Npc n)
        {
            bool lit = Party.Is(Flag.LampLit), key = Party.Is(Flag.KeyTaken), tik = Party.Is(Flag.TikJoined);
            string who;
            switch (n.Id) {
            case "elder":
                if (lit) yield return Elder("Look at it burn! Even the moths are celebrating.", "¡Mira cómo arde! Hasta las polillas están de fiesta.");
                else if (Party.Seals == 3) yield return Elder("All three seals! Then go, before I start making a speech.", "¡Los tres sellos! Pues id, antes de que empiece a dar un discurso.");
                else if (Party.Is(Flag.SealSun) || Party.Is(Flag.MetSamira)) yield return Elder("So that's what we've been living on. My father made me promise never to ask where the flame came from. I should have asked.", "Así que de eso vivíamos. Mi padre me hizo prometer que nunca preguntaría de dónde salió la llama. Debí preguntar.");
                else if (Party.Is(Flag.SawDoor)) yield return Elder("Three seals... We had a nursery rhyme about them. \"Star on the tower, Moon on the water, Sun in the sand where the King lies down.\" I thought it was about bedtime.", "Tres sellos... Había una nana sobre ellos. \"La Estrella en la torre, la Luna en el agua, el Sol en la arena donde duerme el Rey.\" Yo creía que era para ir a la cama.");
                else if (tik) yield return Elder("Is that a tortoise? ...Good evening, sir. Any friend of Rafi's.", "¿Eso es una tortuga? ...Buenas noches, caballero. Los amigos de Rafi son mis amigos.");
                else if (key) yield return Elder("You have the key? Good. Lampwrights built that cistern, and their doors open to light. If you find one with no keyhole, look for something to set on fire.",
                                                 "¿Tienes la llave? Bien. Esa cisterna la hicieron los lampareros, y sus puertas se abren con luz. Si encuentras una sin cerradura, busca algo que encender.");
                else yield return Elder("The cistern is south, past the cliffs, behind a bronze gate. Zahir's bandits stole the key years ago. They camp in the east of the dunes.\nDon't rush at him. Fight a few beasts first, buy some decent gear, and rest at the inn.",
                                        "La cisterna está al sur, pasados los riscos, tras una puerta de bronce. Los bandidos de Zahir robaron la llave hace años. Acampan al este de las dunas.\nNo te lances a por él. Lucha antes con unas cuantas bestias, compra buen equipo y descansa en la posada.");
                break;
            case "guard":
                who = Tr("GUARD", "GUARDIA");
                yield return Dialog.Say(who, -1, lit ? Tr("Quiet night. I could get used to these.", "Noche tranquila. Podría acostumbrarme.") :
                    Tr("A beast on its own? Use your sabre (A), or a spark from your rod (X) if you'd rather keep your distance.\nA pack is another matter. Hit them before they notice you and you'll get the first move.",
                       "¿Una bestia sola? Usa el sable (A), o una chispa de la vara (X) si prefieres no acercarte.\nUna manada es otra cosa. Golpea antes de que te vean y tendrás el primer turno."));
                break;
            case "kid":
                yield return Dialog.Say(Tr("KID", "NIÑO"), -1, lit ? Tr("When I grow up, I'm going to be a lamp!", "¡De mayor quiero ser lámpara!") :
                    Tr("Hold B to run! I'm the fastest in all Qasira. Except for one camel.", "¡Mantén B para correr! Soy el más rápido de Qasira. Bueno, menos un camello."));
                n.Show(2);
                break;
            case "lady":
                yield return Dialog.Say(Tr("LADY", "SEÑORA"), -1, lit ? Tr("I've left every shutter open tonight. Let it all in, I say.", "Hoy he dejado abiertas todas las ventanas. Que entre la luz.") :
                    Tr("My grandmother was an adventurer. She always said two friends striking together are worth ten striking alone.\nYou both have to be ready, though. That was the hard part, she said.",
                       "Mi abuela fue aventurera. Decía que dos amigos que golpean juntos valen por diez que golpean solos.\nEso sí, los dos tienen que estar listos. Esa era la parte difícil, decía."));
                break;
            case "seer":
                who = Tr("SEER", "VIDENTE");
                n.Show(1);
                yield return Dialog.Ask(who, -1, Tr("I see... I see... five rupees. After that I'll see a lot more.", "Veo... veo... cinco rupias. Después veré mucho más."),
                                        Tr("Pay 5 rupees", "Pagar 5 rupias"), Tr("No, thanks", "No, gracias"));
                if (Dialog.Picked == 1) break;
                if (Party.Gold < 5) { Synth.Sfx(Music.buzz); yield return Dialog.Say(who, -1, Tr("I see an empty purse.", "Veo una bolsa vacía.")); break; }
                Party.Gold -= 5;
                Synth.Sfx(Music.coin);
                yield return Dialog.Say(who, -1, Fortune());
                break;
            case "merch":
                who = Tr("FRUIT SELLER", "FRUTERO");
                if (Party.Is(Flag.Figs) && !Party.Is(Flag.FigsDone)) {
                    Party.Set(Flag.FigsDone);
                    yield return Dialog.Say(who, -1, Tr("Blue figs! Do you know what these are worth? ...No? Good. Here, take something for your trouble.", "¡Higos azules! ¿Sabéis lo que valen? ...¿No? Mejor. Tomad, por las molestias."));
                    foreach (Hero h in Party.All) { h.MaxMp += 6; h.Mp += 6; }
                    Party.Gold += 200;
                    Synth.Sfx(Music.levelup);
                    yield return Tell("You get 200 rupees and one blue fig to share. Everyone's MP goes up by 6 for good.", "Recibís 200 rupias y un higo azul para compartir. Los PM de todos suben 6 para siempre.");
                    break;
                }
                if (Party.Is(Flag.SealStar) && !Party.Is(Flag.FigsDone)) {
                    Party.Set(Flag.FigsAsked);
                    yield return Dialog.Say(who, -1, Tr("You travel now, I hear! If you're ever across the water, a woman called Salma grows blue figs. Bring me a crate and I'll make it worth your while.", "¡He oído que ahora viajáis! Si algún día cruzáis el agua, una mujer llamada Salma cultiva higos azules. Traedme una caja y os compensaré."));
                    break;
                }
                yield return Dialog.Say(who, -1, Tr("Figs! Melons! In this light you can't even see the bruises!", "¡Higos! ¡Melones! ¡Con esta luz ni se ven los golpes!"));
                break;
            case "driver":
                if (Party.Is(Flag.CamelBell) && !Party.Is(Flag.BellGiven)) {
                    who = Tr("CAMEL DRIVER", "CAMELLERO");
                    yield return Dialog.Say(who, -1, Tr("That's Duchess's bell! She lost it in the Red Canyon, and she hasn't left the square since. Look at her, she's smiling. That's smiling.", "¡Es el cencerro de Duquesa! Lo perdió en el Cañón Rojo, y desde entonces no ha salido de la plaza. Mírala, está sonriendo. Eso es sonreír."));
                    Party.Set(Flag.BellGiven);
                    yield return Dialog.Say(who, -1, Tr("Take this whistle. Blow it anywhere under the sky, and she'll carry you wherever you've already been.", "Toma este silbato. Sóplalo en cualquier sitio a cielo abierto y te llevará a donde ya hayas estado."));
                    IEnumerator<int> got = Quest.GetTool(f, Flag.Whistle);
                    while (got.MoveNext()) yield return got.Current;
                    break;
                }
                yield return Dialog.Say(Tr("CAMEL DRIVER", "CAMELLERO"), -1, lit ? Tr("She let me ride her today! It must be the light.", "¡Hoy me ha dejado montarla! Debe de ser la luz.") :
                    Tr("She won't take one step out of the square. Camels know things. They just never tell you what.", "No quiere dar ni un paso fuera de la plaza. Los camellos saben cosas. Lo que pasa es que nunca te las cuentan."));
                break;
            }
        }

        public static IEnumerator<int> Inn(Field f)
        {
            int price = 4 + Party.All[0].Level * 2;
            yield return Dialog.Ask(Tr("KEEPER", "POSADERA"), PKeeper,
                                    Lang.Es ? $"¡Bienvenido a {f.Map.Title}, cielo! Cama y sopa de lentejas por {price} rupias. Y si quieres, anoto tu historia en el libro de la casa."
                                            : $"Welcome to {f.Map.Title}, dear! A bed and lentil soup is {price} rupees. And I can write your story in the house book, if you like.",
                                    Tr("Sleep and save", "Dormir y guardar"), Tr("Just save", "Solo guardar"), Tr("Not tonight", "Esta noche no"));
            if (Dialog.Picked == 2) yield break;
            if (Dialog.Picked == 0) {
                if (Party.Gold < price) { Synth.Sfx(Music.buzz); yield return Keeper("Oh, dear, that's not quite enough. Come back when you've had better luck out there.", "Ay, cielo, no te llega. Vuelve cuando hayas tenido más suerte ahí fuera."); yield break; }
                Party.Gold -= price;
                Synth.Play(Music.rest);
                Game.Blink(() => Party.RestAll());
                yield return 10;
                yield return Wait.Fade;
                while (Synth.IsPlaying(Music.rest)) yield return 10;
                f.PlayMusic();
            }
            Party.Rested = f.Map.Name;
            Party.Save(f.Map.Name);
            Synth.Sfx(Music.save);
            yield return Keeper("There, all written down. Mind the step on your way out!", "Listo, todo anotado. ¡Cuidado con el escalón al salir!");
        }

        public static IEnumerator<int> Shop(Field f)
        {
            if (f.Map.Name == "shop2") {
                yield return Dialog.Ask("NAILA", -1, Tr("Everything here floats, except the swords. Careful with the swords.", "Aquí todo flota, menos las espadas. Cuidado con las espadas."), Tr("Show me", "A ver"), Tr("Goodbye", "Adiós"));
                if (Dialog.Picked == 0) {
                    Game.Current = new ShopMenu(f, f.Map.Title, 4);
                    yield return 2;
                    yield return Dialog.Say("NAILA", -1, Tr("Dry your gear before you sleep. People never do.", "Secad el equipo antes de dormir. Nadie lo hace nunca."));
                }
                yield break;
            }
            if (f.Map.Name == "shop3") {
                IEnumerator<int> nizar = Qamar.Nizar(f);
                while (nizar.MoveNext()) yield return nizar.Current;
                yield break;
            }
            yield return Dialog.Ask("YUSUF", PMerch, Tr("Yusuf has everything! And if Yusuf doesn't have it, you don't need it!", "¡Yusuf lo tiene todo! ¡Y si Yusuf no lo tiene, es que no hace falta!"),
                                    Tr("Show me", "A ver"), Tr("Goodbye", "Adiós"));
            if (Dialog.Picked == 0) {
                Game.Current = new ShopMenu(f, f.Map.Title, 3);
                yield return 2;
                yield return Yusuf("Come back alive! Dead customers never buy anything.", "¡Vuelve con vida! Los muertos no compran nada.");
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
                              "De esta sala salen tres caminos, y puedes cambiar de uno a otro cuando quieras.\nEl LUCHADOR es quien más fuerte pega, y acierta en lo blando el doble de veces. El MAGO lanza chispas y recupera PM cada turno. El SANTO aguanta mucho y es quien mejor cura.");
            IEnumerator<int> road = ChooseRoad(f, Tr("MASTER SAFA", "MAESTRA SAFA"), PMaster,
                Tr("Happy where you are? Good. Not everyone can say that.", "¿Contento donde estás? Bien. No todos pueden decirlo."));
            while (road.MoveNext()) yield return road.Current;
        }

        /// Rafi changes his class, or not: at the guild, in Qamar, at a road stone (who: null).
        public static IEnumerator<int> ChooseRoad(Field f, string who, int face, string stay)
        {
            yield return Dialog.Ask(who, face, Lang.Es ? $"Ahora mismo eres {Party.ClassName}. ¿Qué camino quieres seguir?" : $"Right now you're a {Party.ClassName}. Which road will you take?",
                                    Tr("Fighter", "Luchador"), Tr("Magician", "Mago"), Tr("Saint", "Santo"), Tr("Stay as I am", "Me quedo así"));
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
            string line = Lang.Es ? $"¡Pues ya eres {Party.ClassName}! La mejor técnica de ese camino, por ahora: {tech}." : $"A {Party.ClassName} it is! That road's best tech, for now: {tech}.";
            string gain = Lang.Es ? $"Ataque {atk} > {h.Attack}, Magia {mag} > {h.Magic}, Defensa {def} > {h.Defense}." : $"Attack {atk} > {h.Attack}, Magic {mag} > {h.Magic}, Defense {def} > {h.Defense}.";
            if (who == null) { yield return Dialog.Tell(line + "\n" + gain); yield break; }
            yield return Dialog.Say(who, face, line);
            yield return Dialog.Tell(gain + "\n" + Tr("A road's own techs work only while you walk it.", "Las técnicas de un camino solo valen mientras lo sigues."));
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
                if (c.Item == Loot.Key) { Party.Keys[f.Map.Dungeon]++; yield return Tell("A small key! It opens one locked door here.", "¡Una llave pequeña! Abre una puerta cerrada de este lugar."); }
                else if (c.Item >= Loot.Gear) {
                    Hero h = Party.All[(c.Item - Loot.Gear) / 2];
                    bool arm = (c.Item - Loot.Gear) % 2 == 1;
                    if ((arm ? h.Armor : h.Weapon) >= Items.BestTier) {
                        Party.Gold += Items.GearPrice[Items.BestTier];
                        yield return Dialog.Tell((Es ? $"Lo mismo que ya lleva {h.Name}. Lo venderéis por {Items.GearPrice[Items.BestTier]} rupias." : $"The same as {h.Name} has on already. It'll sell for {Items.GearPrice[Items.BestTier]} rupees."));
                        f.Player.Pose = -1;
                        yield break;
                    }
                    int was = arm ? h.Defense : h.Attack, magic = h.Magic;
                    if (arm) h.Armor = Items.BestTier; else h.Weapon = Items.BestTier;
                    string g = arm ? Items.Armor(h, Items.BestTier) : Items.Weapon(h, Items.BestTier);
                    yield return Dialog.Tell((Es ? $"¡{g}, para {h.Name}!" : $"The {g}, for {h.Name}!") + "\n" + (arm ? $"{Tr("Defense", "Defensa")} {was} > {h.Defense}." : $"{Tr("Attack", "Ataque")} {was} > {h.Attack}, {Tr("Magic", "Magia")} {magic} > {h.Magic}. {Items.WeaponWord(h, Items.BestTier)}"));
                }
                else if (c.Item == Loot.Date) { foreach (Hero h in Party.All) { h.MaxHp += 12; h.Hp += 12; } yield return Tell("A Golden Date! You share it. Everyone's HP goes up by 12 for good.", "¡Un Dátil Dorado! Lo compartís. Los PV de todos suben 12 para siempre."); }
                else { foreach (Hero h in Party.All) { h.MaxMp += 6; h.Mp += 6; } yield return Tell("A Star Fig! You share it. Everyone's MP goes up by 6 for good.", "¡Un Higo Estelar! Lo compartís. Los PM de todos suben 6 para siempre."); }
                f.Held = -1;
                f.Player.Pose = -1;
                yield break;
            }
            if (c.Item < 0) { Party.Gold += c.Count; what = $"{c.Count} " + Tr("rupees", "rupias"); }
            else { Party.Bag[c.Item] += c.Count; what = c.Count > 1 ? $"{Items.Name(c.Item)} x{c.Count}" : Items.Name(c.Item); }
            Synth.Sfx(Music.coin);
            f.Player.Pose = Actor.Cheer;
            f.Player.Dir = Dir.Down;
            yield return Dialog.Tell((Lang.Es ? $"¡Encuentras {what}!" : $"Found {what}!") + (c.Item < 0 ? "" : "\n" + Items.Help(c.Item)));
            f.Player.Pose = -1;
        }

        public static IEnumerator<int> SaveLantern(Field f)
        {
            Party.RestAll();
            Party.Rested = f.Map.Name;
            Synth.Sfx(Music.heal);
            foreach (Actor a in f.Walkers) f.Burst(Gfx.Heal, 4, a.X, a.Y, 8);
            yield return Dialog.Ask(null, -1, Tr("A small flame, still burning out here on its own. Its warmth heals everyone.\nSave your story?", "Una pequeña llama que sigue ardiendo aquí sola. Su calor os cura a todos.\n¿Guardar tu historia?"),
                                    Tr("Save", "Guardar"), Tr("Not now", "Ahora no"));
            if (Dialog.Picked == 1) yield break;
            Party.Save(f.Map.Name);
            Synth.Sfx(Music.save);
            yield return Tell("Your story is saved.", "Tu historia está guardada.");
        }

        /// Everyone is down: they wake where they last rested, a quarter of their rupees lighter.
        public static IEnumerator<int> Fallen(Field f)
        {
            Synth.Play(Music.gameover);
            foreach (Actor a in f.Walkers) { a.Pose = Actor.Down; a.Flash = 0; }
            yield return 90;
            int lost = Party.Gold / Party.DefeatCost;
            yield return Dialog.Ask(null, -1, Lang.Es ? $"La noche se cierra sobre las dunas... pero aún no ha terminado.\n¿Despertar donde descansaste por última vez? (Pierdes {lost} rupias, nada más.)"
                                                      : $"The night closes over the dunes... but it isn't over yet.\nWake up where you last rested? (You lose {lost} rupees, nothing else.)",
                                    Tr("Try again", "Volver a intentarlo"), Tr("To the title", "Ir al título"));
            if (Dialog.Picked == 1) Game.Go(new TitleScene());
            else {
                Party.Gold -= lost;
                Party.RestAll();
                Game.Go(Field.Wake(Party.Rested));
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
            yield return Dialog.Say("ZAHIR", 23, Tr("Enough! I give up! You think I like it dark? Our ember's gone too! We had one fire, ONE, and something came and ate it!", "¡Basta! ¡Me rindo! ¿Crees que me gusta esta oscuridad? ¡También se llevó nuestra brasa! Teníamos un fuego, UNO, ¡y vino algo y se lo comió!"));
            yield return Rafi("Then give us the key. We'll get yours back with the rest.", "Pues danos la llave. Recuperaremos la vuestra con las demás.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.KeyTaken);
            while (got.MoveNext()) yield return got.Current;
            yield return Noor("That's the key to the cistern. It's at the south end of the road.", "Es la llave de la cisterna. Está al sur, donde acaba el camino.");
        }

        // ---- the cistern
        public static IEnumerator<int> TikWakes(Field f, Area a, Npc tik)
        {
            Lamp near = a.Lamps[0];
            if (!near.Lit && !Party.Is(Flag.GateOpen)) {
                yield return Tell("A brass tortoise as tall as a man is lying on its back. There's a wick between its plates, stone cold.", "Una tortuga de latón, alta como un hombre, yace panza arriba. Entre sus placas hay una mecha, helada.");
                yield return Noor("The lampwrights made this! Their helpers ran on warmth and light... See that brazier? Try a spark from your rod (X).", "¡Esto lo hicieron los lampareros! Sus ayudantes funcionaban con calor y luz... ¿Ves ese brasero? Prueba con una chispa de la vara (X).");
                yield break;
            }
            Party.Set(Flag.TikJoined);          // whatever happens, he is awake now
            Synth.Sfx(Music.light);
            tik.Flash = 60;
            yield return 60;
            tik.Pose = -1;
            tik.Show(0);
            yield return 40;
            yield return Dialog.Say("???", PTik, Tr("Tik. Tik. Tik. Good morning! Is the soup ready?", "Tik. Tik. Tik. ¡Buenos días! ¿Está lista la sopa?"));
            // he comes to them, wherever they stand
            float near1 = f.Player.X + (tik.X < f.Player.X ? -34 : 34);
            if (Math.Abs(tik.X - f.Player.X) > 60 || Math.Abs(tik.Y - f.Player.Y) > 60) {
                if (Math.Abs(tik.X - f.Player.X) > 400) { tik.X = near1; tik.Y = f.Player.Y - 60; }
                tik.WalkTo(near1, f.Player.Y, 3);
                yield return Wait.Walk;
            }
            tik.Face(f.Player);
            f.Player.Face(tik);
            yield return Noor("Um. I think you've been asleep for about four hundred years.", "Eh... Creo que llevas unos cuatrocientos años dormido.");
            yield return Tik("Then it's cold. Never mind! Tik is knight of this cistern, and Tik smells smoke where there should be no smoke. Are you here to hit it?", "Entonces estará fría. ¡No importa! Tik es el caballero de esta cisterna, y Tik huele humo donde no debe haber humo. ¿Venís a pegarle?");
            yield return Rafi("That's the plan.", "Ese es el plan.");
            yield return Tik("Good plan! Tik will help.", "¡Buen plan! Tik ayuda.");
            a.Npcs.Remove(tik);
            Party.Join(2);
            f.Regroup(tik.X, tik.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Tell("Tik, knight of the cistern, has joined you!", "¡Tik, caballero de la cisterna, se une a ti!");
            if (Party.Is(Flag.GateOpen)) { f.PlayMusic(); yield break; }
            yield return Tik("The north gate opens when three fires burn. Tik remembers! One is here. One is east. One is... somewhere wet.", "La puerta norte se abre cuando arden tres fuegos. ¡Tik se acuerda! Uno está aquí. Otro, al este. Y otro... donde hay agua.");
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
            yield return Tell("All three fires are burning. Somewhere to the north, a bronze gate grinds open.", "Los tres fuegos arden. En algún lugar del norte, una puerta de bronce se abre con un chirrido.");
        }

        public static IEnumerator<int> ShadeSpeaks(Field f, Foe shade)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.roar);
            yield return 40;
            yield return Shade("Little wicks... with such little lights. I was cold for a thousand years. Can you imagine that?", "Pequeñas mechas... con luces tan pequeñas. Pasé frío mil años. ¿Os lo podéis imaginar?");
            yield return Noor("We know what they did to you. We met Samira. But a whole country is sitting in the dark.", "Sabemos lo que te hicieron. Conocimos a Samira. Pero hay un país entero a oscuras.");
            yield return Shade("One evening. They have had ONE EVENING of it. Come closer. I am still... so... hungry.", "Una noche. Llevan UNA NOCHE así. Acercaos. Aún tengo... tanta... hambre.");
            f.StartFight(shade.Pack, false);
        }

        public static IEnumerator<int> ShadeFalls(Field f)
        {
            Foe shade = null;
            foreach (Foe x in f.Map.Foes) if (x.Kind == FoeKind.Shade) shade = x;
            float sx = f.Player.X, sy = f.Player.Y - 40;
            if (shade != null) { sx = shade.X; sy = shade.Y; shade.Pose = Actor.Hurt; }
            yield return Shade("No... I was warm... just this once, I was warm...", "No... Tenía calor... por una vez, tenía calor...");
            for (int i = 0; i < 16; i++) {
                f.Burst(Gfx.Smoke, 4, sx + Game.Roll(120) - 60, sy - Game.Roll(110), 5).Scale = 2;
                f.Shake = 6;
                if (i % 4 == 0) Synth.Sfx(Music.poof);
                yield return 6;
            }
            f.Map.Foes.Clear();
            Synth.Play(Music.treasure);
            for (int i = 0; i < 12; i++) { f.Burst(Gfx.Ember, 2, sx, sy - 20, 6); yield return 11; }
            yield return Noor("The ember! It's still glowing. Come here, little one.", "¡La brasa! Todavía brilla. Ven aquí, pequeña.");
            yield return Tik("Was it a bad smoke? Or only a cold one?", "¿Era un humo malo? ¿O solo tenía frío?");
            yield return Noor("Cold, Tik. Only cold.", "Tenía frío, Tik. Solo frío.");
            yield return Rafi("What are you doing?", "¿Qué haces?");
            yield return Noor("Keeping a promise. One small lamp, for this room. It won't go out, I'll see to that.", "Cumplir una promesa. Una lamparita para esta sala. No se apagará, de eso me encargo yo.");
            Synth.Sfx(Music.light);
            f.Map.Lights.Add(new Light((int)sx, (int)sy - 10, 3f, 0xFF306898));
            for (int i = 0; i < 6; i++) { f.Burst(Gfx.Ember, 2, sx, sy, 10); yield return 18; }
            yield return Shade("...oh.", "...ah.");
            yield return 60;
            yield return Noor("Let's go home.", "Vámonos a casa.");
            Party.Set(Flag.ShadeBeaten);
            Party.RestAll();
            Game.Blink(() => f.Enter("town", 21, 10, Dir.Up));
            yield return 600;
        }

        // ---- the end
        /// For when the Lamp burns again, at the end of the second act (Homecoming is in Act2.cs).
        public static IEnumerator<int> Finale(Field f)
        {
            yield return Wait.Fade;
            foreach (Actor a in f.Walkers) a.Dir = Dir.Up;
            yield return 60;
            yield return Tell("The Great Lamp was burning again. And all over Qasira, one after another, small lights came on, each in its own window, each a little different.", "La Gran Lámpara volvía a arder. Y por toda Qasira, una tras otra, se fueron encendiendo luces pequeñas, cada una en su ventana, cada una un poco distinta.");
            yield return Tik("It's warm. Is it always this warm?", "Qué calorcito. ¿Siempre es así?");
            yield return Noor("It is now. And there's a light on in the cistern, too. I'll go and see to it on Thursdays.", "Ahora sí. Y en la cisterna también hay una luz encendida. Iré a cuidarla los jueves.");
            yield return Elder("What are you three doing out here? There's a feast! There's dancing! And, Tik, I'm told there is soup.", "¿Qué hacéis los tres aquí fuera? ¡Hay un banquete! ¡Hay baile! Y, Tik, me dicen que hay sopa.");
            foreach (Actor a in f.Walkers) { a.Pose = Actor.Cheer; a.Dir = Dir.Down; }
            f.Walkers[f.Walkers.Count - 1].Show(2);
            yield return 120;
            foreach (Actor a in f.Walkers) a.Pose = -1;
            Party.Set(Flag.Ended);
            Game.Go(new EndScene());
            yield return 600;
        }
    }
}
