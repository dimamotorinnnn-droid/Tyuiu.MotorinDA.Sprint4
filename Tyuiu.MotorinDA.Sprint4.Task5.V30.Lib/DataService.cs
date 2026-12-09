using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.MotorinDA.Sprint4.Task5.V30.Lib
{
    public class DataService : ISprint4Task5V30
    {
        public int Calculate(int[,] matrix)
        {
            int sum = 0;
            foreach (int number in matrix)
            {
                if (number > 0)
                {
                    sum += number;
                }
            }

            return sum;
        }
    }
}
