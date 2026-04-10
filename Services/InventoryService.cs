using System;
using System.Linq;
using InventorySystem.Data;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryService
    {
        private int productId = 1;
        private int categoryId = 1;
        private int supplierId = 1;

        public void AddCategory(string name)
        {
            DataStore.Categories.Add(new Category(categoryId++, name));
        }

        public int GetValidCategoryId()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\nAvailable Categories:");

                    if (!DataStore.Categories.Any())
                    {
                        Console.WriteLine("No categories available. Please add one first.");
                        throw new Exception("No categories found.");
                    }

                    foreach (var c in DataStore.Categories)
                    {
                        Console.WriteLine($"ID:{c.Id} - {c.Name}");
                    }

                    Console.Write("Enter Category ID: ");
                    string input = Console.ReadLine();

                    if (!int.TryParse(input, out int id))
                        throw new Exception("Invalid input. Enter a valid number.");

                    var category = DataStore.Categories.FirstOrDefault(c => c.Id == id);

                    if (category == null)
                        throw new Exception("Category ID does not exist. Try again.");

                    return id;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }

        public void AddSupplier(string name, string contact)
        {
            DataStore.Suppliers.Add(new Supplier(supplierId++, name, contact));
        }
        public int GetValidSupplierId()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\nAvailable Suppliers:");

                    if (!DataStore.Suppliers.Any())
                    {
                        Console.WriteLine("No suppliers available. Please add one first.");
                        throw new Exception("No suppliers found.");
                    }

                    foreach (var s in DataStore.Suppliers)
                    {
                        Console.WriteLine($"ID:{s.Id} - {s.Name}");
                    }

                    Console.Write("Enter Supplier ID: ");
                    string input = Console.ReadLine();

                    if (!int.TryParse(input, out int id))
                        throw new Exception("Invalid input. Enter a valid number.");

                    var supplier = DataStore.Suppliers.FirstOrDefault(s => s.Id == id);

                    if (supplier == null)
                        throw new Exception("Supplier ID does not exist. Try again.");

                    return id;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }

        public void AddProduct(string name, int catId, int supId, int stock, double price, int low)
        {
            var category = DataStore.Categories.FirstOrDefault(c => c.Id == catId);
            var supplier = DataStore.Suppliers.FirstOrDefault(s => s.Id == supId);

            if (category == null)
                throw new Exception("Category not found");

            if (supplier == null)
                throw new Exception("Supplier not found");

            DataStore.Products.Add(
                new Product(productId++, name, category, supplier, stock, price, low)
            );

            DataStore.Transactions.Add(new TransactionRecord("ADD PRODUCT", name, stock));
        }

        public void ViewProducts()
        {
            Console.WriteLine("\nPRODUCTS");

            if (!DataStore.Products.Any())
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var p in DataStore.Products)
            {
                Console.WriteLine(
                    $"ID:{p.Id} | {p.Name} | Cat:{p.Category.Name} | Sup:{p.Supplier.Name} | Stock:{p.Stock} | PHP {p.Price:F2}"
                );
            }
        }

        public void Search(string keyword)
        {
            Console.WriteLine("\nSEARCH RESULTS");

            var results = DataStore.Products
                .Where(p => p.Name.ToLower().Contains(keyword.ToLower()))
                .ToList();

            if (!results.Any())
            {
                Console.WriteLine("No product found.");
                return;
            }

            foreach (var p in results)
            {
                Console.WriteLine($"ID:{p.Id} | {p.Name} | Stock:{p.Stock}");
            }
        }

        public void Update(int id, string name, double price)
        {
            var p = DataStore.Products.FirstOrDefault(x => x.Id == id);

            if (p == null)
                throw new Exception("Product not found");

            p.Name = name;
            p.Price = price;

            Console.WriteLine("Product updated successfully!");
        }
  
        public void Delete(int id)
        {
            var p = DataStore.Products.FirstOrDefault(x => x.Id == id);

            if (p == null)
                throw new Exception("Product not found");

            Console.WriteLine($"\nDeleting Product: {p.Name}");

            DataStore.Products.Remove(p);

            DataStore.Transactions.Add(
                new TransactionRecord("DELETE", p.Name, 0)
            );

            Console.WriteLine("Product deleted successfully!");
        }
        public void Restock(int id, int qty)
        {
            var p = DataStore.Products.FirstOrDefault(x => x.Id == id);

            if (p == null)
                throw new Exception("Product not found");

            if (qty <= 0)
                throw new Exception("Quantity must be greater than 0");

            p.Stock += qty;

            DataStore.Transactions.Add(new TransactionRecord("RESTOCK", p.Name, qty));

            Console.WriteLine("Product restocked successfully!");
        }
        public void Deduct(int id, int qty)
        {
            var p = DataStore.Products.FirstOrDefault(x => x.Id == id);

            if (p == null)
                throw new Exception("Product not found");

            if (qty <= 0)
                throw new Exception("Quantity must be greater than 0");

            if (p.Stock < qty)
                throw new Exception("Not enough stock");

            p.Stock -= qty;

            DataStore.Transactions.Add(new TransactionRecord("DEDUCT", p.Name, qty));

            Console.WriteLine("Stock deducted successfully!");
        }
        public void LowStock()
        {
            Console.WriteLine("\nLOW STOCK");

            var low = DataStore.Products
                .Where(p => p.Stock <= p.LowStockLimit)
                .ToList();

            if (!low.Any())
            {
                Console.WriteLine("No low stock items.");
                return;
            }

            foreach (var p in low)
                Console.WriteLine($"{p.Name} | Stock:{p.Stock}");
        }
        public int GetValidProductId()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\nAVAILABLE PRODUCTS");

                    if (!DataStore.Products.Any())
                    {
                        Console.WriteLine("No products available.");
                        throw new Exception("Please add a product first.");
                    }

                    foreach (var p in DataStore.Products)
                    {
                        Console.WriteLine($"ID:{p.Id} | {p.Name} | Stock:{p.Stock}");
                    }

                    Console.Write("Enter Product ID: ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("Input cannot be empty.");

                    if (!int.TryParse(input, out int id))
                        throw new Exception("Invalid input. Enter a valid integer.");

                    var product = DataStore.Products.FirstOrDefault(p => p.Id == id);

                    if (product == null)
                        throw new Exception("Product ID does not exist. Try again.");

                    return id;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }
        public double TotalValue()
        {
            return DataStore.Products.Sum(p => p.Stock * p.Price);
        }
    }
}