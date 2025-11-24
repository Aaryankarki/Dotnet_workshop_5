namespace Task3;

public class Printer
{
    public void print(string message)
    {
        Console.WriteLine($"Message: {message}");
    }

    public void print(int number)
    {
        Console.WriteLine($"Number:{ number}");
    }
    public void print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Message{i+1}: {message}");
        }
    }
    
}