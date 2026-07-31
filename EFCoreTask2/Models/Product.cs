using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask2.Models;

public class Product
{
    [Key]
    public int ProductId { get; set; }
    public int ProductNumber { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    
    [ForeignKey("Category")]
    Category  Category { get; set; }
    public List<Order> Orders { get; set; }
}