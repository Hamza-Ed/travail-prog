namespace CentreLoisirs.Models
{
    public class TypeActivite
    {
        public int IdTypeActivite { get; set; }
        public string NomType { get; set; } = string.Empty;

        public override string ToString()
        {
            return NomType;
        }
    }
}
