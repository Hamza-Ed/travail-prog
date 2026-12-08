
namespace CentreLoisirs.Models
{
    public class Activite
    {
        public int IdActivite { get; set; }
        public int IdAdministrateur { get; set; }
        public int IdTypeActivite { get; set; }

        public string Nom { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string urlImage { get; set; } = string.Empty;

        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }

        public double NoteMoyenne { get; set; }
    }
}
