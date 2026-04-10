namespace InventorySystem.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public Supplier Supplier { get; set; }
        public int Stock { get; set; }
        public double Price { get; set; }
        public int LowStockLimit { get; set; }

        public Product(int id, string name, Category category, Supplier supplier, int stock, double price, int lowStock)
        {
            Id = id;
            Name = name;
            Category = category;
            Supplier = supplier;
            Stock = stock;
            Price = price;
            LowStockLimit = lowStock;
        }
    }
}