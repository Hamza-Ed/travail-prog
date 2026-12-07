using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    public class Seance
    {
        public int IdSeance { get; set; }
        public int IdActivite { get; set; }
        public string NomActivite { get; set; }
        public DateTime DateHeureDebut { get; set; }
        public DateTime DateHeureFin { get; set; }
        public int NbPlacesMax { get; set; }
        public int NbPlacesOccupees { get; set; }
        public int NbPlaceDisponible { get; set; }

        
        public string DebutTexte => DateHeureDebut.ToString("yyyy-MM-dd HH:mm");
        public string FinTexte => DateHeureFin.ToString("yyyy-MM-dd HH:mm");
        public string PlacesTexte => NbPlacesOccupees + "/" + NbPlacesMax
                                     + " (" + NbPlaceDisponible + " dispo)";
    }
}
