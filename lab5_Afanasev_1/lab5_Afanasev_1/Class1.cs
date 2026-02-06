using System;
    class Fraction
    {
        // Поля
        private int first;   // числитель
        private int second;  // знаменатель

        // Конструктор
        public Fraction(int numerator = 0, int denominator = 1)
        {
            first = numerator;
            second = denominator;
            if (second == 0)
            {
                Console.WriteLine("Ошибка: знаменатель не может быть 0. Установлен 1.");
                second = 1;
            }
        }

        // Метод ввода с клавиатуры
        public void Read()
        {
            Console.Write("Введите числитель: ");
            while (!int.TryParse(Console.ReadLine(), out first))
            {
                Console.Write("Ошибка! Введите целое число для числителя: ");
            }

            Console.Write("Введите знаменатель (положительное число): ");
            while (!int.TryParse(Console.ReadLine(), out second) || second <= 0)
            {
                Console.Write("Ошибка! Введите целое положительное число для знаменателя: ");
            }
        }

        // Метод вывода на экран
        public void Display()
        {
            Console.WriteLine($"{first}/{second}");
        }

        // Метод нахождения НОД (алгоритм Евклида)
        private int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Метод приведения дроби к несократимому виду
        public void neskor()
        {
            int gcd = GCD(first, second);
            if (gcd > 1)
            {
                first /= gcd;
                second /= gcd;
                Console.WriteLine($"Дробь сокращена на {gcd}");
            }
            else
            {
                Console.WriteLine("Дробь уже несократима");
            }
        }
    }