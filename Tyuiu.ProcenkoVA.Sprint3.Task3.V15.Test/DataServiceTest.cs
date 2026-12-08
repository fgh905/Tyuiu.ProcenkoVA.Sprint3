using Tyuiu.ProcenkoVA.Sprint3.Task3.V15.Lib;

namespace Tyuiu.ProcenkoVA.Sprint3.Task3.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMinCharCount()
        {
            DataService ds = new DataService();

            string value = "lrmmse mg sermmmrt";
            char item = 'm';

            int res = ds.GetMinCharCount(value, item);
            int wait = 1;

            Assert.AreEqual(wait, res);
        }
    }
}