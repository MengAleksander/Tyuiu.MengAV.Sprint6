using Tyuiu.MengAV.Sprint6.Task6.V9.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.MengAV.Sprint6.Task6.V9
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
            openFileDialog_MAV.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog_MAV.Title = "Выберите файл InPutFileTask6V9.txt";

            if (openFileDialog_MAV.ShowDialog() != DialogResult.OK)
                return;

            try 
            {
                string path = openFileDialog_MAV.FileName;

                textBoxX_MAV.Text = File.ReadAllText(path);

                textBoxY_MAV.Text = ds.CollectTextFromFile(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
