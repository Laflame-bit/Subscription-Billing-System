using SubscriptionBillingSystem.Admin;
using SubscriptionBillingSystem.Data;
using SubscriptionBillingSystem.Model;
using SubscriptionBillingSystem.Services;

namespace SubscriptionBillingSystem.UI;

public static class ConsoleApp
{
    static AdminService _admin = new AdminService();
    static SubscriptionService _service = new SubscriptionService();

    public static void Show()
    {
        while (true)
        {
            Console.WriteLine("\n==== ADMIN PANEL ====");
            Console.WriteLine("1. View All Subscribers");
            Console.WriteLine("2. Monthly Revenue");
            Console.WriteLine("3. Active Users");
            Console.WriteLine("4. Plan Popularity");
            Console.WriteLine("5. Retention Analysis");
            Console.WriteLine("6. Reset System");
            Console.WriteLine("7. Re-seed Data");
            Console.WriteLine("8. Create Subscription");
            Console.WriteLine("9. Upgrade to Premium");
            Console.WriteLine("10. Expired Subscriptions");
            Console.WriteLine("11. High Value Plans");
            Console.WriteLine("12. Average Revenue Per User");
            Console.WriteLine("13. Expiring Soon");
            Console.WriteLine("14. Exit");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    foreach (var s in _admin.GetAllSubscribers())
                        Console.WriteLine($"{s.SubscriptionID} - {s.CustomerName} - {s.Status}");
                    break;

                case "2":
                    Console.WriteLine($"Revenue: {_admin.GetMonthlyRevenue()}");
                    break;

                case "3":
                    Console.WriteLine($"Active Users: {_admin.GetActiveUsers()}");
                    break;

                case "4":
                    foreach (var p in _admin.GetPlanPopularity())
                        Console.WriteLine(p);
                    break;

                case "5":
                    foreach (var r in _admin.GetRetentionAnalysis())
                        Console.WriteLine(r);
                    break;

                case "6":
                    _admin.ResetSystem();
                    Console.WriteLine("System cleared!");
                    break;

                case "7":
                    _admin.ReseedData();
                    Console.WriteLine("Data restored!");
                    break;
                
                case "8" :
                    CreateSubscription();
                    break;
                
                case "9":
                    Upgrade();
                    break;

                case "10":
                    ShowExpired();
                    break;

                case "11":
                    ShowHighValue();
                    break;

                case "12":
                    ShowAverageRevenue();
                    break;

                case "13":
                    ShowExpiringSoon();
                    break;

                case "14":
                    return;
            }
        }
    }

    private static void CreateSubscription()
    {
        Console.WriteLine("Select Plan Type");
        Console.WriteLine("1. Basic ");
        Console.WriteLine("2. Premium");
        
        var choice = Console.ReadLine();
        
        Console.Write("Enter Customer Name: ");
        var customerName = Console.ReadLine();

        if (choice == "1")
        {
            var result = _service.AddBasic(customerName);

            Console.WriteLine(result
                ? "Basic subscription created "
                : "Failed  (check validation rules)");
        }
        else if (choice == "2")
        {
            Console.Write("Enter Support Tier: ");
            var tier = Console.ReadLine();

            Console.Write("Enter Storage (number only): ");
            var storageInput = Console.ReadLine(); 
            int storage = int.Parse(storageInput);

            var result = _service.AddPremium(customerName, tier, storage);

            Console.WriteLine(result
                ? "Premium subscription created "
                : "Failed  (check validation rules)");
        }
        else
        {
            Console.WriteLine("Invalid option");
        }
    }
    private static void Upgrade()
    {
        Console.Write("Enter Subscription ID: ");
        var id = Console.ReadLine();

        var result = _service.UpgradeToPremium(id);

        Console.WriteLine(result
            ? "Upgraded successfully"
            : "Upgrade failed");
    }
    private static void ShowExpired()
    {
        var expired = _admin.GetExpiredSubscriptions();

        Console.WriteLine("\n--- Expired Subscriptions ---");

        foreach (var s in expired)
            Console.WriteLine($"{s.SubscriptionID} - {s.CustomerName} - {s.Status}");
    }
    
    private static void ShowHighValue()
    {
        var plans = _admin.GetHighValuePlans();

        Console.WriteLine("\n--- High Value Plans ---");

        foreach (var s in plans)
            Console.WriteLine($"{s.SubscriptionID} - {s.CustomerName}");
    }
    
    private static void ShowAverageRevenue()
    {
        var avg = _admin.GetAverageRevenuePerUser();

        Console.WriteLine($"\nAverage Revenue Per User: {avg}");
    }
    
    
    private static void ShowExpiringSoon()
    {
        var subs = _admin.GetExpiringSoon();

        Console.WriteLine("\n--- Expiring Soon (Next 30 Days) ---");

        foreach (var s in subs)
            Console.WriteLine($"{s.SubscriptionID} - {s.CustomerName} - {s.EndDate}");
    }
    
    
}