using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task5.V30.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task5.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_SumsOnlyPositiveElements()
        {
            DataService ds = new DataService();
            int[,] matrix = { { -2, 0, 4 }, { 1, -1, 3 } };

            Assert.AreEqual(8, ds.Calculate(matrix));
        }

        [TestMethod]
        public void Calculate_ReturnsZeroWhenNoElementsArePositive()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 0, -2 }, { -1, 0 } };

            Assert.AreEqual(0, ds.Calculate(matrix));
        }
    }
}
