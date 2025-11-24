namespace Task6;

public abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public string Brand
    {
        get => brand;
        set => brand = value;
    }

    public double Price
    {
        get => price;
        set
        {
            if (value >= 0)
            {
                price = value;
            }
            else
            {
                throw new ArgumentException("Price cannot be negative");
            }
            
          
        }
      
    }
    public ElectronicDevice(string brand,double price){
        this.Brand = brand;
        this.Price = price;
        
    }

    public abstract void showInfo();



}