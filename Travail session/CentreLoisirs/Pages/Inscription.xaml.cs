using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CentreLoisirs.Pages
{
    public sealed partial class Inscription : Page
    {
        public Inscription()
        {
            InitializeComponent();
            ComboSeance.ItemsSource = SeanceSingleton.Instance.GetSeances();
            ComboAdherent.ItemsSource = SeanceSingleton.Instance.GetAdherentsChoix();
        }

        private void Inscrire_Click(object sender, RoutedEventArgs e)
        {
            if (ComboSeance.SelectedItem is not Seance seance ||
                ComboAdherent.SelectedItem is not Adherent adherent)
            {
                MessageStatut.Text = "Choisissez une séance et un adhérent.";
                return;
            }

            if (SeanceSingleton.Instance.InscrireAdherent(seance.IdSeance, adherent.NumeroIdentification))
            {
                MessageStatut.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Green);
                MessageStatut.Text = "Inscription effectuée avec succès.";
                ComboSeance.ItemsSource = SeanceSingleton.Instance.GetSeances();
            }
            else
            {
                MessageStatut.Text = "Inscription impossible : " + SeanceSingleton.Instance.MessageErreur;
            }
        }

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AffichageSeance));
        }
    }
}
