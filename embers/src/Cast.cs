// Cast.cs -- the cast, which takes its bow after the ending and before the credits: everybody in the game walks
// on, stands under the night sky with a name and a word about them, and walks off again. First the heroes, one
// by one; then friends and neighbours, three at a time; then the foes; and last the guardians. A: the next ones,
// START: on to the credits (EndScene in Scenes.cs, Credits.cs).
//
// To add somebody: a CastRole in Friends or Foes (or in Guardians), in the order they come on. A foe's name is the one it
// has in battle (FoeInfo). tests/textcheck.py checks that every name and word fits its place.
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// Somebody in the cast: a picture, a name, and a word about them, in each language.
    public class CastRole
    {
        public int Row = -1;                    // an Actor.Row...
        public int Look = -1;                   // ...or a row of the Big foes (Zahir)...
        public int Kind = -1;                   // ...or a FoeKind, whose name is in FoeInfo...
        public int Tile = -1;                   // ...or 2 by 2 tiles (the camel)
        readonly string en, es, fr, wordEn, wordEs, wordFr;
        public string Name => Kind >= 0 ? FoeInfo.Of[Kind].Name : Tr(en, es, fr);
        public string Word => Tr(wordEn, wordEs, wordFr);

        public CastRole(int row, string en, string es, string fr, string wordEn, string wordEs, string wordFr)
        {
            Row = row; this.en = en; this.es = es; this.fr = fr;
            this.wordEn = wordEn; this.wordEs = wordEs; this.wordFr = wordFr;
        }

        public CastRole(FoeKind kind, string wordEn, string wordEs, string wordFr)
        {
            Kind = (int)kind;
            this.wordEn = wordEn; this.wordEs = wordEs; this.wordFr = wordFr;
        }
    }

    public class CastScene : Scene
    {
        const int N = Actor.NewRows, Q = Actor.QamarRows;

        static readonly CastRole[] Heroes = {
            new CastRole(0, "Rafi", "Rafi", "Rafi",
                      "Camel racer, sabre and all. Went out for one ember, and came home with a tortoise, a ghost and a shadow.",
                      "Corredor de camellos, con sable y todo. Salió a por una brasa y volvió con una tortuga, un fantasma y una sombra.",
                      "Coureur de chameaux, sabre compris. Parti chercher une braise, revenu avec une tortue, un fantôme et une ombre."),
            new CastRole(1, "Noor", "Noor", "Noor",
                      "Keeper of the flame. She knows what light does to shadows, and she keeps her promises, on Thursdays too.",
                      "Guardiana de la llama. Sabe lo que la luz les hace a las sombras, y cumple sus promesas, también los jueves.",
                      "Gardienne de la flamme. Elle sait ce que la lumière fait aux ombres, et elle tient ses promesses, même le jeudi."),
            new CastRole(2, "Tik", "Tik", "Tik",
                      "Number seven. Knight of the cistern, boat, battering ram. Tik would like it known that Tik likes soup.",
                      "El número siete. Caballero de la cisterna, barco, ariete. Tik quiere que conste que a Tik le gusta la sopa.",
                      "Numéro sept. Chevalier de la citerne, bateau, bélier. Tik tient à faire savoir que Tik aime la soupe."),
            new CastRole(N + 2, "Samira", "Samira", "Samira",
                      "Lampwright of the Great Lamp. Dead for nine hundred years, and very nice about it. Late for the spring.",
                      "Lamparera de la Gran Lámpara. Muerta hace novecientos años, y lo lleva muy bien. Llegó tarde a la primavera.",
                      "Lampiste de la Grande Lampe. Morte depuis neuf cents ans, et elle le prend très bien. En retard pour le printemps."),
            new CastRole(Actor.ShadeRow, "The Shade", "La Sombra", "L'Ombre",
                      "What was left over. Fetched four thousand jars, and was given one lamp. Has the seat by the wall.",
                      "Lo que sobró. Subió cuatro mil tinajas, y le dieron una lamparita. Tiene el sitio junto a la pared.",
                      "Ce qui restait. A remonté quatre mille jarres, et reçu une petite lampe. A la place près du mur."),
        };

        static readonly CastRole[] Friends = {
            // Nurabad
            new CastRole(3, "The Elder", "El Anciano", "L'Ancien", "His father told him never to do most of this.", "Su padre le dijo que nunca hiciera casi nada de esto.", "Son père lui avait interdit presque tout ça."),
            new CastRole(5, "Yusuf", "Yusuf", "Yusuf", "Merchant. If he doesn't have it, you don't need it.", "Mercader. Si él no lo tiene, no hace falta.", "Marchand. S'il ne l'a pas, c'est inutile."),
            new CastRole(6, "Master Safa", "Maestra Safa", "Maîtresse Safa", "Teaches three roads, one pupil at a time.", "Enseña tres caminos, alumno por alumno.", "Enseigne trois voies, un élève à la fois."),
            new CastRole(4, "The innkeeper", "La posadera", "L'aubergiste", "Beds, lentils, and the book with your story.", "Camas, lentejas y el libro con tu historia.", "Des lits, des lentilles, et votre histoire."),
            new CastRole(10, "The seer", "La vidente", "La voyante", "Sees all. Five rupees. Doesn't do puzzles.", "Lo ve todo. Cinco rupias. No hace acertijos.", "Voit tout. Cinq roupies. Pas d'énigmes."),
            new CastRole(7, "The guard", "El guardia", "Le garde", "Could get used to quiet nights.", "Se acostumbraría a las noches tranquilas.", "Se ferait bien aux nuits calmes."),
            new CastRole(8, "The kid", "El niño", "Le gamin", "Is going to be a lamp.", "De mayor será una lámpara.", "Plus tard, il sera une lampe."),
            new CastRole(9, "The lady", "La señora", "La dame", "Her grandmother was an adventurer.", "Su abuela era aventurera.", "Sa grand-mère était aventurière."),
            new CastRole(5, "The fruit seller", "El frutero", "Marchand de fruits", "Still owes Salma for a crate of figs.", "Aún le debe a Salma una caja de higos.", "Doit encore un cageot de figues à Salma."),
            new CastRole(5, "The camel driver", "El camellero", "Le chamelier", "Works for Duchess.", "Trabaja para Duquesa.", "Travaille pour Duchesse."),
            new CastRole(-1, "Duchess", "Duquesa", "Duchesse", "Camel. It was all her idea.", "Camella. Todo fue idea suya.", "Chamelle. L'idée venait d'elle.") { Tile = T.CAMEL },
            new CastRole(-1, "Zahir", "Zahir", "Zahir", "Bandit, retired. Some of it is really his.", "Bandido retirado. Algunas cosas son suyas.", "Bandit retraité. Une partie est bien à lui.") { Look = 0 },
            // the canyon and the Reed Sea
            new CastRole(N + 1, "Idris", "Idris", "Idris", "Counter of stars. Not a planet.", "Contador de estrellas. No es un planeta.", "Compteur d'étoiles. N'est pas une planète."),
            new CastRole(N, "Mother Ibis", "Madre Ibis", "Mère Ibis", "Kept a secret for eighty years, most of it.", "Guardó un secreto ochenta años. Casi entero.", "A gardé un secret quatre-vingts ans. Ou presque."),
            new CastRole(4, "Aunt Salma", "Tía Salma", "Tante Salma", "Soup, at your own risk.", "Sopa, por tu cuenta y riesgo.", "De la soupe, à vos risques et périls."),
            new CastRole(N + 3, "Naila", "Naila", "Naila", "Nets and blades. Careful with the swords.", "Redes y filos. Cuidado con las espadas.", "Filets et lames. Attention aux épées."),
            // the wilds
            new CastRole(7, "Bashir", "Bashir", "Bashir", "Smith. Has his grandmother's nose.", "Herrero. Tiene la nariz de su abuela.", "Forgeron. Il a le nez de sa grand-mère."),
            new CastRole(Actor.MothRow, "The moth", "La polilla", "La mite", "One wing mended. Doing well.", "Un ala remendada. Está muy bien.", "Une aile recousue. Elle va bien."),
            // Qamar
            new CastRole(Q, "Zaynab", "Zaynab", "Zaynab", "Weaver. Keeps the key, and now the flax.", "Tejedora. Guarda la llave, y ahora el lino.", "Tisserande. Garde la clé, et maintenant le lin."),
            new CastRole(Q + 2, "Master Layl", "Maestra Layl", "Maîtresse Layl", "Safa's sister. Disagrees with her.", "Hermana de Safa. No está de acuerdo con ella.", "Soeur de Safa. Pas d'accord avec elle."),
            new CastRole(Q + 1, "Nizar", "Nizar", "Nizar", "Yusuf's cousin. His prices are worse.", "Primo de Yusuf. Sus precios son peores.", "Cousin de Yusuf. Ses prix sont pires."),
            new CastRole(Q + 3, "The old man", "El viejo", "Le vieil homme", "Dreamed about a goat.", "Soñó con una cabra.", "A rêvé d'une chèvre."),
            new CastRole(Actor.LoomRow, "Halim", "Halim", "Halim", "Master weaver. He waited.", "Maestro tejedor. Esperó.", "Maître tisserand. Il a attendu."),
            // Marsa
            new CastRole(Actor.OneRow, "Number One", "Número Uno", "Numéro Un", "Held a door for nine hundred years. Has sat down.", "Sujetó una puerta novecientos años. Se ha sentado.", "A tenu une porte neuf cents ans. S'est assis."),
            new CastRole(Sea.Captain, "Hafsa", "Hafsa", "Hafsa", "Captain of the wall. Would like to be bored.", "Capitana de la muralla. Le gustaría aburrirse.", "Capitaine du mur. Aimerait s'ennuyer."),
            new CastRole(Sea.Fisher, "The fisherman", "El pescador", "Le pêcheur", "Early for the tide. By about a millennium.", "Llegó pronto a la marea. Un milenio antes.", "En avance sur la marée. D'un millénaire."),
            new CastRole(Sea.Fisher, "Daoud", "Daoud", "Daoud", "Ship's goods. Ships expected any day.", "Efectos navales. Barcos, cualquier día.", "Articles de marine. Navires attendus."),
            new CastRole(Sea.Keeper, "The well-keeper", "La pocera", "Gardienne du puits", "Knows what every well tastes of.", "Sabe a qué sabe cada pozo.", "Connaît le goût de chaque puits."),
        };

        static readonly CastRole[] Foes = {
            new CastRole(FoeKind.Jelly, "Mostly lemon.", "Sobre todo, limón.", "Surtout du citron."),
            new CastRole(FoeKind.Scorp, "Has a point.", "Va al grano, con la cola.", "Ne manque pas de piquant."),
            new CastRole(FoeKind.Jackal, "Likes to be thrown sticks. Or people.", "Le gusta que le tiren palos. O gente.", "Aime qu'on lui lance un bâton. Ou quelqu'un."),
            new CastRole(FoeKind.Batty, "Hung up on you.", "Te ve todo del revés.", "Vous voit à l'envers."),
            new CastRole(FoeKind.Cobra, "Loves music. Hates you.", "Ama la música. A ti, no.", "Aime la musique. Pas vous."),
            new CastRole(FoeKind.Wisp, "Somebody's candle, once.", "Fue la vela de alguien.", "Jadis, la bougie de quelqu'un."),
            new CastRole(FoeKind.Skel, "Came for the sword. Stayed.", "Vino a por la espada. Se quedó.", "Venu pour l'épée. Il est resté."),
            new CastRole(FoeKind.Mummy, "King of one small room.", "Rey de una sola sala.", "Roi d'une seule petite salle."),
            new CastRole(FoeKind.Golem, "Was a beach.", "Antes era una playa.", "Avant, c'était une plage."),
            new CastRole(FoeKind.EmberJelly, "The spicy one.", "La picante.", "La version piquante."),
            new CastRole(FoeKind.StoneScorp, "Same point, more weight.", "Lo mismo, con más peso.", "Pareil, en plus lourd."),
            new CastRole(FoeKind.Vulture, "Early for everything.", "Llega pronto a todo.", "Toujours en avance."),
            new CastRole(FoeKind.Scarab, "Collects. Won't say what.", "Colecciona. No dice qué.", "Collectionne. Quoi ? Mystère."),
            new CastRole(FoeKind.Spider, "Wound up on Mondays.", "Se le da cuerda los lunes.", "On la remonte le lundi."),
            new CastRole(FoeKind.Sentry, "Nobody told him to sit.", "Nadie le dijo que se sentara.", "On ne lui a pas dit de s'asseoir."),
            new CastRole(FoeKind.Toad, "All mouth.", "Todo boca.", "Une grande bouche, surtout."),
            new CastRole(FoeKind.BogCobra, "The cousin who learned to swim.", "La prima que aprendió a nadar.", "La cousine qui a appris à nager."),
            new CastRole(FoeKind.MarshWisp, "Knows the way. The wrong one.", "Conoce el camino. El malo.", "Connaît le chemin. Le mauvais."),
            new CastRole(FoeKind.Croc, "Do not feed.", "No darle de comer.", "Ne pas nourrir."),
            new CastRole(FoeKind.GoldSkel, "Rich, and it shows.", "Rico, y se le nota.", "Riche, et ça se voit."),
            new CastRole(FoeKind.Imp, "Hid your other sandal.", "Escondió tu otra sandalia.", "A caché votre autre sandale."),
            new CastRole(FoeKind.SandMummy, "Still waiting for dinner to be served.", "Aún espera que sirvan la cena.", "Attend toujours qu'on serve le dîner."),
            new CastRole(FoeKind.RedGolem, "Sunburn.", "Se quemó al sol.", "Un coup de soleil."),
            new CastRole(FoeKind.DuskWolf, "Tik waved. He waved back.", "Tik saludó. Él también.", "Tik lui a fait signe. Lui aussi."),
            new CastRole(FoeKind.GloomBat, "Reads poetry.", "Lee poesía.", "Lit de la poésie."),
            new CastRole(FoeKind.CinderWisp, "A bad temper, and nothing else.", "Mal genio, y nada más.", "Un mauvais caractère, et rien d'autre."),
            new CastRole(FoeKind.OreSpider, "Her webs hold up the mine.", "Su red sostiene la mina.", "Ses toiles tiennent la mine."),
            new CastRole(FoeKind.CoalGolem, "Warm-hearted.", "De corazón cálido.", "A le coeur chaud."),
            new CastRole(FoeKind.BrambleToad, "Nobody kisses this one.", "A este nadie lo besa.", "Celui-là, on ne l'embrasse pas."),
            new CastRole(FoeKind.MossGolem, "Sat down once, for a century.", "Se sentó una vez, un siglo.", "S'est assis une fois, cent ans."),
            new CastRole(FoeKind.Lantern, "Misses its post.", "Echa de menos su poste.", "Son poteau lui manque."),
            new CastRole(FoeKind.SaltScorp, "Goes well with everything.", "Va bien con todo.", "Va avec tout."),
            new CastRole(FoeKind.Mirage, "Wasn't there.", "No estaba ahí.", "N'était pas là."),
            new CastRole(FoeKind.SaltGolem, "Remembers the sea.", "Se acuerda del mar.", "Se souvient de la mer."),
            new CastRole(FoeKind.ClothMoth, "Ate your good coat.", "Se comió tu mejor abrigo.", "A mangé votre beau manteau."),
            new CastRole(FoeKind.LoomSpider, "Does the difficult corners.", "Hace las esquinas difíciles.", "Fait les coins difficiles."),
            new CastRole(FoeKind.RagKing, "Made of everything that was left.", "Hecho de todo lo que sobró.", "Fait de tout ce qui restait."),
            new CastRole(FoeKind.BrineHound, "Good at one trick. Biting.", "Sabe un solo truco: morder.", "Connaît un seul tour : mordre."),
            new CastRole(FoeKind.SaltCrab, "Will meet you halfway, sideways.", "Va a tu encuentro. De lado.", "Vient à votre rencontre. De côté."),
            new CastRole(FoeKind.Glare, "Has never blinked.", "No ha parpadeado nunca.", "N'a jamais cligné des yeux."),
            new CastRole(FoeKind.Drowned, "Still knows the chorus.", "Aún se sabe el estribillo.", "Se rappelle encore le refrain."),
            new CastRole(FoeKind.Lampfish, "Reads in bed.", "Lee en la cama.", "Lit au lit."),
            new CastRole(FoeKind.BrineJelly, "Jelly, but salted.", "Gelatina, pero salada.", "De la gelée, mais salée."),
            new CastRole(FoeKind.BlackEel, "Shocking.", "Da calambre.", "Tient tout le monde au courant."),
            new CastRole(FoeKind.AnchorGolem, "Very hard to move on from.", "Cuesta mucho moverlo.", "Difficile à faire bouger."),
            new CastRole(FoeKind.Goad, "Should have burned for one night.", "Debía arder solo una noche.", "Devait brûler une seule nuit."),
        };

        static readonly CastRole[] Guardians = {
            new CastRole(FoeKind.Orrery, "Keeper of the Star Seal. It has updated its count: no planets were visiting.",
                      "Guardián del Sello Estelar. Ha corregido la cuenta: no había planetas de visita.",
                      "Gardien du Sceau de l'Étoile. Décompte corrigé : aucune planète en visite."),
            new CastRole(FoeKind.Serpent, "Keeper of the Moon Seal. She was guarding you, not it.",
                      "Guardiana del Sello Lunar. Te guardaba a ti, no al sello.",
                      "Gardien du Sceau de la Lune. C'est vous qu'il gardait."),
            new CastRole(FoeKind.SunKing, "Asked for a day without evening. Has gone to bed at last.",
                      "Pidió un día sin tarde. Por fin se ha ido a la cama.",
                      "Il voulait un jour sans soir. Il est enfin allé se coucher."),
            new CastRole(FoeKind.Shade, "Lamp-eater, for one night. You have met him since.",
                      "Devoró una lámpara, una noche. Ya os conocéis.",
                      "Mangeuse de lampe, une nuit. Vous vous connaissez."),
            new CastRole(FoeKind.IronWarden, "Watched the mine for nine hundred years. End of shift.",
                      "Vigiló la mina novecientos años. Fin del turno.",
                      "A veillé sur la mine neuf cents ans. Fin du service."),
            new CastRole(FoeKind.OldRoot, "The oldest tree. HOLDS THE BRANCHES FOR YOU.",
                      "El árbol más viejo. TE SUJETA LAS RAMAS.",
                      "Le plus vieil arbre. RETIENT LES BRANCHES POUR VOUS."),
            new CastRole(FoeKind.LongVeil, "Nine hundred years of waiting. It was nearly spring.",
                      "Novecientos años de espera. Ya casi era primavera.",
                      "Neuf cents ans d'attente. C'était presque le printemps."),
            new CastRole(FoeKind.Weeper, "The last creature of the sea. Has gone out to look at the rain.",
                      "La última criatura del mar. Ha salido a ver llover.",
                      "La dernière créature de la mer. Est sortie voir la pluie."),
        };

        // ---- the show: act by act, a few at a time
        const int Acts = 4, Feet = 222, Walk = 56;      // Walk: frames to come on, and to go off
        static readonly int[] across = { 1, 3, 3, 2 };  // how many stand together
        // how long they stand there if nobody presses anything: the time to find each of them, and to read what is under them
        // (20 letters a second); so it is as long as the language needs
        const int Settle = 100, Look = 40, Letter = 3;
        int stay;
        static readonly int[] backdrop = { 4, 2, 0, 0 };        // the opening's pictures (Vignette.cs)
        static CastRole[] Act(int a) => a == 0 ? Heroes : a == 1 ? Friends : a == 2 ? Foes : Guardians;

        static string Heading(int a) =>
            a == 0 ? Tr("THE HEROES", "LOS HÉROES", "LES HÉROS") :
            a == 1 ? Tr("FRIENDS AND NEIGHBOURS", "AMIGOS Y VECINOS", "AMIS ET VOISINS") :
            a == 2 ? Tr("BEASTS OF THE LONG NIGHT", "BESTIAS DE LA LARGA NOCHE", "BÊTES DE LA LONGUE NUIT") :
                     Tr("THE GUARDIANS", "LOS GUARDIANES", "LES GARDIENS");

        int act, first, t;                      // the act, the first of those on stage, and since when
        int leaving = -1;                       // t when they began to walk off
        int shown;                              // how many have been on (the test counts them)
        bool over;
        readonly List<Actor> stage = new List<Actor>();
        readonly List<string> names = new List<string>();
        readonly List<string[]> words = new List<string[]>();

        public override void Enter()
        {
            VignetteScene.Pictures();
            if (!Synth.IsPlaying(Music.finale)) Synth.Play(Music.finale);
            Call();
        }

        int Here => Math.Min(across[act], Act(act).Length - first);

        /// Where number i of those on stage stands.
        int Spot(int i) => 640 * (2 * i + 1) / (2 * Here);

        /// Those whose turn it is, waiting in the wings.
        void Call()
        {
            stage.Clear(); names.Clear(); words.Clear();
            t = 0;
            leaving = -1;
            stay = Settle;
            for (int i = 0; i < Here; i++) {
                CastRole r = Act(act)[first + i];
                Actor a;
                if (r.Kind >= 0) a = new Foe((FoeKind)r.Kind, 0, 0, 0);
                else a = new Npc("cast", Math.Max(0, r.Row), 0, 0, Dir.Left) { Look = r.Look };
                a.Dir = Dir.Left;
                stage.Add(a);
                names.Add(r.Name);
                words.Add(Break(r.Word, Letters(act)));
                stay += Look + (r.Name.Length + r.Word.Length) * Letter;
                shown++;
            }
        }

        /// The letters in a line of the words under somebody.
        public static int Letters(int a) => a == 0 ? 46 : a == 3 ? 28 : 19;

        /// A text in lines of up to `width` letters.
        static string[] Break(string s, int width)
        {
            var to = new List<string>();
            while (s.Length > width) {
                int cut = width;
                while (cut > 0 && !Gap(s, cut)) cut--;
                if (cut == 0) break;
                to.Add(s.Substring(0, cut));
                s = s.Substring(cut + 1);
            }
            to.Add(s);
            return to.ToArray();
        }

#if T_CAST
        public static string Bowed;
#endif
        void Close()
        {
            if (over) return;
            over = true;
#if T_CAST
            // (the test goes on into the credits, which say it)
            Bowed = $"the cast has bowed: {shown} of {Heroes.Length + Friends.Length + Foes.Length + Guardians.Length}";
#endif
            Game.Go(new EndScene(), Game.Slow);
        }

        public override void Update()
        {
            t++;
            if (over) return;
#if T_AUTO
            Close();                            // the test player has seen them all
            return;
#endif
            if (In.IsPressed(Button.Start)) { Synth.Sfx(Music.cancel); Close(); return; }
            if (leaving < 0) {
                if (t > Walk + stay || (Pad.Ok && !Game.Fading)) leaving = t;
                return;
            }
            if (t - leaving < Walk) return;
            if (first + across[act] < Act(act).Length) { first += across[act]; Call(); }
            else if (act + 1 < Acts) Game.Blink(() => { act++; first = 0; Call(); });     // another backdrop
            else Close();                       // (`first` stays: the last ones are still drawn while the screen goes dark)
        }

        public override void Draw()
        {
            Video.SelectTexture(StoryTex);
            Video.SelectRegion(backdrop[act]);
            Video.SetDrawingScale(2, 2);
            Video.DrawRegionZoomedAt(0, 0);
            Video.FillRect(0, 0, 640, 360, act >= 2 ? 0x90180A10 : 0x70180A10);
            string head = Heading(act);
            Gfx.Window(320 - head.Length * 5 - 24, 6, head.Length * 10 + 48, 38);
            Gfx.Centered(320, 16, head, Gfx.GoldInk);
            Video.FillRect(0, Feet + 14, 640, 360 - Feet - 14, 0xC0180A10);

            int slide = leaving >= 0 ? -(t - leaving) * 680 / Walk : t < Walk ? (Walk - t) * 680 / Walk : 0;

            // a pool of light where each of them stands: dark hair and dark cloaks need it, against the night
            {
                float glow = leaving >= 0 ? 1 - Math.Min(1f, (t - leaving) * 3f / Walk) : Math.Clamp((t - Walk + 20) / 40f, 0, 1);
                int ink = (int)(glow * 255);
                if (ink > 0 && !over)
                    for (int i = 0; i < stage.Count; i++)
                        Gfx.Glow(Spot(i), Feet - (act == 0 || act == 3 ? 66 : 48), act == 0 || act == 3 ? 2.2f : 1.7f, Color.RGB(ink * 120 / 255, ink * 96 / 255, ink * 84 / 255));
            }

            // they come on from the right, and go off to the left
            for (int i = 0; i < stage.Count; i++) {
                int x = Spot(i) + slide;
                if (x > -110 && x < 750) Player(stage[i], Act(act)[first + i], x, slide != 0, i);
            }
            if (slide == 0) {
                for (int i = 0; i < stage.Count; i++) Words(i);
                string hint = Tr("A: next   START: credits", "A: más   START: créditos", "A : suite   START : crédits");
                Gfx.Text(630 - hint.Length * 10, 338, hint, Gfx.Dim);
            }
        }

        /// The name and the words under number i.
        void Words(int i)
        {
            string[] w = words[i];
            int x = Spot(i), y = Feet + 22;
            if (act == 0) {
                Gfx.Portrait(stage[i].Row == N + 2 ? 22 : stage[i].Row == Actor.ShadeRow ? 7 : stage[i].Row, 36, y);
                Gfx.Text(150, y, names[i], Gfx.GoldInk);
                for (int k = 0; k < w.Length; k++) Gfx.Text(150, y + 24 + k * 21, w[k]);
                return;
            }
            Gfx.Centered(x, y, names[i], Gfx.GoldInk);
            for (int k = 0; k < w.Length; k++) Gfx.Centered(x, y + 22 + k * 20, w[k], Gfx.Ink);
        }

        /// Somebody on stage, twice as large as on a map (a guardian is large enough).
        void Player(Actor a, CastRole r, int x, bool walking, int i)
        {
            int size = act == 3 && a is Foe f && f.IsBoss ? 1 : act == 0 ? 3 : 2;
            Gfx.UiZoom(r.Look >= 0 || r.Kind >= 0 && FoeInfo.Of[r.Kind].Sheet != Sheet.Small ? Gfx.BigShadow : Gfx.Shadow, x, Feet - 2 * size, size, size);
            if (r.Tile >= 0) {
                Video.SelectTexture(TilesTex);
                Video.SetDrawingScale(2, 2);
                for (int k = 0; k < 4; k++) {
                    Video.SelectRegion(r.Tile + k / 2 * 32 + k % 2);
                    Video.DrawRegionZoomedAt(x - 64 + k % 2 * 64, Feet - 120 + k / 2 * 64);
                }
                return;
            }
            // on foot; then a look at the house, and a cheer, each in turn
            if (walking) { a.Dir = Dir.Left; a.Steps = t; a.Pose = -1; }
            else {
                a.Dir = Dir.Down;
                a.Steps = 0;
                int beat = t - Walk - 40 - i * 24;
                a.Pose = !(a is Foe) && beat >= 0 && beat % 150 < 40 ? Actor.Cheer : a is Foe && beat >= 0 && beat % 110 < 22 ? Actor.Attack : -1;
            }
            Gfx.Size = size;
            a.Portray(x, Feet);
            Gfx.Size = 1;
        }
    }
}
