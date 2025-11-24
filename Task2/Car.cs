namespace Task2;

public class Car:Vehicle
{
    public int Seats { get; set; }

    public Car(string brand,int speed,int seat) : base( brand,  speed)
    {
        Seats = seat;
        
    }

   public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seat: {Seats}");
    }
    
}