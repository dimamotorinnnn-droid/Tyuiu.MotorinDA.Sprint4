using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task7.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task7.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_SumsOddDigitsFromVariant4()
        {
            DataService ds = new DataService();

            Assert.AreEqual(36, ds.Calculate(3, 4, "382976421897"));
        }

        [TestMethod]
        public void Calculate_ReturnsZeroWhenAllDigitsAreEven()
        {
            DataService ds = new DataService();

            Assert.AreEqual(0, ds.Calculate(2, 3, "024680"));
        }
    }
}
