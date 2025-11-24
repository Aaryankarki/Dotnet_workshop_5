namespace Task2;

public class Vehicle
{
    public String Brand;
    public int Speed;

    public void start()
    {
        Console.WriteLine("Vehicle starting...");
    }

    public void stop()
    {
        Console.WriteLine("Vehicle stopping...");
         
    }

    public Vehicle(String brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public  virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Speed: {Speed}");
        
    }
}