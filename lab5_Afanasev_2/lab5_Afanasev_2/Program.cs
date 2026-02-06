using System;
class Program
{
    static void Main(string[] args)
    {
        // Создаем товар
        Goods product = new Goods(
            name: "Смартфон Samsung Galaxy S24",
            date: new DateTime(2024, 10, 15),
            price: 89999.99m,
            quantity: 5,
            invoiceNumber: "INV-2024-0456"
        );

        // Выводим информацию
        product.DisplayInfo();

        // Изменяем цену
        product.ChangePrice(84999.50m);
        Console.WriteLine("После изменения цены:");
        product.DisplayInfo();

        // Увеличиваем количество
        product.IncreaseQuantity(3);
        Console.WriteLine("После увеличения количества:");
        product.DisplayInfo();

        // Уменьшаем количество
        product.DecreaseQuantity(2);
        Console.WriteLine("После уменьшения количества:");
        product.DisplayInfo();

        // Выводим итоговую стоимость как строку
        Console.WriteLine($"Итоговая стоимость в виде строки: {product.DisplayCostAsString()}");
    }
}

