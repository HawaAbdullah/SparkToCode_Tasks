using EFCoreProjectt.Models;

namespace EFCoreProjectt;

public class Program
{
    static void Main(string[] args)
    {
        ProjectContext context = new ProjectContext();
        //add employee

        Employee e1 = new Employee();
        Console.WriteLine("Register user ");
        Console.WriteLine("Enter your name: ");
        e1.EmpName = Console.ReadLine();

        Console.WriteLine("Enter your age: ");
        e1.EmpAge = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter your salary: ");
        e1.EmpSalary = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter your SSN: ");
        e1.EmpSsn = int.Parse(Console.ReadLine());

        context.employees.Add(e1);
        context.SaveChanges();
        
        
        //Delete employee
        
        

        Console.WriteLine("Enter employee ID: ");
        int id = int.Parse(Console.ReadLine());
        Employee employee = context.employees.Find(id);
        if (employee == null)
        {
            Console.WriteLine("Employee not found");
        }
        else
        {
            context.employees.Remove(employee);
            context.SaveChanges();
        }
        
        
        
       
        
        

    }
}