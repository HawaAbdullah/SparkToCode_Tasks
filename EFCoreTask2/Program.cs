using EFCoreTask2.Models;

namespace EFCoreTask2;

class Program
{
    static ProjectContext context = new ProjectContext();
    static int LogInUserId = 0;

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
        context.Users.Add(user);
        context.SaveChanges();


        Console.WriteLine("User registered successfully!");
        
    }

    void Login()
    {
        Console.WriteLine("\n===== Login =====");


        Console.Write("Enter User ID: ");
        int userId = int.Parse(Console.ReadLine());


        Console.Write("Enter Email: ");
        string email = Console.ReadLine();



        User user = context.Users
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

    void AddCategory()
    {
        Console.WriteLine(" Add New Category ");


        Console.Write("Enter Category Name: ");
        string categoryName = Console.ReadLine();


        Console.Write("Enter Description: ");
        string description = Console.ReadLine();



        Category category = new Category
        {
            C_Name = categoryName,
            C_Description = description
        };


        context.Categories.Add(category);

        context.SaveChanges();


        Console.WriteLine("Category added successfully!");
    }

    void AddProduct()
    {
        Console.WriteLine(" Add New Product ");

        Console.Write("Enter Product Number: ");
        int productNumber = int.Parse(Console.ReadLine());


        Console.Write("Enter Product Name: ");
        string productName = Console.ReadLine();


        Console.Write("Enter Product Price: ");
        decimal productPrice = decimal.Parse(Console.ReadLine());


        Product product = new Product
        {
            ProductNumber = productNumber,
            ProductName = productName,
            ProductPrice = productPrice
        };


        context.Products.Add(product);

        context.SaveChanges();


        Console.WriteLine("Product added successfully!");
    }
    void ViewAllProducts()
    {
        Console.WriteLine(" All Products ");


        var products = context.Products.ToList();


        if (!products.Any())
        {
            Console.WriteLine("No products found.");
            return;
        }


        foreach (var product in products)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"Product ID: {product.ProductId}");
            Console.WriteLine($"Product Number: {product.ProductNumber}");
            Console.WriteLine($"Product Name: {product.ProductName}");
            Console.WriteLine($"Product Price: {product.ProductPrice}");
        }
    }
    void PlaceOrder()
    {
        if (LogInUserId == 0)
        {
            Console.WriteLine("Please login first.");
            return;
        }


        Console.WriteLine(" Place New Order ");


        var products = context.Products.ToList();


        if (!products.Any())
        {
            Console.WriteLine("No products available.");
            return;
        }


        Console.WriteLine("Available Products:");

        foreach (var product in products)
        {
            Console.WriteLine(
                $"{product.ProductId} - {product.ProductName} - {product.ProductPrice}"
            );
        }


        Console.Write("\nEnter Product ID: ");
        int productId = int.Parse(Console.ReadLine());


        Product selectedProduct = context.Products
            .FirstOrDefault(p => p.ProductId == productId);


        if (selectedProduct == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }



        Order order = new Order
        {
            OrderNumber = new Random().Next(1000,9999),
            OrderPrice = (double)selectedProduct.ProductPrice,
            ProductName = selectedProduct.ProductName,
            UserId = LogInUserId
        };


        order.Products = new List<Product>();

        order.Products.Add(selectedProduct);


        context.Orders.Add(order);

        context.SaveChanges();


        Console.WriteLine("Order placed successfully!");
    }
    
    void ViewMyOrders()
    {
        if (LogInUserId == 0)
        {
            Console.WriteLine("Please login first.");
            return;
        }


        Console.WriteLine("My Orders ");


        var orders = context.Orders
            .Where(o => o.UserId == LogInUserId)
            .ToList();


        if (!orders.Any())
        {
            Console.WriteLine("You don't have any orders.");
            return;
        }


        foreach (var order in orders)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"Order ID: {order.OrderId}");
            Console.WriteLine($"Order Number: {order.OrderNumber}");
            Console.WriteLine($"Product Name: {order.ProductName}");
            Console.WriteLine($"Order Price: {order.OrderPrice}");
        }
    }
    void ViewOrderDetails()
    {
        Console.WriteLine("\n===== Order Details =====");


        Console.Write("Enter Order ID: ");
        int orderId = int.Parse(Console.ReadLine());


        Order order = context.Orders
            .FirstOrDefault(o => o.OrderId == orderId);


        if (order == null)
        {
            Console.WriteLine("Order not found.");
            return;
        }


        Console.WriteLine("----------------------");
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Order Number: {order.OrderNumber}");
        Console.WriteLine($"Product Name: {order.ProductName}");
        Console.WriteLine($"Order Price: {order.OrderPrice}");
        Console.WriteLine($"User ID: {order.UserId}");



        if (order.Review != null)
        {
            Console.WriteLine("\nReview:");
            Console.WriteLine($"Review ID: {order.Review.R_Id}");
            Console.WriteLine($"Product ID: {order.Review.R_ProductId}");
        }
        else
        {
            Console.WriteLine("\nNo review available for this order.");
        }
    }
    void AddReview()
    {
        if (LogInUserId == 0)
        {
            Console.WriteLine("Please login first.");
            return;
        }


        Console.WriteLine("\n===== Add Review =====");


        Console.Write("Enter Order ID: ");
        int orderId = int.Parse(Console.ReadLine());


        Order order = context.Orders
            .FirstOrDefault(o => o.OrderId == orderId && o.UserId == LogInUserId);


        if (order == null)
        {
            Console.WriteLine("Order not found or it does not belong to you.");
            return;
        }



        Console.Write("Enter Product ID: ");
        int productId = int.Parse(Console.ReadLine());


        Review review = new Review
        {
            R_ProductId = productId
        };


        context.Reviews.Add(review);

        context.SaveChanges();



        order.ReviewId = review.R_Id;

        context.SaveChanges();


        Console.WriteLine("Review added successfully!");
    }
    void ViewReviewsForProduct()
    {
        Console.WriteLine("\n===== View Reviews For Product =====");


        Console.Write("Enter Product ID: ");
        int productId = int.Parse(Console.ReadLine());


        var reviews = context.Reviews
            .Where(r => r.R_ProductId == productId)
            .ToList();


        if (!reviews.Any())
        {
            Console.WriteLine("No reviews found for this product.");
            return;
        }


        foreach (var review in reviews)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"Review ID: {review.R_Id}");
            Console.WriteLine($"Product ID: {review.R_ProductId}");
        }
    }
    void Logout()
    {
        LogInUserId = 0;

        Console.WriteLine("Logged out successfully.");
    }
    static void Main(string[] args)
    {
        Program app = new Program();

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== E-Commerce App =====");
            Console.WriteLine("1. Register User");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Add Category");
            Console.WriteLine("4. Add Product");
            Console.WriteLine("5. View Products");
            Console.WriteLine("6. Place Order");
            Console.WriteLine("7. View My Orders");
            Console.WriteLine("8. View Order Details");
            Console.WriteLine("9. Add Review");
            Console.WriteLine("10. View Reviews");
            Console.WriteLine("11. Logout");
            Console.WriteLine("0. Exit");


            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine());


            switch(choice)
            {
                case 1:
                    app.RegisterUser();
                    break;

                case 2:
                    app.Login();
                    break;

                case 3:
                    app.AddCategory();
                    break;

                case 4:
                    app.AddProduct();
                    break;

                case 5:
                    app.ViewAllProducts();
                    break;

                case 6:
                    app.PlaceOrder();
                    break;

                case 7:
                    app.ViewMyOrders();
                    break;

                case 8:
                    app.ViewOrderDetails();
                    break;

                case 9:
                    app.AddReview();
                    break;

                case 10:
                    app.ViewReviewsForProduct();
                    break;

                case 11:
                    app.Logout();
                    break;

                case 0:
                    exit = true;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
        }}