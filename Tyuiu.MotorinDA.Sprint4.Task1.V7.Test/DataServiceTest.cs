using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task1.V7.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task1.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_ReturnsSumForVariant7()
        {
            DataService ds = new DataService();
            int[] array = { 2, 5, 3, 8, 2, 6, 2, 5, 5, 7, 4 };

            Assert.AreEqual(24, ds.Calculate(array));
        }

        [TestMethod]
        public void Calculate_ReturnsZeroWhenAllNumbersAreOdd()
        {
            DataService ds = new DataService();
            int[] array = { 1, 3, 5, 7 };

            Assert.AreEqual(0, ds.Calculate(array));
        }
    }
}
