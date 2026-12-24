// Qamar.cs -- the wick (the second act goes on): south of Bashir's yard the salt road leads over the Salt to Qamar, the town of the
// weavers, where it has never been day. The wick of the Great Lamp was woven there, of lampflax, by Halim, who waited for Samira.
// His loom never stopped: the House of Looms is full of cloth that walks, and blades do nothing to it. Rafi has to walk all three
// roads in there: a Magician turns the spools that weave bridges of light, a Fighter cuts the knots, a Saint mends a hurt moth. At the
// end he spins the wick himself, for the dead cannot make new things. Then home to Noor. The oil comes next (Sea.cs).
using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public static class Qamar
    {
        const int PRafi = 0, PNoor = 1, PTik = 2, PElder = 3, PSamira = 22;
        public const int Weaver = Actor.QamarRows, Merchant = Actor.QamarRows + 1, Layl = Actor.QamarRows + 2, OldMan = Actor.QamarRows + 3;

        static int Rafi(string en, string es, string fr) => Dialog.Say("RAFI", PRafi, Tr(en, es, fr));
        static int Noor(string en, string es, string fr) => Dialog.Say("NOOR", PNoor, Tr(en, es, fr));
        static int Tik(string en, string es, string fr) => Party.Is(Flag.TikStays) ? 0 : Dialog.Say("TIK", PTik, Tr(en, es, fr));
        static int Elder(string en, string es, string fr) => Dialog.Say(Tr("ELDER", "ANCIANO", "ANCIEN"), PElder, Tr(en, es, fr));
        static int Samira(string en, string es, string fr) => Dialog.Say("SAMIRA", PSamira, Tr(en, es, fr));
        static int Zaynab(string en, string es, string fr) => Dialog.Say("ZAYNAB", -1, Tr(en, es, fr));
        static int LaylSays(string en, string es, string fr) => Dialog.Say(Tr("MASTER LAYL", "MAESTRA LAYL", "MAÎTRESSE LAYL"), -1, Tr(en, es, fr));
        static int Veil(string en, string es, string fr) => Dialog.Say(Tr("THE LONG VEIL", "EL VELO LARGO", "LE LONG VOILE"), -1, Tr(en, es, fr));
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

        // ---- on the way
        public static IEnumerator<int> SaltSeen()
        {
            Party.Set(Flag.SeenSalt);
            yield return Wait.Fade;
            yield return Rafi("Is that snow?", "¿Eso es nieve?", "C'est de la neige ?");
            yield return Samira("Salt. There was a sea here once. It left before I was born, and it didn't say goodbye.", "Sal. Aquí hubo un mar. Se fue antes de que yo naciera, y sin despedirse.",
                                "Du sel. Il y avait une mer, ici, autrefois. Elle est partie avant ma naissance, sans dire au revoir.");
            yield return Tik("Tik will not lick it. ...Tik has licked it.", "Tik no la va a lamer. ...Tik la ha lamido.", "Tik ne le léchera pas. ...Tik l'a léché.");
        }

        public static IEnumerator<int> QamarSeen()
        {
            Party.Set(Flag.SeenQamar);
            yield return Wait.Fade;
            yield return Rafi("It's lit. The whole town is lit! But the Lamp's out.", "Está iluminado. ¡Todo el pueblo está iluminado! Pero la Lámpara está apagada.",
                              "C'est éclairé. Toute la ville est éclairée ! Pourtant la Lampe est éteinte.");
            yield return Samira("Qamar never had our light. It's always been night here. They're rather proud of it.", "A Qamar nunca le llegó nuestra luz. Aquí siempre ha sido de noche. Están bastante orgullosos.",
                                "Qamar n'a jamais eu notre lumière. Ici, il a toujours fait nuit. Ils en sont plutôt fiers.");
            yield return Tik("Samira is holding Tik's hand very tight.", "Samira le aprieta mucho la mano a Tik.", "Samira serre très fort la main de Tik.");
            yield return Samira("Am I? ...It's nothing, dear. It's just that it hasn't changed.", "¿Sí? ...No es nada, cielo. Es que no ha cambiado.",
                                "Ah oui ? ...Ce n'est rien, mon grand. C'est juste que rien n'a changé.");
        }

        // ---- the town
        public static IEnumerator<int> Town(Field f, Npc n)
        {
            bool free = Party.Is(Flag.VeilBeaten);
            switch (n.Id) {
            case "zaynab":
                if (!Party.Is(Flag.MetZaynab)) {
                    n.Show(0);
                    yield return 30;
                    yield return Zaynab("Mind the flax beds! Not that there's any flax in them.", "¡Cuidado con los bancales de lino! No es que quede lino en ellos.",
                                        "Attention aux carrés de lin ! Enfin, ce n'est pas qu'il y pousse du lin.");
                    yield return Rafi("We need lampflax. For a wick. A big one.", "Necesitamos lino de lámpara. Para una mecha. Una grande.",
                                      "Il nous faut du lin de lampe. Pour une mèche. Une grande.");
                    yield return Zaynab("Don't we all. It only grows by a loom that's at peace, and ours hasn't been at peace since before anybody's grandmother. The House of Looms shut its doors, and it weaves all on its own in there.", "Como todos. Solo crece junto a un telar en paz, y el nuestro no lo está desde antes de la abuela de nadie. La Casa de los Telares cerró sus puertas, y teje sola ahí dentro.",
                                        "Et à nous donc. Il ne pousse que près d'un métier en paix, et le nôtre ne l'est plus depuis bien avant nos grands-mères à tous. La Maison des Métiers a fermé ses portes, et là-dedans, ça tisse tout seul.");
                    yield return Zaynab("It was Halim's loom. He wove the wick of the Great Lamp for a lampwright with cold hands and a big laugh. She said she'd be back in the spring.", "Era el telar de Halim. Tejió la mecha de la Gran Lámpara para una lamparera de manos frías y risa grande. Ella dijo que volvería en primavera.",
                                        "C'était le métier de Halim. Il a tissé la mèche de la Grande Lampe pour une lampiste aux mains froides et au grand rire. Elle avait dit qu'elle reviendrait au printemps.");
                    yield return 40;
                    yield return Tik("Samira has a big laugh.", "Samira tiene una risa grande.", "Samira a un grand rire.");
                    yield return Samira("...The Lamp took longer than we thought. And then I died. I did mean to write.", "...La Lámpara nos llevó más de lo previsto. Y luego me morí. Pensaba escribirle, de verdad.",
                                        "...La Lampe a pris plus de temps que prévu. Et puis je suis morte. Je comptais bien écrire.");
                    yield return Zaynab("Ah. Then you'd better go in, my dear. He never stopped weaving, you see. He's long gone, but the waiting went on without him.", "Ah. Entonces más vale que entres, querida. Él nunca dejó de tejer, ¿sabes? Hace mucho que se fue, pero la espera siguió sin él.",
                                        "Ah. Alors vous feriez mieux d'entrer, ma chère. Il n'a jamais cessé de tisser, voyez-vous. Il est parti depuis longtemps, mais l'attente a continué sans lui.");
                    yield return Zaynab("Swords are no good in there. You cut the cloth, and it closes. It takes magic. The old weavers walked all three roads, and the house asks for all three. Talk to Master Layl at the guild.", "Ahí dentro las espadas no sirven. Cortas la tela y se cierra. Hace falta magia. Los viejos tejedores seguían los tres caminos, y la casa los pide todos. Habla con la maestra Layl, en el gremio.",
                                        "Les épées ne valent rien, là-dedans. On coupe la toile, et elle se referme. Il faut de la magie. Les vieux tisserands suivaient les trois voies, et la maison demande les trois. Parlez à Maîtresse Layl, à la guilde.");
                    Party.Set(Flag.MetZaynab);
                    Synth.Sfx(Music.unlock);
                    yield return Tell("Zaynab gives you the key to the House of Looms, at the north end of the square.", "Zaynab os da la llave de la Casa de los Telares, al norte de la plaza.",
                                      "Zaynab vous donne la clé de la Maison des Métiers, au nord de la place.");
                    break;
                }
                yield return Party.Is(Flag.Wick) ? Zaynab("Look at it! Blue as far as the wall. My grandmother told me it smelled of rain. She'd only heard it from hers.", "¡Míralo! Azul hasta el muro. Mi abuela me decía que olía a lluvia. A ella se lo había contado la suya.",
                                                          "Regardez ça ! Du bleu jusqu'au mur. Ma grand-mère disait que ça sentait la pluie. Elle le tenait seulement de la sienne.") :
                    free ? Zaynab("It's gone quiet in there. I haven't heard quiet since I was born. Is it always this loud?", "Ahí dentro ya no se oye nada. No había oído el silencio en mi vida. ¿Siempre hace tanto ruido?",
                                  "C'est silencieux, là-dedans. Je n'avais jamais entendu le silence de ma vie. C'est toujours aussi bruyant ?") :
                    Zaynab("The spools want a magician. The knots want somebody strong. And if you meet anything that's hurt in there, be kind. It's a house, not a battlefield.", "Los carretes quieren un mago. Los nudos, a alguien fuerte. Y si veis algo herido ahí dentro, sed amables. Es una casa, no un campo de batalla.",
                           "Les bobines veulent un mage. Les noeuds veulent quelqu'un de fort. Et si vous croisez quelqu'un de blessé, soyez gentils. C'est une maison, pas un champ de bataille.");
                break;
            case "kid":
                yield return Dialog.Say(Tr("KID", "NIÑA", "ENFANT"), -1, Tr("Is it true that where you live the sky turns BLUE? And nobody runs away?", "¿Es verdad que donde vives el cielo se pone AZUL? ¿Y nadie sale corriendo?",
                                                            "C'est vrai que chez vous, le ciel devient BLEU ? Et que personne ne s'enfuit ?"));
                n.Show(1);
                break;
            case "guard":
                yield return Dialog.Say(Tr("GATEKEEPER", "PORTERO", "PORTIÈRE"), -1, Party.Is(Flag.Wick) ? Tr("The moths have stopped coming out at night. Which is always. I might get some sleep, whenever that is.", "Las polillas ya no salen de noche. O sea, nunca. A lo mejor duermo un poco, cuando toque.",
                                                            "Les mites ne sortent plus la nuit. C'est-à-dire jamais. Je vais peut-être dormir un peu, si je trouve quand.") :
                    Tr("Welcome to Qamar. It's midnight. It's always midnight. Shops are open.", "Bienvenidos a Qamar. Es medianoche. Siempre es medianoche. Las tiendas están abiertas.",
                       "Bienvenue à Qamar. Il est minuit. Il est toujours minuit. Les boutiques sont ouvertes."));
                break;
            case "oldman":
                yield return Dialog.Say(Tr("OLD MAN", "VIEJO", "VIEIL HOMME"), -1, free ? Tr("I dreamed last night! About a goat. It wasn't a very good dream, but it was mine.", "¡Anoche soñé! Con una cabra. No fue un gran sueño, pero era mío.",
                                                            "J'ai rêvé, la nuit dernière ! D'une chèvre. Ce n'était pas un très bon rêve, mais il était à moi.") :
                    Tr("Nobody dreams in Qamar. We used to. I think the loom ran out of flax, and started on whatever it could reach.", "En Qamar nadie sueña. Antes sí. Creo que al telar se le acabó el lino, y siguió con lo que tenía a mano.",
                       "Personne ne rêve, à Qamar. Avant, si. Je crois que le métier a manqué de lin, et qu'il s'est servi de ce qu'il avait à portée."));
                break;
            case "weaver":
                yield return Dialog.Say(Tr("WEAVER", "TEJEDORA", "TISSERANDE"), -1, free ? Tr("They say he's finally finished it. I'd like to see that cloth. I'd like to see anybody finish anything.", "Dicen que por fin la terminó. Me gustaría ver esa tela. Me gustaría ver a alguien terminar algo.",
                                                            "On dit qu'il l'a enfin terminée. J'aimerais voir cette toile. J'aimerais voir quelqu'un terminer quelque chose.") :
                    Tr("Fire's what they mind, the cloth things. Fire, and a bit of lightning. We don't keep either near the wool.", "A las cosas de tela les molesta el fuego. El fuego, y algún rayo. Nosotros no tenemos ni lo uno ni lo otro cerca de la lana.",
                       "C'est le feu qu'elles craignent, les choses en toile. Le feu, et un peu la foudre. On ne garde ni l'un ni l'autre près de la laine."));
                break;
            }
        }

        public static IEnumerator<int> MasterLayl(Field f)
        {
            if (!Party.Is(Flag.MetLayl)) {
                Party.Set(Flag.MetLayl);
                yield return LaylSays("You've met my sister Safa. I can tell. You're standing with your weight on the wrong foot.", "Conoces a mi hermana Safa. Se te nota. Cargas el peso en el pie equivocado.",
                                      "Tu as rencontré ma soeur Safa. Ça se voit. Tu te tiens sur le mauvais pied.");
                yield return LaylSays("She'll have told you to pick a road and be happy. Nonsense. You've got three. The House of Looms was built by people who knew that.", "Te habrá dicho que elijas un camino y seas feliz. Tonterías. Tienes tres. La Casa de los Telares la hizo gente que lo sabía.",
                                      "Elle t'a sûrement dit de choisir une voie et d'être heureux. Sottises. Tu en as trois. La Maison des Métiers a été bâtie par des gens qui le savaient.");
                yield return LaylSays("A MAGICIAN's spark turns the spools, and they weave you a bridge. A FIGHTER cuts knots that a magician only tickles. And a SAINT... well. You'll know when.", "La chispa de un MAGO hace girar los carretes, y ellos te tejen un puente. Un LUCHADOR corta nudos que a un mago solo le hacen cosquillas. Y un SANTO... bueno. Ya sabrás cuándo.",
                                      "L'étincelle d'un MAGE fait tourner les bobines, et elles te tissent un pont. Un GUERRIER tranche les noeuds qu'un mage chatouille à peine. Et un SAINT... eh bien. Tu sauras quand.");
                yield return LaylSays("There are road stones in there. Touch one, and change as often as you please. In a fight, be the magician. You can't stab a curtain.", "Ahí dentro hay piedras de los caminos. Toca una y cambia cuanto quieras. En combate, sé el mago. A una cortina no se la apuñala.",
                                      "Il y a des pierres de voie, là-dedans. Touches-en une, et change autant que tu veux. Au combat, sois mage. On ne poignarde pas un rideau.");
            }
            IEnumerator<int> road = Story.ChooseRoad(f, Tr("MASTER LAYL", "MAESTRA LAYL", "MAÎTRESSE LAYL"), -1, Tr("Suit yourself. Weight on the other foot.", "Como quieras. El peso, en el otro pie.", "Comme tu voudras. L'autre pied, le poids."));
            while (road.MoveNext()) yield return road.Current;
        }

        public static IEnumerator<int> Nizar(Field f)
        {
            yield return Dialog.Ask("NIZAR", -1, Tr("Moonthread, silver, good dark steel. You won't find better, because there isn't any.", "Hilo de luna, plata, buen acero oscuro. No encontraréis nada mejor, porque no lo hay.",
                                                    "Fil de lune, argent, bon acier sombre. Vous ne trouverez pas mieux, parce qu'il n'y en a pas."), Tr("Show me", "A ver", "Montrez-moi"), Tr("Goodbye", "Adiós", "Au revoir"));
            if (Dialog.Picked == 0) {
                Game.Current = new ShopMenu(f, f.Map.Title, Items.QamarTier);
                yield return 2;
                yield return Dialog.Say("NIZAR", -1, Tr("Tell my cousin Yusuf that his prices are a crime. Then tell him mine.", "Dile a mi primo Yusuf que sus precios son un crimen. Y luego dile los míos.",
                                                        "Dites à mon cousin Yusuf que ses prix sont un crime. Ensuite, dites-lui les miens."));
            }
        }

        // ---- the House of Looms
        public static IEnumerator<int> LoomSeen()
        {
            Party.Set(Flag.SeenLoom);
            yield return Wait.Fade;
            yield return Rafi("Listen. Something's knocking.", "Escuchad. Algo golpea.", "Écoutez. Quelque chose cogne.");
            yield return Samira("The shuttle. Left, right, left. He used to hum along with it.", "La lanzadera. Izquierda, derecha, izquierda. Él tarareaba al compás.",
                                "La navette. Gauche, droite, gauche. Il fredonnait en même temps.");
            yield return Tik("Tik sees a stone with three colours. Tik likes the red one.", "Tik ve una piedra de tres colores. A Tik le gusta el rojo.",
                             "Tik voit une pierre à trois couleurs. Tik aime la rouge.");
        }

        public static IEnumerator<int> RoadStone(Field f)
        {
            f.Burst(Gfx.Heal, 4, f.Player.X, f.Player.Y - 6, 8);
            Synth.Sfx(Music.light);
            yield return 16;
            IEnumerator<int> road = Story.ChooseRoad(f, null, -1, null);
            while (road.MoveNext()) yield return road.Current;
        }

        public static IEnumerator<int> Knot(Field f, Prop p)
        {
            if (Party.Class != Role.Fighter) {
                Synth.Sfx(Music.hit);
                yield return Tell("Cords as thick as your arm, pulled tight. Your blade only frets at them. This wants a FIGHTER's shoulder.", "Cuerdas gruesas como un brazo, bien tensas. Tu hoja apenas las roza. Esto pide el hombro de un LUCHADOR.",
                                  "Des cordes grosses comme le bras, tendues à craquer. Votre lame ne fait que les effilocher. Il faut l'épaule d'un GUERRIER.");
                yield break;
            }
            float x = p.X * 32 + 16, y = p.Y * 32 + 28;
            for (int i = 0; i < 2; i++) {
                f.Player.Pose = Actor.Attack + (f.Player.Dir == Dir.Down ? 0 : f.Player.Dir == Dir.Up ? 1 : f.Player.Dir);
                Synth.Sfx(i == 0 ? Music.slash : Music.crit);
                f.Shake = 5;
                yield return 10;
                f.Player.Pose = -1;
                yield return 6;
            }
            f.Map.Remove(p);
            f.Burst(Gfx.Smoke, 4, x, y, 4).Tint = 0xFFFFD0C8;
            yield return 6;
        }

        /// The hurt moth on the second floor: a Saint can mend it. It shows its thanks.
        public static IEnumerator<int> Moth(Field f, Npc n)
        {
            if (Party.Class != Role.Saint) {
                yield return Tell("A moth of pale cloth, with one wing torn from edge to edge. It's shivering, right across the way. It doesn't try to bite.", "Una polilla de tela pálida, con un ala rasgada de punta a punta. Tiembla en mitad del paso. No intenta morder.",
                                  "Une mite de toile pâle, une aile déchirée d'un bord à l'autre. Elle tremble, en travers du chemin. Elle n'essaie pas de mordre.");
                yield return Party.Class == Role.Fighter ? Rafi("I'm not going to step over it. It needs somebody gentler than me. A SAINT.", "No voy a pasarle por encima. Necesita a alguien más delicado que yo. Un SANTO.",
                                                            "Je ne vais pas l'enjamber. Il lui faut quelqu'un de plus doux que moi. Un SAINT.") :
                    Rafi("Sparks won't help it. It needs a SAINT.", "Las chispas no la ayudarán. Necesita un SANTO.",
                         "Les étincelles ne l'aideront pas. Il lui faut un SAINT.");
                yield break;
            }
            yield return Rafi("Easy. Easy, now. Hold still.", "Tranquila. Ya está. Quieta.", "Doucement. Tout doux. Ne bouge pas.");
            f.Player.Pose = Actor.Cast;
            Synth.Sfx(Music.heal);
            for (int i = 0; i < 3; i++) { f.Burst(Gfx.Heal, 4, n.X, n.Y, 8 + i); yield return 22; }
            f.Player.Pose = -1;
            Party.Set(Flag.MothHealed);
            n.Show(2);
            yield return 40;
            for (int i = 0; i < 40; i++) { n.Z += 5; n.X += i % 16 < 8 ? 2 : -2; yield return 0; }
            f.Map.Npcs.Remove(n);
            yield return Tik("Tik saw. That was the bravest thing today.", "Tik lo ha visto. Eso ha sido lo más valiente de hoy.",
                             "Tik a vu. C'était la chose la plus brave de la journée.");
            foreach (Hero h in Party.All) { h.MaxHp += 10; h.Hp += 10; h.MaxMp += 4; h.Mp += 4; }
            Synth.Sfx(Music.levelup);
            yield return Tell("Something warm stays in your hands. Everyone's HP goes up by 10 and MP by 4, for good.", "Algo tibio se os queda en las manos. Los PV de todos suben 10 y los PM 4, para siempre.",
                              "Quelque chose de chaud reste entre vos mains. Chacun gagne 10 PV et 4 PM, pour toujours.");
        }

        public static IEnumerator<int> LoomSays()
        {
            yield return Party.Is(Flag.VeilBeaten) ? Tell("The loom stands still, with the shuttle halfway across.", "El telar está quieto, con la lanzadera a medio camino.", "Le métier est immobile, la navette à mi-chemin.") :
                Tell("Nobody sits at it, and it weaves. Left, right, left. The cloth comes off the end, folds itself into wings, and leaves.", "Nadie se sienta a él, y teje. Izquierda, derecha, izquierda. La tela sale por el extremo, se pliega en alas y se va.",
                     "Personne n'y est assis, et il tisse. Gauche, droite, gauche. La toile sort au bout, se plie en forme d'ailes, et s'en va.");
        }

        // ---- the Long Veil
        public static IEnumerator<int> VeilWakes(Field f, Foe veil)
        {
            Synth.StopMusic();
            f.LookUp = 160;                     // all of it, wings and loom
            f.Shake = 12;
            Synth.Sfx(Music.switchon);
            yield return 50;
            yield return Veil("NOT YET. IT ISN'T FINISHED. SHE SAID SPRING.", "AÚN NO. NO ESTÁ TERMINADO. ELLA DIJO QUE EN PRIMAVERA.",
                              "PAS ENCORE. CE N'EST PAS FINI. ELLE A DIT AU PRINTEMPS.");
            yield return Samira("Oh, Halim. That's my wedding veil. It was going to be my wedding veil.", "Ay, Halim. Es mi velo de novia. Iba a ser mi velo de novia.",
                                "Oh, Halim. C'est mon voile de mariée. Ç'aurait été mon voile de mariée.");
            yield return Veil("IT HAS TO BE LONG. AS LONG AS IT TAKES. NOBODY MAY CUT IT.", "TIENE QUE SER LARGO. TAN LARGO COMO HAGA FALTA. NADIE PUEDE CORTARLO.",
                              "IL DOIT ÊTRE LONG. AUSSI LONG QU'IL FAUDRA. PERSONNE N'A LE DROIT DE LE COUPER.");
            yield return Samira("It isn't him, dears. It's only his waiting. Let's help it stop.", "No es él, cielos. Es solo su espera. Vamos a ayudarla a parar.",
                                "Ce n'est pas lui, mes petits. Ce n'est que son attente. Aidons-la à s'arrêter.");
            f.LookUp = 0;
            f.StartFight(veil.Pack, false);
        }

        public static IEnumerator<int> VeilFalls(Field f)
        {
            Synth.StopMusic();
            yield return 30;
            Actor s = Walker(f, Act2.SamiraRow);
            Npc loom = Find(f, "loom");
            s.WalkTo(loom.X, loom.Y + 44, 1.5f);
            yield return Wait.Walk;
            s.Dir = Dir.Up;
            for (int i = 0; i < 5; i++) { f.Burst(Gfx.Heal, 4, loom.X + (i - 2) * 22, loom.Y - 30 - i % 2 * 16, 9).Tint = 0xFFFFD0C8; yield return 8; }
            yield return Veil("...samira?", "...¿samira?", "...samira ?");
            yield return Samira("I'm late. I know. I'm so very late.", "Llego tarde. Lo sé. Llego tardísimo.", "Je suis en retard. Je sais. Tellement en retard.");
            yield return 40;
            yield return Veil("is it spring?", "¿es primavera?", "c'est le printemps ?");
            yield return Samira("Near enough, my love. You can put it down now.", "Casi, amor mío. Ya puedes dejarlo.",
                                "Presque, mon amour. Tu peux le poser, maintenant.");
            Synth.Sfx(Music.light);
            for (int i = 0; i < 8; i++) { f.Burst(Gfx.Heal, 4, loom.X + Game.Roll(120) - 60, loom.Y - Game.Roll(80), 10).Tint = 0xFFFFE8E0; yield return 7; }
            Party.Set(Flag.VeilBeaten);
            Party.RestAll();
            yield return 40;
            f.PlayMusic();
            yield return Tell("The veil comes undone, all nine hundred years of it. One thread is left on the loom, and it's blue: lampflax, the last there is.", "El velo se deshace, con sus novecientos años. En el telar queda un solo hilo, y es azul: lino de lámpara, el último que hay.",
                              "Le voile se défait, avec ses neuf cents ans. Un seul fil reste sur le métier, et il est bleu : du lin de lampe, le dernier qui soit.");
            yield return Rafi("Can you make a wick out of that?", "¿Puedes hacer una mecha con eso?", "Tu peux en faire une mèche ?");
            yield return Samira("No. I've tried, you know, since I died. A song, a cake. Dead hands can mend things, but nothing new comes out of them.", "No. Lo he intentado, ¿sabes?, desde que me morí. Una canción, un pastel. Las manos muertas saben arreglar, pero no les sale nada nuevo.",
                                "Non. J'ai essayé, tu sais, depuis ma mort. Une chanson, un gâteau. Des mains mortes peuvent réparer, mais rien de neuf n'en sort.");
            yield return Samira("It has to be you. You'll need light for the other two strands, and only a MAGICIAN spins light. Three spools, in the right order. The verse is on the stone.", "Tienes que ser tú. Te hará falta luz para las otras dos hebras, y solo un MAGO hila luz. Tres carretes, en su orden. El verso está en la piedra.",
                                "C'est à toi de le faire. Il te faudra de la lumière pour les deux autres brins, et seul un MAGE file la lumière. Trois bobines, dans le bon ordre. Les vers sont sur la pierre.");
            s.WalkTo(f.Player.X, f.Player.Y, 3);
            yield return Wait.Walk;
            f.FillTrail();
        }

        /// The three spools turn: Rafi spins the wick.
        public static IEnumerator<int> Spin(Field f)
        {
            Npc loom = Find(f, "loom");
            yield return 20;
            f.Player.WalkTo(loom.X, loom.Y + 44, 2);
            yield return Wait.Walk;
            f.Player.Dir = Dir.Up;
            f.Player.Pose = Actor.Cast;
            Synth.StopMusic();
            yield return Samira("Over, and under. Don't look at your hands. Look at where it's going.", "Por encima y por debajo. No te mires las manos. Mira adónde va.",
                                "Dessus, dessous. Ne regarde pas tes mains. Regarde où ça va.");
            for (int i = 0; i < 36; i++) {
                foreach (Lamp l in f.Map.Lamps) {
                    float p = i % 12 / 12f, x = l.X * 32 + 16, y = l.Y * 32 + 10;
                    f.Burst(Gfx.Ember, 2, x + (loom.X - x) * p, y + (loom.Y - 40 - y) * p, 3).Tint = 0xFFFFE0A0;
                }
                if (i % 6 == 0) Synth.Sfx(i % 12 == 0 ? Music.step : Music.cursor);
                yield return 4;
            }
            Synth.Sfx(Music.secret);
            for (int i = 0; i < 4; i++) f.Burst(Gfx.Heal, 4, loom.X + (i - 1.5f) * 20, loom.Y - 30, 7 + i);
            yield return 40;
            f.Player.Pose = -1;
            yield return Rafi("It's humming!", "¡Está tarareando!", "Elle fredonne !");
            yield return Samira("...That's his tune. That's the one he hummed.", "...Es su melodía. La que él tarareaba.", "...C'est son air. C'est celui qu'il fredonnait.");
            IEnumerator<int> got = Quest.GetTool(f, Flag.Wick);
            while (got.MoveNext()) yield return got.Current;
            Party.RestAll();
            yield return Tik("Samira is crying. Ghosts can cry. Tik did not know.", "Samira está llorando. Los fantasmas pueden llorar. Tik no lo sabía.",
                             "Samira pleure. Les fantômes peuvent pleurer. Tik ne savait pas.");
            yield return Samira("Only when something's finished, dear. Come on. Let's take it home.", "Solo cuando algo se termina, cielo. Venga. Vamos a llevarla a casa.",
                                "Seulement quand quelque chose est fini, mon grand. Venez. Ramenons-la à la maison.");
            f.FillTrail();
#if T_SPIN
            Debug.Stop($"the wick is spun: {Party.Is(Flag.Wick)}, next {Quest.Hint()}");
#endif
        }

        // ---- home: the second of the three
        public static IEnumerator<int> WickHome(Field f, Town town)
        {
            Npc noor = Find(f, "noor"), elder = Find(f, "elder");
            noor.Face(f.Player);
            noor.Show(0);
            yield return 40;
            yield return Noor("Is that humming? Is the WICK humming?", "¿Eso que tararea...? ¿Es la MECHA?",
                              "C'est un fredonnement ? C'est la MÈCHE qui fredonne ?");
            f.Player.WalkTo(town.LampX * 32 + 48, 10 * 32 + 12, 2);
            yield return Wait.Walk;
            f.Player.Dir = Dir.Up;
            f.FillTrail();
            f.LookUp = 200;
            yield return Rafi("I made it. Me! Out of light!", "La he hecho yo. ¡Yo! ¡Con luz!", "Je l'ai faite. Moi ! Avec de la lumière !");
            yield return Noor("You can't even darn a sock.", "Pero si no sabes ni zurcir un calcetín.", "Tu ne sais même pas repriser une chaussette.");
            float lx = town.FlameX, ly = town.FlameY;
            for (int i = 0; i < 40; i++) {
                float p = i / 40f;
                f.Burst(Gfx.Ember, 2, f.Player.X + (lx - f.Player.X) * p, f.Player.Y - 40 + (ly - f.Player.Y + 40) * p - (float)Math.Sin(p * 3.14) * 40, 2).Tint = 0xFFFFE0A0;
                yield return 2;
            }
            Synth.Sfx(Music.light);
            for (int i = 0; i < 8; i++) { f.Burst(Gfx.Fire, 4, lx, ly - 4, 5).Scale = 0.8f + i * 0.12f; yield return 10; }
            Party.Set(Flag.WickHome);
            town.Glow();
            yield return 40;
            yield return Tell("The ember climbs the wick, and stands up. It's a flame: a small one, no bigger than a hand. But it's standing.", "La brasa sube por la mecha y se pone en pie. Es una llama pequeña, no mayor que una mano. Pero está en pie.",
                              "La braise grimpe à la mèche, et se dresse. C'est une flamme : toute petite, pas plus haute qu'une main. Mais elle tient debout.");
            f.LookUp = 0;
            elder.Face(f.Player);
            yield return Elder("I can see the inn! I can see... goodness, we do need to paint the inn.", "¡Veo la posada! Veo... madre mía, hay que pintar esa posada.",
                               "Je vois l'auberge ! Je vois... mon Dieu, il faudrait vraiment repeindre l'auberge.");
            yield return Noor("It won't last, though, will it? It's eating the kindling. It needs oil, and the jars were nearly empty before any of this.", "Pero no durará, ¿verdad? Se está comiendo las astillas. Necesita aceite, y las tinajas ya estaban casi vacías antes de todo esto.",
                              "Mais ça ne va pas durer, hein ? Elle mange le petit bois. Il lui faut de l'huile, et les jarres étaient presque vides bien avant tout ça.");
            yield return Elder("My father told me never to mention the jars.", "Mi padre me dijo que nunca hablara de las tinajas.", "Mon père m'a dit de ne jamais parler des jarres.");
            yield return Samira("Yes. Well. Would you all sit down, please?", "Sí. Bueno. ¿Os importaría sentaros?", "Oui. Bon. Vous voulez bien vous asseoir, tous ?");
            yield return 30;
            foreach (Actor a in f.Walkers) if (a.Row != Act2.SamiraRow) a.Pose = Actor.Down;
            Synth.Sfx(Music.poof);
            yield return 30;
            yield return Tik("Tik is sitting. This is as sitting as Tik gets.", "Tik está sentado. Más sentado que esto, Tik no puede.",
                             "Tik est assis. Tik ne peut pas être plus assis que ça.");
            yield return Samira("Oil for a Great Lamp doesn't come from anywhere light can go. We fetched it ourselves once. Once.", "El aceite de una Gran Lámpara sale de donde la luz no llega. Nosotros fuimos a buscarlo una vez. Una.",
                                "L'huile d'une Grande Lampe vient d'un endroit où la lumière ne va pas. Nous y sommes allés nous-mêmes une fois. Une seule.");
            yield return 30;
            yield return Samira("Then we made someone else do it, until there was enough for nine hundred years. And then we locked him up, so he wouldn't tell.", "Después mandamos a otro, hasta tener para novecientos años. Y luego lo encerramos, para que no lo contara.",
                                "Puis nous y avons envoyé quelqu'un, jusqu'à en avoir pour neuf cents ans. Et nous l'avons enfermé, pour qu'il ne dise rien.");
            yield return Rafi("Locked who up?", "¿A quién encerrasteis?", "Enfermé qui ?");
            yield return Samira("You've met him, dear. Big fellow. Smoky. You left him a lamp.", "Ya lo conoces, cielo. Grandote. De humo. Le dejaste una lamparita.",
                                "Tu l'as rencontré, mon petit. Un grand gaillard. Plein de fumée. Vous lui avez laissé une lampe.");
            yield return Noor("The Shade. You said you locked it up because you were ashamed.", "La Sombra. Dijiste que la encerrasteis por vergüenza.",
                              "L'Ombre. Tu disais l'avoir enfermée parce que vous aviez honte.");
            yield return Samira("We were. That was true. It wasn't all of it.", "Y era verdad. Pero no era toda la verdad.", "C'était vrai. Ce n'était pas toute la vérité.");
            yield return 50;
            yield return Noor("...I'm glad I'm sitting down.", "...Menos mal que estoy sentada.", "...Je suis contente d'être assise.");
            foreach (Actor a in f.Walkers) a.Pose = -1;
            yield return Samira("He'll be where you left him. Through the cistern, behind the big door. I'd like to do the talking. ...I'd like to try.", "Estará donde lo dejasteis. En la cisterna, tras la puerta grande. Me gustaría hablar a mí. ...Me gustaría intentarlo.",
                                "Il sera là où vous l'avez laissé. Dans la citerne, derrière la grande porte. J'aimerais parler, moi. ...J'aimerais essayer.");
            f.FillTrail();
#if T_WICKHOME
            Debug.Stop($"the wick is home, next {Quest.Hint()}");
#endif
        }
    }

    // ==================================================================== the Salt, south of the wilds
    public class Salt : Drawn
    {
        public Salt() : base(18) { }

        protected override void Build()
        {
            Title = Tr("The Salt", "La Sal", "Le Sel");
            Song = Music.canyon;
            Tint = 0xFFFFD0B8;
            Size(56, 25, '^');
            Flats(44, 0, 8, 9);                 // down from the wilds
            Flats(30, 4, 22, 8);
            Flats(38, 11, 14, 9);               // a pocket, south-east
            Flats(50, 14, 6, 3);                // and on, over the white
            Flats(17, 8, 20, 8);
            Flats(20, 15, 10, 7);
            Flats(3, 4, 12, 7);                 // north-west
            Flats(0, 10, 20, 5);
            Flats(5, 14, 9, 7);
            Put(T.CARTW, 41, 14, 2, 2, 1, 1); Put(T.ROCK2, 33, 6, 2, 2, 1, 1); Put(T.ROCK2, 22, 17, 2, 2, 1, 1); Put(T.SKULLR, 7, 16, 2, 2, 1, 1);
            Put(T.SKULLR, 48, 15, 2, 2, 1, 1); Put(T.OBEL, 14, 8, 1, 3, 2, 1); Put(T.COLUMN, 35, 9, 1, 2, 1, 1); Put(T.COLUMN, 40, 11, 1, 2, 1, 1);
            Flat(T.BONES, 25, 10, 2, 1); Flat(T.BONES, 10, 7, 2, 1); Flat(T.BONES, 45, 17, 2, 1); Flat(T.CRACK, 40, 6, 1, 1); Flat(T.CRACK, 27, 13, 1, 1);
            Put(T.ROCK, 32, 10); Put(T.ROCK, 21, 12); Put(T.ROCK, 13, 18); Put(T.ROCK, 46, 12); Put(T.ROCK, 5, 8);
            SaveLamp(29, 12, true);
            AddProp(PropKind.Post, 45, 3, 0).Text = Tr("THE SALT. Qamar: west, as far as it goes. If you see water, there isn't any.", "LA SAL. Qamar: al oeste, hasta el final. Si veis agua, no la hay.",
                                                       "LE SEL. Qamar : à l'ouest, jusqu'au bout. Si vous voyez de l'eau, il n'y en a pas.");
            AddProp(PropKind.Post, 43, 15, 0).Text = Tr("On the cart, in faded paint: \"THE PATIENCE. She sails with the tide.\"", "En el carro, con pintura gastada: \"LA PACIENCIA. Zarpa con la marea.\"",
                                                        "Sur le chariot, en peinture passée : « LA PATIENCE. Départ avec la marée. »");
            AddProp(PropKind.Post, 4, 10, 0).Text = Tr("WEST: Qamar, town of weavers. Midnight all day.", "OESTE: Qamar, villa de tejedores. Medianoche todo el día.",
                                                       "OUEST : Qamar, ville des tisserands. Minuit toute la journée.");
            AddFoe(FoeKind.SaltScorp, 40, 8, 0); AddFoe(FoeKind.Mirage, 24, 10, 0); AddFoe(FoeKind.SaltScorp, 9, 12, 0); AddFoe(FoeKind.Mirage, 49, 13, 0);
            AddFoe(FoeKind.SaltScorp, 33, 9, 1); AddFoe(FoeKind.SaltScorp, 31, 7, 1); AddFoe(FoeKind.Mirage, 35, 7, 1);
            AddFoe(FoeKind.SaltGolem, 44, 14, 2); AddFoe(FoeKind.Mirage, 46, 15, 2);
            AddFoe(FoeKind.Mirage, 24, 18, 3); AddFoe(FoeKind.Mirage, 26, 19, 3); AddFoe(FoeKind.SaltScorp, 25, 17, 3);
            AddFoe(FoeKind.SaltGolem, 8, 6, 4); AddFoe(FoeKind.SaltScorp, 10, 8, 4); AddFoe(FoeKind.SaltScorp, 6, 7, 4);
            Chest(0, 50, 18, (int)Item.Honey, 3);
            Chest(1, 21, 20, -1, 700);
            Chest(2, 4, 6, Loot.Fig, 1);
            Chest(3, 6, 19, (int)Item.Ash, 2);
            AddWarp(46, 0, 3, 1, "wilds", 47, 39, Dir.Up);
            AddWarp(0, 11, 1, 3, "qamar", 45, 12, Dir.Left);
            AddProp(PropKind.Post, 51, 11, 0).Text = Tr("EAST: nothing. We have been to look. You walk all day in the white, and come out where you went in.", "ESTE: nada. Hemos ido a mirar. Andas todo el día por lo blanco, y sales por donde entraste.",
                                                       "EST : rien. Nous sommes allés voir. On marche tout le jour dans le blanc, et on ressort où l'on est entré.");
            AddWarp(55, 12, 1, 5, "shore", 2, 15, Dir.Right);
            Warp white = Warps[Warps.Count - 1];
            white.Locked = true;
            white.Needs = Flag.ShadeLamp;
            white.LockedText = Tr("White ground, white sky, and no line between them. After a while you meet some footprints. They're yours.", "Suelo blanco, cielo blanco, y ninguna raya entre los dos. Al cabo de un rato encontráis unas huellas. Son vuestras.",
                                  "Du sol blanc, du ciel blanc, et pas de ligne entre les deux. Au bout d'un moment, vous trouvez des traces de pas. Ce sont les vôtres.");
        }

        // salt, and room for the cliff's face above it
        void Flats(int x, int y, int w, int h) { Rect(':', x, Math.Max(0, y - 2), w, h + 2); }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenSalt) ? null : Qamar.SaltSeen();
    }

    // ==================================================================== Qamar
    public class QamarTown : Drawn
    {
        public QamarTown() : base(19) { }

        protected override void Build()
        {
            Title = Tr("Qamar, Town of Weavers", "Qamar, Villa de Tejedores", "Qamar, Ville des Tisserands");
            Song = Music.qamar;
            Wild = false;
            bool blue = Party.Is(Flag.Wick);
            Tint = blue ? 0xFFF0D8D0 : 0xFFE8C0A8;
            Size(48, 25, ':');
            Rect('^', 0, 0, 48, 1); Rect('^', 0, 23, 48, 2); Rect('^', 0, 0, 1, 25); Rect('^', 46, 0, 2, 9); Rect('^', 46, 15, 2, 10);
            Rect(',', 5, 10, 43, 4);            // from the gate, through the square
            Rect(',', 16, 7, 17, 11);
            Rect(',', 7, 13, 4, 8);
            Rect(',', 7, 19, 10, 2);
            Blob('~', 17, 21, 3, 1);
            Blob('"', 3, 17, 2, 4);
            Rect(blue ? '"' : '.', 27, 18, 15, 5);
            House(4, 5, 7, false, 3, T.SIGN_INN);
            House(36, 5, 7, true, 3, T.SIGN_SHOP);
            House(6, 14, 7, true, 3, T.SIGN_GUILD);
            House(12, 3, 4, false, 1, -1);
            // the House of Looms
            House(17, 2, 15, true, -1, -1);
            Put(T.DOME, 22, 0, 4, 3, 2, 0);
            Flat(T.DOORO, 24, 4, 1, 2);
            Open(24, 5);
            Put(T.BANNER, 21, 5, 1, 2, 1, 1); Put(T.BANNER, 27, 5, 1, 2, 1, 1);
            Flat(T.MOONP, 23, 11, 3, 3);
            Lantern(20, 9, true); Lantern(28, 9, true); Lantern(17, 16, true); Lantern(31, 16, true); Lantern(12, 12, true); Lantern(41, 12, true); Lantern(44, 9, true); Lantern(44, 16, true);
            Put(T.WELL, 34, 14, 2, 2, 1, 1); Put(T.STALL2, 18, 14, 3, 2, 1, 1);
            Put(T.SACK, 43, 9); Put(T.CRATE, 35, 9); Put(T.POT, 11, 9); Put(T.BARREL, 16, 13);
            Palm(2, 9); Palm(43, 20); Palm(14, 17);
            // the flax beds: dry stalks, until the loom is at peace
            for (int y = 19; y < 23; y += 2)
                for (int x = 28; x < 41; x++) {
                    if (x == 34) continue;
                    Flat(blue ? T.FLAX : T.THORN, x, y, 1, 1);
                    if (blue && x % 2 == 0) Lights.Add(new Light(x * 32 + 16, y * 32 + 12, 0.8f, 0xFF604818));
                }
            AddNpc("zaynab", Qamar.Weaver, 30, 17, Dir.Down);
            AddNpc("kid", 8, 21, 15, Dir.Right).Wanders = true;
            AddNpc("guard", 7, 44, 11, Dir.Right);
            AddNpc("oldman", Qamar.OldMan, 14, 11, Dir.Down).Wanders = true;
            AddNpc("weaver", Qamar.Weaver, 38, 12, Dir.Left).Wanders = true;
            Chest(0, 2, 20, Loot.Date, 1);
            Chest(1, 44, 21, (int)Item.Leaf, 4);
            AddWarp(7, 8, 1, 1, "inn3", 7, 8, Dir.Up);
            AddWarp(39, 8, 1, 1, "shop3", 7, 8, Dir.Up);
            AddWarp(9, 17, 1, 1, "guild2", 7, 8, Dir.Up);
            AddWarp(24, 5, 1, 1, "loom", 21, 30, Dir.Up);
            Warp house = Warps[Warps.Count - 1];
            house.Locked = true;
            house.Needs = Flag.MetZaynab;
            house.LockedText = Tr("THE HOUSE OF LOOMS. It's locked, and something inside is knocking: left, right, left. Somebody in town must have the key.",
                "LA CASA DE LOS TELARES. Está cerrada, y dentro algo golpea: izquierda, derecha, izquierda. Alguien del pueblo tendrá la llave.",
                "LA MAISON DES MÉTIERS. Elle est fermée, et quelque chose cogne à l'intérieur : gauche, droite, gauche. Quelqu'un en ville doit avoir la clé.");
            AddWarp(47, 11, 1, 3, "salt", 2, 12, Dir.Right);
        }

        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenQamar) ? null : Qamar.QamarSeen();
        public override IEnumerator<int> Talk(Npc n) => Qamar.Town(Field.Now, n);
    }

    // ==================================================================== the House of Looms
    public abstract class LoomFloor : Drawn
    {
        protected LoomFloor(int number) : base(number) { }
        /// A great loom, its feet at tile y.
        protected void Weaving(int x, int y)
        {
            AddNpc("loom", Actor.LoomRow, x, y, Dir.Down);
            Block(x - 1, y - 1, 3, 2);
            Lights.Add(new Light(x * 32 + 16, y * 32, 2.2f, 0xFF503828));
        }
        public override IEnumerator<int> Talk(Npc n) => n.Id == "loom" ? Qamar.LoomSays() : null;
    }

    /// The first floor: a hall with a drop across it, a knotted store, and the gate that a stone opens.
    public class Loom : LoomFloor
    {
        public Loom() : base(20) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The House of Looms", "La Casa de los Telares", "La Maison des Métiers");
            Song = Music.loom;
            Tint = 0xFFF0C8B8;
            Dungeon = 9;                        // no small keys here
            GateWhen = "o";
            Goods = new[] { (int)Item.Honey, 3, -1, 900, Loot.Gear + 5, 1 };
            Loners = new[] { FoeKind.ClothMoth, FoeKind.ClothMoth };
            Packs = new[] { FoeKind.ClothMoth, FoeKind.LoomSpider, FoeKind.ClothMoth, FoeKind.LoomSpider, FoeKind.RagKing, FoeKind.LoomSpider, FoeKind.LoomSpider, FoeKind.ClothMoth, FoeKind.ClothMoth };
            Letters('_', new[] {
                "############################################",
                "############################################",
                "#############t###t#########t###t############",
                "###########________      ________###########",
                "###########________      _____>__###########",
                "###########__4_____      ________###########",
                "###########________      P_______###########",
                "###########____4___      ________###########",
                "###########_4______      ________###########",
                "###########________      ________###########",
                "################G###########################",
                "###############tg##########t################",
                "#############__________________#############",
                "#############__________________#############",
                "#############_I___________f__I_#############",
                "#############__________________#############",
                "#####t##t####                  #############",
                "##________###                  #####t###t###",
                "##___o____###                  ###________##",
                "##________###                  ###_____P__##",
                "##_2___2__###__________________###__3_____##",
                "##_________K______P_______1__I________3___##",
                "##_________K__I_____________1_____________##",
                "##___B____###__f_______________###        ##",
                "##________###########__###########        ##",
                "##________#######t###__###t#######        ##",
                "##_C____C_######____________######________##",
                "##________######________*___######________##",
                "################____________######___C____##",
                "################__Z_________################",
                "################_________S__################",
                "################____________################",
                "################_____<______################",
                "############################################",
                "############################################",
            });
            Weaving(23, 13);
        }
        protected override void Painted() { Bridges(); }
        protected override void SpoolAt(int n, int x, int y, int id)
        {
            if (n == 0) AddSpool(x, y, id, 19, 4, 6, 2);
            else if (n == 1) AddSpool(x, y, id, 37, 23, 2, 3);
            else AddSpool(x, y, id, 21, 16, 2, 4);
        }
        protected override string[] Tablets() => new[] {
            Tr("\"Three roads lead to a good cloth: the bright one, the strong one and the kind one. Change at the stone.\" (Signed) Halim, master weaver.",
               "\"Tres caminos llevan a una buena tela: el brillante, el fuerte y el amable. Cambiad en la piedra.\" (Firmado) Halim, maestro tejedor.",
               "« Trois voies mènent à une bonne toile : la vive, la forte et la douce. Changez à la pierre. » (Signé) Halim, maître tisserand.") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "loom2", 6, 28, Dir.Right);
            else AddWarp(x, y, 1, 1, "qamar", 24, 7, Dir.Down);
        }
        public override IEnumerator<int> Arrive() => Party.Is(Flag.SeenLoom) ? null : Qamar.LoomSeen();
    }

    /// The second floor: islands over the drop.
    public class Loom2 : LoomFloor
    {
        public Loom2() : base(21) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("The Loose Ends", "Los Cabos Sueltos", "Les Bouts de Fil");
            Song = Music.loom;
            Tint = 0xFFF0C0B8;
            Dungeon = 9;                        // no small keys here
            Goods = new[] { Loot.Fig, 1, Loot.Gear + 6, 1, (int)Item.Ash, 2, Loot.Date, 1 };
            Loners = new[] { FoeKind.ClothMoth };
            Packs = new[] { FoeKind.RagKing, FoeKind.ClothMoth, FoeKind.LoomSpider, FoeKind.RagKing, FoeKind.ClothMoth, FoeKind.LoomSpider, FoeKind.LoomSpider, FoeKind.LoomSpider, FoeKind.ClothMoth, FoeKind.ClothMoth, FoeKind.RagKing, FoeKind.LoomSpider, FoeKind.ClothMoth, FoeKind.ClothMoth, FoeKind.ClothMoth };
            Letters('_', new[] {
                "############################################",
                "############################################",
                "############################################",
                "###                        ____________  ###",
                "###                        _________>__  ###",
                "###                        ____________  ###",
                "###             __C___     ___5________  ###",
                "###             ______     ____5_______  ###",
                "###             ______                   ###",
                "###             ______                   ###",
                "###               _                      ###",
                "###_____          n                      ###",
                "###_C___       _Z______      _____P_     ###",
                "###___2_       ________      __3____     ###",
                "###________K___________      ____3__     ###",
                "###__2_____K_____f_____      P______     ###",
                "###_____       ________      ____3__     ###",
                "###_____       ________      _______     ###",
                "###_____                        _        ###",
                "###                             _        ###",
                "###                             K        ###",
                "###                             _        ###",
                "###                             _        ###",
                "### _______     ______       __________  ###",
                "### _*_Z_P_     ____P_       __________  ###",
                "### _______     _1____       __4___4___  ###",
                "### _______     ___1__       ____4_____  ###",
                "### _______     __1___       __________  ###",
                "### _<___S_     ______       _C_____C__  ###",
                "### _______     ______       __________  ###",
                "###                                      ###",
                "############################################",
                "############################################",
            });
            Weaving(29, 4);
        }
        protected override void Painted() { Bridges(); }
        protected override void SpoolAt(int n, int x, int y, int id)
        {
            if (n == 0) AddSpool(x, y, id, 31, 8, 2, 4);
            else if (n == 1) AddSpool(x, y, id, 23, 13, 6, 2);
            else if (n == 2) AddSpool(x, y, id, 11, 26, 5, 2);
            else AddSpool(x, y, id, 18, 18, 2, 5);
        }
        protected override void Person(int n, int x, int y) { if (!Party.Is(Flag.MothHealed)) AddNpc("moth", Actor.MothRow, x, y, Dir.Down); }
        public override IEnumerator<int> Talk(Npc n) => n.Id == "moth" ? Qamar.Moth(Field.Now, n) : base.Talk(n);
        protected override string[] Tablets() => new[] {
            Tr("\"A spark flies further than you can step. Stand in line with the spool.\"", "\"Una chispa llega más lejos que un paso. Poneos en línea con el carrete.\"",
               "« Une étincelle va plus loin que votre pas. Placez-vous face à la bobine. »") };
        protected override void Stair(int n, int x, int y)
        {
            if (n == 0) AddWarp(x, y, 1, 1, "veil", 17, 22, Dir.Up);
            else AddWarp(x, y, 1, 1, "loom", 29, 5, Dir.Down);
        }
    }

    /// Halim's own room: his loom, what became of his waiting, and three spools.
    public class VeilHall : LoomFloor
    {
        public VeilHall() : base(22) { }
        protected override bool StartSave => true;

        protected override void Build()
        {
            Title = Tr("Halim's Room", "El Cuarto de Halim", "La Chambre de Halim");
            Song = Music.loom;
            Tint = 0xFFE8C0C0;
            Dungeon = 9;                        // no small keys here
            Goods = new[] { (int)Item.Honey, 3, (int)Item.Leaf, 4 };
            Letters('_', new[] {
                "###################################",
                "###################################",
                "###################################",
                "##########t##t#######t##t##########",
                "########___________________########",
                "########___________________########",
                "########_I_______________I_########",
                "########___________________########",
                "########___________________########",
                "########__P_____________P__########",
                "########___________________########",
                "########___________________########",
                "########_________P_________########",
                "########_I_______________I_########",
                "########____________*______########",
                "################___################",
                "################___################",
                "#############t##___##t#############",
                "###########_____________###########",
                "###########_____________###########",
                "###########___Z_____S___###########",
                "###########_____________###########",
                "###########_____________###########",
                "###########_C_________C_###########",
                "###########______<______###########",
                "###################################",
                "###################################",
            });
            Weaving(17, 5);
            for (int i = 0; i < 6; i++) Flat(T.FLAX, 11 + i * 2 + i / 3 * 2, 4, 1, 1);
            if (!Party.Is(Flag.VeilBeaten)) AddFoe(FoeKind.LongVeil, 17, 8, 9);
        }
        // the east, the middle, the west: see the verse
        protected override void SpoolAt(int n, int x, int y, int id) { AddSpool(x, y, id, 0, 0, 0, 0).Order = n == 0 ? 3 : n == 1 ? 1 : 2; }
        public override bool SpoolsTurn => Party.Is(Flag.VeilBeaten) && !Party.Is(Flag.Wick);
        protected override string[] Tablets() => new[] {
            Tr("\"We never had a sun here, so we weave as if we did. Begin where it would rise. Tie the knot at noon, in the middle. End where it would set.\"",
               "\"Aquí nunca tuvimos sol, así que tejemos como si lo hubiera. Empieza por donde saldría. Haz el nudo a mediodía, en el centro. Acaba por donde se pondría.\"",
               "« Nous n'avons jamais eu de soleil ici, alors nous tissons comme si. Commencez où il se lèverait. Faites le noeud à midi, au milieu. Finissez où il se coucherait. »") };
        protected override void Stair(int n, int x, int y) { AddWarp(x, y, 1, 1, "loom2", 35, 5, Dir.Down); }
        public override IEnumerator<int> Talk(Npc n) => Loomwords();
        static IEnumerator<int> Loomwords()
        {
            yield return Dialog.Tell(Party.Is(Flag.Wick) ? Tr("The loom is still. Somebody has left a cup of tea on it, nine hundred years ago.", "El telar está quieto. Alguien se dejó en él una taza de té, hace novecientos años.",
                                                            "Le métier est immobile. Quelqu'un y a laissé une tasse de thé, il y a neuf cents ans.") :
                Tr("One blue thread is strung on the loom, waiting for two strands of light.", "En el telar hay un solo hilo azul, a la espera de dos hebras de luz.",
                   "Un fil bleu est tendu sur le métier. Il attend deux brins de lumière."));
        }
        public override IEnumerator<int> BossSpeaks(Foe boss) => Qamar.VeilWakes(Field.Now, boss);
        public override IEnumerator<int> PackDone(int pack) => pack == 9 ? Qamar.VeilFalls(Field.Now) : base.PackDone(pack);
        public override IEnumerator<int> LampsDone() => Party.Is(Flag.Wick) ? null : Qamar.Spin(Field.Now);
    }
}
