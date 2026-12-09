using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task3.V7.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task3.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_CountsOddElementsInVariant7()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 9, 6, 9, 3, 7 },
                { 3, 3, 3, 8, 2 },
                { 2, 1, 3, 5, 2 },
                { 6, 2, 3, 2, 5 },
                { 4, 5, 6, 9, 5 }
            };

            Assert.AreEqual(15, ds.Calculate(array));
        }

        [TestMethod]
        public void Calculate_ReturnsZeroWhenAllElementsAreEven()
        {
            DataService ds = new DataService();
            int[,] array = { { 2, 4, 6 }, { 8, 2, 4 } };

            Assert.AreEqual(0, ds.Calculate(array));
        }
    }
}
