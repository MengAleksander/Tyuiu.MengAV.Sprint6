using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.MengAV.Sprint6.Task4.V9.Lib;

namespace Tyuiu.MengAV.Sprint6.Task4.V9
{
    public partial class FormMain : Form
    {
        DataServies ds = new DataServies();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonRez_MAV_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxX_MAV.Text, out int startValue) ||
        !int.TryParse(textBoxY_MAV.Text, out int stopValue))
            {
                textBoxRez_MAV.Text = "Введите целые начальное и конечное значения.";
                return;
            }

            if (stopValue < startValue)
            {
                textBoxRez_MAV.Text = "Конечное значение должно быть не меньше начального.";
                return;
            }

            double[] values = ds.GetMassFunction(startValue, stopValue);

            var output = new StringBuilder();
            output.AppendLine("    x |     F(x)");
            output.AppendLine("------+---------");

            chartFunction_MAV.Series.Clear();

            var series = new Series("F(x)")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2
            };

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;

                output.AppendLine($"{x,5} | {values[i],8}");
                series.Points.AddXY(x, values[i]);
            }

            chartFunction_MAV.Series.Add(series);
            chartFunction_MAV.ChartAreas[0].AxisX.Title = "x";
            chartFunction_MAV.ChartAreas[0].AxisY.Title = "F(x)";

            textBoxRez_MAV.Text = output.ToString();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../../../OutPutFileTask4V9.txt");

            File.WriteAllText(filePath, output.ToString(), Encoding.UTF8);
        }

        private void buttonHelp_MAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск выполнил Менг А.В. группа ПИНб-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
