using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;




namespace myECom
{
    public partial class ReportViewerForm : Form
    {
        private int saleID;
        private string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";

        public ReportViewerForm(int sID)
        {
            InitializeComponent();
            saleID = sID;
        }

        private void ReportViewerForm_Load(object sender, EventArgs e)
        {
            showInvoice();
        }

        private void showInvoice()
        {
            try
            {
                DataTable invoiceData = getData();

                if (invoiceData.Rows.Count == 0)
                {
                    MessageBox.Show("No transaction details found.", "Data Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                renderReport(invoiceData);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to render invoice: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private DataTable getData()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT * FROM v_InvoiceDetails WHERE saleID = @saleID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@saleID", saleID);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dataTable);
                    }
                }
            }

            return dataTable;
        }


        private void renderReport(DataTable invoiceData)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            string reportPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReceiptReport.rdlc");
            reportViewer1.LocalReport.ReportPath = reportPath;

            ReportDataSource rds = new ReportDataSource("InvoiceDataSet", invoiceData);
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}