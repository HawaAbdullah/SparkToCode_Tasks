using System.ComponentModel.DataAnnotations;

namespace EFCoreTask2.Models;

public class Category
{
    [Key]
    public int C_Id { get; set; }
    
    public string C_Name { get;set; }
    public string C_Description { get;set; }
    
    
    public List<Product> Products { get; set; }
    
}