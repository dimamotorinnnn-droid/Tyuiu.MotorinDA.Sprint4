using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.MotorinDA.Sprint4.Task2.V26.Lib
{
    public class DataService : ISprint4Task2V26
    {
        public int Calculate(int[] array)
        {
            return unchecked((int)GetOddProduct(array));
        }

        public long GetOddProduct(int[] array)
        {
            long product = 1;
            foreach (int number in array)
            {
                if (number % 2 != 0)
                {
                    product *= number;
                }
            }

            return product;
        }
    }
}
