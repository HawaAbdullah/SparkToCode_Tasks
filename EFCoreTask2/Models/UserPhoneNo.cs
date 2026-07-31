using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EFCoreTask2.Models;
[PrimaryKey(nameof(UserId),nameof(PhoneNo))]


public class UserPhoneNo

{
    
    
    
    
    public string UserId { get; set; }
    public User User { get; set; }
    
    public string PhoneNo { get; set; }
}