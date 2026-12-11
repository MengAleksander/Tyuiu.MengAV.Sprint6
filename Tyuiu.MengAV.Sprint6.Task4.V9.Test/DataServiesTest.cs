using Tyuiu.MengAV.Sprint6.Task4.V9.Lib;

namespace Tyuiu.MengAV.Sprint6.Task4.V9.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();

        [TestMethod]
        public void ReturnsExpectedValue()
        {
            double[] result = ds.GetMassFunction(-1, 1);

            Assert.AreEqual(3, result.Length);

            Assert.AreEqual(-3.0, result[1], 0.000001);
        }
    }
}
