// Heroes.cs -- who walks through Embers of Qasira, what they carry and what they can do, what can happen (Flag), and how its saved games
// are laid out: the other half of ../engine/Party.cs, which calls all of this.
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public enum Role { Fighter, Magician, Saint }

    public partial class Hero
    {
        string NameNow => Id == 4 ? Tr("Shade", "Sombra", "Ombre") : name;
        /// Its People row (Actor.Row) and its portrait (Gfx.Portrait): Samira's are in Actors2Tex.
        public int Row => Id == 3 ? Actor.NewRows + 2 : Id == 4 ? Actor.ShadeRow : Id;
        public int Portrait => Id == 3 ? 22 : Id == 4 ? 7 : Id;
        /// Rods for the magicians, sabres and fists for the others.
        public bool Mage => Id == 1 || Id == 3;
        public string Trade => Id == 0 ? Party.ClassName : Id == 1 ? Tr("Lamp-mage", "Maga", "Gardienne") : Id == 3 ? Tr("Lampwright", "Lamparera", "Lampiste") : Id == 4 ? Tr("Smoke", "Humo", "Fumée") : Tr("Knight", "Caballero", "Chevalier");

        // Rafi's class, in a battle
        public bool Sparks => Is(Role.Magician);    // throws a spark for a plain blow, and gets some MP back after every action
        public bool Fierce => Is(Role.Fighter);     // strikes true twice as often
        public bool Kind => Is(Role.Saint);         // heals a quarter more
        bool Is(Role r) => Id == 0 && Party.Class == r;

        /// Samira: blows mostly pass through her, and hers through them; her strength is in her magic.
        public bool Ghost => Id == 3;

        int RoleBonus(Role r, int stat) => Is(r) ? stat / 4 + 2 : 0;
        public int WeaponAttack => Weapon * (Ghost ? 1 : 6);
        public int WeaponMagic => Weapon * (Ghost ? 5 : 4);
        public int Attack => Str + WeaponAttack + RoleBonus(Role.Fighter, Str);
        public int Magic => Mag + WeaponMagic + RoleBonus(Role.Magician, Mag) * 2;
        public int Defense => Def + Armor * 4 + RoleBonus(Role.Saint, Def);

        /// Against magic, which a ghost feels like anyone else.
        public int Ward => Ghost ? Defense / 2 : Defense;
    }

    public static partial class Items
    {
        // gear by hero and tier: a name and a word about it, in all three languages
        static readonly string[,] weapons = {
            { "Worn Sabre", "Bronze Sabre", "Falcon Sabre", "Sunsteel Sabre", "Comet Sabre", "Dawnbringer", "Crescent", "Tidebreaker" },
            { "Olive Rod", "Glass Rod", "Comet Rod", "Lampwright Rod", "Moonwater Rod", "Samira's Rod", "Keeper's Distaff", "Beacon Rod" },
            { "Old Cog", "Brass Knuckle", "Ram Piston", "Titan Piston", "Orrery Fist", "Sun Hammer", "Loom Weight", "Harbour Anchor" },
            { "Wick Trimmer", "Brass Snuffer", "Lamplighter's Pole", "Glassblower's Pipe", "Kiln Rod", "Samira's Rod", "Silver Shuttle", "Sea-Glass Rod" },
            { "Bare Hands", "Cold Fingers", "Smoke Hook", "Long Arm", "Dusk Claw", "Edge of Night", "Moonless Claw", "Undertow" },
            { "Sable Gastado", "Sable de Bronce", "Sable Halcón", "Sable Solar", "Sable Cometa", "Alba", "Creciente", "Rompeolas" },
            { "Vara de Olivo", "Vara de Vidrio", "Vara Cometa", "Vara Lamparera", "Vara de Agua", "Vara de Samira", "Rueca Guardiana", "Vara del Faro" },
            { "Engranaje", "Puño de Latón", "Pistón Ariete", "Pistón Titán", "Puño Astral", "Martillo Solar", "Pesa de Telar", "Ancla del Puerto" },
            { "Despabiladera", "Apagavelas", "Pértiga de Farolero", "Caña de Vidriero", "Vara del Horno", "Vara de Samira", "Lanzadera de Plata", "Vara de Mar" },
            { "Manos Vacías", "Dedos Fríos", "Gancho de Humo", "Brazo Largo", "Garra del Ocaso", "Filo de Noche", "Garra sin Luna", "Resaca" },
            { "Sabre Usé", "Sabre de Bronze", "Sabre Faucon", "Sabre Solaire", "Sabre Comète", "Porte-Aurore", "Croissant", "Brise-Lames" },
            { "Bâton d'Olivier", "Bâton de Verre", "Bâton Comète", "Bâton de Lampiste", "Bâton d'Eau", "Bâton de Samira", "Quenouille", "Bâton du Phare" },
            { "Vieux Rouage", "Poing de Laiton", "Piston Bélier", "Piston Titan", "Poing Astral", "Marteau Solaire", "Poids de Métier", "Ancre du Port" },
            { "Mouchettes", "Éteignoir", "Perche d'Allumeur", "Canne de Verrier", "Bâton du Four", "Bâton de Samira", "Navette d'Argent", "Bâton de Mer" },
            { "Mains Vides", "Doigts Froids", "Croc de Fumée", "Long Bras", "Griffe du Soir", "Fil de Nuit", "Griffe sans Lune", "Ressac" },
        };
        static readonly string[,] weaponWords = {
            { "Your uncle's. It has seen better uncles.", "Heavy, honest, and properly sharp.", "Light as a wing, quick as a beak.", "Forged at noon. It never quite cooled.", "Idris swears it fell out of the sky.", "The night steps aside for it.", "Ground thin by nine hundred years of moon.", "It was a ship's. She sailed without it." },
            { "Cut from the tree behind the Lamp.", "Holds a spark the way a jar holds honey.", "Tipped with a piece of fallen star.", "It lit the Great Lamp, the first time.", "Cold to hold, kind to the hand.", "She made it for whoever came after.", "It spins light as other rods spin wool.", "It called boats home. It still tries." },
            { "One tooth missing. Still turns.", "For knocking on doors. Or on jackals.", "Goes out fast. Comes back slowly.", "The lampwrights moved hills with these.", "Ticks very slightly ahead of time.", "Tik calls it Gerald.", "Kept the cloth straight. Keeps jackals flat.", "He never could resist an anchor." },
            { "Her first tool. She never lost it.", "Puts out a fire. Or a bandit.", "Long enough to reach any lamp.", "Breathes on a spark until it sings.", "Still warm from the lampwrights' kiln.", "Back in the hand that made it.", "She knows whose it was. She isn't saying.", "Rolled smooth by a sea that left." },
            { "All they left him with.", "You'll know them if they touch your neck.", "Goes round corners.", "Reaches from here to over there.", "The last thing the sun sees.", "Cuts what isn't lit.", "Good on the darkest nights.", "It pulls. It doesn't let go." },
            { "Era de tu tío. Ha conocido mejores tíos.", "Pesado, honrado y bien afilado.", "Ligero como un ala, veloz como un pico.", "Forjado a mediodía. Aún no se ha enfriado.", "Idris jura que cayó del cielo.", "La noche se aparta a su paso.", "Afilado por novecientos años de luna.", "Era de un barco. Zarpó sin él." },
            { "Del árbol que crece tras la Lámpara.", "Guarda chispas como un tarro guarda miel.", "En la punta, un trozo de estrella caída.", "Encendió la Gran Lámpara la primera vez.", "Fría al tacto, amable con la mano.", "La hizo para quien viniera después.", "Hila luz como otras hilan lana.", "Guiaba barcos a casa. Aún lo intenta." },
            { "Le falta un diente. Pero gira.", "Para llamar a puertas. O a chacales.", "Sale deprisa. Vuelve despacio.", "Los lampareros movían colinas con esto.", "Va siempre un poquito adelantado.", "Tik lo llama Gerardo.", "Enderezaba telas. Aplana chacales.", "Nunca supo resistirse a un ancla." },
            { "Su primera herramienta. Nunca la perdió.", "Apaga un fuego. O a un bandido.", "Llega a cualquier lámpara.", "Sopla una chispa hasta que canta.", "Aún tibia del horno de los lampareros.", "De vuelta en la mano que la hizo.", "Sabe de quién era. No lo dice.", "Lo pulió un mar que ya se fue." },
            { "Lo único que le dejaron.", "Los reconoces si te tocan la nuca.", "Dobla las esquinas.", "Llega desde aquí hasta allí.", "Lo último que ve el sol.", "Corta lo que no está iluminado.", "Para las noches más oscuras.", "Tira de ti. Y no te suelta." },
            { "À ton oncle. Il a connu de meilleurs oncles.", "Lourd, honnête, et bien affûté.", "Léger comme l'aile, vif comme le bec.", "Forgé à midi. Il n'a jamais refroidi.", "Idris jure qu'il est tombé du ciel.", "La nuit s'écarte sur son passage.", "Affiné par neuf cents ans de lune.", "Il était à un navire. Parti sans lui." },
            { "Taillé dans l'arbre derrière la Lampe.", "Garde l'étincelle comme un pot le miel.", "Au bout, un morceau d'étoile tombée.", "Il alluma la Grande Lampe, la première fois.", "Froid au toucher, doux à la main.", "Elle l'a fait pour qui viendrait après.", "File la lumière comme d'autres la laine.", "Il guidait les bateaux. Il essaie encore." },
            { "Il lui manque une dent. Il tourne.", "Pour frapper aux portes. Ou aux chacals.", "Part vite. Revient lentement.", "Les lampistes en déplaçaient les collines.", "Toujours un tout petit peu en avance.", "Tik l'appelle Gérard.", "Tenait la toile. Aplatit les chacals.", "Une ancre, il n'a jamais su résister." },
            { "Son premier outil. Jamais perdu.", "Éteint un feu. Ou un bandit.", "Assez long pour toutes les lampes.", "Souffle l'étincelle jusqu'à ce qu'elle chante.", "Encore tiède du four des lampistes.", "De retour dans la main qui l'a fait.", "Elle sait à qui elle était. Elle se tait.", "Poli par une mer qui est partie." },
            { "Tout ce qu'on lui a laissé.", "On les connaît quand ils touchent la nuque.", "Il tourne au coin des rues.", "Il va d'ici jusque là-bas.", "La dernière chose que voit le soleil.", "Il coupe ce qui n'est pas éclairé.", "Pour les nuits les plus noires.", "Il tire. Il ne lâche pas." },
        };
        static readonly string[,] armors = {
            { "Tunic", "Quilted Vest", "Scale Vest", "Lion Mail", "Meteor Mail", "Sunscale Mail", "Moonthread Mail", "Tideworn Mail" },
            { "Robe", "Dusk Robe", "Star Robe", "Moonsilk Robe", "Heron Robe", "Keeper's Robe", "Moonthread Robe", "Harbour Robe" },
            { "Dull Shell", "Waxed Shell", "Riveted Shell", "Mirror Shell", "Pearl Shell", "Lampwright Shell", "Quilted Shell", "Anchor Shell" },
            { "Work Apron", "Soot Apron", "Glazier's Coat", "Kiln Coat", "Starlight Shawl", "Lampwright's Mantle", "Weaver's Veil", "Sea-Glass Shawl" },
            { "Soot", "Thick Soot", "Smoke", "Thick Smoke", "Dusk Coat", "Midnight Coat", "Moonless Coat", "Black-Water Coat" },
            { "Túnica", "Chaleco Acolchado", "Cota de Escamas", "Malla del León", "Malla Meteoro", "Malla Solar", "Malla Lunar", "Malla de Marea" },
            { "Toga", "Toga del Ocaso", "Toga Estelar", "Toga de Luna", "Toga de Garza", "Toga Guardiana", "Toga Lunar", "Toga del Puerto" },
            { "Concha Mate", "Concha Encerada", "Concha Remachada", "Concha Espejo", "Concha Perla", "Concha Maestra", "Concha Guateada", "Concha del Ancla" },
            { "Delantal", "Delantal de Hollín", "Bata de Vidriero", "Bata del Horno", "Chal Estelar", "Manto Lamparero", "Velo de Tejedora", "Chal de Mar" },
            { "Hollín", "Hollín Espeso", "Humo", "Humo Espeso", "Capa del Ocaso", "Capa Nocturna", "Capa sin Luna", "Capa de Agua Negra" },
            { "Tunique", "Gilet Matelassé", "Cotte d'Écailles", "Maille du Lion", "Maille Météore", "Maille Solaire", "Maille Lunaire", "Maille de Marée" },
            { "Robe", "Robe du Soir", "Robe Étoilée", "Robe de Lune", "Robe du Héron", "Robe de Gardienne", "Robe Fil-de-Lune", "Robe du Port" },
            { "Coque Terne", "Coque Cirée", "Coque Rivetée", "Coque Miroir", "Coque Nacrée", "Coque de Lampiste", "Coque Matelassée", "Coque de l'Ancre" },
            { "Tablier", "Tablier de Suie", "Blouse de Verrier", "Blouse du Four", "Châle d'Étoiles", "Manteau Lampiste", "Voile de Tisseuse", "Châle de Mer" },
            { "Suie", "Suie Épaisse", "Fumée", "Fumée Épaisse", "Manteau du Soir", "Manteau de Minuit", "Manteau sans Lune", "Manteau d'Eau Noire" },
        };
        const int Heroes = 5;                   // the rows of each language in the tables above
        public const int BestTier = 7, QamarTier = 6, SamirasRod = 5;
        public static readonly int[] GearPrice = { 0, 70, 220, 480, 900, 1500, 1900, 2600 };

        // whose dish the soup is: the end of its help
        static readonly string[] soup = { "Tik recommends it.", "Tik la recomienda.", "Tik la recommande." };
    }

    /// Things that have happened. The numbers are in the save file: add at the end.
    public enum Flag
    {
        MetElder, NoorJoined, KeyTaken, BanditBeaten, GateOpen, TikJoined, Lamps1, Lamps2, ShadeBeaten, LampLit, Ended,
        // what the party carries, the Tools page shows it in this order
        Ram, Keel, Lens, Whistle, CamelBell, SealStar, SealMoon, SealSun,
        // 19 to 31
        SawDoor, MetIdris, MetIbis, MetSamira, SealsSet, Swam, FigsAsked, FigsDone, BellGiven, SeenCanyon, SeenMarsh, SeenPalace, MetZahir,
        ZahirsEmber = 91, Figs = 92,
        Chest0 = 32,
        Spanish = 95,           // the language of this adventure (and French, 124; neither: English)
        // the second act: from 96 up, saves of version 0x5143 on
        LampFailed = 96, NoorStays, SamiraJoined, SeenWilds, MetBashir, ForgeLit, SeenMine, StarIron, Axe, AxeForged, WardenBeaten,
        // 107 on: 0x5144
        SamiraRests, SeenGraves, SeenHills, MineOpen, SeenWood, Heartwood, KindlingHome,
        // 114 on: 0x5145
        RootYielded,
        // the wick: the Salt, Qamar, the House of Looms
        SeenSalt, SeenQamar, MetZaynab, MetLayl, SeenLoom, MothHealed, VeilBeaten, Wick, WickHome,
        // 124: the language again
        French,
        // the oil (Sea.cs): the Shade's small lamp, the far side of the Salt, and what is under it. 128 on: 0x5146
        ShadeLamp = 128, SeenWhite, SeenShore, SiegeLifted, SeenMarsa, MetOne, TikStays, ShadeJoined, SeenStair, SeenBlack, SeenSeabed,
        BeastCalm, Oil, OilHome, Spring, ShadeSwam, OneRests,
        // 145
        YusufTold
    }

    public static partial class Party
    {
        /// Where the party wakes when there is nowhere else (an area), and where the story begins.
        public const string Home = "inn", First = "town";

        public static Role Class;
        static readonly string[,] classes = { { "Fighter", "Magician", "Saint" }, { "Luchador", "Mago", "Santo" }, { "Guerrier", "Mage", "Saint" } };
        public static string ClassName => classes[Now, (int)Class];
        // the class, as a number: the save has a word for it
        static int OwnWord { get => (int)Class; set { Class = (Role)value; } }
        /// Is this tech one of a class that Rafi has not?
        static bool OfOther(Tech t) => t.Role >= 0 && t.Role != (int)Class;
        /// Can the one in front light a spool (Lamp.Spool)?
        public static bool Weaves => Class == Role.Magician;

        public static List<Tech> Techs = new List<Tech> {
            new Tech { En = "Sun Cutter", Es = "Filo Solar", Fr = "Lame Solaire", HelpEn = "A wave of light along a line.", HelpEs = "Una onda de luz en línea recta.",
                       HelpFr = "Une onde de lumière en ligne droite.",
                       User = 0, Level = 1, Mp = 3, Power = 13,
                       El = Element.Light, Aim = Aim.Line, Anim = Anim.Slash },
            new Tech { En = "Whirlwind", Es = "Torbellino", Fr = "Tourbillon", HelpEn = "Cuts every foe near the target.", HelpEs = "Corta a todos cerca del objetivo.",
                       HelpFr = "Tranche tous les ennemis près de la cible.",
                       User = 0, Level = 3, Mp = 4, Power = 14,
                       Aim = Aim.Circle, Anim = Anim.Spin },
            new Tech { En = "Lion Leap", Es = "Salto León", Fr = "Saut du Lion", HelpEn = "FIGHTER: one mighty falling blow.", HelpEs = "LUCHADOR: un gran golpe desde lo alto.",
                       HelpFr = "GUERRIER : un grand coup tombé du ciel.",
                       User = 0, Role = 0, Level = 1, Mp = 5, Power = 26,
                       Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Star Rain", Es = "Astros", Fr = "Pluie Astrale", HelpEn = "MAGICIAN: sparks fall on every foe.", HelpEs = "MAGO: caen chispas sobre todos.",
                       HelpFr = "MAGE : des étincelles sur tous.",
                       User = 0, Role = 1, Level = 1, Mp = 7, Power = 15, Magic = true,
                       El = Element.Spark, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Blessing", Es = "Bendición", Fr = "Bénédiction", HelpEn = "SAINT: heals the whole party.", HelpEs = "SANTO: cura a todo el grupo.",
                       HelpFr = "SAINT : soigne tout le groupe.",
                       User = 0, Role = 2, Level = 1, Mp = 6, Power = 26, Magic = true,
                       Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Firefly", Es = "Luciérnaga", Fr = "Luciole", HelpEn = "Burns one foe.", HelpEs = "Quema a un enemigo.",
                       HelpFr = "Brûle un ennemi.",
                       User = 1, Level = 1, Mp = 3, Power = 18, Magic = true,
                       El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Mend", Es = "Remedio", Fr = "Remède", HelpEn = "Heals one friend.", HelpEs = "Cura a un amigo.",
                       HelpFr = "Soigne un ami.",
                       User = 1, Level = 1, Mp = 3, Power = 30, Magic = true,
                       Aim = Aim.Ally, Anim = Anim.Heal },
            new Tech { En = "Frost Ring", Es = "Aro Helado", Fr = "Cercle Givré", HelpEn = "Ice hits every foe near the target.", HelpEs = "Hielo alrededor del objetivo.",
                       HelpFr = "De la glace tout autour de la cible.",
                       User = 1, Level = 3, Mp = 6, Power = 17, Magic = true,
                       El = Element.Ice, Aim = Aim.Circle, Anim = Anim.Ice },
            new Tech { En = "Night Storm", Es = "Tormenta", Fr = "Orage de Nuit", HelpEn = "Lightning strikes every foe.", HelpEs = "Caen rayos sobre todos los enemigos.",
                       HelpFr = "La foudre frappe tous les ennemis.",
                       User = 1, Level = 5, Mp = 10, Power = 21, Magic = true,
                       El = Element.Spark, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Shell Wall", Es = "Caparazón", Fr = "Carapace", HelpEn = "The party takes half damage for a while.", HelpEs = "El grupo sufre la mitad de daño un rato.",
                       HelpFr = "Moitié moins de dégâts, un moment.",
                       User = 2, Level = 1, Mp = 4,
                       Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "Tremor", Es = "Temblor", Fr = "Secousse", HelpEn = "Hits every foe near the target.", HelpEs = "Sacude el suelo junto al objetivo.",
                       HelpFr = "Frappe tous les ennemis près de la cible.",
                       User = 2, Level = 1, Mp = 5, Power = 15,
                       Aim = Aim.Circle, Anim = Anim.Quake },
            new Tech { En = "Overwind", Es = "Gran Cuerda", Fr = "Ressort Tendu", HelpEn = "One crushing spring-loaded punch.", HelpEs = "Un puñetazo de resorte demoledor.",
                       HelpFr = "Un coup de poing à ressort, écrasant.",
                       User = 2, Level = 5, Mp = 8, Power = 34,
                       Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Ember Blade", Es = "Filo Ígneo", Fr = "Lame Ardente", HelpEn = "RAFI + NOOR: a sabre wrapped in flame.", HelpEs = "RAFI + NOOR: un sable envuelto en llamas.",
                       HelpFr = "RAFI + NOOR : un sabre drapé de flammes.",
                       User = 0, Partner = 1, Level = 2, Mp = 5, Power = 38,
                       El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Comet Shell", Es = "Tik Cometa", Fr = "Tik Comète", HelpEn = "RAFI + TIK: Tik flies along a line.", HelpEs = "RAFI + TIK: Tik vuela en línea recta.",
                       HelpFr = "RAFI + TIK : Tik file en ligne droite.",
                       User = 0, Partner = 2, Level = 3, Mp = 5, Power = 30,
                       Aim = Aim.Line, Anim = Anim.Toss },
            new Tech { En = "Steam Burst", Es = "Gran Vapor", Fr = "Jet de Vapeur", HelpEn = "NOOR + TIK: scalds every foe.", HelpEs = "NOOR + TIK: escalda a todos.",
                       HelpFr = "NOOR + TIK : ébouillante tout le monde.",
                       User = 1, Partner = 2, Level = 4, Mp = 7, Power = 29, Magic = true,
                       El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
            new Tech { En = "Dawn Arc", Es = "Arco del Alba", Fr = "Arc de l'Aube", HelpEn = "A great wave of light along a line.", HelpEs = "Una gran onda de luz en línea recta.",
                       HelpFr = "Une grande onde de lumière, tout droit.",
                       User = 0, Level = 8, Mp = 8, Power = 32, El = Element.Light, Aim = Aim.Line, Anim = Anim.Slash },
            new Tech { En = "Sirocco", Es = "Siroco", Fr = "Sirocco", HelpEn = "A storm of cuts round the target.", HelpEs = "Un vendaval de tajos junto al objetivo.",
                       HelpFr = "Une tempête de lames autour de la cible.",
                       User = 0, Level = 11, Mp = 9, Power = 40, Aim = Aim.Circle, Anim = Anim.Spin },
            new Tech { En = "Lion King", Es = "Rey León", Fr = "Roi des Lions", HelpEn = "FIGHTER: the mightiest falling blow.", HelpEs = "LUCHADOR: el mayor golpe desde lo alto.",
                       HelpFr = "GUERRIER : le plus grand coup du ciel.",
                       User = 0, Role = 0, Level = 9, Mp = 10, Power = 60, Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Star Fall", Es = "Gran Astro", Fr = "Ciel Tombant", HelpEn = "MAGICIAN: the sky falls on every foe.", HelpEs = "MAGO: el cielo cae sobre todos.",
                       HelpFr = "MAGE : le ciel tombe sur tous.",
                       User = 0, Role = 1, Level = 9, Mp = 13, Power = 38, Magic = true, El = Element.Spark, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "Grace", Es = "Gracia", Fr = "Grâce", HelpEn = "SAINT: heals the whole party a lot.", HelpEs = "SANTO: cura mucho a todo el grupo.",
                       HelpFr = "SAINT : soigne beaucoup tout le groupe.",
                       User = 0, Role = 2, Level = 9, Mp = 12, Power = 75, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Great Mend", Es = "Gran Remedio", Fr = "Grand Remède", HelpEn = "Heals the whole party.", HelpEs = "Cura a todo el grupo.",
                       HelpFr = "Soigne tout le groupe.",
                       User = 1, Level = 8, Mp = 9, Power = 45, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Phoenix", Es = "Fénix", Fr = "Phénix", HelpEn = "White fire for one foe.", HelpEs = "Fuego blanco para un enemigo.",
                       HelpFr = "Un feu blanc sur un ennemi.",
                       User = 1, Level = 10, Mp = 10, Power = 58, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "White Night", Es = "Noche Blanca", Fr = "Nuit Blanche", HelpEn = "Ice rises under every foe.", HelpEs = "Brota hielo bajo todos los enemigos.",
                       HelpFr = "La glace jaillit sous tous les ennemis.",
                       User = 1, Level = 12, Mp = 15, Power = 46, Magic = true, El = Element.Ice, Aim = Aim.AllFoes, Anim = Anim.Ice },
            new Tech { En = "Landslide", Es = "Derrumbe", Fr = "Éboulement", HelpEn = "The ground shakes under every foe.", HelpEs = "El suelo tiembla bajo todos.",
                       HelpFr = "Le sol tremble sous tous les ennemis.",
                       User = 2, Level = 9, Mp = 8, Power = 34, Aim = Aim.AllFoes, Anim = Anim.Quake },
            new Tech { En = "Dawn Blade", Es = "Filo Alba", Fr = "Lame d'Aube", HelpEn = "RAFI + NOOR: the sabre burns white.", HelpEs = "RAFI + NOOR: el sable arde en blanco.",
                       HelpFr = "RAFI + NOOR : le sabre brûle à blanc.",
                       User = 0, Partner = 1, Level = 9, Mp = 10, Power = 80, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Meteor Tik", Es = "Tik Meteoro", Fr = "Tik Météore", HelpEn = "RAFI + TIK: Tik flies much harder.", HelpEs = "RAFI + TIK: Tik vuela con más ganas.",
                       HelpFr = "RAFI + TIK : Tik file bien plus fort.",
                       User = 0, Partner = 2, Level = 10, Mp = 9, Power = 66, Aim = Aim.Line, Anim = Anim.Toss },
            new Tech { En = "Geyser", Es = "Géiser", Fr = "Geyser", HelpEn = "NOOR + TIK: boils every foe.", HelpEs = "NOOR + TIK: hierve a todos.",
                       HelpFr = "NOOR + TIK : fait bouillir tous.",
                       User = 1, Partner = 2, Level = 11, Mp = 12, Power = 62, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
            // from Qamar on
            new Tech { En = "Moon Leap", Es = "Salto Luna", Fr = "Saut Lunaire", HelpEn = "FIGHTER: down from the moon itself.", HelpEs = "LUCHADOR: cae desde la mismísima luna.",
                       HelpFr = "GUERRIER : tombe de la lune elle-même.",
                       User = 0, Role = 0, Level = 19, Mp = 16, Power = 120, Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Spun Light", Es = "Luz Hilada", Fr = "Lumière Filée", HelpEn = "MAGICIAN: a thread of light sews one foe.", HelpEs = "MAGO: un hilo de luz cose a un enemigo.",
                       HelpFr = "MAGE : un fil de lumière coud un ennemi.",
                       User = 0, Role = 1, Level = 19, Mp = 14, Power = 118, Magic = true, El = Element.Light, Aim = Aim.Foe, Anim = Anim.Spark },
            new Tech { En = "Sanctuary", Es = "Santuario", Fr = "Sanctuaire", HelpEn = "SAINT: half damage for all, for a while.", HelpEs = "SANTO: mitad de daño para todos un rato.",
                       HelpFr = "SAINT : moitié moins de dégâts pour tous.",
                       User = 0, Role = 2, Level = 19, Mp = 8, Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "Clockwork", Es = "Relojería", Fr = "Horlogerie", HelpEn = "Every spring he has, on one foe.", HelpEs = "Todos sus resortes contra un enemigo.",
                       HelpFr = "Tous ses ressorts, sur un seul ennemi.",
                       User = 2, Level = 19, Mp = 13, Power = 110, Aim = Aim.Foe, Anim = Anim.Leap },
            // Samira, the lampwright (the second act): she comes at about level 15, so most of these she knows at once
            new Tech { En = "Wick Flame", Es = "Pabilo", Fr = "Flammèche", HelpEn = "Burns one foe.", HelpEs = "Quema a un enemigo.",
                       HelpFr = "Brûle un ennemi.",
                       User = 3, Level = 1, Mp = 3, Power = 20, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Kindle", Es = "Avivar", Fr = "Raviver", HelpEn = "Heals one friend.", HelpEs = "Cura a un amigo.",
                       HelpFr = "Soigne un ami.",
                       User = 3, Level = 1, Mp = 3, Power = 32, Magic = true, Aim = Aim.Ally, Anim = Anim.Heal },
            new Tech { En = "Glass Rain", Es = "Lluvia Vítrea", Fr = "Pluie Vitrée", HelpEn = "Shards of light round the target.", HelpEs = "Esquirlas de luz junto al objetivo.",
                       HelpFr = "Des éclats de lumière autour de la cible.",
                       User = 3, Level = 4, Mp = 6, Power = 18, Magic = true, El = Element.Light, Aim = Aim.Circle, Anim = Anim.Spark },
            new Tech { En = "Lamplight", Es = "Luz de Candil", Fr = "Douce Lueur", HelpEn = "Heals the whole party.", HelpEs = "Cura a todo el grupo.",
                       HelpFr = "Soigne tout le groupe.",
                       User = 3, Level = 8, Mp = 9, Power = 46, Magic = true, Aim = Aim.Party, Anim = Anim.Heal },
            new Tech { En = "Kiln Breath", Es = "Horno Ígneo", Fr = "Four Ardent", HelpEn = "The heat of a kiln on one foe.", HelpEs = "El calor de un horno sobre un enemigo.",
                       HelpFr = "La chaleur d'un four sur un ennemi.",
                       User = 3, Level = 10, Mp = 10, Power = 57, Magic = true, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Fire },
            new Tech { En = "Glazed Ward", Es = "Vidriado", Fr = "Garde Vernie", HelpEn = "The party takes half damage for a while.", HelpEs = "El grupo sufre la mitad de daño un rato.",
                       HelpFr = "Moitié moins de dégâts, un moment.",
                       User = 3, Level = 13, Mp = 5, Aim = Aim.Party, Anim = Anim.Shield },
            new Tech { En = "First Light", Es = "Primera Luz", Fr = "Aube Première", HelpEn = "The light of the first Lamp on every foe.", HelpEs = "La luz de la primera Lámpara sobre todos.",
                       HelpFr = "La première Lampe luit sur tous.",
                       User = 3, Level = 17, Mp = 15, Power = 50, Magic = true, El = Element.Light, Aim = Aim.AllFoes, Anim = Anim.Spark },
            new Tech { En = "White Kiln", Es = "Horno Blanco", Fr = "Four Blanc", HelpEn = "The hottest fire there is, on every foe.", HelpEs = "El fuego más vivo que hay, sobre todos.",
                       HelpFr = "Le feu le plus vif qui soit, sur tous.",
                       User = 3, Level = 20, Mp = 20, Power = 78, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Fire },
            new Tech { En = "Lantern Blade", Es = "Filo Farol", Fr = "Lame Lanterne", HelpEn = "RAFI + SAMIRA: a sabre with a lamp's fire.", HelpEs = "RAFI + SAMIRA: sable con fuego de farol.",
                       HelpFr = "RAFI + SAMIRA : le feu d'une lampe au fil.",
                       User = 0, Partner = 3, Level = 15, Mp = 10, Power = 78, El = Element.Fire, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Kiln Burst", Es = "Horno Abierto", Fr = "Four Ouvert", HelpEn = "SAMIRA + TIK: her old kiln, wide open.", HelpEs = "SAMIRA + TIK: su viejo horno, abierto.",
                       HelpFr = "SAMIRA + TIK : son vieux four, ouvert.",
                       User = 3, Partner = 2, Level = 16, Mp = 12, Power = 60, Magic = true, El = Element.Fire, Aim = Aim.AllFoes, Anim = Anim.Steam },
            // the Shade, who joins when Tik stays (Sea.cs): he comes at about level 22, so most of these he knows at once
            new Tech { En = "Cold Hand", Es = "Mano Fría", Fr = "Main Froide", HelpEn = "A cold that goes right through one foe.", HelpEs = "Un frío que atraviesa a un enemigo.",
                       HelpFr = "Un froid qui traverse un ennemi.",
                       User = 4, Level = 1, Mp = 3, Power = 30, Magic = true, El = Element.Ice, Aim = Aim.Foe, Anim = Anim.Ice },
            new Tech { En = "Snuff", Es = "Apagón", Fr = "Extinction", HelpEn = "The dark closes round the target.", HelpEs = "La oscuridad rodea al objetivo.",
                       HelpFr = "Le noir se referme autour de la cible.",
                       User = 4, Level = 4, Mp = 6, Power = 36, Magic = true, El = Element.Dark, Aim = Aim.Circle, Anim = Anim.Dark },
            new Tech { En = "Drink Light", Es = "Beber Luz", Fr = "Boit-Lumière", HelpEn = "Takes HP and MP from one foe.", HelpEs = "Le quita PV y PM a un enemigo.",
                       HelpFr = "Prend des PV et des PM à un ennemi.",
                       User = 4, Level = 10, Mp = 4, Power = 48, Magic = true, El = Element.Dark, Aim = Aim.Foe, Anim = Anim.Drain },
            new Tech { En = "Hush", Es = "Silencio", Fr = "Silence", HelpEn = "Every foe forgets what it was doing.", HelpEs = "Todos olvidan lo que iban a hacer.",
                       HelpFr = "Tous oublient ce qu'ils faisaient.",
                       User = 4, Level = 14, Mp = 9, Aim = Aim.AllFoes, Anim = Anim.Hush },
            new Tech { En = "Under Doors", Es = "Bajo Puertas", Fr = "Sous la Porte", HelpEn = "Up through the floor, under one foe.", HelpEs = "Sale del suelo, bajo un enemigo.",
                       HelpFr = "Il surgit du sol, sous un ennemi.",
                       User = 4, Level = 16, Mp = 11, Power = 100, El = Element.Dark, Aim = Aim.Foe, Anim = Anim.Leap },
            new Tech { En = "Smoke Wave", Es = "Ola de Humo", Fr = "Mer de Fumée", HelpEn = "Smoke rolls over every foe.", HelpEs = "El humo cubre a todos los enemigos.",
                       HelpFr = "La fumée déferle sur tous les ennemis.",
                       User = 4, Level = 18, Mp = 14, Power = 62, Magic = true, El = Element.Dark, Aim = Aim.AllFoes, Anim = Anim.Dark },
            new Tech { En = "Endless Night", Es = "Noche Eterna", Fr = "Nuit sans Fin", HelpEn = "All the dark he has, on every foe.", HelpEs = "Toda su oscuridad, sobre todos.",
                       HelpFr = "Tout le noir qu'il a, sur tous.",
                       User = 4, Level = 24, Mp = 22, Power = 98, Magic = true, El = Element.Dark, Aim = Aim.AllFoes, Anim = Anim.Dark },
            new Tech { En = "Eclipse", Es = "Eclipse", Fr = "Éclipse", HelpEn = "RAFI + SHADE: the sabre goes dark.", HelpEs = "RAFI + SOMBRA: el sable se oscurece.",
                       HelpFr = "RAFI + OMBRE : le sabre s'éteint.",
                       User = 0, Partner = 4, Level = 18, Mp = 12, Power = 112, El = Element.Dark, Aim = Aim.Foe, Anim = Anim.Ember },
            new Tech { En = "Chiaroscuro", Es = "Claroscuro", Fr = "Clair-Obscur", HelpEn = "SAMIRA + SHADE: light and dark at once.", HelpEs = "SAMIRA + SOMBRA: luz y sombra a la vez.",
                       HelpFr = "SAMIRA + OMBRE : lumière et noir ensemble.",
                       User = 3, Partner = 4, Level = 20, Mp = 16, Power = 84, Magic = true, El = Element.Light, Aim = Aim.AllFoes, Anim = Anim.Steam },
        };

        static Hero[] Cast() => new Hero[] {
            new Hero(0, "Rafi", 62, 12, 11, 7, 6, 10, 112, 16, 22, 14, 13),
            new Hero(1, "Noor", 44, 24, 6, 13, 4, 11, 82, 30, 9, 27, 9),
            new Hero(2, "Tik", 80, 10, 13, 5, 10, 7, 140, 11, 24, 9, 19),
            new Hero(3, "Samira", 44, 40, 3, 15, 16, 12, 74, 46, 4, 31, 24),   // she joins in the second act
            new Hero(4, "Shade", 54, 20, 12, 13, 5, 14, 100, 26, 23, 25, 11),   // and he when Tik stays in Marsa
        };

        /// Chests from Drawn up are the ones of the drawn maps.
        public const int Drawn = 1000;
        public static bool IsChest(int n) => n >= Drawn ? done[n - Drawn] : flags[(int)Flag.Chest0 + n];
        public static void SetChest(int n) { if (n >= Drawn) done[n - Drawn] = true; else flags[(int)Flag.Chest0 + n] = true; }
        public static int Seals => (Is(Flag.SealStar) ? 1 : 0) + (Is(Flag.SealMoon) ? 1 : 0) + (Is(Flag.SealSun) ? 1 : 0);

        // ---- how the saved games are laid out
        // 0x5147: RestSpot. 0x5146: five heroes, 40 maps, 160 flags. 0x5145: what was seen of the labyrinths (Floors). 0x5144: 24 maps, and what the map page shows (Atlas). 0x5143: four heroes, 128 flags, 16 maps. 0x5142: three
        // heroes, 96 flags, 12 maps. 0x5141: as 0x5142, but four items, and no regions past the cistern
        const int Version = 0x5147, Version6 = 0x5146, Version5 = 0x5145, Version4 = 0x5144, Version3 = 0x5143, Version2 = 0x5142, OldVersion = 0x5141;
        const int SaveRoom = 4096;              // more words than a save has
        public const int Maps = 40, Dungeons = 5, FlagCount = 160;

        static Layout LayoutOf(int v) => new Layout {
            Items = v == OldVersion ? 4 : Items.Count,
            Heroes = v < Version3 ? 3 : v < Version6 ? 4 : 5,       // Samira came with 0x5143, the Shade with 0x5146
            Places = v != OldVersion,
            Keys = v >= Version6 ? 5 : 4,
            Maps = v >= Version6 ? Maps : v >= Version4 ? 24 : v == Version3 ? 16 : 12,
            Atlas = v >= Version4,
            Floors = v >= Version5,
            Order = v >= Version3,
            Spot = v >= Version,
            Flags = v >= Version6 ? FlagCount : v >= Version3 ? 128 : 96,
            French = v >= Version3
        };

        /// A hero was read from a save. Samira's stats were changed after some saves had been made.
        static void Read(Hero h) { if (h.Id == 3) h.Restat(); }

        /// A save was read: what an older one does not say.
        static void CatchUp(int version)
        {
            if (version < Version5) Floors.FromStory();
            if (version >= Version4) return;
            Atlas.FromStory();
            // the wilds and the mine were laid out again after 0x5143: what was opened there is shut again
            for (int i = PerMap * 10; i < PerMap * 13; i++) done[i] = false;
            Keys[3] = 0;
            if (Is(Flag.SamiraJoined)) Set(Flag.SamiraRests);
            if (Is(Flag.SeenMine)) Set(Flag.MineOpen);
        }
    }
}
