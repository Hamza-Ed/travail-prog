namespace CentreLoisirs.Models
{
    public class Categorie
    {
        public int IdCategorie { get; set; }
        public string NomCategorie { get; set; } = string.Empty;

        public override string ToString()
        {
            return NomCategorie;
        }
    }
}
