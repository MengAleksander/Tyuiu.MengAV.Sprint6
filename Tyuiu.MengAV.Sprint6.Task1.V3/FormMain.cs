using Tyuiu.MengAV.Sprint6.Task1.V3.Lib;
using System.Text;

namespace Tyuiu.MengAV.Sprint6.Task1.V3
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

            var result = new StringBuilder();
            result.AppendLine("    x |     F(x)");
            result.AppendLine("------+---------");

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                result.AppendLine($"{x,5} | {values[i],8:F2}");
            }

            textBoxRez_MAV.Text = result.ToString();
        }
    }
}
