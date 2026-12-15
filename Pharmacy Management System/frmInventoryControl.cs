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
using Microsoft.VisualBasic;

namespace Pharmacy_Management_System
{
    public partial class frmInventoryControl : Form
    {
        DBConnection db = new DBConnection();
        int selectedMedicineID = 0;

        public frmInventoryControl()
        {
            InitializeComponent();
            LoadInventory();
        }



        private void LoadInventory()
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM medicines";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInventory.DataSource = dt;
                }

                HighlightAlerts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }

      
        private void HighlightAlerts()
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.Cells["Quantity"].Value == null || row.Cells["ExpiryDate"].Value == null)
                    continue;

                int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                DateTime expiry = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                DateTime today = DateTime.Now;

                // Low Stock Alert
                if (qty <= 10)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }

                // Expiry Alert (within 30 days or expired)
                else if (expiry <= today.AddDays(30))
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                }
            }

            CountAlerts();
        }

        private void CountAlerts()
        {
            int lowStockCount = 0;
            int expiryCount = 0;

            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.Cells["Quantity"].Value == null || row.Cells["ExpiryDate"].Value == null)
                    continue;

                int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                DateTime expiry = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                DateTime today = DateTime.Now;

                if (qty <= 10) lowStockCount++;
                if (expiry <= today.AddDays(30)) expiryCount++;
            }

            lblLowStock.Text = $"⚠️ Low Stock Medicines: {lowStockCount}";
            lblExpiry.Text = $"⏰ Expiring Soon/Expired: {expiryCount}";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM medicines WHERE MedicineName LIKE @s";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInventory.DataSource = dt;
                }

                HighlightAlerts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching medicines: " + ex.Message);
            }
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                selectedMedicineID = Convert.ToInt32(row.Cells["MedicineID"].Value);
            }
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (selectedMedicineID == 0)
            {
                MessageBox.Show("Please select a medicine to update stock.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newQty = Microsoft.VisualBasic.Interaction.InputBox("Enter new stock quantity:", "Update Stock");

            if (!int.TryParse(newQty, out int qty))
            {
                MessageBox.Show("Please enter a valid number.");
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE medicines SET Quantity=@q WHERE MedicineID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@id", selectedMedicineID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInventory();
        }
    }
}
