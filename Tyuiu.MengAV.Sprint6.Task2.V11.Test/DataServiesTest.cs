using Tyuiu.MengAV.Sprint6.Task2.V11.Lib;

namespace Tyuiu.MengAV.Sprint6.Task2.V11.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();

        [TestMethod]
        public void GetMassFunction_ReturnsZeroWhenDenominatorIsZero()
        {
            double[] result = ds.GetMassFunction(-1, -1);

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(0.0, result[0], 0.000001);
        }
    }
}
