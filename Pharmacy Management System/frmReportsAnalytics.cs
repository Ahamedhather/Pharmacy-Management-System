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
using System.Windows.Forms.DataVisualization.Charting;

namespace Pharmacy_Management_System
{
    public partial class frmReportsAnalytics : Form
    {
        private PrintDocument printDocument = new PrintDocument();
        DBConnection db = new DBConnection(); 
        private DataTable reportData;
        private int currentRow = 0;
        public frmReportsAnalytics()
        {
            InitializeComponent();
            cmbReportType.Items.AddRange(new string[] { "Daily Sales", "Monthly Sales", "Top Selling", "Low Stock" });
            cmbReportType.SelectedIndex = 0;
            dtFrom.Value = DateTime.Now.AddDays(-7);
            dtTo.Value = DateTime.Now;
        }

        private void LoadDailySales()
        {
            using (MySqlConnection con = db.GetConnection())
            {
                con.Open();
                string query = "SELECT SaleDate, SUM(TotalAmount) AS Total FROM sales WHERE SaleDate BETWEEN @from AND @to GROUP BY SaleDate ORDER BY SaleDate ASC";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                cmd.Parameters.AddWithValue("@to", dtTo.Value.Date);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReport.DataSource = dt;
                DrawChart(dt, "SaleDate", "Total", "Daily Sales");
                ShowTotal(dt);
            }
        }

        // ✅ Monthly Sales Report
        private void LoadMonthlySales()
        {
            using (MySqlConnection con = db.GetConnection())
            {
                con.Open();
                string query = "SELECT DATE_FORMAT(SaleDate, '%Y-%m') AS Month, SUM(TotalAmount) AS Total FROM sales GROUP BY Month ORDER BY Month ASC";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReport.DataSource = dt;
                DrawChart(dt, "Month", "Total", "Monthly Sales");
                ShowTotal(dt);
            }
        }

        // ✅ Top Selling Medicines
        private void LoadTopSelling()
        {
            using (MySqlConnection con = db.GetConnection())
            {
                con.Open();
                string query = "SELECT MedicineName, SUM(Quantity) AS TotalSold FROM sale_items GROUP BY MedicineName ORDER BY TotalSold DESC LIMIT 10";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReport.DataSource = dt;
                DrawChart(dt, "MedicineName", "TotalSold", "Top Selling Medicines");
            }
        }

        // ✅ Low Stock Report
        private void LoadLowStock()
        {
            using (MySqlConnection con = db.GetConnection())
            {
                con.Open();
                string query = "SELECT MedicineName, Quantity, ExpiryDate FROM medicines WHERE Quantity <= 10 OR ExpiryDate <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReport.DataSource = dt;
                chartSales.Series.Clear(); // No chart needed for low stock
                lblTotalSales.Text = $"⚠️ Low stock / Expiring: {dt.Rows.Count} medicines";
            }
        }

        // ✅ Draw Chart
        private void DrawChart(DataTable dt, string xField, string yField, string title)
        {
            chartSales.Series.Clear();
            chartSales.Titles.Clear();
            chartSales.Titles.Add(title);

            Series series = new Series
            {
                Name = title,
                ChartType = SeriesChartType.Column,
                XValueMember = xField,
                YValueMembers = yField
            };

            chartSales.Series.Add(series);
            chartSales.DataSource = dt;
            chartSales.DataBind();
        }

        // ✅ Show total
        private void ShowTotal(DataTable dt)
        {
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["Total"]);

            lblTotalSales.Text = $"💰 Total Sales: Rs. {total:0.00}";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.Text;

            if (reportType == "Daily Sales")
                LoadDailySales();
            else if (reportType == "Monthly Sales")
                LoadMonthlySales();
            else if (reportType == "Top Selling")
                LoadTopSelling();
            else if (reportType == "Low Stock")
                LoadLowStock();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            int leftMargin = 50;
            int topMargin = 80;
            int rowHeight = 25;
            int colWidth = 150;
            int y = topMargin;

            Font headerFont = new Font("Arial", 14, FontStyle.Bold);
            Font cellFont = new Font("Arial", 10);

            // Header
            e.Graphics.DrawString("Pharmacy Management System - Report", headerFont, Brushes.Black, leftMargin, 30);
            e.Graphics.DrawString("Report Type: " + cmbReportType.Text, cellFont, Brushes.Black, leftMargin, 60);
            e.Graphics.DrawString(DateTime.Now.ToString("dd MMM yyyy hh:mm tt"), cellFont, Brushes.Black, e.MarginBounds.Right - 200, 60);

            // Draw column headers
            int x = leftMargin;
            foreach (DataColumn col in reportData.Columns)
            {
                e.Graphics.FillRectangle(Brushes.LightGray, new Rectangle(x, y, colWidth, rowHeight));
                e.Graphics.DrawRectangle(Pens.Black, new Rectangle(x, y, colWidth, rowHeight));
                e.Graphics.DrawString(col.ColumnName, cellFont, Brushes.Black, new RectangleF(x + 5, y + 5, colWidth, rowHeight));
                x += colWidth;
            }

            y += rowHeight;

            // Draw data rows
            while (currentRow < reportData.Rows.Count)
            {
                x = leftMargin;
                DataRow row = reportData.Rows[currentRow];
                foreach (var item in row.ItemArray)
                {
                    e.Graphics.DrawRectangle(Pens.Black, new Rectangle(x, y, colWidth, rowHeight));
                    e.Graphics.DrawString(item.ToString(), cellFont, Brushes.Black, new RectangleF(x + 5, y + 5, colWidth, rowHeight));
                    x += colWidth;
                }

                y += rowHeight;
                currentRow++;

                // Check if we need a new page
                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
            currentRow = 0; // Reset for next print
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data available to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            reportData = ((DataTable)dgvReport.DataSource).Copy();
            currentRow = 0;

            printDocument.DefaultPageSettings.Landscape = true;
            printDocument.PrintPage += PrintDocument_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument;
            preview.Width = 1200;
            preview.Height = 800;
            preview.ShowDialog();
        }
    
    }
}
