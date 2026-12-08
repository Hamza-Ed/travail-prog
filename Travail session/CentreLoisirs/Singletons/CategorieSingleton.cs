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

        private readonly string connectionString = "server=cours.cegep3r.info;uid=2376097;password=2376097;database=a2026_420335-345ri_eq7";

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
     

    // AJOUTER UN TYPE D'ACTIVITE
        public bool AjouterTypeActivite(TypeActivite typeActivite)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    INSERT INTO TypeActivite
                    (nomType)
                    VALUES
                    (@nom)";

                commande.Parameters.AddWithValue("@nom", typeActivite.NomType);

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

        // MODIFIER UN TYPE D'ACTIVITE
        public bool ModifierTypeActivite(TypeActivite typeActivite)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    UPDATE TypeActivite
                    SET
                        nomType = @nom
                    WHERE idTypeActivite = @id";

                commande.Parameters.AddWithValue("@nom", typeActivite.NomType);
                commande.Parameters.AddWithValue("@id", typeActivite.IdTypeActivite);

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

        // SUPPRIMER UN TYPE D'ACTIVITE
        public bool SupprimerTypeActivite(int id)
        {
            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText =
                    "DELETE FROM TypeActivite WHERE idTypeActivite = @id";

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



        // RECHERCHER UN TYPE D'ACTIVITE PAR SON NOM
        public List<TypeActivite> RechercherTypeActivite(string nom)
        {
            List<TypeActivite> typesActivite = new List<TypeActivite>();

            try
            {
                using MySqlConnection con =
                    new MySqlConnection(connectionString);

                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;

                commande.CommandText = @"
                    SELECT
                        idTypeActivite,
                        nomType
                        
                    FROM TypeActivite
                    WHERE nomType LIKE @nom";

                commande.Parameters.AddWithValue("@nom", "%" + nom + "%");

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
    }
}