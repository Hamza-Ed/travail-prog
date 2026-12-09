using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

using CentreLoisirs.Models;
using MySql.Data.MySqlClient;

namespace CentreLoisirs.Singletons
{
    public class ActiviteSingleton
    {
        private static ActiviteSingleton instance;

        private readonly string connectionString = "server=cours.cegep3r.info;uid=2376097;password=2376097;database=a2026_420335-345ri_eq7";

        public string MessageErreur { get; private set; } = string.Empty;

        //private readonly string connectionString = "server=cours.cegep3r.info;uid=2376097;password=2376097;database=a2026_420335-345ri_eq7";

        private ActiviteSingleton() { }

        // Retourne l'instance du singleton
        public static ActiviteSingleton Instance
        {
            get
            {
                if (instance == null)
                    instance = new ActiviteSingleton();

                return instance;
            }
        }

        // AFFICHER TOUTES LES ACTIVITES
        public List<Activite> GetActivites()
        {
            List<Activite> activites = new List<Activite>();
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.CommandText = @"
                    SELECT
                        a.idActivite,
                        a.idAdministrateur,
                        a.nom,
                        COALESCE(t.nomType, '') AS nomType,
                        COALESCE(a.urlImage, '') AS urlImage,
                        COALESCE(a.coutOrganisation, 0) AS coutOrganisation,
                        COALESCE(a.prixVente, 0) AS prixVente,
                        a.idTypeActivite,
                        COALESCE((
                            SELECT AVG(i.noteAppreciation)
                            FROM Seance s
                            INNER JOIN InscriptionSeance i
                                ON i.idSeance = s.idSeance
                            WHERE s.idActivite = a.idActivite
                              AND i.noteAppreciation IS NOT NULL
                        ), 0) AS moyenne_notes
                    FROM Activite a
                    LEFT JOIN TypeActivite t
                        ON a.idTypeActivite = t.idTypeActivite";

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    Activite activite = new Activite
                    {
                        IdActivite = r.GetInt32("idActivite"),
                        IdAdministrateur = r.GetInt32("idAdministrateur"),
                        Nom = r.GetString("nom"),
                        Type = r.GetString("nomType"),
                        urlImage = r.GetString("urlImage"),
                        CoutOrganisation = r.GetDecimal("coutOrganisation"),
                        PrixVente = r.GetDecimal("prixVente"),
                        IdTypeActivite = r.GetInt32("idTypeActivite"),
                        NoteMoyenne = r.GetDouble("moyenne_notes")
                    };

                    activites.Add(activite);
                }
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return activites;
        }

        // AFFICHER UNE ACTIVITE PAR SON ID
        public Activite GetActivite(int id)
        {
            Activite activite = null;
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    SELECT
                        a.idActivite,
                        a.idAdministrateur,
                        a.nom,
                        COALESCE(t.nomType, '') AS nomType,
                        COALESCE(a.urlImage, '') AS urlImage,
                        COALESCE(a.coutOrganisation, 0) AS coutOrganisation,
                        COALESCE(a.prixVente, 0) AS prixVente,
                        a.idTypeActivite,
                        COALESCE((
                            SELECT AVG(i.noteAppreciation)
                            FROM Seance s
                            INNER JOIN InscriptionSeance i
                                ON i.idSeance = s.idSeance
                            WHERE s.idActivite = a.idActivite
                              AND i.noteAppreciation IS NOT NULL
                        ), 0) AS moyenne_notes
                    FROM Activite a
                    LEFT JOIN TypeActivite t
                        ON a.idTypeActivite = t.idTypeActivite
                    WHERE a.idActivite = @id";

                commande.Parameters.AddWithValue("@id", id);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                if (r.Read())
                {
                    activite = new Activite
                    {
                        IdActivite = r.GetInt32("idActivite"),
                        IdAdministrateur = r.GetInt32("idAdministrateur"),
                        Nom = r.GetString("nom"),
                        Type = r.GetString("nomType"),
                        urlImage = r.GetString("urlImage"),
                        CoutOrganisation = r.GetDecimal("coutOrganisation"),
                        PrixVente = r.GetDecimal("prixVente"),
                        IdTypeActivite = r.GetInt32("idTypeActivite"),
                        NoteMoyenne = r.GetDouble("moyenne_notes")
                    };
                }
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return activite;
        }

        // AFFICHER LES TYPES D'ACTIVITE
        public List<TypeActivite> GetTypeActivites()
        {
            List<TypeActivite> typesActivite = new List<TypeActivite>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande =
                    new MySqlCommand(
                        "SELECT idTypeActivite, nomType FROM TypeActivite",
                        con);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    typesActivite.Add(new TypeActivite
                    {
                        IdTypeActivite = r.GetInt32("idTypeActivite"),
                        NomType = r.GetString("nomType")
                    });
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return typesActivite;
        }

