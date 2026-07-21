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
using System.Windows.Forms.DataVisualization.Charting;

namespace myECom
{
    public partial class ForecastForm : Form
    {
        private string role;
        private string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";

        private List<dataPoints> historicalData = new List<dataPoints>();

        public ForecastForm(string r)
        {
            InitializeComponent();
            role = r;
        }





        private void ForecastForm_Load(object sender, EventArgs e)
        {
            SetupChart();
            loadData();
        }

        private void SetupChart()
        {
            salesChart.Series.Clear();
            salesChart.ChartAreas.Clear();

            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Timeline (Days)";
            chartArea.AxisY.Title = "Daily Revenue (Rs.)";

            chartArea.BackColor = Color.White;
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(243, 244, 246);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(243, 244, 246);
            chartArea.AxisX.LabelStyle.ForeColor = Color.FromArgb(107, 114, 128);
            chartArea.AxisY.LabelStyle.ForeColor = Color.FromArgb(107, 114, 128);
            chartArea.AxisX.TitleForeColor = Color.FromArgb(55, 65, 81);
            chartArea.AxisY.TitleForeColor = Color.FromArgb(55, 65, 81);

            salesChart.ChartAreas.Add(chartArea);

            Series historySeries = new Series("Historical Sales")
            {
                ChartType = SeriesChartType.Line,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                BorderWidth = 2,
                Color = Color.FromArgb(99, 102, 241)
            };

            Series forecastSeries = new Series("Regression Forecast")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.OrangeRed,
                BorderDashStyle = ChartDashStyle.Dash,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                BorderWidth = 2
            };

            salesChart.Series.Add(historySeries);
            salesChart.Series.Add(forecastSeries);

            if (salesChart.Legends.Count == 0)
            {
                Legend leg = new Legend("DefaultLegend");
                leg.Docking = Docking.Top;
                leg.Alignment = StringAlignment.Center;
                salesChart.Legends.Add(leg);
            }
        }

        private void loadData()
        {
            historicalData = getSales();
            if (!dataCheck(historicalData)) return;

            chartClearing(clearHistory: true);

            foreach (var h in historicalData)
            {
                chartPlotting(h.x, h.y, "Historical Sales");
            }

            statuslbl.Text = "Status: Data successfully fetched";
            statuslbl.ForeColor = Color.FromArgb(52, 211, 153);
        }

        private void generatebtn_Click(object sender, EventArgs e)
        {
            if (!dataCheck(historicalData)) return;

            double m, b;
            linearRegression(historicalData, out m, out b);

            chartClearing(clearHistory: false);
            forecastdgv.Rows.Add("--- FUTURE ---", "---");

            double lastDay = historicalData.Max(p => p.x);

            for (int i = 1; i <= 30; i += 5)
            {
                double nextDay = lastDay + i;
                double predictedSales = (m * nextDay) + b;

                if (predictedSales < 0) predictedSales = 0;

                chartPlotting(nextDay, predictedSales, "Regression Forecast");
                saveToDB(nextDay, predictedSales);
            }

            statuslbl.Text = "Status: Future prediction generated";
            statuslbl.ForeColor = Color.FromArgb(96, 165, 250);
            MessageBox.Show("Future forecast generated and saved to Database!", "Forecast Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            loadData();
        }

        private void chartPlotting(double day, double amount, string seriesName)
        {
            forecastdgv.Rows.Add("Day " + day, amount.ToString("N2"));
            salesChart.Series[seriesName].Points.AddXY(day, amount);
        }

        private void chartClearing(bool clearHistory)
        {
            forecastdgv.Rows.Clear();
            salesChart.Series["Regression Forecast"].Points.Clear();

            if (clearHistory)
            {
                salesChart.Series["Historical Sales"].Points.Clear();
            }
        }

        private bool dataCheck(List<dataPoints> data)
        {
            if (data.Count < 2)
            {
                MessageBox.Show("Not enough sales data to forecast.\nPlease add more sales records.", "Insufficient Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                statuslbl.Text = "Status: Insufficient Data";
                statuslbl.ForeColor = Color.FromArgb(248, 113, 113);
                return false;
            }
            return true;
        }

        private List<dataPoints> getSales()
        {
            List<dataPoints> points = new List<dataPoints>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT CAST(saleDate AS DATE), SUM(totalAmount) FROM SALES " +
                               "GROUP BY CAST(saleDate AS DATE) ORDER BY 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int dayCount = 1;

                while (reader.Read())
                {
                    double dailyTotal = Convert.ToDouble(reader[1]);
                    points.Add(new dataPoints { x = dayCount, y = dailyTotal });
                    dayCount++;
                }
            }
            return points;
        }

        private void linearRegression(List<dataPoints> points, out double m, out double b)
        {
            int n = points.Count;
            double sumx = 0, sumy = 0, sumxy = 0, sumxx = 0;

            foreach (var p in points)
            {
                sumx += p.x;
                sumy += p.y;
                sumxy += p.x * p.y;
                sumxx += p.x * p.x;
            }

            double sumsumxy = n * (sumxy) - (sumx * sumy);
            double sumsumxx = n * (sumxx) - (sumx * sumx);

            m = sumsumxy / sumsumxx;

            double meanX = sumx / n;
            double meanY = sumy / n;
            b = meanY - (m * meanX);
        }

        private void saveToDB(double target, double amount)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "INSERT INTO FORECAST_DATA (targetDay, predictedRevenue) VALUES (@target, @amount)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@target", target);
                cmd.Parameters.AddWithValue("@amount", amount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }


}