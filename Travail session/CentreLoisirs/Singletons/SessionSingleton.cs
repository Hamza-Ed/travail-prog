namespace CentreLoisirs.Singletons
{
    public static class SessionSingleton
    {
        public static bool EstAdministrateur { get; private set; }
        public static int? IdAdministrateur { get; private set; }

        public static void ConnecterAdministrateur(int idAdministrateur)
        {
            EstAdministrateur = true;
            IdAdministrateur = idAdministrateur;
        }

        public static void Deconnecter()
        {
            EstAdministrateur = false;
            IdAdministrateur = null;
        }
    }
}
