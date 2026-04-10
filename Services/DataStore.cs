using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Data
{
    public static class DataStore
    {
        public static List<Category> Categories { get; set; } = new List<Category>();
        public static List<Supplier> Suppliers { get; set; } = new List<Supplier>();
        public static List<Product> Products { get; set; } = new List<Product>();
        public static List<TransactionRecord> Transactions { get; set; } = new List<TransactionRecord>();
    }
}