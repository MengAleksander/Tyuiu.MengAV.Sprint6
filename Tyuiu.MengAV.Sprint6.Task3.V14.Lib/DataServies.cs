using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task3.V14.Lib
{
    public class DataServies : ISprint6Task3V14
    {
        public int[,] Calculate(int[,] matrix)
        {
            if (matrix == null)
                throw new System.ArgumentNullException(nameof(matrix));

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    if (result[row, column] % 2 == 0)
                        result[row, column] = 0;
                }
            }

            return result;
        }
    }
}
