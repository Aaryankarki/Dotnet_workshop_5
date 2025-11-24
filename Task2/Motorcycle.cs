namespace Task2;

public class Motorcycle:Vehicle
{
    public bool HasCarrier { get; set; }

    public Motorcycle(string brand, int speed, bool hasCarrier) : base(brand, speed)
    {
        this.HasCarrier = hasCarrier;
    }
    
    public override void  DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has carrier: {HasCarrier}");
    }
}