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
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void delete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete patient where patientid=@patientid", con);

            cnn.Parameters.AddWithValue("@PatientID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Deleted Successfully!");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cnn = new SqlCommand("insert into patient values(@patientid,@patientname,@gender,@address,@phone,@age)", con);

            cnn.Parameters.AddWithValue("@PatientID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text); 
            cnn.Parameters.AddWithValue("@Gender", comboBox1.GetItemText(comboBox1.SelectedItem)); 
            cnn.Parameters.AddWithValue("@Address", textBox3.Text); 
            cnn.Parameters.AddWithValue("@Age", textBox6.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox5.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Inserted Successfully");

        }

        private void refresh_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from patient", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void update_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cnn = new SqlCommand("update patient set patientname=@patientname, gender=@gender, address=@address, phone=@phone, age=@age where patientid=@patientid", con);

            cnn.Parameters.AddWithValue("@PatientID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);
            cnn.Parameters.AddWithValue("@Gender", comboBox1.GetItemText(comboBox1.SelectedItem));
            cnn.Parameters.AddWithValue("@Address", textBox3.Text);
            cnn.Parameters.AddWithValue("@Age", textBox6.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox5.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully!");
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from patient", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); 
            textBox2.Clear(); 
            textBox6.Clear(); 
            textBox5.Clear(); 
            textBox3.Clear(); 

            comboBox1.SelectedItem = -1;
        }
    }
}
