using System;
using Tyuiu.MotorinDA.Sprint4.Task4.V30.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task4.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Двумерные массивы (ввод с клавиатуры)                             *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #30                                                             *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int[,] matrix = new int[5, 5];
            Console.WriteLine("Введите 25 целых чисел от 3 до 7, по одному в строке.");
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int column = 0; column < matrix.GetLength(1);)
                {
                    Console.Write($"Строка {row + 1}, столбец {column + 1}: ");
                    string? input = Console.ReadLine();
                    if (input == null)
                    {
                        Console.WriteLine("Введены не все элементы матрицы.");
                        return;
                    }

                    if (!int.TryParse(input, out int number) || number < 3 || number > 7)
                    {
                        Console.WriteLine("Введите целое число от 3 до 7.");
                        continue;
                    }

                    matrix[row, column] = number;
                    column++;
                }
            }

            int[,] result = ds.Calculate(matrix);
            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            for (int row = 0; row < result.GetLength(0); row++)
            {
                for (int column = 0; column < result.GetLength(1); column++)
                {
                    Console.Write($"{result[row, column],3}");
                }

                Console.WriteLine();
            }
        }
    }
}
