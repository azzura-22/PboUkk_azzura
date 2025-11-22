using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PboUkk_azzura
{
    public partial class HomePage : Form
    {
        private SqlCommand cmd;
        private DataSet dataSet;
        private SqlDataAdapter adapter;
        private SqlConnection conn;
        private Connection connection;
        private string idProdukTerpilih = "";
        private bool gambarBaru = false; // tanda apakah user pilih gambar baru

        public string NamaLogin { get; set; }
        public string IdUser { get; set; }

        public HomePage(string namalogin, string userid)
        {
            InitializeComponent();
            connection = new Connection();
            this.NamaLogin = namalogin;
            this.IdUser = userid;
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            welcome.Text = $"Selamat datang, {NamaLogin}! ";
            LoadData();
        }

        private void LoadData(string search = "")
        {
            try
            {
                conn = connection.GetSqlConnection();
                conn.Open();

                string query = "SELECT * FROM products WHERE id_user=@iduser";
                if (!string.IsNullOrEmpty(search))
                    query += " AND (nama_produk LIKE @search OR deskripsi LIKE @search)";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@iduser", IdUser);
                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                adapter = new SqlDataAdapter(cmd);
                dataSet = new DataSet();
                adapter.Fill(dataSet, "items");

                dataGridView1.DataSource = dataSet.Tables["items"];
                dataGridView1.Columns["id_produks"].HeaderText = "ID";
                dataGridView1.Columns["nama_produk"].HeaderText = "Nama Produk";
                dataGridView1.Columns["harga"].HeaderText = "Harga";
                dataGridView1.Columns["stok"].HeaderText = "Stok";
                dataGridView1.Columns["deskripsi"].HeaderText = "Deskripsi";
                dataGridView1.Columns["gambar_produk"].Visible = false;
                dataGridView1.Columns["tanggal_upload"].HeaderText = "Tanggal Upload";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog open = new OpenFileDialog();
                open.Title = "Pilih foto";
                open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (open.ShowDialog() == DialogResult.OK)
                {
                    using (var stream = new FileStream(open.FileName, FileMode.Open, FileAccess.Read))
                    using (var temp = Image.FromStream(stream))
                    {
                        pictureBox1.Image = new Bitmap(temp); // copy image ke memory agar tidak lock file
                    }
                    textBox5.Text = open.FileName;
                    gambarBaru = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e) // tambah produk
        {
            string nama = textBox1.Text;
            string harga = numericUpDown1.Text;
            string stok = numericUpDown2.Text;
            string deskripsi = textBox4.Text;
            string pathgambar = textBox5.Text;

            // Validasi input
            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(harga) ||
                string.IsNullOrWhiteSpace(stok) || string.IsNullOrWhiteSpace(deskripsi) ||
                string.IsNullOrWhiteSpace(pathgambar))
            {
                MessageBox.Show("Semua field harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string foldergambar = Path.Combine(Application.StartupPath, "images");
            if (!Directory.Exists(foldergambar))
                Directory.CreateDirectory(foldergambar);

            string filename = Path.GetFileName(pathgambar);
            string targetfilePath = Path.Combine(foldergambar, filename);

            try
            {
                File.Copy(pathgambar, targetfilePath, true);

                conn = connection.GetSqlConnection();
                conn.Open();

                cmd = new SqlCommand("SELECT TOP 1 id_produks FROM products ORDER BY id_produks DESC", conn);
                object result = cmd.ExecuteScalar();
                int newId = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;

                cmd = new SqlCommand(
                    "INSERT INTO products (id_produks, id_user, nama_produk, harga, stok, deskripsi, gambar_produk, tanggal_upload) " +
                    "VALUES (@id_produks, @id_user, @nama_produk, @harga, @stok, @deskripsi, @gambar_produk, @tanggal_upload)", conn);

                cmd.Parameters.AddWithValue("@id_produks", newId);
                cmd.Parameters.AddWithValue("@id_user", IdUser);
                cmd.Parameters.AddWithValue("@nama_produk", nama);
                cmd.Parameters.AddWithValue("@harga", harga);
                cmd.Parameters.AddWithValue("@stok", stok);
                cmd.Parameters.AddWithValue("@deskripsi", deskripsi);
                cmd.Parameters.AddWithValue("@gambar_produk", filename);
                cmd.Parameters.AddWithValue("@tanggal_upload", DateTime.Now.ToString("yyyy-MM-dd"));

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil ditambahkan!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();

                // reset form
                textBox1.Clear();
                numericUpDown1.Value = 0;
                numericUpDown2.Value = 0;
                textBox4.Clear();
                textBox5.Clear();
                pictureBox1.Image = null;
                gambarBaru = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ubah_Click(object sender, EventArgs e) // update produk
        {
            if (string.IsNullOrWhiteSpace(idProdukTerpilih))
            {
                MessageBox.Show("Pilih produk dulu dari tabel!", "Warning");
                return;
            }

            string nama = textBox1.Text;
            string harga = numericUpDown1.Text;
            string stok = numericUpDown2.Text;
            string deskripsi = textBox4.Text;
            string pathgambar = textBox5.Text;

            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(harga) ||
                string.IsNullOrWhiteSpace(stok) || string.IsNullOrWhiteSpace(deskripsi))
            {
                MessageBox.Show("Semua field harus diisi!", "Warning");
                return;
            }

            string folder = Path.Combine(Application.StartupPath, "images");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string filename = Path.GetFileName(pathgambar);
            string target = Path.Combine(folder, filename);

            try
            {
                // Hanya copy gambar jika user memilih gambar baru
                if (gambarBaru)
                    File.Copy(pathgambar, target, true);

                conn = connection.GetSqlConnection();
                conn.Open();

                cmd = new SqlCommand(
                    "UPDATE products SET nama_produk=@nama, harga=@harga, stok=@stok, deskripsi=@deskripsi, gambar_produk=@gambar WHERE id_produks=@id",
                    conn);
                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@harga", harga);
                cmd.Parameters.AddWithValue("@stok", stok);
                cmd.Parameters.AddWithValue("@deskripsi", deskripsi);
                cmd.Parameters.AddWithValue("@gambar", filename);
                cmd.Parameters.AddWithValue("@id", idProdukTerpilih);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data berhasil diperbarui!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();

                // reset form
                textBox1.Clear();
                numericUpDown1.Value = 0;
                numericUpDown2.Value = 0;
                textBox4.Clear();
                textBox5.Clear();
                pictureBox1.Image = null;
                idProdukTerpilih = "";
                gambarBaru = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            textBox1.Text = row.Cells["nama_produk"].Value.ToString();
            numericUpDown1.Text = row.Cells["harga"].Value.ToString();
            numericUpDown2.Text = row.Cells["stok"].Value.ToString();
            textBox4.Text = row.Cells["deskripsi"].Value.ToString();
            idProdukTerpilih = row.Cells["id_produks"].Value.ToString();

            string gambar = row.Cells["gambar_produk"].Value.ToString();
            string path = Path.Combine(Application.StartupPath, "images", gambar);
            textBox5.Text = path;

            gambarBaru = false; // menandai ini adalah gambar lama

            if (File.Exists(path))
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(stream))
                {
                    pictureBox1.Image = new Bitmap(img);
                }
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void button2_Click(object sender, EventArgs e) // hapus produk
        {
            if (string.IsNullOrWhiteSpace(idProdukTerpilih))
            {
                MessageBox.Show("Pilih produk dulu!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Yakin ingin menghapus produk ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                conn = connection.GetSqlConnection();
                conn.Open();

                cmd = new SqlCommand("DELETE FROM products WHERE id_produks=@id", conn);
                cmd.Parameters.AddWithValue("@id", idProdukTerpilih);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Produk berhasil dihapus!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();

                textBox1.Clear();
                numericUpDown1.Value = 0;
                numericUpDown2.Value = 0;
                textBox4.Clear();
                textBox5.Clear();
                pictureBox1.Image = null;
                idProdukTerpilih = "";
                gambarBaru = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cari_TextChanged(object sender, EventArgs e)
        {
            LoadData(cari.Text);
        }
    }
}
