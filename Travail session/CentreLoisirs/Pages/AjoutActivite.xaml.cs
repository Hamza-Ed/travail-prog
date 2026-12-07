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

            cmbCategorie.ItemsSource =
                ActiviteSingleton.Instance.GetCategories();

            if (cmbCategorie.Items.Count == 0)
            {
                txtMessage.Text =
                    "Aucune catégorie trouvée. Vérifiez la connexion à la base de données.";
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

            Categorie categorie = (Categorie)cmbCategorie.SelectedItem;

            Activite activite = new Activite
            {
                Nom = txtNom.Text.Trim(),
                NomCategorie = categorie.NomCategorie,
                ImageUrl = txtImage.Text.Trim(),
                Cout = decimal.Parse(txtCout.Text.Trim(), CultureInfo.CurrentCulture),
                Prix = decimal.Parse(txtPrix.Text.Trim(), CultureInfo.CurrentCulture),
                IdCategorie = categorie.IdCategorie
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
                    "Impossible d'ajouter l'activité. Vérifiez la base de données.";
            }
        }

        private bool ValiderChamps()
        {
            bool ok = true;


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

            if (!string.IsNullOrWhiteSpace(txtImage.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtImage.Text.Trim(), regexImage))
            {
                errImage.Text = "Veuillez entrer une URL valide.";
                ok = false;
            }
            else
            {
                errImage.Text = "";
            }


            if (cmbCategorie.SelectedItem == null)
            { errCategorie.Text = "Requis"; ok = false; }
            else errCategorie.Text = "";

            return ok;
        }
    }
}
