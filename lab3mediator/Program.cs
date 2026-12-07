using System;
using System.Collections.Generic;

class Order
{
    public int Id { get; }
    public string Product { get; }
    public int Quantity { get; }

    public Order(int id, string product, int quantity)
    {
        Id = id;
        Product = product;
        Quantity = quantity;
    }

    public override string ToString() => $"заказ #{Id} ({Product} x {Quantity})";
}

abstract class Mediator
{
    public abstract void Notify(Component sender, string eventName, Order order);
}

abstract class Component
{
    protected readonly Mediator Mediator;
    public string Name { get; }

    protected Component(string name, Mediator mediator)
    {
        Name = name;
        Mediator = mediator;
    }

    public abstract void Receive(string message);
}

class Client : Component
{
    public Client(string name, Mediator mediator) : base(name, mediator) { }

    public void PlaceOrder(Order order)
    {
        Console.WriteLine($"[Клиент {Name}] оформляет {order}");
        Mediator.Notify(this, "OrderPlaced", order);
    }

    public override void Receive(string message)
    {
        Console.WriteLine($"[Клиент {Name}] получил сообщение: {message}");
    }
}

class Manager : Component
{
    public Manager(string name, Mediator mediator) : base(name, mediator) { }

    public void Approve(Order order)
    {
        if (order.Quantity > 8)
        {
            Console.WriteLine($"[Менеджер {Name}] отклоняет {order}: слишком большое количество");
            Mediator.Notify(this, "OrderRejected", order);
        }
        else
        {
            Console.WriteLine($"[Менеджер {Name}] одобряет {order}");
            Mediator.Notify(this, "OrderApproved", order);
        }
    }

    public override void Receive(string message)
    {
        Console.WriteLine($"[Менеджер {Name}] получил сообщение: {message}");
    }
}

class Warehouse : Component
{
    private static readonly Random Rnd = new Random();

    public Warehouse(string name, Mediator mediator) : base(name, mediator) { }

    public void CheckStock(Order order)
    {
        bool inStock = Rnd.Next(10) < 7;
        Console.WriteLine($"[Склад] проверяет наличие: {(inStock ? "товар есть" : "товара нет")}");
        Mediator.Notify(this, inStock ? "InStock" : "OutOfStock", order);
    }

    public override void Receive(string message)
    {
        Console.WriteLine($"[Склад] получил сообщение: {message}");
    }
}

class OrderMediator : Mediator
{
    private Client _client;
    private Manager _manager;
    private Warehouse _warehouse;

    private readonly HashSet<Component> _registered = new HashSet<Component>();

    private readonly Dictionary<string, Type> _allowedSenders = new Dictionary<string, Type>
    {
        { "OrderPlaced", typeof(Client) },
        { "OrderApproved", typeof(Manager) },
        { "OrderRejected", typeof(Manager) },
        { "InStock", typeof(Warehouse) },
        { "OutOfStock", typeof(Warehouse) }
    };

    public void Register(Component component)
    {
        if (component is Client c) _client = c;
        else if (component is Manager m) _manager = m;
        else if (component is Warehouse w) _warehouse = w;
        else return;

        _registered.Add(component);
    }

    public override void Notify(Component sender, string eventName, Order order)
    {
        if (sender == null || !_registered.Contains(sender))
        {
            Console.WriteLine($"[Посредник] ОТКЛОНЕНО: неизвестный отправитель \"{sender?.Name}\"");
            return;
        }

        if (!_allowedSenders.TryGetValue(eventName, out Type allowed) || allowed != sender.GetType())
        {
            Console.WriteLine($"[Посредник] ОТКЛОНЕНО: {sender.Name} не может отправлять событие \"{eventName}\"");
            return;
        }

        if (order == null || order.Quantity <= 0 || string.IsNullOrWhiteSpace(order.Product))
        {
            Console.WriteLine("[Посредник] ОТКЛОНЕНО: некорректные данные заказа");
            return;
        }

        switch (eventName)
        {
            case "OrderPlaced": _manager.Approve(order); break;
            case "OrderApproved": _warehouse.CheckStock(order); break;
            case "OrderRejected": _client.Receive($"{order} отклонён менеджером"); break;
            case "InStock": _client.Receive($"{order} собран и готов к отправке"); break;
            case "OutOfStock":
                _manager.Receive($"на складе нет товара для {order}");
                _client.Receive($"{order} временно недоступен");
                break;
        }
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] products = { "Нобук", "Фрешка", "Блюпуп", "Клавиатура", "Хомяк" };
        int orderId = 0;

        while (true)
        {
            Console.Clear();

            var mediator = new OrderMediator();
            var client = new Client("Шабаршов", mediator);
            var manager = new Manager("Лебедев", mediator);
            var warehouse = new Warehouse("Основной", mediator);
            mediator.Register(client);
            mediator.Register(manager);
            mediator.Register(warehouse);

            for (int i = 0; i < 2; i++)
            {
                orderId++;
                client.PlaceOrder(new Order(orderId, products[rnd.Next(products.Length)], rnd.Next(1, 11)));
                Console.WriteLine();
            }

            Console.WriteLine("Проверки безопасности");

            var intruder = new Client("Неизвестный", mediator);
            orderId++;
            intruder.PlaceOrder(new Order(orderId, "Ноутбук", 1));
            Console.WriteLine();

            orderId++;
            client.PlaceOrder(new Order(orderId, "Мышь", 0));

            Console.WriteLine();
            Console.WriteLine("Enter - ещё раз");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}