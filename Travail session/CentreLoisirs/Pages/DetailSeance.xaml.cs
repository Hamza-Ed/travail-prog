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

namespace CentreLoisirs.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class DetailSeance : Page
{
    public DetailSeance()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is not int idSeance || idSeance <= 0)
        {
            txtErreur.Text = "Impossible de déterminer la séance à afficher.";
            return;
        }

        ChargerDetails(idSeance);
    }

    private void ChargerDetails(int idSeance)
    {
        SeanceSingleton singleton = SeanceSingleton.Instance;
        Seance seance = singleton.GetSeance(idSeance);

        if (seance == null)
        {
            txtErreur.Text = string.IsNullOrWhiteSpace(singleton.MessageErreur)
                ? "Cette séance est introuvable."
                : "Erreur lors du chargement de la séance : " + singleton.MessageErreur;
            return;
        }

        txtSousTitre.Text = seance.NomActivite;
        txtActivite.Text = seance.NomActivite;

        txtDebut.Text = "Début : " + seance.DateHeureDebut.ToString("dd/MM/yyyy HH:mm");
        txtFin.Text = "Fin : " + seance.DateHeureFin.ToString("dd/MM/yyyy HH:mm");
        txtPlacesMax.Text = "Nombre maximal de places : " + seance.NbPlacesMax;
        txtPlacesOccupees.Text = "Places occupées : " + seance.NbPlacesOccupees;
        txtPlacesDisponibles.Text = "Places disponibles : " + seance.NbPlacesDisponibles;

        List<Adherent> participants = singleton.GetAdherentsInscrits(idSeance);
        if (!string.IsNullOrWhiteSpace(singleton.MessageErreur))
        {
            txtErreur.Text = "Erreur lors du chargement des participants : " + singleton.MessageErreur;
            return;
        }

        ListeParticipants.ItemsSource = participants;
        txtParticipantsStatut.Text = participants.Count == 0
            ? "Aucun participant n'est inscrit à cette séance."
            : participants.Count + " participant(s) inscrit(s).";
    }

    private void Retour_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AffichageSeance));
    }
}
