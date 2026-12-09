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
using System.Globalization;
using System.Linq;
using Windows.Storage.Pickers;
using WinRT.Interop;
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


        private void AfficherListe(List<Activite> liste)
        {
            ListeActivites.ItemsSource = null;
            ListeActivites.ItemsSource = liste;
        }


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


        private void Actualiser_Click(
            object sender,
            RoutedEventArgs e)
        {
            RechercheActivite.Text = "";
            ChargerActivites();
        }


        private async void ExporterCsv_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FileSavePicker();
            var hWnd = WindowNative.GetWindowHandle(
                ((CentreLoisirs.App)Application.Current).MainWindow!);
            InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Activites";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string> { ".csv" });

            Windows.Storage.StorageFile fichier = await picker.PickSaveFileAsync();
            if (fichier != null)
            {
                var lignes = new List<string>
                {
                    LigneCsv(
                        "IdActivite",
                        "IdTypeActivite",
                        "Nom",
                        "Type",
                        "UrlImage",
                        "CoutOrganisation",
                        "PrixVente",
                        "NoteMoyenne")
                };

                foreach (Activite activite in activites)
                {
                    lignes.Add(LigneCsv(
                        activite.IdActivite.ToString(CultureInfo.InvariantCulture),
                        activite.IdTypeActivite.ToString(CultureInfo.InvariantCulture),
                        activite.Nom,
                        activite.Type,
                        activite.urlImage,
                        activite.CoutOrganisation.ToString(CultureInfo.InvariantCulture),
                        activite.PrixVente.ToString(CultureInfo.InvariantCulture),
                        activite.NoteMoyenne.ToString(CultureInfo.InvariantCulture)));
                }

                string contenuCsv = string.Join(Environment.NewLine, lignes);
                using (var flux = await fichier.OpenAsync(Windows.Storage.FileAccessMode.ReadWrite))
                {
                    flux.Size = 0;
                    flux.Seek(0);

                    using (var writer = new Windows.Storage.Streams.DataWriter(flux))
                    {
                        writer.UnicodeEncoding = Windows.Storage.Streams.UnicodeEncoding.Utf8;
                        writer.WriteString(contenuCsv);
                        await writer.StoreAsync();
                        await writer.FlushAsync();
                    }
                }
            }
        }

        private static string LigneCsv(params string[] champs)
        {
            return string.Join(";", champs.Select(champ =>
                "\"" + (champ ?? string.Empty).Replace("\"", "\"\"") + "\""));
        }


        private void AjouterActivite_Click(
            object sender,
            RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutActivite));
        }


        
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

