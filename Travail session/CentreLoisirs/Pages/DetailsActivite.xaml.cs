using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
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
public sealed partial class DetailsActivite : Page
{
    private int activiteId;
    public DetailsActivite()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is not int id || id <= 0)
        {
            txtErreur.Text = "Impossible de déterminer l'activité à afficher.";
            return;
        }

        activiteId = id;
        ChargerDetails();
    }

    private void ChargerDetails()
    {
        {
            
            Activite activite = ActiviteSingleton.Instance.GetActivite(activiteId);

            
            if (activite == null)
            {
                txtErreur.Text = "Impossible de charger cette activité.";
                return;
            }

            
            txtId.Text = "Identifiant : " + activite.IdActivite;
            txtNom.Text = activite.Nom;
            txtTypeActivite.Text = string.IsNullOrWhiteSpace(activite.Type)
                ? "Type d'activité inconnu (ID : " + activite.IdTypeActivite + ")"
                : "Type d'activité : " + activite.Type;

            txtCout.Text = activite.CoutOrganisation.ToString("C");
            txtPrix.Text = activite.PrixVente.ToString("C");

            decimal benefice = activite.PrixVente - activite.CoutOrganisation;
            txtBenefice.Text = benefice.ToString("C");

            txtMoyenne.Text = activite.NoteMoyenne.ToString("F2") + " / 5";

            
            if (string.IsNullOrWhiteSpace(activite.urlImage))
            {
                txturlImage.Text = "Aucune image";
            }
            else
            {
                txturlImage.Text = activite.urlImage;
            }

            //Charger image
            imgActivite.Source = null;

            if (!string.IsNullOrWhiteSpace(activite.urlImage))
            {
                Uri imageUri;

                if (Uri.TryCreate(activite.urlImage, UriKind.Absolute, out imageUri))
                {
                    imgActivite.Source = new BitmapImage(imageUri);
                }
                else
                {
                    txtErreur.Text = "L'URL de l'image de cette activité est invalide.";
                }
            }
        }
    }

    private void BtnRetour_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AffichageActivite));
    }
}
