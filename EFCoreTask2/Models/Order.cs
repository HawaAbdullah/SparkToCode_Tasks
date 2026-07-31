using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask2.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }
    public int OrderNumber { get; set; }
    public double OrderPrice { get; set; }
    public string ProductName { get; set; }
    
    public List<Product> Products { get; set; }
    
    [ForeignKey("User")]
    public int UserId { get; set; }
    public User User { get; set; }
    
    
    [ForeignKey("Review")]
    public int ReviewId { get; set; }
    public Review Review { get; set; }
    
}