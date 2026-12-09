using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task2.V26.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task2.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_MultipliesOnlyOddElements()
        {
            DataService ds = new DataService();
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 2, 4, 6, 8, 3, 7 };

            Assert.AreEqual(2205, ds.Calculate(array));
        }

        [TestMethod]
        public void GetOddProduct_HandlesProductBeyondIntRange()
        {
            DataService ds = new DataService();
            int[] array = { 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7 };

            Assert.AreEqual(678223072849L, ds.GetOddProduct(array));
        }
    }
}
