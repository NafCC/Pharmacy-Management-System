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
    public partial class Supplier : Form
    {
        public Supplier()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("insert into supplier (SupplierID, Name, CompanyName, LicenseNo, Phone) values (@SupplierID, @Name, @CompanyName, @LicenseNo, @Phone)", con);

            cnn.Parameters.AddWithValue("@SupplierID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@CompanyName", textBox6.Text);
            cnn.Parameters.AddWithValue("@LicenseNo", textBox5.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox3.Text);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Inserted Successfully!");
        }

        private void update_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("UPDATE supplier SET Name=@Name, CompanyName=@CompanyName, LicenseNo=@LicenseNo, Phone=@Phone WHERE SupplierID=@SupplierID", con);

            cnn.Parameters.AddWithValue("@SupplierID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@CompanyName", textBox6.Text);
            cnn.Parameters.AddWithValue("@LicenseNo", textBox5.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox3.Text);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully!");
        }

        private void dlt_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection( @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("DELETE FROM supplier WHERE SupplierID = @SupplierID", con);

            cnn.Parameters.AddWithValue("@SupplierID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted Successfully!");
        }

        private void clr_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox6.Clear();
            textBox5.Clear();
            textBox3.Clear();
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("SELECT * FROM supplier", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
            con.Close();
        }
    }
}
