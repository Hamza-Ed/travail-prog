using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    public class Adherent
    {
        public string NumeroIdentification { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string NomComplet => Prenom + " " + Nom;
        public string Adresse { get; set; } = string.Empty;
        public DateTime DateNaissance { get; set; } = DateTime.MinValue;
        public int Age { get; set; }
    }
}
