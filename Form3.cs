using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ZanzibaRRA
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void REG_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            MySqlCommand command = new MySqlCommand("INSERT INTO `bron` (`ФИО`, `email`, `date`, `number`, `ligoths`, `comm`) VALUES (@fio, @email, @date, @number, @ligoths, @comm);", db.getConnection());

            command.Parameters.Add("@fio", MySqlDbType.VarChar).Value = fio.Text;
            command.Parameters.Add("@email", MySqlDbType.VarChar).Value = email.Text;
            command.Parameters.Add("@date", MySqlDbType.VarChar).Value = date.Text;
            command.Parameters.Add("@number", MySqlDbType.VarChar).Value = number.Text;
            command.Parameters.Add("@ligoths", MySqlDbType.VarChar).Value = ligoths.Text;
            command.Parameters.Add("@comm", MySqlDbType.VarChar).Value = comm.Text;

            if (fio.Text == "")
            {
                MessageBox.Show("Введите ФИО");
                return;
            }
            if (email.Text == "")
            {
                MessageBox.Show("Введите почту");
                return;
            }
            if (date.Text == "")
            {
                MessageBox.Show("Введите дату");
                return;
            }
            if (number.Text == "")
            {
                MessageBox.Show("Введите номер");
                return;
            }


            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
                MessageBox.Show("Всё успешно! Ожидайте звонка");
            else
                MessageBox.Show("ОШИБКА! Введите все необходимые данные");

            db.closeConnection();

        }
    }
}
