using Tyuiu.MengAV.Sprint6.Task6.V9.Lib;

namespace Tyuiu.MengAV.Sprint6.Task6.V9.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {
        DataServies ds = new DataServies();

        [TestMethod]
        public void CollectTextFromFile_ReturnsLastWordOfEachLine()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(path, new[]
                {
                    "sotJJI dKOPBC WshlXoIXuhTf DvbkNN",
                    "NUbr IqjpIlKAaSCBuaQUU swbR MPO",
                    " JPPzrPC GPeEqZo GEzUiEPbamDblZ"
                });

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("DvbkNN MPO GEzUiEPbamDblZ",result);
            } 
            finally
            {
                File.Delete(path);
            }
        }
    }
}
