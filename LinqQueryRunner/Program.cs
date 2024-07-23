// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQQueries
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string ContactName { get; set; }
        public string Country { get; set; }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public decimal Freight { get; set; }
        public int ShippingCompanyID { get; set; }
    }

    public class ShippingCompany
    {
        public int ShippingCompanyID { get; set; }
        public string CompanyName { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Sample data
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerID = 1, ContactName = "John Doe", Country = "USA" },
                new Customer { CustomerID = 2, ContactName = "Jane Smith", Country = "Canada" },
                // Add more customers as needed
            };

            List<Product> products = new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Tea", Category = "Beverages", UnitPrice = 10.0m },
                new Product { ProductID = 2, ProductName = "Coffee", Category = "Beverages", UnitPrice = 15.0m },
                // Add more products as needed
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderID = 1, CustomerID = 1, Freight = 50.0m, ShippingCompanyID = 1 },
                new Order { OrderID = 2, CustomerID = 2, Freight = 30.0m, ShippingCompanyID = 2 },
                // Add more orders as needed
            };

            List<ShippingCompany> shippingCompanies = new List<ShippingCompany>
            {
                new ShippingCompany { ShippingCompanyID = 1, CompanyName = "Speedy Express" },
                new ShippingCompany { ShippingCompanyID = 2, CompanyName = "Safe Shipping" },
                // Add more shipping companies as needed
            };

            // LINQ Queries
            // 1. List the contact name of all the customers located in the USA.
            var usaCustomers = from customer in customers
                               where customer.Country == "USA"
                               select customer.ContactName;

            Console.WriteLine("Customers in the USA:");
            foreach (var name in usaCustomers)
            {
                Console.WriteLine(name);
            }

            // 2. List the name of all the products whose category is 'Beverages' ordered by product name ascending.
            var beverages = from product in products
                            where product.Category == "Beverages"
                            orderby product.ProductName
                            select product.ProductName;

            Console.WriteLine("\nBeverages:");
            foreach (var name in beverages)
            {
                Console.WriteLine(name);
            }

            // 3. Find the total amount of freight cost for all the orders placed by customer Great Lakes Food Market.
            var greatLakesCustomerID = customers.FirstOrDefault(c => c.ContactName == "Great Lakes Food Market")?.CustomerID;
            var totalFreight = orders.Where(o => o.CustomerID == greatLakesCustomerID).Sum(o => o.Freight);

            Console.WriteLine($"\nTotal freight cost for Great Lakes Food Market: {totalFreight}");

            // 4. Find total orders serviced by the shipping company Speedy Express.
            var speedyExpressID = shippingCompanies.FirstOrDefault(s => s.CompanyName == "Speedy Express")?.ShippingCompanyID;
            var totalOrdersSpeedyExpress = orders.Count(o => o.ShippingCompanyID == speedyExpressID);

            Console.WriteLine($"\nTotal orders serviced by Speedy Express: {totalOrdersSpeedyExpress}");

            // 5. Find the product name of all the products whose unit price is higher than the average unit price.
            var averageUnitPrice = products.Average(p => p.UnitPrice);
            var expensiveProducts = from product in products
                                    where product.UnitPrice > averageUnitPrice
                                    select product.ProductName;

            Console.WriteLine("\nProducts with unit price higher than average:");
            foreach (var name in expensiveProducts)
            {
                Console.WriteLine(name);
            }
        }
    }
}

