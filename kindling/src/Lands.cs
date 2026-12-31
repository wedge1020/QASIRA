// Lands.cs -- the maps of Kindling of Qasira: their names, their titles, the classes that build them, and the floors the map page keeps.
// The other half of ../engine/Area.cs and ../engine/Floors.cs. A new map needs a line in Names, TitleOf and Of.
using System;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    public abstract partial class Area
    {
        public static readonly string[] Names = { "workshop", "town", "shop", "dunes", "cellar", "cellar2",
            "road", "court", "hall", "star1", "star2", "startop",
            "hills", "mine", "galleries", "vein", "wood", "heart",
        };

        /// What plays on a map that asks for nothing else.
        static Tone HomeSong => Music.hearths;

        /// What a map is called. (Here, and not in its Build: the page of the save slots names maps without making them, which takes
        /// up to ten frames.)
        public static string TitleOf(string name) => name switch {
            "workshop" => Tr("The Lampwrights' Workshop", "El Taller de los Lampareros", "L'Atelier des Lampistes"),
            "town" => Tr("Nurabad, a Small Town", "Nurabad, un Pueblo Pequeño", "Nurabad, un Petit Bourg"),
            "shop" => Tr("Hadi's, Nearly Everything", "Casa Hadi, Casi de Todo", "Chez Hadi, Presque Tout"),
            "dunes" => Tr("The Near Dunes", "Las Dunas Cercanas", "Les Dunes Proches"),
            "cellar" => Tr("The Cellar", "El Sótano", "La Cave"),
            "cellar2" => Tr("The Deep Cellar", "El Sótano Hondo", "La Cave du Fond"),
            "road" => Tr("The King's Road", "El Camino del Rey", "La Route du Roi"),
            "court" => Tr("The King's House", "La Casa del Rey", "La Maison du Roi"),
            "hall" => Tr("The Long Table", "La Mesa Larga", "La Longue Table"),
            "star1" => Tr("The Star Tower", "La Torre de las Estrellas", "La Tour des Étoiles"),
            "star2" => Tr("Sahar's Landing", "El Rellano de Sahar", "Le Palier de Sahar"),
            "startop" => Tr("The Clock of the Sky", "El Reloj del Cielo", "L'Horloge du Ciel"),
            "hills" => Tr("The Ironroot Hills", "Las Colinas de Raíz de Hierro", "Les Collines de Racine-de-Fer"),
            "mine" => Tr("The Ironroot Mine", "La Mina de Raíz de Hierro", "La Mine de Racine-de-Fer"),
            "galleries" => Tr("The Long Galleries", "Las Galerías Largas", "Les Longues Galeries"),
            "vein" => Tr("The Iron Vein", "La Veta de Hierro", "Le Filon de Fer"),
            "wood" => Tr("The Whisperwood", "El Bosque Susurrante", "Le Bois aux Murmures"),
            "heart" => Tr("The Heart of the Wood", "El Corazón del Bosque", "Le Coeur du Bois"),
            _ => throw new ArgumentException("There is no area called " + name)
        };

        static Area Of(string name) => name switch {
            "workshop" => new Workshop(),
            "town" => new Town(),
            "shop" => new Shop(),
            "dunes" => new Dunes(),
            "cellar" => new Cellar(),
            "cellar2" => new Cellar2(),
            "road" => new Road(),
            "court" => new Court(),
            "hall" => new Hall(),
            "star1" => new Star1(),
            "star2" => new Star2(),
            "startop" => new StarTop(),
            "hills" => new Hills(),
            "mine" => new Mine(),
            "galleries" => new Galleries(),
            "vein" => new Vein(),
            "wood" => new Wood(),
            "heart" => new Heart(),
            _ => throw new ArgumentException("There is no area called " + name)
        };
    }

    public static partial class Floors
    {
        /// Saves keep a floor by its place here: only ever append.
        public static readonly string[] All = { "town", "dunes", "cellar", "cellar2", "road", "court", "star1", "star2", "startop",
            "hills", "mine", "galleries", "vein", "wood", "heart" };

        /// Does All go from the way in to the deepest floor here? Then a way to an earlier one leads out. (The town, the dunes and the
        /// woods are in it too, in no such order.)
        static bool Graded(Area map) => map.Dungeon >= 0;

        static string PlaceName(string a) => a switch {
            "workshop" => Tr("the workshop", "el taller", "l'atelier"),
            "town" => "Nurabad",
            "shop" => Tr("the shop", "la tienda", "la boutique"),
            "dunes" => Tr("the dunes", "las dunas", "les dunes"),
            "cellar" => Tr("the cellar", "el sótano", "la cave"),
            "cellar2" => Tr("the deep cellar", "el sótano hondo", "la cave du fond"),
            "road" => Tr("the King's road", "el camino del Rey", "la route du Roi"),
            "court" => Tr("the King's house", "la casa del Rey", "la maison du Roi"),
            "hall" => Tr("the long table", "la mesa larga", "la longue table"),
            "star1" => Tr("the Star Tower", "la Torre de las Estrellas", "la Tour des Étoiles"),
            "star2" => Tr("Sahar's landing", "el rellano de Sahar", "le palier de Sahar"),
            "startop" => Tr("the clock of the sky", "el reloj del cielo", "l'horloge du ciel"),
            "hills" => Tr("the Ironroot Hills", "Raíz de Hierro", "Racine-de-Fer"),
            "mine" => Tr("the mine", "la mina", "la mine"),
            "galleries" => Tr("the galleries", "las galerías", "les galeries"),
            "vein" => Tr("the iron vein", "la veta de hierro", "le filon de fer"),
            "wood" => Tr("the Whisperwood", "el Bosque Susurrante", "le Bois aux Murmures"),
            "heart" => Tr("the heart of the wood", "el corazón del bosque", "le coeur du bois"),
            _ => a
        };
    }
}
