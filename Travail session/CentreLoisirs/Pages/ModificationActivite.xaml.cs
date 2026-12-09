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
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ModificationActivite : Page
{
    private int activiteId;

    public ModificationActivite()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is not int id)
        {
            txtErreur.Text = "Impossible de déterminer l'activité à modifier.";
            return;
        }

        activiteId = id;
        cmbTypeActivite.ItemsSource = ActiviteSingleton.Instance.GetTypeActivites();

        Activite activite = ActiviteSingleton.Instance.GetActivite(activiteId);
        if (activite == null)
        {
            txtErreur.Text = "Impossible de charger cette activité.";
            return;
        }

        txtNom.Text = activite.Nom;
        txturlImage.Text = activite.urlImage;
        numCout.Value = (double)activite.CoutOrganisation;
        numPrix.Value = (double)activite.PrixVente;
        cmbTypeActivite.SelectedValue = activite.IdTypeActivite;
    }

    private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AffichageActivite));
    }

    private void BtnModifier_Click(object sender, RoutedEventArgs e)
    {
        if (activiteId <= 0)
        {
            txtErreur.Text = "Impossible de déterminer l'activité à modifier.";
            return;
        }

        if (string.IsNullOrWhiteSpace(txtNom.Text) ||
            double.IsNaN(numCout.Value) ||
            double.IsNaN(numPrix.Value) ||
            numCout.Value < 0 ||
            numPrix.Value < 0 ||
            cmbTypeActivite.SelectedItem is not TypeActivite typeActivite)
        {
            txtErreur.Text = "Veuillez remplir tous les champs obligatoires.";
            return;
        }

        Activite activiteModifiee = new Activite
        {
            IdActivite = activiteId,
            Nom = txtNom.Text.Trim(),
            Type = typeActivite.NomType,
            urlImage = txturlImage.Text.Trim(),
            CoutOrganisation = (decimal)numCout.Value,
            PrixVente = (decimal)numPrix.Value,
            IdTypeActivite = typeActivite.IdTypeActivite
        };

        bool succes = ActiviteSingleton.Instance.ModifierActivite(activiteModifiee);
        if (succes)
        {
            Frame.Navigate(typeof(AffichageActivite));
        }
        else
        {
            txtErreur.Text = "Erreur lors de la modification de l'activité : "
                + ActiviteSingleton.Instance.MessageErreur;
        }
    }
}
