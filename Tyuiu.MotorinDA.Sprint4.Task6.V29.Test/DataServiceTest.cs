using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task6.V29.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task6.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_CountsSeasonsWithMoreThanFourCharacters()
        {
            DataService ds = new DataService();
            string[] array = { "Весна", "Лето", "Осень", "Зима" };

            Assert.AreEqual(2, ds.Calculate(array));
        }

        [TestMethod]
        public void Calculate_SkipsStringsWithFourOrFewerCharacters()
        {
            DataService ds = new DataService();
            string[] array = { "", "май", "июнь" };

            Assert.AreEqual(0, ds.Calculate(array));
        }
    }
}
