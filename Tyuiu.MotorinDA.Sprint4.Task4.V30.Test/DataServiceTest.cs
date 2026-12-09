using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint4.Task4.V30.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task4.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Calculate_ReplacesOnlyOddElements()
        {
            DataService ds = new DataService();
            int[,] matrix = {
                { 3, 4, 6, 6, 5 },
                { 6, 7, 6, 3, 5 },
                { 5, 3, 5, 7, 6 },
                { 6, 4, 7, 6, 6 },
                { 7, 4, 3, 4, 5 }
            };
            int[,] expected = {
                { 0, 4, 6, 6, 0 },
                { 6, 0, 6, 0, 0 },
                { 0, 0, 0, 0, 6 },
                { 6, 4, 0, 6, 6 },
                { 0, 4, 0, 4, 0 }
            };

            int[,] actual = ds.Calculate(matrix);

            Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
            Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));
            for (int row = 0; row < expected.GetLength(0); row++)
            {
                for (int column = 0; column < expected.GetLength(1); column++)
                {
                    Assert.AreEqual(expected[row, column], actual[row, column], $"[{row}, {column}]");
                }
            }
        }
    }
}
