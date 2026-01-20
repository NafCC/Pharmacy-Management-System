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
    public partial class Prescription : Form
    {
        public Prescription()
        {
            InitializeComponent();
        }

        private void Prescription_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void insert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("INSERT INTO Prescription (PID, PatientName, DoctorName, DrugName, Quantity, Date) VALUES (@PID, @PatientName, @DoctorName, @DrugName, @Quantity, @Date)", con);

            cnn.Parameters.AddWithValue("@PID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);
            cnn.Parameters.AddWithValue("@DoctorName", textBox6.Text);
            cnn.Parameters.AddWithValue("@DrugName", textBox5.Text);
            cnn.Parameters.AddWithValue("@Quantity", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@Date", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Prescription Inserted Successfully!");
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        { 
            if(e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("UPDATE Prescription SET PatientName=@PatientName, DoctorName=@DoctorName, DrugName=@DrugName, Quantity=@Quantity, Date=@Date WHERE PID=@PID", con);

            cnn.Parameters.AddWithValue("@PID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);
            cnn.Parameters.AddWithValue("@DoctorName", textBox6.Text);
            cnn.Parameters.AddWithValue("@DrugName", textBox5.Text);
            cnn.Parameters.AddWithValue("@Quantity", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@Date", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Prescription Updated Successfully!");
        }

        private void dlt_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("DELETE FROM Prescription WHERE PID = @PID", con);

            cnn.Parameters.AddWithValue("@PID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Prescription Deleted Successfully!");
        }

        private void clr_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); 
            textBox2.Clear(); 
            textBox6.Clear(); 
            textBox5.Clear(); 
            textBox3.Clear(); 
            dateTimePicker1.Value = DateTime.Now;
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\NAF\Documents\pharmacydb.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cnn = new SqlCommand("SELECT * FROM Prescription", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
            con.Close();
        }
    }
}
