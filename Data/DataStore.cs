using SubscriptionBillingSystem.Model;

namespace SubscriptionBillingSystem.Data;

public class DataStore
{
    public static List<Subscription> Subscriptions = new List<Subscription>
    {
        // Active (Basic)
        new BasicPlan
        {
            SubscriptionID = "SUB001",
            CustomerName = "Barakah",
            StartDate = DateTime.Now.AddMonths(-1),
            EndDate = DateTime.Now.AddMonths(1),
            Status = "Active",
        },
        new BasicPlan
        {
            SubscriptionID = "SUB002",
            CustomerName = "Olalekan",
            StartDate = DateTime.Now.AddMonths(-2),
            EndDate = DateTime.Now.AddDays(20),
            Status = "Active"
        },

        // Active (Premium)
        new PremiumPlan
        {
            SubscriptionID = "SUB003",
            CustomerName = "Damilare",
            StartDate = DateTime.Now.AddMonths(-1),
            EndDate = DateTime.Now.AddMonths(2),
            Status = "Active",
            SupportTier = "Gold",
            CloudStorageGB = 150
        },

        new PremiumPlan
        {
            SubscriptionID = "SUB004",
            CustomerName = "Daniel",
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddMonths(1),
            Status = "Active",
            SupportTier = "Silver",
            CloudStorageGB = 50
        },

        // Expired
        
        new BasicPlan
        {
            SubscriptionID = "SUB011",
            CustomerName = "Wes",
            StartDate = DateTime.Now.AddMonths(-3),
            EndDate = DateTime.Now.AddDays(-8),
            Status = "Expired"
        },

        new BasicPlan
        {
            SubscriptionID = "SUB005",
            CustomerName = "Pedro",
            StartDate = DateTime.Now.AddMonths(-4),
            EndDate = DateTime.Now.AddDays(-10),
            Status = "Expired"
        },

        new PremiumPlan
        {
            SubscriptionID = "SUB006",
            CustomerName = "Fathia",
            StartDate = DateTime.Now.AddMonths(-3),
            EndDate = DateTime.Now.AddDays(-2),
            Status = "Expired",
            SupportTier = "Gold",
            CloudStorageGB = 200
        },

        // Expiring Soon
        
        new BasicPlan
        {
            SubscriptionID = "SUB012",
            CustomerName = "Oluwatosin",
            StartDate = DateTime.Now.AddMonths(-2),
            EndDate = DateTime.Now.AddDays(11),
            Status = "Active"
        },

        new BasicPlan
        {
            SubscriptionID = "SUB007",
            CustomerName = "Natalie",
            StartDate = DateTime.Now.AddMonths(-1),
            EndDate = DateTime.Now.AddDays(7),
            Status = "Active"
        },

        new PremiumPlan
        {
            SubscriptionID = "SUB008",
            CustomerName = "Fatimah",
            StartDate = DateTime.Now.AddMonths(-2),
            EndDate = DateTime.Now.AddDays(15),
            Status = "Active",
            SupportTier = "Silver",
            CloudStorageGB = 300
        },

        // Pending Cancellation

        new BasicPlan
        {
            SubscriptionID = "SUB009",
            CustomerName = "Ibraheem",
            StartDate = DateTime.Now.AddMonths(-1),
            EndDate = DateTime.Now.AddMonths(1),
            Status = "Pending Cancellation"
        },

        new PremiumPlan
        {
            SubscriptionID = "SUB010",
            CustomerName = "Dave",
            StartDate = DateTime.Now.AddMonths(-2),
            EndDate = DateTime.Now.AddMonths(1),
            Status = "Pending Cancellation",
            SupportTier = "Silver",
            CloudStorageGB = 150
        }
    };
}