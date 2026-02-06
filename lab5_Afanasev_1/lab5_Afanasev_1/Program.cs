using System;
class Program
{
    static void Main(string[] args)
    {
        // Создаем объект дроби
        Fraction fraction = new Fraction();

        // Ввод данных
        Console.WriteLine("\nВведите данные для дроби:");
        fraction.Read();

        // Вывод исходной дроби
        Console.Write("\nИсходная дробь: ");
        fraction.Display();

        // Приведение к несократимому виду
        Console.WriteLine("\nПриведение к несократимому виду:");
        fraction.neskor();

        // Вывод результата
        Console.Write("Результат: ");
        fraction.Display();

        
    }
}
