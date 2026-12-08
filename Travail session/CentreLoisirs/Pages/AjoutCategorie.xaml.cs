using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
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
    public sealed partial class AjoutCategorie : Page
    {
        public AjoutCategorie()
        {
            InitializeComponent();
        }

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AffichageCategorie));
        }

        private async void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderChamps())
                return;

            TypeActivite typeActivite = new TypeActivite
            {
                NomType = txtNom.Text.Trim(),
            };

            if (CategorieSingleton.Instance.AjouterTypeActivite(typeActivite))
            {
                ContentDialog succes = new ContentDialog
                {
                    Title = "Succès",
                    Content = "Le type d'activité a été ajouté avec succès.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await succes.ShowAsync();

                Frame.Navigate(typeof(AffichageCategorie));
            }
            else
            {
                txtMessage.Text =
                    "Impossible d'ajouter le type d'activité. "
                    + "Vérifiez si ce nom existe déjà.";
            }
        }

        // VALIDER LES CHAMPS
        private bool ValiderChamps()
        {
            bool ok = true;

            // Vérifier le nom
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                errNom.Text = "Le nom est requis.";
                ok = false;
            }
            else
            {
                errNom.Text = "";
            }

            return ok;
        }
    }
}

