using System;
using System.Windows.Forms;

namespace rental_mobil
{
    public partial class DashboardKasir : Form
    {
        private string loggedInUser;

        public DashboardKasir(string username)
        {
            InitializeComponent();
            loggedInUser = username;
        }

        public DashboardKasir()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void DashboardKasir_Load(object sender, EventArgs e)
        {
            label2.Text = "Selamat datang, " + loggedInUser;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Apakah Anda yakin ingin logout?",
        "Konfirmasi Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                // Kembali ke form login
                LoginForm loginForm = new LoginForm();
                loginForm.Show();

                this.Close(); // tutup dashboard
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }
    }
}