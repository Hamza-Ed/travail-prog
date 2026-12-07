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
        cmbCategorie.ItemsSource = ActiviteSingleton.Instance.GetCategories();

        Activite activite = ActiviteSingleton.Instance.GetActivite(activiteId);
        if (activite == null)
        {
            txtErreur.Text = "Impossible de charger cette activité.";
            return;
        }

        txtNom.Text = activite.Nom;
        txtImageUrl.Text = activite.ImageUrl;
        numCout.Value = (double)activite.Cout;
        numPrix.Value = (double)activite.Prix;
        cmbCategorie.SelectedValue = activite.IdCategorie;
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
            cmbCategorie.SelectedItem is not Categorie categorie)
        {
            txtErreur.Text = "Veuillez remplir tous les champs obligatoires.";
            return;
        }

        Activite activiteModifiee = new Activite
        {
            IdActivite = activiteId,
            Nom = txtNom.Text.Trim(),
            NomCategorie = categorie.NomCategorie,
            ImageUrl = txtImageUrl.Text.Trim(),
            Cout = (decimal)numCout.Value,
            Prix = (decimal)numPrix.Value,
            IdCategorie = categorie.IdCategorie
        };

        bool succes = ActiviteSingleton.Instance.ModifierActivite(activiteModifiee);
        if (succes)
        {
            Frame.Navigate(typeof(AffichageActivite));
        }
        else
        {
            txtErreur.Text = "Erreur lors de la modification de l'activité.";
        }
    }
}
