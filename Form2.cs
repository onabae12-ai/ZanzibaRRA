using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Logging;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ZanzibaRRA
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            autoriz registerForm = new autoriz();
            registerForm.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void REG_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            MySqlCommand command = new MySqlCommand("INSERT INTO `users` (`login`, `pass`, `name`, `surname`) VALUES(@login, @pass, @name, @surname);", db.getConnection());

            command.Parameters.Add("@name", MySqlDbType.VarChar).Value = name.Text;
            command.Parameters.Add("@surname", MySqlDbType.VarChar).Value = surname.Text;
            command.Parameters.Add("@login", MySqlDbType.VarChar).Value = login_reg.Text;
            command.Parameters.Add("@pass", MySqlDbType.VarChar).Value = pass_reg.Text;

            if (name.Text == "")
            {
                MessageBox.Show("Введите имя");
                return;
            }
            if (surname.Text == "")
            {
                MessageBox.Show("Введите фамилию");
                return;
            }
            if (login_reg.Text == "")
            {
                MessageBox.Show("Введите логин");
                return;
            }
            if (pass_reg.Text == "")
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            if (checkUser())
            {
                return;
            }

            if (checkUser2())
            {
                return;
            }

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
                MessageBox.Show("Аккаунт создан");
            else
                MessageBox.Show("ОШИБКА! Аккаунт не создан");

            db.closeConnection();

        }
        public Boolean checkUser()
        {
            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` = @ul", db.getConnection());
            command.Parameters.Add("@ul", MySqlDbType.VarChar).Value = login_reg.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Такой логин есть, введите другой логин!");
                return true;

            }
            else
                return false;
        }

        public Boolean checkUser2()
        {
            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `pass` = @uP", db.getConnection());
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = pass_reg.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Такой пароль есть, введите другой!");
                return true;

            }
            else
                return false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void name_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
