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
using System.Diagnostics;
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
    public sealed partial class AffichageActivite : Page
    {
        public Visibility VisibiliteAdministrateur =>
            SessionSingleton.EstAdministrateur
                ? Visibility.Visible
                : Visibility.Collapsed;

        private List<Activite> activites = new List<Activite>();
        public AffichageActivite()
        {
            InitializeComponent();

            ChargerActivites();
        }

        // AFFICHER LES ACTIVITES
        private void ChargerActivites()
        {
            try
            {
                activites = ActiviteSingleton.Instance.GetActivites();

                AfficherListe(activites);

                MessageStatut.Text = string.IsNullOrWhiteSpace(
                    ActiviteSingleton.Instance.MessageErreur)
                    ? activites.Count + " activité(s) trouvée(s)."
                    : "Erreur SQL : " + ActiviteSingleton.Instance.MessageErreur;
            }
            catch (Exception ex)
            {
                MessageStatut.Text =
                    "Erreur lors du chargement des activités.";

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // AFFICHER LA LISTE
        private void AfficherListe(List<Activite> liste)
        {
            ListeActivites.ItemsSource = null;
            ListeActivites.ItemsSource = liste;
        }

        // RECHERCHER UNE ACTIVITE
        private void RechercheActivite_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string recherche =
                RechercheActivite.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(recherche))
            {
                AfficherListe(activites);
                return;
            }

            List<Activite> resultat = activites
                .Where(a =>
                    a.Nom.ToLower().Contains(recherche) ||
                    a.Type.ToLower().Contains(recherche))
                .ToList();

            AfficherListe(resultat);

            MessageStatut.Text =
                resultat.Count + " résultat(s).";
        }

        // ACTUALISER
        private void Actualiser_Click(
            object sender,
            RoutedEventArgs e)
        {
            RechercheActivite.Text = "";
            ChargerActivites();
        }

        // AJOUTER UNE ACTIVITE
        private void AjouterActivite_Click(
            object sender,
            RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutActivite));
        }

        private void ListeActivites_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Activite activite)
                OuvrirModification(activite);
        }

        // VOIR LES DETAILS
        
        private void Details_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton &&
                bouton.DataContext is Activite activite)
            {
                OuvrirDetails(activite);
            }
        }

        private void OuvrirDetails(Activite activite)
        {
            Frame.Navigate(typeof(DetailsActivite), activite.IdActivite);
        }


        // MODIFIER UNE ACTIVITE
        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton &&
                bouton.DataContext is Activite activite)
            {
                OuvrirModification(activite);
            }
        }

        private void OuvrirModification(Activite activite)
        {
            Frame.Navigate(typeof(ModificationActivite), activite.IdActivite);
        }

        // SUPPRIMER UNE ACTIVITE
        private async void Supprimer_Click(object sender,RoutedEventArgs e)
        {
            if (sender is Button bouton && bouton.DataContext is Activite activite)
            {
                ContentDialog confirmation = new ContentDialog
                {
                    Title = "Supprimer une activité",

                    Content = "Voulez-vous vraiment supprimer l'activité : "
                              + activite.Nom + " ?",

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
                        ActiviteSingleton.Instance.SupprimerActivite(
                            activite.IdActivite);

                    if (succes)
                    {
                        MessageStatut.Text =
                            "Activité supprimée avec succès.";

                        ChargerActivites();
                    }
                    else
                    {
                        MessageStatut.Text =
                            "Impossible de supprimer cette activité. "
                            + ActiviteSingleton.Instance.MessageErreur;
                    }
                }
            }
        }

       
    }
}

