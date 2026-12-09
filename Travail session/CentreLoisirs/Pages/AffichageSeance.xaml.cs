using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class AffichageSeance : Page
    {
        public Visibility VisibiliteAdministrateur =>
            SessionSingleton.EstAdministrateur
                ? Visibility.Visible
                : Visibility.Collapsed;

        private List<Seance> seances = new List<Seance>();
        public AffichageSeance()
        {
            InitializeComponent();
            ChargerSeances();
        }

        // AFFICHER LES SEANCES
        private void ChargerSeances()
        {
            try
            {
                seances = SeanceSingleton.Instance.GetSeances();

                ListeSeances.ItemsSource = null;
                ListeSeances.ItemsSource = seances;

                MessageStatut.Text =
                    seances.Count + " séance(s) trouvée(s).";
            }
            catch (Exception ex)
            {
                MessageStatut.Text =
                    "Erreur lors du chargement des séances.";

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // ACTUALISER
        private void Actualiser_Click(object sender, RoutedEventArgs e)
        {
            ChargerSeances();
        }

        // AJOUTER UNE SEANCE
        private void AjouterSeance_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutSeance));
        }

        // VOIR LES DETAILS D'UNE SEANCE
        private void Details_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton &&
                bouton.DataContext is Seance seance)
            {
                Frame.Navigate(typeof(DetailSeance), seance.IdSeance);
            }
        }

        // MODIFIER UNE SEANCE
        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton &&
                bouton.DataContext is Seance seance)
            {
                Frame.Navigate(typeof(ModificationSeance), seance.IdSeance);
            }
        }

        // SUPPRIMER UNE SEANCE
        private async void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is Seance seance)
            {
                ContentDialog confirmation = new ContentDialog
                {
                    Title = "Supprimer une séance",

                    Content = "Voulez-vous vraiment supprimer la séance de "
                              //+ seance.NomActivite + " du " IMPORTANT on devra faire un join 
                              + seance.DebutTexte + " ? "
                              + "Les inscriptions seront aussi supprimées.",

                    PrimaryButtonText = "Supprimer",

                    CloseButtonText = "Annuler",

                    DefaultButton = ContentDialogButton.Close,

                    XamlRoot = this.XamlRoot
                };

                ContentDialogResult resultat =
                    await confirmation.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    bool succes =
                        SeanceSingleton.Instance.SupprimerSeance(
                            seance.IdSeance);

                    if (succes)
                    {
                        MessageStatut.Text =
                            "Séance supprimée avec succès.";

                        ChargerSeances();
                    }
                    else
                    {
                        MessageStatut.Text =
                            "Impossible de supprimer cette séance. "
                            + SeanceSingleton.Instance.MessageErreur;
                    }
                }
            }
        }
    }
}