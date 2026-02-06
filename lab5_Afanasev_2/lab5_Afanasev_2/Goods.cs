using System;
class Goods
{
    // Поля
    private string name;              // наименование товара
    private DateTime date;            // дата оформления
    private decimal price;            // цена товара
    private int quantity;             // количество единиц товара
    private string invoiceNumber;     // номер накладной

    // Конструктор
    public Goods(string name, DateTime date, decimal price, int quantity, string invoiceNumber)
    {
        this.name = name;
        this.date = date;
        this.price = price;
        this.quantity = quantity;
        this.invoiceNumber = invoiceNumber;
    }

    // Метод изменения цены товара
    public void ChangePrice(decimal newPrice)
    {
        if (newPrice >= 0)
            price = newPrice;
        else
            Console.WriteLine("Ошибка: цена не может быть отрицательной.");
    }

    // Метод увеличения количества товара
    public void IncreaseQuantity(int amount)
    {
        if (amount > 0)
            quantity += amount;
        else
            Console.WriteLine("Ошибка: количество для увеличения должно быть положительным.");
    }

    // Метод уменьшения количества товара
    public void DecreaseQuantity(int amount)
    {
        if (amount > 0 && amount <= quantity)
            quantity -= amount;
        else
            Console.WriteLine("Ошибка: невозможно уменьшить на указанное количество.");
    }

    // Метод вычисления стоимости товара
    public decimal CalculateCost()
    {
        return price * quantity;
    }

    // Метод отображения стоимости товара в виде строки
    public string DisplayCostAsString()
    {
        decimal totalCost = CalculateCost();
        // Форматирование в рублях с копейками
        return $"{totalCost:N2} руб.";
    }

    // Метод для вывода всей информации о товаре
    public void DisplayInfo()
    {
        Console.WriteLine("Информация о товаре");
        Console.WriteLine($"Наименование: {name}");
        Console.WriteLine($"Дата оформления: {date:dd.MM.yyyy}");
        Console.WriteLine($"Цена: {price:N2} руб.");
        Console.WriteLine($"Количество: {quantity}");
        Console.WriteLine($"Номер накладной: {invoiceNumber}");
        Console.WriteLine();
    }
}
