using System;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задание 1: Возведение в степень ===");
            Console.Write("Введите число a (натуральное): ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите степень n (натуральное): ");
            int n = Convert.ToInt32(Console.ReadLine());

            long result = a;
            for (int i = 1; i < n; i++)
            {
                result = result * a;
            }
            Console.WriteLine(a + " в степени " + n + " = " + result);

            Console.WriteLine("\n=== Задание 2: Преобразование числа ===");
            
            int x;
            while (true)
            {
                Console.Write("Введите число x (должно быть >= 100): ");
                x = Convert.ToInt32(Console.ReadLine());

                if (x >= 100)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка! Число должно быть больше или равно 100. Попробуйте снова.");
                }
            }

            string xStr = x.ToString();
            char vtorayaCifra = xStr[1];
            string bezVtoroyCifri = xStr.Remove(1, 1);
            string resultStr = bezVtoroyCifri + vtorayaCifra;
            int n_result = Convert.ToInt32(resultStr);

            Console.WriteLine("Исходное число x = " + x);
            Console.WriteLine("Полученное число n = " + n_result);

            Console.WriteLine("\n=== Проверка на примере из задания ===");
            Console.WriteLine("Проверяем: x = 121111");

            string proverkaStr = "121111";
            char vtoraya = proverkaStr[1];
            string bezVtoroy = proverkaStr.Remove(1, 1);
            string itogStr = bezVtoroy + vtoraya;
            int itog = Convert.ToInt32(itogStr);

            Console.WriteLine("Должно получиться: 111112");
            Console.WriteLine("Получилось: " + itog);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}