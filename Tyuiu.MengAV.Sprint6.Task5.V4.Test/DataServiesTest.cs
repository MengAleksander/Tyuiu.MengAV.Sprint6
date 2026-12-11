using Tyuiu.MengAV.Sprint6.Task5.V4.Lib;

namespace Tyuiu.MengAV.Sprint6.Task5.V4.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();
        [TestMethod]
        public void LoadFromDataFile_ReadsIntegerAndDecimalValues()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(path, new[]
                {
                    "-1",
                    "2,5",
                    "3",
                    "-2,6"
                });

                double[] result = ds.LoadFromDataFile(path);

                Assert.AreEqual(4, result.Length);
                Assert.AreEqual(-1.0, result[0], 0.000001);
                Assert.AreEqual(2.5, result[1], 0.000001);
                Assert.AreEqual(3.0, result[2], 0.000001);
                Assert.AreEqual(-2.6, result[3], 0.000001);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
