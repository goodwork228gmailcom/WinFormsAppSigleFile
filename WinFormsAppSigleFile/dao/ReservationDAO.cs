using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsAppSigleFile.modele;


namespace WinFormsAppSigleFile.dao
{
    internal class ReservationDAO
    {
        private MySqlConnection conn;

        public ReservationDAO(string cs)
        {
            conn = new MySqlConnection(cs);
        }

        // resrvation par passager
        public List<Reservation> GetReservationsByPassager(int codePassager)
        {
            List<Reservation> liste = new List<Reservation>();

            string sql = "SELECT * FROM reservation WHERE CodePassager = @code";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlParameter p = new MySqlParameter();
            p.ParameterName = "@code";
            p.Value = codePassager;
            cmd.Parameters.Add(p);

            conn.Open();
            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Reservation r = new Reservation(
                    dr.GetInt32("CodeReservation"),
                    dr.GetString("StatutReservation"),
                    dr.GetDateTime("DateReservation"),
                    dr.GetInt32("CodePassager")
                );
                liste.Add(r);
            }
            conn.Close();

            return liste;
        }

        //Récupérer toutes les réservations d’un passager
        public List<Reservation> GetByPassager(int codePassager)
        {
            List<Reservation> liste = new List<Reservation>();
            string sql = "SELECT * FROM reservation WHERE CodePassager = @code";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add(new MySqlParameter("@code", codePassager));

            conn.Open();
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Reservation r = new Reservation(
                    reader.GetInt32("CodeReservation"),
                    reader.GetString("StatutReservation"),
                    reader.GetDateTime("DateReservation"),
                    reader.GetInt32("CodePassager")
                );
                liste.Add(r);
            }
            conn.Close();

            return liste;
        }
    }
}

