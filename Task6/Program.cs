namespace Task6;

class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop myLaptop = new Laptop("Dell",190000);
        Smartphone myPhone = new Smartphone("Samsung",1000000);

        store.AddElectronicDevice(myLaptop); // prints: Dell added to store.
        store.AddElectronicDevice(myPhone); // prints: Samsung added to store.

        store.ShowAllDeviceDetails();
    }
}