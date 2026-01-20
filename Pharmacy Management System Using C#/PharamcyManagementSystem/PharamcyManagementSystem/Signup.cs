using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PharamcyManagementSystem
{
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void signup_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "INSERT INTO logtab (Id, Username, Password, Email) VALUES (@Id, @Username, @Password, @Email)", con);

            cnn.Parameters.AddWithValue("@Id", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@Username", textBox4.Text);
            cnn.Parameters.AddWithValue("@Password", textBox1.Text);
            cnn.Parameters.AddWithValue("@Email", textBox2.Text);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Signup Successfull!");
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
