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

        private readonly string connectionString = "Server=cours.cegep3r.info;Database=a2026_420345ri_gr2_2363826-hamza-ed-daoudy;Uid=2363826;Pwd=2363826;";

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

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.CommandText = @"
                    SELECT
                        a.id_activite,
                        a.nom,
                        COALESCE(c.nom_categorie, '') AS nom_categorie,
                        a.image_url,
                        a.cout,
                        a.prix,
                        a.id_categorie,
                        COALESCE(AVG(p.note), 0) AS moyenne_notes
                    FROM activite a
                    LEFT JOIN categorie c
                        ON a.id_categorie = c.id_categorie
                    LEFT JOIN seance s
                        ON a.id_activite = s.id_activite
                    LEFT JOIN participation p
                        ON s.id_seance = p.id_seance
                    GROUP BY
                        a.id_activite,
                        a.nom,
                        c.nom_categorie,
                        a.image_url,
                        a.cout,
                        a.prix,
                        a.id_categorie";

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    Activite activite = new Activite
                    {
                        IdActivite = r.GetInt32("id_activite"),
                        Nom = r.GetString("nom"),
                        NomCategorie = r.GetString("nom_categorie"),
                        ImageUrl = r.GetString("image_url"),
                        Cout = r.GetDecimal("cout"),
                        Prix = r.GetDecimal("prix"),
                        IdCategorie = r.GetInt32("id_categorie"),
                        MoyenneNotes = r.GetDouble("moyenne_notes")
                    };

                    activites.Add(activite);
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return activites;
        }

        // AFFICHER UNE ACTIVITE PAR SON ID
        public Activite GetActivite(int id)
        {
            Activite activite = null;

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    SELECT
                        a.id_activite,
                        a.nom,
                        COALESCE(c.nom_categorie, '') AS nom_categorie,
                        a.image_url,
                        a.cout,
                        a.prix,
                        a.id_categorie,
                        COALESCE(AVG(p.note), 0) AS moyenne_notes
                    FROM activite a
                    LEFT JOIN categorie c
                        ON a.id_categorie = c.id_categorie
                    LEFT JOIN seance s
                        ON a.id_activite = s.id_activite
                    LEFT JOIN participation p
                        ON s.id_seance = p.id_seance
                    WHERE a.id_activite = @id
                    GROUP BY
                        a.id_activite,
                        a.nom,
                        c.nom_categorie,
                        a.image_url,
                        a.cout,
                        a.prix,
                        a.id_categorie";

                commande.Parameters.AddWithValue("@id", id);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                if (r.Read())
                {
                    activite = new Activite
                    {
                        IdActivite = r.GetInt32("id_activite"),
                        Nom = r.GetString("nom"),
                        NomCategorie = r.GetString("nom_categorie"),
                        ImageUrl = r.GetString("image_url"),
                        Cout = r.GetDecimal("cout"),
                        Prix = r.GetDecimal("prix"),
                        IdCategorie = r.GetInt32("id_categorie"),
                        MoyenneNotes = r.GetDouble("moyenne_notes")
                    };
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return activite;
        }

        // AFFICHER LES CATEGORIES
        public List<Categorie> GetCategories()
        {
            List<Categorie> categories = new List<Categorie>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande =
                    new MySqlCommand(
                        "SELECT id_categorie, nom_categorie FROM categorie",
                        con);

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    categories.Add(new Categorie
                    {
                        IdCategorie = r.GetInt32("id_categorie"),
                        NomCategorie = r.GetString("nom_categorie")
                    });
                }
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return categories;
        }

        // AJOUTER UNE ACTIVITE
        public bool AjouterActivite(Activite activite)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    INSERT INTO activite
                    (nom, type, image_url, cout, prix, id_categorie)
                    VALUES
                    (@nom, @type, @image, @cout, @prix, @categorie)";

                commande.Parameters.AddWithValue("@nom", activite.Nom);
                commande.Parameters.AddWithValue("@type", activite.NomCategorie);
                commande.Parameters.AddWithValue("@image", activite.ImageUrl);
                commande.Parameters.AddWithValue("@cout", activite.Cout);
                commande.Parameters.AddWithValue("@prix", activite.Prix);
                commande.Parameters.AddWithValue("@categorie", activite.IdCategorie);

                con.Open();

                int i = commande.ExecuteNonQuery();

                return i > 0;
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // MODIFIER UNE ACTIVITE
        public bool ModifierActivite(Activite activite)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    UPDATE activite
                    SET
                        nom = @nom,
                        type = @type,
                        image_url = @image,
                        cout = @cout,
                        prix = @prix,
                        id_categorie = @categorie
                    WHERE id_activite = @id";

                commande.Parameters.AddWithValue("@nom", activite.Nom);
                commande.Parameters.AddWithValue("@type", activite.NomCategorie);
                commande.Parameters.AddWithValue("@image", activite.ImageUrl);
                commande.Parameters.AddWithValue("@cout", activite.Cout);
                commande.Parameters.AddWithValue("@prix", activite.Prix);
                commande.Parameters.AddWithValue("@categorie", activite.IdCategorie);
                commande.Parameters.AddWithValue("@id", activite.IdActivite);

                con.Open();

                int i = commande.ExecuteNonQuery();

                return i > 0;
            }
            catch (MySqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        // SUPPRIMER UNE ACTIVITE
        public bool SupprimerActivite(int id)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText =
                    "DELETE FROM activite WHERE id_activite = @id";

                commande.Parameters.AddWithValue("@id", id);

                con.Open();

                int i = commande.ExecuteNonQuery();

                return i > 0;
            }
            catch (MySqlException ex)
            {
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
                        a.id_activite,
                        a.nom,
                        COALESCE(c.nom_categorie, '') AS nom_categorie,
                        a.image_url,
                        a.cout,
                        a.prix,
                        a.id_categorie
                    FROM activite a
                    LEFT JOIN categorie c
                        ON a.id_categorie = c.id_categorie
                    WHERE a.nom LIKE @nom";

                commande.Parameters.AddWithValue("@nom", "%" + nom + "%");

                con.Open();

                using MySqlDataReader r = commande.ExecuteReader();

                while (r.Read())
                {
                    activites.Add(new Activite
                    {
                        IdActivite = r.GetInt32("id_activite"),
                        Nom = r.GetString("nom"),
                        NomCategorie = r.GetString("nom_categorie"),
                        ImageUrl = r.GetString("image_url"),
                        Cout = r.GetDecimal("cout"),
                        Prix = r.GetDecimal("prix"),
                        IdCategorie = r.GetInt32("id_categorie")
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