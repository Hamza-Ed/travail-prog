using System.Security.Cryptography;
using System.Text;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CentreLoisirs.Pages
{
    public sealed partial class Login : Page
    {
        private const string MotDePasseAdministrateur1 = "471c95c72b48ac501d64dc23b7318220f7e1625453bea151bbeb6476c95c6034";
        private const string MotDePasseAdministrateur2 = "53f5a3bd1b18574219bd542d3302bf32b92e8d065aa2b4acf894228f0236e62f";

        public Login()
        {
            InitializeComponent();
        }

        private void Connexion_Click(object sender, RoutedEventArgs e)
        {
            string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(MotDePasse.Password))).ToLowerInvariant();
            int? idAdministrateur = hash switch
            {
                MotDePasseAdministrateur1 => 1,
                MotDePasseAdministrateur2 => 2,
                _ => null
            };

            if (idAdministrateur.HasValue)
            {
                SessionSingleton.ConnecterAdministrateur(idAdministrateur.Value);
                Frame.Navigate(typeof(AffichageActivite));
                return;
            }

            MessageErreur.Text = "Mot de passe incorrect.";
        }

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AffichageActivite));
        }
    }
}
