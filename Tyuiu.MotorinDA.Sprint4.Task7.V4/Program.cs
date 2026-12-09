using System;
using Tyuiu.MotorinDA.Sprint4.Task7.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task7.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const int rows = 3;
            const int columns = 4;
            const string value = "382976421897";
            Console.WriteLine("Исходная строка: " + value);

            int[,] matrix = ds.CreateMatrix(rows, columns, value);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    Console.Write($"{matrix[row, column],3}");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Сумма нечётных чисел: " + ds.Calculate(rows, columns, value));
        }
    }
}
