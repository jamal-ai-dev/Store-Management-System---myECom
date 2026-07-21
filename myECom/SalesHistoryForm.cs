using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace myECom
{
    public partial class SalesHistoryForm : Form
    {
        private string userRole;
        private string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";

        public SalesHistoryForm(string role)
        {
            InitializeComponent();
            userRole = role;
        }


        private void SalesHistoryForm_Load(object sender, EventArgs e)
        {
            loadHSales();
        }

        private void refreshbtn_Click(object sender, EventArgs e)
        {
            bool success = loadHSales();

            if (success)
            {
                MessageBox.Show("Sales records updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvsaleshistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string selectedSaleID = dgvsaleshistory.Rows[e.RowIndex].Cells[0].Value.ToString();
                loadDetails(selectedSaleID);
            }
        }

        private bool loadHSales()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT saleID AS [Sale ID], saleDate AS [Date & Time], totalAmount AS [Total Amount (Rs.)] FROM SALES ORDER BY saleID DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvsaleshistory.DataSource = dt;

                        dgvdetails.DataSource = null;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load sales records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void loadDetails(string saleID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"SELECT p.productName AS [Item Name], 
                                     sd.quantity AS [Quantity Purchased], 
                                     p.price AS [Unit Price (Rs.)],
                                     (sd.quantity * p.price) AS [Subtotal]
                                     FROM SALES_DETAILS sd
                                     INNER JOIN PRODUCTS p ON sd.productID = p.productID
                                     WHERE sd.saleID = @saleID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleID", saleID);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvdetails.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not fetch sale details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvsaleshistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}