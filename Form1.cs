using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ZanzibaRRA
{
    public partial class autoriz : Form
    {
        public autoriz()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String loginUser = LoginBox.Text;
            String PassUser = PassBox.Text;

            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` = @ul AND `pass` = @uP", db.getConnection());
            command.Parameters.Add("@ul", MySqlDbType.VarChar).Value = loginUser;
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = PassUser;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            { this.Hide();
                Form3 form3 = new Form3();
                form3.Show();
            }
            else
                MessageBox.Show("Данные для входа неверны!");
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 registerForm = new Form2();
            registerForm.Show();
        }

        private void LoginBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
