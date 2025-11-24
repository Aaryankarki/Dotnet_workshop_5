namespace Task6;

public class ElectronicsStore
{
    private List<ElectronicDevice> _devices = new List<ElectronicDevice>();

    public void AddElectronicDevice(ElectronicDevice device)
    {
        _devices.Add(device);
        Console.WriteLine($"{device.Brand} added to store.");
        Console.WriteLine($"{device.Price} added to store.");
    }

    public void RemoveElectronicDevice(ElectronicDevice device)
    {
        _devices.Remove(device);
        Console.WriteLine($"{device.Brand} removed from store.");
        Console.WriteLine($"{device.Price} removed from store.");
    }

    public void  ShowAllDeviceDetails()
    {
        foreach (var device in _devices)
        {
            device.showInfo();
            if (device is Laptop laptop)
            {
                laptop.LaptopSpecificFeature();
            }
            else if (device is Smartphone phone)
            {
                phone.SmartphoneSpecificFeature();
            }
            Console.WriteLine("--------------------------");
        }
        
     
    }
}