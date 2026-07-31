using EFCoreTask2.Models;

namespace EFCoreTask2;

class Program
{
    public ProjectContext Context =new ProjectContext();
    public int LogInUserId = 0;

    void RegisterUser()
    {
        Console.WriteLine(" Register New User");


        Console.Write("Enter Name: ");
        string name = Console.ReadLine();


        Console.Write("Enter Email: ");
        string email = Console.ReadLine();

        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine();



        User user = new User
        { UserName = name,
            UserEmail = email,
             PhoneNo = phone };
        Context.Users.Add(user);
        Context.SaveChanges();


        Console.WriteLine("User registered successfully!");
        
    }

    void Login()
    {
        Console.WriteLine("\n===== Login =====");


        Console.Write("Enter User ID: ");
        int userId = int.Parse(Console.ReadLine());


        Console.Write("Enter Email: ");
        string email = Console.ReadLine();



        User user = Context.Users
            .FirstOrDefault(u => u.UserId == userId && u.UserEmail == email);



        if (user != null)
        {
            LogInUserId = user.UserId;

            Console.WriteLine($"Welcome {user.UserName}!");
        }
        else
        {
            Console.WriteLine("Invalid User ID or Email.");
        }
    }
    
    static void Main(string[] args)
    {
        
        

}
}