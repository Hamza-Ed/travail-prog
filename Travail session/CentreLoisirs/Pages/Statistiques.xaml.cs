using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Globalization;

namespace CentreLoisirs.Pages;

public sealed partial class Statistiques : Page
{
    public Statistiques()
    {
        InitializeComponent();
        ChargerStatistiques();
    }

    private void ChargerStatistiques()
    {
        RapportStatistiques? rapport = SeanceSingleton.Instance.GetRapportStatistiques();
        if (rapport == null)
        {
            txtErreur.Text = "Impossible de charger les statistiques : "
                + SeanceSingleton.Instance.MessageErreur;
            return;
        }

        txtErreur.Text = string.Empty;
        txtActivitePlusSeances.Text = rapport.ActivitesAvecLePlusDeSeances;
        txtNombreMaxSeances.Text = rapport.NombreMaxSeances + " séance(s)";
        txtMoyenneNotesGlobales.Text = rapport.MoyenneNotesToutesActivites.HasValue
            ? rapport.MoyenneNotesToutesActivites.Value.ToString(
                "F2",
                CultureInfo.GetCultureInfo("fr-CA")) + " / 5"
            : "Aucune note disponible";

        ListeStatistiquesActivites.ItemsSource = rapport.Activites;
        ListeStatistiquesMensuelles.ItemsSource = rapport.MoyennesMensuelles;
        txtAucuneActivite.Visibility = rapport.Activites.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
        txtAucunMois.Visibility = rapport.MoyennesMensuelles.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void Actualiser_Click(object sender, RoutedEventArgs e)
    {
        ChargerStatistiques();
    }
}
