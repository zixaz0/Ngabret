using System;
using System.Windows.Forms;

namespace rental_mobil
{
    public partial class DashboardAdmin : Form
    {
        private string loggedInUser;

        public DashboardAdmin(string username)
        {
            InitializeComponent();
            loggedInUser = username;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void DashboardAdmin_Load(object sender, EventArgs e)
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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
            DataPelangganAdmin PelangganForm = new DataPelangganAdmin(loggedInUser);
            PelangganForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void label5_Click(object sender, EventArgs e)
        {
            DataMobilAdmin mobilForm = new DataMobilAdmin(loggedInUser);
            mobilForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
            RiwayatTransaksiAdmin RiwayatForm = new RiwayatTransaksiAdmin(loggedInUser);
            RiwayatForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
            KelolaUserAdmin KasirForm = new KelolaUserAdmin(loggedInUser);
            KasirForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }
    }
}