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
    public sealed partial class AjoutSeance : Page
    {
        public AjoutSeance()
        {
            InitializeComponent();
            ComboActivite.ItemsSource = SeanceSingleton.Instance.GetActivitesChoix();
            ListeAdherents.ItemsSource = SeanceSingleton.Instance.GetAdherentsChoix();
        }

        // VALIDER LE FORMULAIRE
        private bool ValiderFormulaire()
        {
            bool valide = true;

            ErreurActivite.Visibility = Visibility.Collapsed;
            ErreurDate.Visibility = Visibility.Collapsed;
            ErreurHeures.Visibility = Visibility.Collapsed;
            ErreurPlaces.Visibility = Visibility.Collapsed;
            ErreurAdherents.Visibility = Visibility.Collapsed;
            MessageStatut.Text = "";

            if (ComboActivite.SelectedItem == null)
            {
                AfficherErreur(ErreurActivite, "Veuillez choisir une activité.");
                valide = false;
            }

            if (DateSeance.Date == null)
            {
                AfficherErreur(ErreurDate, "Veuillez choisir une date.");
                valide = false;
            }

            if (HeureFin.Time <= HeureDebut.Time)
            {
                AfficherErreur(ErreurHeures,
                    "L'heure de fin doit être après l'heure de début.");
                valide = false;
            }

            if (double.IsNaN(NombrePlaces.Value) || NombrePlaces.Value < 1)
            {
                AfficherErreur(ErreurPlaces,
                    "Le nombre de places doit être d'au moins 1.");
                valide = false;
            }
            else if (ListeAdherents.SelectedItems.Count > NombrePlaces.Value)
            {
                AfficherErreur(ErreurAdherents,
                    "Trop d'adhérents sélectionnés pour le nombre de places.");
                valide = false;
            }

            return valide;
        }

        private void AfficherErreur(TextBlock zone, string message)
        {
            zone.Text = message;
            zone.Visibility = Visibility.Visible;
        }

        // ENREGISTRER
        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderFormulaire())
                return;

            DateTime date = DateSeance.Date.Value.Date;

            Seance seance = new Seance
            {
                IdActivite = ((Activite)ComboActivite.SelectedItem).IdActivite,
                DateHeureDebut = date + HeureDebut.Time,
                DateHeureFin = date + HeureFin.Time,
                NbPlacesMax = (int)NombrePlaces.Value
            };

            List<string> numeros = ListeAdherents.SelectedItems
                .Cast<Adherent>()
                .Select(a => a.NumeroIdentification)
                .ToList();

            bool succes = SeanceSingleton.Instance.AjouterSeance(seance, numeros);

            if (succes)
            {
                Frame.Navigate(typeof(AffichageSeance));
            }
            else
            {
                MessageStatut.Text =
                    "Impossible d'ajouter la séance. "
                    + SeanceSingleton.Instance.MessageErreur;
            }
        }

        // ANNULER
        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AffichageSeance));
        }
    }
}