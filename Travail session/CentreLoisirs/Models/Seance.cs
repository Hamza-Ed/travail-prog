
namespace CentreLoisirs.Models
{
    public class Seance
    {
        public int IdSeance { get; set; }
        public int IdActivite { get; set; }
        public string NomActivite { get; set; } = string.Empty;
        public DateTime DateHeureDebut { get; set; }
        public DateTime DateHeureFin { get; set; }

        public int NbPlacesMax { get; set; }
        public int NbPlacesOccupees { get; set; }

        public int NbPlacesDisponibles
        {
            get { return NbPlacesMax - NbPlacesOccupees; }
        }

        public string DebutTexte => DateHeureDebut.ToString("dd/MM/yyyy HH:mm");
        public string FinTexte => DateHeureFin.ToString("dd/MM/yyyy HH:mm");
        public string PlacesTexte => NbPlacesDisponibles + " restantes";
    }
}
