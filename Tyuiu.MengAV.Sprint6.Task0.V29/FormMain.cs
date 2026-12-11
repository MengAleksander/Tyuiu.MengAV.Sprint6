using Tyuiu.MengAV.Sprint6.Task0.V29.Lib;

namespace Tyuiu.MengAV.Sprint6.Task0.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonRez_MAV_Click(object sender, EventArgs e)
        {
            DataServies ds = new DataServies();
            try
            {
                textBoxRez_MAV.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxZnac_MAV.Text)));
            }
            catch 
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxZnac_MAV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 ||  e.KeyChar >= 58) && (e.KeyChar != '.') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_MAV_Click (object sender, EventArgs e)
        {
            MessageBox.Show("Таск выполнил Менг А.В. группа ПИНб-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
