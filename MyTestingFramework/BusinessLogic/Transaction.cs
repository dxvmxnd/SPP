using System;

namespace MyTestingFramework.BusinessLogic;

public class Transaction
{
    public Guid Id { get; set; }
    public double Amount { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }

    public Transaction(double amount, string description)
    {
        Id = Guid.NewGuid();
        Amount = amount;
        Description = description;
        Date = DateTime.Now;
    }
}