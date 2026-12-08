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

namespace CentreLoisirs.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ModificationCategorie : Page
    {

        private int TypeActiviteId;

        public ModificationCategorie()
        {
            InitializeComponent();
        }


        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not int id)
            {
                txtErreur.Text = "Impossible de déterminer le type d'activité à modifier.";
                return;
            }

            TypeActiviteId = id;
            TypeActivite typeActivite = CategorieSingleton.Instance.GetTypeActivites()
                .FirstOrDefault(c => c.IdTypeActivite == TypeActiviteId);
            if (typeActivite == null)
            {
                txtErreur.Text = "Impossible de charger ce type d'activité.";
                return;
            }

            txtNom.Text = typeActivite.NomType;
        }

        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AffichageCategorie));
        }

        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (TypeActiviteId <= 0)
            {
                txtErreur.Text = "Impossible de déterminer le type d'activité à modifier.";
                return;
            }



            TypeActivite typeActiviteModifie = new TypeActivite
            {
                IdTypeActivite = TypeActiviteId,
                NomType = txtNom.Text.Trim()
            };

            bool succes = CategorieSingleton.Instance.ModifierTypeActivite(typeActiviteModifie);
            if (succes)
            {
                Frame.Navigate(typeof(AffichageCategorie));
            }
            else
            {
                txtErreur.Text = "Erreur lors de la modification du type d'activité.";
            }
        }
    }
}
