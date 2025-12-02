using System;
using System.Windows.Forms;
using MySqlConnector;
using WinFormsAppSigleFile.modele;
using WinFormsAppSigleFile.dao;



namespace WinFormsAppSigleFile
{
    public partial class FormPassagers : Form
    {
        string cs = "server=mysql-ddata.alwaysdata.net;user=ddata;database=ddata_transport;port=3306;password=Alwaysdata123!;";
        PassagerDAO passagerDAO;
        ReservationDAO reservationDAO;

        public FormPassagers()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            passagerDAO = new PassagerDAO(cs);
            reservationDAO = new ReservationDAO(cs);

            comboStatut.Items.Add("Occasionnel");
            comboStatut.Items.Add("Frequent Flyer");

            ChargerPassagers();
        }

        private void ChargerPassagers()
        {
            dataGridView1.DataSource = passagerDAO.GetAll();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtAdresse.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text) ||
                string.IsNullOrWhiteSpace(txtVille.Text) ||
                string.IsNullOrWhiteSpace(txtPays.Text) ||
                string.IsNullOrWhiteSpace(comboStatut.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs !",
                                "Champs manquants",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            Passager p = new Passager()
            {
                Nom = txtNom.Text,
                Prenom = txtPrenom.Text,
                Adresse = txtAdresse.Text,
                Telephone = txtTelephone.Text,
                Ville = txtVille.Text,
                Pays = txtPays.Text,
                Statut = comboStatut.Text
            };

            int result = passagerDAO.Inserer(p);

            if (result > 0)
            {
                MessageBox.Show("Passager ajouté avec succès !");
                ChargerPassagers();
                ViderChamps();
            }
            else
            {
                MessageBox.Show("Erreur lors de l'ajout.");
            }
        }

        private void ViderChamps()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtAdresse.Clear();
            txtTelephone.Clear();
            txtVille.Clear();
            txtPays.Clear();
            comboStatut.SelectedIndex = -1;
            txtRecherche.Clear();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = passagerDAO.RechercherParNom(txtRecherche.Text);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["CodePassager"].Value);
            var reservations = reservationDAO.GetByPassager(id);

            if (reservations.Count == 0)
            {
                MessageBox.Show("Aucune réservation.");
                return;
            }

            string message = string.Join("\n", reservations.Select(r => r.ToString()));
            MessageBox.Show(message);
        }

        private void btnOccasionnel_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = passagerDAO.GetOccasionnels();
        }

        private void btnFrequentFlyer_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = passagerDAO.GetFrequentFlyers();
        }
        private void FormPassagers_Load(object sender, EventArgs e)
        {
            ChargerPassagers();
        }

        private void btnFrequentAvecRes_Click(object sender, EventArgs e)
        {
            dataGridViewReservations.DataSource =
            passagerDAO.GetPassagersAvecReservations("Frequent Flyer");
        }

        private void btnOccasionnelAvecRes_Click(object sender, EventArgs e)
        {
            dataGridViewReservations.DataSource =
            passagerDAO.GetPassagersAvecReservations("Occasionnel");
        }

        private void dataGridViewReservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
