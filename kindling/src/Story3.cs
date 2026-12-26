// Story3.cs -- chapter three, "Just the One": an axe that nothing stops, a mine that sings, a door shut very neatly, and a wood that
// has never told a lie. docs/STORY.md has the whole of it. (The maps are in Iron.cs and Wood.cs.)
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Story3
    {
        const int PSamira = 40, PYunus = 41, PDalila = 42, POmar = 43, PTik = 2;

        static int Samira(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Yunus(string en, string es, string fr) => Dialog.Say("YUNUS", PYunus, Tr(en, es, fr));
        static int Dalila(string en, string es, string fr) => Dialog.Say("DALILA", PDalila, Tr(en, es, fr));
        static int Omar(string en, string es, string fr) => Dialog.Say("OMAR", POmar, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int Bashir(string en, string es, string fr) => Dialog.Say("BASHIR", -1, Tr(en, es, fr));
        static int Hamid(string en, string es, string fr) => Dialog.Say("HAMID", -1, Tr(en, es, fr));
        static int Warden(string en, string es, string fr) => Dialog.Say(Tr("THE WARDEN", "EL GUARDIÁN", "LE GARDIEN"), -1, Tr(en, es, fr));
        static int Root(string en, string es, string fr) => Dialog.Say(Tr("THE OLD ROOT", "LA RAÍZ VIEJA", "LA VIEILLE RACINE"), -1, Tr(en, es, fr));
        static int KingsMan(string en, string es, string fr) => Dialog.Say(Tr("THE KING'S MAN", "EL HOMBRE DEL REY", "L'HOMME DU ROI"), 44, Tr(en, es, fr));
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

        // ================================================================ morning: one tree
        public static IEnumerator<int> Morning(Field f)
        {
            f.PlayMusic();
            yield return Wait.Fade;
            Actor yun = Walker(f, Actor.Yunus), tik = Walker(f, 2), sam = f.Player;
            Npc dal = Find(f, "dalila"), omar = Find(f, "omar");
            sam.WalkTo(9 * 32 + 16, 7 * 32 + 26, 2); yun.WalkTo(11 * 32, 8 * 32, 2); tik.WalkTo(7 * 32 + 16, 8 * 32 + 8, 1.8f);
            yield return Wait.Walk;
            sam.Dir = Dir.Up; yun.Dir = Dir.Up; tik.Dir = Dir.Up;
            yield return Tell("Chapter three: JUST THE ONE", "Capítulo tres: SOLO UNO", "Chapitre trois : UN SEUL");
            yield return Samira("Heartwood. It's the only thing that burns hot enough to start a wick that size. One good tree, cut up small.",
                                "Madera de corazón. Es lo único que arde con fuerza para encender una mecha así. Un buen árbol, cortado menudo.",
                                "Du bois de coeur. Il n'y a que ça qui brûle assez fort pour allumer une mèche pareille. Un bel arbre, débité menu.");
            dal.Face(sam);
            yield return Dalila("How many?", "¿Cuántos?", "Combien ?");
            yield return Samira("One.", "Uno.", "Un.");
            yield return Dalila("I'll write that down.", "Me lo apunto.", "Je le note.");
            dal.Dir = Dir.Up;
            yield return 40;
            yield return Tell("Dalila takes a bit of chalk, and writes it on the wall beside the kiln: ONE.", "Dalila coge una tiza y lo escribe en la pared, junto al horno: UNO.", "Dalila prend un bout de craie et l'écrit au mur, près du four : UN.");
            dal.Dir = Dir.Down;
            omar.WalkTo(6 * 32, 8 * 32 + 20, 2);
            yield return Wait.Walk;
            AllFace(f, omar);
            yield return Omar("You can't cut heartwood! I knew a man who tried. He still had an axe when he started.", "¡La madera de corazón no se corta! Conocí a uno que lo intentó. Al empezar aún tenía hacha.",
                              "Ça ne se coupe pas, le bois de coeur ! J'ai connu un homme qui a essayé. Au début, il avait encore une hache.");
            yield return Samira("A steel one. I want star iron. It falls out of the sky, and nothing stops it. There's a vein under the Ironroot Hills.",
                                "De acero. Yo quiero hierro estelar. Cae del cielo, y nada lo detiene. Hay una veta bajo las Colinas de Raíz de Hierro.",
                                "En acier. Moi, je veux du fer stellaire. Il tombe du ciel, et rien ne l'arrête. Il y en a un filon sous les Collines de Racine-de-Fer.");
            yield return Tik("Why does it fall?", "¿Por qué se cae?", "Pourquoi il tombe ?");
            yield return Samira("Nobody's ever asked it not to.", "Nadie le ha pedido nunca que no lo haga.", "Personne ne lui a jamais demandé de ne pas le faire.");
            omar.Show(0);
            yield return Omar("I've got a cart! It's outside now! I'm not even late!", "¡Yo tengo un carro! ¡Está fuera, ahora mismo! ¡Y ni siquiera llego tarde!", "J'ai une charrette ! Elle est dehors, là, maintenant ! Et je ne suis même pas en retard !");
            omar.WalkTo(9 * 32 + 16, 10 * 32 + 28, 3);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(omar);
            Synth.Sfx(Music.door);
            Party.Set(Flag.CartReady);
            yield return Tell("Omar's cart is waiting in the south-east of the square.", "El carro de Omar espera al sureste de la plaza.", "La charrette d'Omar attend au sud-est de la place.");
            f.FillTrail();
        }

        // ================================================================ Omar's cart, which goes where the story goes
        public static IEnumerator<int> Cart(Field f)
        {
            string here = f.Map.Name, home = Tr("Home", "A casa", "À la maison"), stay = Tr("Not yet", "Todavía no", "Pas encore"),
                   hills = Tr("The Ironroot Hills", "Raíz de Hierro", "Racine-de-Fer"), wood = Tr("The Whisperwood", "El Bosque Susurrante", "Le Bois aux Murmures");
            string[] to;
            if (Party.Is(Flag.FortyCut)) {
                if (!Party.Is(Flag.HeardLie)) yield return Omar("There you are! What kept you? It's a straight road.", "¡Por fin! ¿Qué os ha entretenido? Si el camino es recto.", "Vous voilà ! Qu'est-ce qui vous a retenus ? C'est tout droit.");
                else yield return Omar("What kept you? ...You too? That wood sent me round the same tree four times! I've put up a sign.", "¿Qué os ha entretenido? ...¿A vosotros también? ¡Ese bosque me ha hecho dar cuatro vueltas al mismo árbol! He puesto un cartel.",
                                       "Qu'est-ce qui vous a retenus ? ...Vous aussi ? Ce bois m'a fait faire quatre fois le tour du même arbre ! J'ai mis une pancarte.");
                yield return Yunus("It never did that before.", "Antes no hacía eso.", "Avant, il ne faisait pas ça.");
                yield return Omar("Well, it does it now. Up you get.", "Pues ahora lo hace. Arriba, venga.", "Eh bien, maintenant, il le fait. Allez, montez.");
                Synth.StopMusic();
                Party.RestAll();
                Game.Blink(() => f.Enter("workshop", 9, 9, Dir.Up));
                yield return 600;
            }
            bool shut = Party.Is(Flag.MineShut);
            if (here == "town") to = shut ? new[] { wood, hills, stay } : new[] { hills, stay };
            else if (here == "hills") to = shut ? new[] { wood, home, stay } : new[] { home, stay };
            else to = new[] { home, stay };
            yield return Dialog.Ask("OMAR", POmar, Tr("Mind the seat, there's a nail in it. Where to?", "Cuidado con el asiento, que tiene un clavo. ¿Adónde?", "Attention au siège, il y a un clou. On va où ?"), to);
            string go = to[Dialog.Picked];
            if (go == stay) yield break;
            Synth.Sfx(Music.door);
            Game.Blink(() => {
                if (go == hills) f.Enter("hills", 12, 31, Dir.Up);
                else if (go == wood) f.Enter("wood", 14, 5, Dir.Down);
                else f.Enter("town", 29, 27, Dir.Left);
            });
            yield return 10;
            yield return Wait.Fade;
        }

        // ================================================================ the Ironroot Hills
        public static IEnumerator<int> HillsSeen(Field f)
        {
            Party.Set(Flag.SeenHills);
            yield return Wait.Fade;
            yield return Yunus("Listen! There's somebody singing under the ground!", "¡Escuchad! ¡Hay alguien cantando bajo tierra!", "Écoutez ! Il y a quelqu'un qui chante sous la terre !");
            yield return Omar("That's the miners. They sing so they always know where everybody is. I'll wait here. If I sing, people know where I am.", "Son los mineros. Cantan para saber siempre dónde está cada uno. Yo espero aquí. Si canto, la gente sabe dónde estoy.",
                              "Ce sont les mineurs. Ils chantent pour toujours savoir où est chacun. Moi, j'attends ici. Si je chante, les gens savent où je suis.");
        }

        public static IEnumerator<int> Smith(Field f, Hills h, Npc n)
        {
            if (Party.Is(Flag.MineShut)) {
                yield return Bashir("Closed, till the spring. I've eleven miners sitting in my kitchen, singing.", "Cerrada hasta la primavera. Tengo a once mineros sentados en la cocina, cantando.", "Fermée jusqu'au printemps. J'ai onze mineurs assis dans ma cuisine, qui chantent.");
                yield break;
            }
            if (Party.Is(Flag.Axe)) {
                yield return Bashir("It's your axe. It's their mine. I only do the hammering.", "El hacha es vuestra. La mina es de ellos. Yo solo doy martillazos.", "La hache est à vous. La mine est à eux. Moi, je ne fais que taper.");
                yield break;
            }
            if (!Party.Is(Flag.StarIron)) {
                if (!Party.Is(Flag.MetBashir)) {
                    Party.Set(Flag.MetBashir);
                    yield return Bashir("Bashir, smith. My mother was a Bashir too, and hers. It saves painting the sign again.", "Bashir, herrero. Mi madre también era Bashir, y la suya. Así no hay que repintar el cartel.",
                                        "Bashir, forgeron. Ma mère aussi était une Bashir, et la sienne. Ça évite de repeindre l'enseigne.");
                    yield return Samira("I need an axe that will cut heartwood.", "Necesito un hacha que corte madera de corazón.", "Il me faut une hache qui coupe le bois de coeur.");
                    yield return Bashir("Why? What did it do?", "¿Por qué? ¿Qué os ha hecho?", "Pourquoi ? Qu'est-ce qu'il vous a fait ?");
                    yield return Samira("Nothing! It's for a lamp. We only want the one tree.", "¡Nada! Es para una lámpara. Solo queremos un árbol.", "Rien ! C'est pour une lampe. On ne veut qu'un seul arbre.");
                }
                yield return Bashir("Star iron, then. It's at the very bottom of the mine. Help yourselves: nobody owns it. That's what's nice about it.", "Hierro estelar, entonces. Está al fondo del todo de la mina. Servíos: no es de nadie. Es lo bueno que tiene.",
                                    "Du fer stellaire, alors. Il est tout au fond de la mine. Servez-vous : il n'est à personne. C'est ce qu'il a de bien.");
                yield break;
            }
            yield return Bashir("That's a good lump! Stand back. It spits.", "¡Buen trozo! Apartaos, que salpica.", "Beau morceau ! Reculez. Ça crache.");
            float fx = Hills.FireX * 32 + 16, fy = Hills.FireY * 32 + 16, ax = fx + 32, ay = fy + 32, hx = n.X, hy = n.Y;
            n.WalkTo(fx - 28, fy + 10, 1.8f);
            yield return Wait.Walk;
            n.Dir = Dir.Right;
            Synth.StopMusic();
            n.Pose = Actor.Cast;
            for (int i = 0; i < 3; i++) {
                Synth.Sfx(Music.burn);
                for (int k = 0; k < 3; k++) f.Burst(Gfx.Fire, 4, fx + (k - 1) * 9, fy + 2, 5 + k).Scale = 1.3f;
                yield return 24;
            }
            n.Pose = -1;
            n.WalkTo(fx - 28, ay + 30, 1.8f);
            yield return Wait.Walk;
            n.WalkTo(ax + 28, ay + 30, 1.8f);
            yield return Wait.Walk;
            n.WalkTo(ax + 28, ay + 8, 1.8f);
            yield return Wait.Walk;
            n.Dir = Dir.Left;
            // he keeps time with the singing below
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
            yield return Bashir("Look at that. It's cut the anvil. I liked that anvil.", "Mirad eso. Ha cortado el yunque. Le tenía cariño a ese yunque.", "Regardez-moi ça. Elle a coupé l'enclume. Je l'aimais bien, cette enclume.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.Axe);
            while (got.MoveNext()) yield return got.Current;
            // and here comes everybody
            var man = new Npc("herald", Actor.Herald, 31 * 32 + 16, 9 * 32 + 28, Dir.Right);
            f.Map.Npcs.Add(man);
            man.WalkTo(f.Player.X - 60, f.Player.Y, 3);
            yield return Wait.Walk;
            AllFace(f, man); n.Face(man); man.Face(f.Player);
            yield return KingsMan("I am told there is an iron that nothing stops. His Majesty's guards would like some. So would the masons, and the butcher. So, I am afraid, would everybody.",
                                  "Me dicen que hay un hierro que nada detiene. A la guardia de Su Majestad le gustaría tenerlo. Y a los albañiles, y al carnicero. Me temo que a todo el mundo.",
                                  "On me dit qu'il existe un fer que rien n'arrête. Les gardes de Sa Majesté en voudraient. Les maçons aussi, et le boucher. Tout le monde, j'en ai peur.");
            yield return Bashir("There's plenty! Nobody owns it!", "¡Hay de sobra! ¡No es de nadie!", "Il y en a plein ! Il n'est à personne !");
            f.Player.Show(3);
            yield return 60;
            yield return Samira("If everybody had an axe like this, there wouldn't be a wood by Friday.", "Si todos tuvieran un hacha así, el viernes ya no quedaría bosque.", "Si tout le monde avait une hache pareille, vendredi, il n'y aurait plus de bois.");
            yield return Yunus("We've got one.", "Nosotros tenemos una.", "Nous, on en a une.");
            yield return Samira("We only want one tree. I'll shut the mine. Just till the Lamp's lit, so nobody does anything silly.", "Nosotros solo queremos un árbol. Cerraré la mina. Solo hasta que se encienda la Lámpara, para que nadie haga tonterías.",
                                "Nous, on ne veut qu'un arbre. Je vais fermer la mine. Juste le temps d'allumer la Lampe, pour que personne ne fasse de bêtises.");
            yield return Bashir("And if YOU want some more?", "¿Y si vosotros queréis más?", "Et si VOUS, vous en voulez encore ?");
            yield return Samira("Well. We'd know where it was.", "Bueno. Nosotros sabríamos dónde está.", "Eh bien... nous, on saurait où il est.");
            man.WalkTo(31 * 32 + 16, 9 * 32 + 28, 3);
            n.WalkTo(hx, hy, 2);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(man);
            f.PlayMusic();
            yield return Tell("Shut the door of the mine.", "Cierra la puerta de la mina.", "Fermez la porte de la mine.");
        }

        /// The last thing done here: by the player, with the A button, and it could not be easier.
        public static IEnumerator<int> ShutMine(Field f, Hills h)
        {
            if (!Party.Is(Flag.Axe)) yield break;
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            float x = Hills.DoorX * 32 + 16, y = Hills.DoorY * 32 + 28;
            sam.WalkTo(x + 44, y + 36, 2); yun.WalkTo(x + 84, y + 50, 2); tik.WalkTo(x + 60, y + 76, 2);
            yield return Wait.Walk;
            Synth.StopMusic();
            sam.Dir = Dir.Left; yun.Dir = Dir.Left; tik.Dir = Dir.Left;
            var men = new List<Npc>();
            for (int i = 0; i < 4; i++) {
                var m = new Npc("out" + i, i == 3 ? 23 : i == 1 ? 21 : 20, x, y, Dir.Down);
                f.Map.Npcs.Add(m);
                men.Add(m);
                Synth.Sfx(Music.door);
                m.WalkTo(x - 40 - i % 2 * 40, y + 40 + i / 2 * 34, 2);
                yield return Wait.Walk;
                m.Dir = Dir.Right;
            }
            yield return Hamid("Is that everybody? Sing!", "¿Estamos todos? ¡Cantad!", "Tout le monde est là ? Chantez !");
            for (int i = 0; i < 3; i++) { men[i].Show(2); Synth.Sfx(Music.ticks); yield return 24; }
            yield return Hamid("That's everybody. ...Oh. I've left my lunch.", "Estamos todos. ...Ay. Me he dejado el almuerzo.", "Tout le monde est là. ...Ah. J'ai oublié mon déjeuner.");
            yield return Samira("You'll have it back in the spring.", "Lo tendrás otra vez en primavera.", "Tu le retrouveras au printemps.");
            sam.WalkTo(x + 24, y + 26, 2);
            yield return Wait.Walk;
            sam.Dir = Dir.Up;
            sam.Pose = Actor.Cast;
            for (int i = 0; i < 3; i++) {
                Synth.Sfx(Music.light);
                f.Burst(Gfx.Heal, 4, (Hills.DoorX - 1 + i) * 32 + 16, Hills.DoorY * 32 - 30, 8).Scale = 1.4f;
                yield return 30;
            }
            h.Shut();
            Synth.Sfx(Music.smash);
            f.Shake = 24;
            sam.Pose = -1;
            yield return 70;
            Party.Set(Flag.MineShut);
            // nobody may wake up behind that door
            if (Party.Rested == "mine" || Party.Rested == "galleries" || Party.Rested == "vein") Party.Rest("hills", -1);
            sam.Dir = Dir.Down;
            yield return Yunus("It's very neat.", "Ha quedado muy pulcro.", "C'est très soigné.");
            yield return Samira("Isn't it?", "¿A que sí?", "N'est-ce pas ?");
            yield return Tik("Who will tell the warden that it is morning?", "¿Quién le dirá al guardián que es de día?", "Qui dira au gardien que c'est le matin ?");
            yield return 40;
            yield return Samira("I will. When we open it up again.", "Yo. Cuando la volvamos a abrir.", "Moi. Quand on la rouvrira.");
            foreach (Npc m in men) m.WalkTo(31 * 32 + 16, 9 * 32 + 28, 2.4f);
            yield return Wait.Walk;
            foreach (Npc m in men) f.Map.Npcs.Remove(m);
            yield return Tell("The Whisperwood is a long way west. Omar says he knows a road.", "El Bosque Susurrante queda muy al oeste. Omar dice que conoce un camino.", "Le Bois aux Murmures est loin à l'ouest. Omar dit qu'il connaît une route.");
            f.PlayMusic();
            f.FillTrail();
        }

        // ================================================================ the mine
        public static IEnumerator<int> MineSeen(Field f)
        {
            Party.Set(Flag.SeenMine);
            yield return Wait.Fade;
            yield return Tell("Far down, somebody sings half a line. From three other places, three people sing the other half.", "Muy abajo, alguien canta medio verso. Desde otros tres sitios, tres personas cantan la otra mitad.",
                              "Tout en bas, quelqu'un chante la moitié d'un vers. De trois autres endroits, trois personnes chantent l'autre moitié.");
            yield return Yunus("One and three. They're all there!", "Uno y tres. ¡Están todos!", "Un et trois. Ils sont tous là !");
            yield return Tik("Tik will sing too!", "¡Tik también cantará!", "Tik aussi va chanter !");
            yield return Samira("Then they'd count one too many, dear, and go and look for him.", "Entonces les saldría uno de más, cielo, y saldrían a buscarlo.", "Alors ils en compteraient un de trop, mon grand, et ils iraient le chercher.");
        }

        public static IEnumerator<int> Miner(Npc n)
        {
            if (n.Id == "miner") yield return Dialog.Say(Tr("MINER", "MINERO", "MINEUR"), -1, Tr("Sing when you go round a corner. If nobody answers, sing louder. If something answers that isn't one of us, come back up.",
                "Cantad al doblar cada esquina. Si nadie responde, cantad más fuerte. Si responde algo que no es de los nuestros, volved arriba.", "Chantez à chaque tournant. Si personne ne répond, chantez plus fort. Si ce qui répond n'est pas des nôtres, remontez."));
            else yield return Dialog.Say(Tr("PUMP MAN", "BOMBERO DE POZO", "POMPIER DE FOND"), -1, Party.Is(Flag.Pumped) ? Tr("Hear her go! I could kiss her. I have.", "¡Cómo suena! Me la comería a besos. Ya lo he hecho.", "Écoutez-la tourner ! Je l'embrasserais. C'est déjà fait.") :
                Tr("Both boilers are out, so the pump's stopped, so the hall's a lake. We've sent for a lampwright. I think you're it. Light the pair of them.", "Las dos calderas se han apagado, la bomba se ha parado y la sala es un lago. Hemos pedido un lamparero. Creo que sois vosotros. Encended las dos.",
                   "Les deux chaudières sont éteintes, donc la pompe s'est arrêtée, donc la salle est un lac. On a demandé un lampiste. Je crois que c'est vous. Allumez-les toutes les deux."));
        }

        public static IEnumerator<int> HamidTalks()
        {
            yield return Hamid("Don't mind me, I'm the weight. The gate wants two heavy things or it won't open. We've a stone for that plate, and we've got me for this one.",
                               "No me hagáis caso, soy el peso. La reja pide dos cosas pesadas o no se abre. Para esa placa hay una piedra, y para esta estoy yo.",
                               "Ne faites pas attention, je suis le poids. La grille veut deux choses lourdes, sinon elle reste fermée. Pour cette plaque-là, on a une pierre, et pour celle-ci, on a moi.");
            yield return Hamid("They bring me my lunch. What day is it?", "Me traen el almuerzo. ¿Qué día es hoy?", "On m'apporte mon déjeuner. On est quel jour ?");
        }

        /// The stone is on its plate, and Hamid on his.
        public static IEnumerator<int> HamidFree(Field f, Mine m)
        {
            Npc h = Find(f, "hamid");
            Actor yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            IEnumerator<int> open = m.OpenPlates();
            while (open != null && open.MoveNext()) yield return open.Current;
            yield return Hamid("There she goes. Is that it? Can I get down?", "Ahí va. ¿Ya está? ¿Puedo bajar?", "Et voilà. C'est tout ? Je peux descendre ?");
            yun.WalkTo(h.X - 34, h.Y + 6, 3);
            yield return Wait.Walk;
            yun.Face(h); h.Face(yun);
            yield return Yunus("Did nobody tell you that you could stop?", "¿Nadie te ha dicho que podías parar?", "Personne ne t'a dit que tu pouvais arrêter ?");
            yield return Hamid("It never came up.", "No surgió el tema.", "Ça ne s'est jamais présenté.");
            f.Player.Show(3);
            yield return 60;
            yield return Yunus("You can stop. Off you get. Look, there's a perfectly good rock.", "Puedes parar. Venga, baja. Mira, aquí hay una roca estupenda.", "Tu peux arrêter. Allez, descends. Regarde, il y a un très bon rocher.");
            h.WalkTo(h.X, h.Y + 40, 2);
            yun.WalkTo(h.X, h.Y - 2, 2);
            yield return Wait.Walk;
            Synth.Sfx(Music.push);
            m.Rock();
            f.Shake = 8;
            yun.X = h.X; yun.Y = h.Y - 4;
            f.Burst(Gfx.Smoke, 4, Mine.HamidX * 32 + 16, Mine.HamidY * 32 + 28, 5);
            yield return 30;
            h.Face(yun);
            yield return Hamid("Has that rock always been there?", "¿Esa roca ha estado ahí siempre?", "Ce rocher a toujours été là ?");
            Party.Set(Flag.HamidFree);
            h.WalkTo(28 * 32 + 16, 11 * 32 + 20, 2);
            yield return Wait.Walk;
            h.WalkTo(18 * 32 + 16, 11 * 32 + 20, 2.4f);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(h);
            yield return Tell("He goes off up the passage, singing. Three voices answer, and then all four stop, and laugh.", "Se va por la galería, cantando. Responden tres voces, y luego las cuatro callan y se echan a reír.",
                              "Il s'éloigne dans la galerie en chantant. Trois voix répondent, puis toutes les quatre s'arrêtent, et rient.");
            f.FillTrail();
        }

        /// Both boilers burn: the hall runs dry.
        public static IEnumerator<int> PumpStarts(Field f)
        {
            yield return 30;
            Synth.Sfx(Music.switchon);
            f.Shake = 30;
            yield return 50;
            Synth.Sfx(Music.splash);
            yield return Tell("Somewhere below, something very large clears its throat. The water goes down the wall, one brick at a time.", "En algún lugar, abajo, algo muy grande carraspea. El agua va bajando por la pared, ladrillo a ladrillo.",
                              "Quelque part en dessous, quelque chose de très gros se racle la gorge. L'eau descend le long du mur, une brique après l'autre.");
            Party.Set(Flag.Pumped);
            int x = (int)f.Player.X / 32, y = (int)(f.Player.Y - 4) / 32, d = f.Player.Dir;
            Game.Blink(() => f.Enter("galleries", x, y, d));
            yield return 600;
        }

        public static IEnumerator<int> Dry(Field f)
        {
            Party.Set(Flag.SeenDry);
            yield return Wait.Fade;
            yield return Tik("Where does the water go?", "¿Adónde va el agua?", "Où va l'eau ?");
            yield return Samira("Down, dear.", "Hacia abajo, cielo.", "En bas, mon grand.");
            yield return Tik("And then who has it?", "¿Y luego quién la tiene?", "Et après, c'est qui qui l'a ?");
            yield return Samira("...I'll look into it.", "...Ya lo averiguaré.", "...Je me renseignerai.");
        }

        public static IEnumerator<int> WardenWakes(Field f, Foe w)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.smash);
            yield return 40;
            yield return Warden("NIGHT SHIFT. THE MINERS ARE ASLEEP. NOTHING LEAVES.", "TURNO DE NOCHE. LOS MINEROS DUERMEN. NO SALE NADA.", "ÉQUIPE DE NUIT. LES MINEURS DORMENT. RIEN NE SORT.");
            yield return Samira("It's one of ours! It minds the vein while the miners sleep.", "¡Es de los nuestros! Vigila la veta mientras los mineros duermen.", "C'est un des nôtres ! Il garde le filon pendant que les mineurs dorment.");
            yield return Yunus("But it's the middle of the morning.", "Pero si es media mañana.", "Mais on est en plein milieu de la matinée.");
            yield return Samira("It doesn't know that. It's never been up.", "Él no lo sabe. Nunca ha subido.", "Il ne le sait pas. Il n'est jamais monté.");
            yield return Warden("NOTHING LEAVES.", "NO SALE NADA.", "RIEN NE SORT.");
            f.StartFight(w.Pack, false);
        }

        public static IEnumerator<int> WardenFalls(Field f, Vein v)
        {
            Party.Set(Flag.WardenDown);
            Synth.StopMusic();
            Npc w = v.Kneel();
            Actor yun = Walker(f, Actor.Yunus);
            AllFace(f, w);
            yield return 40;
            yield return Warden("...MORNING?", "...¿YA ES DE DÍA?", "...C'EST LE MATIN ?");
            yun.WalkTo(w.X - 44, w.Y + 14, 2);
            yield return Wait.Walk;
            yun.Face(w);
            yield return Yunus("Yes. It's morning. You did the whole night.", "Sí. Ya es de día. Has hecho la noche entera.", "Oui. C'est le matin. Tu as fait toute la nuit.");
            yield return Warden("GOOD.", "BIEN.", "BIEN.");
            yield return 50;
            f.Player.WalkTo(w.X, w.Y + 44, 2);
            yield return Wait.Walk;
            f.Player.Dir = Dir.Up;
            IEnumerator<int> got = Quest.GetTool(f, Flag.StarIron);
            while (got.MoveNext()) yield return got.Current;
            Synth.StopMusic();
            f.Player.Dir = Dir.Up;
            Synth.Sfx(Music.ticks);
            for (int i = 0; i < 3; i++) { f.Burst(Gfx.Spark, 2, w.X + (i - 1) * 14, w.Y - 34, 8); yield return 16; }
            w.Statue = Gfx.Big2;
            yield return Samira("There. Good as new. The same again tonight, please.", "Ya está. Como nuevo. Esta noche lo mismo, por favor.", "Voilà. Comme neuf. La même chose ce soir, s'il te plaît.");
            yield return Warden("UNTIL MORNING.", "HASTA QUE SEA DE DÍA.", "JUSQU'AU MATIN.");
            yield return Yunus("How will it know?", "¿Y cómo lo sabrá?", "Comment il le saura ?");
            yield return Samira("Somebody will come and tell it.", "Vendrá alguien a decírselo.", "Quelqu'un viendra le lui dire.");
            Party.RestAll();
            f.PlayMusic();
            f.FillTrail();
        }

        // ================================================================ the Whisperwood
        public static IEnumerator<int> WoodSeen(Field f)
        {
            Party.Set(Flag.SeenWood);
            yield return Wait.Fade;
            Synth.Sfx(Music.text);
            f.Float(Tr("...good morning. mind the step...", "...buenos días. cuidado con el escalón...", "...bonjour. attention à la marche..."), f.Player.X, f.Player.Y - 70, Gfx.GreenInk).Slow = 4;
            yield return 90;
            Actor tik = Walker(f, 2);
            Synth.Sfx(Music.hit);
            tik.Show(0);
            yield return 30;
            yield return Tik("There was a step!", "¡Sí que había un escalón!", "Il y avait bien une marche !");
            yield return Samira("It talks at the forks. Do what it says. It's never told anybody anything that wasn't so.", "Habla en los cruces. Hacedle caso. Nunca le ha dicho a nadie nada que no fuera así.", "Il parle aux fourches. Faites ce qu'il dit. Il n'a jamais rien dit à personne qui ne soit vrai.");
            yield return Yunus("Why not?", "¿Por qué no?", "Pourquoi ?");
            yield return Samira("I don't think it knows there's another way to do it.", "Creo que no sabe que se puede hacer de otra manera.", "Je crois qu'il ne sait pas qu'on peut faire autrement.");
        }

        static void Whisper(Field f, float x, float y, string s)
        {
            Synth.Sfx(Music.text);
            f.Float(s, x, y, Gfx.GreenInk).Slow = 3;
        }

        static readonly string[,] counts = {
            { "...one...", "...two...", "...three...", "...eight...", "...sixteen...", "...twenty-four...", "...thirty-two...", "...forty..." },
            { "...uno...", "...dos...", "...tres...", "...ocho...", "...dieciséis...", "...veinticuatro...", "...treinta y dos...", "...cuarenta..." },
            { "...un...", "...deux...", "...trois...", "...huit...", "...seize...", "...vingt-quatre...", "...trente-deux...", "...quarante..." },
        };

        public static IEnumerator<int> HeartSeen(Field f, Heart h)
        {
            Npc omar = Find(f, "omar"), root = Find(f, "root");
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            yield return Wait.Fade;
            if (Party.Is(Flag.SeenHeart)) {             // they fell to what got up out of the ground: once more
                f.StartFight(8, false);
                yield break;
            }
            f.LookUp = 20;
            sam.WalkTo(17 * 32 + 16, 8 * 32 + 20, 2.8f); yun.WalkTo(15 * 32 + 26, 8 * 32 + 28, 2.8f); tik.WalkTo(19 * 32 + 6, 8 * 32 + 28, 2.8f);
            yield return Wait.Walk;
            sam.Dir = Dir.Up; yun.Dir = Dir.Up; tik.Dir = Dir.Up;
            omar.Show(2);
            yield return Omar("There's a road round the back! Well, there is now. I brought four carts, in case it's a big one.", "¡Hay un camino por detrás! Bueno, ahora lo hay. He traído cuatro carros, por si es de los grandes.",
                              "Il y a une route par-derrière ! Enfin, maintenant, il y en a une. J'ai pris quatre charrettes, au cas où il serait gros.");
            f.Shake = 12;
            yield return 30;
            AllFace(f, root); sam.Face(root);
            yield return Root("LITTLE LIGHTS. THE WIND SAID THREE OF YOU. WHAT DO YOU NEED?", "LUCECITAS. EL VIENTO DIJO QUE ERAIS TRES. ¿QUÉ NECESITÁIS?", "PETITES LUMIÈRES. LE VENT A DIT QUE VOUS ÉTIEZ TROIS. DE QUOI AVEZ-VOUS BESOIN ?");
            yield return Samira("One tree, please. Just the one.", "Un árbol, por favor. Solo uno.", "Un arbre, s'il vous plaît. Un seul.");
            yield return Root("ONE. ONE IS A GOOD NUMBER. TAKE ANY OF THE RED. THEY ARE OLD, AND SAY THEY DON'T MIND.", "UNO. UNO ES BUEN NÚMERO. COGED CUALQUIERA DE LOS ROJOS. SON VIEJOS, Y DICEN QUE NO LES IMPORTA.",
                              "UN. UN EST UN BON NOMBRE. PRENEZ L'UN DES ROUGES. ILS SONT VIEUX, ET DISENT QUE ÇA NE LES DÉRANGE PAS.");
            yield return Yunus("Thank you. We'll be careful.", "Gracias. Tendremos cuidado.", "Merci. On fera attention.");
            yield return Root("LIGHT IT KINDLY, AND ONE WILL--", "ENCENDEDLO CON CARIÑO, Y UNO SOLO...", "ALLUMEZ-LE AVEC DOUCEUR, ET UN SEUL...");
            Synth.Sfx(Music.smash);
            f.Shake = 10;
            omar.Show(0);
            yield return Omar("That was me! That was only the saws! Carry on!", "¡He sido yo! ¡Eran solo las sierras! ¡Seguid!", "C'était moi ! Ce n'étaient que les scies ! Continuez !");
            tik.WalkTo(Heart.StoneX * 32 + 16, Heart.StoneY * 32 + 58, 2);
            yield return Wait.Walk;
            tik.Dir = Dir.Up;
            yield return Tik("Tik will count! Tik will make a mark on this stone.", "¡Tik los contará! Tik hará una marca en esta piedra.", "Tik va compter ! Tik fera une marque sur cette pierre.");
            Party.Set(Flag.SeenHeart);
            f.LookUp = 0;
            yield return Tell("Cut one tree. (A: the axe)", "Corta un árbol. (A: el hacha)", "Coupez un arbre. (A : la hache)");
            f.FillTrail();
        }

        /// The player cuts; then there is a reason for one more. Eight times.
        public static IEnumerator<int> Cut(Field f, Heart h, Prop p)
        {
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            Npc omar = Find(f, "omar"), root = Find(f, "root");
            float x = p.X * 32 + 16, y = p.Y * 32 + 28;
            int swings = h.Count < 3 ? 4 : h.Count < 30 ? 3 : 2;       // it gets easier
            for (int i = 0; i < swings; i++) {
                sam.Pose = Actor.Attack + (sam.Dir == Dir.Down ? 0 : sam.Dir == Dir.Up ? 1 : sam.Dir);
                Synth.Sfx(i < swings - 1 ? Music.hit : Music.smash);
                f.Shake = i < swings - 1 ? 4 : 12;
                for (int k = 0; k < 4; k++) f.Burst(Gfx.Spark, 2, x + Game.Roll(24) - 12, y - Game.Roll(20), 3).Tint = 0xFF60A0FF;
                yield return 10;
                sam.Pose = -1;
                yield return 12;
            }
            h.Fell(p);
            f.Burst(Gfx.Smoke, 4, x, y, 5).Tint = 0xFF90B0E0;
            int turn = h.Count <= 3 ? h.Count - 1 : h.Count / 8 + 2;
            Whisper(f, x, y - 50, counts[Now, turn]);
            Synth.Sfx(Music.ticks);
            yield return 70;
            omar.Face(sam);
            switch (h.Count) {
            case 1:
                yield return Samira("Straight as a rule! It's perfect.", "¡Recto como una regla! Es perfecto.", "Droit comme une règle ! Il est parfait.");
                yield return Omar("There's a knot in it.", "Tiene un nudo.", "Il y a un noeud dedans.");
                yield return Samira("Where?", "¿Dónde?", "Où ça ?");
                yield return Omar("There. Near the end.", "Ahí. Cerca de la punta.", "Là. Près du bout.");
                yield return Samira("...So there is. I'd better have one without. To be safe.", "...Es verdad. Más vale llevar otro sin nudo. Por si acaso.", "...C'est vrai. Il m'en faudrait un sans noeud. Par sécurité.");
                yield return Tell("Cut one more.", "Corta uno más.", "Coupez-en encore un.");
                break;
            case 2:
                yield return Tik("Two! Is two also one?", "¡Dos! ¿Dos también es uno?", "Deux ! Deux, c'est aussi un ?");
                yield return Samira("It's one and a spare, dear.", "Es uno y otro de repuesto, cielo.", "C'est un, et un de rechange, mon grand.");
                yield return Omar("Two will roll about on a cart. Three sits steady. Ask anybody.", "Dos van rodando por el carro. Tres se quedan quietos. Preguntad a cualquiera.", "Deux, ça roule dans la charrette. Trois, ça se cale. Demandez à n'importe qui.");
                yield return Tell("Cut one more.", "Corta uno más.", "Coupez-en encore un.");
                break;
            case 3: {
                yun.Face(sam);
                yield return Yunus("That's three.", "Ya van tres.", "Ça fait trois.");
                yield return Samira("It's a big lamp, Yunus.", "Es una lámpara grande, Yunus.", "C'est une grande lampe, Yunus.");
                yield return Omar("Only, I've paid the lads for the whole day...", "Es que a los chicos les he pagado el día entero...", "C'est que j'ai payé les gars pour la journée, moi...");
                IEnumerator<int> c = Crew(f, h, 7); while (c.MoveNext()) yield return c.Current;
                yield return Omar("Seven! And one makes eight. Eight's a cartful.", "¡Siete! Y uno, ocho. Ocho llenan un carro.", "Sept ! Et un, huit. Huit, c'est une charretée.");
                yield return Tell("Cut one more.", "Corta uno más.", "Coupez-en encore un.");
                break;
            }
            case 8: {
                yield return Samira("The trouble is, green wood spits. It wants a year to dry, and we've got till spring. So we'd take twice as much, and burn the driest.",
                                    "Lo malo es que la madera verde chisporrotea. Tarda un año en secar, y tenemos hasta la primavera. Si llevamos el doble, quemamos la más seca.",
                                    "L'ennui, c'est que le bois vert crépite. Il lui faut un an pour sécher, et on a jusqu'au printemps. Prenons-en le double, et brûlons le plus sec.");
                yield return Yunus("Would we?", "¿Sí?", "Ah bon ?");
                IEnumerator<int> c = Crew(f, h, 15); while (c.MoveNext()) yield return c.Current;
                yield return Tell("Cut one more.", "Corta uno más.", "Coupez-en encore un.");
                break;
            }
            case 16: {
                yield return Dialog.Ask("SAMIRA", PSamira, Tr("Two carts. That's...", "Dos carros. Eso es...", "Deux charrettes. C'est..."), Tr("Enough. That's enough.", "Bastante. Ya basta.", "Assez. Ça suffit."), Tr("One more cart, then.", "Venga, un carro más.", "Allez, encore une charrette."));
                if (Dialog.Picked == 0) yield return Omar("Enough! Right you are! Lads, she says it's eno... oh. They've started the next lot.", "¡Basta! ¡A la orden! Chicos, dice que ya bas... ah. Ya han empezado con los siguientes.", "Ça suffit ! Bien compris ! Les gars, elle dit que ça suf... ah. Ils ont commencé les suivants.");
                else yield return Omar("That's the spirit! Lads!", "¡Así se habla! ¡Chicos!", "Voilà qui est parlé ! Les gars !");
                IEnumerator<int> c = Crew(f, h, 23); while (c.MoveNext()) yield return c.Current;
                yield return Samira("We can't very well leave a cart one short.", "No vamos a dejar un carro a falta de uno.", "On ne va pas laisser une charrette à un arbre près.");
                yield return Tell("Cut one more.", "Corta uno más.", "Coupez-en encore un.");
                break;
            }
            case 24: {
                Whisper(f, root.X, root.Y - 150, Tr("...you said one...", "...dijisteis uno...", "...vous avez dit un..."));
                yield return 80;
                AllFace(f, sam);
                yield return Tik("It says that we said one. We did say one. Tik was there.", "Dice que dijimos uno. Y dijimos uno. Tik estaba delante.", "Il dit qu'on a dit un. On a dit un. Tik était là.");
                yield return Samira("I know, dear. I'll explain it to it.", "Ya lo sé, cielo. Ya se lo explicaré.", "Je sais, mon grand. Je lui expliquerai.");
                yield return Tik("Why not now?", "¿Por qué no ahora?", "Pourquoi pas maintenant ?");
                yield return Samira("After this cart.", "Después de este carro.", "Après cette charrette.");
                Party.Set(Flag.WoodStirs);
                IEnumerator<int> c = Crew(f, h, 31); while (c.MoveNext()) yield return c.Current;
                Synth.StopMusic();
                Synth.Sfx(Music.roar);
                f.Shake = 40;
                h.Stir();
                yield return 50;
                yield return Yunus("Samira! The ground's getting up!", "¡Samira! ¡El suelo se levanta!", "Samira ! La terre se lève !");
                f.StartFight(8, false);
                break;
            }
            case 32: {
                yun.WalkTo(sam.X + (sam.X > 17 * 32 ? -40 : 40), sam.Y + 6, 3);
                yield return Wait.Walk;
                yun.Face(sam); sam.Face(yun);
                yield return Yunus("Samira. That's plenty. That's a lot more than plenty.", "Samira. Es de sobra. Es muchísimo más que de sobra.", "Samira. Il y en a assez. Il y en a beaucoup plus qu'assez.");
                yield return Samira("I promised him spring. If it goes out the first night, I'll have to come back and do all this again. Would that be better?", "Le prometí la primavera. Si se apaga la primera noche, tendré que volver y hacer todo esto otra vez. ¿Sería mejor?",
                                    "Je lui ai promis le printemps. Si elle s'éteint la première nuit, il faudra que je revienne et que je recommence tout. Ce serait mieux ?");
                yun.Show(3);
                yield return 70;
                yield return Yunus("...No.", "...No.", "...Non.");
                yield return Samira("Then hold the other end.", "Pues sujeta el otro extremo.", "Alors tiens l'autre bout.");
                IEnumerator<int> c = Crew(f, h, 39); while (c.MoveNext()) yield return c.Current;
                yield return Omar("Thirty-nine! You can't send a man home with thirty-nine. It's not a round number.", "¡Treinta y nueve! No se manda a nadie a casa con treinta y nueve. No es un número redondo.", "Trente-neuf ! On ne renvoie pas un homme chez lui avec trente-neuf. Ce n'est pas un compte rond.");
                yield return Tell("There is one left.", "Queda uno.", "Il en reste un.");
                break;
            }
            case 40: {
                Synth.StopMusic();
                yield return 60;
                tik.Dir = Dir.Up;
                yield return Tik("Forty.", "Cuarenta.", "Quarante.");
                yield return Samira("You can stop counting now, Tik.", "Ya puedes dejar de contar, Tik.", "Tu peux arrêter de compter, Tik.");
                yield return Tik("Tik has stopped.", "Tik ya no cuenta.", "Tik ne compte plus.");
                foreach (Npc n in f.Map.Npcs) if (n.Id == "lad" || n.Id == "omar") n.WalkTo(n.X < 17 * 32 ? n.X - 150 : n.X + 150, n.Y, 2);
                yield return Omar("Forty! I'd like it noted that I was here for all forty! We'll go by the road. There's no room on the carts.", "¡Cuarenta! ¡Que conste que yo he estado aquí para los cuarenta! Nosotros vamos por el camino. En los carros no hay sitio.",
                                  "Quarante ! Je tiens à ce qu'on note que j'étais là pour les quarante ! Nous, on prend la route. Il n'y a plus de place sur les charrettes.");
                yield return Wait.Walk;
                f.Map.Npcs.RemoveAll(n => n.Id == "lad" || n.Id == "omar");
                h.CartsGo();
                Synth.Play(Music.stumps);
                f.LookUp = 20;
                sam.WalkTo(18 * 32 + 16, 8 * 32 + 26, 2.4f); tik.WalkTo(20 * 32, 8 * 32 + 30, 2.4f);
                yun.WalkTo(root.X - 24, root.Y + 50, 2);
                yield return Wait.Walk;
                yun.Dir = Dir.Up; sam.Face(root); tik.Face(root);
                yield return Yunus("I'm sorry. It's only for the spring.", "Lo siento. Es solo para la primavera.", "Je suis désolé. C'est juste pour le printemps.");
                yield return 60;
                yield return Root("YOU SAID ONE.", "DIJISTEIS UNO.", "VOUS AVEZ DIT UN.");
                yield return Samira("I meant it. When I said it, I did mean it.", "Lo decía en serio. Cuando lo dije, lo decía en serio.", "Je le pensais. Quand je l'ai dit, je le pensais vraiment.");
                yield return Root("YOU SAID ONE, AND IT WAS NOT ONE.", "DIJISTEIS UNO, Y NO ERA UNO.", "VOUS AVEZ DIT UN, ET CE N'ÉTAIT PAS UN.");
                yield return 90;
                yield return Root("SO THAT CAN BE DONE.", "ASÍ QUE ESO SE PUEDE HACER.", "ALORS, CELA PEUT SE FAIRE.");
                yield return 60;
                yield return Root("YOU WILL BE SORRY. ...GO HOME. THE WAY IS WHERE YOU LEFT IT.", "LO LAMENTARÉIS. ...IDOS A CASA. EL CAMINO ESTÁ DONDE LO DEJASTEIS.", "VOUS LE REGRETTEREZ. ...RENTREZ CHEZ VOUS. LE CHEMIN EST OÙ VOUS L'AVEZ LAISSÉ.");
                Party.Set(Flag.FortyCut);
                f.LookUp = 0;
                yield return Tell("The old tree doesn't say anything else.", "El viejo árbol no dice nada más.", "Le vieil arbre ne dit plus rien.");
                f.FillTrail();
                break;
            }
            }
            if (h.Count < 40 && f.Fight == null) f.FillTrail();
        }

        /// Omar's men, all round the clearing, until so many are down.
        static IEnumerator<int> Crew(Field f, Heart h, int to)
        {
            foreach (Npc n in f.Map.Npcs) if (n.Id == "lad") n.Pose = Actor.Attack;
            while (h.Count < to) {
                Prop p = h.Next();
                h.Fell(p);
                Synth.Sfx(h.Count % 2 == 0 ? Music.smash : Music.hit);
                f.Shake = 4;
                f.Burst(Gfx.Smoke, 4, p.X * 32 + 16, p.Y * 32 + 28, 5).Tint = 0xFF90B0E0;
                foreach (Npc n in f.Map.Npcs) if (n.Id == "lad") n.Pose = h.Count % 2 == 0 ? Actor.Attack : -1;
                yield return 16;
            }
            foreach (Npc n in f.Map.Npcs) if (n.Id == "lad") n.Pose = -1;
            yield return 24;
        }

        public static IEnumerator<int> Quiet(Field f)
        {
            yield return 30;
            Npc omar = Find(f, "omar");
            omar.Show(0);
            yield return Yunus("It was only roots. They were only trying to hold on.", "Eran solo raíces. Solo querían agarrarse.", "Ce n'étaient que des racines. Elles essayaient juste de s'accrocher.");
            yield return Omar("Well! After all THAT, I'd feel silly going home with one cart half empty.", "¡Bueno! Después de TODO eso, me sentiría tonto volviendo con un carro medio vacío.", "Eh bien ! Après tout ÇA, j'aurais l'air bête de rentrer avec une charrette à moitié vide.");
            f.PlayMusic();
            yield return Tell("Cut one more.", "Corta uno más.", "Coupez-en encore un.");
        }

        /// The first lie it ever told, and not a very good one.
        public static IEnumerator<int> FirstLie(Field f)
        {
            Party.Set(Flag.HeardLie);
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus);
            yield return Wait.Fade;
            Whisper(f, sam.X, sam.Y - 70, Tr("...back the way you came. it is open...", "...por donde vinisteis. está abierto...", "...par où vous êtes venus. c'est ouvert..."));
            yield return 100;
            sam.Dir = Dir.Up; yun.Dir = Dir.Up;
            yield return Yunus("It isn't, though. It's all brambles.", "Pues no lo está. Es todo zarzas.", "Mais non. C'est plein de ronces.");
            yield return Samira("It must have made a mistake.", "Se habrá equivocado.", "Il a dû se tromper.");
            yield return Tik("It said the way was there, and the way is not there. What is that called?", "Ha dicho que el camino estaba ahí, y no está. ¿Cómo se llama eso?", "Il a dit que le chemin était là, et il n'est pas là. Comment ça s'appelle ?");
            sam.Show(3); yun.Show(3);
            yield return 90;
            yield return Samira("...Come on. We'll find it ourselves.", "...Vamos. Ya lo encontraremos nosotros.", "...Venez. On le trouvera nous-mêmes.");
        }

        // ================================================================ that night
        public static IEnumerator<int> Night(Field f, Workshop w)
        {
            Actor sam = f.Player, yun = Walker(f, Actor.Yunus), tik = Walker(f, 2);
            Npc dal = Find(f, "dalila"), smoke = Find(f, "smoke");
            var omar = new Npc("omar", Actor.Omar, 4 * 32 + 16, 9 * 32 + 28, Dir.Right);
            f.Map.Npcs.Add(omar);
            sam.X = 9 * 32 + 16; sam.Y = 7 * 32 + 26; yun.X = 11 * 32; yun.Y = 8 * 32; tik.X = 7 * 32 + 16; tik.Y = 8 * 32 + 8;
            foreach (Actor a in f.Walkers) a.Dir = Dir.Up;
            omar.X = 6 * 32; omar.Y = 9 * 32 + 10; omar.Face(dal); dal.Face(sam);
            f.PlayMusic();
            yield return Wait.Fade;
            yield return Dalila("Well? How many?", "¿Y bien? ¿Cuántos?", "Alors ? Combien ?");
            yield return 60;
            yield return Samira("It has to dry, you see.", "Es que tiene que secarse.", "C'est qu'il faut qu'il sèche, tu vois.");
            yield return Dalila("I didn't ask you if it was wet.", "No te he preguntado si estaba mojada.", "Je ne t'ai pas demandé s'il était mouillé.");
            yield return Omar("Forty! In a day! There's no getting into the yard!", "¡Cuarenta! ¡En un día! ¡Ya no se puede entrar en el patio!", "Quarante ! En un jour ! On ne peut plus entrer dans la cour !");
            dal.Dir = Dir.Up;
            yield return 50;
            yield return Tell("Dalila takes the chalk, and looks at the wall for a while. Then she puts the chalk down again, and leaves it as it is: ONE.",
                              "Dalila coge la tiza y mira la pared un rato. Luego deja la tiza y no cambia nada: UNO.", "Dalila prend la craie, et regarde le mur un moment. Puis elle repose la craie, et le laisse comme il est : UN.");
            Synth.StopMusic();
            Game.Blink(() => {
                f.Map.Npcs.Remove(dal); f.Map.Npcs.Remove(omar);
                f.Map.Tint = 0xFFA87870;
                f.Map.Lights.Clear();
                w.Kiln(1.2f);
                sam.Hidden = true;
                f.Map.Npcs.Add(new Npc("abed", 0, 2 * 32 + 16, 8 * 32 + 28, Dir.Down) { Pic = Gfx.Abed });
                yun.X = 14 * 32; yun.Y = 6 * 32 + 16; tik.X = 12 * 32; tik.Y = 7 * 32 + 4;
                yun.Face(smoke); tik.Face(smoke);
                sam.X = 11 * 32; sam.Y = 6 * 32 + 16;       // (the camera follows her)
                Synth.Play(Music.naming);
            });
            yield return 10;
            yield return Wait.Fade;
            smoke.Big = true;
            smoke.WalkTo(15 * 32 + 16, 5 * 32 + 24, 0.6f);
            yield return Wait.Walk;
            yield return Tik("It is bigger.", "Está más grande.", "C'est plus gros.");
            yield return Yunus("It's been a long day for it, I think.", "Creo que ha tenido un día muy largo.", "Je crois que ça a eu une longue journée.");
            yield return 40;
            yun.Face(tik); tik.Face(yun);
            yield return Yunus("Tik. I took one too.", "Tik. Yo también he cogido uno.", "Tik. Moi aussi, j'en ai pris un.");
            yield return Tell("He opens his hand. There is a seed in it, as red as a coal, and no bigger than a tooth.", "Abre la mano. Dentro hay una semilla, roja como un ascua y no más grande que un diente.", "Il ouvre la main. Il y a une graine dedans, rouge comme un charbon, et pas plus grosse qu'une dent.");
            yield return Tik("Just the one?", "¿Solo uno?", "Un seul ?");
            yield return Yunus("Just the one. I'm going to go back, and put it in.", "Solo uno. Voy a volver, y la voy a plantar.", "Un seul. Je vais y retourner, et la planter.");
            yield return Tik("When?", "¿Cuándo?", "Quand ?");
            yield return Yunus("When there's time.", "Cuando haya tiempo.", "Quand on aura le temps.");
            yield return 80;
            Game.Blink(() => {
                sam.Hidden = false;
                f.Map.Npcs.RemoveAll(n => n.Id == "abed");
                foreach (Actor a in f.Walkers) { a.X = 9 * 32 + 16; a.Y = 7 * 32 + 28; a.Dir = Dir.Down; }
                f.FillTrail();
            });
            yield return 10;
            Party.Set(Flag.Chapter3Done);
            Party.RestAll();
            Party.Rest("workshop", -1);
            yield return Wait.Fade;
            IEnumerator<int> kept = Story.ChapterEnds(Tr("End of chapter three: JUST THE ONE", "Fin del capítulo tres: SOLO UNO", "Fin du chapitre trois : UN SEUL"),
                Tr("It goes on from here when the next chapter is ready.", "Seguirá desde aquí cuando esté listo el próximo capítulo.", "Elle reprendra ici quand le prochain chapitre sera prêt."));
            while (kept.MoveNext()) yield return kept.Current;
            Synth.Play(Music.title);
            Game.Go(new EndScene());
            yield return 600;
        }

        // ================================================================ what the workshop and the town say in chapter three
        public static IEnumerator<int> DalilaTalks()
        {
            yield return Party.Is(Flag.Chapter3Done) ? Dalila("Don't ask me to wipe it off. It's what you said.", "No me pidas que lo borre. Es lo que dijiste.", "Ne me demande pas de l'effacer. C'est ce que tu as dit.") :
                Dalila("Bring me the sawdust. It'll make a red like nobody's seen. Just the one jar.", "Traedme el serrín. Dará un rojo que nadie ha visto. Solo un tarro.", "Rapportez-moi la sciure. Ça fera un rouge que personne n'a jamais vu. Un seul pot.");
        }

        public static string TownWord(string who) => who switch {
            "zara" => Tr("Heartwood! My grandmother had a spoon of it. It was still warm when she died, and she was ninety.", "¡Madera de corazón! Mi abuela tenía una cuchara. Seguía tibia cuando murió, y tenía noventa años.",
                         "Du bois de coeur ! Ma grand-mère en avait une cuillère. Elle était encore tiède à sa mort, à quatre-vingt-dix ans."),
            "guard" => Tr("Carts, carts, carts. I've been told to count them. Nobody's told me why.", "Carros, carros y más carros. Me han mandado contarlos. No me han dicho para qué.", "Des charrettes, des charrettes. On m'a dit de les compter. On ne m'a pas dit pourquoi."),
            "kid" => Tr("Is it true there's a wood that can talk? What does it say? Does it know any jokes?", "¿Es verdad que hay un bosque que habla? ¿Qué dice? ¿Se sabe algún chiste?", "C'est vrai qu'il y a un bois qui parle ? Qu'est-ce qu'il dit ? Il connaît des blagues ?"),
            _ => null
        };
    }
}
