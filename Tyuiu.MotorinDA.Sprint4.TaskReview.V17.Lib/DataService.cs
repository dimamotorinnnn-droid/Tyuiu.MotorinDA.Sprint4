using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.MotorinDA.Sprint4.TaskReview.V17.Lib
{
    public class DataService : ISprint4Task7V17
    {
        public int Calculate(int n, int m, string value)
        {
            int[,] matrix = CreateMatrix(n, m, value);
            int count = 0;
            foreach (int number in matrix)
            {
                if (number % 2 == 0)
                {
                    count++;
                }
            }

            return count;
        }

        public int[,] CreateMatrix(int rows, int columns, string value)
        {
            int[,] matrix = new int[rows, columns];
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    matrix[row, column] = value[row * columns + column] - '0';
                }
            }

            return matrix;
        }
    }
}
