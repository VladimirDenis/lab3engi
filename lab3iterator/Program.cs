using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Name { get; }
    public string Category { get; }
    public decimal Price { get; }
    public int Popularity { get; }

    public Product(string name, string category, decimal price, int popularity)
    {
        Name = name;
        Category = category;
        Price = price;
        Popularity = popularity;
    }

    public override string ToString() =>
        $"{Name} [{Category}] цена: {Price}, популярность: {Popularity}";
}

interface CatalogIterator
{
    bool HasNext();
    Product Next();
    List<Product> Next(int count);
    void Reset();
}

abstract class ListIterator : CatalogIterator
{
    protected List<Product> Items = new List<Product>();
    private int _position = 0;

    public bool HasNext() => _position < Items.Count;

    public Product Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("В обходе больше нет товаров");
        return Items[_position++];
    }
    
    public List<Product> Next(int count)
    {
        var result = new List<Product>();
        while (count-- > 0 && HasNext())
            result.Add(Items[_position++]);
        return result;
    }

    public void Reset() => _position = 0;
}

class CategoryIterator : ListIterator
{
    public CategoryIterator(IEnumerable<Product> all, string category)
    {
        Items = all.Where(p => p.Category == category).ToList();
    }
}

class PriceIterator : ListIterator
{
    public PriceIterator(IEnumerable<Product> all, decimal min, decimal max)
    {
        Items = all.Where(p => p.Price >= min && p.Price <= max)
                   .OrderBy(p => p.Price)
                   .ToList();
    }
}

class PopularityIterator : ListIterator
{
    public PopularityIterator(IEnumerable<Product> all, int minPopularity)
    {
        Items = all.Where(p => p.Popularity >= minPopularity)
                   .OrderByDescending(p => p.Popularity)
                   .ToList();
    }
}

class Catalog
{
    private readonly List<Product> _products = new List<Product>();
    private CatalogIterator _iterator;

    public void Add(Product product) => _products.Add(product);

    public IEnumerable<Product> Products => _products;

    public void SetIterator(CatalogIterator iterator)
    {
        _iterator = iterator;
    }

    public void ShowAll(int pageSize)
    {
        if (_iterator == null)
        {
            Console.WriteLine("Способ обхода не выбран");
            return;
        }

        if (!_iterator.HasNext())
        {
            Console.WriteLine("Товары, подходящие под критерий, не найдены");
            return;
        }

        int page = 1;
        while (_iterator.HasNext())
        {
            Console.WriteLine($"Страница {page++}:");
            foreach (var p in _iterator.Next(pageSize))
                Console.WriteLine($"{p}");
        }
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] categories = { "Электроника", "Одежда", "Спорт" };
        string[] names = { "Альфа", "Бета", "Гамма", "Дельта", "Омега", "Сигма", "Тета" };

        while (true)
        {
            Console.Clear();

            var catalog = new Catalog();
            for (int i = 0; i < 12; i++)
            {
                catalog.Add(new Product(
                    names[rnd.Next(names.Length)] + "-" + (i + 1),
                    categories[rnd.Next(categories.Length)],
                    rnd.Next(1, 31) * 100,
                    rnd.Next(1, 101)));
            }

            Console.WriteLine($"В каталоге {catalog.Products.Count()} товаров");
            Console.WriteLine();
            string[] requestable = { "Электроника", "Одежда", "Спорт", "Игрушки" };
            string category = requestable[rnd.Next(requestable.Length)];
            Console.WriteLine($"Обход по категории \"{category}\":");
            catalog.SetIterator(new CategoryIterator(catalog.Products, category));
            catalog.ShowAll(3);

            Console.WriteLine();
            decimal min = rnd.Next(1, 15) * 100;
            decimal max = min + rnd.Next(5, 20) * 100;
            Console.WriteLine($"Обход по цене от {min} до {max}:");
            catalog.SetIterator(new PriceIterator(catalog.Products, min, max));
            catalog.ShowAll(3);

            Console.WriteLine();
            int minPop = rnd.Next(30, 96);
            Console.WriteLine($"Обход по популярности (от {minPop}):");
            var popularity = new PopularityIterator(catalog.Products, minPop);
            catalog.SetIterator(popularity);
            catalog.ShowAll(3);

            popularity.Reset();
            Console.WriteLine();
            Console.WriteLine("После Reset() - первые 2 самых популярных:");
            foreach (var p in popularity.Next(2))
                Console.WriteLine($"{p}");
            if (!popularity.HasNext() && popularity.Next(2).Count == 0)
                Console.WriteLine("(больше товаров нет)");

            Console.WriteLine();
            Console.WriteLine("Enter - новый каталог");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}