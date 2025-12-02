using MySqlConnector;
using WinFormsAppSigleFile.modele;


namespace WinFormsAppSigleFile.dao
{
        internal class PassagerDAO
        {
        private MySqlConnection conn;

        public PassagerDAO(string cs)
        {
            conn = new MySqlConnection(cs);
        }

        // ajouter passager

        public int Inserer(Passager p)
        {
            string sql = "INSERT INTO passager (Nom, Prenom, Adresse, Telephone, Ville, Pays, Statut) " +
                         "VALUES (@Nom, @Prenom, @Adresse, @Telephone, @Ville, @Pays, @Statut)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

           
            MySqlParameter p1 = new MySqlParameter();
            p1.ParameterName = "@Nom";
            p1.Value = p.Nom;
            cmd.Parameters.Add(p1);

            MySqlParameter p2 = new MySqlParameter();
            p2.ParameterName = "@Prenom";
            p2.Value = p.Prenom;
            cmd.Parameters.Add(p2);

            MySqlParameter p3 = new MySqlParameter();
            p3.ParameterName = "@Adresse";
            p3.Value = p.Adresse;
            cmd.Parameters.Add(p3);

            MySqlParameter p4 = new MySqlParameter();
            p4.ParameterName = "@Telephone";
            p4.Value = p.Telephone;
            cmd.Parameters.Add(p4);

            MySqlParameter p5 = new MySqlParameter();
            p5.ParameterName = "@Ville";
            p5.Value = p.Ville;
            cmd.Parameters.Add(p5);

            MySqlParameter p6 = new MySqlParameter();
            p6.ParameterName = "@Pays";
            p6.Value = p.Pays;
            cmd.Parameters.Add(p6);

            MySqlParameter p7 = new MySqlParameter();
            p7.ParameterName = "@Statut";
            p7.Value = p.Statut;
            cmd.Parameters.Add(p7);

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();

            return rows;
        }

        // afficher tt les passagers
        public List<Passager> GetAll()
        {
            List<Passager> liste = new List<Passager>();

            string sql = "SELECT * FROM passager";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Passager p = new Passager(
                    dr.GetInt32("CodePassager"),
                    dr.GetString("Nom"),
                    dr.GetString("Prenom"),
                    dr.GetString("Adresse"),
                    dr.GetString("Telephone"),
                    dr.GetString("Ville"),
                    dr.GetString("Pays"),
                    dr.GetString("Statut")
                );
                liste.Add(p);
            }
            conn.Close();
            return liste;
        }

        // occsionnel

        public List<Passager> GetOccasionnels()
        {
            return GetByStatut("Occasionnel");
        }

        //frequent flyer
        public List<Passager> GetFrequentFlyers()
        {
            return GetByStatut("Frequent Flyer");
        }
        //recherche par nom
        public List<Passager> RechercherParNom(string motcle)
        {
            List<Passager> liste = new List<Passager>();

            string sql = "SELECT * FROM passager WHERE Nom LIKE @motcle OR Prenom LIKE @motcle";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlParameter p = new MySqlParameter();
            p.ParameterName = "@motcle";
            p.Value = "%" + motcle + "%";
            cmd.Parameters.Add(p);

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Passager pa = new Passager(
                    dr.GetInt32("CodePassager"),
                    dr.GetString("Nom"),
                    dr.GetString("Prenom"),
                    dr.GetString("Adresse"),
                    dr.GetString("Telephone"),
                    dr.GetString("Ville"),
                    dr.GetString("Pays"),
                    dr.GetString("Statut")
                );
                liste.Add(pa);
            }
            conn.Close();

            return liste;
        }

        // recherche par statut
        private List<Passager> GetByStatut(string statut)
        {
            List<Passager> liste = new List<Passager>();

            string sql = "SELECT * FROM passager WHERE Statut = @Statut";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlParameter ps = new MySqlParameter();
            ps.ParameterName = "@Statut";
            ps.Value = statut;
            cmd.Parameters.Add(ps);

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Passager p = new Passager(
                    dr.GetInt32("CodePassager"),
                    dr.GetString("Nom"),
                    dr.GetString("Prenom"),
                    dr.GetString("Adresse"),
                    dr.GetString("Telephone"),
                    dr.GetString("Ville"),
                    dr.GetString("Pays"),
                    dr.GetString("Statut")
                );
                liste.Add(p);
            }
            conn.Close();
            return liste;
        }
        public List<PassagerReservation> GetPassagersAvecReservations(string statut)
        {
            List<PassagerReservation> liste = new List<PassagerReservation>();

            string sql = @"
        SELECT p.CodePassager, p.Nom, p.Prenom, p.Statut,
               r.CodeReservation, r.DateReservation, r.StatutReservation
        FROM passager p
        LEFT JOIN reservation r 
            ON p.CodePassager = r.CodePassager
        WHERE p.Statut = @statut
    ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@statut", statut);

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                PassagerReservation pr = new PassagerReservation
                {
                    CodePassager = dr.GetInt32("CodePassager"),
                    Nom = dr.GetString("Nom"),
                    Prenom = dr.GetString("Prenom"),
                    Statut = dr.GetString("Statut"),
                    CodeReservation = dr.IsDBNull(dr.GetOrdinal("CodeReservation")) ? (int?)null : dr.GetInt32("CodeReservation"),
                    DateReservation = dr.IsDBNull(dr.GetOrdinal("DateReservation")) ? (DateTime?)null : dr.GetDateTime("DateReservation"),
                    StatutReservation = dr.IsDBNull(dr.GetOrdinal("StatutReservation")) ? null : dr.GetString("StatutReservation")
                };

                liste.Add(pr);
            }

            conn.Close();

            return liste;
        }






    }
}

