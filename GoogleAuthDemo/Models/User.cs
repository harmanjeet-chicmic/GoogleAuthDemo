using Microsoft.VisualBasic;

namespace GoogleAuthDemo.Models;

public class User
{
   public int Id {get;set;}
   public string GoogleId {get;set;} = null!;
   public string Email {get;set;} = null!;
   public string FullName {get;set;}= null!;
   public string? ProfilePicture {get;set;}
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
