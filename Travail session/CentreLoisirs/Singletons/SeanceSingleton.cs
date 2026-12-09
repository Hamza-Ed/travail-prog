using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using CentreLoisirs.Models;

namespace CentreLoisirs.Singletons
{
    public class SeanceSingleton
    {
        private static SeanceSingleton instance;

        private readonly string connectionString = "server=cours.cegep3r.info;uid=2376097;password=2376097;database=a2026_420335-345ri_eq7";


        public string MessageErreur { get; private set; }

        private SeanceSingleton() { }

        public static SeanceSingleton Instance
        {
            get
            {
                if (instance == null)
                    instance = new SeanceSingleton();

                return instance;
            }
        }

        public RapportStatistiques? GetRapportStatistiques()
        {
            MessageErreur = string.Empty;
            RapportStatistiques rapport = new RapportStatistiques();

            try
            {
                using MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();

                using (MySqlCommand commande = new MySqlCommand(@"
                    SELECT
                        a.idActivite,
                        a.nom,
                        COALESCE(a.prixVente, 0) AS prixParParticipant,
                        COUNT(DISTINCT s.idSeance) AS nombreSeances,
                        COUNT(i.numeroIdentification) AS nombreParticipants,
                        AVG(i.noteAppreciation) AS moyenneNotes
                    FROM Activite a
                    LEFT JOIN Seance s
                        ON s.idActivite = a.idActivite
                    LEFT JOIN InscriptionSeance i
                        ON i.idSeance = s.idSeance
                    GROUP BY a.idActivite, a.nom, a.prixVente
                    ORDER BY a.nom", con))
                using (MySqlDataReader lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        rapport.Activites.Add(new StatistiqueActivite
                        {
                            NomActivite = lecteur.GetString("nom"),
                            PrixParParticipant = lecteur.GetDecimal("prixParParticipant"),
                            NombreSeances = lecteur.GetInt32("nombreSeances"),
                            NombreParticipants = lecteur.GetInt32("nombreParticipants"),
                            MoyenneNotes = lecteur.IsDBNull(lecteur.GetOrdinal("moyenneNotes"))
                                ? null
                                : lecteur.GetDouble("moyenneNotes")
                        });
                    }
                }

                if (rapport.Activites.Count > 0)
                {
                    rapport.NombreMaxSeances = rapport.Activites.Max(a => a.NombreSeances);
                    if (rapport.NombreMaxSeances > 0)
                    {
                        rapport.ActivitesAvecLePlusDeSeances = rapport.Activites
                            .First(a => a.NombreSeances == rapport.NombreMaxSeances)
                            .NomActivite;
                    }
                }

                using (MySqlCommand commande = new MySqlCommand(@"
                    SELECT AVG(noteAppreciation)
                    FROM InscriptionSeance
                    WHERE noteAppreciation IS NOT NULL", con))
                {
                    object resultat = commande.ExecuteScalar();
                    if (resultat != null && resultat != DBNull.Value)
                        rapport.MoyenneNotesToutesActivites = Convert.ToDouble(resultat);
                }

                using (MySqlCommand commande = new MySqlCommand(@"
                    SELECT YEAR(seances.dateHeureDebut) AS annee,
                           MONTH(seances.dateHeureDebut) AS mois,
                           AVG(seances.nombreParticipants) AS moyenneParticipants
                    FROM (
                        SELECT s.idSeance, s.dateHeureDebut,
                               COUNT(i.numeroIdentification) AS nombreParticipants
                        FROM Seance s
                        LEFT JOIN InscriptionSeance i
                            ON i.idSeance = s.idSeance
                        GROUP BY s.idSeance, s.dateHeureDebut
                    ) seances
                    GROUP BY YEAR(seances.dateHeureDebut), MONTH(seances.dateHeureDebut)
                    ORDER BY annee, mois", con))
                using (MySqlDataReader lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        int annee = lecteur.GetInt32("annee");
                        int mois = lecteur.GetInt32("mois");
                        rapport.MoyennesMensuelles.Add(new StatistiqueMois
                        {
                            Mois = new DateTime(annee, mois, 1).ToString(
                                "MMMM yyyy",
                                CultureInfo.GetCultureInfo("fr-CA")),
                            MoyenneParticipants = lecteur.GetDouble("moyenneParticipants")
                        });
                    }
                }

                return rapport;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return null;
            }
        }

        // AFFICHER TOUTES LES SEANCES
        public List<Seance> GetSeances()
        {
            List<Seance> seances = new List<Seance>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.CommandText = @"
                    SELECT
                        s.idSeance,
                        s.idActivite,
                        a.nom,
                        s.dateHeureDebut,
                        s.dateHeureFin,
                        s.nbPlacesMax,
                        s.nbPlacesOccupees,
                        s.nbPlaceDisponible
                    FROM Seance s
                    INNER JOIN Activite a
                        ON s.idActivite = a.idActivite
                    ORDER BY s.dateHeureDebut";

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    seances.Add(new Seance
                    {
                        IdSeance = r.GetInt32("idSeance"),
                        IdActivite = r.GetInt32("idActivite"),
                        NomActivite = r.GetString("nom"),
                        DateHeureDebut = r.GetDateTime("dateHeureDebut"),
                        DateHeureFin = r.GetDateTime("dateHeureFin"),
                        NbPlacesMax = r.GetInt32("nbPlacesMax"),
                        NbPlacesOccupees = r.GetInt32("nbPlacesOccupees"),
                    });
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return seances;
        }

        // AFFICHER UNE SEANCE PAR SON ID
        public Seance GetSeance(int id)
        {
            Seance seance = null;
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.CommandText = @"
                    SELECT
                        s.idSeance,
                        s.idActivite,
                        a.nom,
                        s.dateHeureDebut,
                        s.dateHeureFin,
                        s.nbPlacesMax,
                        s.nbPlacesOccupees,
                        s.nbPlaceDisponible
                    FROM Seance s
                    INNER JOIN Activite a
                        ON s.idActivite = a.idActivite
                    WHERE s.idSeance = @id";

                commande.Parameters.AddWithValue("@id", id);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                if (r.Read())
                {
                    seance = new Seance
                    {
                        IdSeance = r.GetInt32("idSeance"),
                        IdActivite = r.GetInt32("idActivite"),
                        NomActivite = r.GetString("nom"),
                        DateHeureDebut = r.GetDateTime("dateHeureDebut"),
                        DateHeureFin = r.GetDateTime("dateHeureFin"),
                        NbPlacesMax = r.GetInt32("nbPlacesMax"),
                        NbPlacesOccupees = r.GetInt32("nbPlacesOccupees"),
                    };
                }
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return seance;
        }

        // AFFICHER LES ADHERENTS INSCRITS A UNE SEANCE
        public List<Adherent> GetAdherentsInscrits(int idSeance)
        {
            List<Adherent> adherents = new List<Adherent>();
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();
                commande.Connection = con;
                commande.CommandText = @"
                    SELECT a.numeroIdentification, a.prenom, a.nom
                    FROM InscriptionSeance i
                    INNER JOIN Adherent a
                        ON i.numeroIdentification = a.numeroIdentification
                    WHERE i.idSeance = @idSeance
                    ORDER BY a.nom, a.prenom";
                commande.Parameters.AddWithValue("@idSeance", idSeance);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();
                while (r.Read())
                {
                    adherents.Add(new Adherent
                    {
                        NumeroIdentification = r.GetString("numeroIdentification"),
                        Prenom = r.GetString("prenom"),
                        Nom = r.GetString("nom")
                    });
                }
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return adherents;
        }

        // AFFICHER LES ACTIVITES (POUR LE CHOIX)
        public List<Activite> GetActivitesChoix()
        {
            List<Activite> activites = new List<Activite>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande =
                    new MySqlCommand(
                        "SELECT idActivite, nom FROM Activite ORDER BY nom",
                        con);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    activites.Add(new Activite
                    {
                        IdActivite = r.GetInt32("idActivite"),
                        Nom = r.GetString("nom")
                    });
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return activites;
        }

        // AFFICHER LES ADHERENTS (POUR LE CHOIX)
        public List<Adherent> GetAdherentsChoix()
        {
            List<Adherent> adherents = new List<Adherent>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande =
                    new MySqlCommand(
                        "SELECT numeroIdentification, prenom, nom FROM Adherent ORDER BY nom, prenom",
                        con);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    adherents.Add(new Adherent
                    {
                        NumeroIdentification = r.GetString("numeroIdentification"),
                        Prenom = r.GetString("prenom"),
                        Nom = r.GetString("nom")
                    });
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return adherents;
        }

        public bool InscrireAdherent(int idSeance, string numeroIdentification)
        {
            MessageErreur = string.Empty;

            try
            {
                using MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();

                using MySqlTransaction transaction = con.BeginTransaction();
                using MySqlCommand verification = new MySqlCommand(@"
                    SELECT s.nbPlacesMax, s.nbPlacesOccupees,
                           EXISTS (SELECT 1 FROM InscriptionSeance
                                   WHERE idSeance = @idSeance
                                     AND numeroIdentification = @numero) AS dejaInscrit
                    FROM Seance s
                    WHERE s.idSeance = @idSeance
                    FOR UPDATE", con, transaction);
                verification.Parameters.AddWithValue("@idSeance", idSeance);
                verification.Parameters.AddWithValue("@numero", numeroIdentification);

                using MySqlDataReader lecteur = verification.ExecuteReader();
                if (!lecteur.Read())
                {
                    MessageErreur = "La séance sélectionnée n'existe pas.";
                    return false;
                }

                int placesMax = lecteur.GetInt32("nbPlacesMax");
                int placesOccupees = lecteur.GetInt32("nbPlacesOccupees");
                bool dejaInscrit = lecteur.GetBoolean("dejaInscrit");
                lecteur.Close();

                if (dejaInscrit)
                {
                    MessageErreur = "Cet adhérent est déjà inscrit à cette séance.";
                    return false;
                }

                if (placesOccupees >= placesMax)
                {
                    MessageErreur = "Cette séance est complète.";
                    return false;
                }

                using MySqlCommand inscription = new MySqlCommand(@"
                    INSERT INTO InscriptionSeance
                    (numeroIdentification, idSeance)
                    VALUES (@numero, @idSeance)", con, transaction);
                inscription.Parameters.AddWithValue("@numero", numeroIdentification);
                inscription.Parameters.AddWithValue("@idSeance", idSeance);
                inscription.ExecuteNonQuery();

                using MySqlCommand miseAJour = new MySqlCommand(@"
                    UPDATE Seance
                    SET nbPlacesOccupees = nbPlacesOccupees + 1,
                        nbPlaceDisponible = nbPlacesMax - (nbPlacesOccupees + 1)
                    WHERE idSeance = @idSeance", con, transaction);
                miseAJour.Parameters.AddWithValue("@idSeance", idSeance);
                miseAJour.ExecuteNonQuery();

                transaction.Commit();
                return true;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // AFFICHER LES NUMEROS DES ADHERENTS INSCRITS A UNE SEANCE
        public List<string> GetNumerosInscrits(int idSeance)
        {
            List<string> numeros = new List<string>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.CommandText =
                    "SELECT numeroIdentification FROM InscriptionSeance WHERE idSeance = @id";

                commande.Parameters.AddWithValue("@id", idSeance);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    numeros.Add(r.GetString("numeroIdentification"));
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return numeros;
        }

        // AJOUTER UNE SEANCE (AVEC SES INSCRIPTIONS)
        public bool AjouterSeance(Seance seance, List<string> numeros)
        {
            MessageErreur = null;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                con.Open();

                using MySqlTransaction transaction = con.BeginTransaction();

                // idSeance n'est pas AUTO_INCREMENT : on calcule le prochain id
                using MySqlCommand commandeId = new MySqlCommand();
                commandeId.Connection = con;
                commandeId.Transaction = transaction;
                commandeId.CommandText =
                    "SELECT COALESCE(MAX(idSeance), 0) + 1 FROM Seance";

                int nouvelId = Convert.ToInt32(commandeId.ExecuteScalar());

                using MySqlCommand commande = new MySqlCommand();
                commande.Connection = con;
                commande.Transaction = transaction;
                commande.CommandText = @"
                    INSERT INTO Seance
                    (idSeance, idActivite, dateHeureDebut, dateHeureFin,
                     nbPlacesMax, nbPlacesOccupees, nbPlaceDisponible)
                    VALUES
                    (@id, @activite, @debut, @fin, @max, @occupees, @dispo)";

                commande.Parameters.AddWithValue("@id", nouvelId);
                commande.Parameters.AddWithValue("@activite", seance.IdActivite);
                commande.Parameters.AddWithValue("@debut", seance.DateHeureDebut);
                commande.Parameters.AddWithValue("@fin", seance.DateHeureFin);
                commande.Parameters.AddWithValue("@max", seance.NbPlacesMax);
                commande.Parameters.AddWithValue("@occupees", numeros.Count);
                commande.Parameters.AddWithValue("@dispo", seance.NbPlacesMax - numeros.Count);

                commande.ExecuteNonQuery();

                InsererInscriptions(con, transaction, nouvelId, numeros);

                transaction.Commit();

                return true;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // MODIFIER UNE SEANCE (AVEC SES INSCRIPTIONS)
        public bool ModifierSeance(Seance seance, List<string> numeros)
        {
            MessageErreur = null;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                con.Open();

                using MySqlTransaction transaction = con.BeginTransaction();

                // On remplace les inscriptions par la nouvelle sélection
                using MySqlCommand commandeSuppression = new MySqlCommand();
                commandeSuppression.Connection = con;
                commandeSuppression.Transaction = transaction;
                commandeSuppression.CommandText =
                    "DELETE FROM InscriptionSeance WHERE idSeance = @id";
                commandeSuppression.Parameters.AddWithValue("@id", seance.IdSeance);
                commandeSuppression.ExecuteNonQuery();

                InsererInscriptions(con, transaction, seance.IdSeance, numeros);

                // Le trigger trigPlaceRestante recalcule nbPlaceDisponible
                using MySqlCommand commande = new MySqlCommand();
                commande.Connection = con;
                commande.Transaction = transaction;
                commande.CommandText = @"
                    UPDATE Seance
                    SET
                        idActivite = @activite,
                        dateHeureDebut = @debut,
                        dateHeureFin = @fin,
                        nbPlacesMax = @max,
                        nbPlacesOccupees = @occupees
                    WHERE idSeance = @id";

                commande.Parameters.AddWithValue("@activite", seance.IdActivite);
                commande.Parameters.AddWithValue("@debut", seance.DateHeureDebut);
                commande.Parameters.AddWithValue("@fin", seance.DateHeureFin);
                commande.Parameters.AddWithValue("@max", seance.NbPlacesMax);
                commande.Parameters.AddWithValue("@occupees", numeros.Count);
                commande.Parameters.AddWithValue("@id", seance.IdSeance);

                commande.ExecuteNonQuery();

                transaction.Commit();

                return true;
            }
            catch (MySqlException ex)
            {
                MessageErreur = ex.Message;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // SUPPRIMER UNE SEANCE (ET SES INSCRIPTIONS)
        public bool SupprimerSeance(int id)
        {
            MessageErreur = null;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                con.Open();

                using MySqlTransaction transaction = con.BeginTransaction();

                using MySqlCommand commandeInscriptions = new MySqlCommand();
                commandeInscriptions.Connection = con;
                commandeInscriptions.Transaction = transaction;
                commandeInscriptions.CommandText =
                    "DELETE FROM InscriptionSeance WHERE idSeance = @id";
                commandeInscriptions.Parameters.AddWithValue("@id", id);
                commandeInscriptions.ExecuteNonQuery();

                using MySqlCommand commande = new MySqlCommand();
                commande.Connection = con;
                commande.Transaction = transaction;
                commande.CommandText =
                    "DELETE FROM Seance WHERE idSeance = @id";
                commande.Parameters.AddWithValue("@id", id);

                int i = commande.ExecuteNonQuery();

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

        // INSCRIRE LES ADHERENTS A UNE SEANCE (METHODE PRIVEE)
        private void InsererInscriptions(
            MySqlConnection con,
            MySqlTransaction transaction,
            int idSeance,
            List<string> numeros)
        {
            foreach (string numero in numeros)
            {
                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.Transaction = transaction;
                commande.CommandText = @"
                    INSERT INTO InscriptionSeance
                    (numeroIdentification, idSeance, noteAppreciation)
                    VALUES
                    (@numero, @seance, NULL)";

                commande.Parameters.AddWithValue("@numero", numero);
                commande.Parameters.AddWithValue("@seance", idSeance);

                commande.ExecuteNonQuery();
            }
        }
    }
}
