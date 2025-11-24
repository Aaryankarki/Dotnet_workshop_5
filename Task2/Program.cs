namespace Task2;

class Program
{
    static void Main(string[] args)
    {
        Car c1 = new Car("honda",180,4);
        c1.start();
        c1.DisplayInfo();
        c1.stop();


        Motorcycle m1 = new Motorcycle("ktm",180,true);
        m1.start();
        m1.DisplayInfo();
        m1.stop();





    }
}