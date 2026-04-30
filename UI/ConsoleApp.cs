using SubscriptionBillingSystem.Admin;

namespace SubscriptionBillingSystem.UI;

public static class ConsoleApp
{
    static AdminService _admin = new AdminService();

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
            Console.WriteLine("8. Exit");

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

                case "8":
                    return;
            }
        }
    }
}