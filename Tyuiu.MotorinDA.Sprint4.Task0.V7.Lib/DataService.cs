using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.MotorinDA.Sprint4.Task0.V7.Lib
{
    public class DataService : ISprint4Task0V7
    {
        public int GetMultOddArrEl(int[] array)
        {
            int product = 1;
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
