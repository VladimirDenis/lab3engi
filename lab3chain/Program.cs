using System;

class ReturnRequest
{
    public int Id { get; }
    public string Product { get; }
    public decimal Amount { get; }
    public string Reason { get; }

    public ReturnRequest(int id, string product, decimal amount, string reason)
    {
        Id = id;
        Product = product;
        Amount = amount;
        Reason = reason;
    }
}

abstract class Handler
{
    private Handler _next;

    protected abstract string Role { get; }
    protected abstract bool CanHandle(ReturnRequest request);
    protected abstract void Process(ReturnRequest request);

    public Handler SetNext(Handler next)
    {
        _next = next;
        return next;
    }

    public bool HandleRequest(ReturnRequest request)
    {
        if (CanHandle(request))
        {
            Process(request);
            return true;
        }

        if (_next != null)
        {
            Console.WriteLine($"{Role}: не в моей компетенции, передаю дальше");
            return _next.HandleRequest(request);
        }

        Console.WriteLine($"{Role}: не в моей компетенции, дальше передавать некому");
        return false;
    }
}

class ManagerHandler : Handler
{
    protected override string Role => "Менеджер";
    protected override bool CanHandle(ReturnRequest r) => r.Amount <= 1000;

    protected override void Process(ReturnRequest r)
    {
        Console.WriteLine($"Менеджер одобрил возврат {r.Amount} за \"{r.Product}\"");
    }
}

class SupervisorHandler : Handler
{
    protected override string Role => "Руководитель";
    protected override bool CanHandle(ReturnRequest r) => r.Amount <= 5000;

    protected override void Process(ReturnRequest r)
    {
        Console.WriteLine($"Руководитель одобрил возврат {r.Amount} за \"{r.Product}\"");
    }
}

class SupportHandler : Handler
{
    protected override string Role => "Служба поддержки";
    protected override bool CanHandle(ReturnRequest r) => r.Amount <= 20000;

    protected override void Process(ReturnRequest r)
    {
        Console.WriteLine($"Служба поддержки согласовала возврат {r.Amount} за \"{r.Product}\" (после проверки)");
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] products = { "Нобук", "Фрешка", "Блюпуп", "Клавиатура", "Хомяк" };
        string[] reasons = { "брак", "не подошёл размер", "не понравился", "доставили не тот товар" };
        decimal[] limits = { 800, 4000, 15000, 40000 };
        int id = 0;

        var manager = new ManagerHandler();
        manager.SetNext(new SupervisorHandler()).SetNext(new SupportHandler());

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Запросы на возврат:");
            Console.WriteLine();

            for (int i = 0; i < 5; i++)
            {
                id++;
                decimal max = limits[rnd.Next(limits.Length)];
                var request = new ReturnRequest(
                    id,
                    products[rnd.Next(products.Length)],
                    rnd.Next(100, (int)max + 1),
                    reasons[rnd.Next(reasons.Length)]);

                Console.WriteLine($"Запрос #{request.Id}: {request.Product}, сумма {request.Amount}, причина: {request.Reason}");

                if (!manager.HandleRequest(request))
                    Console.WriteLine("=> Запрос не обработан цепочкой: требуется решение директора, клиент уведомлен");

                Console.WriteLine();
            }

            Console.WriteLine("Enter - новые запросы");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}