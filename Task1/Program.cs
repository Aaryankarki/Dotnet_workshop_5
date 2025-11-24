namespace ConsoleApp2;

class Program
{
    static void Main(string[] args)
    {
        BankAccount bnk = new BankAccount("ACC12345", 1000);
        Console.WriteLine($"Account Number: {bnk.AccountNumber}");
        Console.WriteLine($"Initial Balance: {bnk.Balance}");
        
        bnk.Withdraw(100);
        Console.WriteLine("Remaining Balance: " + bnk.Balance);
        
        
        
        
    }
}