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
using System.Drawing.Printing;


namespace Pharmacy_Management_System
{
    public partial class frmPrescription : Form
    {
        DBConnection db = new DBConnection();
        int selectedPrescriptionID = 0;
        PrintDocument printDoc = new PrintDocument();
        public frmPrescription()
        {
            InitializeComponent();
            LoadPrescriptions();
        }


        private void LoadPrescriptions()
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM prescriptions";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPrescription.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading prescriptions: " + ex.Message);
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtPatient.Text == "" || txtDoctor.Text == "" || txtMedicine.Text == "")
            {
                MessageBox.Show("Please fill all required fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO prescriptions (PatientName, DoctorName, MedicineName, Dosage, Quantity, DateIssued, Notes) " +
                                   "VALUES (@p, @d, @m, @dos, @q, @date, @n)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@p", txtPatient.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDoctor.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtMedicine.Text.Trim());
                    cmd.Parameters.AddWithValue("@dos", txtDosage.Text.Trim());
                    cmd.Parameters.AddWithValue("@q", txtQuantity.Text.Trim());
                    cmd.Parameters.AddWithValue("@date", dtpIssued.Value.Date);
                    cmd.Parameters.AddWithValue("@n", txtNotes.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Prescription added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPrescriptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding prescription: " + ex.Message);
            }
        }

        private void dgvPrescription_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPrescription.Rows[e.RowIndex];
                selectedPrescriptionID = Convert.ToInt32(row.Cells["PrescriptionID"].Value);
                txtPatient.Text = row.Cells["PatientName"].Value.ToString();
                txtDoctor.Text = row.Cells["DoctorName"].Value.ToString();
                txtMedicine.Text = row.Cells["MedicineName"].Value.ToString();
                txtDosage.Text = row.Cells["Dosage"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                dtpIssued.Value = Convert.ToDateTime(row.Cells["DateIssued"].Value);
                txtNotes.Text = row.Cells["Notes"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPrescriptionID == 0)
            {
                MessageBox.Show("Please select a prescription to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE prescriptions SET PatientName=@p, DoctorName=@d, MedicineName=@m, Dosage=@dos, Quantity=@q, DateIssued=@date, Notes=@n WHERE PrescriptionID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@p", txtPatient.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDoctor.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtMedicine.Text.Trim());
                    cmd.Parameters.AddWithValue("@dos", txtDosage.Text.Trim());
                    cmd.Parameters.AddWithValue("@q", txtQuantity.Text.Trim());
                    cmd.Parameters.AddWithValue("@date", dtpIssued.Value.Date);
                    cmd.Parameters.AddWithValue("@n", txtNotes.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedPrescriptionID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Prescription updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPrescriptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating prescription: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPrescriptionID == 0)
            {
                MessageBox.Show("Please select a prescription to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this prescription?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM prescriptions WHERE PrescriptionID=@id";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", selectedPrescriptionID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Prescription deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadPrescriptions();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting prescription: " + ex.Message);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM prescriptions WHERE PatientName LIKE @s OR DoctorName LIKE @s";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPrescription.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching prescriptions: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            txtPatient.Clear();
            txtDoctor.Clear();
            txtMedicine.Clear();
            txtDosage.Clear();
            txtQuantity.Clear();
            txtNotes.Clear();
            dtpIssued.Value = DateTime.Now;
            selectedPrescriptionID = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (selectedPrescriptionID == 0)
            {
                MessageBox.Show("Please select a prescription to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printDoc.PrintPage += new PrintPageEventHandler(PrintPrescriptionPage);
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.ShowDialog();
        }

        private void PrintPrescriptionPage(object sender, PrintPageEventArgs e)
        {
            // Print header
            e.Graphics.DrawString("Pharmacy Management System", new Font("Arial", 16, FontStyle.Bold), Brushes.Black, new Point(250, 40));
            e.Graphics.DrawString("Prescription Details", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(300, 80));

            int y = 130;
            e.Graphics.DrawString("Patient Name: " + txtPatient.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Doctor Name: " + txtDoctor.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Medicine: " + txtMedicine.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Dosage: " + txtDosage.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Quantity: " + txtQuantity.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 30;
            e.Graphics.DrawString("Date Issued: " + dtpIssued.Value.ToString("dd/MM/yyyy"), new Font("Arial", 11), Brushes.Black, new Point(100, y));
            y += 40;
            e.Graphics.DrawString("Notes: " + txtNotes.Text, new Font("Arial", 11), Brushes.Black, new Point(100, y));
        
    }
    }
}
