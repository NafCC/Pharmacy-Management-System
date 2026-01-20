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
    public partial class Medicine : Form
    {
        public Medicine()
        {
            InitializeComponent();
        }

        private void Medicine_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("INSERT INTO Medicine (MID, MedicineName, CompanyName, Category, Price, Quantity, ExpiryDate) VALUES (@MID, @MedicineName, @CompanyName, @Category, @Price, @Quantity, @ExpiryDate)", con);

            cnn.Parameters.AddWithValue("@MID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@MedicineName", textBox2.Text);
            cnn.Parameters.AddWithValue("@CompanyName", textBox6.Text);
            cnn.Parameters.AddWithValue("@Category", comboBox1.GetItemText(comboBox1.SelectedItem));
            cnn.Parameters.AddWithValue("@Price", textBox5.Text);
            cnn.Parameters.AddWithValue("@Quantity", textBox3.Text);
            cnn.Parameters.AddWithValue("@ExpiryDate", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Medicine Inserted Successfully!");
        }

        private void update_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand(
                "UPDATE Medicine SET MedicineName=@MedicineName, CompanyName=@CompanyName, Category=@Category, " +
                "Price=@Price, Quantity=@Quantity, ExpiryDate=@ExpiryDate WHERE MID=@MID", con);

            cnn.Parameters.AddWithValue("@MID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@MedicineName", textBox2.Text);
            cnn.Parameters.AddWithValue("@CompanyName", textBox6.Text);
            cnn.Parameters.AddWithValue("@Category", comboBox1.GetItemText(comboBox1.SelectedItem));
            cnn.Parameters.AddWithValue("@Price", textBox5.Text);
            cnn.Parameters.AddWithValue("@Quantity", textBox3.Text);
            cnn.Parameters.AddWithValue("@ExpiryDate", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully!");
        }

        private void dlt_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("DELETE FROM Medicine WHERE MID=@MID", con);

            cnn.Parameters.AddWithValue("@MID", int.Parse(textBox1.Text));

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
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("SELECT * FROM Medicine", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
            con.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
