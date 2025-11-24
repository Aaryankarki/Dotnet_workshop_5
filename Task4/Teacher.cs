namespace Task4;

public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }
    public void SalaryInfo()
    {
        Console.WriteLine("Salary: 50000");
    }
}