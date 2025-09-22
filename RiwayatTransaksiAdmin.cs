using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rental_mobil
{
    public partial class RiwayatTransaksiAdmin : Form
    {
        private string loggedInUser;
        public RiwayatTransaksiAdmin(string  username)
        {
            InitializeComponent();
            loggedInUser = username;
        }

        private void RiwayatTransaksi_Load(object sender, EventArgs e)
        {
            label2.Text = "Selamat datang, " + loggedInUser;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            DataMobilAdmin mobilForm = new DataMobilAdmin(loggedInUser);
            mobilForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void label4_Click(object sender, EventArgs e)
        {
            DashboardAdmin DashboardForm = new DashboardAdmin(loggedInUser);
            DashboardForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void label6_Click(object sender, EventArgs e)
        {
            DataPelangganAdmin PelangganForm = new DataPelangganAdmin(loggedInUser);
            PelangganForm.Show();
            this.Hide(); // sembunyiin form sekarang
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

        private void label3_Click(object sender, EventArgs e)
        {
            KelolaUserAdmin KasirForm = new KelolaUserAdmin(loggedInUser);
            KasirForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }
    }
}
