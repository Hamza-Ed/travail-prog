using CentreLoisirs.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace CentreLoisirs.Singletons
{
    internal class CategorieSingleton
    {
        private static CategorieSingleton instance;

        private readonly string connectionString = "Server=cours.cegep3r.info;Database=a2026_420345ri_gr2_2363826-hamza-ed-daoudy;Uid=2363826;Pwd=2363826;";

        //private readonly string connectionString = "server=cours.cegep3r.info;uid=2376097;password=2376097;database=a2026_420335-345ri_eq7";

        private CategorieSingleton() { }

        // Retourne l'instance du singleton
        public static CategorieSingleton Instance
        {
            get
            {
                if (instance == null)
                    instance = new CategorieSingleton();

                return instance;
            }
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
     

    // AJOUTER UNE CATEGORIE
        public bool AjouterCategorie(Categorie categorie)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    INSERT INTO categorie
                    (nom_categorie)
                    VALUES
                    (@nom)";

                commande.Parameters.AddWithValue("@nom", categorie.NomCategorie);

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

        // MODIFIER UNE CATEGORIE
        public bool ModifierCategorie(Categorie categorie)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    UPDATE categorie
                    SET
                        nom_categorie = @nom
                    WHERE id_categorie = @id";

                commande.Parameters.AddWithValue("@nom", categorie.NomCategorie);
                commande.Parameters.AddWithValue("@id", categorie.IdCategorie);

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

        // SUPPRIMER UNE CATEGORIE
        public bool SupprimerCategorie(int id)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText =
                    "DELETE FROM categorie WHERE id_categorie = @id";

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



        // RECHERCHER UNE CATEGORIE PAR SON NOM
        public List<Categorie> RechercherCategorie(string nom)
        {
            List<Categorie> categories = new List<Categorie>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    SELECT
                        id_categorie,
                        nom_categorie,
                        
                    FROM categorie
                    WHERE nom_categorie LIKE @nom";

                commande.Parameters.AddWithValue("@nom", "%" + nom + "%");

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
    }
}