namespace WinFormsAppSigleFile
{
    partial class FormPassagers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            comboStatut = new ComboBox();
            txtTelephone = new TextBox();
            txtAdresse = new TextBox();
            txtPays = new TextBox();
            txtPrenom = new TextBox();
            txtVille = new TextBox();
            txtNom = new TextBox();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox3 = new GroupBox();
            txtRecherche = new TextBox();
            groupBox4 = new GroupBox();
            dataGridViewReservations = new DataGridView();
            groupBox5 = new GroupBox();
            btnAjouter = new Button();
            groupBox6 = new GroupBox();
            btnFrequentFlyer = new Button();
            btnOccasionnel = new Button();
            groupBox7 = new GroupBox();
            btnRechercher = new Button();
            groupBox8 = new GroupBox();
            btnOccasionnelAvecRes = new Button();
            btnFrequentAvecRes = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReservations).BeginInit();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboStatut);
            groupBox1.Controls.Add(txtTelephone);
            groupBox1.Controls.Add(txtAdresse);
            groupBox1.Controls.Add(txtPays);
            groupBox1.Controls.Add(txtPrenom);
            groupBox1.Controls.Add(txtVille);
            groupBox1.Controls.Add(txtNom);
            groupBox1.Location = new Point(59, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1239, 235);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Info Passagers :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(838, 61);
            label7.Name = "label7";
            label7.Size = new Size(101, 25);
            label7.TabIndex = 13;
            label7.Text = "Telephone :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(564, 136);
            label6.Name = "label6";
            label6.Size = new Size(72, 25);
            label6.TabIndex = 12;
            label6.Text = "Statut : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(564, 61);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 11;
            label5.Text = "Adresse :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(294, 136);
            label4.Name = "label4";
            label4.Size = new Size(61, 25);
            label4.TabIndex = 10;
            label4.Text = "Pays : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(294, 61);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 9;
            label3.Text = "Prenon :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 136);
            label2.Name = "label2";
            label2.Size = new Size(53, 25);
            label2.TabIndex = 8;
            label2.Text = "Ville :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 52);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 7;
            label1.Text = "Nom :";
            // 
            // comboStatut
            // 
            comboStatut.FormattingEnabled = true;
            comboStatut.Location = new Point(652, 136);
            comboStatut.Name = "comboStatut";
            comboStatut.Size = new Size(149, 33);
            comboStatut.TabIndex = 6;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(961, 58);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(149, 31);
            txtTelephone.TabIndex = 5;
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(652, 58);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.Size = new Size(149, 31);
            txtAdresse.TabIndex = 4;
            // 
            // txtPays
            // 
            txtPays.Location = new Point(389, 138);
            txtPays.Name = "txtPays";
            txtPays.Size = new Size(149, 31);
            txtPays.TabIndex = 3;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(389, 58);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(149, 31);
            txtPrenom.TabIndex = 2;
            // 
            // txtVille
            // 
            txtVille.Location = new Point(102, 138);
            txtVille.Name = "txtVille";
            txtVille.Size = new Size(149, 31);
            txtVille.TabIndex = 1;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(102, 58);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(149, 31);
            txtNom.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(57, 309);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1238, 273);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Liste des passagers : ";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(69, 56);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1114, 181);
            dataGridView1.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtRecherche);
            groupBox3.Location = new Point(58, 605);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1237, 113);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Recheche par Nom, Prenom :  ";
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(94, 52);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(1017, 31);
            txtRecherche.TabIndex = 7;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataGridViewReservations);
            groupBox4.Location = new Point(57, 740);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1238, 367);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Passagers / Reservations : ";
            // 
            // dataGridViewReservations
            // 
            dataGridViewReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReservations.Location = new Point(69, 78);
            dataGridViewReservations.Name = "dataGridViewReservations";
            dataGridViewReservations.RowHeadersWidth = 62;
            dataGridViewReservations.Size = new Size(1114, 261);
            dataGridViewReservations.TabIndex = 1;
            dataGridViewReservations.CellContentClick += dataGridViewReservations_CellContentClick;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnAjouter);
            groupBox5.Location = new Point(1346, 47);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(291, 235);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Valider la saisie :";
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(57, 94);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(161, 49);
            btnAjouter.TabIndex = 0;
            btnAjouter.Text = "Save";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(btnFrequentFlyer);
            groupBox6.Controls.Add(btnOccasionnel);
            groupBox6.Location = new Point(1346, 309);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(291, 273);
            groupBox6.TabIndex = 5;
            groupBox6.TabStop = false;
            groupBox6.Text = "Recherche par Statut : ";
            // 
            // btnFrequentFlyer
            // 
            btnFrequentFlyer.Location = new Point(57, 155);
            btnFrequentFlyer.Name = "btnFrequentFlyer";
            btnFrequentFlyer.Size = new Size(161, 49);
            btnFrequentFlyer.TabIndex = 2;
            btnFrequentFlyer.Text = "FrequentFlyer";
            btnFrequentFlyer.UseVisualStyleBackColor = true;
            btnFrequentFlyer.Click += btnFrequentFlyer_Click;
            // 
            // btnOccasionnel
            // 
            btnOccasionnel.Location = new Point(57, 68);
            btnOccasionnel.Name = "btnOccasionnel";
            btnOccasionnel.Size = new Size(161, 49);
            btnOccasionnel.TabIndex = 1;
            btnOccasionnel.Text = "Occasionnel";
            btnOccasionnel.UseVisualStyleBackColor = true;
            btnOccasionnel.Click += btnOccasionnel_Click;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(btnRechercher);
            groupBox7.Location = new Point(1346, 605);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(291, 113);
            groupBox7.TabIndex = 6;
            groupBox7.TabStop = false;
            groupBox7.Text = "Valider la recherche : ";
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(57, 43);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(161, 49);
            btnRechercher.TabIndex = 8;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(btnOccasionnelAvecRes);
            groupBox8.Controls.Add(btnFrequentAvecRes);
            groupBox8.Location = new Point(1346, 740);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(291, 367);
            groupBox8.TabIndex = 7;
            groupBox8.TabStop = false;
            groupBox8.Text = "Recherche Statut/Reservation :";
            // 
            // btnOccasionnelAvecRes
            // 
            btnOccasionnelAvecRes.Location = new Point(57, 199);
            btnOccasionnelAvecRes.Name = "btnOccasionnelAvecRes";
            btnOccasionnelAvecRes.Size = new Size(161, 64);
            btnOccasionnelAvecRes.TabIndex = 10;
            btnOccasionnelAvecRes.Text = "Reservation Occasionnel";
            btnOccasionnelAvecRes.UseVisualStyleBackColor = true;
            btnOccasionnelAvecRes.Click += btnOccasionnelAvecRes_Click;
            // 
            // btnFrequentAvecRes
            // 
            btnFrequentAvecRes.Location = new Point(57, 71);
            btnFrequentAvecRes.Name = "btnFrequentAvecRes";
            btnFrequentAvecRes.Size = new Size(161, 67);
            btnFrequentAvecRes.TabIndex = 9;
            btnFrequentAvecRes.Text = "Reservation  Frequent ";
            btnFrequentAvecRes.UseVisualStyleBackColor = true;
            btnFrequentAvecRes.Click += btnFrequentAvecRes_Click;
            // 
            // FormPassagers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1711, 1176);
            Controls.Add(groupBox8);
            Controls.Add(groupBox7);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormPassagers";
            Text = "FormPassagers";
            Load += FormPassagers_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewReservations).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtTelephone;
        private TextBox txtAdresse;
        private TextBox txtPays;
        private TextBox txtPrenom;
        private TextBox txtVille;
        private TextBox txtNom;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Button btnAjouter;
        private GroupBox groupBox6;
        private Button btnFrequentFlyer;
        private Button btnOccasionnel;
        private GroupBox groupBox7;
        private Button btnRechercher;
        private GroupBox groupBox8;
        private Button btnOccasionnelAvecRes;
        private Button btnFrequentAvecRes;
        private ComboBox comboStatut;
        private DataGridView dataGridView1;
        private TextBox txtRecherche;
        private DataGridView dataGridViewReservations;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label7;
    }
}