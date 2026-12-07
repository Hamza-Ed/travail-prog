namespace CentreLoisirs.Models
{
    public class Activite
    {
        public int IdActivite { get; set; }
        public string Nom { get; set; }
        public string NomCategorie { get; set; }
        public string ImageUrl { get; set; }
        public decimal Cout { get; set; }
        public decimal Prix { get; set; }
        public int IdCategorie { get; set; }
        public double MoyenneNotes { get; set; }
    }
}
