using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Google.Protobuf.WellKnownTypes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class AjoutActivite : Page
    {
        public AjoutActivite()
        {
            InitializeComponent();

            cmbTypeActivite.ItemsSource =
                ActiviteSingleton.Instance.GetTypeActivites();

            if (cmbTypeActivite.Items.Count == 0)
            {
                txtMessage.Text =
                    "Aucun type d'activité trouvé. Vérifiez la connexion à la base de données.";
            }
        }

        

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AffichageActivite));
        }

        

        private async void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderChamps())
                return;

            TypeActivite typeActivite = (TypeActivite)cmbTypeActivite.SelectedItem;

            Activite activite = new Activite
            {
                IdAdministrateur = (int)txtIdAdmin.Value,
                Type = typeActivite.NomType,
                Nom = txtNom.Text.Trim(),
                CoutOrganisation = decimal.Parse(txtCout.Text.Trim(), CultureInfo.CurrentCulture),
                PrixVente = decimal.Parse(txtPrix.Text.Trim(), CultureInfo.CurrentCulture),
                urlImage = txtUrlImage.Text.Trim(),
                IdTypeActivite = typeActivite.IdTypeActivite
            };

            if (ActiviteSingleton.Instance.AjouterActivite(activite))
            {
                ContentDialog succes = new ContentDialog
                {
                    Title = "Succès",
                    Content = "L'activité a été ajoutée avec succès.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await succes.ShowAsync();
                Frame.Navigate(typeof(AffichageActivite));
            }
            else
            {
                txtMessage.Text =
                    "Impossible d'ajouter l'activité : "
                    + ActiviteSingleton.Instance.MessageErreur;
            }
        }

        private bool ValiderChamps()
        {
            bool ok = true;

            if (double.IsNaN(txtIdAdmin.Value) ||
                txtIdAdmin.Value < 1 ||
                txtIdAdmin.Value % 1 != 0)
            {
                errIdAdmin.Text = "Entrez un identifiant valide.";
                ok = false;
            }
            else
            {
                errIdAdmin.Text = "";
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            { errNom.Text = "Requis"; ok = false; }
            else errNom.Text = "";

            if (!decimal.TryParse(txtCout.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal cout) || cout < 0)
            { errCout.Text = "Entrez un coût valide."; ok = false; }
            else errCout.Text = "";

            if (!decimal.TryParse(txtPrix.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal prix) || prix < 0)
            { errPrix.Text = "Entrez un prix valide."; ok = false; }
            else errPrix.Text = "";

            string regexImage = @"^https?://[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}(:\d+)?(/.*)?$";

            if (!string.IsNullOrWhiteSpace(txtUrlImage.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtUrlImage.Text.Trim(), regexImage))
            {
                errUrlImage.Text = "Veuillez entrer une URL valide.";
                ok = false;
            }
            else
            {
                errUrlImage.Text = "";
            }


            if (cmbTypeActivite.SelectedItem == null)
            { errTypeActivite.Text = "Requis"; ok = false; }
            else errTypeActivite.Text = "";

            return ok;
        }

        
    }
}
