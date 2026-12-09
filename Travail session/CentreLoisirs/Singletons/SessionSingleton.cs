namespace CentreLoisirs.Singletons
{
    public static class SessionSingleton
    {
        public static event Action? SessionModifiee;

        public static bool EstAdministrateur { get; private set; }
        public static int? IdAdministrateur { get; private set; }

        public static void ConnecterAdministrateur(int idAdministrateur)
        {
            EstAdministrateur = true;
            IdAdministrateur = idAdministrateur;
            SessionModifiee?.Invoke();
        }

        public static void Deconnecter()
        {
            EstAdministrateur = false;
            IdAdministrateur = null;
            SessionModifiee?.Invoke();
        }
    }
}
