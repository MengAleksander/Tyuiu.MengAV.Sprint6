using System.Text;
using Tyuiu.MengAV.Sprint6.Task2.V11.Lib;

namespace Tyuiu.MengAV.Sprint6.Task2.V11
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


        private void buttonHelp_MAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск выполнил Менг А.В. группа ПИНб-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
