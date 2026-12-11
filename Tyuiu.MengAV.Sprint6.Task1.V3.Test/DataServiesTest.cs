using Tyuiu.MengAV.Sprint6.Task1.V3.Lib;

namespace Tyuiu.MengAV.Sprint6.Task1.V3.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();
        [TestMethod]
        public void GetMassFunction_ReturnsOneValueForSinglePoint()
        {
            double[] result = ds.GetMassFunction(0, 0);

            Assert.AreEqual(1, result.Length);
            Assert.AreEqual(3.0, result[0], 0.000001);
        }
    }
}
