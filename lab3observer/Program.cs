using System;
using System.Collections.Generic;

interface IOrderObserver
{
    string Name { get; }
    void Update(int orderId, string status);
}

class Order
{
    private readonly List<IOrderObserver> _observers = new List<IOrderObserver>();

    public int Id { get; }
    public string Status { get; private set; } = "Создан";

    public Order(int id)
    {
        Id = id;
    }

    public void AddObserver(IOrderObserver observer)
    {
        if (observer != null && !_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void RemoveObserver(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers.ToArray())
        {
            try
            {
                observer.Update(Id, Status);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!Сбой у наблюдателя {observer.Name}: {ex.Message}. Остальные уведомлены");
            }
        }
    }

    public void SetStatus(string status)
    {
        Status = status;
        Console.WriteLine($"Заказ #{Id}: новый статус \"{status}\"");
        NotifyObservers();
    }
}

class ClientNotification : IOrderObserver
{
    private readonly string _client;
    public string Name => $"Клиент {_client}";

    public ClientNotification(string client)
    {
        _client = client;
    }

    public void Update(int orderId, string status)
    {
        Console.WriteLine($"[SMS клиенту {_client}] Ваш заказ #{orderId}: {status}");
    }
}

class ManagerNotification : IOrderObserver
{
    private static readonly Random Rnd = new Random();
    public string Name => "Менеджер";

    public void Update(int orderId, string status)
    {
        if (Rnd.Next(5) == 0)
            throw new InvalidOperationException("почтовый сервер недоступен");

        Console.WriteLine($"[Email менеджеру] Заказ #{orderId} теперь в статусе \"{status}\"");
    }
}

class AnalyticsSystem : IOrderObserver
{
    public string Name => "Аналитика";
    public int EventsCount { get; private set; }

    public void Update(int orderId, string status)
    {
        EventsCount++;
        Console.WriteLine($"[Аналитика] Записано событие #{EventsCount}: заказ {orderId} -> {status}");
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] names = { "Лебедев", "Шабаршов", "Пуповинкин", "Кузнецов","Анальгиньев" };
        string[] statuses = { "Оформлен", "В обработке", "Отправлен", "Доставлен" };
        int orderId = 100;

        while (true)
        {
            Console.Clear();
            orderId++;

            var order = new Order(orderId);
            var client = new ClientNotification(names[rnd.Next(names.Length)]);
            var manager = new ManagerNotification();
            var analytics = new AnalyticsSystem();

            order.AddObserver(client);
            order.AddObserver(manager);
            order.AddObserver(analytics);

            int unsubscribeStep = rnd.Next(1, 5);

            for (int i = 0; i < statuses.Length; i++)
            {
                if (i == unsubscribeStep)
                {
                    order.RemoveObserver(client);
                    Console.WriteLine("(клиент отписался от уведомлений)");
                }
                order.SetStatus(statuses[i]);
                Console.WriteLine();
            }

            Console.WriteLine($"Всего событий в аналитике: {analytics.EventsCount}");
            Console.WriteLine();
            Console.WriteLine("Enter - новый заказ");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}