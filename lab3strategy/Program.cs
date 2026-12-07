using System;
using System.Collections.Generic;

abstract class PaymentStrategy
{
    public abstract string Name { get; }
    public abstract bool ProcessPayment(double amount);
}

class CardPayment : PaymentStrategy
{
    private static readonly Random Rnd = new Random();

    public override string Name => "Безналичный расчёт (карта)";

    public override bool ProcessPayment(double amount)
    {
        Console.WriteLine($"Списание {amount} с банковской карты...");
        if (Rnd.Next(100) < 25)
        {
            Console.WriteLine("Ошибка: недостаточно средств на карте");
            return false;
        }
        Console.WriteLine("Оплата картой прошла успешно");
        return true;
    }
}
class CashPayment : PaymentStrategy
{
    private static readonly Random Rnd = new Random();

    public override string Name => "Наличный расчёт";

    public override bool ProcessPayment(double amount)
    {
        double given = amount + Rnd.Next(0, 501);
        Console.WriteLine($"Принято наличными: {given}, сумма заказа: {amount}, сдача: {given - amount}");
        return true;
    }
}
class CashOnDeliveryPayment : PaymentStrategy
{
    public override string Name => "Перевод при получении";

    public override bool ProcessPayment(double amount)
    {
        double fee = Math.Round(amount * 0.02, 2);
        Console.WriteLine($"Оплата при получении. Комиссия 2%: {fee}. К оплате: {amount + fee}");
        return true;
    }
}
class Order
{
    public int Id { get; }
    public double Amount { get; }
    private PaymentStrategy _strategy;

    public Order(int id, double amount)
    {
        Id = id;
        Amount = amount;
    }

    public void SetPaymentStrategy(PaymentStrategy strategy)
    {
        _strategy = strategy;
    }

    public bool Pay()
    {
        if (_strategy == null)
        {
            Console.WriteLine("   Способ оплаты не выбран");
            return false;
        }
        Console.WriteLine($"Заказ #{Id} на сумму {Amount}. Способ оплаты: {_strategy.Name}");
        return _strategy.ProcessPayment(Amount);
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();

        var available = new List<PaymentStrategy>
        {
            new CardPayment(),
            new CashPayment(),
            new CashOnDeliveryPayment()
        };

        int orderId = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Оплата заказов:");
            Console.WriteLine();

            for (int i = 0; i < 3; i++)
            {
                orderId++;
                var order = new Order(orderId, rnd.Next(500, 10001));

                var tried = new List<PaymentStrategy>();
                bool paid = false;

                while (!paid && tried.Count < available.Count)
                {
                    var candidates = available.FindAll(s => !tried.Contains(s));
                    var strategy = candidates[rnd.Next(candidates.Count)];
                    tried.Add(strategy);

                    order.SetPaymentStrategy(strategy);
                    paid = order.Pay();

                    if (!paid && tried.Count < available.Count)
                        Console.WriteLine("Клиент выбирает другой способ оплаты");
                }

                Console.WriteLine(paid ? "=> Заказ оплачен" : "=> Оплатить не удалось");
                Console.WriteLine();
            }

            Console.WriteLine("Enter - ещё раз");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}