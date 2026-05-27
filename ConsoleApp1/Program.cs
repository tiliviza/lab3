using System;

namespace calc
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Доступные действия: +, -, *, /, 0 (выход)");
                Console.Write("Выберите знак операции: ");
                string action = Console.ReadLine();

                if (action == "0") break;

                if (action != "+" && action != "-" && action != "*" && action != "/")
                {
                    Console.WriteLine("Ошибка: неизвестный знак! Нажмите Enter...");
                    Console.ReadLine();
                    continue;
                }

                Console.Write("Введите первое число: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("Введите второе число: ");
                double num2 = double.Parse(Console.ReadLine());

                Console.Write("Результат: ");
                if (action == "+") Console.WriteLine(num1 + num2); //сложение
                if (action == "-") Console.WriteLine(num1 - num2); //вычитание
                if (action == "*") Console.WriteLine(num1 * num2); //умножение
                if (action == "/") //деление
                {
                    if (num2 == 0) Console.WriteLine("Ошибка! Деление на ноль.");
                    else Console.WriteLine(num1 / num2);
                }

                Console.WriteLine("Нажмите Enter для продолжения...");
                Console.ReadLine();
            }
        }
    }
}
