using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask2.Models;

public class Order
{
    public int OrderId { get; set; }
    public int OrderNumber { get; set; }
    public double OrderPrice { get; set; }
    public string ProductName { get; set; }
    
    public List<Product> Products { get; set; }
    
    [ForeignKey("User")]
    public User User { get; set; }
    
    [ForeignKey("Review")]
    public Review Review { get; set; }
}