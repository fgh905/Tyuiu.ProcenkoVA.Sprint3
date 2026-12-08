using Tyuiu.ProcenkoVA.Sprint3.Task4.V8.Lib;

namespace Tyuiu.ProcenkoVA.Sprint3.Task4.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double res = ds.Calculate(startValue, stopValue);
            double wait = 1715.804;

            Assert.AreEqual(wait, res);
        }
    }
}