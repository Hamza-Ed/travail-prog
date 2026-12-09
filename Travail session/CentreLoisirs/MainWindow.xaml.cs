using CentreLoisirs.Pages;
using CentreLoisirs.Singletons;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            SessionSingleton.SessionModifiee += MettreAJourNavigationAdministrateur;
            MettreAJourNavigationAdministrateur();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            AppWindow.SetIcon("Assets/AppIcon.ico");
        }

        private void MettreAJourNavigationAdministrateur()
        {
            ConnexionAdministrateurItem.Visibility =
                SessionSingleton.EstAdministrateur
                    ? Visibility.Collapsed
                    : Visibility.Visible;

            DeconnexionAdministrateurItem.Visibility =
                SessionSingleton.EstAdministrateur
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
        {
            NavView.IsPaneOpen = !NavView.IsPaneOpen;
        }

        private void TitleBar_BackRequested(TitleBar sender, object args)
        {
            NavFrame.GoBack();
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                NavFrame.Navigate(typeof(SettingsPage));
            }
            else if (args.SelectedItem is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "home":
                        NavFrame.Navigate(typeof(AffichageActivite));
                        break;
                    case "about":
                        NavFrame.Navigate(typeof(AffichageCategorie));
                        break;
                    case "Seances":
                        NavFrame.Navigate(typeof(AffichageSeance));
                        break;
                    case "Statistiques":
                        NavFrame.Navigate(typeof(Statistiques));
                        break;
                    case "Inscription":
                        NavFrame.Navigate(typeof(Inscription));
                        break;
                    case "Login":
                        NavFrame.Navigate(typeof(Login));
                        break;
                    case "Logout":
                        SessionSingleton.Deconnecter();
                        NavView.SelectedItem = NavView.MenuItems[0];
                        NavFrame.Navigate(typeof(AffichageActivite));
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown navigation item tag: {item.Tag}");
                }
            }
        }
    }
}
