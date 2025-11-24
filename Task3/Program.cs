namespace Task3;

class Program
{
    static void Main(string[] args)
    {
        Printer printer = new Printer();
        printer.print("Hello, World!");

       
        printer.print(123);

       
        printer.print("Repeat this message", 3);
    }
}
