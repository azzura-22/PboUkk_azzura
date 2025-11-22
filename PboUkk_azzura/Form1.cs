using Microsoft.Data.SqlClient;

namespace PboUkk_azzura
{
    public partial class Form1 : Form

    {

        private SqlCommand commad;
        private SqlDataReader reader;
        private Connection connection;

        public Form1()
        {
            InitializeComponent();
            connection = new Connection();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                MessageBox.Show("kolom username atau password kosong isi dahulu","warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            SqlConnection connect = connection.GetSqlConnection();
            try
            {
                connect.Open();

                commad = new SqlCommand("SELECT * FROM [user] WHERE username=@username AND password = @password", connect);
                commad.Parameters.AddWithValue("@username", username);
                commad.Parameters.AddWithValue("@password", password);

                reader = commad.ExecuteReader();

                if (reader.Read())
                {
                    string namalogin = reader["nama"].ToString();
                    string iduser = reader["id_user"].ToString();
                    HomePage home = new HomePage(namalogin, iduser);
                    home.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Username atau password salah!!", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                reader?.Close();
                connect.Close();
            }
        }
    }
}
