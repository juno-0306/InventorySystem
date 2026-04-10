using InventorySystem.Data;
using System.Linq;
using InventorySystem.Helpers;
using InventorySystem.Services;
using System;

namespace InventorySystem
{
    class Program
    {
        static InventoryService service = new InventoryService();

        static void Main()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\nINVENTORY MENU");
                    Console.WriteLine("1. Add Category");
                    Console.WriteLine("2. Add Supplier");
                    Console.WriteLine("3. Add Product");
                    Console.WriteLine("4. View Products");
                    Console.WriteLine("5. Search Product");
                    Console.WriteLine("6. Update Product");
                    Console.WriteLine("7. Delete Product");
                    Console.WriteLine("8. Restock Product");
                    Console.WriteLine("9. Deduct Stock");
                    Console.WriteLine("10. Low Stock Items");
                    Console.WriteLine("11. Total Inventory Value");
                    Console.WriteLine("12. Transaction History");
                    Console.WriteLine("0. Exit");

                    int choice = InputValidator.GetInt("Select: ");

                    switch (choice)
                    {
                        case 1:
                            service.AddCategory(
                                InputValidator.GetText("Category (food, beverages, etc.): ")
                            );
                            break;

                        case 2:
                            service.AddSupplier(
                                InputValidator.GetName("Supplier Name: "),
                                InputValidator.GetContact("Contact (09XXXXXXXXX): ")
                            );
                            break;

                        case 3:
                            if (!DataStore.Categories.Any())
                            {
                                Console.WriteLine("\nERROR: No categories found!");
                                Console.WriteLine("You must add a category first before adding a product.");
                                break; 
                            }

                            if (!DataStore.Suppliers.Any())
                            {
                                Console.WriteLine("\nERROR: No suppliers found!");
                                Console.WriteLine("You must add a supplier first before adding a product.");
                                break; 
                            }

                            int catId = service.GetValidCategoryId();
                            int supId = service.GetValidSupplierId();

                            service.AddProduct(
                                InputValidator.GetText("Product: "),
                                catId,
                                supId,
                                InputValidator.GetInt("Stock: "),
                                InputValidator.GetDouble("Price: "),
                                InputValidator.GetInt("Low Stock: ")
                            );
                            break;

                        case 4:
                            service.ViewProducts();
                            break;

                        case 5:
                            service.Search(InputValidator.GetText("Search: "));
                            break;

                        case 6:
                            int updateId = service.GetValidProductId();

                            string newName = InputValidator.GetText("New Name: ");
                            double newPrice = InputValidator.GetDouble("New Price: ");

                            service.Update(updateId, newName, newPrice);
                            break;

                        case 7:
                            int deleteId = service.GetValidProductId();
                            service.Delete(deleteId);
                            break;

                        case 8:
                            int restockId = service.GetValidProductId();
                            int restockQty = InputValidator.GetInt("Qty: ");
                            service.Restock(restockId, restockQty);
                            break;

                        case 9:
                            int deductId = service.GetValidProductId();
                            int deductQty = InputValidator.GetInt("Qty: ");
                            service.Deduct(deductId, deductQty);
                            break;

                        case 10:
                            service.LowStock();
                            break;

                        case 11:
                            Console.WriteLine($"Total Value: PHP {service.TotalValue():F2}");
                            break;

                        case 12:
                            Console.WriteLine("\nTRANSACTION HISTORY");

                            if (!DataStore.Transactions.Any())
                            {
                                Console.WriteLine("No transactions yet.");
                                break;
                            }

                            foreach (var t in DataStore.Transactions)
                            {
                                Console.WriteLine(
                                    $"Type:{t.Action} | Product:{t.ProductName} | Qty:{t.Quantity} | Date:{t.Date}"
                                );
                            }
                            break;
                        case 0:
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }
    }
}