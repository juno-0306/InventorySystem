using System;

public class TransactionRecord
{
    public string Action { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; }

    public TransactionRecord(string action, string productName, int quantity)
    {
        Action = action;
        ProductName = productName;
        Quantity = quantity;
        Date = DateTime.Now;
    }
}