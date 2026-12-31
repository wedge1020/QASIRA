// Lands.cs -- the maps of Embers of Qasira: their names, their titles, the classes that build them, and the floors the map page keeps.
// The other half of ../engine/Area.cs and ../engine/Floors.cs. A new map needs a line in Names, TitleOf and Of.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public abstract partial class Area
    {
        public static readonly string[] Names = { "town", "inn", "shop", "guild", "dunes", "cistern", "deep",
            "canyon", "tower", "orrery", "marsh", "inn2", "shop2", "shrine", "pool", "palace", "throne",
            // the second act; saves keep an area by its place here: only ever append
            "wilds", "mine", "mine2", "graves", "hills", "mine3", "wood", "heart",
            "salt", "qamar", "inn3", "shop3", "guild2", "loom", "loom2", "veil",
            // the oil (Sea.cs)
            "shore", "marsa", "inn4", "shop4", "stair", "black", "seabed",
        };

        /// What plays on a map that asks for nothing else.
        static Tone HomeSong => Music.town;

        /// What a map is called. (Here, and not in its Build: the page of the save slots names maps without making them, which takes
        /// up to ten frames.)
        public static string TitleOf(string name) => name switch {
            "town" => Tr("Nurabad, the Lamp Town", "Nurabad, la Villa de la Lámpara", "Nurabad, la Ville de la Lampe"),
            "inn" => Tr("The Crescent Pillow", "La Luna Mullida", "L'Oreiller du Croissant"),
            "shop" => Tr("Yusuf's Wares", "La Tienda de Yusuf", "Chez Yusuf"),
            "guild" => Tr("The Guild of Three Roads", "El Gremio de los Tres Caminos", "La Guilde des Trois Voies"),
            "dunes" => Tr("The Whispering Dunes", "Las Dunas Susurrantes", "Les Dunes Murmurantes"),
            "cistern" => Tr("The Sunken Cistern", "La Cisterna Hundida", "La Citerne Engloutie"),
            "deep" => Tr("Throne of Smoke", "El Trono de Humo", "Le Trône de Fumée"),
            "canyon" => Tr("The Red Canyon", "El Cañón Rojo", "Le Canyon Rouge"),
            "tower" => Tr("The Star Tower", "La Torre de las Estrellas", "La Tour des Étoiles"),
            "orrery" => Tr("The Hall of Planets", "La Sala de los Planetas", "La Salle des Planètes"),
            "marsh" => Tr("The Reed Sea", "El Mar de Juncos", "La Mer de Roseaux"),
            "inn2" => Tr("The Sleeping Heron", "La Garza Dormida", "Le Héron Endormi"),
            "shop2" => Tr("Naila's Nets and Blades", "Redes y Filos de Naila", "Naila, Filets et Lames"),
            "shrine" => Tr("The Moon Shrine", "El Santuario de la Luna", "Le Sanctuaire de la Lune"),
            "pool" => Tr("The Serpent's Pool", "El Estanque de la Sierpe", "Le Bassin du Serpent"),
            "palace" => Tr("The Buried Palace", "El Palacio Enterrado", "Le Palais Enseveli"),
            "throne" => Tr("The Endless Noon", "El Mediodía Sin Fin", "Le Midi sans Fin"),
            "wilds" => Tr("The Wilds", "Las Tierras Salvajes", "Les Terres Sauvages"),
            "mine" => Tr("The Ironroot Mine", "La Mina de Raíz de Hierro", "La Mine de Racine-de-Fer"),
            "mine2" => Tr("The Iron Vein", "La Veta de Hierro", "Le Filon de Fer"),
            "graves" => Tr("The Lampwrights' Rest", "El Descanso de los Lampareros", "Le Repos des Lampistes"),
            "hills" => Tr("The Ironroot Hills", "Las Colinas de Raíz de Hierro", "Les Collines de Racine-de-Fer"),
            "mine3" => Tr("The Flooded Galleries", "Las Galerías Inundadas", "Les Galeries Inondées"),
            "wood" => Tr("The Whisperwood", "El Bosque Susurrante", "Le Bois aux Murmures"),
            "heart" => Tr("The Heart of the Wood", "El Corazón del Bosque", "Le Coeur du Bois"),
            "salt" => Tr("The Salt", "La Sal", "Le Sel"),
            "qamar" => Tr("Qamar, Town of Weavers", "Qamar, Villa de Tejedores", "Qamar, Ville des Tisserands"),
            "inn3" => Tr("The Long Night's Rest", "El Descanso de la Noche Larga", "Le Repos de la Longue Nuit"),
            "shop3" => Tr("Nizar's Moonlit Goods", "Géneros de Luna de Nizar", "Nizar, Articles de Lune"),
            "guild2" => Tr("The Other Guild of Three Roads", "El Otro Gremio de los Tres Caminos", "L'Autre Guilde des Trois Voies"),
            "loom" => Tr("The House of Looms", "La Casa de los Telares", "La Maison des Métiers"),
            "loom2" => Tr("The Loose Ends", "Los Cabos Sueltos", "Les Bouts de Fil"),
            "veil" => Tr("Halim's Room", "El Cuarto de Halim", "La Chambre de Halim"),
            "shore" => Tr("The Far Shore", "La Otra Orilla", "L'Autre Rive"),
            "marsa" => Tr("Marsa, Harbour without a Sea", "Marsa, Puerto sin Mar", "Marsa, Port sans Mer"),
            "inn4" => Tr("The Patient Anchor", "El Ancla Paciente", "L'Ancre Patiente"),
            "shop4" => Tr("Daoud's Ship Chandlery", "Efectos Navales Daoud", "Daoud, Articles de Marine"),
            "stair" => Tr("The Drowned Stair", "La Escalera Hundida", "L'Escalier Noyé"),
            "black" => Tr("The Black Water", "El Agua Negra", "L'Eau Noire"),
            "seabed" => Tr("The Bed of the Sea", "El Lecho del Mar", "Le Lit de la Mer"),
            _ => throw new ArgumentException("There is no area called " + name)
        };

        static Area Of(string name) => name switch {
            "town" => new Town(),
            "inn" => new Inn(),
            "shop" => new Shop(),
            "guild" => new Guild(),
            "dunes" => new Dunes(),
            "cistern" => new Cistern(),
            "deep" => new Deep(),
            "canyon" => new Canyon(),
            "tower" => new Tower(),
            "orrery" => new Orrery(),
            "marsh" => new Marsh(),
            "inn2" => new Inn(),
            "shop2" => new Shop(),
            "shrine" => new Shrine(),
            "pool" => new Pool(),
            "palace" => new Palace(),
            "throne" => new SunThrone(),
            "wilds" => new Wilds(),
            "mine" => new Mine(),
            "mine2" => new Mine2(),
            "graves" => new Graves(),
            "hills" => new Hills(),
            "mine3" => new Mine3(),
            "wood" => new Wood(),
            "heart" => new Heart(),
            "salt" => new Salt(),
            "qamar" => new QamarTown(),
            "inn3" => new Inn(),
            "shop3" => new Shop(),
            "guild2" => new Guild(),
            "loom" => new Loom(),
            "loom2" => new Loom2(),
            "veil" => new VeilHall(),
            "shore" => new Shore(),
            "marsa" => new Marsa(),
            "inn4" => new Inn(),
            "shop4" => new Shop(),
            "stair" => new DrownedStair(),
            "black" => new BlackWater(),
            "seabed" => new Seabed(),
            _ => throw new ArgumentException("There is no area called " + name)
        };
    }

    public static partial class Floors
    {
        /// Saves keep a floor by its place here: only ever append.
        public static readonly string[] All = { "cistern", "deep", "tower", "orrery", "shrine", "pool", "palace", "throne", "mine", "mine3", "mine2", "wood", "heart", "loom", "loom2", "veil", "stair", "black", "seabed" };

        /// Does All go from the way in to the deepest floor here? Then a way to an earlier one leads out.
        static bool Graded(Area map) => true;

        /// For a save from before: the labyrinths that the story is done with.
        public static void FromStory()
        {
            Clear();
            if (Party.Is(Flag.SealsSet)) Reveal("cistern");
            if (Party.Is(Flag.ShadeBeaten)) Reveal("deep");
            if (Party.Is(Flag.SealStar)) { Reveal("tower"); Reveal("orrery"); }
            if (Party.Is(Flag.SealMoon)) { Reveal("shrine"); Reveal("pool"); }
            if (Party.Is(Flag.SealSun)) { Reveal("palace"); Reveal("throne"); }
            if (Party.Is(Flag.StarIron)) { Reveal("mine"); Reveal("mine3"); Reveal("mine2"); }
            if (Party.Is(Flag.Heartwood) || Party.Is(Flag.KindlingHome)) { Reveal("wood"); Reveal("heart"); }
        }

        static string PlaceName(string a) => a switch {
            "dunes" => Tr("the dunes", "las dunas", "les dunes"),
            "canyon" => Tr("the Red Canyon", "el Cañón Rojo", "le Canyon Rouge"),
            "marsh" => Tr("the Reed Sea", "el Mar de Juncos", "la Mer de Roseaux"),
            "hills" => Tr("the Ironroot Hills", "las Colinas de Raíz de Hierro", "les Collines de Racine-de-Fer"),
            "cistern" => Tr("the Sunken Cistern", "la Cisterna Hundida", "la Citerne Engloutie"),
            "deep" => Tr("the Throne of Smoke", "el Trono de Humo", "le Trône de Fumée"),
            "tower" => Tr("the Star Tower", "la Torre de las Estrellas", "la Tour des Étoiles"),
            "orrery" => Tr("the Hall of Planets", "la Sala de los Planetas", "la Salle des Planètes"),
            "shrine" => Tr("the Moon Shrine", "el Santuario de la Luna", "le Sanctuaire de la Lune"),
            "pool" => Tr("the Serpent's Pool", "el Estanque de la Sierpe", "le Bassin du Serpent"),
            "palace" => Tr("the Buried Palace", "el Palacio Enterrado", "le Palais Enseveli"),
            "throne" => Tr("the Endless Noon", "el Mediodía sin Fin", "le Midi sans Fin"),
            "mine" => Tr("the Ironroot Mine, first floor", "la Mina de Raíz de Hierro, primer piso", "la Mine de Racine-de-Fer, premier niveau"),
            "mine3" => Tr("the Flooded Galleries", "las Galerías Inundadas", "les Galeries Inondées"),
            "mine2" => Tr("the Iron Vein", "la Veta de Hierro", "le Filon de Fer"),
            "wood" => Tr("the Whisperwood", "el Bosque Susurrante", "le Bois aux Murmures"),
            "heart" => Tr("the heart of the wood", "el corazón del bosque", "le coeur du bois"),
            "loom" => Tr("the House of Looms", "la Casa de los Telares", "la Maison des Métiers"),
            "loom2" => Tr("the Loose Ends", "los Cabos Sueltos", "les Bouts de Fil"),
            "veil" => Tr("Halim's room", "el cuarto de Halim", "la chambre de Halim"),
            "qamar" => "Qamar",
            "marsa" => "Marsa",
            "stair" => Tr("the Drowned Stair", "la Escalera Hundida", "l'Escalier Noyé"),
            "black" => Tr("the Black Water", "el Agua Negra", "l'Eau Noire"),
            "seabed" => Tr("the bed of the sea", "el lecho del mar", "le lit de la mer"),
            _ => a
        };
    }
}
