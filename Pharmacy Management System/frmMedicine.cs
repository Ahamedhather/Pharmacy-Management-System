using DGVPrinterHelper;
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
    public partial class frmMedicine : Form
    {
        DBConnection db = new DBConnection();
        int selectedMedicineID = 0;
        public frmMedicine()
        {
            InitializeComponent();
            LoadMedicine();
        }

        private void LoadMedicine()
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
                    dgvMedicine.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading medicines: " + ex.Message);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMedName.Text == "" || txtQty.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all required fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO medicines (MedicineName, Category, Quantity, Price, ExpiryDate, Supplier) " +
                                   "VALUES (@n, @c, @q, @p, @e, @s)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@n", txtMedName.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", cmbCategory.Text);
                    cmd.Parameters.AddWithValue("@q", txtQty.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", dtpExpiry.Value.Date);
                    cmd.Parameters.AddWithValue("@s", txtSupplier.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Medicine added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMedicine();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding medicine: " + ex.Message);
            }
        }

        private void dgvMedicine_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMedicine.Rows[e.RowIndex];
                selectedMedicineID = Convert.ToInt32(row.Cells["MedicineID"].Value);
                txtMedName.Text = row.Cells["MedicineName"].Value.ToString();
                cmbCategory.Text = row.Cells["Category"].Value.ToString();
                txtQty.Text = row.Cells["Quantity"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                dtpExpiry.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMedicineID == 0)
            {
                MessageBox.Show("Please select a medicine to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE medicines SET MedicineName=@n, Category=@c, Quantity=@q, Price=@p, ExpiryDate=@e, Supplier=@s WHERE MedicineID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@n", txtMedName.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", cmbCategory.Text);
                    cmd.Parameters.AddWithValue("@q", txtQty.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", dtpExpiry.Value.Date);
                    cmd.Parameters.AddWithValue("@s", txtSupplier.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedMedicineID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Medicine updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMedicine();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating medicine: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMedicineID == 0)
            {
                MessageBox.Show("Please select a medicine to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this medicine?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM medicines WHERE MedicineID=@id";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", selectedMedicineID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Medicine deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadMedicine();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting medicine: " + ex.Message);
                }
            }
        }
        private void ClearFields()
        {
            txtMedName.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            txtSupplier.Clear();
            cmbCategory.SelectedIndex = -1;
            dtpExpiry.Value = DateTime.Now;
            selectedMedicineID = 0;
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
                    dgvMedicine.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching medicines: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Medicine Management";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvMedicine);
        }
    }
}
