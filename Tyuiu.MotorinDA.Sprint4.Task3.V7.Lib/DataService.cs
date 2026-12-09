using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.MotorinDA.Sprint4.Task3.V7.Lib
{
    public class DataService : ISprint4Task3V7
    {
        public int Calculate(int[,] array)
        {
            int count = 0;
            foreach (int number in array)
            {
                if (number % 2 != 0)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
