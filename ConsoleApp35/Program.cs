using System;
using System.Collections.Generic;
using System.Linq;

namespace CustomerOrdersApp
{
    class Customer
    {
        public int Id;
        public string Name;
        public string Surname;

        public Customer(int id, string name, string surname)
        {
            Id = id;
            Name = name;
            Surname = surname;
        }
    }

    class Purchase
    {
        public int Id;
        public int CustomerId;
        public DateTime PurchaseDate;
        public decimal Price;

        public Purchase(int id, int customerId, DateTime date, decimal price)
        {
            Id = id;
            CustomerId = customerId;
            PurchaseDate = date;
            Price = price;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Customer> customers = new List<Customer>
            {
                new Customer(1, "Михайло", "Брусенський"),
                new Customer(2, "Михайло", "Шуліка"),
                new Customer(3, "Микита", "Луценко")
            };

            List<Purchase> purchases = new List<Purchase>
            {
                new Purchase(1, 1, new DateTime(2026, 1, 4), 180),
                new Purchase(2, 1, new DateTime(2026, 1, 11), 420),
                new Purchase(3, 2, new DateTime(2026, 1, 9), 510),
                new Purchase(4, 2, new DateTime(2026, 2, 5), 680),
                new Purchase(5, 3, new DateTime(2026, 1, 14), 1250)
            };

            var totalByCustomer =
                from c in customers
                join p in purchases on c.Id equals p.CustomerId into cp
                select new
                {
                    Customer = c,
                    Total = cp.Sum(x => x.Price)
                };

            foreach (var item in totalByCustomer)
                Console.WriteLine($"{item.Customer.Name} {item.Customer.Surname}: {item.Total} грн");

            var topCustomer = totalByCustomer
                .OrderByDescending(x => x.Total)
                .First();

            Console.WriteLine($"Найбільший покупець: {topCustomer.Customer.Name} {topCustomer.Customer.Surname}: {topCustomer.Total} грн");

            var customerStats =
                from c in customers
                join p in purchases on c.Id equals p.CustomerId into cp
                select new
                {
                    Name = $"{c.Name} {c.Surname}",
                    Count = cp.Count(),
                    Average = cp.Any() ? cp.Average(x => x.Price) : 0
                };

            foreach (var stat in customerStats)
                Console.WriteLine($"{stat.Name}: {stat.Count} замовлень, середній чек {stat.Average} грн");

            var maxOrders =
                from c in customers
                join p in purchases on c.Id equals p.CustomerId into cp
                select new
                {
                    Name = $"{c.Name} {c.Surname}",
                    MaxOrder = cp.Any() ? cp.Max(x => x.Price) : 0
                };

            foreach (var item in maxOrders)
                Console.WriteLine($"{item.Name}: найдорожче замовлення {item.MaxOrder} грн");

            var richCustomers =
                from c in customers
                join p in purchases on c.Id equals p.CustomerId into cp
                where cp.Sum(x => x.Price) > 1000 && cp.Count() >= 2
                select new
                {
                    Name = $"{c.Name} {c.Surname}",
                    Total = cp.Sum(x => x.Price)
                };

            foreach (var c in richCustomers)
                Console.WriteLine($"{c.Name}: {c.Total} грн");

            var monthlyStats =
                from p in purchases
                group p by p.PurchaseDate.Month into g
                select new
                {
                    Month = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(x => x.Price)
                };

            foreach (var m in monthlyStats)
                Console.WriteLine($"Місяць {m.Month}: {m.Count} замовлень, загальна сума {m.Total} грн");

            Console.ReadKey();
        }
    }
}
