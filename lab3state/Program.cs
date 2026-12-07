using System;

abstract class OrderState
{
    public abstract string GetStatus();
    public abstract void ProcessOrder(Order order);

    public virtual void Cancel(Order order)
    {
        Console.WriteLine($"Отмена невозможна: заказ в состоянии \"{GetStatus()}\"");
    }
}

class NewState : OrderState
{
    public override string GetStatus() => "Новый";

    public override void ProcessOrder(Order order) => order.SetState(new ProcessingState());
    public override void Cancel(Order order) => order.SetState(new CanceledState());
}

class ProcessingState : OrderState
{
    public override string GetStatus() => "В обработке";

    public override void ProcessOrder(Order order) => order.SetState(new ShippedState());
    public override void Cancel(Order order) => order.SetState(new CanceledState());
}

class ShippedState : OrderState
{
    public override string GetStatus() => "Отправлен";

    public override void ProcessOrder(Order order) => order.SetState(new DeliveredState());
}

class DeliveredState : OrderState
{
    public override string GetStatus() => "Доставлен";

    public override void ProcessOrder(Order order)
    {
        Console.WriteLine("Заказ уже доставлен, дальнейших переходов нет");
    }
}

class CanceledState : OrderState
{
    public override string GetStatus() => "Отменён";

    public override void ProcessOrder(Order order)
    {
        Console.WriteLine("Заказ отменён, обработка невозможна");
    }

    public override void Cancel(Order order)
    {
        Console.WriteLine("Заказ уже отменён");
    }
}

class Order
{
    private OrderState _state = new NewState();

    public int Id { get; }
    public string Status => _state.GetStatus();

    public Order(int id)
    {
        Id = id;
    }

    internal void SetState(OrderState state)
    {
        Console.WriteLine($"Переход: \"{_state.GetStatus()}\" -> \"{state.GetStatus()}\"");
        _state = state;
    }

    public void ProcessOrder() => _state.ProcessOrder(this);
    public void Cancel() => _state.Cancel(this);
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

            for (int n = 0; n < 3; n++)
            {
                id++;
                var order = new Order(id);
                Console.WriteLine($"Заказ #{order.Id}, состояние: {order.Status}");

                for (int step = 0; step < 6; step++)
                {
                    if (rnd.Next(4) < 3)
                    {
                        Console.WriteLine("Действие: обработать");
                        order.ProcessOrder();
                    }
                    else
                    {
                        Console.WriteLine("Действие: отменить");
                        order.Cancel();
                    }
                }

                Console.WriteLine($"Итоговое состояние: {order.Status}");
                Console.WriteLine();
            }

            Console.WriteLine("Enter - ещё раз");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}