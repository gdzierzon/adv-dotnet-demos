using System.Security.Cryptography;

namespace Playground;

// Step 2 needs a delegate type defining the method signature:
public delegate void Notify(Order order);

public class Program
{
    private static List<Order> orders;

    private static bool sendText = true;
    private static bool sendEmail = true;

    static Program()
    {
        var order1 = new Order() { OrderNumber = 42, Phone = "555-1234", Email = "bob@test.com" };
        var order2 = new Order() { OrderNumber = 43, Phone = "555-5678", Email = "alice@test.com" };

        orders = new List<Order> { order1, order2 };
    }


    // delegate
    public static Notify notify;


    public static void Main(string[] args)
    {
        WithoutDelegates();
    }

    public static void WithoutDelegates()
    {
        // 1. Calling the methods directly
        Console.WriteLine("--- 1. Direct Method Calls ---");

        foreach (var order in orders)
        {
            Console.WriteLine($"-- Order {order.OrderNumber} --");
            // we always log to file
            LogToFile(order);
            if (sendText) SendText(order);
            if (sendEmail) SendEmail(order);
            Console.WriteLine();
        }
    }

    public static void WithDelegates()
    {
        // 2. Using a custom delegate (point to any matching method)

        Console.WriteLine();
        foreach (var order in orders)
        {
            Console.WriteLine($"-- Order {order.OrderNumber} --");
            notify(order);
            Console.WriteLine();
        }

    }

    static void SendText(Order order)
    {
        Console.WriteLine($"Text ({order.Phone}): Order {order.OrderNumber} is ready");
    }

    static void SendEmail(Order order)
    {
        Console.WriteLine($"Email ({order.Email}): Order {order.OrderNumber} is ready");
    }

    static void LogToFile(Order order)
    {
        Console.WriteLine($"log (\"C:\\log.txt\"): Order {order.OrderNumber} is ready");
    }
}

