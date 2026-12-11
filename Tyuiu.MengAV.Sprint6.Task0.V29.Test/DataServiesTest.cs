using Tyuiu.MengAV.Sprint6.Task0.V29.Lib;

namespace Tyuiu.MengAV.Sprint6.Task0.V29.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();
        
        [TestMethod]
        public void TestX3()
        {
            double res = ds.Calculate(3);

            Assert.AreEqual(0.722, res);
        }
    }
}
