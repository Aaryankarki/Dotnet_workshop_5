namespace Task5;

public class Car:Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("StartEngine");
    }

    public override void StopEngine()
    {
        Console.WriteLine("StopEngine");
    }
}