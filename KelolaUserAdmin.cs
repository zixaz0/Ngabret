using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace rental_mobil
{
    public partial class KelolaUserAdmin : Form
    {
        private string loggedInUser;
        private string connStr = "server=localhost;user=root;password=;database=rental_mobil;";

        public KelolaUserAdmin(string username)
        {
            InitializeComponent();
            loggedInUser = username;
        }

        private void KelolaUserAdmin_Load(object sender, EventArgs e)
        {
            label2.Text = "Selamat datang, " + loggedInUser;

            // isi combobox
            cmbAddRole.Items.Clear();
            cmbAddRole.Items.Add("admin");
            cmbAddRole.Items.Add("kasir");
            cmbAddRole.SelectedIndex = 0;

            cmbEditRole.Items.Clear();
            cmbEditRole.Items.Add("admin");
            cmbEditRole.Items.Add("kasir");
            cmbEditRole.SelectedIndex = 0;

            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT id, username, password, role FROM users";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Reset kolom biar gak dobel
                    dataGridView1.Columns.Clear();

                    // Tambahin kolom nomor urut manual
                    DataTable dtDisplay = new DataTable();
                    dtDisplay.Columns.Add("No", typeof(int));
                    dtDisplay.Columns.Add("id", typeof(int));
                    dtDisplay.Columns.Add("username", typeof(string));
                    dtDisplay.Columns.Add("password", typeof(string));
                    dtDisplay.Columns.Add("role", typeof(string));

                    int counter = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        dtDisplay.Rows.Add(counter, row["id"], row["username"], row["password"], row["role"]);
                        counter++;
                    }

                    // Bind ulang data
                    dataGridView1.DataSource = dtDisplay;

                    // Kolom Edit (Button)
                    DataGridViewButtonColumn colEdit = new DataGridViewButtonColumn();
                    colEdit.Name = "colEdit";
                    colEdit.HeaderText = "Edit";
                    colEdit.Text = "Edit";
                    colEdit.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(colEdit);

                    // Kolom Delete (Button)
                    DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn();
                    colDelete.Name = "colDelete";
                    colDelete.HeaderText = "Delete";
                    colDelete.Text = "Delete";
                    colDelete.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(colDelete);

                    // Urutin kolom sesuai yang kamu mau
                    dataGridView1.Columns["No"].DisplayIndex = 0;
                    dataGridView1.Columns["username"].DisplayIndex = 1;
                    dataGridView1.Columns["password"].DisplayIndex = 2;
                    dataGridView1.Columns["role"].DisplayIndex = 3;
                    dataGridView1.Columns["colEdit"].DisplayIndex = 4;
                    dataGridView1.Columns["colDelete"].DisplayIndex = 5;

                    // Styling
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load users: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
            DashboardAdmin DashboardForm = new DashboardAdmin(loggedInUser);
            DashboardForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void label6_Click(object sender, EventArgs e)
        {
            DataPelangganAdmin pelangganForm = new DataPelangganAdmin(loggedInUser);
            pelangganForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void label5_Click(object sender, EventArgs e)
        {
            DataMobilAdmin mobilForm = new DataMobilAdmin(loggedInUser);
            mobilForm.Show();
            this.Hide(); // sembunyiin form sekarang
        }

        private void label7_Click(object sender, EventArgs e)
        {
            RiwayatTransaksiAdmin RiwayatForm = new RiwayatTransaksiAdmin(loggedInUser);
            RiwayatForm.Show();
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

        private void label10_Click(object sender, EventArgs e)
        {
        }

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // pastikan klik di row yang valid
            if (e.RowIndex < 0) return;

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;

            // ambil nilai sel dengan safe check (null safety)
            string id = dataGridView1.Rows[e.RowIndex].Cells["id"].Value?.ToString() ?? "";
            string username = dataGridView1.Rows[e.RowIndex].Cells["username"].Value?.ToString() ?? "";
            string password = dataGridView1.Rows[e.RowIndex].Cells["password"].Value?.ToString() ?? "";
            string role = dataGridView1.Rows[e.RowIndex].Cells["role"].Value?.ToString() ?? "";

            if (colName == "colEdit")
            {
                // masukkan ke field edit (pastikan nama kontrol sesuai)
                txtEditId.Text = id;
                txtEditUsername.Text = username;
                txtEditPassword.Text = password;
                cmbEditRole.SelectedItem = role;
            }
            else if (colName == "colDelete")
            {
                DialogResult result = MessageBox.Show("Yakin hapus user ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    HapusUser(id);
                    LoadUsers();
                }
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string id = txtEditId.Text;
            string username = txtEditUsername.Text.Trim();
            string password = txtEditPassword.Text.Trim();
            string role = cmbEditRole.SelectedItem?.ToString() ?? "kasir";

            if (id == "") { MessageBox.Show("Pilih user dulu lewat tombol Edit di tabel."); return; }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE users SET username=@username, password=@password, role=@role WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User berhasil diupdate!");
                LoadUsers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error update user: " + ex.Message);
            }
        }

        private void HapusUser(string id)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "DELETE FROM users WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User berhasil dihapus!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error hapus user: " + ex.Message);
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            string username = txtAddUsername.Text.Trim();
            string password = txtAddPassword.Text.Trim();
            string role = cmbAddRole.SelectedItem?.ToString() ?? "kasir";

            if (username == "" || password == "")
            {
                MessageBox.Show("Username & password wajib diisi!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User berhasil ditambahkan!");
                LoadUsers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error tambah user: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            txtEditId.Text = "";
            txtAddUsername.Text = "";
            txtAddPassword.Text = "";
            txtEditUsername.Text = "";
            txtEditPassword.Text = "";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}