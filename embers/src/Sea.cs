// Sea.cs -- the oil (the end of the second act). Rafi, Tik and Samira go back to the Shade, who knows where the oil of the Great
// Lamp comes from: he fetched it. He travels in his small lamp, over the white of the far Salt, to Marsa, a harbour whose sea left.
// Since the Lamp went out, things come up its old stair every night, and only Number One holds the door, the oldest of the seven that
// Samira built. Tik stays there with him; the Shade steps out of his lamp and takes Tik's place. Under the Salt he puts out the lamps
// that the lampwrights left burning (bridges of dark hold where no light falls), and further down no light goes at all. At the bottom
// lies the Weeper, the last creature of that sea. It cannot bear light, and what it weeps, burns. Four lamps on hooks have kept it
// weeping for nine hundred years. Nobody fights it: they put the lamps out. Then home, and the ending.
//   What this settles about the past, and what it leaves to a prequel, is in docs/PREQUEL.md. Read that before changing a line.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Sea
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PShade = 7, POne = 8, PSamira = 22;
        public const int Captain = Actor.ShortRows, Fisher = Actor.ShortRows + 1, Keeper = Actor.ShortRows + 2;

        static int Rafi(string en, string es, string fr) => Dialog.Say("RAFI", PRafi, Tr(en, es, fr));
        static int Noor(string en, string es, string fr) => Dialog.Say("NOOR", PNoor, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int Elder(string en, string es, string fr) => Dialog.Say(Tr("ELDER", "ANCIANO", "ANCIEN"), PElder, Tr(en, es, fr));
        static int Samira(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Shade(string en, string es, string fr) => Dialog.Say(Tr("SHADE", "SOMBRA", "OMBRE"), PShade, Tr(en, es, fr));
        static int One(string en, string es, string fr) => Dialog.Say(Tr("NUMBER ONE", "NÚMERO UNO", "NUMÉRO UN"), POne, Tr(en, es, fr));
        static int Hafsa(string en, string es, string fr) => Dialog.Say("HAFSA", -1, Tr(en, es, fr));
        static int Tell(string en, string es, string fr) => Dialog.Tell(Tr(en, es, fr));

        static Actor Walker(Field f, int row)
        {
            foreach (Actor a in f.Walkers) if (a.Row == row) return a;
            return f.Player;
        }
        static Npc Find(Field f, string id)
        {
            foreach (Npc n in f.Map.Npcs) if (n.Id == id) return n;
            throw new InvalidOperationException("Nobody here is called " + id);
        }
        /// Somebody more, for a scene.
        static Npc Stand(Field f, string id, int row, int x, int y, int dir)
        {
            var n = new Npc(id, row, x * 32 + 16, y * 32 + 28, dir);
            f.Map.Npcs.Add(n);
            return n;
        }

        // ---- the Shade, in his room under the cistern
        public static IEnumerator<int> Asleep()
        {
            yield return Tell("The Shade is asleep, or something like it, curled round the small lamp. It isn't cold in here any more.",
                              "La Sombra duerme, o algo parecido, enroscada en torno a la lamparita. Aquí ya no hace frío.",
                              "L'Ombre dort, ou quelque chose d'approchant, enroulée autour de la petite lampe. Il ne fait plus froid, ici.");
        }

        public static IEnumerator<int> Awake(Field f, Npc shade)
        {
            Actor t = Walker(f, 2), g = Walker(f, Act2.SamiraRow);
            f.Player.WalkTo(shade.X, shade.Y + 50, 2); t.WalkTo(shade.X - 44, shade.Y + 40, 2); g.WalkTo(shade.X + 44, shade.Y + 44, 2);
            while (f.Player.Walking || t.Walking || g.Walking) yield return 2;
            foreach (Actor a in f.Walkers) a.Dir = Dir.Up;
            shade.Show(1);
            yield return 40;
            yield return Shade("Little wicks. You came back. Nobody comes back.", "Mechitas. Habéis vuelto. Nadie vuelve nunca.", "Petites mèches. Vous êtes revenus. Personne ne revient jamais.");
            yield return Rafi("Hello. Is the lamp all right?", "Hola. ¿Va bien la lamparita?", "Bonjour. La lampe va bien ?");
            yield return Shade("It's small. I look at it. When I've finished, I look at it again. It's the first thing I was ever given that I didn't have to fetch.",
                               "Es pequeña. La miro. Y cuando acabo, la vuelvo a mirar. Es lo primero que me dan sin que yo tuviera que ir a buscarlo.",
                               "Elle est petite. Je la regarde. Quand j'ai fini, je recommence. C'est la première chose qu'on m'ait donnée sans que j'aie à aller la chercher.");
            yield return Shade("...And you brought HER.", "...Y la habéis traído a ELLA.", "...Et vous l'avez amenée, ELLE.");
            yield return Samira("Hello, dear.", "Hola, cielo.", "Bonjour, mon grand.");
            yield return 40;
            yield return Shade("Nine hundred years. And she says HELLO, DEAR.", "Novecientos años. Y me dice HOLA, CIELO.", "Neuf cents ans. Et elle me dit BONJOUR, MON GRAND.");
            yield return Samira("I had a speech. I've had a long time to work on it. It was all about why.", "Tenía un discurso. He tenido mucho tiempo para prepararlo. Iba todo de los porqués.",
                                "J'avais un discours. J'ai eu tout le temps d'y travailler. Il n'y était question que du pourquoi.");
            yield return Samira("We sent you where we didn't dare to go. Then we locked the door, so nobody would ask. I said yes to both. I'm sorry. That's all that's left of the speech.",
                                "Te mandamos adonde no nos atrevíamos a ir. Luego cerramos la puerta, para que nadie preguntara. Yo dije que sí las dos veces. Lo siento. Es lo que queda del discurso.",
                                "Nous t'avons envoyé là où nous n'osions pas aller. Puis nous avons fermé la porte, pour qu'on ne pose pas de questions. J'ai dit oui les deux fois. Pardon. C'est tout ce qui reste du discours.");
            yield return 70;
            yield return Shade("...It's shorter than I imagined it.", "...Me lo imaginaba más largo.", "...Je l'imaginais plus long.");
            yield return Rafi("We need oil for the Great Lamp. She says you're the only one who knows where it is.", "Necesitamos aceite para la Gran Lámpara. Dice que solo tú sabes dónde está.",
                              "Il nous faut de l'huile pour la Grande Lampe. Elle dit que toi seul sais où elle est.");
            Synth.Sfx(Music.roar);
            f.Shake = 20;
            for (int i = 0; i < 6; i++) { f.Burst(Gfx.Smoke, 4, shade.X + Game.Roll(80) - 40, shade.Y - Game.Roll(50), 5).Scale = 1.8f; yield return 4; }
            yield return Shade("NO.", "NO.", "NON.");
            yield return 30;
            yield return Shade("She hasn't told you what it is.", "No os ha dicho lo que es.", "Elle ne vous a pas dit ce que c'est.");
            yield return Samira("I was going to. When they were sitting down.", "Iba a hacerlo. Cuando estuvieran sentados.", "J'allais le faire. Quand ils seraient assis.");
            yield return Tik("Tik can sit again.", "Tik se puede volver a sentar.", "Tik peut se rasseoir.");
            yield return Shade("Then I won't tell you either. I'll show you. You'll look at it. And afterwards you can say if you still want your Lamp.",
                               "Pues yo tampoco os lo diré. Os lo enseñaré. Lo miraréis. Y después me decís si aún queréis vuestra Lámpara.",
                               "Alors je ne vous le dirai pas non plus. Je vous le montrerai. Vous regarderez. Et après, vous me direz si vous voulez toujours votre Lampe.");
            yield return Rafi("And if we don't?", "¿Y si ya no la queremos?", "Et si on n'en veut plus ?");
            yield return Shade("Then you'll be the first who ever looked.", "Entonces seréis los primeros que han mirado.", "Alors vous serez les premiers à avoir regardé.");
            yield return Shade("East. Over the Salt, and on, where it's all white and people lose their way. Light gets lost out there. I don't. Bring the lamp. I'll ride in it.",
                               "Al este. Por la Sal, y más allá, donde todo es blanco y la gente se pierde. Allí la luz se pierde. Yo no. Traed la lamparita. Viajaré dentro.",
                               "À l'est. Par le Sel, et plus loin, là où tout est blanc et où les gens se perdent. La lumière s'y perd. Pas moi. Prenez la lampe. Je voyagerai dedans.");
            for (int i = 0; i < 10; i++) { f.Burst(Gfx.Smoke, 4, shade.X, shade.Y - 6, 4).Scale = 1.6f - i * 0.12f; if (i == 5) shade.Hidden = true; yield return 5; }
            f.Map.Npcs.Remove(shade);
            ((Deep)f.Map).LampGone();
            IEnumerator<int> got = Quest.GetTool(f, Flag.ShadeLamp);
            while (got.MoveNext()) yield return got.Current;
            yield return Tik("He is very light. Tik thought he would be heavier.", "Pesa muy poco. Tik creía que pesaría más.", "Il est très léger. Tik le croyait plus lourd.");
            yield return Shade("I left most of it here.", "Casi todo lo he dejado aquí.", "J'ai laissé presque tout ici.");
#if T_SHADELAMP
            Debug.Stop($"in his lamp, next {Quest.Hint()}");
#endif
        }

        // ---- over the white
        public static IEnumerator<int> ShoreSeen(Field f)
        {
            Party.Set(Flag.SeenWhite);
            Party.Set(Flag.SeenShore);
            f.White = 255;                      // no ground, no sky, until somebody sees a wall
            yield return Wait.Fade;
            yield return Tell("Past the last stone the Salt goes white, and then whiter, until there's no ground and no sky, and nothing to walk towards.",
                              "Pasada la última piedra, la Sal se vuelve blanca, y luego más blanca, hasta que no hay suelo ni cielo, ni nada hacia lo que andar.",
                              "Passé la dernière pierre, le Sel devient blanc, puis plus blanc encore, jusqu'à ce qu'il n'y ait plus ni sol, ni ciel, ni rien vers quoi marcher.");
            yield return Shade("Shut your eyes. Light's no use out here, there's too much of it. Follow the dark bit. That's me.", "Cerrad los ojos. Aquí la luz no sirve, hay demasiada. Seguid lo oscuro. Soy yo.",
                               "Fermez les yeux. Ici, la lumière ne sert à rien, il y en a trop. Suivez le point noir. C'est moi.");
            yield return Tik("Tik can't shut his eyes. Tik will look at his feet.", "Tik no puede cerrar los ojos. Tik se mirará los pies.", "Tik ne peut pas fermer les yeux. Tik regardera ses pieds.");
            for (; f.White > 0; f.White -= 3) yield return 0;
            f.White = 0;
            yield return 20;
            yield return Rafi("There's a wall! With people behind it! It isn't on any map.", "¡Hay una muralla! ¡Con gente detrás! No sale en ningún mapa.", "Il y a un mur ! Et des gens derrière ! Il n'est sur aucune carte.");
            yield return Samira("Marsa. It was a harbour, before the sea left. I'm afraid we stopped drawing it.", "Marsa. Era un puerto, antes de que se fuera el mar. Me temo que dejamos de dibujarlo.",
                                "Marsa. C'était un port, avant que la mer ne s'en aille. Nous avons cessé de le dessiner, j'en ai peur.");
        }

        public static IEnumerator<int> SiegeLifted(Field f)
        {
            Party.Set(Flag.SiegeLifted);
            yield return 20;
            Synth.Sfx(Music.unlock);
            f.Shake = 8;
            yield return 20;
            yield return Dialog.Say(Tr("A VOICE", "UNA VOZ", "UNE VOIX"), -1, Tr("Whoever you are, you're on the right side of the teeth! Get in, quick, before the rest of them smell you!",
                "¡Seáis quienes seáis, mejor delante de los dientes que entre ellos! ¡Dentro, deprisa, antes de que los demás os huelan!",
                "Qui que vous soyez, vous êtes du bon côté des dents ! Entrez, vite, avant que les autres ne vous sentent !"));
        }

        // ---- Marsa
        public static IEnumerator<int> MarsaSeen(Field f)
        {
            Party.Set(Flag.SeenMarsa);
            yield return Wait.Fade;
            Npc h = Find(f, "hafsa");
            h.Face(f.Player);
            f.Player.Face(h);
            h.Show(1);
            yield return 30;
            yield return Hafsa("Nobody's come over the white in my lifetime. Or my mother's. What are you selling?", "Nadie ha cruzado lo blanco en toda mi vida. Ni en la de mi madre. ¿Qué vendéis?",
                               "Personne n'a traversé le blanc de mon vivant. Ni de celui de ma mère. Qu'est-ce que vous vendez ?");
            yield return Rafi("Nothing. We're looking for oil. For the Great Lamp.", "Nada. Buscamos aceite. Para la Gran Lámpara.", "Rien. On cherche de l'huile. Pour la Grande Lampe.");
            yield return Hafsa("So that's what it was. There used to be a glow, there, on the edge of the world. One night it went out. And that night THEY came up.",
                               "Así que era eso. Antes se veía un resplandor, allí, en el borde del mundo. Una noche se apagó. Y esa misma noche subieron ELLOS.",
                               "C'était donc ça. Il y avait une lueur, là-bas, au bord du monde. Une nuit, elle s'est éteinte. Et cette nuit-là, ILS sont montés.");
            yield return Hafsa("Out of the old harbour, by the lampwrights' stair. Every night. We've nailed up everything that has a hinge.", "Del puerto viejo, por la escalera de los lampareros. Todas las noches. Hemos clavado todo lo que tiene bisagras.",
                               "Du vieux port, par l'escalier des lampistes. Toutes les nuits. On a cloué tout ce qui a des gonds.");
            yield return Hafsa("There's only one thing that holds that stair. He's at the harbour, south. Be polite. He's older than the wall.", "Solo hay uno que aguante esa escalera. Está en el puerto, al sur. Sed educados. Es más viejo que la muralla.",
                               "Il n'y en a qu'un pour tenir cet escalier. Il est au port, au sud. Soyez polis. Il est plus vieux que le mur.");
        }

        public static IEnumerator<int> TikDecides(Field f, Marsa town)
        {
            Party.Set(Flag.MetOne);
            Npc one = Find(f, "one");
            Actor tik = Walker(f, 2), samira = Walker(f, Act2.SamiraRow);
            Synth.StopMusic();
            tik.WalkTo(f.Player.X - 40, f.Player.Y + 2, 2);
            samira.WalkTo(f.Player.X + 40, f.Player.Y + 2, 2);
            while (tik.Walking || samira.Walking) yield return 2;
            foreach (Actor a in f.Walkers) a.Dir = Dir.Down;
            one.Dir = Dir.Up;
            yield return One("Nobody goes down. One holds the door.", "Nadie baja. Uno guarda la puerta.", "Personne ne descend. Un tient la porte.");
            tik.Show(0);
            yield return 40;
            yield return Tik("...One?", "...¿Uno?", "...Un ?");
            one.Face(tik);
            yield return 30;
            yield return One("Seven. You are late.", "Siete. Llegas tarde.", "Sept. Tu es en retard.");
            yield return Tik("Tik was asleep.", "Tik estaba dormido.", "Tik dormait.");
            yield return One("One was not.", "Uno, no.", "Un, non.");
            yield return Samira("Oh, One. Still?", "Ay, Uno. ¿Todavía?", "Oh, Un. Encore ?");
            yield return One("You said: hold it. Nobody said: stop. Yunus said: hold it until I'm back. One is holding it.", "Dijiste: aguanta. Nadie dijo: para. Yunus dijo: aguanta hasta que vuelva. Uno aguanta.",
                             "Vous avez dit : tiens bon. Personne n'a dit : arrête. Yunus a dit : tiens bon jusqu'à mon retour. Un tient bon.");
            yield return 40;
            yield return Tell("Samira opens her mouth, and shuts it again. Tik, who asks about everything, doesn't ask. In Rafi's hand, the small lamp has gone very low.", "Samira abre la boca, y la vuelve a cerrar. Tik, que lo pregunta todo, no pregunta. En la mano de Rafi, la lamparita ha bajado mucho.",
                              "Samira ouvre la bouche, et la referme. Tik, qui demande toujours tout, ne demande rien. Dans la main de Rafi, la petite lampe a beaucoup baissé.");
            Synth.Sfx(Music.roar);
            f.Shake = 26;
            one.Pose = Actor.Hurt;
            for (int i = 0; i < 5; i++) { f.Burst(Gfx.Smoke, 4, one.X + Game.Roll(50) - 25, one.Y + 20, 5); yield return 8; }
            Synth.Sfx(Music.smash);
            f.Shake = 16;
            yield return 30;
            one.Pose = -1;
            yield return One("They do not fear the dark now. When it began, One had two good arms.", "Ya no temen a la oscuridad. Cuando empezó, Uno tenía los dos brazos buenos.", "Ils ne craignent plus le noir. Quand ça a commencé, Un avait deux bons bras.");
            yield return Rafi("We have to go down there. To the bottom.", "Tenemos que bajar ahí. Hasta el fondo.", "Il faut qu'on descende. Tout au fond.");
            yield return One("If it opens for you, it opens for them. One can hold it shut. One can hold it open. Not both. Not with this arm.", "Si se abre para vosotros, se abre para ellos. Uno puede tenerla cerrada. Uno puede tenerla abierta. Las dos cosas, no. No con este brazo.",
                             "Si elle s'ouvre pour vous, elle s'ouvre pour eux. Un peut la tenir fermée. Un peut la tenir ouverte. Pas les deux. Pas avec ce bras.");
            yield return 50;
            yield return Tik("Tik will hold the left side.", "Tik aguantará el lado izquierdo.", "Tik tiendra le côté gauche.");
            yield return Rafi("Tik, we're only going down and back.", "Tik, solo es bajar y subir.", "Tik, on descend et on remonte, c'est tout.");
            tik.Face(f.Player);
            yield return Tik("Then somebody must be here when you come back. Tik was built to hold a ladder. It is the same thing. It is only wider.", "Entonces alguien tiene que estar aquí cuando volváis. A Tik lo hicieron para sujetar una escalera. Es lo mismo. Solo que más ancho.",
                             "Alors quelqu'un doit être là quand vous reviendrez. Tik a été fait pour tenir une échelle. C'est pareil. C'est juste plus large.");
            yield return Rafi("And after that?", "¿Y después?", "Et après ?");
            yield return Tik("After that it will still be night here. They count each other every morning. Tik can count. Tik can count to seven.", "Después, aquí seguirá siendo de noche. Se cuentan unos a otros cada mañana. Tik sabe contar. Tik sabe contar hasta siete.",
                             "Après, ici, il fera encore nuit. Ils se comptent tous les matins. Tik sait compter. Tik sait compter jusqu'à sept.");
            yield return 40;
            yield return Rafi("...But you're my boat.", "...Pero eres mi barco.", "...Mais tu es mon bateau.");
            tik.Show(2);
            yield return Tik("Tik was a very good boat.", "Tik ha sido un barco muy bueno.", "Tik a été un très bon bateau.");
            yield return Samira("I built you to hold a ladder, number seven. Nobody ever told you to be brave. You did that by yourself.", "Te hice para sujetar una escalera, número siete. Nadie te dijo que fueras valiente. Eso lo has hecho tú solo.",
                                "Je t'ai fait pour tenir une échelle, numéro sept. Personne ne t'a demandé d'être courageux. Ça, tu l'as fait tout seul.");
            // Tik goes to the left of the stair, One stands to the right
            Synth.Play(Music.rest);
            one.WalkTo(15 * 32 + 16, 19 * 32 + 28, 1.5f);
            yield return 50;
            Party.Set(Flag.TikStays);
            Npc t = Stand(f, "tik", 2, 0, 0, Dir.Down);
            t.X = tik.X; t.Y = tik.Y; t.HomeX = 11 * 32 + 16; t.HomeY = 19 * 32 + 28;
            Party.Leave(2);
            f.Regroup(f.Player.X, f.Player.Y);
            t.WalkTo(t.HomeX, t.HomeY, 1.5f);
            while (t.Walking || one.Walking) yield return 4;
            t.Dir = one.Dir = Dir.Down;
            f.FillTrail();
            yield return 30;
            yield return Tik("Tik is at his post. ...Bring soup.", "Tik está en su puesto. ...Traed sopa.", "Tik est à son poste. ...Rapportez de la soupe.");
            yield return 50;
            // and his place is taken
            Synth.StopMusic();
            yield return Shade("That leaves a place in the line.", "Queda un sitio en la fila.", "Ça laisse une place dans la file.");
            yield return Samira("You don't have to, dear. You've been down there often enough.", "No tienes por qué, cielo. Ya has bajado bastantes veces.", "Tu n'es pas obligé, mon grand. Tu y es allé bien assez souvent.");
            yield return Shade("Always alone. I stopped counting at three hundred. I'm not letting anybody go down there alone.", "Siempre solo. Dejé de contar a las trescientas. No voy a dejar que nadie baje ahí solo.",
                               "Toujours seul. J'ai cessé de compter à trois cents. Je ne laisserai personne y descendre seul.");
            float x = f.Player.X - 40, y = f.Player.Y + 2;
            for (int i = 0; i < 12; i++) { f.Burst(Gfx.Smoke, 4, x + Game.Roll(20) - 10, y - Game.Roll(30), 5).Scale = 0.6f + i * 0.1f; yield return 4; }
            Synth.Sfx(Music.light);
            Party.Set(Flag.ShadeJoined);
            JoinGear();
            Party.Join(4);
            Party.All[4].Hp = Party.All[4].MaxHp; Party.All[4].Mp = Party.All[4].MaxMp;
            f.Regroup(x, y);
            Actor shade = Walker(f, Actor.ShadeRow);
            shade.Face(f.Player); f.Player.Face(shade);
            yield return 50;
            yield return Rafi("Hello. Come in.", "Hola. Pasa.", "Bonjour. Entre.");
            yield return 30;
            yield return Shade("...Nobody's ever said that one to me.", "...Eso no me lo había dicho nadie.", "...Celle-là, on ne me l'avait jamais dite.");
            Synth.Play(Music.join);
            yield return Tell("The Shade joins you! He knows his way in the dark. Face a burning lamp down there and press A: he'll put it out.", "¡La Sombra se une a vosotros! Conoce la oscuridad. Allí abajo, poneos ante una lámpara encendida y pulsad A: él la apagará.",
                              "L'Ombre se joint à vous ! Le noir, elle connaît. En bas, face à une lampe allumée, appuyez sur A : elle l'éteindra.");
            f.FillTrail();
            f.PlayMusic();
#if T_TIKSTAYS
            string line = "";
            foreach (Hero h in Party.Members) line += h.Name + " ";
            Debug.Stop($"Tik stays: {line}level {Party.All[4].Level}");
#endif
        }

        /// The Shade comes with something in his hands, as good as what the others carry.
        public static void JoinGear()
        {
            Hero s = Party.All[4];
            s.Weapon = Math.Max(s.Weapon, Math.Max(Items.QamarTier - 1, Party.All[0].Weapon));
            s.Armor = Math.Max(s.Armor, Math.Max(Items.QamarTier - 1, Party.All[0].Armor));
        }

        public static IEnumerator<int> FirstSwim()
        {
            yield return 20;
            yield return Shade("I've never been a boat. Tik made it look dignified.", "Nunca he sido un barco. Tik lo hacía parecer digno.", "Je n'ai jamais été un bateau. Chez Tik, ça avait l'air digne.");
            yield return Samira("You're doing very well, dear.", "Lo haces muy bien, cielo.", "Tu t'en sors très bien, mon grand.");
            yield return Shade("Don't.", "No sigas.", "Arrête.");
        }

        public static IEnumerator<int> Shop(Field f)
        {
            yield return Dialog.Ask("DAOUD", -1, Tr("Ship's goods. The ships are late, so I've had time to polish everything.", "Género de barco. Los barcos llegan con retraso, así que he tenido tiempo de sacarle brillo a todo.",
                                                    "Articles de marine. Les navires ont du retard, alors j'ai eu le temps de tout astiquer."), Tr("Show me", "A ver", "Montrez-moi"), Tr("Goodbye", "Adiós", "Au revoir"));
            if (Dialog.Picked != 0) yield break;
            Game.Current = new ShopMenu(f, f.Map.Title, Items.BestTier);
            yield return 2;
            yield return Dialog.Say("DAOUD", -1, Tr("My family's kept this shop for thirty generations. You're our second customer.", "Mi familia lleva esta tienda desde hace treinta generaciones. Sois nuestros segundos clientes.",
                                                    "Ma famille tient cette boutique depuis trente générations. Vous êtes nos deuxièmes clients."));
        }

        public static IEnumerator<int> Town(Field f, Npc n)
        {
            bool stays = Party.Is(Flag.TikStays), up = Party.Is(Flag.Oil);
            switch (n.Id) {
            case "hafsa":
                yield return up ? Hafsa("Not one of them last night. I stood on the wall till dawn, or what we use for it, and I was BORED. It was wonderful.", "Anoche, ni uno. Estuve en la muralla hasta el alba, o lo que aquí usamos por alba, y me ABURRÍ. Fue maravilloso.",
                                        "Pas un seul, cette nuit. Je suis restée sur le mur jusqu'à l'aube, ou ce qui nous en tient lieu, et je me suis ENNUYÉE. C'était merveilleux.") :
                    stays ? Hafsa("Two of them! Did you see? One on each side! I've got people crying, and they're not even hurt.", "¡Dos! ¿Lo habéis visto? ¡Uno a cada lado! Tengo gente llorando, y ni siquiera están heridos.",
                                  "Deux ! Vous avez vu ? Un de chaque côté ! J'ai des gens qui pleurent, et ils ne sont même pas blessés.") :
                    Hafsa("The stair's south, at the old harbour. Follow the banging.", "La escalera está al sur, en el puerto viejo. Seguid los golpes.", "L'escalier est au sud, au vieux port. Suivez les coups.");
                break;
            case "one":
                if (!stays) { IEnumerator<int> t = TikDecides(f, (Marsa)f.Map); while (t.MoveNext()) yield return t.Current; break; }
                yield return up ? One("One will hold it until it is morning. Then One will stop.", "Uno aguantará hasta que sea de día. Entonces, Uno parará.", "Un tiendra jusqu'au matin. Ensuite, Un arrêtera.") :
                    One("Seven talks a great deal. One had forgotten. It is pleasant.", "Siete habla mucho. Uno lo había olvidado. Es agradable.", "Sept parle beaucoup. Un avait oublié. C'est agréable.");
                break;
            case "tik":
                yield return up ? Tik("Go and make a morning. Tik has told everyone about it. They have asked what colour it is.", "Id a hacer una mañana. Tik se lo ha contado a todos. Le han preguntado de qué color es.",
                                      "Allez faire un matin. Tik en a parlé à tout le monde. On lui a demandé de quelle couleur c'était.") :
                    Tik("The left side is very well held. Tik has given the door a name. It is Gerald.", "El lado izquierdo está muy bien sujeto. Tik le ha puesto nombre a la puerta. Se llama Gerardo.",
                        "Le côté gauche est très bien tenu. Tik a donné un nom à la porte. Elle s'appelle Gérard.");
                n.Show(2);
                break;
            case "fisher":
                yield return Dialog.Say(Tr("FISHERMAN", "PESCADOR", "PÊCHEUR"), -1, up ? Tr("Did you feel it? The line moved. Nine hundred years, and the line moved!", "¿Lo habéis notado? El sedal se ha movido. ¡Novecientos años, y el sedal se ha movido!",
                                                            "Vous avez senti ? La ligne a bougé. Neuf cents ans, et la ligne a bougé !") :
                    Tr("My family's fished off this jetty since before the sea left. No bites today. It's early yet.", "Mi familia pesca en este muelle desde antes de que se fuera el mar. Hoy no pican. Aún es temprano.",
                       "Ma famille pêche sur cette jetée depuis avant le départ de la mer. Ça ne mord pas. Il est encore tôt."));
                break;
            case "kid":
                yield return Dialog.Say(Tr("KID", "NIÑO", "ENFANT"), -1, stays ? Tr("The new one let me sit on his head! He says he used to be a BOAT. What's a boat?", "¡El nuevo me ha dejado sentarme en su cabeza! Dice que antes era un BARCO. ¿Qué es un barco?",
                                                            "Le nouveau m'a laissé m'asseoir sur sa tête ! Il dit qu'avant, il était un BATEAU. C'est quoi, un bateau ?") :
                    Tr("I'm not scared. I've got a pan.", "Yo no tengo miedo. Tengo una sartén.", "Moi, je n'ai pas peur. J'ai une poêle."));
                n.Show(1);
                break;
            case "well":
                yield return Dialog.Say(Tr("WELL-KEEPER", "POCERA", "GARDIENNE DU PUITS"), -1, up ? Tr("The well tastes of nothing this morning. NOTHING! My grandmother used to talk about water that tasted of nothing.", "Hoy el pozo no sabe a nada. ¡A NADA! Mi abuela hablaba de un agua que no sabía a nada.",
                                                            "Ce matin, le puits n'a goût de rien. De RIEN ! Ma grand-mère parlait d'une eau qui n'avait goût de rien.") :
                    Tr("Sweet water's over there. That one's salt. And down that one, if you listen, somebody's crying. We don't use that one.", "El agua dulce está allí. Ese es de agua salada. Y en aquel, si escuchas, alguien llora. Ese no lo usamos.",
                       "L'eau douce, c'est là-bas. Celui-ci est salé. Et dans celui-là, si on écoute, quelqu'un pleure. Celui-là, on ne s'en sert pas."));
                break;
            }
        }

        // ---- under the Salt
        public static IEnumerator<int> StairSeen()
        {
            Party.Set(Flag.SeenStair);
            yield return Wait.Fade;
            yield return Shade("They left the lamps on. Of course they did.", "Se dejaron las lámparas encendidas. Cómo no.", "Ils ont laissé les lampes allumées. Évidemment.");
            yield return Samira("One at every turning, so that we'd find our way back up.", "Una en cada recodo, para encontrar el camino de vuelta.", "Une à chaque tournant, pour retrouver le chemin du retour.");
            yield return Shade("The dark down here is old. It will carry you, where nothing shines on it. Your lamps burned holes in it. Nobody asked me.", "Aquí la oscuridad es vieja. Aguanta tu peso, donde nada la alumbra. Vuestras lámparas le hicieron agujeros. Nadie me preguntó.",
                               "Le noir, ici, est très vieux. Il vous porte, là où rien ne l'éclaire. Vos lampes y ont fait des trous. On ne m'a pas demandé mon avis.");
            yield return Rafi("So we put them out?", "¿Entonces las apagamos?", "Alors on les éteint ?");
            yield return Shade("I put them out. You look the other way. It's rude to stare at people when they're eating.", "Las apago yo. Vosotros mirad a otro lado. Es de mala educación mirar a la gente mientras come.",
                               "Moi, je les éteins. Vous, regardez ailleurs. C'est impoli de regarder les gens manger.");
        }

        /// The Shade drinks a lamp's light, and the dark comes together where it shone.
        public static IEnumerator<int> Snuff(Field f, Lamp l)
        {
            if (!Party.Is(Flag.ShadeJoined)) { yield return Tell("It has been burning for a very long time, and it doesn't look tired.", "Lleva muchísimo tiempo encendida, y no parece cansada.", "Elle brûle depuis très longtemps, et n'a pas l'air fatiguée."); yield break; }
            Actor s = Walker(f, Actor.ShadeRow);
            float lx = l.X * 32 + 16, ly = l.Y * 32 + 16;
            s.Pose = Actor.Cast;
            Synth.Sfx(Music.ice);
            for (int i = 0; i <= 8; i++) { f.Burst(Gfx.Ember, 2, lx + (s.X - lx) * i / 8, ly + (s.Y - 20 - ly) * i / 8, 4); yield return 3; }
            f.Map.Snuff(l);
            f.Burst(Gfx.Smoke, 4, lx, ly + 10, 6).Tint = 0xFF603848;
            if (l.BW > 0) {
                Synth.Sfx(Music.secret);
                for (int y = l.BY; y < l.BY + l.BH; y++) for (int x = l.BX; x < l.BX + l.BW; x++) f.Burst(Gfx.Smoke, 4, x * 32 + 16, y * 32 + 26, 4 + (x - l.BX + y - l.BY)).Tint = 0xFF603848;
            }
            yield return 24;
            s.Pose = -1;
        }

        public static IEnumerator<int> BlackSeen(Field f)
        {
            Party.Set(Flag.SeenBlack);
            yield return Wait.Fade;
            f.Player.Pose = Actor.Attack;
            Synth.Sfx(Music.fail);
            f.Burst(Gfx.Smoke, 4, f.Player.X, f.Player.Y + 6, 5);
            yield return 24;
            f.Player.Pose = -1;
            yield return Rafi("My spark won't catch. It just... stops.", "La chispa no prende. Es que... se para.", "Mon étincelle ne prend pas. Elle... s'arrête, c'est tout.");
            yield return Shade("Nothing you carry will burn here. This is where they turned round, and I went on.", "Aquí no arde nada de lo que traigáis. Aquí ellos se daban la vuelta, y yo seguía.",
                               "Rien de ce que vous portez ne brûlera ici. C'est ici qu'eux faisaient demi-tour, et que moi, je continuais.");
            yield return Shade("Hold on to my coat. It's soot. It'll come off on your hands. Sorry.", "Agarraos a mi capa. Es de hollín. Os va a manchar las manos. Perdón.", "Tenez mon manteau. C'est de la suie. Ça va vous noircir les mains. Désolé.");
            yield return Shade("And the water's deep. I'll carry you. I've been watching how Tik does it.", "Y el agua es honda. Os llevo yo. Me he fijado en cómo lo hace Tik.", "Et l'eau est profonde. Je vous porterai. J'ai regardé comment fait Tik.");
        }

        public static IEnumerator<int> SeabedSeen()
        {
            Party.Set(Flag.SeenSeabed);
            yield return Wait.Fade;
            yield return Rafi("There's light up there. You said no light can come here.", "Ahí hay luz. Dijiste que aquí no llega ninguna.", "Il y a de la lumière, là-bas. Tu disais qu'aucune n'arrivait jusqu'ici.");
            yield return Shade("It can't. They nailed it down.", "Y no llega. La clavaron.", "Aucune n'arrive. Celle-là, ils l'ont clouée.");
        }

        public static IEnumerator<int> WeeperSeen(Field f, Foe it)
        {
            Synth.StopMusic();
            f.Player.Dir = Dir.Up;
            f.LookUp = 110;
            yield return 50;
            yield return Tell("It's as big as the square at home. It lies in the last of the sea, which is black, and shines, and isn't water.", "Es tan grande como la plaza de casa. Yace en lo que queda del mar, que es negro, y brilla, y no es agua.",
                              "Elle est grande comme la place du village. Elle est couchée dans ce qui reste de la mer, qui est noir, et qui luit, et qui n'est pas de l'eau.");
            yield return Tell("Four lamps on iron hooks are set in its side. It's looking at the nearest one. It's weeping.", "Tiene clavadas en el costado cuatro lámparas con ganchos de hierro. Mira la más cercana. Y llora.",
                              "Quatre lampes à crochets de fer sont plantées dans son flanc. Elle regarde la plus proche. Elle pleure.");
            yield return 40;
            yield return Rafi("...That's the oil.", "...Eso es el aceite.", "...C'est ça, l'huile.");
            yield return Shade("That's the oil. When the sea left, this couldn't walk. It has never seen a sun, and it can't bear a light. So they brought it some.", "Eso es el aceite. Cuando se fue el mar, ella no podía andar. Nunca ha visto un sol, y no soporta la luz. Así que le trajeron un poco.",
                               "C'est ça, l'huile. Quand la mer est partie, elle, elle ne pouvait pas marcher. Elle n'a jamais vu le soleil, et ne supporte pas la lumière. Alors ils lui en ont apporté.");
            yield return Samira("Four lamps, for one night. That's what we said. One night.", "Cuatro lámparas, para una noche. Eso dijimos. Una noche.", "Quatre lampes, pour une nuit. C'est ce qu'on avait dit. Une nuit.");
            yield return 30;
            yield return Samira("You came up with the jars, dear, and I said thank you. I never asked why you were crying as well.", "Subías con las tinajas, cielo, y yo te daba las gracias. Nunca te pregunté por qué llorabas tú también.",
                                "Tu remontais les jarres, mon grand, et je te disais merci. Je n'ai jamais demandé pourquoi tu pleurais, toi aussi.");
            yield return Rafi("All those years. Every evening, when they lit the lamps in the square. It was THIS.", "Todos esos años. Cada tarde, cuando encendían las luces de la plaza. Era ESTO.",
                              "Toutes ces années. Chaque soir, quand on allumait les lumières sur la place. C'était ÇA.");
            yield return Shade("So. You've looked. Do you still want it?", "Bueno. Ya habéis mirado. ¿Aún lo queréis?", "Voilà. Vous avez regardé. Vous en voulez toujours ?");
            yield return Rafi("Not like that.", "Así, no.", "Pas comme ça.");
            yield return 30;
            yield return Rafi("Can you put those out?", "¿Puedes apagarlas?", "Tu peux les éteindre ?");
            yield return Shade("Not alone. They bite. And it doesn't know that you're not them.", "Yo solo, no. Muerden. Y ella no sabe que vosotros no sois ellos.", "Pas tout seul. Elles mordent. Et elle ne sait pas que vous n'êtes pas eux.");
            yield return Rafi("Then nobody touches it. Only the lamps!", "Entonces, a ella nadie la toca. ¡Solo las lámparas!", "Alors, elle, personne n'y touche. Seulement les lampes !");
            f.LookUp = 0;
            f.StartFight(9, false);
        }

        public static IEnumerator<int> Calmed(Field f)
        {
            Foe it = null;
            foreach (Foe x in f.Map.Foes) if (x.Kind == FoeKind.Weeper) it = x;
            Synth.StopMusic();
            Npc w = Stand(f, "weeper", Actor.WeeperRow, 0, 0, Dir.Down);
            w.X = it.X; w.Y = it.Y;
            f.Map.Foes.Clear();
            f.Map.Lights.Clear();
            Party.Set(Flag.BeastCalm);
            f.LookUp = 90;
            Actor shade = Walker(f, Actor.ShadeRow), samira = Walker(f, Act2.SamiraRow);
            foreach (Actor a in f.Walkers) a.Face(w);
            yield return 70;
            yield return Tell("The last lamp goes out, and it's dark, the way it's supposed to be. The Weeper stops. It hasn't stopped for nine hundred years. It sounds like a tide going out.",
                              "Se apaga la última lámpara, y todo queda a oscuras, como debe ser. La Que Llora se calla. No callaba desde hacía novecientos años. Suena como una marea que baja.",
                              "La dernière lampe s'éteint, et il fait noir, comme il se doit. La Pleureuse s'arrête. Elle ne s'était pas arrêtée depuis neuf cents ans. On dirait une marée qui descend.");
            shade.WalkTo(w.X, w.Y + 74, 1.5f);
            f.Player.WalkTo(w.X + 30, w.Y + 128, 1.5f);
            while (shade.Walking) yield return 4;
            shade.Dir = Dir.Up;
            yield return Shade("There. There, now. It's only evening.", "Ya está. Ya pasó. Solo es la tarde, que cae.", "Là. Là, c'est fini. Ce n'est que le soir.");
            yield return 50;
            samira.WalkTo(w.X - 36, w.Y + 78, 1.5f);
            while (samira.Walking) yield return 4;
            samira.Dir = f.Player.Dir = Dir.Up;
            yield return Samira("I'm sorry. I know it's late. I know you don't know what the words are.", "Lo siento. Ya sé que es tarde. Ya sé que no entiendes las palabras.", "Pardon. Je sais qu'il est tard. Je sais que tu ne connais pas les mots.");
            yield return 60;
            w.Pose = 0;
            yield return 40;
            yield return Tell("It looks at the ghost, and the boy, and the smoke. Then, in the quiet, all by itself, it weeps once more. One tear, as big as a lantern.", "Mira al fantasma, y al chico, y al humo. Y entonces, en el silencio, por su cuenta, llora una vez más. Una lágrima, grande como un farol.",
                              "Elle regarde le fantôme, et le garçon, et la fumée. Puis, dans le silence, d'elle-même, elle pleure encore une fois. Une larme, grosse comme une lanterne.");
            Synth.Sfx(Music.splash);
            for (int i = 0; i < 16; i++) { f.Burst(Gfx.Heal, 2, w.X + (f.Player.X - w.X) * i / 16, w.Y - 40 + (f.Player.Y - w.Y + 10) * i / 16, 3).Tint = 0xFFFFE0A0; yield return 3; }
            w.Pose = -1;
            yield return 20;
            yield return Rafi("I didn't take it. It just... I think it's for us.", "Yo no la he cogido. Es que... creo que es para nosotros.", "Je ne l'ai pas prise. Elle... Je crois que c'est pour nous.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.Oil);
            while (got.MoveNext()) yield return got.Current;
            Synth.StopMusic();
            yield return Shade("I've carried up four thousand jars. That's the first one that was GIVEN.", "He subido cuatro mil tinajas. Esta es la primera que nos DAN.", "J'ai remonté quatre mille jarres. C'est la première qu'on nous DONNE.");
            yield return Samira("It wouldn't cover the bottom of a jar.", "No llega ni para el fondo de una tinaja.", "Ça ne couvrirait pas le fond d'une jarre.");
            yield return Rafi("One's plenty, if you light it properly. You said so.", "Con una basta, si se enciende bien. Lo dijiste tú.", "Une seule suffit, si on l'allume bien. C'est vous qui l'avez dit.");
            yield return 40;
            yield return Samira("...I did, didn't I.", "...Pues sí, lo dije.", "...C'est vrai, je l'ai dit.");
            yield return Shade("Let it sleep. I'll look in on it. I know the way. Come on: there's a quicker road up, under the doors. Hold your breath.", "Dejadla dormir. Yo vendré a verla. Me sé el camino. Vamos: hay un atajo para subir, por debajo de las puertas. Aguantad la respiración.",
                               "Laissez-la dormir. Je passerai la voir. Je connais le chemin. Venez : pour remonter, il y a plus court, par-dessous les portes. Retenez votre souffle.");
            f.LookUp = 0;
            for (int i = 0; i < 10; i++) { f.Burst(Gfx.Smoke, 4, f.Player.X + Game.Roll(90) - 45, f.Player.Y - Game.Roll(40), 5).Scale = 2; yield return 4; }
            Game.Blink(() => f.Enter("marsa", 13, 18, Dir.Down));
            yield return 600;
        }

        public static IEnumerator<int> WeeperSleeps()
        {
            yield return Tell("It's asleep. One breath takes about as long as a cup of tea. You go on tiptoe.", "Está dormida. Tarda en respirar lo que se tarda en tomar un té. Andáis de puntillas.",
                              "Elle dort. Elle met à respirer le temps qu'on met à boire un thé. Vous marchez sur la pointe des pieds.");
        }

        /// Up again, with the oil.
        public static IEnumerator<int> UpAgain(Field f)
        {
            Party.Set(Flag.OneRests);
            yield return Wait.Fade;
            Npc tik = Find(f, "tik"), one = Find(f, "one");
            f.Player.Dir = Dir.Down;
            tik.Face(f.Player); one.Face(f.Player);
            tik.Show(0);
            yield return 30;
            yield return Tik("You are back! Tik counted. A hundred and eleven bangs. Then no bangs. Tik did not like the no bangs.", "¡Habéis vuelto! Tik ha contado. Ciento once golpes. Y luego, ninguno. A Tik no le gustó el ninguno.",
                             "Vous êtes revenus ! Tik a compté. Cent onze coups. Et puis, plus de coups. Tik n'a pas aimé le plus de coups.");
            yield return One("Is he with you?", "¿Viene él con vosotros?", "Il est avec vous ?");
            yield return 60;
            Actor samira = Walker(f, Act2.SamiraRow);
            samira.WalkTo(one.X - 30, one.Y + 4, 1.5f);
            while (samira.Walking) yield return 4;
            samira.Pose = Actor.Hurt;
            yield return Tell("Samira sits down on the top step, beside him.", "Samira se sienta a su lado, en el primer escalón.", "Samira s'assoit à côté de lui, sur la première marche.");
            yield return Samira("No, dear. ...I should have come and told you a very long time ago. You can stop now, One.", "No, cielo. ...Debí venir a decírtelo hace muchísimo tiempo. Ya puedes parar, Uno.",
                                "Non, mon grand. ...J'aurais dû venir te le dire il y a bien longtemps. Tu peux t'arrêter, maintenant, Un.");
            yield return 50;
            yield return One("Is it morning?", "¿Ya es de día?", "C'est le matin ?");
            yield return Samira("Not yet.", "Todavía no.", "Pas encore.");
            yield return One("One will stop when it is morning. One would like to see it.", "Uno parará cuando sea de día. A Uno le gustaría verlo.", "Un s'arrêtera quand ce sera le matin. Un aimerait le voir.");
            yield return Rafi("Come home with us, Tik.", "Ven a casa con nosotros, Tik.", "Rentre avec nous, Tik.");
            yield return Tik("When it is morning. Tik said he would hold it. Go and make a morning.", "Cuando sea de día. Tik dijo que aguantaría. Id a hacer una mañana.", "Quand ce sera le matin. Tik a dit qu'il tiendrait. Allez faire un matin.");
            samira.Pose = -1;
            yield return Samira("Home, then. Noor's waiting, and so is that wick.", "A casa, pues. Noor espera, y la mecha también.", "À la maison, alors. Noor attend, et la mèche aussi.");
            f.FillTrail();
#if T_CALM
            Debug.Stop($"up again, the oil {Party.Is(Flag.Oil)}, next {Quest.Hint()}");
#endif
        }

        // ---- home
        public static IEnumerator<int> Home(Field f, Town town)
        {
            Party.Set(Flag.OilHome);
            Npc noor = Find(f, "noor"), elder = Find(f, "elder");
            Actor shade = Walker(f, Actor.ShadeRow), samira = Walker(f, Act2.SamiraRow);
            noor.Face(f.Player);
            noor.Show(0);
            f.Player.WalkTo(town.LampX * 32 + 48, 10 * 32 + 12, 2);
            samira.WalkTo(town.LampX * 32 + 90, 10 * 32 + 20, 2);
            shade.WalkTo(town.LampX * 32 + 48, 13 * 32 + 6, 2);
            while (f.Player.Walking || samira.Walking || shade.Walking) yield return 2;
            f.Player.Dir = samira.Dir = shade.Dir = Dir.Up;
            yield return Noor("You're back! You're all... Where's Tik?", "¡Habéis vuelto! Estáis todos... ¿Y Tik?", "Vous voilà ! Vous êtes tous... Où est Tik ?");
            yield return Rafi("Holding a door.", "Sujetando una puerta.", "Il tient une porte.");
            yield return Noor("Of course he is.", "Cómo no.", "Évidemment.");
            elder.Show(0);
            elder.Face(shade);
            yield return Elder("Is that... My father told me never to let that into...", "¿Eso es...? Mi padre me dijo que nunca dejara entrar a...", "Est-ce que c'est... Mon père m'a dit de ne jamais laisser entrer...");
            yield return 40;
            yield return Elder("...No. Good evening, sir. You're very welcome here.", "...No. Buenas noches, señor. Sea usted muy bienvenido.", "...Non. Bonsoir, monsieur. Soyez le bienvenu.");
            yield return Rafi("This is the oil. It's one tear. It gave it to us.", "Este es el aceite. Es una lágrima. Nos la dio.", "Voilà l'huile. C'est une larme. Elle nous l'a donnée.");
            yield return 40;
            yield return Noor("Gave. ...Then what was in the jars?", "Os la dio. ...¿Y entonces, qué había en las tinajas?", "Donnée. ...Alors, qu'est-ce qu'il y avait dans les jarres ?");
            yield return Samira("I'll tell you. I'll tell everybody. I'm going to have it cut in the wall, there, in big letters, so nobody ever has to be told not to mention it.", "Te lo contaré. Se lo contaré a todos. Lo mandaré grabar en ese muro, con letras grandes, para que nunca más haya que prohibirle a nadie que lo mencione.",
                                "Je vais te le dire. Je vais le dire à tout le monde. Je le ferai graver dans ce mur, là, en grandes lettres, pour que plus personne n'ait à promettre de ne pas en parler.");
            yield return Rafi("How long will one last?", "¿Cuánto durará una?", "Combien de temps ça dure, une seule ?");
            yield return Samira("If it has to be a sun? A week. If it only has to be a lamp... I never worked that out. Nobody ever asked me for just a lamp.", "¿Si tiene que ser un sol? Una semana. Si solo tiene que ser una lámpara... Nunca lo calculé. Nadie me pidió jamás una simple lámpara.",
                                "Si elle doit être un soleil ? Une semaine. Si elle doit seulement être une lampe... Je ne l'ai jamais calculé. Personne ne m'a jamais demandé une simple lampe.");
            yield return Noor("I'm asking.", "Pues te la pido yo.", "Moi, je vous le demande.");
            yield return 50;
            noor.WalkTo(shade.X + 34, shade.Y - 10, 2);
            while (noor.Walking) yield return 2;
            noor.Face(shade); shade.Face(noor);
            yield return Noor("Why are you standing all the way back here?", "¿Por qué te quedas aquí tan atrás?", "Pourquoi restes-tu si loin ?");
            yield return Shade("I'll watch from here. There's nowhere for me in that much light.", "Lo veré desde aquí. En tanta luz no hay sitio para mí.", "Je regarderai d'ici. Dans tant de lumière, il n'y a pas de place pour moi.");
            yield return Noor("There is, though. I've looked after lamps all my life. Do you know where it's always darkest? Right underneath.", "Sí que lo hay. Llevo toda la vida cuidando lámparas. ¿Sabes dónde está siempre más oscuro? Justo debajo.",
                              "Mais si. Je m'occupe de lampes depuis toujours. Tu sais où il fait toujours le plus noir ? Juste en dessous.");
            yield return Noor("Nobody's ever managed to light that bit. It's yours, if you want it. And I think you should be the one who pours.", "Nadie ha conseguido nunca alumbrar ese trocito. Es tuyo, si lo quieres. Y creo que deberías echar el aceite tú.",
                              "Personne n'a jamais réussi à éclairer ce coin-là. Il est à toi, si tu le veux. Et je crois que c'est à toi de verser.");
            yield return 60;
            f.LookUp = 160;
            shade.WalkTo(town.LampX * 32 + 48, 7 * 32 + 10, 1.2f);
            while (shade.Walking) yield return 2;
            shade.Dir = Dir.Up;
            yield return 30;
            yield return Shade("...I never saw what it was for.", "...Nunca vi para qué era.", "...Je n'ai jamais vu à quoi ça servait.");
            shade.Pose = Actor.Cast;
            Synth.Sfx(Music.splash);
            float lx = town.FlameX, ly = town.FlameY;
            for (int i = 0; i < 20; i++) { f.Burst(Gfx.Heal, 2, shade.X + (lx - shade.X) * i / 20, shade.Y - 40 + (ly - shade.Y + 40) * i / 20, 3).Tint = 0xFFFFE0A0; yield return 3; }
            yield return 50;
            Synth.Sfx(Music.light);
            for (int i = 0; i < 24; i++) {
                f.Burst(Gfx.Fire, 4, lx + Game.Roll(i + 4) - i / 2, ly - 4 - Game.Roll(i + 1), 5).Scale = 0.8f + i * 0.07f;
                if (i % 6 == 0) { Synth.Sfx(Music.fire); f.Shake = 4; }
                yield return 5;
            }
            Party.Set(Flag.LampLit);
            for (int i = 0; i < 16; i++) { f.Burst(Gfx.Fire, 4, lx + Game.Roll(20) - 10, ly - 4 - Game.Roll(20), 5).Scale = 2.4f; yield return 6; }
            Game.Blink(() => { Synth.Play(Music.finale); f.OneSong = true; f.Enter("town", 21, 10, Dir.Up); }, Game.Slow);
            yield return 600;
        }

        /// From one scene of the ending to the next: a slow fade to a picture of the opening's, which says what happened in the
        /// meantime, and from there to the next scene (what `then` does, in the dark).
        static IEnumerator<int> Between(Field f, int picture, string text, Action then)
        {
            Game.Blink(() => f.Curtain = new Interlude(picture, text), Game.Slow);
            yield return Wait.Fade;
            while (!f.Curtain.Over) yield return 0;
            Game.Blink(() => { f.Curtain = null; then(); }, Game.Slow);
            yield return Wait.Fade;
        }

        /// The ending: the square, Marsa, the spring, Qamar, and the square once more, with a page between them that takes the
        /// story from one to the next. Then the cast and the credits.
        public static IEnumerator<int> Finale(Field f)
        {
            if (!Synth.IsPlaying(Music.finale)) Synth.Play(Music.finale);
            f.OneSong = true;                   // through all of it
            f.LookUp = 160;                     // the Lamp first, and then who stands under it
            yield return Wait.Fade;
            Actor shade = Walker(f, Actor.ShadeRow), samira = Walker(f, Act2.SamiraRow);
            shade.X = 21 * 32 + 16; shade.Y = 6 * 32 + 28; shade.Dir = Dir.Down;
            samira.X = 23 * 32; samira.Y = 9 * 32 + 20; samira.Dir = Dir.Up;
            f.Player.Dir = Dir.Up;
            Npc noor = Stand(f, "noor", 1, 19, 9, Dir.Up);
            Npc elder = Find(f, "elder");
            yield return 60;
            yield return Tell("The Great Lamp was burning again. Not like a sun. Like a lamp. And all over Qasira, one after another, small lights came on, each in its own window, each a little different.",
                              "La Gran Lámpara volvía a arder. No como un sol. Como una lámpara. Y por toda Qasira, una tras otra, se fueron encendiendo luces pequeñas, cada una en su ventana, cada una un poco distinta.",
                              "La Grande Lampe brûlait à nouveau. Pas comme un soleil. Comme une lampe. Et partout en Qasira, l'une après l'autre, de petites lumières s'allumaient, chacune à sa fenêtre, chacune un peu différente.");
            f.LookUp = 0;
            yield return 50;
            yield return Shade("It's dark here. And it's warm. It's BOTH.", "Aquí está oscuro. Y hace calor. Las DOS cosas.", "Il fait noir, ici. Et il fait chaud. Les DEUX.");
            yield return Noor("Best seat in the house.", "El mejor sitio de la casa.", "La meilleure place de la maison.");
            elder.Face(f.Player);
            yield return Elder("Look at the sky! It's getting DARK over there. On its own! That's an evening! My father never saw one. He'd have hated it.", "¡Mirad el cielo! Por allí se está haciendo de NOCHE. ¡Solo! ¡Eso es un atardecer! Mi padre no vio ninguno. Lo habría detestado.",
                               "Regardez le ciel ! Il commence à faire NUIT, là-bas. Tout seul ! C'est un soir, ça ! Mon père n'en a jamais vu. Il aurait détesté.");
            yield return Rafi("Can they see it in Marsa?", "¿Se verá desde Marsa?", "On la voit, de Marsa ?");
            yield return 40;

            // Marsa: the light on the edge of the world
            IEnumerator<int> page = Between(f, 2, Tr("The light travelled over the dunes and the reeds, and over the whole white width of the Salt. At the far edge of it, in a town that had fallen off every map, two brothers still had their shoulders to a door.",
                                                     "La luz viajó por encima de las dunas y los juncos, y de toda la blanca anchura de la Sal. En la otra orilla, en un pueblo que se había caído de todos los mapas, dos hermanos seguían con el hombro contra una puerta.",
                                                     "La lumière passa les dunes et les roseaux, et toute la blanche étendue du Sel. À l'autre bout, dans une ville tombée de toutes les cartes, deux frères avaient encore l'épaule contre une porte."),
                () => { f.Enter("marsa", 13, 17, Dir.Down); foreach (Actor a in f.Walkers) a.Hidden = true; f.Map.Tint = 0xFFD8B8C0; });
            while (page.MoveNext()) yield return page.Current;
            Npc tik = Find(f, "tik"), one = Find(f, "one"), hafsa = Find(f, "hafsa");
            hafsa.X = 13 * 32 + 16; hafsa.Y = 16 * 32 + 28; hafsa.Dir = Dir.Down;
            tik.Dir = one.Dir = Dir.Down;
            yield return 60;
            yield return Tik("It has stopped banging.", "Ya no dan golpes.", "Ça ne cogne plus.");
            for (int i = 1; i <= 30; i++) { f.Map.Tint = Color.RGB(192 + i * 2, 184 + i * 2, 216 + i); yield return 4; }
            one.Dir = tik.Dir = hafsa.Dir = Dir.Left;
            one.Show(0);
            yield return One("Seven. What is that?", "Siete. ¿Qué es eso?", "Sept. Qu'est-ce que c'est ?");
            yield return Tik("That is morning. Tik was in a cistern for the last one.", "Eso es la mañana. Tik se perdió la última. Estaba en una cisterna.", "C'est le matin. Tik a raté le dernier. Il était dans une citerne.");
            yield return Hafsa("It's quiet. It's... Take the boards down! Take them ALL down!", "Está todo en calma. Está... ¡Quitad los tablones! ¡Quitadlos TODOS!", "C'est calme. C'est... Enlevez les planches ! Enlevez-les TOUTES !");
            yield return 30;
            yield return One("Then One will stop.", "Entonces, Uno para.", "Alors, Un s'arrête.");
            yield return 20;
            one.Pose = Actor.Hurt;
            Synth.Sfx(Music.poof);
            yield return 70;
            tik.Pose = Actor.Down;
            yield return Tik("Tik will sit too. This is as sitting as Tik gets.", "Tik también se sienta. Más sentado que esto, Tik no puede.", "Tik s'assoit aussi. Tik ne peut pas être plus assis que ça.");
            yield return 70;

            // the spring
            Party.Set(Flag.Spring);
            page = Between(f, 3, Tr("Nobody asked it to be a sun again. Every evening Noor trimmed the wick, and the Shade poured, a few drops at a time. In between there were nights, and people slept through them. The winter went by like that.",
                                    "Nadie volvió a pedirle que fuera un sol. Cada tarde Noor recortaba la mecha, y la Sombra echaba el aceite, unas gotas cada vez. En medio había noches, y la gente las dormía enteras. Así pasó el invierno.",
                                    "Personne ne lui demanda plus d'être un soleil. Chaque soir, Noor taillait la mèche et l'Ombre versait, quelques gouttes à la fois. Entre les deux il y avait des nuits, et les gens les dormaient. L'hiver passa comme ça."),
                () => { f.Enter("marsa", 13, 13, Dir.Down); foreach (Actor a in f.Walkers) a.Hidden = true; f.Rain = true; });
            while (page.MoveNext()) yield return page.Current;
            yield return Tell("And in the spring it rained on the Salt. It rained for nine days.", "Y en primavera llovió sobre la Sal. Llovió nueve días.", "Et au printemps, il plut sur le Sel. Il plut neuf jours.");
            yield return Tell("On the tenth, the jetties of Marsa had something to stand in, and a ship called the PATIENCE sailed with the tide.", "Al décimo, los muelles de Marsa tenían dónde meter los pies, y un barco llamado LA PACIENCIA zarpó con la marea.",
                              "Le dixième, les jetées de Marsa avaient de quoi se mouiller les pieds, et un navire appelé LA PATIENCE partit avec la marée.");
            yield return Tell("Far out, something very large came up, and breathed, and went down again. It wasn't weeping. It was just looking.", "Mar adentro, algo muy grande subió, respiró y volvió a bajar. No lloraba. Solo miraba.",
                              "Au large, quelque chose de très grand remonta, respira, et redescendit. Elle ne pleurait pas. Elle regardait, c'est tout.");
            // Qamar: somebody said she would be back
            page = Between(f, 0, Tr("That same spring, somebody took the road west. She stopped at every fire on the way, though she had no need to be warm, and asked how far it was to Qamar, though she knew. She had put it off for nine hundred years.",
                                    "Aquella misma primavera, alguien tomó el camino del oeste. Se paró en cada hoguera, aunque no necesitaba calor, y preguntó cuánto faltaba para Qamar, aunque lo sabía. Llevaba novecientos años dejándolo para luego.",
                                    "Ce même printemps, quelqu'un prit la route de l'ouest. Elle s'arrêta à chaque feu, sans avoir besoin de chaleur, et demanda si Qamar était loin, tout en le sachant. Elle remettait cela depuis neuf cents ans."),
                () => {
                    f.Rain = false;
                    f.Enter("qamar", 31, 18, Dir.Down);
                    foreach (Actor a in f.Walkers) a.Hidden = a.Row != Act2.SamiraRow;
                    Actor s = Walker(f, Act2.SamiraRow);
                    s.X = 38 * 32; s.Y = 18 * 32 + 20;
                    s.WalkTo(31 * 32 + 20, 18 * 32 + 20, 1.2f);     // she comes in from the road
                });
            while (page.MoveNext()) yield return page.Current;
            samira = Walker(f, Act2.SamiraRow);
            Npc zaynab = Find(f, "zaynab");
            zaynab.Face(samira);
            while (samira.Walking) yield return 2;
            yield return 40;
            yield return Dialog.Say("ZAYNAB", -1, Tr("You're late.", "Llegas tarde.", "Vous êtes en retard."));
            yield return Samira("I said I'd be back in the spring. I didn't say which.", "Dije que volvería en primavera. No dije en cuál.", "J'avais dit que je reviendrais au printemps. Je n'avais pas dit lequel.");
            samira.WalkTo(31 * 32 + 20, 19 * 32 + 26, 1);
            while (samira.Walking) yield return 2;
            samira.Dir = Dir.Down;
            samira.Pose = Actor.Hurt;
            yield return 60;
            yield return Samira("There. I'm sitting down.", "Ya está. Me he sentado.", "Voilà. Je suis assise.");
            yield return 80;

            // and home
            page = Between(f, 4, Tr("And word went down every road: come to Nurabad, there's going to be a feast. In Marsa the last of the boards were down, and nobody needed a door held any more. So two travellers set out for home.",
                                    "Y corrió la voz por todos los caminos: venid a Nurabad, que habrá banquete. En Marsa ya no quedaban tablones, y a nadie le hacía falta que le sujetaran una puerta. Así que dos viajeros se pusieron en camino a casa.",
                                    "Et la nouvelle courut sur toutes les routes : venez à Nurabad, il y aura un banquet. À Marsa, on avait enlevé la dernière planche, et plus personne n'avait de porte à tenir. Alors deux voyageurs rentrèrent chez eux."),
                () => {
                    f.Enter("town", 21, 10, Dir.Down);
                    foreach (Actor a in f.Walkers) a.Hidden = a.Row != 0;
                    noor = Stand(f, "noor", 1, 20, 10, Dir.Down);
                    shade = Stand(f, "shade", Actor.ShadeRow, 21, 6, Dir.Down);
                    tik = Stand(f, "tik", 2, 18, 17, Dir.Up); one = Stand(f, "one", Actor.OneRow, 19, 18, Dir.Up);
                });
            while (page.MoveNext()) yield return page.Current;
            elder = Find(f, "elder");
            f.Player.Show(0);
            // round the fountain
            tik.WalkTo(18 * 32 + 16, 12 * 32 + 4, 1.8f); one.WalkTo(19 * 32 + 16, 13 * 32 + 4, 1.8f);
            while (tik.Walking || one.Walking) yield return 2;
            tik.WalkTo(20 * 32 + 8, 11 * 32 + 28, 1.8f); one.WalkTo(21 * 32 + 24, 11 * 32 + 28, 1.8f);
            while (tik.Walking || one.Walking) yield return 2;
            tik.Dir = one.Dir = Dir.Up;
            yield return Tik("Tik is home. Tik has brought his brother.", "Tik ha vuelto a casa. Tik ha traído a su hermano.", "Tik est rentré. Tik a amené son frère.");
            yield return One("One is told that there is soup.", "A Uno le han dicho que hay sopa.", "On a dit à Un qu'il y avait de la soupe.");
            elder.WalkTo(23 * 32 + 16, 10 * 32 + 10, 2);
            while (elder.Walking) yield return 2;
            elder.Dir = Dir.Left;
            yield return Elder("What are you all doing out here? There's a feast! There's dancing! And yes, there is soup.", "¿Qué hacéis todos aquí fuera? ¡Hay un banquete! ¡Hay baile! Y sí, hay sopa.",
                               "Que faites-vous tous dehors ? Il y a un banquet ! On danse ! Et oui, il y a de la soupe.");
            yield return Rafi("Shade? Are you coming?", "¿Sombra? ¿Vienes?", "Ombre ? Tu viens ?");
            yield return 40;
            shade.Show(2);
            yield return Shade("Save me the seat by the wall. ...I'll be right there.", "Guardadme el sitio junto a la pared. ...Voy enseguida.", "Gardez-moi la place près du mur. ...J'arrive.");
            f.Player.Pose = noor.Pose = tik.Pose = one.Pose = shade.Pose = Actor.Cheer;
            foreach (Actor n in new Actor[] { noor, tik, one, shade }) n.Dir = Dir.Down;
            yield return 120;
            yield return Tell("There was a feast, and there was dancing, and there was soup. And when it got dark, it got dark, and nobody minded at all.",
                              "Hubo banquete, y hubo baile, y hubo sopa. Y cuando se hizo de noche, se hizo de noche, y a nadie le importó lo más mínimo.",
                              "Il y eut un banquet, et on dansa, et il y eut de la soupe. Et quand la nuit tomba, elle tomba, et cela ne dérangea personne.");
            yield return 60;
            Party.Set(Flag.Ended);
            Game.Go(new CastScene(), Game.Slow);
            yield return 600;
        }
    }

    // ==================================================================== the far side of the Salt
    public class Shore : Drawn
    {
        public Shore() : base(23) { }

        protected override void Build()
        {
            Song = Music.canyon;
            Tint = 0xFFFFF4EC;
            Glare = 40; GlareEast = 0;          // less and less, towards the harbour
            Haze = 190; HazeEast = 0; HazeClear = 170;
            Size(26, 30, '^');
            Flats(0, 14, 9, 7);
            Flats(6, 9, 9, 16);
            Flats(13, 6, 9, 9);
            Flats(14, 18, 8, 8);
            Flats(19, 9, 7, 6);
            Put(T.SKULLR, 9, 21, 2, 2, 1, 1); Put(T.CARTW, 16, 20, 2, 2, 1, 1); Put(T.ROCK2, 15, 7, 2, 2, 1, 1); Put(T.COLUMN, 9, 10, 1, 2, 1, 1);
            Flat(T.BONES, 7, 18, 2, 1); Flat(T.BONES, 19, 23, 2, 1); Flat(T.CRACK, 11, 14, 1, 1); Flat(T.CRACK, 18, 9, 1, 1);
            Put(T.ROCK, 12, 23); Put(T.ROCK, 20, 7); Put(T.BARREL, 23, 9); Put(T.CRATE, 22, 9); Put(T.CRATE, 23, 14); Put(T.SACK, 22, 14);
            SaveLamp(3, 14, true);
            AddProp(PropKind.Post, 5, 15, 0).Text = Tr("A mooring post, up to its neck in salt. Somebody has tied a rope to it, and at the other end of the rope there's no ship.", "Un amarre, hundido en la sal hasta el cuello. Alguien le ha atado un cabo, y en la otra punta del cabo no hay barco.",
                                                       "Une bitte d'amarrage, dans le sel jusqu'au cou. Quelqu'un y a noué une corde, et à l'autre bout de la corde, il n'y a pas de bateau.");
            AddProp(PropKind.Post, 21, 9, 0).Text = Tr("MARSA. Ships to the left. Everybody else: we are armed.", "MARSA. Barcos, por la izquierda. Los demás: vamos armados.", "MARSA. Navires : à gauche. Les autres : nous sommes armés.");
            AddFoe(FoeKind.Glare, 8, 12, 0); AddFoe(FoeKind.SaltCrab, 17, 22, 0);
            AddFoe(FoeKind.SaltCrab, 11, 17, 1); AddFoe(FoeKind.Glare, 13, 18, 1); AddFoe(FoeKind.SaltCrab, 11, 19, 1);
            AddFoe(FoeKind.Glare, 15, 11, 2); AddFoe(FoeKind.Glare, 17, 10, 2);
            if (!Party.Is(Flag.SiegeLifted)) { AddFoe(FoeKind.BrineHound, 22, 11, 5); AddFoe(FoeKind.BrineHound, 23, 12, 5); AddFoe(FoeKind.BrineHound, 22, 13, 5); }
            Chest(0, 18, 25, Loot.Date, 1);
            Chest(1, 7, 24, (int)Item.Honey, 3);
            AddWarp(0, 14, 1, 3, "salt", 53, 15, Dir.Left);
            AddWarp(25, 11, 1, 3, "marsa", 2, 12, Dir.Right);
            Warp gate = Warps[Warps.Count - 1];
            gate.Locked = true;
            gate.Needs = Flag.SiegeLifted;
            gate.LockedText = Tr("The gate is shut, and nailed, and there's a cupboard behind it. \"Not while THEY'RE out there!\"", "La puerta está cerrada, y clavada, y detrás hay un armario. \"¡No mientras ELLOS sigan ahí fuera!\"",
                                 "La porte est fermée, clouée, et il y a une armoire derrière. « Pas tant qu'ILS sont dehors ! »");
        }

        void Flats(int x, int y, int w, int h) { Rect(':', x, Math.Max(0, y - 2), w, h + 2); }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenShore) ? null : Sea.ShoreSeen(Field.Now);
        public override IEnumerator<int> PackDone(int pack) => pack == 5 ? Sea.SiegeLifted(Field.Now) : null;
    }

    // ==================================================================== Marsa
    public class Marsa : Drawn
    {
        public Marsa() : base(24) { }

        protected override void Build()
        {
            bool spring = Party.Is(Flag.Spring), calm = Party.Is(Flag.BeastCalm), day = Party.Is(Flag.LampLit);
            Song = Music.marsa;
            Wild = false;
            Tint = day ? 0xFFF4F8FF : 0xFFC8A8A0;
            Size(26, 30, '#');
            Rect('.', 2, 3, 22, 13);
            Rect(',', 0, 11, 24, 3);            // from the gate, through the square
            Rect(',', 9, 8, 8, 8);
            Rect(',', 6, 8, 13, 2);
            // the harbour, and its jetties
            Rect(spring ? '~' : ':', 2, 16, 22, 12);
            Rect(',', 10, 16, 7, 4);
            Rect('-', 5, 16, 1, 7); Rect('-', 20, 16, 1, 8);
            // the lampwrights' stair, in its own walls
            Rect('#', 10, 20, 7, 7);
            Rect('_', 13, 20, 1, 2); Rect('_', 12, 22, 3, 3);
            Put(T.STAIRS_D, 13, 24, 1, 1, 0, 0);
            House(3, 4, 7, true, 3, T.SIGN_INN);
            House(16, 4, 7, false, 3, T.SIGN_SHOP);
            Lantern(11, 10, true); Lantern(15, 10, true); Lantern(9, 15, true); Lantern(17, 15, true); Lantern(23, 10, true);
            Put(T.WELL, 12, 6, 2, 2, 1, 1);
            AddProp(PropKind.Stone, 14, 8, 0);
            if (!day) {
                // the barricades
                Put(T.CARTW, 3, 9, 2, 2, 1, 1); Put(T.CRATE, 2, 14); Put(T.BARREL, 3, 14); Put(T.CRATEF, 2, 10); Put(T.SACK, 4, 14);
                Put(T.BARREL, 10, 18); Put(T.CRATE, 10, 17); Put(T.CRATE, 10, 19); Put(T.SACK, 16, 17); Put(T.CRATEF, 16, 18); Put(T.BARREL, 16, 19);
                for (int i = 0; i < 2; i++) { Put(T.FENCE, 6 + i * 11, 16, 3, 1, 0, 1); }
            }
            Put(T.POT, 22, 9); Put(T.CRATE, 21, 24); Put(T.BARREL, 4, 23);
            if (spring) for (int i = 0; i < 4; i++) Flat(T.FLOWER, 3 + i * 6, 9 + i % 2 * 5, 1, 1);
            AddNpc("hafsa", Sea.Captain, 4, 12, Dir.Left);
            AddNpc("fisher", Sea.Fisher, 5, 21, Dir.Left);
            AddNpc("well", Sea.Keeper, 11, 8, Dir.Right);
            AddNpc("kid", 8, 19, 12, Dir.Left).Wanders = true;
            if (Party.Is(Flag.TikStays)) {
                AddNpc("tik", 2, 11, 19, Dir.Down);
                AddNpc("one", Actor.OneRow, 15, 19, Dir.Down);
            } else AddNpc("one", Actor.OneRow, 13, 20, Dir.Up);
            Chest(0, 22, 27, (int)Item.Leaf, 4);
            Chest(1, 3, 27, Loot.Fig, 1);
            AddWarp(6, 7, 1, 1, "inn4", 7, 8, Dir.Up);
            AddWarp(19, 7, 1, 1, "shop4", 7, 8, Dir.Up);
            AddWarp(13, 24, 1, 1, "stair", 21, 5, Dir.Down);
            Warp stair = Warps[Warps.Count - 1];
            stair.Locked = true;
            stair.Needs = Flag.TikStays;
            AddWarp(0, 11, 1, 3, "shore", 23, 12, Dir.Left);
        }

        public override IEnumerator<int> Arrive() => !Party.Is(Flag.SeenMarsa) ? Sea.MarsaSeen(Field.Now) : Party.Is(Flag.Oil) && !Party.Is(Flag.OneRests) ? Sea.UpAgain(Field.Now) : null;
        // before One, on the way to the stair; not behind its walls, on the harbour's floor
        public override IEnumerator<int> Step(Field f) => !Party.Is(Flag.TikStays) && f.Player.Y > 18 * 32 + 20 && f.Player.Y < 21 * 32 && Math.Abs(f.Player.X - 13 * 32 - 16) < 50 ? Sea.TikDecides(f, this) : null;
        public override IEnumerator<int> Talk(Npc n) => Sea.Town(Field.Now, n);
    }

    // ==================================================================== under the Salt
    /// The first floor: the lampwrights' own stair, with their lamps still burning.
    public class DrownedStair : Drawn
    {
        public DrownedStair() : base(25) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Song = Music.deep;
            Tint = 0xFFE0C0A8;
            Dungeon = 4;
            GateWhen = "o";
            Goods = new[] { Loot.Gear + 6, 1, (int)Item.Honey, 3, -1, 900, (int)Item.Ash, 2, Loot.Key, 1 };
            Loners = new[] { FoeKind.BrineJelly, FoeKind.Lampfish, FoeKind.BrineJelly };
            Packs = new[] { FoeKind.Drowned, FoeKind.Lampfish, FoeKind.Lampfish, FoeKind.Drowned, FoeKind.Drowned, FoeKind.BrineJelly, FoeKind.BrineJelly, FoeKind.Drowned, FoeKind.AnchorGolem, FoeKind.Lampfish, FoeKind.Drowned };
            Letters('_', new[] {
                "############################################",
                "############################################",
                "#############################t#########t####",
                "###################t####t###_u____   ____###",
                "##################___<____##__D_*_   ____###",
                "##################______*_##______   ____###",
                "##################_S______##______   __C_###",
                "##################________##______   _f__###",
                "##################________##______   ____###",
                "#####################__#########__##########",
                "#####################__#########__##########",
                "#########t###t#######__#######t#__t#########",
                "########C______    _D__*_    _______########",
                "########_______    ______    _____f_########",
                "########___f___    ______    _______########",
                "########_______    ______    __3____########",
                "########_______              _______########",
                "########_1_1___              ____3__########",
                "########_____1_              _______########",
                "########_______              _______########",
                "########_______              _______########",
                "##########__####################L###########",
                "##########__####################_###########",
                "#######t##__##t#################_###########",
                "#####C____________###########t##_###t#######",
                "#####_____________#########C___________#####",
                "#####_______2_____#########_______I____#####",
                "#####____2____==__#########__o_____4___#####",
                "#####______2__==__#########__________4_#####",
                "#####_________==__#########____________#####",
                "#####_D_________C_#########__B______4__#####",
                "#####_____________#########____________#####",
                "################################G###########",
                "##############################t#_##t########",
                "#############################______>_#######",
                "#############################________#######",
                "############################################",
                "############################################",
            });
        }
        protected override void Painted() { Darks(); }
        protected override void ShadowAt(int n, int x, int y, int id)
        {
            if (n == 0) AddShadow(x, y, id, 34, 5, 3, 2);
            else if (n == 1) AddShadow(x, y, id, 15, 13, 4, 2);
            else AddShadow(x, y, id, 25, 13, 4, 2);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Forty jars, two hands to a jar. Count the jars going up. Count the hands.\"\n-OMAR", "\"Cuarenta tinajas, dos manos por tinaja. Contad las tinajas al subir. Contad las manos.\"\n-OMAR",
               "« Quarante jarres, deux mains par jarre. Comptez les jarres en remontant. Comptez les mains. »\n-OMAR"),
            Tr("\"KEEP TO THE LAMPS. Where the lamps stop, you stop.\"", "\"NO OS ALEJÉIS DE LAS LÁMPARAS. Donde acaban las lámparas, paráis.\"", "« RESTEZ PRÈS DES LAMPES. Où s'arrêtent les lampes, vous vous arrêtez. »"),
            Tr("Scratched very small: \"The dark holds, where no light falls on it. I stood on it. Nobody believes me.\"\n-Y.", "Rayado, en letra muy pequeña: \"La oscuridad aguanta, donde no le da la luz. Me puse de pie encima. Nadie me cree.\"\n-Y.",
               "Gravé tout petit : « Le noir porte, là où aucune lumière ne tombe. Je me suis tenu dessus. Personne ne me croit. »\n-Y.") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "marsa", 13, 22, Dir.Up);
            else AddWarp(x, y, 1, 1, "black", 8, 5, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenStair) ? null : Sea.StairSeen();
    }

    /// The second floor: black water, islands, and no light at all. The Shade carries the party.
    public class BlackWater : Drawn
    {
        public BlackWater() : base(26) { }

        protected override void Build()
        {
            Song = Music.deep;
            Tint = 0xFF987060;
            NoLight = true;
            Dungeon = 4;
            Goods = new[] { (int)Item.Leaf, 4, Loot.Gear + 8, 1, Loot.Date, 1, Loot.Gear + 7, 1, Loot.Key, 1 };
            Loners = new[] { FoeKind.BlackEel, FoeKind.BlackEel, FoeKind.BrineJelly, FoeKind.BlackEel };
            Packs = new[] { FoeKind.BlackEel, FoeKind.Lampfish, FoeKind.BlackEel, FoeKind.AnchorGolem, FoeKind.BrineJelly, FoeKind.Drowned, FoeKind.BlackEel, FoeKind.Drowned, FoeKind.AnchorGolem, FoeKind.BlackEel, FoeKind.BlackEel };
            Letters('_', new[] {
                "##############################################",
                "##############################################",
                "##############################################",
                "##############################################",
                "#####___<____#################__________######",
                "#####______*_####_C___*_######_____1__C_######",
                "#####________====_______======__________######",
                "#####________====___f___==####___1______######",
                "#####________====_______==####______1___######",
                "#####________=============####__________######",
                "######====================####__________######",
                "######====================####==========######",
                "######==================================######",
                "######==================================######",
                "######_____======_________==============######",
                "######C____======_______*_==============######",
                "######_____======___2_____========______######",
                "######__f__======_________========______######",
                "######_____======_____2___========___f__######",
                "######_____======_C_______========______######",
                "######===========_________========______######",
                "######======================########_#########",
                "######======########========########L#########",
                "######======########========########_#########",
                "######======########========########_#########",
                "######_________=============########_#########",
                "######_C_______======_______###______4___#####",
                "######___3_____======_*_____###_______4__#####",
                "######_____3___======___f___###__________#####",
                "######__3______======_______###________4_#####",
                "###############################__________#####",
                "###############################__>______S#####",
                "##############################################",
                "##############################################",
                "##############################################",
                "##############################################",
            });
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Here the lamps won't burn. We tried nine. Go back.\"\n-OMAR", "\"Aquí no arden las lámparas. Probamos nueve. Volved.\"\n-OMAR", "« Ici, les lampes ne brûlent pas. Nous en avons essayé neuf. Faites demi-tour. »\n-OMAR"),
            Tr("\"It isn't angry.\"\n-Y.", "\"No está enfadada.\"\n-Y.", "« Elle n'est pas en colère. »\n-Y."),
            Tr("\"It looked at the lamp, and it wept, and what it wept burned. They were so pleased. I wish I hadn't told them.\"", "\"Miró la lámpara, y lloró, y lo que lloró ardía. Qué contentos se pusieron. Ojalá no se lo hubiera contado.\"",
               "« Elle a regardé la lampe, et elle a pleuré, et ce qu'elle pleurait brûlait. Ils étaient si contents. Si seulement je ne leur avais rien dit. »"),
            Tr("\"Somebody should come back and put them out.\"\n-Y.", "\"Alguien debería volver a apagarlas.\"\n-Y.", "« Quelqu'un devrait revenir les éteindre. »\n-Y.") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "stair", 34, 35, Dir.Left);
            else AddWarp(x, y, 1, 1, "seabed", 17, 23, Dir.Up);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenBlack) ? null : Sea.BlackSeen(Field.Now);
    }

    /// The bottom of the sea.
    public class Seabed : Drawn
    {
        public Seabed() : base(27) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Song = Music.deep;
            Tint = 0xFF886058;
            NoLight = true;
            Dungeon = 4;
            Goods = new[] { (int)Item.Honey, 3, (int)Item.Leaf, 4 };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "###################################",
                "###################################",
                "#####=========================#####",
                "#####=========================#####",
                "#####=========================#####",
                "#####=========================#####",
                "#####=========================#####",
                "#####=========================#####",
                "#####=========================#####",
                "######==___________________==######",
                "#######_____________________#######",
                "########___________________########",
                "########u_________________u########",
                "########___________________########",
                "###############_____###############",
                "###############_____###############",
                "###############_____###############",
                "##########_______________##########",
                "##########_______________##########",
                "##########_________S_____##########",
                "##########_C___________C_##########",
                "##########_______________##########",
                "##########_______<_______##########",
                "###################################",
                "###################################",
            });
            if (Party.Is(Flag.BeastCalm)) { AddNpc("weeper", Actor.WeeperRow, 17, 9, Dir.Down); return; }
            AddFoe(FoeKind.Weeper, 17, 9, 9);
            for (int i = 0; i < 4; i++) {
                int x = 12 + i * 3 + i / 2, y = 9 + (i == 1 || i == 2 ? 1 : 0);
                AddFoe(FoeKind.Goad, x, y, 9);
                Lights.Add(new Light(x * 32 + 16, y * 32 - 4, 2.2f, 0xFF285078));
            }
        }
        // what lies here is not water, and nobody swims in it
        protected override void Painted() { Array.Fill(Water, false); }
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "black", 34, 30, Dir.Up); }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenSeabed) ? null : Sea.SeabedSeen();
        public override IEnumerator<int> BossSpeaks(Foe boss) => Sea.WeeperSeen(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Sea.Calmed(Field.Now) : base.PackDone(pack);
        public override IEnumerator<int> Talk(Npc n) => Sea.WeeperSleeps();
    }
}
