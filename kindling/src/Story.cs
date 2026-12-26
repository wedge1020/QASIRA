// Story.cs -- what people say and what happens: every scene is an iterator that the field runs, a step each time its wait
// is over. First the chapter in the order it is played, then the townspeople, then the small things (chests, beds, falls).
//   Chapter one, "Number Seven": Yunus opens the shutters; eyes for number seven, out of white sand; a flame that somebody is
// fond of; the cellar, and Number Zero; the first word of Tik; and a man from the King. docs/STORY.md has the whole of it.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Story
    {
        const int PSamira = 40, PYunus = 41, PDalila = 42, POmar = 43, POne = 44, PTik = 2;

        // who says it, in each language
        static int Samira(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Yunus(string en, string es, string fr) => Dialog.Say("YUNUS", PYunus, Tr(en, es, fr));
        static int Dalila(string en, string es, string fr) => Dialog.Say("DALILA", PDalila, Tr(en, es, fr));
        static int Omar(string en, string es, string fr) => Dialog.Say("OMAR", POmar, Tr(en, es, fr));
        static int One(string en, string es, string fr) => Dialog.Say(Tr("NUMBER ONE", "NÚMERO UNO", "NUMÉRO UN"), POne, Tr(en, es, fr));
        static int Seven(string en, string es, string fr) => Dialog.Say(Tr("NUMBER SEVEN", "NÚMERO SIETE", "NUMÉRO SEPT"), PTik, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int Zero(string en, string es, string fr) => Dialog.Say(Tr("NUMBER ZERO", "NÚMERO CERO", "NUMÉRO ZÉRO"), -1, Tr(en, es, fr));
        static int Herald(string en, string es, string fr) => Dialog.Say(Tr("THE KING'S MAN", "EL HOMBRE DEL REY", "L'HOMME DU ROI"), -1, Tr(en, es, fr));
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

        /// What time it is: the story moves the sun. 0 before breakfast, 1 noon, 2 evening, 3 night.
        public static int Hour => Party.Is(Flag.Chapter2Done) ? (Party.Is(Flag.Chapter3Done) || !Party.Is(Flag.CartReady) ? 0 : Party.Is(Flag.FortyCut) ? 3 : 1) : Party.Is(Flag.Summoned) ? (!Party.Is(Flag.SeenRoad) ? 1 : !Party.Is(Flag.DinnerDone) ? 2 : !Party.Is(Flag.NightBack) ? 1 : !Party.Is(Flag.Reported) ? 0 : 2) :
            Party.Is(Flag.ChapterDone) ? 0 : Party.Is(Flag.TikWoke) ? 3 : Party.Is(Flag.EyesDone) ? 2 : Party.Is(Flag.SandTaken) ? 1 : 0;

        /// Where a new game begins: Samira in her bed, asleep.
        public static Field Begin() => new Field("workshop", 3, 8, Dir.Right);

        // ================================================================ the workshop, before the birds
        public static IEnumerator<int> Opening(Field f, Workshop w)
        {
            Synth.StopMusic();
            Actor sam = f.Player;
            Npc yun = Find(f, "yunus");
            sam.Hidden = true;                  // the bed has a picture of its own with her in it
            yield return Wait.Fade;
            yield return 60;
            yield return Tell("Nurabad, before the sun is up. The lampwrights' workshop.", "Nurabad, antes de que salga el sol. El taller de los lampareros.",
                              "Nurabad, avant le lever du soleil. L'atelier des lampistes.");
            yun.WalkTo(8 * 32 + 16, 3 * 32 + 28, 2);
            yield return Wait.Walk;
            yun.Dir = Dir.Up;
            yield return 20;
            Synth.Sfx(Music.door);
            w.Shutter(0);
            yield return 30;
            yun.WalkTo(10 * 32 + 16, 3 * 32 + 28, 2);
            yield return Wait.Walk;
            yun.Dir = Dir.Up;
            Synth.Sfx(Music.door);
            w.Shutter(1);
            f.PlayMusic();
            yield return 40;
            yun.Face(sam);
            yield return Yunus("Good morning! I've opened the shutters!", "¡Buenos días! ¡He abierto los postigos!", "Bonjour ! J'ai ouvert les volets !");
            yield return Samira("...five more minutes.", "...cinco minutitos más.", "...encore cinq minutes.");
            yield return Yunus("You said that an hour ago.", "Eso dijiste hace una hora.", "Tu as dit ça il y a une heure.");
            yield return Samira("Yunus. The birds aren't up.", "Yunus. No se han levantado ni los pájaros.", "Yunus. Même les oiseaux dorment encore.");
            yield return Yunus("I know! I beat them!", "¡Ya lo sé! ¡Les he ganado!", "Je sais ! Je les ai battus !");
            yield return 30;
            f.Map.Npcs.Remove(Find(f, "abed"));
            sam.Hidden = false;
            sam.Dir = Dir.Right;
            sam.Show(3);
            yield return 50;
            yield return Yunus("It's today, isn't it? You said today. Number seven!", "Es hoy, ¿verdad? Dijiste que hoy. ¡El número siete!", "C'est aujourd'hui, hein ? Tu avais dit aujourd'hui. Le numéro sept !");
            yield return Samira("Number seven. Yes. He's all done but the eyes, the flame, and the part where he works.", "El número siete. Sí. Ya solo le faltan los ojos, la llama y la parte de que funcione.",
                                "Le numéro sept. Oui. Il ne lui manque que les yeux, la flamme, et le moment où il marche.");
            yield return Dialog.Ask("YUNUS", PYunus, Tr("Can I carry something? I'll carry anything. I'll carry the bench.", "¿Puedo llevar algo? Llevo lo que sea. Llevo hasta el banco.", "Je peux porter quelque chose ? N'importe quoi. Je peux porter l'établi."),
                                    Tr("Come along, then.", "Venga, ven conmigo.", "Allez, viens."), Tr("Leave the bench.", "El banco, déjalo.", "Laisse l'établi."));
            if (Dialog.Picked == 1) yield return Yunus("But I can come?", "¿Pero puedo ir?", "Mais je peux venir ?");
            f.Map.Npcs.Remove(yun);
            Party.Join(1);
            f.Regroup(yun.X, yun.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Tell("Yunus, apprentice, first in every morning, has joined you!", "¡Yunus, aprendiz, el primero en llegar cada mañana, se une a ti!", "Yunus, apprenti, toujours arrivé le premier, se joint à vous !");
            Party.Set(Flag.Woke);
            f.PlayMusic();
            // and in comes the bread
            Synth.Sfx(Music.door);
            var dal = new Npc("dalila", Actor.Dalila, 9 * 32 + 16, 10 * 32 + 28, Dir.Up);
            f.Map.Npcs.Add(dal);
            dal.WalkTo(10 * 32 + 8, 4 * 32 + 26, 2.4f);
            yield return Wait.Walk;
            dal.WalkTo(12 * 32 + 16, 4 * 32 + 28, 2.4f);     // round to her side of the bench
            yield return Wait.Walk;
            AllFace(f, dal);
            dal.Dir = Dir.Down;
            yield return Dalila("Morning. There's bread.", "Buenas. Hay pan.", "'Jour. Il y a du pain.");
            yield return Samira("Is there?", "¿Ah, sí?", "Ah oui ?");
            yield return Dalila("It's mine.", "Es mío.", "C'est le mien.");
            dal.HomeX = dal.X; dal.HomeY = dal.Y;
        }

        /// Dalila at her end of the workshop.
        public static IEnumerator<int> DalilaTalks(Field f, Npc n)
        {
            if (Party.Is(Flag.ChapterDone)) { IEnumerator<int> two = Story2.DalilaTalks(); while (two.MoveNext()) yield return two.Current; yield break; }
            if (Party.Is(Flag.FlameTaken)) {
                yield return Dalila("Something went past me on the stairs. Going down. I'd call it a draught, but draughts don't stop at the top step and think about it.",
                                    "Algo me ha pasado al lado en la escalera. Hacia abajo. Diría que era una corriente, pero las corrientes no se paran a pensárselo en el primer escalón.",
                                    "Quelque chose m'est passé à côté, dans l'escalier. Ça descendait. Je dirais bien un courant d'air, mais un courant d'air ne s'arrête pas en haut des marches pour réfléchir.");
                yield break;
            }
            if (Party.Is(Flag.EyesDone)) {
                yield return Dalila("They're good eyes. Don't let the first thing he sees be Omar.", "Son buenos ojos. Que lo primero que vean no sea Omar.", "Ce sont de bons yeux. Que la première chose qu'il voie ne soit pas Omar.");
                yield break;
            }
            if (Party.Is(Flag.MetDalila)) {
                yield return Dalila("White sand. The old kiln pit, in the south-west of the dunes. White. If it's yellow I'll make you a bottle, and you can put him in it.",
                                    "Arena blanca. En el foso del horno viejo, al suroeste de las dunas. Blanca. Si es amarilla, os hago una botella y lo metéis dentro.",
                                    "Du sable blanc. La fosse du vieux four, au sud-ouest des dunes. Blanc. S'il est jaune, je vous fais une bouteille, et vous le mettrez dedans.");
                yield break;
            }
            yield return Samira("Dalila, I need two eyes.", "Dalila, necesito dos ojos.", "Dalila, il me faut deux yeux.");
            yield return Dalila("You've got two. You're not using them. That sand jar's been empty since Tuesday.", "Ya tienes dos. Es que no los usas. El tarro de la arena lleva vacío desde el martes.",
                                "Tu en as deux. Tu ne t'en sers pas. Le pot de sable est vide depuis mardi.");
            yield return Dalila("Fetch me white sand and I'll blow you the best eyes in Qasira. There's a seam of it by the old kiln pit, south-west in the dunes. Not the yellow. Yellow makes bottles.",
                                "Traedme arena blanca y os soplo los mejores ojos de Qasira. Hay una veta junto al foso del horno viejo, al suroeste de las dunas. La amarilla no. La amarilla es para botellas.",
                                "Rapportez-moi du sable blanc et je vous souffle les plus beaux yeux de Qasira. Il y en a une veine près de la fosse du vieux four, au sud-ouest des dunes. Pas le jaune. Le jaune, c'est pour les bouteilles.");
            yield return Yunus("I'll get it! I know the pit! I fell in it once!", "¡Yo voy! ¡Conozco el foso! ¡Una vez me caí dentro!", "J'y vais ! Je la connais, la fosse ! Je suis tombé dedans, une fois !");
            Party.Set(Flag.MetDalila);
            // Number One and the door: it comes back, much later and a long way from here (docs/STORY.md)
            Npc one = Find(f, "one");
            Actor yun = Walker(f, Actor.Yunus);
            yun.Face(one);
            yield return Yunus("Number One! Can you hold the door? Just until I'm back.", "¡Número Uno! ¿Puedes sujetar la puerta? Solo hasta que yo vuelva.", "Numéro Un ! Tu peux tenir la porte ? Juste le temps que je revienne.");
            one.Face(yun);
            yield return One("Holding.", "Sujeto.", "Je tiens.");
            Party.Set(Flag.OneHolds);
            yield return Samira("A beast on its own you can hit (A), or throw a spark at (X). A pack is another matter: see them before they see you.",
                                "A una bestia sola puedes darle un golpe (A) o lanzarle una chispa (X). Una manada es otra cosa: vedlos antes de que os vean.",
                                "Une bête toute seule, on la frappe (A), ou on lui lance une étincelle (X). Une meute, c'est autre chose : voyez-la avant qu'elle vous voie.");
        }

        public static IEnumerator<int> OneTalks(Field f, Npc n)
        {
            if (Party.Is(Flag.ChapterDone)) yield return One("Seven walks. Good.", "Siete anda. Bien.", "Sept marche. Bien.");
            else if (Party.Is(Flag.OneHolds) && !Party.Is(Flag.EyesDone)) {
                yield return One("Holding.", "Sujeto.", "Je tiens.");
                yield return Yunus("He's so good at it.", "Qué bien se le da.", "Il est tellement doué.");
            }
            else if (Party.Is(Flag.MetDalila)) yield return One("Not holding. Ready to hold.", "No sujeto. Listo para sujetar.", "Je ne tiens pas. Prêt à tenir.");
            else {
                yield return One("Good morning.", "Buenos días.", "Bonjour.");
                yield return Samira("My first. Three years, and he's never once been late, or asked for anything. He took his spark from the kiln, like the other five. They do as they're told.",
                                    "El primero que hice. Tres años, y nunca ha llegado tarde ni ha pedido nada. Tomó la chispa del horno, como los otros cinco. Hacen lo que se les dice.",
                                    "Mon premier. Trois ans, et jamais en retard, et jamais rien demandé. Il a pris son étincelle au four, comme les cinq autres. Ils font ce qu'on leur dit.");
                yield return Yunus("He likes being asked, though. I can tell.", "Pero le gusta que se lo pidan. Yo se lo noto.", "Mais il aime qu'on lui demande. Ça se voit.");
            }
        }

        // ================================================================ the white sand
        public static IEnumerator<int> Sand(Field f)
        {
            if (Party.Is(Flag.SandTaken)) { yield return Tell("White sand, as fine as flour.", "Arena blanca, fina como la harina.", "Du sable blanc, fin comme de la farine."); yield break; }
            if (!Party.Is(Flag.MetDalila)) { yield return Tell("White sand, as fine as flour. Somebody at the workshop would know what it's good for.", "Arena blanca, fina como la harina. En el taller alguien sabrá para qué sirve.",
                                                               "Du sable blanc, fin comme de la farine. À l'atelier, quelqu'un doit savoir à quoi il sert."); yield break; }
            yield return Yunus("Look at it! It's like the moon broke.", "¡Mira! Es como si se hubiera roto la luna.", "Regarde ! On dirait que la lune s'est cassée.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.WhiteSand);
            while (got.MoveNext()) yield return got.Current;
            Party.Set(Flag.SandTaken);
            yield return Samira("Two jars. One for the eyes, and one for when she drops the eyes.", "Dos tarros. Uno para los ojos, y otro para cuando se le caigan los ojos.",
                                "Deux pots. Un pour les yeux, et un pour quand elle laissera tomber les yeux.");
            yield return Yunus("Can I ask you something? Why do they need eyes? Number One hasn't got any. He's got rivets.", "¿Puedo preguntarte una cosa? ¿Para qué quieren ojos? El Número Uno no tiene. Tiene remaches.",
                               "Je peux te poser une question ? Pourquoi il lui faut des yeux ? Numéro Un n'en a pas. Il a des rivets.");
            yield return Samira("Number One does what he's asked. All six of them do. They've never once asked me why.", "El Número Uno hace lo que se le pide. Los seis lo hacen. Nunca me han preguntado por qué.",
                                "Numéro Un fait ce qu'on lui demande. Les six le font. Pas un ne m'a jamais demandé pourquoi.");
            yield return Samira("I'd like one that asks.", "Quiero uno que pregunte.", "J'en voudrais un qui demande.");
        }

        public static IEnumerator<int> EyesMade(Field f)
        {
            yield return Wait.Fade;
            Npc one = Find(f, "one"), dal = Find(f, "dalila");
            Actor yun = Walker(f, Actor.Yunus);
            yield return Yunus("I'm back! Thank you! You can let go now.", "¡Ya he vuelto! ¡Gracias! Ya puedes soltar.", "Je suis revenu ! Merci ! Tu peux lâcher, maintenant.");
            yun.Face(one);
            one.Face(yun);
            yield return One("You came back.", "Has vuelto.", "Tu es revenu.");
            yield return Yunus("I said I would!", "¡Dije que volvería!", "Je l'avais dit !");
            one.Dir = Dir.Down;
            one.Show(2);
            yield return 50;
            f.Player.WalkTo(12 * 32, 6 * 32 + 30, 2);
            yield return Wait.Walk;
            dal.Face(f.Player);
            yield return Dalila("White. Well, well. Stand back, and nobody sneeze.", "Blanca. Vaya, vaya. Apartaos, y que nadie estornude.", "Blanc. Tiens, tiens. Reculez, et que personne n'éternue.");
            dal.Dir = Dir.Right;                // to the kiln, and back to the bench
            for (int i = 0; i < 4; i++) { Synth.Sfx(i % 2 == 0 ? Music.fire : Music.ice); f.Burst(i % 2 == 0 ? Gfx.Fire : Gfx.Spark, 4, i % 2 == 0 ? 13 * 32 + 16 : 12 * 32 + 20, i % 2 == 0 ? 3 * 32 + 30 : 5 * 32 + 10, 7); yield return 40; dal.Dir = i % 2 == 0 ? Dir.Down : Dir.Right; }
            Game.Blink(() => { Party.Set(Flag.EyesDone); f.Map.Tint = Workshop.Shade(); ((Workshop)f.Map).Evening(); });
            yield return 10;
            yield return Wait.Fade;
            yield return Tell("It takes her all afternoon.", "Tarda toda la tarde.", "Il lui faut tout l'après-midi.");
            dal.Dir = Dir.Down;
            IEnumerator<int> got = Quest.GetTool(f, Flag.GlassEyes);
            while (got.MoveNext()) yield return got.Current;
            yield return Dalila("One thing. Glass keeps the first thing you show it. Don't ask me why, it just does. So show him something nice.",
                                "Una cosa. El vidrio se queda con lo primero que le enseñas. No me preguntéis por qué, es así. Enseñadle algo bonito.",
                                "Une chose. Le verre garde la première chose qu'on lui montre. Ne me demandez pas pourquoi, c'est comme ça. Alors montrez-lui quelque chose de joli.");
            yield return Yunus("So now he only needs a flame! There's one in the kiln!", "¡Pues ya solo le falta la llama! ¡En el horno hay una!", "Alors il ne lui manque que la flamme ! Il y en a une dans le four !");
            yield return Samira("The other six came out of the kiln. That's a working fire. It does as it's told. For this one I want a flame somebody's fond of.",
                                "Los otros seis salieron del horno. Es un fuego de trabajo. Hace lo que se le dice. Para este quiero una llama a la que alguien le tenga cariño.",
                                "Les six autres viennent du four. C'est un feu de travail. Il fait ce qu'on lui dit. Pour celui-ci, je veux une flamme que quelqu'un aime.");
            yield return Dalila("Then light a wick from one, and leave them theirs.", "Pues enciende una mecha con ella, y que se queden la suya.", "Alors allume une mèche dessus, et laisse-leur la leur.");
            yield return Samira("I tried that. A copy won't take. It has to be the flame itself.", "Ya lo intenté. Una copia no prende. Tiene que ser la llama misma.", "J'ai essayé. Une copie ne prend pas. Il faut la flamme elle-même.");
            yield return 30;
            yun.Show(3);
            yield return 60;
            yield return Yunus("...I know one.", "...Yo sé de una.", "...J'en connais une.");
            yield return Yunus("It's at mine. On the west side of the square, with the blue window.", "Está en mi casa. En el lado oeste de la plaza, la de la ventana azul.", "Elle est chez moi. Du côté ouest de la place, la fenêtre bleue.");
        }

        // ================================================================ Yunus's window
        public static IEnumerator<int> Window(Field f, Town t)
        {
            if (Party.Is(Flag.FlameTaken)) {
                if (Party.Is(Flag.Relit)) { yield return Tell("The window is dark.", "La ventana está a oscuras.", "La fenêtre est noire."); yield break; }
                Party.Set(Flag.Relit);
                yield return Tell("The window is dark. The glass is so cold that it hurts to touch.", "La ventana está a oscuras. El cristal está tan frío que duele al tocarlo.", "La fenêtre est noire. Le verre est si froid qu'il fait mal au toucher.");
                yield return Yunus("I tried lighting it again, from the stove. It lights. It just doesn't stay.", "He intentado encenderla otra vez, con el fogón. Encender, enciende. Pero no se queda.", "J'ai essayé de la rallumer, au fourneau. Elle s'allume. Seulement, elle ne reste pas.");
                yield break;
            }
            if (!Party.Is(Flag.EyesDone)) {
                yield return Tell("A small lamp burns in the window, with a flame as blue as a plum. Somebody has polished the glass.", "En la ventana arde una lamparita, con una llama azul como una ciruela. Alguien ha sacado brillo al cristal.",
                                  "Une petite lampe brûle à la fenêtre, avec une flamme bleue comme une prune. Quelqu'un a fait briller le verre.");
                yield return Yunus("That's mine! I mean, that's our house. Don't look at the washing.", "¡Es la mía! O sea, es nuestra casa. No mires la colada.", "C'est la mienne ! Enfin, c'est chez nous. Ne regarde pas le linge.");
                yield break;
            }
            Actor yun = Walker(f, Actor.Yunus);
            AllFace(f, yun);
            Synth.StopMusic();
            yield return Yunus("My mother lit it the night I was born. She said that way I'd always know which window.", "Mi madre la encendió la noche en que nací. Decía que así yo siempre sabría cuál era mi ventana.",
                               "Ma mère l'a allumée la nuit où je suis né. Elle disait que comme ça, je saurais toujours laquelle est ma fenêtre.");
            yield return Yunus("She's been gone two winters. I just keep it going.", "Hace dos inviernos que no está. Yo solo la mantengo encendida.", "Ça fait deux hivers qu'elle n'est plus là. Moi, je l'entretiens, c'est tout.");
            yield return Samira("Yunus, no. We'll find another.", "Yunus, no. Buscaremos otra.", "Yunus, non. On en trouvera une autre.");
            yield return Yunus("It's never been anywhere, though. It's only ever seen this wall. He'd take it everywhere!", "Pero es que nunca ha ido a ningún sitio. Solo ha visto esta pared. ¡Él la llevaría a todas partes!",
                               "Mais elle n'est jamais allée nulle part. Elle n'a jamais vu que ce mur. Lui, il l'emmènerait partout !");
            yield return Dialog.Ask("YUNUS", PYunus, Tr("She'd have liked that. She never got to go anywhere either.", "A ella le habría gustado. Tampoco pudo ir nunca a ningún sitio.", "Ça lui aurait plu. Elle non plus n'a jamais pu aller nulle part."),
                                    Tr("Are you sure?", "¿Estás seguro?", "Tu es sûr ?"), Tr("...Thank you.", "...Gracias.", "...Merci."));
            if (Dialog.Picked == 0) yield return Yunus("I'm sure. Go on, before I'm not.", "Seguro. Venga, antes de que deje de estarlo.", "Je suis sûr. Vas-y, avant que je ne le sois plus.");
            float x = 6 * 32 + 16, y = 14 * 32 + 16;
            for (int i = 0; i <= 24; i++) {
                f.Burst(Gfx.Ember, 2, x + (f.Player.X - x) * i / 24, y + (f.Player.Y - 34 - y) * i / 24 - (float)Math.Sin(i * 0.13) * 14, 2).Tint = 0xFFFFB090;
                yield return 2;
            }
            t.Dark6();
            Synth.Sfx(Music.light);
            IEnumerator<int> got = Quest.GetTool(f, Flag.HomeFlame);
            while (got.MoveNext()) yield return got.Current;
            Synth.StopMusic();
            Party.Set(Flag.FlameTaken);
            yield return 30;
            // what is left when one takes a light from its place
            Synth.Sfx(Music.poof);
            var s = new Npc("smoke", 0, x, 15 * 32 + 20, Dir.Down) { Smoke = true };
            f.Map.Npcs.Add(s);
            f.Burst(Gfx.Smoke, 4, s.X, s.Y, 8);
            yield return 50;
            yun.Face(s);
            yield return Yunus("...Did it just get cold?", "...¿Acaba de hacer frío?", "...Il ne fait pas froid, d'un coup ?");
            s.WalkTo(12 * 32, 11 * 32, 2.2f);
            yield return 50;
            yield return Samira("It's evening. It does that.", "Está anocheciendo. Es normal.", "C'est le soir. C'est normal.");
            s.WalkTo(14 * 32 + 16, 8 * 32, 2.6f);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(s);
            yield return Yunus("Come on! He's waiting! He doesn't know he's waiting, but he is!", "¡Vamos! ¡Nos está esperando! ¡No sabe que nos espera, pero nos espera!", "Viens ! Il nous attend ! Il ne sait pas qu'il attend, mais il attend !");
            f.PlayMusic();
        }

        // ================================================================ the cellar
        public static IEnumerator<int> CellarSeen(Field f)
        {
            Party.Set(Flag.SeenCellar);
            yield return Wait.Fade;
            yield return Samira("Who put the lamps out? I leave them burning. It's the one rule down here.", "¿Quién ha apagado las lámparas? Las dejo encendidas. Es la única regla aquí abajo.", "Qui a éteint les lampes ? Je les laisse allumées. C'est la seule règle, ici.");
            var s = new Npc("smoke", 0, 9 * 32, 6 * 32 + 28, Dir.Down) { Smoke = true };
            f.Map.Npcs.Add(s);
            yield return 40;
            Actor yun = Walker(f, Actor.Yunus);
            yun.Dir = Dir.Right;
            yun.Show(0);
            yield return 50;
            s.WalkTo(16 * 32, 6 * 32 + 28, 3);
            yield return Wait.Walk;
            f.Burst(Gfx.Smoke, 4, s.X, s.Y, 6);
            f.Map.Npcs.Remove(s);
            yield return Yunus("There was somebody there. Somebody little.", "Había alguien. Alguien pequeñito.", "Il y avait quelqu'un. Quelqu'un de petit.");
            yield return Samira("Rats.", "Ratas.", "Des rats.");
            yield return Yunus("It was a very sad rat.", "Pues era una rata muy triste.", "Alors c'était un rat très triste.");
            yield return Samira("A spark on every lamp (X). Then the grating opens, and we can go down to him.", "Una chispa en cada lámpara (X). Así se abre la reja, y podremos bajar a por él.", "Une étincelle à chaque lampe (X). La grille s'ouvrira, et on descendra le chercher.");
        }

        public static IEnumerator<int> DeepSeen(Field f)
        {
            Party.Set(Flag.SeenDeep);
            yield return Wait.Fade;
            Synth.Sfx(Music.smash);
            f.Shake = 14;
            yield return 50;
            yield return Yunus("What was that?", "¿Qué ha sido eso?", "C'était quoi, ça ?");
            yield return Samira("...Ah.", "...Ah.", "...Ah.");
            yield return Yunus("That's a bad \"ah\".", "Ese \"ah\" es de los malos.", "Ça, c'est un mauvais « ah ».");
            yield return Samira("You know how there's a number one? There was one before him. I built him down here. Then he wouldn't fit up the stairs.",
                                "¿Sabes que hay un número uno? Pues hubo otro antes. Lo hice aquí abajo. Y luego no cabía por la escalera.",
                                "Tu sais qu'il y a un numéro un ? Il y en a eu un avant. Je l'ai fait ici, en bas. Et puis il ne passait pas dans l'escalier.");
            yield return Samira("So I gave him a job. Keep the lamps lit.", "Así que le di un trabajo. Que las lámparas no se apaguen.", "Alors je lui ai donné un travail. Garder les lampes allumées.");
            yield return Yunus("And they went out.", "Y se han apagado.", "Et elles se sont éteintes.");
        }

        public static IEnumerator<int> ZeroWakes(Field f, Foe z)
        {
            Synth.StopMusic();
            f.Player.Steps = 0;
            f.Shake = 20;
            Synth.Sfx(Music.smash);
            yield return 40;
            yield return Zero("LAMP OUT. WHO.", "LÁMPARA APAGADA. QUIÉN.", "LAMPE ÉTEINTE. QUI.");
            yield return Samira("Zero, it's me. Put the hammer down.", "Cero, soy yo. Baja el martillo.", "Zéro, c'est moi. Pose ce marteau.");
            yield return Zero("WHO.", "QUIÉN.", "QUI.");
            yield return Yunus("Doesn't he know you?", "¿No te conoce?", "Il ne te reconnaît pas ?");
            yield return Samira("I haven't been down as often as I should.", "No he bajado tanto como debía.", "Je ne suis pas descendue aussi souvent que j'aurais dû.");
            f.StartFight(z.Pack, false);
        }

        public static IEnumerator<int> ZeroFalls(Field f, Area a)
        {
            Party.Set(Flag.ZeroBeaten);
            Synth.StopMusic();
            Npc z = Find(f, "zero");
            AllFace(f, z);
            yield return 40;
            yield return Zero("LAMP... LIT?", "¿LÁMPARA... ENCENDIDA?", "LAMPE... ALLUMÉE ?");
            Actor yun = Walker(f, Actor.Yunus);
            yun.WalkTo(z.X - 40, z.Y + 6, 2);
            yield return Wait.Walk;
            yun.Dir = Dir.Up;
            foreach (Lamp l in a.Lamps) if (!l.Lit) { a.LightLamp(l); f.Burst(Gfx.Fire, 4, l.X * 32 + 16, l.Y * 32 + 20, 5); Synth.Sfx(Music.light); yield return 24; }
            yun.Face(z);
            yield return Yunus("They're lit. Look. All of them. You did it.", "Están encendidas. Mira. Todas. Lo has logrado.", "Elles sont allumées. Regarde. Toutes. Tu as réussi.");
            f.Player.WalkTo(Cellar2.PostX - 90, Cellar2.PostY + 30, 2);
            z.WalkTo(Cellar2.PostX, Cellar2.PostY, 1);          // back to his post
            yield return Wait.Walk;
            yield return Zero("LIT.", "ENCENDIDA.", "ALLUMÉE.");
            f.Burst(Gfx.Smoke, 4, z.X, z.Y - 30, 8);
            Synth.Sfx(Music.settle);
            yield return 70;
            yield return Yunus("Did anybody ever tell him he could stop?", "¿Alguna vez le dijo alguien que podía parar?", "Est-ce que quelqu'un lui a jamais dit qu'il pouvait s'arrêter ?");
            yield return Samira("It never came up.", "No surgió el tema.", "Ça ne s'est jamais présenté.");
            f.Player.Show(3);
            yield return 60;
            yield return Samira("I'll do better with the next one. Come on.", "Con el siguiente lo haré mejor. Vamos.", "Je ferai mieux avec le prochain. Viens.");
            IEnumerator<int> open = a.OpenPack(9);
            while (open != null && open.MoveNext()) yield return open.Current;
            Party.RestAll();
            f.PlayMusic();
        }

        // ================================================================ number seven
        public static IEnumerator<int> TikWakes(Field f, Area a, Npc tik)
        {
            Actor yun = Walker(f, Actor.Yunus), sam = f.Player;
            yield return Samira("Here he is. Mind his left arm, it isn't on yet. There. Now it is.", "Aquí está. Cuidado con el brazo izquierdo, que aún no está puesto. Ya. Ahora sí.", "Le voilà. Attention à son bras gauche, il n'est pas encore mis. Là. Maintenant, si.");
            sam.WalkTo(tik.X - 40, tik.Y + 34, 2);
            yun.WalkTo(tik.X + 40, tik.Y + 34, 2);
            yield return Wait.Walk;
            sam.Face(tik); yun.Face(tik);
            Synth.Sfx(Music.switchon);
            f.Burst(Gfx.Spark, 2, tik.X, tik.Y - 30, 8);
            yield return Samira("Eyes.", "Los ojos.", "Les yeux.");
            Synth.StopMusic();
            yield return Yunus("Can I do the flame?", "¿Puedo poner yo la llama?", "Je peux mettre la flamme ?");
            yield return Samira("It's yours.", "Es tuya.", "C'est la tienne.");
            for (int i = 0; i <= 20; i++) { f.Burst(Gfx.Ember, 2, yun.X + (tik.X - yun.X) * i / 20, yun.Y - 30 + (tik.Y - 30 - yun.Y + 30) * i / 20, 2).Tint = 0xFFFFB090; yield return 3; }
            Synth.Sfx(Music.light);
            Party.Set(Flag.TikWoke);            // (the flame leaves the bag)
            yield return 90;
            yield return Yunus("...Is it working?", "...¿Funciona?", "...Ça marche ?");
            yield return 90;
            // the sound he is named for
            for (int i = 0; i < 3; i++) { Synth.Sfx(Music.ticks); f.Float("tik", tik.X + (i - 1) * 22, tik.Y - 56, Gfx.GoldInk); yield return 44; }
            tik.Pose = -1;
            tik.Face(yun);                      // the first thing he sees
            tik.Show(1);
            yield return 70;
            yield return Yunus("Hello! Hello. I'm Yunus.", "¡Hola! Hola. Soy Yunus.", "Bonjour ! Bonjour. Je suis Yunus.");
            yield return 40;
            yield return Seven("...Why?", "...¿Por qué?", "...Pourquoi ?");
            Synth.Play(Music.naming);
            sam.Show(2);
            yield return 50;
            yield return Tell("Samira laughs. It is a very big laugh, and it goes all the way up the stairs.", "Samira se ríe. Es una risa enorme, y sube toda la escalera.", "Samira éclate de rire. C'est un très grand rire, et il monte tout l'escalier.");
            yield return Samira("He asked! He asked why!", "¡Ha preguntado! ¡Ha preguntado por qué!", "Il a demandé ! Il a demandé pourquoi !");
            yield return Yunus("I don't know why! That's a really good question!", "¡No sé por qué! ¡Es una pregunta buenísima!", "Je ne sais pas pourquoi ! C'est une très bonne question !");
            tik.Face(sam);
            yield return Seven("Why is it dark?", "¿Por qué está oscuro?", "Pourquoi il fait noir ?");
            yield return Yunus("That's only the cellar. It's much better upstairs. There's a well, and a camel. Listen to him, he ticks! Tik, tik, tik. You're Tik!",
                               "Eso es solo el sótano. Arriba es mucho mejor. Hay un pozo y un camello. ¡Escúchalo, hace tictac! Tik, tik, tik. ¡Eres Tik!",
                               "Ça, c'est juste la cave. C'est bien mieux en haut. Il y a un puits, et un chameau. Écoute, il fait tic-tac ! Tik, tik, tik. Tu es Tik !");
            tik.Face(yun);
            yield return Seven("You are Tik.", "Eres Tik.", "Tu es Tik.");
            yield return Yunus("No, you. Tik is... this one. Him. Tik.", "No, tú. Tik es... este. Él. Tik.", "Non, toi. Tik, c'est... celui-là. Lui. Tik.");
            yield return Tik("Him. Tik. ...Tik is Tik!", "Él. Tik. ...¡Tik es Tik!", "Lui. Tik. ...Tik est Tik !");
            yield return Samira("Well, that's going to stick.", "Pues así se va a quedar.", "Eh bien, ça va lui rester, ça.");
            tik.Z = 0;                          // down off the bench
            tik.WalkTo(tik.X, tik.Y + 44, 2);
            Synth.Sfx(Music.step);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(tik);
            Party.Join(2);
            f.Regroup(tik.X, tik.Y);
            f.FillTrail();
            Synth.Play(Music.join);
            yield return Tell("Tik, number seven, a few minutes old, has joined you!", "¡Tik, número siete, con unos minutos de vida, se une a ti!", "Tik, numéro sept, âgé de quelques minutes, se joint à vous !");
            Synth.Play(Music.naming);
            yield return Tik("What does Tik do?", "¿Qué hace Tik?", "Il fait quoi, Tik ?");
            yield return Samira("Whatever you like. I hadn't got that far.", "Lo que quieras. No había pensado más allá.", "Ce que tu veux. Je n'étais pas allée plus loin.");
            yield return Yunus("Knights look after people. You could be a knight! Wait. Kneel down. No, that's sitting. That's fine.", "Los caballeros cuidan de la gente. ¡Podrías ser caballero! Espera. Arrodíllate. No, eso es sentarse. Vale igual.",
                               "Les chevaliers, ça protège les gens. Tu pourrais être chevalier ! Attends. À genoux. Non, ça, c'est assis. Ça ira.");
            Synth.Sfx(Music.guard);
            yield return Tell("Yunus knights Tik with the soup ladle.", "Yunus nombra caballero a Tik con el cucharón de la sopa.", "Yunus adoube Tik avec la louche à soupe.");
            yield return Tik("Something is on Tik.", "Tik tiene algo encima.", "Il y a quelque chose sur Tik.");
            yield return Yunus("That's soup.", "Es sopa.", "C'est de la soupe.");
            yield return Tik("Tik likes soup.", "A Tik le gusta la sopa.", "Tik aime la soupe.");
            yield return Samira("Up we go, then. Everybody's going to want to meet you.", "Pues arriba. Todos van a querer conocerte.", "Allez, on monte. Tout le monde va vouloir te rencontrer.");
            Game.Blink(() => f.Enter("workshop", 13, 5, Dir.Left));
            yield return 600;
        }

        // ================================================================ upstairs: Omar, and a man from the King
        public static IEnumerator<int> Upstairs(Field f, Workshop w)
        {
            yield return Wait.Fade;
            Npc dal = Find(f, "dalila"), one = Find(f, "one");
            Actor tik = Walker(f, 2), yun = Walker(f, Actor.Yunus), sam = f.Player;
            // (high in the room: the window with the words covers its lower half)
            sam.WalkTo(9 * 32 + 26, 5 * 32 + 4, 2); yun.WalkTo(6 * 32 + 16, 4 * 32 + 28, 2); tik.WalkTo(8 * 32 + 8, 5 * 32 + 20, 1.6f);
            yield return Wait.Walk;
            dal.Face(tik); one.Face(tik); sam.Face(tik); yun.Face(tik);
            tik.Dir = Dir.Right;
            yield return Dalila("Well, look at that. He's looking at me. Does he do anything?", "Vaya, mira tú. Me está mirando. ¿Hace algo?", "Eh bien, regardez-moi ça. Il me regarde. Il fait quelque chose ?");
            yield return Tik("Why is there bread?", "¿Por qué hay pan?", "Pourquoi il y a du pain ?");
            yield return Dalila("It's mine.", "Es mío.", "C'est le mien.");
            yield return Tik("Why?", "¿Por qué?", "Pourquoi ?");
            dal.Show(3);
            yield return 60;
            yield return Dalila("...Here. Take a piece.", "...Toma. Coge un trozo.", "...Tiens. Prends-en un bout.");
            yield return Yunus("She's never done that. She's never done that ONCE.", "Eso no lo ha hecho nunca. Ni UNA vez.", "Elle n'a jamais fait ça. Pas UNE fois.");
            Synth.Sfx(Music.door);
            var omar = new Npc("omar", Actor.Omar, 9 * 32 + 16, 10 * 32 + 28, Dir.Up);
            f.Map.Npcs.Add(omar);
            omar.WalkTo(10 * 32, 7 * 32 + 8, 2.4f);
            yield return Wait.Walk;
            AllFace(f, omar);
            yield return Omar("I'm here! Right! What needs doing?", "¡Ya estoy aquí! ¡Venga! ¿Qué hay que hacer?", "Me voilà ! Bon ! Qu'est-ce qu'il y a à faire ?");
            yield return Samira("It's done, Omar.", "Ya está hecho, Omar.", "C'est fait, Omar.");
            yield return Omar("Is it? Oh, well done, us.", "¿Sí? Pues qué bien lo hemos hecho.", "Ah bon ? Eh bien, bravo à nous.");
            yield return Omar("There's a fellow outside, by the way. Purple. He's been standing on my string.", "Por cierto, ahí fuera hay un tipo. De morado. Lleva un rato pisándome el cordel.", "Au fait, il y a un type dehors. En violet. Il marche sur ma ficelle.");
            Synth.StopMusic();
            Synth.Sfx(Music.door);
            var her = new Npc("herald", Actor.Herald, 9 * 32 + 16, 10 * 32 + 28, Dir.Up);
            f.Map.Npcs.Add(her);
            omar.WalkTo(11 * 32 + 20, 7 * 32 + 4, 2);
            her.WalkTo(9 * 32 + 16, 7 * 32 + 6, 1.4f);
            yield return Wait.Walk;
            AllFace(f, her); dal.Face(her); omar.Face(her);
            Synth.Play(Music.kingsman);
            yield return Herald("His Majesty the King was at dinner this evening when the sun went down.", "Su Majestad el Rey estaba cenando esta tarde cuando se puso el sol.", "Sa Majesté le Roi dînait, ce soir, quand le soleil s'est couché.");
            yield return Samira("It does that.", "Suele hacerlo.", "C'est son habitude.");
            yield return Herald("His Majesty did not care for it.", "A Su Majestad no le ha gustado.", "Sa Majesté n'a pas apprécié.");
            yield return Herald("He asks what it would cost to have a day without an evening in it.", "Pregunta cuánto costaría un día que no tuviera atardecer.", "Elle demande ce que coûterait un jour où il n'y aurait pas de soir.");
            yield return 40;
            yield return Yunus("You'd need a lamp as big as... You'd need a REALLY big lamp.", "Haría falta una lámpara tan grande como... Haría falta una lámpara ENORME.", "Il faudrait une lampe grande comme... Il faudrait une lampe VRAIMENT grande.");
            yield return Dalila("Say no.", "Di que no.", "Dis non.");
            yield return Omar("What does he pay?", "¿Cuánto paga?", "Il paie combien ?");
            yield return Dalila("Samira. Say no.", "Samira. Di que no.", "Samira. Dis non.");
            sam.Dir = Dir.Up;                   // she looks at the window
            yield return 80;
            yield return Samira("It couldn't be done with oil. Not any oil I know. And the wick would have to be... and you'd want a tower...", "Con aceite no se podría. Con ninguno que yo conozca. Y la mecha tendría que ser... y haría falta una torre...",
                                "Ça ne se ferait pas avec de l'huile. Aucune que je connaisse. Et la mèche devrait être... et il faudrait une tour...");
            sam.Face(her);
            yield return Dialog.Ask("SAMIRA", PSamira, Tr("One evening. Just to see if it can be done.", "Una sola tarde. Solo por ver si se puede hacer.", "Un seul soir. Juste pour voir si c'est possible."),
                                    Tr("Tell him yes.", "Dile que sí.", "Dites-lui oui."), Tr("Tell him we'll think about it.", "Dile que lo pensaremos.", "Dites-lui qu'on va y réfléchir."));
            if (Dialog.Picked == 1) {
                yield return Herald("His Majesty will be so pleased that you said yes.", "Su Majestad estará encantado de que hayáis dicho que sí.", "Sa Majesté sera si contente que vous ayez dit oui.");
            } else yield return Herald("His Majesty never doubted it.", "Su Majestad no lo ha dudado nunca.", "Sa Majesté n'en a jamais douté.");
            her.WalkTo(9 * 32 + 16, 10 * 32 + 28, 2);
            yield return Wait.Walk;
            f.Map.Npcs.Remove(her);
            Synth.Sfx(Music.door);
            yield return 40;
            tik.Face(sam);
            yield return Tik("Why does the King not want evening?", "¿Por qué no quiere el Rey que haya tardes?", "Pourquoi le Roi ne veut pas du soir ?");
            foreach (Actor a in new Actor[] { sam, dal, omar }) a.Show(3);
            yield return 90;
            yield return Tell("Nobody answered him.", "Nadie le contestó.", "Personne ne lui répondit.");
            Party.Set(Flag.OmarCame);
            IEnumerator<int> night = Night(f, w);
            while (night.MoveNext()) yield return night.Current;
        }

        /// Yunus, last to leave, and somebody little on the cellar stairs.
        static IEnumerator<int> Night(Field f, Workshop w)
        {
            Actor yun = Walker(f, Actor.Yunus);
            Synth.StopMusic();
            Game.Blink(() => {
                foreach (Actor a in f.Walkers) a.Hidden = a != yun;
                f.Map.Npcs.RemoveAll(n => n.Id != "one" && n.Id != "glass");
                f.Player.X = 11 * 32 + 16; f.Player.Y = 6 * 32 + 28;     // (the camera follows her)
                yun.X = 11 * 32 + 16; yun.Y = 6 * 32 + 28; yun.Dir = Dir.Up;
                f.Map.Tint = 0xFFA87870;
                f.Map.Lights.Clear();
                w.Kiln(0.8f);
            });
            yield return 10;
            yield return Wait.Fade;
            yield return 40;
            yun.WalkTo(10 * 32 + 16, 3 * 32 + 28, 1.6f);
            yield return Wait.Walk;
            yun.Dir = Dir.Up;
            yield return 30;
            Synth.Sfx(Music.door);
            w.Close(0);
            yield return 50;
            var s = new Npc("smoke", 0, 15 * 32 + 16, 4 * 32 + 28, Dir.Left) { Smoke = true };
            f.Map.Npcs.Add(s);
            f.Burst(Gfx.Smoke, 4, s.X, s.Y, 8);
            yield return 70;
            yun.Face(s);
            yun.Show(1);
            yield return 60;
            yield return Yunus("...It's you. From the stairs.", "...Eres tú. El de la escalera.", "...C'est toi. De l'escalier.");
            s.WalkTo(s.X, s.Y + 4, 1);
            yield return 50;
            yield return Yunus("You're cold, aren't you? Here. You can sit by the kiln. I won't tell.", "Tienes frío, ¿verdad? Ven. Puedes sentarte junto al horno. No diré nada.", "Tu as froid, hein ? Viens. Tu peux t'asseoir près du four. Je ne dirai rien.");
            yield return 40;
            Synth.Play(Music.naming);
            s.WalkTo(14 * 32 + 6, 4 * 32 + 8, 0.8f);
            yield return Wait.Walk;
            yield return 60;
            yield return Yunus("I've left you one shutter open. So it isn't all dark.", "Te he dejado un postigo abierto. Para que no esté todo a oscuras.", "Je t'ai laissé un volet ouvert. Pour que tout ne soit pas noir.");
            yun.WalkTo(9 * 32 + 16, 10 * 32 + 28, 1.8f);
            yield return Wait.Walk;
            yun.Face(s);
            yield return 30;
            yield return Yunus("I'll be back in the morning. Before the birds.", "Volveré por la mañana. Antes que los pájaros.", "Je reviens demain matin. Avant les oiseaux.");
            Synth.Sfx(Music.door);
            yun.Hidden = true;
            yield return 160;
            Party.Set(Flag.ChapterDone);
            Party.RestAll();
            Party.Rest("workshop", -1);
            foreach (Actor a in f.Walkers) a.Hidden = false;
            f.Map.Npcs.Remove(s);
            Game.Blink(() => { foreach (Actor a in f.Walkers) { a.X = 9 * 32 + 16; a.Y = 7 * 32 + 28; a.Dir = Dir.Down; } f.FillTrail(); });
            yield return 10;
            yield return Wait.Fade;
            IEnumerator<int> kept = ChapterEnds(Tr("End of chapter one: NUMBER SEVEN", "Fin del capítulo uno: EL NÚMERO SIETE", "Fin du chapitre un : LE NUMÉRO SEPT"), "");
            while (kept.MoveNext()) yield return kept.Current;
            Game.Blink(() => f.Enter("workshop", 9, 7, Dir.Up));       // and the next one begins (Story2.Morning)
            yield return 600;
        }

        /// The page at the end of a chapter: its name, and an offer to save.
        public static IEnumerator<int> ChapterEnds(string title, string more)
        {
            yield return Dialog.Ask(null, -1, title + "\n" + Tr("Save your story?", "¿Guardar tu historia?", "Sauvegarder votre histoire ?") + (more == "" ? "" : " " + more), Tr("Save", "Guardar", "Sauvegarder"), Tr("Not now", "Ahora no", "Pas maintenant"));
            if (Dialog.Picked != 0) yield break;
            yield return SlotMenu.Save();
            if (SlotMenu.Picked < 0) yield break;
            // no card is no reason to miss what comes next
            string trouble = null;
            try { Party.Save("workshop", SlotMenu.Picked); } catch (SaveException e) { trouble = e.Message; }
            Synth.Sfx(trouble == null ? Music.save : Music.buzz);
            if (trouble != null) yield return Dialog.Tell(trouble);
            yield return 40;
        }

        // ================================================================ the town
        public static IEnumerator<int> TownSeen(Field f)
        {
            Party.Set(Flag.SeenTown);
            yield return Wait.Fade;
            yield return Yunus("Look, everybody's lamps are still lit! Green, red, blue, that yellowy one... You can tell who's up.", "¡Mira, todas las lámparas siguen encendidas! Verde, roja, azul, esa amarillenta... Se nota quién está despierto.",
                               "Regarde, toutes les lampes sont encore allumées ! Verte, rouge, bleue, la jaunâtre, là... On voit qui est levé.");
        }

        public static IEnumerator<int> Town(Field f, Npc n)
        {
            int h = Hour;
            string word = n.Id == "omar" ? null : Party.Is(Flag.CartReady) ? Story3.TownWord(n.Id) : Party.Is(Flag.Summoned) ? Story2.TownWord(n.Id) : null;
            if (word != null) {
                yield return Dialog.Say(n.Id == "zara" ? "ZARA" : n.Id == "guard" ? Tr("GUARD", "GUARDIA", "GARDE") : Tr("KID", "NIÑA", "ENFANT"), -1, word);
                yield break;
            }
            switch (n.Id) {
            case "zara":
                yield return Dialog.Say("ZARA", -1, h >= 2 && Party.Is(Flag.FlameTaken) ?
                    Tr("Yunus, love, your window's gone out. I looked up from my soup and I didn't know the street.", "Yunus, hijo, se te ha apagado la ventana. He levantado la vista de la sopa y no conocía la calle.",
                       "Yunus, mon petit, ta fenêtre s'est éteinte. J'ai levé le nez de ma soupe, et je n'ai pas reconnu la rue.") :
                    Tr("Mine's the green one. My eyes aren't what they were, but I could find that window from the far side of the dunes. It's the only one that's a bit wrong.",
                       "La mía es la verde. Ya no veo como antes, pero esa ventana la encontraría desde el otro lado de las dunas. Es la única que sale un poco rara.",
                       "La mienne, c'est la verte. Je n'y vois plus comme avant, mais cette fenêtre, je la trouverais depuis l'autre bout des dunes. C'est la seule qui soit un peu ratée."));
                break;
            case "guard":
                yield return Dialog.Say(Tr("GUARD", "GUARDIA", "GARDE"), -1, Tr("The King's road. Nobody goes up it unless they're sent for, and nobody who's sent for ever looks pleased.",
                    "El camino del Rey. Nadie sube si no lo llaman, y a los que llaman nunca se los ve contentos.", "La route du Roi. On n'y monte que si on est appelé, et ceux qu'on appelle n'ont jamais l'air ravis."));
                break;
            case "kid":
                yield return Dialog.Say(Tr("KID", "NIÑA", "ENFANT"), -1, h >= 2 ? Tr("It's nearly dark! That's the best bit! You can play lions!", "¡Ya casi es de noche! ¡Es lo mejor! ¡Se puede jugar a leones!", "Il fait presque nuit ! C'est le meilleur moment ! On peut jouer aux lions !") :
                    Tr("Hold B to run! I'm the fastest in Nurabad. Except for one camel.", "¡Mantén B para correr! Soy la más rápida de Nurabad. Bueno, menos un camello.", "Reste sur B pour courir ! Je suis la plus rapide de Nurabad. Sauf un chameau."));
                n.Show(2);
                break;
            case "lady":
                yield return Dialog.Say(Tr("LADY", "SEÑORA", "DAME"), -1, h >= 2 ? Tr("My favourite hour. Nothing left to do, and nobody can see that you're not doing it.", "Mi hora favorita. Ya no queda nada que hacer, y nadie ve que no lo haces.", "Mon heure préférée. Il n'y a plus rien à faire, et personne ne voit qu'on ne le fait pas.") :
                    Tr("You're the lamp people! You mended my grandfather's. Now it burns pink. We've decided we like it.", "¡Sois los de las lámparas! Arreglasteis la de mi abuelo. Ahora arde de color rosa. Hemos decidido que nos gusta.",
                       "Vous êtes les gens des lampes ! Vous avez réparé celle de mon grand-père. Maintenant, elle brûle rose. On a décidé que ça nous plaisait."));
                break;
            case "driver":
                yield return Dialog.Say(Tr("CAMEL DRIVER", "CAMELLERO", "CHAMELIER"), -1, Tr("This is Baroness. She's sitting down. She'll get up when she's ready, and so will her daughters, and so will theirs.",
                    "Esta es Baronesa. Está sentada. Se levantará cuando ella quiera, y sus hijas igual, y las hijas de sus hijas también.", "Voici Baronne. Elle est assise. Elle se lèvera quand elle voudra, et ses filles pareil, et les filles de ses filles aussi."));
                break;
            case "seller":
                yield return Dialog.Say(Tr("FRUIT SELLER", "FRUTERO", "MARCHAND DE FRUITS"), -1, h >= 2 ? Tr("Half price after sunset! You can't see what you're getting, that's why.", "¡A mitad de precio tras la puesta de sol! Es porque no se ve lo que compras.", "Moitié prix après le coucher du soleil ! C'est qu'on ne voit pas ce qu'on achète.") :
                    Tr("Figs! Get them before they're ripe! No, wait. After. Get them after.", "¡Higos! ¡Llévenselos antes de que maduren! No, espere. Después. Mejor después.", "Des figues ! Prenez-les avant qu'elles soient mûres ! Non, attendez. Après. Prenez-les après."));
                break;
            }
        }

        public static IEnumerator<int> Pegs(Field f)
        {
            yield return Tell("Four pegs and a length of string. A card says: SURVEYING. DO NOT MOVE. FOR A FOUNTAIN, PROBABLY. (OMAR)\nSomebody has hung their washing on it.",
                              "Cuatro estacas y un cordel. Un cartel dice: MEDICIONES. NO TOCAR. PARA UNA FUENTE, SEGURAMENTE. (OMAR)\nAlguien ha tendido la colada en él.",
                              "Quatre piquets et un bout de ficelle. Une pancarte dit : RELEVÉS EN COURS. NE PAS DÉPLACER. POUR UNE FONTAINE, SANS DOUTE. (OMAR)\nQuelqu'un y a étendu son linge.");
            if (Party.Is(Flag.Pegs)) yield break;
            Party.Set(Flag.Pegs);
            yield return Samira("It's a good spot, though. You'd see anything you put there from right across the dunes.", "Pero es buen sitio. Lo que se pusiera ahí se vería desde el otro lado de las dunas.", "C'est un bon endroit, n'empêche. Ce qu'on mettrait là se verrait de l'autre bout des dunes.");
        }

        public static IEnumerator<int> Shop(Field f)
        {
            yield return Dialog.Ask("HADI", -1, Tr("Lampwrights! Everything's half off for lampwrights. Then I double it, or I'd starve.", "¡Lampareros! Para los lampareros, todo a mitad de precio. Luego lo doblo, que si no me muero de hambre.",
                                                   "Des lampistes ! Pour les lampistes, tout est à moitié prix. Après je double, sinon je mourrais de faim."),
                                    Tr("Show me", "A ver", "Montrez-moi"), Tr("Goodbye", "Adiós", "Au revoir"));
            if (Dialog.Picked != 0) yield break;
            Game.Current = new ShopMenu(f, f.Map.Title, Party.Is(Flag.CartReady) ? 3 : Party.Is(Flag.DinnerDone) ? 2 : 1);
            yield return 2;
            yield return Dialog.Say("HADI", -1, Tr("Tell Omar he owes me for the crowbar!", "¡Decidle a Omar que me debe la palanca!", "Dites à Omar qu'il me doit le pied-de-biche !"));
        }

        // ================================================================ small things
        /// The bed in the workshop: it is free, and nobody has made it.
        public static IEnumerator<int> Bed(Field f)
        {
            yield return Dialog.Ask(null, -1, Tr("Samira's bed. It still has a spanner in it.", "La cama de Samira. Aún hay una llave inglesa dentro.", "Le lit de Samira. Il y a encore une clé anglaise dedans."),
                                    Tr("Rest and save", "Descansar y guardar", "Se reposer et sauvegarder"), Tr("Just save", "Solo guardar", "Juste sauvegarder"), Tr("Leave it", "Dejarla", "Le laisser"));
            if (Dialog.Picked == 2) yield break;
            if (Dialog.Picked == 0) {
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
            yield return Tell("Your story is saved.", "Tu historia está guardada.", "Votre histoire est sauvegardée.");
        }

        public static IEnumerator<int> OpenChest(Field f, Chest c)
        {
            Party.SetChest(c.Id);
            f.Map.Deco[c.Y * f.Map.W + c.X] = T.CHESTO;
            Synth.Sfx(Music.chest);
            yield return 16;
            if (c.Item >= Loot.Tool) {
                IEnumerator<int> tool = Quest.GetTool(f, (Flag)(c.Item - Loot.Tool));
                while (tool.MoveNext()) yield return tool.Current;
                yield break;
            }
            f.Player.Pose = Actor.Cheer;
            f.Player.Dir = Dir.Down;
            if (c.Item == Loot.Key) {
                f.Held = 9;
                Synth.Sfx(Music.coin);
                Party.Keys[f.Map.Dungeon]++;
                yield return Tell("A small key! It opens one locked door here.", "¡Una llave pequeña! Abre una puerta cerrada de este lugar.", "Une petite clé ! Elle ouvre une porte fermée, ici.");
            } else if (c.Item == Loot.Date) {
                f.Held = 10;
                Synth.Sfx(Music.levelup);
                foreach (Hero h in Party.All) { h.MaxHp += 12; h.Hp += 12; }
                yield return Tell("A Golden Date! You share it. Everyone's HP goes up by 12 for good.", "¡Un Dátil Dorado! Lo compartís. Los PV de todos suben 12 para siempre.", "Une Datte Dorée ! Vous la partagez. Chacun gagne 12 PV pour toujours.");
            } else {
                string what;
                if (c.Item < 0) { Party.Gold += c.Count; what = $"{c.Count} " + Tr("rupees", "rupias", "roupies"); }
                else { Party.Bag[c.Item] += c.Count; what = c.Count > 1 ? $"{Items.Name(c.Item)} x{c.Count}" : Items.Name(c.Item); }
                Synth.Sfx(Music.coin);
                yield return Dialog.Tell((Lang.Fr ? $"Vous trouvez : {what} !" : Lang.Es ? $"¡Encuentras {what}!" : $"Found {what}!") + (c.Item < 0 ? "" : "\n" + Items.Help(c.Item)));
            }
            f.Held = -1;
            f.Player.Pose = -1;
        }

        public static IEnumerator<int> SaveLantern(Field f)
        {
            Party.RestAll();
            Party.Rest(f.Map.Name, Checkpoint.Under(f.Player));
            Synth.Sfx(Music.heal);
            foreach (Actor a in f.Walkers) f.Burst(Gfx.Heal, 4, a.X, a.Y, 8);
            yield return Dialog.Ask(null, -1, Tr("One of the workshop's lanterns, still burning. Its warmth heals everyone.\nSave your story?", "Uno de los faroles del taller, aún encendido. Su calor os cura a todos.\n¿Guardar tu historia?",
                                                 "Une des lanternes de l'atelier, qui brûle encore. Sa chaleur soigne tout le monde.\nSauvegarder votre histoire ?"),
                                    Tr("Save", "Guardar", "Sauvegarder"), Tr("Not now", "Ahora no", "Pas maintenant"));
            if (Dialog.Picked == 1) yield break;
            yield return SlotMenu.Save();
            if (SlotMenu.Picked < 0) yield break;
            Party.Save(f.Map.Name, SlotMenu.Picked);
            Synth.Sfx(Music.save);
            yield return Tell("Your story is saved.", "Tu historia está guardada.", "Votre histoire est sauvegardée.");
        }

        /// Everyone is down: they wake where they last rested, some of their rupees lighter.
        public static IEnumerator<int> Fallen(Field f)
        {
            Synth.Play(Music.gameover);
            foreach (Actor a in f.Walkers) { a.Pose = Actor.Down; a.Flash = 0; }
            yield return 90;
            int lost = Party.Gold / Party.DefeatCost;
            yield return Dialog.Ask(null, -1, Lang.Fr ? $"Quelqu'un vous a ramenés, et ne s'en vantera pas.\nVous réveiller là où vous avez dormi en dernier ? (Vous perdez {lost} roupies, rien d'autre.)" :
                                              Lang.Es ? $"Alguien os ha traído de vuelta, y no piensa decirlo.\n¿Despertar donde descansasteis por última vez? (Perdéis {lost} rupias, nada más.)" :
                                                        $"Somebody carried you back, and isn't going to mention it.\nWake up where you last rested? (You lose {lost} rupees, nothing else.)",
                                    Tr("Try again", "Volver a intentarlo", "Réessayer"), Tr("To the title", "Ir al título", "Retour au titre"));
            if (Dialog.Picked == 1) Game.Go(new TitleScene());
            else {
                Party.Gold -= lost;
                Party.RestAll();
                Game.Go(Field.Wake(Party.Rested, Party.RestSpot));
            }
            yield return 600;
        }
    }
}
