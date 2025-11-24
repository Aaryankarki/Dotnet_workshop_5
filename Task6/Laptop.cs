namespace Task6;

public class Laptop:ElectronicDevice
{
    public Laptop(string brand, double price):base(brand, price)
    {
 
        
    }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now ON");
    }
    public void LaptopSpecificFeature()
    {
        Console.WriteLine("Laptop can run heavy software.");
    }

    public override void showInfo()
    {
        Console.WriteLine("Laptop is now ON");
        Console.WriteLine($"Laptop Brand: {Brand}");
        Console.WriteLine($"Laptop Price: ${Price}");
    }
}