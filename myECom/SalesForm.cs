using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QRCoder;

namespace myECom
{
    public partial class SalesForm : Form
    {
        private string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";

        public SalesForm()
        {
            InitializeComponent();
        }





        private void SalesForm_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT productID, productName FROM PRODUCTS";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                productcb.DataSource = dt;
                productcb.DisplayMember = "productName";
                productcb.ValueMember = "productID";
            }
            txtBarcode.Focus();
        }

        private void productcb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cartbtn_Click(object sender, EventArgs e)
        {
            if (qtynud.Value <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int prodID = Convert.ToInt32(productcb.SelectedValue);
            string prodName = productcb.Text;
            int qtyToAdd = (int)qtynud.Value;

            if (productDetails(prodID, out decimal price, out int availableStock))
            {
                updateCartItem(prodID, prodName, price, availableStock, qtyToAdd);
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchByBarcode();
                txtBarcode.Clear();
                e.SuppressKeyPress = true;
            }
        }

        private void SearchByBarcode()
        {
            string barcode = txtBarcode.Text.Trim();

            if (string.IsNullOrWhiteSpace(barcode))
            {
                MessageBox.Show("Please scan a valid barcode.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT productID, productName, price, stockQuantity 
                                 FROM PRODUCTS WHERE barcode=@barcode";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show("Product not found!", "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int productID = Convert.ToInt32(dr["productID"]);
                        string productName = dr["productName"].ToString();
                        decimal price = Convert.ToDecimal(dr["price"]);
                        int stock = Convert.ToInt32(dr["stockQuantity"]);

                        updateCartItem(productID, productName, price, stock, 1);
                    }
                }
            }
        }

        private void checkoutbtn_Click(object sender, EventArgs e)
        {
            if (cartdgv.Rows.Count == 0 || (cartdgv.Rows.Count == 1 && cartdgv.Rows[0].IsNewRow))
            {
                MessageBox.Show("Your cart is empty. Cannot process checkout.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string totalText = grandtotallbl.Text.Replace("Total Rs: ", "").Trim();
            if (!decimal.TryParse(totalText, out decimal grandTotal) || grandTotal <= 0)
            {
                MessageBox.Show("Invalid order total amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tempOrderRef = "REF-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string QRPayload = $"--- ECOM PAYMENT GATEWAY ---\n" +
                               $"Order Ref   : {tempOrderRef}\n" +
                               $"Total Payable: Rs. {grandTotal}\n" +
                               $"Please scan with Digital Banking App to pay.";

            showQRCode(QRPayload);

            DialogResult paymentReceived = MessageBox.Show(
                $"QR Code Generated!\n\nTotal Due: Rs. {grandTotal}\n\nHas the customer completed the online payment transfer successfully?",
                "Verify Digital Payment Status",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (paymentReceived != DialogResult.Yes)
            {
                if (qrbox.Image != null)
                {
                    qrbox.Image.Dispose();
                    qrbox.Image = null;
                }
                cartdgv.Rows.Clear();
                updateTotal();
                MessageBox.Show("Transaction aborted. No data was saved to the database.", "Payment Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveSale(grandTotal);
        }

        private void clearcartbtn_Click(object sender, EventArgs e)
        {
            cartdgv.Rows.Clear();
            updateTotal();
        }

        private void updateCartItem(int productID, string productName, decimal price, int availableStock, int qtyToAdd)
        {
            foreach (DataGridViewRow row in cartdgv.Rows)
            {
                if (row.Cells[0].Value != null && Convert.ToInt32(row.Cells[0].Value) == productID)
                {
                    int currentQty = Convert.ToInt32(row.Cells[3].Value);

                    if (currentQty + qtyToAdd > availableStock)
                    {
                        MessageBox.Show($"Not enough stock!\nAvailable: {availableStock}\nAlready in Cart: {currentQty}");
                        return;
                    }

                    row.Cells[3].Value = currentQty + qtyToAdd;
                    row.Cells[4].Value = (currentQty + qtyToAdd) * price;
                    updateTotal();
                    return;
                }
            }

            if (qtyToAdd > availableStock)
            {
                MessageBox.Show($"Not enough stock! Available: {availableStock}");
                return;
            }

            cartdgv.Rows.Add(productID, productName, price, qtyToAdd, price * qtyToAdd);
            updateTotal();
        }

        private bool productDetails(int productID, out decimal price, out int stock)
        {
            price = 0;
            stock = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT price, stockQuantity FROM PRODUCTS WHERE productID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", productID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                price = Convert.ToDecimal(reader["price"]);
                                stock = Convert.ToInt32(reader["stockQuantity"]);
                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to fetch product details: " + ex.Message);
            }
            return false;
        }

        private void showQRCode(string payload)
        {
            try
            {
                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q))
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    Bitmap qrImage = qrCode.GetGraphic(20);

                    if (qrbox.Image != null)
                    {
                        qrbox.Image.Dispose();
                    }
                    qrbox.Image = qrImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate QR Code: " + ex.Message, "UI Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateTotal()
        {
            decimal sum = 0;
            foreach (DataGridViewRow row in cartdgv.Rows)
            {
                if (row.Cells[4].Value != null)
                {
                    sum += Convert.ToDecimal(row.Cells[4].Value);
                }
            }
            grandtotallbl.Text = "Total Rs: " + sum.ToString("N2");
        }

        private void saveSale(decimal grandTotal)
        {
            int newSaleID = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string saleQuery = "INSERT INTO SALES (saleDate, totalAmount) OUTPUT INSERTED.saleID VALUES (GETDATE(), @total)";
                            using (SqlCommand cmd = new SqlCommand(saleQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@total", grandTotal);
                                newSaleID = (int)cmd.ExecuteScalar();
                            }

                            foreach (DataGridViewRow row in cartdgv.Rows)
                            {
                                if (row.Cells[0].Value != null)
                                {
                                    int prodID = Convert.ToInt32(row.Cells[0].Value);
                                    int qty = Convert.ToInt32(row.Cells[3].Value);

                                    string detailQuery = "INSERT INTO SALES_DETAILS (saleID, productID, quantity) VALUES (@sID, @pID, @qty)";
                                    using (SqlCommand detailCmd = new SqlCommand(detailQuery, conn, transaction))
                                    {
                                        detailCmd.Parameters.AddWithValue("@sID", newSaleID);
                                        detailCmd.Parameters.AddWithValue("@pID", prodID);
                                        detailCmd.Parameters.AddWithValue("@qty", qty);
                                        detailCmd.ExecuteNonQuery();
                                    }

                                    string stockQuery = "UPDATE PRODUCTS SET stockQuantity = stockQuantity - @qty WHERE productID = @pID";
                                    using (SqlCommand stockCmd = new SqlCommand(stockQuery, conn, transaction))
                                    {
                                        stockCmd.Parameters.AddWithValue("@qty", qty);
                                        stockCmd.Parameters.AddWithValue("@pID", prodID);
                                        stockCmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            transaction.Commit();
                        }
                        catch (Exception dbEx)
                        {
                            transaction.Rollback();
                            throw new Exception("Database transaction failed. Changes rolled back. Details: " + dbEx.Message);
                        }
                    }
                }

                MessageBox.Show($"Payment Confirmed & Saved!\nGenerated Sale ID: {newSaleID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ReportViewerForm receiptWindow = new ReportViewerForm(newSaleID);
                receiptWindow.Show();

                cartdgv.Rows.Clear();
                updateTotal();

                if (qrbox.Image != null)
                {
                    qrbox.Image.Dispose();
                    qrbox.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fatal Error during checkout process: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void topBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cartdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}