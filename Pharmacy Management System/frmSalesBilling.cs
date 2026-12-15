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
using DGVPrinterHelper;

namespace Pharmacy_Management_System
{
    public partial class frmSalesBilling : Form
    {
        DBConnection db = new DBConnection();
        DataTable invoiceTable = new DataTable();
        public frmSalesBilling()
        {
            InitializeComponent();
            SetupInvoiceTable();
            LoadMedicineList();
        }

        private void SetupInvoiceTable()
        {
            invoiceTable.Columns.Add("MedicineName");
            invoiceTable.Columns.Add("Quantity", typeof(int));
            invoiceTable.Columns.Add("Price", typeof(decimal));
            invoiceTable.Columns.Add("Total", typeof(decimal));
            dgvInvoice.DataSource = invoiceTable;
        }
        private void LoadMedicineList()
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT MedicineName, Price FROM medicines";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    cmbMedicine.Items.Clear();
                    while (reader.Read())
                    {
                        cmbMedicine.Items.Add(reader["MedicineName"].ToString());
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading medicines: " + ex.Message);
            }
        }


       

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in invoiceTable.Rows)
                total += Convert.ToDecimal(row["Total"]);

            txtTotal.Text = total.ToString("0.00");
        }


        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbMedicine.Text == "" || txtQty.Text == "")
            {
                MessageBox.Show("Please select a medicine and quantity.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = int.Parse(txtQty.Text);
            decimal price = decimal.Parse(txtPrice.Text);
            decimal total = qty * price;

            invoiceTable.Rows.Add(cmbMedicine.Text, qty, price, total);
            CalculateTotal();
            cmbMedicine.SelectedIndex = -1;
            txtQty.Clear();
            txtPrice.Clear();
        }

        private void ClearFields()
        {
            txtCustomer.Clear();
            cmbMedicine.SelectedIndex = -1;
            txtPrice.Clear();
            txtQty.Clear();
            txtTotal.Clear();
            invoiceTable.Clear();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (invoiceTable.Rows.Count == 0)
            {
                MessageBox.Show("No items added.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    MySqlTransaction trans = con.BeginTransaction();

                    // Generate invoice number
                    string invoiceNo = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    // Insert into sales table
                    string saleQuery = "INSERT INTO sales (InvoiceNo, SaleDate, CustomerName, TotalAmount) VALUES (@inv, @date, @cust, @total)";
                    MySqlCommand cmd = new MySqlCommand(saleQuery, con, trans);
                    cmd.Parameters.AddWithValue("@inv", invoiceNo);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@cust", txtCustomer.Text.Trim());
                    cmd.Parameters.AddWithValue("@total", Convert.ToDecimal(txtTotal.Text));
                    cmd.ExecuteNonQuery();

                    long saleID = cmd.LastInsertedId;

                    // Insert each sale item
                    foreach (DataRow row in invoiceTable.Rows)
                    {
                        string itemQuery = "INSERT INTO sale_items (SaleID, MedicineName, Quantity, UnitPrice, TotalPrice) VALUES (@sid, @m, @q, @p, @t)";
                        MySqlCommand itemCmd = new MySqlCommand(itemQuery, con, trans);
                        itemCmd.Parameters.AddWithValue("@sid", saleID);
                        itemCmd.Parameters.AddWithValue("@m", row["MedicineName"]);
                        itemCmd.Parameters.AddWithValue("@q", row["Quantity"]);
                        itemCmd.Parameters.AddWithValue("@p", row["Price"]);
                        itemCmd.Parameters.AddWithValue("@t", row["Total"]);
                        itemCmd.ExecuteNonQuery();

                        // Update stock in medicines table
                        string stockQuery = "UPDATE medicines SET Quantity = Quantity - @q WHERE MedicineName=@m";
                        MySqlCommand stockCmd = new MySqlCommand(stockQuery, con, trans);
                        stockCmd.Parameters.AddWithValue("@q", row["Quantity"]);
                        stockCmd.Parameters.AddWithValue("@m", row["MedicineName"]);
                        stockCmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                }

                MessageBox.Show("Invoice generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating invoice: " + ex.Message);
            }
       
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT Price FROM medicines WHERE MedicineName=@name";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", cmbMedicine.Text);
                    object result = cmd.ExecuteScalar();
                    txtPrice.Text = result != null ? result.ToString() : "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching price: " + ex.Message);
            }
        }

        private void cmbMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT Price FROM medicines WHERE MedicineName=@name";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", cmbMedicine.Text);
                    object result = cmd.ExecuteScalar();
                    txtPrice.Text = result != null ? result.ToString() : "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching price: " + ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Sale Report";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvInvoice);
        }
    }
}
