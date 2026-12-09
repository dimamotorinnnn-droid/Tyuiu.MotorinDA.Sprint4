using Tyuiu.MotorinDA.Sprint4.Task0.V7.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task0.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMultOddArrEl_ReturnsProductForVariant7()
        {
            DataService ds = new DataService();
            int[] array = { 9, 8, 7, 9, 5, 4, 3, 2, 3, 7 };

            Assert.AreEqual(178605, ds.GetMultOddArrEl(array));
        }

        [TestMethod]
        public void GetMultOddArrEl_SkipsEvenNumbersAndKeepsNegativeOddNumbers()
        {
            DataService ds = new DataService();
            int[] array = { 0, -3, 4, 5 };

            Assert.AreEqual(-15, ds.GetMultOddArrEl(array));
        }
    }
}
