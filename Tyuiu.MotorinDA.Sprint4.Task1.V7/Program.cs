using System;
using Tyuiu.MotorinDA.Sprint4.Task1.V7.Lib;

namespace Tyuiu.MotorinDA.Sprint4.Task1.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #4 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы (ввод с клавиатуры)                            *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int[] array = new int[11];
            Console.WriteLine("Введите 11 целых чисел от 1 до 8, по одному в строке.");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"Элемент {i + 1}: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("Введены не все элементы массива.");
                    return;
                }

                if (!int.TryParse(input, out int number) || number < 1 || number > 8)
                {
                    Console.WriteLine("Введите целое число от 1 до 8.");
                    i--;
                    continue;
                }

                array[i] = number;
            }

            Console.WriteLine();
            Console.WriteLine("Исходный массив: " + string.Join(", ", array));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Сумма чётных элементов массива: " + ds.Calculate(array));
        }
    }
}
