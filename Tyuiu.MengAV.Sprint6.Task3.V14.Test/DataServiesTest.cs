using Tyuiu.MengAV.Sprint6.Task3.V14.Lib;

namespace Tyuiu.MengAV.Sprint6.Task3.V14.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();

        [TestMethod]
        public void CalculateMatrix()
        {
            var service = new DataServies();

            int[,] input =
            {
                {  1,   4,  -5 },
                { -7, -20,   6 },
                {  2, -12,   3 }
            };

            int[,] expected =
            {
                { 1, 0, -5 },
                { -7, 0,  0 },
                { 0, 0,  3 }
            };

            int[,] actual = service.Calculate(input);

            Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
            Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

            for (int row = 0; row < expected.GetLength(0); row++)
            {
                for (int column = 0; column < expected.GetLength(1); column++)
                {
                    Assert.AreEqual(expected[row, column], actual[row, column], $"Ошибка в ячейке [{row}, {column}]");
                }
            }
        }
    }
}
