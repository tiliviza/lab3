using System;

namespace SimpleCalc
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
                
                // === КОММЕНТАРИИ ВТОРОГО ПОЛЬЗОВАТЕЛЯ (ПАРТНЕРА) ===
                if (action == "+") Console.WriteLine($"{num1} + {num2} = {num1 + num2}"); // Проверено: багов нет
                if (action == "-") Console.WriteLine($"{num1} - {num2} = {num1 - num2}"); // Корректное вычитание
                if (action == "*") Console.WriteLine($"{num1} * {num2} = {num1 * num2}"); // Умножение работает штатно
                if (action == "/")
                {
                    // Вторым пользователем добавлена валидация деления на 0
                    if (num2 == 0) Console.WriteLine("Ошибка! Деление на ноль.");
                    else Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
                }

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
            }
        }
    }
}
