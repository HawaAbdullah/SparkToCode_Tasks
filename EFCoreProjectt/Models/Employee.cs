using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreProjectt.Models;

public class Employee
{
    [Key]
    public int EmployeeID { get; set; }
    public int EmpSsn { get; set; }
    public string EmpName { get; set; }
    public int EmpAge { get; set; }
    public double EmpSalary { get; set; }
    [ForeignKey("DeptEmp")]
    
    public int DeptID {  get;set; }
    
    public Department DeptEmp { get; set; }
    

}