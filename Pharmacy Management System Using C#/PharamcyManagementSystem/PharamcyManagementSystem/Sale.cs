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
    public partial class Sale : Form
    {
        public Sale()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "INSERT INTO Sale (SaleID, SellerName, Item, TotalAmount, Date) " +
                "VALUES (@SaleID, @SellerName, @Item, @TotalAmount, @Date)", con);

            cnn.Parameters.AddWithValue("@SaleID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@SellerName", textBox2.Text);
            cnn.Parameters.AddWithValue("@Item", textBox3.Text);
            cnn.Parameters.AddWithValue("@TotalAmount", textBox4.Text);
            cnn.Parameters.AddWithValue("@Date", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Sale Inserted Successfully!");
        }

        private void update_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
       @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "UPDATE Sale SET SellerName=@SellerName, Item=@Item, TotalAmount=@TotalAmount, Date=@Date " +
                "WHERE SaleID=@SaleID", con);

            cnn.Parameters.AddWithValue("@SaleID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@SellerName", textBox2.Text);
            cnn.Parameters.AddWithValue("@Item", textBox3.Text);
            cnn.Parameters.AddWithValue("@TotalAmount", textBox4.Text);
            cnn.Parameters.AddWithValue("@Date", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Sale Updated Successfully!");
        }

        private void dlt_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "DELETE FROM Sale WHERE SaleID=@SaleID", con);

            cnn.Parameters.AddWithValue("@SaleID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Sale Deleted Successfully!");
        }

        private void clr_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            dateTimePicker1.Value = DateTime.Now;
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
     @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("SELECT * FROM Sale", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
            con.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
