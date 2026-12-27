// Story2.cs -- chapter two, "The King's Road": a secret on the cellar stairs; dinner with a man who does not like the sun to set;
// a lens and a good head; the Star Tower, whose machine has had the night taken out of it; and what Samira says yes to.
// docs/STORY.md has the whole of it. (The maps are in Road.cs.)
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Story2
    {
        const int PSamira = 40, PYunus = 41, PDalila = 42, POmar = 43, PKing = 45, PSahar = 46, PTik = 2;

        static int Samira(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Yunus(string en, string es, string fr) => Dialog.Say("YUNUS", PYunus, Tr(en, es, fr));
        static int Dalila(string en, string es, string fr) => Dialog.Say("DALILA", PDalila, Tr(en, es, fr));
        static int Omar(string en, string es, string fr) => Dialog.Say("OMAR", POmar, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int King(string en, string es, string fr) => Dialog.Say(Tr("THE KING", "EL REY", "LE ROI"), PKing, Tr(en, es, fr));
        static int Sahar(string en, string es, string fr) => Dialog.Say("SAHAR", PSahar, Tr(en, es, fr));
        static int Zara(string en, string es, string fr) => Dialog.Say("ZARA", -1, Tr(en, es, fr));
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

        static void AllFace(Field f, Actor o) { foreach (Actor a in f.Walkers) if (a != o) a.Face(o); }

        // ================================================================ the morning after
        public static IEnumerator<int> Morning(Field f, Workshop w)
        {
            f.PlayMusic();
            yield return Wait.Fade;
            Actor yun = Walker(f, Actor.Yunus), tik = Walker(f, 2), sam = f.Player;
            Npc dal = Find(f, "dalila"), omar = Find(f, "omar"), smoke = Find(f, "smoke");
            f.Map.Npcs.Remove(omar);
            sam.WalkTo(9 * 32 + 16, 5 * 32 + 16, 2);
            yun.WalkTo(14 * 32 + 16, 6 * 32 + 20, 2);
            tik.WalkTo(15 * 32 + 20, 6 * 32 + 26, 1.8f);
            yield return Wait.Walk;
            sam.Dir = Dir.Up;
            yun.Face(smoke); tik.Face(smoke);
            yield return Tell("Chapter two: THE KING'S ROAD", "Capítulo dos: EL CAMINO DEL REY", "Chapitre deux : LA ROUTE DU ROI");
            yield return Yunus("Tik. Quietly. I want you to meet somebody.", "Tik. Sin hacer ruido. Quiero presentarte a alguien.", "Tik. Doucement. Je veux te présenter quelqu'un.");
            smoke.WalkTo(smoke.X, smoke.Y + 8, 0.6f);
            yield return Wait.Walk;
            yield return Tik("It is little. It is cold. Why is it on the stairs?", "Es pequeño. Es frío. ¿Por qué está en la escalera?", "C'est petit. C'est froid. Pourquoi c'est dans l'escalier ?");
            yield return Yunus("It lives here now. It doesn't like lamps much. It doesn't mind you, though. I can't think why.", "Ahora vive aquí. No le gustan mucho las lámparas. Pero tú no le molestas. No sé por qué será.",
                               "Ça habite ici, maintenant. Ça n'aime pas trop les lampes. Mais toi, ça ne le gêne pas. Je me demande bien pourquoi.");
            yield return Yunus("You mustn't tell. They'd sweep it out.", "No se lo digas a nadie. Lo echarían a escobazos.", "Il ne faut pas le dire. On le mettrait dehors à coups de balai.");
            yield return Tik("Why?", "¿Por qué?", "Pourquoi ?");
            yield return Yunus("...Knights keep secrets. It's nearly the main thing they do.", "...Los caballeros guardan secretos. Es casi lo que más hacen.", "...Les chevaliers gardent les secrets. C'est presque ce qu'ils font le plus.");
            yield return Tik("Then Tik will keep it. Until Yunus says.", "Entonces Tik lo guardará. Hasta que Yunus diga.", "Alors Tik le gardera. Jusqu'à ce que Yunus dise.");
            Synth.Sfx(Music.door);
            omar.X = 9 * 32 + 16; omar.Y = 10 * 32 + 28;
            f.Map.Npcs.Add(omar);
            omar.WalkTo(9 * 32 + 16, 7 * 32 + 10, 3);
            yield return Wait.Walk;
            AllFace(f, omar);
            sam.Show(0);
            yield return Samira("Omar? It's morning. What's happened?", "¿Omar? Es por la mañana. ¿Qué ha pasado?", "Omar ? On est le matin. Qu'est-ce qui est arrivé ?");
            yield return Omar("Dinner! At the palace! Tonight! The King wants to talk about his lamp, and he wants the tortoise to come.", "¡Una cena! ¡En el palacio! ¡Esta noche! El Rey quiere hablar de su lámpara, y quiere que vaya la tortuga.",
                              "Un dîner ! Au palais ! Ce soir ! Le Roi veut parler de sa lampe, et il veut que la tortue vienne.");
            yield return Omar("I'm not invited. I asked. Then I asked again, in case it was a different fellow.", "Yo no estoy invitado. Lo pregunté. Y lo volví a preguntar, por si era otro señor.", "Moi, je ne suis pas invité. J'ai demandé. Et j'ai redemandé, au cas où ce serait un autre type.");
            dal.Face(sam);
            yield return Dalila("Ask him why he wants it.", "Pregúntale por qué la quiere.", "Demande-lui pourquoi il la veut.");
            yield return Samira("I don't think I'll have to. Look who's coming.", "No creo que haga falta. Mira quién viene.", "Je crois que je n'aurai pas à le faire. Regarde qui vient.");
            yield return Tik("Tik has a question ready!", "¡Tik ya tiene una pregunta preparada!", "Tik a une question toute prête !");
            Party.Set(Flag.Summoned);
            omar.WalkTo(4 * 32 + 16, 9 * 32 + 28, 2);
            yield return Tell("The King's road, north out of town, is open to you.", "El camino del Rey, al norte del pueblo, está abierto para vosotros.", "La route du Roi, au nord du bourg, vous est ouverte.");
            f.FillTrail();
        }

        public static IEnumerator<int> SmokeTalks(Field f, Npc n)
        {
            Actor tik = Walker(f, 2);
            if (!Party.Is(Flag.DinnerDone)) {
                yield return Tell("It is no bigger than a cat. The air round it is cold, and smells a little of plums.", "No es más grande que un gato. A su alrededor el aire está frío y huele un poco a ciruelas.", "Ça n'est pas plus gros qu'un chat. Autour, l'air est froid, et sent un peu la prune.");
                yield return Yunus("I think it likes being talked to.", "Creo que le gusta que le hablen.", "Je crois que ça aime qu'on lui parle.");
            } else {
                tik.Face(n);
                yield return Tik("Good evening. Tik has not told anybody.", "Buenas. Tik no se lo ha dicho a nadie.", "Bonsoir. Tik ne l'a dit à personne.");
                yield return Tell("It comes a little nearer to him than to the rest of you.", "Se acerca a él un poco más que a los demás.", "Ça s'approche de lui un peu plus que de vous autres.");
            }
        }

        // ================================================================ the road and the court
        public static IEnumerator<int> RoadSeen(Field f)
        {
            Party.Set(Flag.SeenRoad);
            yield return Wait.Fade;
            yield return Tik("Tik is outside! Outside is very big. Who dusts it?", "¡Tik está fuera! Fuera es muy grande. ¿Quién le quita el polvo?", "Tik est dehors ! Dehors, c'est très grand. Qui fait la poussière ?");
            yield return Yunus("A man called Farid. Twice a day.", "Un señor que se llama Farid. Dos veces al día.", "Un monsieur qui s'appelle Farid. Deux fois par jour.");
        }

        public static IEnumerator<int> CourtSeen(Field f)
        {
            Party.Set(Flag.SeenCourt);
            yield return Wait.Fade;
            yield return Yunus("Look at all the windows! There isn't one shutter on the whole house!", "¡Mira cuántas ventanas! ¡No hay ni un postigo en toda la casa!", "Regarde toutes ces fenêtres ! Il n'y a pas un seul volet dans toute la maison !");
            yield return Samira("And every lamp lit, and the sun still up. Somebody's worried.", "Y todas las lámparas encendidas, y aún hay sol. Alguien está preocupado.", "Et toutes les lampes allumées, alors qu'il fait encore jour. Quelqu'un s'inquiète.");
        }

        public static IEnumerator<int> Court(Field f, Npc n)
        {
            bool after = Party.Is(Flag.DinnerDone);
            switch (n.Id) {
            case "herald":
                yield return Dialog.Say(Tr("THE KING'S MAN", "EL HOMBRE DEL REY", "L'HOMME DU ROI"), -1, after ? Tr("His Majesty slept until ten. He has not done that since he was crowned. What did you say to him?", "Su Majestad ha dormido hasta las diez. No lo hacía desde que lo coronaron. ¿Qué le dijisteis?",
                                                                                                                        "Sa Majesté a dormi jusqu'à dix heures. Cela ne lui était pas arrivé depuis son couronnement. Que lui avez-vous dit ?") :
                    Tr("You are expected. There are eleven courses. Nobody may leave before the last, and I am afraid the last has never been reached.", "Os esperan. Son once platos. Nadie puede irse antes del último, y me temo que al último no se ha llegado nunca.",
                       "Vous êtes attendus. Il y a onze plats. Personne ne peut partir avant le dernier, et je crains qu'on ne soit jamais arrivé au dernier."));
                break;
            case "lamper":
                yield return Dialog.Say(Tr("LAMP BOY", "FAROLERO", "PETIT ALLUMEUR"), -1, Tr("Four hundred lamps, every day, before the sun's down. By the time I've lit the last one, the first one wants oil. I haven't sat down since I was nine.",
                    "Cuatrocientas lámparas, todos los días, antes de que se ponga el sol. Cuando enciendo la última, la primera ya pide aceite. No me siento desde los nueve años.",
                    "Quatre cents lampes, tous les jours, avant le coucher du soleil. Quand j'ai allumé la dernière, la première veut de l'huile. Je ne me suis pas assis depuis mes neuf ans."));
                break;
            case "cook":
                yield return Dialog.Say(Tr("COOK", "COCINERA", "CUISINIÈRE"), -1, Tr("I've a little boy at home. He's learned to say \"goodnight\" to a drawing of me.", "Tengo un niño en casa. Ha aprendido a dar las buenas noches a un dibujo mío.",
                                                                                       "J'ai un petit garçon à la maison. Il a appris à dire bonne nuit à un dessin de moi."));
                break;
            case "farid":
                yield return Dialog.Say("FARID", -1, Tr("I sweep the road. The wind puts it back. I sweep it again. We've got to know each other quite well.", "Yo barro el camino. El viento lo vuelve a ensuciar. Lo barro otra vez. Ya nos vamos conociendo.",
                                                        "Je balaie la route. Le vent remet le sable. Je rebalaie. Lui et moi, on commence à bien se connaître."));
                break;
            }
        }

        // ================================================================ dinner
        public static IEnumerator<int> Dinner(Field f, Hall h)
        {
            Party.Set(Flag.AtTable);
            yield return Wait.Fade;
            Npc king = Find(f, "king");
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            f.LookUp = 40;
            // round the end of the table, to three chairs on his left and right
            sam.WalkTo(9 * 32 + 16, 9 * 32 + 20, 2.4f); yun.WalkTo(17 * 32 + 16, 9 * 32 + 20, 2.4f); tik.WalkTo(15 * 32 + 16, 10 * 32 + 20, 2.4f);
            yield return Wait.Walk;
            AllFace(f, king);
            yield return King("The lamp people! Sit, sit. Not there, there's a shadow on it. Sit anywhere there isn't a shadow.", "¡Los de las lámparas! Sentaos, sentaos. Ahí no, que hay una sombra. Sentaos donde no haya sombra.", "Les gens des lampes ! Asseyez-vous, asseyez-vous. Pas là, il y a une ombre. Mettez-vous où il n'y a pas d'ombre.");
            yield return Tik("There is soup!", "¡Hay sopa!", "Il y a de la soupe !");
            yield return King("There's always soup. There are eleven courses. We do try to keep going.", "Siempre hay sopa. Son once platos. Procuramos que no se acabe.", "Il y a toujours de la soupe. Il y a onze plats. On essaie de faire durer.");
            yield return Tik("Why does the King not want evening?", "¿Por qué no quiere el Rey que haya tardes?", "Pourquoi le Roi ne veut pas du soir ?");
            Synth.StopMusic();
            Synth.Sfx(Music.ticks);
            yield return Tell("Somewhere down the table, somebody drops a spoon.", "En algún lugar de la mesa, a alguien se le cae una cuchara.", "Quelque part au bout de la table, quelqu'un laisse tomber une cuillère.");
            king.Show(3);
            yield return 80;
            yield return King("...Do you know, nobody has ever asked me that. They ask how much, and by when.", "...¿Sabes que nunca me lo había preguntado nadie? Preguntan cuánto, y para cuándo.", "...Tu sais que personne ne me l'a jamais demandé ? On me demande combien, et pour quand.");
            yield return King("It's that they all go home. The cooks. The band. My friends. It gets dark, and they remember that they've got houses. And then it's only me, and a very long table.",
                              "Es que todos se van a casa. Los cocineros. Los músicos. Mis amigos. Se hace de noche y se acuerdan de que tienen casa. Y entonces me quedo yo, con una mesa larguísima.",
                              "C'est qu'ils rentrent tous chez eux. Les cuisiniers. Les musiciens. Mes amis. Il fait nuit, et ils se rappellent qu'ils ont une maison. Alors il ne reste que moi, et une très longue table.");
            yield return Yunus("I could stay a bit. I'm not tired.", "Yo podría quedarme un rato. No tengo sueño.", "Moi, je peux rester un peu. Je ne suis pas fatigué.");
            yield return King("Everybody says that at six.", "A las seis todos dicen lo mismo.", "À six heures, ils disent tous ça.");
            // the sun goes
            int[] dusk = { 0xFFA0B4F0, 0xFF9088C8, 0xFF907080, 0xFF704C54 };
            foreach (int c in dusk) { f.Map.Tint = c; yield return 40; }
            yield return King("There. There it goes. Do you see? It does that every single day, and nobody DOES anything.", "Ahí. Ahí se va. ¿Lo veis? Hace eso todos los días, y nadie HACE nada.", "Voilà. Voilà, il s'en va. Vous voyez ? Il fait ça tous les jours, et personne ne FAIT rien.");
            Synth.Sfx(Music.fire);
            f.Map.Unlight();
            f.Shake = 6;
            foreach (Lamp l in f.Map.Lamps) f.Burst(Gfx.Smoke, 4, l.X * 32 + 16, l.Y * 32 + 24, 7);
            yield return 50;
            yield return Yunus("It's only the wind! Somebody left a door open!", "¡Es solo el viento! ¡Alguien ha dejado una puerta abierta!", "C'est juste le vent ! Quelqu'un a laissé une porte ouverte !");
            king.Dir = Dir.Up;
            yield return King("The lamps. Somebody. Please. Somebody.", "Las lámparas. Alguien. Por favor. Alguien.", "Les lampes. Quelqu'un. S'il vous plaît. Quelqu'un.");
            f.Map.Wild = true;                  // the rod may be used
            f.LookUp = 0;
            f.FillTrail();
            yield return Tell("Light the six lamps of the hall. (X: a spark)", "Encended las seis lámparas de la sala. (X: una chispa)", "Allumez les six lampes de la salle. (X : une étincelle)");
        }

        public static IEnumerator<int> AfterDark(Field f, Hall h)
        {
            f.Map.Wild = false;
            Npc king = Find(f, "king");
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            yield return 30;
            f.LookUp = 40;
            Game.Blink(() => {
                f.Map.Tint = Hall.Lit;
                sam.X = 11 * 32 + 16; sam.Y = 8 * 32 + 4; yun.X = 15 * 32 + 16; yun.Y = 8 * 32 + 4; tik.X = 17 * 32 + 16; tik.Y = 8 * 32 + 4;
                king.Dir = Dir.Down;
                AllFace(f, king); sam.Face(king);
            });
            yield return 10;
            yield return Wait.Fade;
            yield return King("Thank you. ...I counted. It was a hundred and four breaths.", "Gracias. ...Lo he contado. Han sido ciento cuatro respiraciones.", "Merci. ...J'ai compté. Cent quatre respirations.");
            sam.Show(3);
            yield return 60;
            yield return Samira("What if they didn't have to go home?", "¿Y si no tuvieran que irse a casa?", "Et s'ils n'avaient pas à rentrer ?");
            yield return Samira("Not four hundred lamps. One. High up, where the wind can't get at it. As big as... I don't know how big. I'd have to measure the sky.",
                                "Nada de cuatrocientas lámparas. Una. Muy alta, donde no llegue el viento. Tan grande como... No sé cuánto. Tendría que medir el cielo.",
                                "Pas quatre cents lampes. Une seule. Tout en haut, hors de portée du vent. Grande comme... je ne sais pas. Il faudrait que je mesure le ciel.");
            yield return King("Can one do that?", "¿Eso se puede hacer?", "Ça se fait, ça ?");
            yield return Samira("I've no idea! Isn't it wonderful?", "¡Ni idea! ¿A que es maravilloso?", "Je n'en sais rien ! C'est merveilleux, non ?");
            yield return King("There's a tower in the east, for looking at it. My grandfather's. I had it shut. It was full of night.", "Hay una torre en el este, para mirarlo. Era de mi abuelo. La mandé cerrar. Estaba llena de noche.", "Il y a une tour, à l'est, pour le regarder. Elle était à mon grand-père. Je l'ai fait fermer. Elle était pleine de nuit.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.StarKey);
            while (got.MoveNext()) yield return got.Current;
            yield return Yunus("Can I tell him about the bats first? He looks like he'd like the bats.", "¿Puedo contarle antes lo de los murciélagos? Tiene cara de que le gustarían.", "Je peux lui raconter les chauves-souris, avant ? Il a une tête à aimer les chauves-souris.");
            f.LookUp = 0;
            Synth.StopMusic();
            yield return Tell("Yunus sat with the King until he fell asleep. It took three stories. They were all about bats.", "Yunus se quedó con el Rey hasta que se durmió. Hicieron falta tres cuentos. Todos eran de murciélagos.", "Yunus resta avec le Roi jusqu'à ce qu'il s'endorme. Il fallut trois histoires. Elles parlaient toutes de chauves-souris.");
            Party.Set(Flag.DinnerDone);
            Party.RestAll();
            Game.Blink(() => f.Enter("workshop", 9, 8, Dir.Up));
            yield return 600;
        }

        // ================================================================ a lens and a good head
        public static IEnumerator<int> Fitting(Field f)
        {
            yield return Wait.Fade;
            Npc dal = Find(f, "dalila");
            Actor sam = f.Player, tik = Walker(f, 2), yun = Walker(f, Actor.Yunus);
            sam.WalkTo(12 * 32, 6 * 32 + 30, 2); yun.WalkTo(14 * 32, 7 * 32 + 4, 2); tik.WalkTo(10 * 32 + 8, 7 * 32 + 8, 2);
            yield return Wait.Walk;
            sam.Dir = Dir.Up; yun.Dir = Dir.Up; tik.Dir = Dir.Up;
            yield return Samira("...and then none of them would ever have to go home. You see?", "...y así ninguno tendría que irse a casa. ¿Lo ves?", "...et comme ça, plus personne n'aurait à rentrer. Tu vois ?");
            yield return Dalila("He doesn't need a lamp. He needs somebody to stay for breakfast.", "Ese no necesita una lámpara. Necesita que alguien se quede a desayunar.", "Ce n'est pas d'une lampe qu'il a besoin. C'est de quelqu'un qui reste au petit déjeuner.");
            sam.Show(3);
            yield return 50;
            yield return Samira("I can't build that.", "Eso no sé construirlo.", "Ça, je ne sais pas le construire.");
            yield return Samira("I can build a lamp. I need a lens to measure with, and we've a jar of the white left over.", "Una lámpara, sí. Necesito una lente para medir, y nos sobra un tarro de la blanca.", "Une lampe, si. Il me faut une lentille pour mesurer, et il nous reste un pot de blanc.");
            yield return Dalila("That's the jar for when I dropped the eyes. I didn't drop them.", "Ese era el tarro para cuando se me cayeran los ojos. No se me cayeron.", "C'est le pot pour quand j'aurais laissé tomber les yeux. Je ne les ai pas laissés tomber.");
            yield return Samira("I know. I was surprised too.", "Ya. A mí también me sorprendió.", "Je sais. Moi aussi, ça m'a étonnée.");
            dal.Dir = Dir.Right;
            for (int i = 0; i < 4; i++) { Synth.Sfx(i % 2 == 0 ? Music.fire : Music.ice); f.Burst(i % 2 == 0 ? Gfx.Fire : Gfx.Spark, 4, i % 2 == 0 ? 13 * 32 + 16 : 12 * 32 + 20, i % 2 == 0 ? 3 * 32 + 30 : 5 * 32 + 10, 7); yield return 36; dal.Dir = i % 2 == 0 ? Dir.Down : Dir.Right; }
            dal.Dir = Dir.Down;
            IEnumerator<int> got = Quest.GetTool(f, Flag.Lens);
            while (got.MoveNext()) yield return got.Current;
            yield return Samira("Now. The hill came down on the tower road, years ago. Tik, hold still. This is your good head.", "Bien. Hace años se desplomó el monte sobre el camino de la torre. Tik, no te muevas. Esta es tu cabeza buena.",
                                "Bon. La colline s'est effondrée sur la route de la tour, il y a des années. Tik, ne bouge plus. Voici ta bonne tête.");
            Synth.Sfx(Music.smash);
            f.Shake = 6;
            f.Burst(Gfx.Spark, 2, tik.X, tik.Y - 24, 8);
            got = Quest.GetTool(f, Flag.Ram);
            while (got.MoveNext()) yield return got.Current;
            yield return Tik("It is magnificent. Tik will never leave it anywhere.", "Es magnífica. Tik no se la dejará nunca en ningún sitio.", "Elle est magnifique. Tik ne la laissera jamais nulle part.");
            f.FillTrail();
        }

        // ================================================================ the Star Tower
        public static IEnumerator<int> TowerSeen(Field f)
        {
            Party.Set(Flag.SeenStar);
            yield return Wait.Fade;
            Synth.Sfx(Music.ticks);
            yield return Tik("The tower ticks!", "¡La torre hace tictac!", "La tour fait tic-tac !");
            yield return Yunus("It's too fast. Listen. It never stops to breathe.", "Va demasiado deprisa. Escuchad. No se para ni a respirar.", "C'est trop rapide. Écoutez. Ça ne s'arrête jamais pour respirer.");
        }

        public static IEnumerator<int> SaharTalks(Field f, Npc n)
        {
            if (Party.Is(Flag.NightBack)) { yield return Sahar("Hear that? It's snoring.", "¿La oís? Está roncando.", "Vous entendez ? Elle ronfle."); yield break; }
            if (!Party.Is(Flag.MetSahar)) {
                Party.Set(Flag.MetSahar);
                n.Show(0);
                yield return Sahar("Visitors! In daylight! Well, it's always daylight, up there. That's the trouble.", "¡Visitas! ¡De día! Bueno, ahí arriba siempre es de día. Ese es el problema.", "Des visiteurs ! En plein jour ! Enfin, là-haut, il fait toujours jour. C'est bien le problème.");
                yield return Sahar("I look after the clock of the sky. Every star's in it, on its own little arm. It was old when I came. Then the King's men took the night out.",
                                   "Yo cuido el reloj del cielo. Están todas las estrellas, cada una en su bracito. Ya era viejo cuando llegué. Entonces los hombres del Rey le quitaron la noche.",
                                   "Je m'occupe de l'horloge du ciel. Toutes les étoiles y sont, chacune au bout de son petit bras. Elle était déjà vieille quand je suis arrivée. Et puis les hommes du Roi lui ont ôté la nuit.");
                yield return Samira("How do you take the night out of a clock?", "¿Cómo se le quita la noche a un reloj?", "Comment on ôte la nuit d'une horloge ?");
                yield return Sahar("Two bolts and a hammer. It's a black ball, so big. It's been going round and round ever since, looking for where to lie down.", "Con dos tornillos y un martillo. Es una bola negra, así de grande. Desde entonces da vueltas y vueltas, buscando dónde acostarse.",
                                   "Deux boulons et un marteau. C'est une boule noire, grosse comme ça. Depuis, elle tourne, elle tourne, et elle cherche où se coucher.");
                yield return Yunus("That's horrible! Where is it?", "¡Qué horror! ¿Dónde está?", "C'est horrible ! Où est-elle ?");
            }
            yield return Party.Is(Flag.NightBall) ? Sahar("You've got it! Take it up, quick. And mind its arms. It isn't cross. It's overtired.", "¡La tenéis! Subidla, deprisa. Y cuidado con los brazos. No está enfadada. Está agotada.",
                                                          "Vous l'avez ! Montez-la, vite. Et gare à ses bras. Elle n'est pas fâchée. Elle est épuisée.") :
                Sahar("They left it in a chest on this floor, in the east room, with everything it frightened off sitting round it.", "La dejaron en un cofre de este piso, en la sala del este, con todos los bichos que ha espantado sentados alrededor.",
                      "Ils l'ont laissée dans un coffre à cet étage, dans la salle de l'est, avec autour toutes les bestioles qu'elle a fait fuir.");
        }

        public static IEnumerator<int> OrreryWakes(Field f, Foe boss)
        {
            Synth.StopMusic();
            f.Shake = 20;
            Synth.Sfx(Music.switchon);
            yield return 40;
            yield return Dialog.Say(Tr("THE ORRERY", "EL PLANETARIO", "LE PLANÉTAIRE"), -1, Tr("COUNT: ONE DAY. COUNT: ONE DAY. COUNT: ONE DAY. WHERE IS THE END OF IT.", "RECUENTO: UN DÍA. RECUENTO: UN DÍA. RECUENTO: UN DÍA. DÓNDE SE ACABA.",
                                                                                                  "DÉCOMPTE : UN JOUR. DÉCOMPTE : UN JOUR. DÉCOMPTE : UN JOUR. OÙ EST SA FIN."));
            yield return Tik("It cannot stop. Tik knows that feeling. Tik had it on Tuesday.", "No puede parar. Tik conoce esa sensación. La tuvo el martes.", "Elle ne peut pas s'arrêter. Tik connaît. Tik a eu ça mardi.");
            yield return Yunus("We've brought it back! Hold still! Oh, it can't hold still.", "¡Te la traemos! ¡Quieta! Ay, si no puede estarse quieta.", "On te la rapporte ! Reste tranquille ! Ah, mais elle ne peut pas.");
            f.StartFight(boss.Pack, false);
        }

        public static IEnumerator<int> NightBack(Field f, StarTop top)
        {
            Synth.StopMusic();
            Actor yun = Walker(f, Actor.Yunus), tik = Walker(f, 2), sam = f.Player;
            Npc o = Find(f, "orrery");
            sam.WalkTo(o.X - 70, o.Y + 60, 2.4f); tik.WalkTo(o.X + 70, o.Y + 60, 2.4f); yun.WalkTo(o.X, o.Y + 40, 2);
            yield return Wait.Walk;
            AllFace(f, o);
            yun.Dir = Dir.Up; sam.Dir = Dir.Up; tik.Dir = Dir.Up;
            yield return Yunus("There. There you are. That's yours.", "Ya. Ya está. Esto es tuyo.", "Là. Voilà. C'est à toi.");
            Synth.Sfx(Music.unlock);
            f.Burst(Gfx.Smoke, 4, o.X, o.Y - 40, 9);
            yield return 60;
            int[] dusk = { 0xFFB08C98, 0xFF906878, 0xFF805864 };
            foreach (int c in dusk) { f.Map.Tint = c; yield return 40; }
            top.Stars();
            Synth.Play(Music.naming);
            yield return Tell("The great wheels slow, and slow, and rest. And over the open roof the stars come out, all at once, as if they had been waiting at the door.",
                              "Las grandes ruedas giran más despacio, más despacio, y descansan. Y sobre el techo abierto salen las estrellas, todas a la vez, como si esperaran tras la puerta.",
                              "Les grandes roues ralentissent, ralentissent, et se reposent. Et au-dessus du toit ouvert, les étoiles sortent toutes d'un coup, comme si elles attendaient derrière la porte.");
            tik.Show(1);
            yield return Tik("What are those?", "¿Qué son esas?", "C'est quoi, ça ?");
            yield return Yunus("Other people's windows.", "Las ventanas de otra gente.", "Les fenêtres d'autres gens.");
            yield return 60;
            var sah = new Npc("sahar", Actor.Sahar, 17 * 32 + 16, 13 * 32 + 10, Dir.Up);
            f.Map.Npcs.Add(sah);
            sah.WalkTo(o.X + 24, o.Y + 90, 2);
            yield return Wait.Walk;
            yield return Samira("Hold the lens. Up a bit. Four hundred and... no. Four thousand and... Oh. OH. It's enormous!", "Sujeta la lente. Un poco más arriba. Cuatrocientos... no. Cuatro mil... Ah. ¡AH! ¡Es enorme!", "Tiens la lentille. Un peu plus haut. Quatre cent... non. Quatre mille... Oh. OH. C'est immense !");
            yield return Sahar("You saw what it did to a clock, my girl. Take the night out of a thing, and it doesn't get any brighter. It only gets tired.", "Ya has visto lo que le hizo a un reloj, hija. Le quitas la noche a una cosa y no brilla más. Solo se cansa.",
                               "Tu as vu ce que ça a fait à une horloge, ma fille. On ôte la nuit d'une chose, et elle n'en brille pas plus. Elle se fatigue, c'est tout.");
            yield return Samira("Mm. If the tower's a hundred and twenty high... Yunus, write this down.", "Mm. Si la torre mide ciento veinte... Yunus, apunta esto.", "Mm. Si la tour fait cent vingt de haut... Yunus, note ça.");
            yun.Face(sah);
            yield return Yunus("She said it only gets tired. If we take the night away, won't everybody?", "Ha dicho que solo se cansa. Si quitamos la noche, ¿no se cansará todo el mundo?", "Elle a dit que ça se fatigue, c'est tout. Si on enlève la nuit, tout le monde va se fatiguer, non ?");
            sam.Face(yun);
            yield return Samira("That was a clock, and they took the night right out of it, with a hammer. I'm not taking it out of anything. I'm lighting one town.",
                                "Eso era un reloj, y le arrancaron la noche a martillazos. Yo no se la quito a nada. Yo alumbro un pueblo.",
                                "Ça, c'était une horloge, et on lui a arraché la nuit à coups de marteau. Moi, je ne l'ôte à rien du tout. J'éclaire un bourg.");
            sam.Dir = Dir.Up;
            yield return Samira("Look how much of it there is! It isn't going anywhere. Anybody who misses it can walk out past the last house, and there it'll be.",
                                "¡Mira cuánta hay! No se va a ir a ningún sitio. Quien la eche de menos, que pase de la última casa, y ahí la tendrá.",
                                "Regarde tout ce qu'il y en a ! Elle ne va pas s'en aller. Si elle manque à quelqu'un, il n'aura qu'à dépasser la dernière maison, et elle sera là.");
            yield return Yunus("And the bit that's in the town now? Where does that go?", "¿Y el trozo que ahora está en el pueblo? ¿Ese adónde va?", "Et le morceau qui est dans le bourg, maintenant ? Il va où, celui-là ?");
            sam.Face(yun);
            yield return Samira("Out there, with the rest. It's only a bit of dark, Yunus. It'll find somewhere.", "Ahí fuera, con el resto. Es solo un poco de oscuridad, Yunus. Ya encontrará dónde.", "Dehors, avec le reste. Ce n'est qu'un peu de noir, Yunus. Il trouvera bien une place.");
            tik.Face(yun); yun.Face(tik);
            yield return Tell("Yunus thinks of the cellar stairs. Tik looks at him, and keeps the secret.", "Yunus piensa en la escalera del sótano. Tik lo mira, y guarda el secreto.", "Yunus pense à l'escalier de la cave. Tik le regarde, et garde le secret.");
            sam.Face(sah);
            yield return Sahar("One town. Then what did you want to measure the whole sky for?", "Un pueblo. ¿Y entonces para qué querías medir el cielo entero?", "Un bourg. Alors pourquoi tu voulais mesurer le ciel tout entier ?");
            sam.Show(3);
            yield return 60;
            yield return Samira("...To see if it could be done.", "...Para ver si se podía.", "...Pour voir si c'était faisable.");
            yun.Face(sam);
            yield return Samira("A hundred and twenty, Yunus.", "Ciento veinte, Yunus.", "Cent vingt, Yunus.");
            Party.Set(Flag.NightBack);
            Party.RestAll();
            f.Map.Npcs.Remove(sah);
            f.FillTrail();
            yield return Tell("Samira has the measure of the sky. The King will be waiting.", "Samira ya tiene la medida del cielo. El Rey estará esperando.", "Samira a la mesure du ciel. Le Roi doit attendre.");
        }

        // ================================================================ yes
        public static IEnumerator<int> Report(Field f, Hall h)
        {
            yield return Wait.Fade;
            Npc king = Find(f, "king");
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            f.LookUp = 40;
            sam.WalkTo(13 * 32 + 16, 10 * 32 + 20, 2.4f); yun.WalkTo(11 * 32 + 16, 10 * 32 + 28, 2.4f); tik.WalkTo(15 * 32 + 16, 10 * 32 + 28, 2.4f);
            yield return Wait.Walk;
            AllFace(f, king); sam.Face(king);
            yield return King("Well? How big is it?", "¿Y bien? ¿Cómo es de grande?", "Alors ? Il est grand comment ?");
            yield return Samira("It can be done.", "Se puede hacer.", "C'est faisable.");
            king.Show(2);
            yield return 50;
            yield return Samira("A tower in the middle of Nurabad, where Omar's string is. A wick from Qamar, the longest ever woven. And kindling: heartwood, from the Whisperwood. One tree. Just the one.",
                                "Una torre en medio de Nurabad, donde está el cordel de Omar. Una mecha de Qamar, la más larga que se haya tejido. Y astillas: madera de corazón, del Bosque Susurrante. Un árbol. Solo uno.",
                                "Une tour au milieu de Nurabad, là où il y a la ficelle d'Omar. Une mèche de Qamar, la plus longue jamais tissée. Et du petit bois : du bois de coeur, du Bois aux Murmures. Un arbre. Un seul.");
            yield return King("And what does it burn?", "¿Y qué quema?", "Et qu'est-ce qu'elle brûle ?");
            yield return 40;
            yield return Samira("I'm working on that.", "En eso estoy.", "J'y travaille.");
            yield return King("When?", "¿Cuándo?", "Quand ?");
            yield return Dialog.Ask("SAMIRA", PSamira, Tr("...", "...", "..."), Tr("In a year or two.", "En un año o dos.", "Dans un an ou deux."), Tr("I can't promise.", "No puedo prometerlo.", "Je ne peux pas promettre."), Tr("By next spring.", "Para la próxima primavera.", "Au printemps prochain."));
            if (Dialog.Picked != 2) {
                yield return King("I see. ...It's three hundred and some sunsets, a year. I looked it up.", "Ya. ...Un año son trescientas y pico puestas de sol. Lo he mirado.", "Je vois. ...Un an, ça fait trois cents et quelques couchers de soleil. J'ai regardé.");
                yield return Samira("By next spring. I'll do it by next spring.", "Para la próxima primavera. La tendré para la próxima primavera.", "Au printemps prochain. Ce sera fait au printemps prochain.");
            }
            else yield return King("Next spring! I can count to spring.", "¡La próxima primavera! Hasta la primavera sé contar.", "Au printemps prochain ! Jusqu'au printemps, je sais compter.");
            yield return Tik("Samira has a letter that says spring.", "Samira tiene una carta que dice primavera.", "Samira a une lettre qui dit printemps.");
            sam.Show(3);
            yield return 70;
            yield return Samira("So I have.", "Pues sí.", "C'est vrai.");
            Party.Set(Flag.Reported);
            f.LookUp = 0;
            Game.Blink(() => f.Enter("town", 20, 10, Dir.Up));
            yield return 600;
        }

        public static IEnumerator<int> FirstStone(Field f, Town t)
        {
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            foreach (Npc n in f.Map.Npcs) n.Wanders = false;
            Npc zara = Find(f, "zara"), lady = Find(f, "lady"), kid = Find(f, "kid");
            zara.X = 17 * 32; zara.Y = 9 * 32 + 20; lady.X = 23 * 32 + 16; lady.Y = 9 * 32 + 10; kid.X = 22 * 32; kid.Y = 10 * 32 + 20;
            var omar = new Npc("omar", Actor.Omar, 19 * 32, 6 * 32 + 28, Dir.Down);
            var dal = new Npc("dalila", Actor.Dalila, 16 * 32, 8 * 32 + 20, Dir.Right);
            f.Map.Npcs.Add(omar); f.Map.Npcs.Add(dal);
            sam.X = 20 * 32; sam.Y = 9 * 32; yun.X = 18 * 32 + 10; yun.Y = 9 * 32 + 26; tik.X = 21 * 32 + 10; tik.Y = 9 * 32 + 20;
            foreach (Actor a in f.Walkers) a.Dir = Dir.Up;
            foreach (Npc n in new[] { zara, lady, kid }) n.Face(omar);
            f.LookUp = -20;
            yield return Wait.Fade;
            yield return Omar("Mind your toes! First stone! I'd like it noted that I was here for the first stone!", "¡Cuidado con los pies! ¡La primera piedra! ¡Que conste que yo estuve aquí en la primera piedra!", "Attention aux orteils ! Première pierre ! Je tiens à ce qu'on note que j'étais là pour la première pierre !");
            Synth.Sfx(Music.smash);
            f.Shake = 14;
            t.Stone();
            for (int i = 0; i < 3; i++) f.Burst(Gfx.Smoke, 4, 19 * 32 + i * 24, 6 * 32, 6);
            yield return 40;
            kid.Show(2); lady.Show(2);
            yield return Dialog.Say(Tr("KID", "NIÑA", "ENFANT"), -1, Tr("It's going to be the biggest lamp in the WORLD!", "¡Va a ser la lámpara más grande del MUNDO!", "Ça va être la plus grande lampe du MONDE !"));
            zara.Face(sam); sam.Face(zara);
            yield return Zara("It sounds lovely, dear. Will I still be able to see my window?", "Suena precioso, hija. ¿Seguiré viendo mi ventana?", "Ça a l'air ravissant, ma petite. Est-ce que je verrai toujours ma fenêtre ?");
            yield return Dialog.Ask("SAMIRA", PSamira, Tr("Of course you will.", "Pues claro que sí.", "Bien sûr que oui."), Tr("Nothing's going to change.", "No va a cambiar nada.", "Rien ne va changer."), Tr("You'll see it better than ever.", "La verás mejor que nunca.", "Vous la verrez mieux que jamais."));
            yield return Zara("That's all right, then.", "Entonces, muy bien.", "Alors, tout va bien.");
            dal.Face(sam);
            sam.Face(dal);
            yield return Dalila("That was a promise.", "Eso ha sido una promesa.", "Ça, c'était une promesse.");
            yield return Samira("It's a window, Dalila.", "Es una ventana, Dalila.", "C'est une fenêtre, Dalila.");
            yield return 40;
            // that night, a letter
            Synth.StopMusic();
            Party.Set(Flag.StoneLaid);
            Game.Blink(() => f.Enter("workshop", 9, 7, Dir.Up));
            yield return 600;
        }

        public static IEnumerator<int> Letter(Field f, Workshop w)
        {
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            f.Map.Npcs.RemoveAll(n => n.Id == "dalila" || n.Id == "omar");
            f.Map.Tint = 0xFFA87870;
            f.Map.Lights.Clear();
            w.Kiln(1.2f);
            f.Map.Lights.Add(new Light(7 * 32 + 16, 6 * 32 + 6, 1.6f, 0xFF184878));
            yun.Hidden = true;
            sam.X = 7 * 32 + 16; sam.Y = 7 * 32 + 18; sam.Dir = Dir.Up;
            tik.X = 9 * 32 + 26; tik.Y = 7 * 32 + 20; tik.Dir = Dir.Left;
            Synth.Play(Music.naming);
            yield return Wait.Fade;
            yield return 60;
            yield return Tell("\"Dear Halim. The flax sounds beautiful. Something has come up at work. I'm going to be a little late.\"", "\"Querido Halim: El lino suena precioso. Ha surgido una cosa en el trabajo. Voy a llegar un poco tarde.\"", "« Cher Halim. Le lin a l'air magnifique. Il y a eu un imprévu au travail. Je vais être un peu en retard. »");
            yield return Tik("Why?", "¿Por qué?", "Pourquoi ?");
            sam.Face(tik);
            yield return 50;
            yield return Samira("It's only one lamp, dear.", "Es solo una lámpara, cielo.", "Ce n'est qu'une lampe, mon grand.");
            sam.Dir = Dir.Up;
            Npc s = Find(f, "smoke");
            s.WalkTo(12 * 32 + 16, 7 * 32 + 20, 0.7f);
            yield return Wait.Walk;
            tik.Face(s);
            yield return 60;
            yield return Tell("Tik looks at the stairs, and at Samira, and doesn't say anything. He is keeping it.", "Tik mira hacia la escalera, y a Samira, y no dice nada. Lo está guardando.", "Tik regarde l'escalier, puis Samira, et ne dit rien. Il le garde.");
            yield return 60;
            Game.Blink(() => {
                yun.Hidden = false;
                foreach (Actor a in f.Walkers) { a.X = 9 * 32 + 16; a.Y = 7 * 32 + 28; a.Dir = Dir.Down; }
                f.FillTrail();
            });
            yield return 10;
            Party.Set(Flag.Chapter2Done);
            Party.RestAll();
            Party.Rest("workshop", -1);
            yield return Wait.Fade;
            IEnumerator<int> kept = Story.ChapterEnds(Tr("End of chapter two: THE KING'S ROAD", "Fin del capítulo dos: EL CAMINO DEL REY", "Fin du chapitre deux : LA ROUTE DU ROI"), "");
            while (kept.MoveNext()) yield return kept.Current;
            Game.Blink(() => f.Enter("workshop", 9, 8, Dir.Up));
            yield return 600;
        }

        // ================================================================ what the workshop and the town say in chapter two
        public static IEnumerator<int> DalilaTalks()
        {
            if (Party.Is(Flag.CartReady)) { IEnumerator<int> now = Story3.DalilaTalks(); while (now.MoveNext()) yield return now.Current; yield break; }
            yield return Party.Is(Flag.Reported) ? Dalila("I'll make him his glass. I'll make it as well as I can. I just want it noted that I said no.", "Le haré el cristal. Lo haré lo mejor que sepa. Solo quiero que conste que dije que no.", "Je lui ferai son verre. Je le ferai du mieux que je peux. Je tiens seulement à ce qu'on note que j'ai dit non.") :
                Party.Is(Flag.Lens) ? Dalila("Don't look at the sun with it. Don't let Tik look at the sun with it. Don't let Omar near it at all.", "No miréis el sol con ella. Que Tik no mire el sol con ella. Y que Omar ni se acerque.", "Ne regardez pas le soleil avec. Ne laissez pas Tik regarder le soleil avec. Et ne laissez pas Omar s'en approcher.") :
                Dalila("There's a cold spot by those stairs. My tea goes off in it.", "Junto a esa escalera hay un rincón frío. Se me estropea el té.", "Il y a un coin froid près de cet escalier. Mon thé n'y résiste pas.");
        }

        public static string TownWord(string who) => who switch {
            "zara" => Party.Is(Flag.Reported) ? Tr("I told my sister I'll still see my window. She said, who told you that? I said, the young lady who's building it.", "Le he dicho a mi hermana que seguiré viendo mi ventana. ¿Y eso quién lo dice?, me dice. Pues la señorita que la construye.",
                                                   "J'ai dit à ma soeur que je verrai toujours ma fenêtre. Elle me fait : qui t'a dit ça ? Je lui fais : la jeune dame qui la construit.") :
                      Tr("Is that a tortoise? Well, he's got lovely manners. He asked me why I was old.", "¿Eso es una tortuga? Pues qué educada. Me ha preguntado por qué soy vieja.", "C'est une tortue, ça ? Eh bien, elle est très polie. Elle m'a demandé pourquoi j'étais vieille."),
            "guard" => Tr("The King's road. You HAVE been sent for. I'd wipe your feet.", "El camino del Rey. A vosotros sí os han llamado. Yo me limpiaría los pies.", "La route du Roi. Vous, on vous A appelés. À votre place, je m'essuierais les pieds."),
            "kid" => Tr("Can he run? Bet he can't. ...Bet he can! Bet he could if he wanted!", "¿Sabe correr? A que no. ...¡A que sí! ¡A que si quisiera podría!", "Il sait courir ? Je parie que non. ...Je parie que si ! Je parie qu'il pourrait, s'il voulait !"),
            _ => null
        };
    }
}
