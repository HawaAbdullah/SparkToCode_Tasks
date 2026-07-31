using System.ComponentModel.DataAnnotations;

namespace EFCoreTask2.Models;

public class Review
{
    [Key]
    public int R_Id { get; set; }
    public int R_ProductId { get; set; }
}