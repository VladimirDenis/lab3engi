using System;
using System.Collections.Generic;

abstract class OrderProcessing
{
    private static readonly string[] ProductNames = { "Нобук", "Фрешка", "Шиндовс", "Клавиатура", "Хомяк" };
    private static readonly Random Rnd = new Random();

    protected List<string> Items = new List<string>();
    protected decimal Total;

    public void ProcessOrder()
    {
        SelectProducts();
        Checkout();
        Pay();
        Deliver();
        AfterDelivery();
        Console.WriteLine("Заказ завершён");
    }

    protected virtual void SelectProducts()
    {
        Items.Clear();
        Total = 0;
        int count = Rnd.Next(1, 4);
        for (int i = 0; i < count; i++)
        {
            string name = ProductNames[Rnd.Next(ProductNames.Length)];
            decimal price = Rnd.Next(5, 51) * 100;
            Items.Add(name);
            Total += price;
        }
        Console.WriteLine($"1. Выбраны товары: {string.Join(", ", Items)}. Сумма: {Total}");
    }

    protected virtual void Checkout()
    {
        Console.WriteLine("2. Заказ оформлен, данные клиента проверены");
    }

    protected virtual void Pay()
    {
        Console.WriteLine($"3. Оплата полной суммы: {Total}");
    }

    protected abstract void Deliver();

    protected virtual void AfterDelivery() { }
}

class StandardOrderProcessing : OrderProcessing
{
    protected override void Deliver()
    {
        Console.WriteLine("4. Стандартная доставка (5-7 дней), стоимость 200");
    }
}

class ExpressOrderProcessing : OrderProcessing
{
    protected override void Deliver()
    {
        Console.WriteLine("4. Экспресс-доставка (1-2 дня), стоимость 600");
    }
}

class PrepaidOrderProcessing : StandardOrderProcessing
{
    protected override void Pay()
    {
        Console.WriteLine($"3. Предоплата 50% до отправки: {Total / 2}");
    }

    protected override void AfterDelivery()
    {
        Console.WriteLine($"5. Доплата остатка при получении: {Total / 2}");
    }
}

class Order
{
    public int Id { get; }
    public string Type { get; }
    private readonly OrderProcessing _processing;

    public Order(int id, string type, OrderProcessing processing)
    {
        Id = id;
        Type = type;
        _processing = processing;
    }

    public void Process()
    {
        Console.WriteLine($"Заказ #{Id} ({Type}):");
        _processing.ProcessOrder();
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        int id = 0;

        while (true)
        {
            Console.Clear();

            for (int i = 0; i < 3; i++)
            {
                id++;
                Order order;
                switch (rnd.Next(3))
                {
                    case 0: order = new Order(id, "обычный", new StandardOrderProcessing()); break;
                    case 1: order = new Order(id, "экспресс", new ExpressOrderProcessing()); break;
                    default: order = new Order(id, "с предоплатой", new PrepaidOrderProcessing()); break;
                }
                order.Process();
            }

            Console.WriteLine("Enter - новые заказы");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}