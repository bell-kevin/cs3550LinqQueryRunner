// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using (var db = new NorthwindContext())
        {
            // Task 1: Retrieve and display all customers whose contact title is "Owner".
            var customersWithOwnerTitle = db.Customers
                                             .Where(c => c.ContactTitle == "Owner")
                                             .ToList();
            Console.WriteLine("Customers with contact title 'Owner':");
            foreach (var customer in customersWithOwnerTitle)
            {
                Console.WriteLine($"Customer ID: {customer.CustomerId}, Company Name: {customer.CompanyName}, Contact Name: {customer.ContactName}");
            }

            // Task 2: Retrieve and display all product categories and their descriptions.
            var productCategories = db.Categories.ToList();
            Console.WriteLine("\nProduct Categories and Descriptions:");
            foreach (var category in productCategories)
            {
                Console.WriteLine($"Category ID: {category.CategoryId}, Category Name: {category.CategoryName}, Description: {category.Description}");
            }

            // Task 3: Retrieve and display all orders with a freight cost greater than $100.00.
            var ordersWithHighFreight = db.Orders
                                          .Where(o => o.Freight > 100.00M)
                                          .ToList();
            Console.WriteLine("\nOrders with freight cost greater than $100.00:");
            foreach (var order in ordersWithHighFreight)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Freight: {order.Freight}");
            }

            // Task 4: Retrieve and display the order ID, company name, and city for all orders handled by the shipping company "Speedy Express".
            var ordersHandledBySpeedyExpress = db.Orders
                                                 .Where(o => o.ShipViaNavigation.CompanyName == "Speedy Express")
                                                 .Select(o => new
                                                 {
                                                     o.OrderId,
                                                     o.ShipName,
                                                     o.ShipCity
                                                 })
                                                 .ToList();
            Console.WriteLine("\nOrders handled by Speedy Express:");
            foreach (var order in ordersHandledBySpeedyExpress)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Company Name: {order.ShipName}, City: {order.ShipCity}");
            }

            // Task 5: Retrieve and display the product name and unit price for all products with a unit price greater than $50.00.
            var productsWithHighPrice = db.Products
                                          .Where(p => p.UnitPrice > 50.00M)
                                          .Select(p => new
                                          {
                                              p.ProductName,
                                              p.UnitPrice
                                          })
                                          .ToList();
            Console.WriteLine("\nProducts with unit price greater than $50.00:");
            foreach (var product in productsWithHighPrice)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            }
        }
    }
}

