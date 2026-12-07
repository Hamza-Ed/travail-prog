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
    private List<Categorie> categories = new List<Categorie>();
    public AffichageCategorie()
    {
        InitializeComponent();

        ChargerCategories();
    }

    // AFFICHER LES CATEGORIES
    private void ChargerCategories()
    {
        try
        {
            categories = CategorieSingleton.Instance.GetCategories();

            AfficherListe(categories);

            MessageStatut.Text =
                categories.Count + " catégorie(s) trouvée(s).";
        }
        catch (Exception ex)
        {
            MessageStatut.Text =
                "Erreur lors du chargement des catégories.";

            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    // AFFICHER LA LISTE
    private void AfficherListe(List<Categorie> liste)
    {
        ListeCategories.ItemsSource = null;
        ListeCategories.ItemsSource = liste;
    }

    // RECHERCHER UNE CATEGORIE
    private void RechercheCategorie_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        string recherche =
            RechercheCategorie.Text.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(recherche))
        {
            AfficherListe(categories);
            MessageStatut.Text =
                categories.Count + " catégorie(s) trouvée(s).";
            return;
        }

        List<Categorie> resultat = categories
            .Where(c =>
                !string.IsNullOrEmpty(c.NomCategorie) &&
                c.NomCategorie.IndexOf(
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
        RechercheCategorie.Text = "";
        ChargerCategories();
    }

    // AJOUTER UNE CATEGORIE
    private void AjouterCategorie_Click(
        object sender,
        RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AjoutCategorie));
    }

    private void ListeCategories_ItemClick  (object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is Categorie categorie)
            OuvrirModification(categorie);
    }



    // MODIFIER UNE CATEGORIE
    private void Modifier_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button bouton &&
            bouton.DataContext is Categorie categorie)
        {
            OuvrirModification(categorie);
        }
    }

    private void OuvrirModification(Categorie categorie)
    {
        Frame.Navigate(typeof(ModificationCategorie), categorie.IdCategorie);
    }

    // SUPPRIMER UNE CATEGORIE
    private async void Supprimer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button bouton && bouton.DataContext is Categorie categorie)
        {
            ContentDialog confirmation = new ContentDialog
            {
                Title = "Supprimer une catégorie",

                Content = "Voulez-vous vraiment supprimer la catégorie : "
                          + categorie.NomCategorie + " ?",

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
                    CategorieSingleton.Instance.SupprimerCategorie(
                        categorie.IdCategorie);

                if (succes)
                {
                    MessageStatut.Text =
                        "Catégorie supprimée avec succès.";

                    ChargerCategories();
                }
                else
                {
                    MessageStatut.Text =
                        "Impossible de supprimer cette catégorie. "
                        + "Vérifiez si des séances y sont associées.";
                }
            }
        }
    }
}
