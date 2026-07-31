using System.ComponentModel.DataAnnotations;

namespace EFCoreProjectt.Models;

public class Department
{
    [Key]
    public int DeptID {  get;set; }
    public string DeptName { get; set; }
    public int DeptNumber { get; set; }
    
    public List<Employee> Employees { get; set; }
}