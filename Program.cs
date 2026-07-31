namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;
            using System.Collections.Generic;

public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }
            public int Stock { get; set; }

            public Product(int id, string name, string category, decimal price, int stock)
            {
                Id = id;
                Name = name;
                Category = category;
                Price = price;
                Stock = stock;
            }
        }

        public static class ProductCatalog
        {
            public static List<Product> GetProducts()
            {
                return new List<Product>
        {
            new Product(1, "Laptop", "Electronics", 1200, 15),
            new Product(2, "T-Shirt", "Clothing", 25, 45),
            new Product(3, "Coffee Maker", "Electronics", 80, 8),
            new Product(4, "Sneakers", "Clothing", 65, 22),
            new Product(5, "Book", "Books", 15, 50),
            new Product(6, "Phone", "Electronics", 800, 5),
            new Product(7, "Jacket", "Clothing", 120, 12),
            new Product(8, "Tablet", "Electronics", 300, 30),
            new Product(9, "Headphones", "Electronics", 45, 18),
            new Product(10, "Notebook", "Books", 8, 100)
        };
            }
        }

        public static class SearchEngine
        {
            public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            {
                List<Product> results = new List<Product>();
                foreach (Product p in products)
                {
                    if (filter(p))
                        results.Add(p);
                }
                return results;
            }
        }

        public static class ReportGenerator
        {
            public static void PrintReport(List<Product> products, Action<Product> action)
            {
                foreach (Product p in products)
                {
                    action(p);
                }
            }

            public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transformer)
            {
                List<T> results = new List<T>();
                foreach (Product p in products)
                {
                    results.Add(transformer(p));
                }
                return results;
            }

            public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
            {
                List<Product> results = new List<Product>();
                foreach (Product p in products)
                {
                    if (predicate(p))
                        results.Add(p);
                }
                return results;
            }
        }

        class Program
        {
            static void Main()
            {
                List<Product> products = ProductCatalog.GetProducts();

                Console.WriteLine("Task 01: Smart Product Search");
                Console.WriteLine("1. Electronics:");
                List<Product> electronics = SearchEngine.SearchProducts(products, p => p.Category == "Electronics");
                foreach (Product p in electronics)
                    Console.WriteLine($"  {p.Name} - ${p.Price}");

                Console.WriteLine("\n2. Products cheaper than $50:");
                List<Product> cheap = SearchEngine.SearchProducts(products, p => p.Price < 50);
                foreach (Product p in cheap)
                    Console.WriteLine($"  {p.Name} - ${p.Price}");

                Console.WriteLine("\n3. Products in stock:");
                List<Product> inStock = SearchEngine.SearchProducts(products, p => p.Stock > 0);
                foreach (Product p in inStock)
                    Console.WriteLine($"  {p.Name} - Stock: {p.Stock}");

                Console.WriteLine("\n4. Clothing products under $100:");
                List<Product> clothingUnder100 = SearchEngine.SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100);
                foreach (Product p in clothingUnder100)
                    Console.WriteLine($"  {p.Name} - ${p.Price}");
                Console.WriteLine();

                Console.WriteLine("Task 03: Custom Report Generator");
                Console.WriteLine("3.1 Print Reports");
                Console.WriteLine("Scenario 1 - Short Report:");
                ReportGenerator.PrintReport(products, p => Console.WriteLine($"  {p.Name} - ${p.Price}"));

                Console.WriteLine("\nScenario 2 - Detailed Report:");
                ReportGenerator.PrintReport(products, p => Console.WriteLine($"  [{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
                Console.WriteLine();

                Console.WriteLine("3.2 Transform Products");
                Console.WriteLine("Scenario 3 - Summary List:");
                List<string> summaries = ReportGenerator.TransformProducts(products, p => $"{p.Name} (${p.Price})");
                foreach (string s in summaries)
                    Console.WriteLine($"  {s}");

                Console.WriteLine("\nScenario 4 - Price Label:");
                List<string> labels = ReportGenerator.TransformProducts(products, p => p.Price > 100 ? "Expensive!" : "Affordable");
                for (int i = 0; i < products.Count; i++)
                    Console.WriteLine($"  {products[i].Name}: {labels[i]}");
                Console.WriteLine();

                Console.WriteLine("3.3 Filter Products");
                Console.WriteLine("Scenario 5 - Low-Stock Alert:");
                List<Product> lowStock = ReportGenerator.FilterProducts(products, p => p.Stock < 20);
                foreach (Product p in lowStock)
                    Console.WriteLine($"  [LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
        }
    }
    }
}
