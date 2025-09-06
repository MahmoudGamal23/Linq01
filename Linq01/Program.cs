namespace Linq01
{
    namespace Linq01
    {
        class Product
        {
            public long ProductID { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public decimal UnitPrice { get; set; }
            public int UnitsInStock { get; set; }
            public override string ToString()
                => $"{ProductName} ({Category}) - Price: {UnitPrice}, Stock: {UnitsInStock}";
        }

        class Order
        {
            public int OrderID { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal Total { get; set; }
            public override string ToString()
                => $"Order {OrderID}, Date: {OrderDate.ToShortDateString()}, Total: {Total}";
        }

        class Customer
        {
            public string CustomerID { get; set; }
            public string CustomerName { get; set; }
            public Order[] Orders { get; set; }
        }

        static class ListGenerator
        {
            public static List<Product> ProductsList = new List<Product>()
        {
            new Product{ ProductID=1, ProductName="Phone", Category="Electronics", UnitPrice=8000, UnitsInStock=0 },
            new Product{ ProductID=2, ProductName="Laptop", Category="Electronics", UnitPrice=15000, UnitsInStock=5 },
            new Product{ ProductID=3, ProductName="Book", Category="Stationery", UnitPrice=50, UnitsInStock=20 },
            new Product{ ProductID=4, ProductName="Pen", Category="Stationery", UnitPrice=2, UnitsInStock=100 }
        };

            public static List<Customer> CustomersList = new List<Customer>()
        {
            new Customer{
                CustomerID="C1", CustomerName="Mahmoud",
                Orders=new Order[]{
                    new Order{ OrderID=1, OrderDate=new DateTime(1997,12,1), Total=450 },
                    new Order{ OrderID=2, OrderDate=new DateTime(1999,5,21), Total=1500 }
                }
            },
            new Customer{
                CustomerID="C2", CustomerName="Ali",
                Orders=new Order[]{
                    new Order{ OrderID=3, OrderDate=new DateTime(2001,3,15), Total=200 },
                    new Order{ OrderID=4, OrderDate=new DateTime(2002,6,11), Total=3000 }
                }
            }
        };
        }
        class Program
        {
            static void Main(string[] args)
            {
                var products = ListGenerator.ProductsList;
                var customers = ListGenerator.CustomersList;

                // ================= Restriction Operators =================
                Console.WriteLine("=== Restriction Operators ===");
                var r1 = products.Where(p => p.UnitsInStock == 0);
                var r2 = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
                string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
                var r3 = digits.Where((d, i) => d.Length < i);

                Print("Out of stock", r1);
                Print("In stock & >3", r2);
                Print("Digits shorter than index", r3);

                // ================= Element Operators =================
                Console.WriteLine("\n=== Element Operators ===");
                var e1 = products.FirstOrDefault(p => p.UnitsInStock == 0);
                var e2 = products.FirstOrDefault(p => p.UnitPrice > 1000);
                int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
                var e3 = arr.Where(n => n > 5).Skip(1).FirstOrDefault();

                Console.WriteLine($"First out of stock: {e1}");
                Console.WriteLine($"First price >1000: {e2}");
                Console.WriteLine($"Second number >5: {e3}");

                // ================= Aggregate Operators =================
                Console.WriteLine("\n=== Aggregate Operators ===");
                var a1 = arr.Count(n => n % 2 != 0);
                var a2 = customers.Select(c => new { c.CustomerName, OrdersCount = c.Orders.Length });
                var a3 = products.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() });
                var a4 = arr.Sum();

                Console.WriteLine($"Odd count: {a1}");
                Print("Customers & orders", a2);
                Print("Categories count", a3);
                Console.WriteLine($"Sum of arr: {a4}");

                string[] dict = File.Exists("dictionary_english.txt") ? File.ReadAllLines("dictionary_english.txt") : new string[] { "hello", "world", "test" };
                Console.WriteLine($"Total chars: {dict.Sum(w => w.Length)}");
                Console.WriteLine($"Min word length: {dict.Min(w => w.Length)}");
                Console.WriteLine($"Max word length: {dict.Max(w => w.Length)}");
                Console.WriteLine($"Avg word length: {dict.Average(w => w.Length)}");

                // ================= Ordering Operators =================
                Console.WriteLine("\n=== Ordering Operators ===");
                var o1 = products.OrderBy(p => p.ProductName);
                string[] words1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
                var o2 = words1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
                var o3 = products.OrderByDescending(p => p.UnitsInStock);
                var o4 = digits.OrderBy(d => d.Length).ThenBy(d => d);
                var o5 = words1.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
                var o6 = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
                var o7 = words1.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
                var o8 = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();

                Print("Products by name", o1);
                Print("Words case-insensitive", o2);
                Print("Products stock desc", o3);
                Print("Digits length+alpha", o4);
                Print("Words length+case", o5);
                Print("Products cat+price desc", o6);
                Print("Words length+case desc", o7);
                Print("Digits 2nd letter i reversed", o8);

                // ================= Transformation Operators =================
                Console.WriteLine("\n=== Transformation Operators ===");
                var t1 = products.Select(p => p.ProductName);
                string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
                var t2 = words2.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
                var t3 = products.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
                var t4 = arr.Select((num, idx) => new { num, inPlace = (num == idx) });
                int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
                int[] numbersB = { 1, 3, 5, 7, 8 };
                var t5 = from a in numbersA
                         from b in numbersB
                         where a < b
                         select new { A = a, B = b };
                var t6 = customers.SelectMany(c => c.Orders).Where(o => o.Total < 500);
                var t7 = customers.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);

                Print("Product names", t1);
                Print("Upper/lower words", t2);
                Print("Products with Price", t3);
                Print("Number == index?", t4);
                Print("Pairs A<B", t5);
                Print("Orders <500", t6);
                Print("Orders >=1998", t7);
            }

            static void Print<T>(string title, IEnumerable<T> data)
            {
                Console.WriteLine($"-- {title} --");
                foreach (var item in data)
                    Console.WriteLine(item);
            }
        }
    }
}
