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
public sealed partial class AffichageCategorie : Page
{
    private List<TypeActivite> typesActivite = new List<TypeActivite>();
    public AffichageCategorie()
    {
        InitializeComponent();

        ChargerTypesActivite();
    }

    // AFFICHER LES TYPES D'ACTIVITE
    private void ChargerTypesActivite()
    {
        try
        {
            typesActivite = CategorieSingleton.Instance.GetTypeActivites();

            AfficherListe(typesActivite);

            MessageStatut.Text =
                typesActivite.Count + " type(s) d'activité trouvé(s).";
        }
        catch (Exception ex)
        {
            MessageStatut.Text =
                "Erreur lors du chargement des types d'activité.";

            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    // AFFICHER LA LISTE
    private void AfficherListe(List<TypeActivite> liste)
    {
        ListeTypeActivites.ItemsSource = null;
        ListeTypeActivites.ItemsSource = liste;
    }

    // RECHERCHER UN TYPE D'ACTIVITE
    private void RechercheTypeActivite_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        string recherche =
            RechercheTypeActivite.Text.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(recherche))
        {
            AfficherListe(typesActivite);
            MessageStatut.Text =
                typesActivite.Count + " type(s) d'activité trouvé(s).";
            return;
        }

        List<TypeActivite> resultat = typesActivite
            .Where(c =>
                !string.IsNullOrEmpty(c.NomType) &&
                c.NomType.IndexOf(
                    recherche,
                    StringComparison.CurrentCultureIgnoreCase) >= 0)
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
        RechercheTypeActivite.Text = "";
        ChargerTypesActivite();
    }

    // AJOUTER UN TYPE D'ACTIVITE
    private void AjouterTypeActivite_Click(
        object sender,
        RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AjoutCategorie));
    }

    private void ListeTypeActivites_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is TypeActivite typeActivite)
            OuvrirModification(typeActivite);
    }



    // MODIFIER UN TYPE D'ACTIVITE
    private void Modifier_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button bouton &&
            bouton.DataContext is TypeActivite typeActivite)
        {
            OuvrirModification(typeActivite);
        }
    }

    private void OuvrirModification(TypeActivite typeActivite)
    {
        Frame.Navigate(typeof(ModificationCategorie), typeActivite.IdTypeActivite);
    }

    // SUPPRIMER UN TYPE D'ACTIVITE
    private async void Supprimer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button bouton && bouton.DataContext is TypeActivite typeActivite)
        {
            ContentDialog confirmation = new ContentDialog
            {
                Title = "Supprimer un type d'activité",

                Content = "Voulez-vous vraiment supprimer le type d'activité : "
                          + typeActivite.NomType + " ?",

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
                    CategorieSingleton.Instance.SupprimerTypeActivite(
                        typeActivite.IdTypeActivite);

                if (succes)
                {
                    MessageStatut.Text =
                        "Type d'activité supprimé avec succès.";

                    ChargerTypesActivite();
                }
                else
                {
                    MessageStatut.Text =
                        "Impossible de supprimer ce type d'activité. "
                        + "Vérifiez si des séances y sont associées.";
                }
            }
        }
    }
}
