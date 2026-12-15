using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace Pharmacy_Management_System
{
    public partial class frmSaleItems : Form
    {
        DBConnection db = new DBConnection();
        PrintDocument printDoc = new PrintDocument();
        int selectedItemID = 0;
        public frmSaleItems()
        {
            InitializeComponent();
            LoadSaleItems();
        }


        
        private void LoadSaleItems()
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM sale_items";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSaleItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sale items: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSaleID.Text == "" || txtMedicine.Text == "" || txtQty.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO sale_items (SaleID, MedicineName, Quantity, Price) VALUES (@sid, @m, @q, @p)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@sid", txtSaleID.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtMedicine.Text.Trim());
                    cmd.Parameters.AddWithValue("@q", txtQty.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sale item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadSaleItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding sale item: " + ex.Message);
            }
        }

        private void dgvInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSaleItems.Rows[e.RowIndex];
                selectedItemID = Convert.ToInt32(row.Cells["ItemID"].Value);
                txtSaleID.Text = row.Cells["SaleID"].Value.ToString();
                txtMedicine.Text = row.Cells["MedicineName"].Value.ToString();
                txtQty.Text = row.Cells["Quantity"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItemID == 0)
            {
                MessageBox.Show("Please select a record to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE sale_items SET SaleID=@sid, MedicineName=@m, Quantity=@q, Price=@p WHERE ItemID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@sid", txtSaleID.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtMedicine.Text.Trim());
                    cmd.Parameters.AddWithValue("@q", txtQty.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedItemID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sale item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadSaleItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating sale item: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemID == 0)
            {
                MessageBox.Show("Please select a record to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM sale_items WHERE ItemID=@id";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", selectedItemID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Sale item deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadSaleItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting sale item: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            
            txtMedicine.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            txtSearch.Clear();
            selectedItemID = 0;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM sale_items WHERE MedicineName LIKE @s OR SaleID LIKE @s";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSaleItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching sale items: " + ex.Message);
            }
        }


        private void PrintPrescriptionPage(object sender, PrintPageEventArgs e)
        {
            // Print header
            e.Graphics.DrawString("Pharmacy Management System", new Font("Arial", 16, FontStyle.Bold), Brushes.Black, new Point(250, 40));
            e.Graphics.DrawString("SelesIems Details", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(300, 80));

            int y = 130;
           
            e.Graphics.DrawString("Medicine: " + txtMedicine.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Quantity: " + txtQty.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Notes: " + txtPrice.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (selectedItemID == 0)
            {
                MessageBox.Show("Please select a prescription to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printDoc.PrintPage += new PrintPageEventHandler(PrintPrescriptionPage);
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.ShowDialog();
        }
    }
}
