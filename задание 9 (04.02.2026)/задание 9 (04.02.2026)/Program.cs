using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ВЫВОД ЧИСЕЛ ОТ МЕНЬШЕГО К БОЛЬШЕМУ");

        bool repeat = true;

        while (repeat)
        {
            try
            {
                Console.Write("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());

                int start = Math.Min(a, b);
                int end = Math.Max(a, b);

                Console.WriteLine("Числа от " + start + " до " + end + ":");

                // 1. Цикл for
                Console.WriteLine("1. Через цикл FOR:");
                for (int i = start; i <= end; i++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();

                // 2. Цикл while
                Console.WriteLine("2. Через цикл WHILE:");
                int j = start;
                while (j <= end)
                {
                    Console.Write(j + " ");
                    j++;
                }
                Console.WriteLine();

                // 3. Цикл do-while
                Console.WriteLine("3. Через цикл DO-WHILE:");
                int k = start;
                if (start <= end)
                {
                    do
                    {
                        Console.Write(k + " ");
                        k++;
                    } while (k <= end);
                }
                Console.WriteLine();

                // Дополнительная информация
                Console.WriteLine("Всего чисел: " + (end - start + 1));
                Console.WriteLine("Сумма всех чисел: " + ((start + end) * (end - start + 1) / 2));

                Console.Write("Еще раз? (да/нет): ");
                string answer = Console.ReadLine().ToLower();

                if (answer != "да" && answer != "д" && answer != "yes" && answer != "y")
                {
                    repeat = false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите целое число");
            }
            catch (Exception)
            {
                Console.WriteLine("Произошла ошибка");
            }
        }

        Console.WriteLine("Конец программы");
        Console.ReadKey();
    }
}