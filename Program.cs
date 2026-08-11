BankAccount acc = new BankAccount("Dilmi", 1000);
acc.Deposit(500);
acc.Withdraw(200);
acc.PrintBalance();

//acc.Balance = -99999;


class BankAccount
{
    public string Owner;
    private double Balance;

    public BankAccount(string owner, double balance)
    {
        Owner = owner;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive.");
            return;
        }
        Balance += amount;
        Console.WriteLine("Deposited "+ amount + " . New balance: " + Balance);
    }

    public void Withdraw(double amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("Insufficient funds.");
            return;
        }
        Balance -= amount;
        Console.WriteLine("Withdraw "+ amount + " . New balance: " + Balance);
    }

    public void PrintBalance()
    {
      Console.WriteLine("Owner : "+ Owner + " ,  Balance: " + Balance);  
    }
}