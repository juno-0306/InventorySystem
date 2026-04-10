namespace InventorySystem.Models
{
    public class Supplier
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Contact { get; private set; }

        public Supplier(int id, string name, string contact)
        {
            Id = id;
            Name = name;
            Contact = contact;
        }
    }
}