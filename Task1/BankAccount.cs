namespace ConsoleApp2;

public class BankAccount
{
   
    private String accountNumber;
    private double balance;

    public String AccountNumber
    {
        get{return accountNumber;}
    }

    public double Balance
    {
        get{return balance;}
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            balance = value;
        }
    }

    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;
        this.Balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }
        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance!");
            return;
        }
        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}