using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmacy_Management_System
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard(string fullname)
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + fullname + " (Admin)";
        }

        public void loadform(object Form)
        {
            if (this.mainpanel.Controls.Count > 0)
                this.mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }

        private void cv_Click(object sender, EventArgs e)
        {
            loadform(new frmUserManagement());
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            loadform(new frmMedicine());
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            loadform(new frmPrescription());
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            loadform(new frmSaleItems());
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            loadform(new frmReportsAnalytics());
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            loadform(new frmInventoryControl());
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            new login().Show();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
