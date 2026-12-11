using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.MengAV.Sprint6.Task5.V4.Lib;

namespace Tyuiu.MengAV.Sprint6.Task5.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataServies ds = new DataServies();

        private void buttonRez_MAV_Click(object sender, EventArgs e)
        {
            string path = Path.GetFullPath(@"../../../../InPutDataFileTask5V4.txt");

            try
            {
                DataServies ds = new DataServies();
                double[] values = ds.LoadFromDataFile(path);

                dataGridViewMatrics_MAV.Rows.Clear();
                dataGridViewMatrics_MAV.Columns.Clear();
                dataGridViewMatrics_MAV.AllowUserToAddRows = false;
                dataGridViewMatrics_MAV.ColumnCount = 2;
                dataGridViewMatrics_MAV.Columns[0].Name = "№";
                dataGridViewMatrics_MAV.Columns[1].Name = "Значение";

                chartFunction_MAV.Series.Clear();

                var series = new Series("Значения")
                {
                    ChartType = SeriesChartType.Column
                };

                for (int i = 0; i < values.Length; i++)
                {
                    string formattedValue = values[i].ToString("0.###", CultureInfo.GetCultureInfo("ru-RU"));

                    dataGridViewMatrics_MAV.Rows.Add(i + 1, formattedValue);
                    series.Points.AddXY(i + 1, values[i]);
                }

                chartFunction_MAV.Series.Add(series);
                chartFunction_MAV.ChartAreas[0].AxisX.Title = "Номер значения";
                chartFunction_MAV.ChartAreas[0].AxisY.Title = "Значение";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_MAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск выполнил Менг А.В. группа ПИНб-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