        // AJOUTER UNE ACTIVITE
        public bool AjouterActivite(Activite activite)
        {
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    INSERT INTO Activite
                    (idAdministrateur, nom, urlImage, coutOrganisation, prixVente, idTypeActivite)
                    VALUES
                    (@administrateur, @nom, @image, @cout, @prix, @typeActivite)";

                commande.Parameters.AddWithValue("@administrateur", activite.IdAdministrateur);
                commande.Parameters.AddWithValue("@nom", activite.Nom);
                commande.Parameters.AddWithValue("@image", activite.urlImage);
                commande.Parameters.AddWithValue("@cout", activite.CoutOrganisation);
                commande.Parameters.AddWithValue("@prix", activite.PrixVente);
                commande.Parameters.AddWithValue("@typeActivite", activite.IdTypeActivite);

                con.Open();

                int i = commande.ExecuteNonQuery();

                return i > 0;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // MODIFIER UNE ACTIVITE
        public bool ModifierActivite(Activite activite)
        {
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    UPDATE Activite
                    SET
                        nom = @nom,
                        urlImage = @image,
                        coutOrganisation = @cout,
                        prixVente = @prix,
                        idTypeActivite = @typeActivite
                    WHERE idActivite = @id";

                commande.Parameters.AddWithValue("@nom", activite.Nom);
                commande.Parameters.AddWithValue("@image", activite.urlImage);
                commande.Parameters.AddWithValue("@cout", activite.CoutOrganisation);
                commande.Parameters.AddWithValue("@prix", activite.PrixVente);
                commande.Parameters.AddWithValue("@typeActivite", activite.IdTypeActivite);
                commande.Parameters.AddWithValue("@id", activite.IdActivite);

                con.Open();

                int i = commande.ExecuteNonQuery();

                return i > 0;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // SUPPRIMER UNE ACTIVITE ET SES SEANCES/INSCRIPTIONS
        public bool SupprimerActivite(int id)
        {
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                con.Open();

                using MySqlTransaction transaction = con.BeginTransaction();

                List<int> idsSeances = new List<int>();

                using MySqlCommand commandeRechercheSeances = new MySqlCommand
                {
                    Connection = con,
                    Transaction = transaction,
                    CommandText = @"
                        SELECT idSeance
                        FROM Seance
                        WHERE idActivite = @id"
                };
                commandeRechercheSeances.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader lecteur = commandeRechercheSeances.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        idsSeances.Add(lecteur.GetInt32("idSeance"));
                    }
                }

                foreach (int idSeance in idsSeances)
                {
                    using MySqlCommand commandeInscriptions = new MySqlCommand
                    {
                        Connection = con,
                        Transaction = transaction,
                        CommandText =
                            "DELETE FROM InscriptionSeance WHERE idSeance = @idSeance"
                    };
                    commandeInscriptions.Parameters.AddWithValue("@idSeance", idSeance);
                    commandeInscriptions.ExecuteNonQuery();
                }

                using MySqlCommand commandeSeances = new MySqlCommand
                {
                    Connection = con,
                    Transaction = transaction,
                    CommandText =
                        "DELETE FROM Seance WHERE idActivite = @id"
                };
                commandeSeances.Parameters.AddWithValue("@id", id);
                commandeSeances.ExecuteNonQuery();

                using MySqlCommand commandeActivite = new MySqlCommand
                {
                    Connection = con,
                    Transaction = transaction,
                    CommandText =
                        "DELETE FROM Activite WHERE idActivite = @id"
                };
                commandeActivite.Parameters.AddWithValue("@id", id);

                int i = commandeActivite.ExecuteNonQuery();

                transaction.Commit();

                return i > 0;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // RECHERCHER UNE ACTIVITE PAR SON NOM
        public List<Activite> RechercherActivite(string nom)
        {
            List<Activite> activites = new List<Activite>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    SELECT
                        a.idActivite,
                        a.nom,
                        COALESCE(t.nomType, '') AS nomType,
                        a.urlImage,
                        a.coutOrganisation,
                        a.prixVente,
                        a.idTypeActivite
                    FROM Activite a
                    LEFT JOIN TypeActivite t
                        ON a.idTypeActivite = t.idTypeActivite
                    WHERE a.nom LIKE @nom";

                commande.Parameters.AddWithValue("@nom", "%" + nom + "%");

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    activites.Add(new Activite
                    {
                        IdActivite = r.GetInt32("idActivite"),
                        Nom = r.GetString("nom"),
                        Type = r.GetString("nomType"),
                        urlImage = r.GetString("urlImage"),
                        CoutOrganisation = r.GetDecimal("coutOrganisation"),
                        PrixVente = r.GetDecimal("prixVente"),
                        IdTypeActivite = r.GetInt32("idTypeActivite")
                    });
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return activites;
        }
    }
}