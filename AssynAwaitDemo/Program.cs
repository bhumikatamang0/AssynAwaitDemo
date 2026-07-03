//Attribute and custom Attribute
using System.ComponentModel.Design.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets.Class, AllowMultiple =true)]
 class DeveloperAttribute : Attribute
{
    public string DeveloperName { get; set; }
    public string Version { get; set; }
    public DeveloperAttribute(string developerName)
    {
        DeveloperName = developerName;
    }

}
//Serialization
[Developer("Joe",Version="1.0") ]
class StudentProgram
{
    public string StudentName { get; set; }
    public int Marks { get; set; }

    public async Task GenerateReport()
    {
        Console.WriteLine("Generating report for " + StudentName);

        await Task.Delay(1000); //simulate some async work

        Console.WriteLine("Calculate Results.............");
        await Task.Delay(1000);

        Console.WriteLine("Saving REport......");
        await Task.Delay(1000);

        Console.WriteLine(".........REport.......");
        Console.WriteLine($"Student Name: {StudentName}");
        Console.WriteLine($"Marks : {Marks}");
        Console.WriteLine($"Result : {(Marks >= 50 ? "Pass" : "Fail" )}");

    }
}

class program
{
    public static async Task Main()
    {
        Console.WriteLine(".......Student Report.....");

        Type type = typeof(StudentProgram);

        DeveloperAttribute attribute = (DeveloperAttribute)Attribute.GetCustomAttribute(type, typeof(DeveloperAttribute));

        Console.WriteLine("Project Info");
        Console.WriteLine($"Developer: {attribute.DeveloperName}");
        Console.WriteLine($"Version:{attribute.Version}");

        StudentProgram student = new StudentProgram();

        Console.WriteLine("Enter Student Name:");
        student.StudentName = Console.ReadLine();

        Console.WriteLine("Enter Marks:");
        student.Marks= int.Parse(Console.ReadLine());

        await student.GenerateReport();
        Console.WriteLine("program completed");



        }
}


