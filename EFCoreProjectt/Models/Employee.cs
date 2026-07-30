using System.ComponentModel.DataAnnotations;

namespace EFCoreProjectt.Models;

public class Employee
{
    [Key]
    public int EmployeeID { get; set; }
    public int EmpSsn { get; set; }
    public string EmpName { get; set; }
    public int EmpAge { get; set; }
    public double EmpSalary { get; set; }
    

}