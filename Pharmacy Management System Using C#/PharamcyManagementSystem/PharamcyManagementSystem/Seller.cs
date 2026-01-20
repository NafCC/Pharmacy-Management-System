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
    public partial class Seller : Form
    {
        public Seller()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand( "INSERT INTO Seller (SellerID, Name, Age, Gender, Phone, Address) " + "VALUES (@SellerID, @Name, @Age, @Gender, @Phone, @Address)", con);

            cnn.Parameters.AddWithValue("@SellerID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@Age", textBox6.Text);
            cnn.Parameters.AddWithValue("@Gender", comboBox1.SelectedItem.ToString());
            cnn.Parameters.AddWithValue("@Phone", textBox5.Text);
            cnn.Parameters.AddWithValue("@Address", textBox3.Text);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Seller Inserted Successfully!");
        }

        private void update_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "UPDATE Seller SET Name=@Name, Age=@Age, Gender=@Gender, Phone=@Phone, Address=@Address " +
                "WHERE SellerID=@SellerID", con);

            cnn.Parameters.AddWithValue("@SellerID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@Age", textBox6.Text);
            cnn.Parameters.AddWithValue("@Gender", comboBox1.SelectedItem.ToString());
            cnn.Parameters.AddWithValue("@Phone", textBox5.Text);
            cnn.Parameters.AddWithValue("@Address", textBox3.Text);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Seller Updated Successfully!");
        }

        private void dlt_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "DELETE FROM Seller WHERE SellerID=@SellerID", con);

            cnn.Parameters.AddWithValue("@SellerID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Seller Deleted Successfully!");
        }

        private void clr_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear(); 
            textBox6.Clear(); 
            textBox5.Clear();
            textBox3.Clear();

            comboBox1.SelectedIndex = -1;
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
       @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("SELECT * FROM Seller", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
            con.Close();
        }
    }
}
