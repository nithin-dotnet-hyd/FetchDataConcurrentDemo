using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FetchDataConcurrentDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Fetching data from multiple sources...\n");

            // Run all API calls concurrently
            await Task.WhenAll(GetUsersAsync(), GetOrdersAsync(), GetProductsAsync());

            Console.WriteLine("\nAll data fetched successfully!");
        }

        // Simulated Users API call
        static async Task GetUsersAsync()
        {
            Console.WriteLine("Fetching Users...");
            await Task.Delay(2000); // simulate API delay (2 seconds)
            List<string> users = new List<string> { "Alice", "Bob", "Charlie" };
            Console.WriteLine($"Users fetched: {string.Join(", ", users)}");
        }

        // Simulated Orders API call
        static async Task GetOrdersAsync()
        {
            Console.WriteLine("Fetching Orders...");
            await Task.Delay(3000); // simulate API delay (3 seconds)
            List<string> orders = new List<string> { "Order#101", "Order#102", "Order#103" };
            Console.WriteLine($"Orders fetched: {string.Join(", ", orders)}");
        }

        // Simulated Products API call
        static async Task GetProductsAsync()
        {
            Console.WriteLine("Fetching Products...");
            await Task.Delay(2500); // simulate API delay (2.5 seconds)
            List<string> products = new List<string> { "Laptop", "Phone", "Tablet" };
            Console.WriteLine($"Products fetched: {string.Join(", ", products)}");
        }
    }
}
