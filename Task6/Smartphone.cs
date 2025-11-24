namespace Task6;

public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price)
        : base(brand, price)
    {
    }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is enabled");
    }
    public void SmartphoneSpecificFeature()
    {
        Console.WriteLine("Smartphone can make calls and browse internet.");
    }
    public override void showInfo()
    {
        Console.WriteLine($"Smartphone Brand: {Brand}");
        Console.WriteLine($"Smartphone Price: ${Price}");
    }
}