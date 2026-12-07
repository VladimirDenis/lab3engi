using System;
using System.Collections.Generic;

class CartItem
{
    public string Name { get; }
    public decimal Price { get; }

    public CartItem(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}
class Memento
{
    private readonly List<CartItem> _items;
    public DateTime CreatedAt { get; }

    public Memento(List<CartItem> items)
    {
        _items = new List<CartItem>(items);
        CreatedAt = DateTime.Now;
    }

    public List<CartItem> GetItems() => new List<CartItem>(_items);
}

class ShoppingCart
{
    private List<CartItem> _items = new List<CartItem>();

    public void AddItem(string name, decimal price)
    {
        _items.Add(new CartItem(name, price));
        Console.WriteLine($"Добавлен товар: {name} ({price})");
    }

    public bool RemoveItem(string name)
    {
        int index = _items.FindIndex(i => i.Name == name);
        if (index < 0) return false;
        _items.RemoveAt(index);
        Console.WriteLine($"Удалён товар: {name}");
        return true;
    }

    public string FirstItemName() => _items.Count > 0 ? _items[0].Name : null;

    public Memento Save() => new Memento(_items);

    public void Restore(Memento memento)
    {
        _items = memento.GetItems();
    }

    public void Print()
    {
        decimal total = 0;
        var names = new List<string>();
        foreach (var i in _items)
        {
            names.Add(i.Name);
            total += i.Price;
        }
        Console.WriteLine($"Корзина: {(names.Count == 0 ? "(пусто)" : string.Join(", ", names))}. Итого: {total}");
    }
}

class Caretaker
{
    private readonly Stack<Memento> _history = new Stack<Memento>();

    public int Count => _history.Count;

    public void Backup(ShoppingCart cart)
    {
        _history.Push(cart.Save());
    }

    public bool Undo(ShoppingCart cart)
    {
        if (_history.Count == 0) return false;
        cart.Restore(_history.Pop());
        return true;
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] products = { "Нобук", "Фрешка", "Блюпуп", "Клавиатура", "Хомяк", "Коврик" };

        while (true)
        {
            Console.Clear();
            var cart = new ShoppingCart();
            var caretaker = new Caretaker();

            Console.WriteLine("Изменение корзины:");
            for (int i = 0; i < 6; i++)
            {
                caretaker.Backup(cart);

                string first = cart.FirstItemName();
                if (first != null && rnd.Next(10) < 3)
                    cart.RemoveItem(first);
                else
                    cart.AddItem(products[rnd.Next(products.Length)], rnd.Next(1, 31) * 100);

                cart.Print();
            }

            Console.WriteLine();
            Console.WriteLine($"Точек сохранения: {caretaker.Count}. Отменяем 3 последних изменения:");
            for (int i = 0; i < 3; i++)
            {
                if (caretaker.Undo(cart))
                {
                    Console.WriteLine("Откат выполнен");
                    cart.Print();
                }
                else
                {
                    Console.WriteLine("Больше нет сохранённых состояний");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Осталось точек сохранения: {caretaker.Count}");
            Console.WriteLine();
            Console.WriteLine("Enter - ещё раз");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}