using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Models
{
    internal class Administrateur
    {
        public int IdAdministrateur { get; set; }
        public string MotDePasseHash { get; set; } = string.Empty;
    }
}
