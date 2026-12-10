using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.TaskReview.V17.Lib;

namespace Tyuiu.MotorinDA.Sprint4.TaskReview.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_CountsEvenDigitsForVariant17()
        {
            DataService ds = new DataService();

            Assert.AreEqual(3, ds.Calculate(3, 3, "753159864"));
        }

        [TestMethod]
        public void Calculate_CountsZeroAsEven()
        {
            DataService ds = new DataService();

            Assert.AreEqual(4, ds.Calculate(2, 3, "102030"));
        }
    }
}
