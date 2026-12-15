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

namespace Pharmacy_Management_System
{
    public partial class login : Form
    {
        DBConnection db = new DBConnection();
        public login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter both username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection con = db.GetConnection();
                con.Open();

                string query = "SELECT * FROM users WHERE Username=@user AND Password=@pass";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["Role"].ToString();
                    string fullname = reader["FullName"].ToString();
                    reader.Close();
                    con.Close();

                    MessageBox.Show($"Welcome {fullname} ({role})", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ Open Dashboard Based on Role
                    this.Hide();

                    if (role == "Admin")
                    {
                        AdminDashboard admin = new AdminDashboard(fullname);
                        admin.Show();
                    }
                    else if (role == "Pharmacist")
                    {
                        PharmacistDashboard pharma = new PharmacistDashboard(fullname);
                        pharma.Show();
                    }
                    else if (role == "Staff")
                    {
                        StaffDashboard staff = new StaffDashboard(fullname);
                        staff.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
