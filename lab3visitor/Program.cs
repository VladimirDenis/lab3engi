using System;
using System.Collections.Generic;
abstract class Item
{
    public abstract void Accept(Visitor visitor);
}

class Product : Item
{
    public string Name { get; }
    public decimal Price { get; }
    public double Weight { get; }
    public decimal TaxRate { get; }

    public Product(string name, decimal price, double weight, decimal taxRate)
    {
        Name = name;
        Price = price;
        Weight = weight;
        TaxRate = taxRate;
    }

    public override void Accept(Visitor visitor) => visitor.VisitProduct(this);
}

class Box : Item
{
    public string Name { get; }
    public List<Item> Items { get; } = new List<Item>();

    public Box(string name)
    {
        Name = name;
    }

    public void Add(Item item) => Items.Add(item);

    public override void Accept(Visitor visitor) => visitor.VisitBox(this);
}
abstract class Visitor
{
    public abstract void VisitProduct(Product product);
    public abstract void VisitBox(Box box);
}

class DeliveryCostCalculator : Visitor
{
    public decimal Total { get; private set; }

    public override void VisitProduct(Product product)
    {
        Total += (decimal)product.Weight * 20;
    }

    public override void VisitBox(Box box)
    {
        Total += 30;
        foreach (var item in box.Items)
            item.Accept(this);
    }
}

class TaxCalculator : Visitor
{
    public decimal Total { get; private set; }

    public override void VisitProduct(Product product)
    {
        Total += product.Price * product.TaxRate;
    }

    public override void VisitBox(Box box)
    {
        foreach (var item in box.Items)
            item.Accept(this);
    }
}

class DiscountCalculator : Visitor
{
    public decimal Total { get; private set; }

    public override void VisitProduct(Product product)
    {
        if (product.Price > 1000)
            Total += product.Price * 0.1m;
    }

    public override void VisitBox(Box box)
    {
        foreach (var item in box.Items)
            item.Accept(this);
    }
}

class PrintVisitor : Visitor
{
    private int _level = 1;

    public override void VisitProduct(Product product)
    {
        Console.WriteLine($"{new string(' ', _level * 3)}- {product.Name}: {product.Price} ({product.Weight} кг, налог {product.TaxRate:P0})");
    }

    public override void VisitBox(Box box)
    {
        Console.WriteLine($"{new string(' ', _level * 3)}[{box.Name}]");
        _level++;
        foreach (var item in box.Items)
            item.Accept(this);
        _level--;
    }
}

class Program
{
    static readonly Random Rnd = new Random();
    static readonly string[] Names = { "Нобук", "Фрешка", "Блюпуп", "Свагастанский чехол", "Наушники", "Хомяк" };
    static int _boxCounter;

    static Product RandomProduct()
    {
        decimal taxRate = Rnd.Next(2) == 0 ? 0.1m : 0.2m;
        double weight = Math.Round(Rnd.NextDouble() * 4.5 + 0.5, 1);
        return new Product(Names[Rnd.Next(Names.Length)], Rnd.Next(2, 41) * 100, weight, taxRate);
    }

    static Box RandomBox(int depth)
    {
        _boxCounter++;
        var box = new Box($"Коробка #{_boxCounter}");
        int count = Rnd.Next(1, 4);
        for (int i = 0; i < count; i++)
            box.Add(RandomProduct());
        if (depth < 3 && Rnd.Next(2) == 0)
            box.Add(RandomBox(depth + 1));
        return box;
    }

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            _boxCounter = 0;

            var order = new List<Item>();
            int count = Rnd.Next(2, 5);
            for (int i = 0; i < count; i++)
                order.Add(Rnd.Next(2) == 0 ? (Item)RandomProduct() : RandomBox(1));

            Console.WriteLine("Состав заказа:");
            var printer = new PrintVisitor();
            foreach (var item in order) item.Accept(printer);

            var delivery = new DeliveryCostCalculator();
            var tax = new TaxCalculator();
            var discount = new DiscountCalculator();
            foreach (var item in order)
            {
                item.Accept(delivery);
                item.Accept(tax);
                item.Accept(discount);
            }

            Console.WriteLine();
            Console.WriteLine($"Стоимость доставки:{Math.Round(delivery.Total, 2)}");
            Console.WriteLine($"Налоги:{Math.Round(tax.Total, 2)}");
            Console.WriteLine($"Скидка:{Math.Round(discount.Total, 2)}");

            Console.WriteLine();
            Console.WriteLine("Enter - новый заказ");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}