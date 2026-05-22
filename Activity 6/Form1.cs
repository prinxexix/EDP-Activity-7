using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Activity5Reports
{
    public partial class Form1 : Form
    {
        private const string ConnectionString = "Server=localhost;Database=ecom;Uid=root;Pwd=;SslMode=none;";

        public Form1()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            cmbTransactionType.Items.AddRange(new[]
            {
                "Sales Transaction",
                "Product Performance",
                "Customer History"
            });
            cmbTransactionType.SelectedIndex = 0;
            txtPreparedBy.Text = Environment.UserName;
            LoadCurrentRecords();
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            LoadCurrentRecords();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            var dataTable = GetCurrentDataTable();
            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("There is no data to export. Load a transaction first.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var transactionType = cmbTransactionType.SelectedItem?.ToString() ?? "Sales Transaction";
            var saveFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            Directory.CreateDirectory(saveFolder);
            var fileName = $"{transactionType.Replace(' ', '_')}_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var outputFile = Path.Combine(saveFolder, fileName);

            ExcelReportGenerator.ExportReport(transactionType, dataTable, txtPreparedBy.Text.Trim(), outputFile);

            MessageBox.Show($"Report exported successfully to:\n{outputFile}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblStatus.Text = $"Saved report: {fileName}";
        }

        private void LoadCurrentRecords()
        {
            var transactionType = cmbTransactionType.SelectedItem?.ToString() ?? "Sales Transaction";
            DataTable table;
            string query;

            switch (transactionType)
            {
                case "Product Performance":
                    query = "SELECT product_name AS `Product`, total_quantity_sold AS `Quantity Sold`, total_sales AS `Total Sales` FROM product_sales_summary ORDER BY total_quantity_sold DESC LIMIT 20";
                    break;
                case "Customer History":
                    query = "SELECT full_name AS `Customer`, SUM(subtotal) AS `Total Spent`, COUNT(*) AS `Order Count` FROM user_purchase_history GROUP BY full_name ORDER BY `Total Spent` DESC LIMIT 20";
                    break;
                default:
                    query = @"SELECT Month, `Total Sales`, `Order Count`
FROM (
    SELECT DATE_FORMAT(order_date, '%Y-%m') AS Month,
           SUM(total_amount) AS `Total Sales`,
           COUNT(*) AS `Order Count`
    FROM sales_report
    GROUP BY YEAR(order_date), MONTH(order_date)
    ORDER BY YEAR(order_date) DESC, MONTH(order_date) DESC
    LIMIT 12
) AS RecentMonths
ORDER BY Month";
                    break;
            }

            table = GetQueryData(query);
            dataGridViewRecords.DataSource = table;
            lblStatus.Text = $"Loaded {table.Rows.Count} records for {transactionType}.";
        }

        private DataTable GetCurrentDataTable()
        {
            if (dataGridViewRecords.DataSource is DataTable table)
            {
                return table.Copy();
            }

            LoadCurrentRecords();
            return dataGridViewRecords.DataSource as DataTable ?? new DataTable();
        }

        private static DataTable GetQueryData(string query)
        {
            var table = new DataTable();
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var command = new MySqlCommand(query, connection);
                using var adapter = new MySqlDataAdapter(command);
                adapter.Fill(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load data from the database:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return table;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

