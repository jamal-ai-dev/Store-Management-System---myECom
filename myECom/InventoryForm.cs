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

namespace myECom
{
    public partial class InventoryForm : Form
    {
        private string userRole;
        string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";

        public InventoryForm(string r)
        {
            InitializeComponent();
            userRole = r;
        }




        private void TopBar_Paint(object sender, PaintEventArgs pe)
        {
            using (var p = new Pen(Color.FromArgb(230, 232, 236), 1))
            {
                pe.Graphics.DrawLine(p, 0, this.topBar.Height - 1, this.topBar.Width, this.topBar.Height - 1);
            }
        }



        private void InventoryForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDropdowns();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form defaults: " + ex.Message, "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDropdowns()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                string catQuery = "SELECT categoryID, categoryName FROM CATEGORIES";
                SqlDataAdapter catDa = new SqlDataAdapter(catQuery, conn);
                DataTable catDt = new DataTable();
                catDa.Fill(catDt);

                categorycb.DataSource = catDt;
                categorycb.DisplayMember = "categoryName";
                categorycb.ValueMember = "categoryID";

                string suppQuery = "SELECT supplierID, supplierName FROM SUPPLIERS";
                SqlDataAdapter suppDa = new SqlDataAdapter(suppQuery, conn);
                DataTable suppDt = new DataTable();
                suppDa.Fill(suppDt);

                suppidcb.DataSource = suppDt;
                suppidcb.DisplayMember = "supplierName";
                suppidcb.ValueMember = "supplierID";
            }
        }

        public void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                productsdgv.DataSource = dt;
            }
        }

        private void productsdgv_SelectionChanged(object sender, EventArgs e)
        {
            if (this.productsdgv.CurrentRow == null) return;
            var row = this.productsdgv.CurrentRow;
            pnametxt.Text = row.Cells["productName"].Value?.ToString() ?? "";
            pricetxt.Text = row.Cells["price"].Value?.ToString() ?? "";
            stocktxt.Text = row.Cells["stockQuantity"].Value?.ToString() ?? "";

            try { categorycb.SelectedValue = row.Cells["categoryID"].Value; } catch { }
            try { suppidcb.SelectedValue = row.Cells["supplierID"].Value; } catch { }
        }

        private void productsdgv_DataSourceChanged(object sender, EventArgs e)
        {
            RefreshStats();
        }


        private void searchBox_TextChanged(object sender, EventArgs e)
        {
            string q = searchBox.Text.Trim();
            if (q == "")
            {
                LoadData();
                return;
            }

            var dt = this.productsdgv.DataSource as DataTable;
            if (dt != null) dt.DefaultView.RowFilter = $"productName LIKE '%{q}%'";
        }

        private void RefreshStats()
        {
            var dt = this.productsdgv.DataSource as DataTable;
            if (dt == null) return;

            int total = dt.Rows.Count;
            int low = 0;
            decimal value = 0;

            foreach (DataRow row in dt.Rows)
            {
                int stock = 0;
                decimal price = 0;
                int.TryParse(row["stockQuantity"]?.ToString(), out stock);
                decimal.TryParse(row["price"]?.ToString(), out price);

                if (stock < 10) low++;
                value += stock * price;
            }

            lblTotalNum.Text = total.ToString();
            lblLowNum.Text = low.ToString();
            lblValueNum.Text = "Rs " + value.ToString("N0");
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(pnametxt.Text) ||
                string.IsNullOrWhiteSpace(pricetxt.Text) ||
                string.IsNullOrWhiteSpace(stocktxt.Text) ||
                categorycb.SelectedValue == null ||
                suppidcb.SelectedValue == null)
            {
                MessageBox.Show("Please fill all fields and select valid dropdown options!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(pricetxt.Text, out decimal price)) return;
            if (!int.TryParse(stocktxt.Text, out int stock)) return;

            int catId = Convert.ToInt32(categorycb.SelectedValue);
            int suppId = Convert.ToInt32(suppidcb.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string insertQuery = @"INSERT INTO Products 
                                   (productName, categoryID, price, stockQuantity, supplierID) 
                                   VALUES (@name, @category, @price, @stock, @supp)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", pnametxt.Text.Trim());
                        cmd.Parameters.AddWithValue("@category", catId);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@supp", suppId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnametxt.Clear(); pricetxt.Clear(); stocktxt.Clear();
                if (categorycb.Items.Count > 0) categorycb.SelectedIndex = 0;
                if (suppidcb.Items.Count > 0) suppidcb.SelectedIndex = 0;
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database saving failure: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (productsdgv.CurrentRow == null || productsdgv.CurrentRow.Cells[0].Value == null) return;

            if (categorycb.SelectedValue == null || suppidcb.SelectedValue == null ||
                !decimal.TryParse(pricetxt.Text, out decimal price) ||
                !int.TryParse(stocktxt.Text, out int stock))
            {
                MessageBox.Show("Please ensure all fields are valid.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object productId = productsdgv.CurrentRow.Cells[0].Value;
            int catId = Convert.ToInt32(categorycb.SelectedValue);
            int suppId = Convert.ToInt32(suppidcb.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"UPDATE PRODUCTS 
                             SET productName = @name, categoryID = @category, price = @price, stockQuantity = @stock, supplierID = @supp 
                             WHERE productID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", productId);
                        cmd.Parameters.AddWithValue("@name", pnametxt.Text.Trim());
                        cmd.Parameters.AddWithValue("@category", catId);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@supp", suppId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Product Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed updating record entry: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "DELETE FROM Products WHERE ProductID=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", productsdgv.CurrentRow.Cells[0].Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    pnametxt.Clear(); pricetxt.Clear(); stocktxt.Clear();
                    LoadData();
                }
            }
        }

        private void productsdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}