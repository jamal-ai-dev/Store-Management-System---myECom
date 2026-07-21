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
    public partial class Dashboard : Form
    {
        private string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";
        private string userRole;

        public Dashboard(string role)
        {
            InitializeComponent();
            userRole = role;
        }



        private void Dashboard_Load(object sender, EventArgs e)
        {
            roleCheck();
            loadDashboard();
        }

        private void roleCheck()
        {
            if (userRole != "Admin")
            {
                inventorybtn.Enabled = false;
                forecastbtn.Enabled = false;
                historybtn.Enabled = false;

                inventorybtn.ForeColor = Color.FromArgb(100, 100, 120);
                forecastbtn.ForeColor = Color.FromArgb(100, 100, 120);
                historybtn.ForeColor = Color.FromArgb(100, 100, 120);
            }
        }

        private void loadDashboard()
        {
            try
            {
                double totalRevenue = getRevenue();
                revenuelbl.Text = $"Rs. {totalRevenue:N0}";

                int activeProducts = getActiveProductsCount();
                lblP1Val.Text = activeProducts.ToString("N0");

                int ordersProcessed = getOrdersCount();
                lblP2Val.Text = ordersProcessed.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not calculate dashboard metrics: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                revenuelbl.Text = "Rs. Error";
                lblP1Val.Text = "Error";
                lblP2Val.Text = "Error";
            }
        }

        private double getRevenue()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT SUM(totalAmount) FROM SALES";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != DBNull.Value && result != null)
                    {
                        return Convert.ToDouble(result);
                    }
                    return 0.00;
                }
            }
        }

        private int getActiveProductsCount()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(productID) FROM PRODUCTS";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != DBNull.Value && result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    return 0;
                }
            }
        }

        private int getOrdersCount()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(saleID) FROM SALES";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != DBNull.Value && result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    return 0;
                }
            }
        }

        private void OpenForm(Form newForm, bool hideCurrent = false)
        {
            newForm.Show();
            if (hideCurrent)
            {
                this.Hide();
            }
        }

        private void inventorybtn_Click(object sender, EventArgs e)
        {
            OpenForm(new InventoryForm(userRole));
        }

        private void salesbtn_Click(object sender, EventArgs e)
        {
            OpenForm(new SalesForm());
        }

        private void forecastbtn_Click(object sender, EventArgs e)
        {
            OpenForm(new ForecastForm(userRole));
        }

        private void historybtn_Click(object sender, EventArgs e)
        {
            OpenForm(new SalesHistoryForm(userRole));
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            OpenForm(new LoginForm(), hideCurrent: true);

            Application.Exit();
        }

        private void sideHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mainCard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}