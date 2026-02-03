using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Interface
public interface IMessageService
{
    void SendMessage(string message);
}

// Implementation
public class EmailService : IMessageService
{
    public void SendMessage(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}

public class SmsService : IMessageService
{
    public void SendMessage(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}

// Service that uses dependency injection
public class NotificationService
{
    private readonly IMessageService _messageService;

    public NotificationService(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public void Notify(string message)
    {
        _messageService.SendMessage(message);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Dependency Injection Examples ===\n");

        // Create service collection
        var services = new ServiceCollection();

        // Register services with different lifetimes
        services.AddSingleton<IMessageService, EmailService>();
        services.AddTransient<NotificationService>();

        // Build service provider
        var serviceProvider = services.BuildServiceProvider();

        // Resolve and use services
        var notificationService = serviceProvider.GetRequiredService<NotificationService>();
        notificationService.Notify("Hello from DI!");

        // Demonstrate scoped lifetime
        Console.WriteLine("\nScoped Lifetime Example:");
        services.Clear();
        services.AddScoped<IMessageService, SmsService>();
        services.AddScoped<NotificationService>();
        
        var scopedProvider = services.BuildServiceProvider();
        using (var scope = scopedProvider.CreateScope())
        {
            var service1 = scope.ServiceProvider.GetRequiredService<NotificationService>();
            var service2 = scope.ServiceProvider.GetRequiredService<NotificationService>();
            Console.WriteLine($"Same instance in scope: {service1 == service2}");
        }
    }
}
