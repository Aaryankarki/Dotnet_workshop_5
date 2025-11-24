namespace Task4;

class Program
{
    static void Main(string[] args)
    { 
        Console.WriteLine("------------------");
       EnglishTeacher englishTeacher = new EnglishTeacher();
       englishTeacher.Name = "Aaryan Karki";
       englishTeacher.Teaching();
       englishTeacher.SalaryInfo();
       
       Console.WriteLine("------------------");
       
       NepaliTeacher nepaliTeacher = new NepaliTeacher();
       nepaliTeacher.Name = "Pratyush Thapa";
       nepaliTeacher.Teaching();
       nepaliTeacher.SalaryInfo();
       
    }
}