namespace WinFormsAppSigleFile
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormPassagers formPassagers = new FormPassagers();
            formPassagers.Show();
        }
    }
}
