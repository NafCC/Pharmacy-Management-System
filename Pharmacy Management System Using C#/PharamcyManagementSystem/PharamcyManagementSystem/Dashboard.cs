using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharamcyManagementSystem
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void patient_Click(object sender, EventArgs e)
        {
            Patient py = new Patient();
            py.Show();
        }

        private void doctor_Click(object sender, EventArgs e)
        {
            Doctor dc = new Doctor();
            dc.Show();

        }

        private void supplier_Click(object sender, EventArgs e)
        {
            Supplier sp = new Supplier();
            sp.Show();
        }

        private void prescription_Click(object sender, EventArgs e)
        {
            Prescription pr = new Prescription();
            pr.Show();
        }

        private void medicine_Click(object sender, EventArgs e)
        {
            Medicine md = new Medicine();
            md.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void seller_Click(object sender, EventArgs e)
        {
            Seller slr = new Seller();
            slr.Show();
        }

        private void sale_Click(object sender, EventArgs e)
        {
            Sale sl = new Sale();
            sl.Show();
        }
    }
}
