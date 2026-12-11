using Tyuiu.MengAV.Sprint6.Task3.V14.Lib;

namespace Tyuiu.MengAV.Sprint6.Task3.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private readonly int[,] matrix =
        {
            {  1,   4,  -5, -12,  -8 },
            { -7, -20,  11, -13,   6 },
            {  2, -12,   1, -12,   3 },
            { -1,  -7, -20,  -6,  17 },
            { -3,   3,   2,  13, -17 }
        };

        DataServies ds = new DataServies();

        private void FormMain_Load(object sender, EventArgs e)
        {
            ShowMatrix(matrix);
        }

        private void ShowMatrix(int[,] values)
        {
            dataGridViewMatrics_MAV.Rows.Clear();
            dataGridViewMatrics_MAV.Columns.Clear();

            dataGridViewMatrics_MAV.AllowUserToAddRows = false;
            dataGridViewMatrics_MAV.RowHeadersVisible = false;
            dataGridViewMatrics_MAV.ColumnHeadersVisible = false;

            int rows = values.GetLength(0);
            int columns = values.GetLength(1);

            dataGridViewMatrics_MAV.ColumnCount = columns;

            for (int row = 0; row < rows; row++)
            {
                object[] rowValues = new object[columns];

                for (int column = 0; column < columns; column++)
                    rowValues[column] = values[row, column];

                dataGridViewMatrics_MAV.Rows.Add(rowValues);
            }
        }

        private void buttonRez_MAV_Click(object sender, EventArgs e)
        {
            DataServies ds = new DataServies();
            int[,] result = ds.Calculate(matrix);
            ShowMatrix(result);
        }

        private void buttonHelp_MAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск выполнил Менг А.В. группа ПИНб-26-1", "Сообщение авторства", MessageBoxButtons.OK);
        }
    }
}
