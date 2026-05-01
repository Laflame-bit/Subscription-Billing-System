using SubscriptionBillingSystem.Data;
using SubscriptionBillingSystem.Model;

namespace SubscriptionBillingSystem.Admin;

public class AdminService
{
    // VIEW ALL SUBSCRIBERS
    public List<Subscription> GetAllSubscribers()
    {
        return DataStore.Subscriptions;
    }
    
    // MONTHLY REVENUE
    public decimal GetMonthlyRevenue()
    {
        return DataStore.Subscriptions.Where(s => s.Status == "Active").Sum(s =>
        {
            if (s is BasicPlan)
                return 9000m;

            if (s is PremiumPlan p)
                return 18000m + (p.CloudStorageGB * 100m);
            return 0m;
        });
    }
    
    // GETTING EXPIRED SUBSCRIPTIONS
    
    public List<Subscription> GetExpiredSubscriptions()
    {
        return DataStore.Subscriptions
            .Where(s => s.Status == "Expired")
            .ToList();
    }
    
    //GETTING HIGH VALUE PLANS 
    
    public List<Subscription> GetHighValuePlans()
    {
        return DataStore.Subscriptions
            .Where(s => s is PremiumPlan)
            .ToList();
    }
    
    // EXPIRING SOON
    public List<Subscription> GetExpiringSoon()
    {
        return DataStore.Subscriptions
            .Where(s => s.EndDate <= DateTime.Now.AddDays(30) && s.Status == "Active")
            .ToList();
    }
    
    
    //ACTIVE USERS COUNT 
    public int GetActiveUsers()
    {
        return DataStore.Subscriptions
            .Count(s => s.Status == "Active");
    }
    
    
    // GETTING AVERAGE PER USER
    
    
    public decimal GetAverageRevenuePerUser()
    {
        var activeSubs = DataStore.Subscriptions
            .Where(s => s.Status == "Active")
            .ToList();

        if (!activeSubs.Any())
            return 0m;

        var totalRevenue = activeSubs.Sum(s =>
        {
            if (s is BasicPlan) return 9000m;

            if (s is PremiumPlan p)
                return 18000m + (p.CloudStorageGB * 100m);

            return 0m;
        });

        return totalRevenue / activeSubs.Count;
    }
    // PLAN POPULARITY
    public List<object> GetPlanPopularity()
    {
        return DataStore.Subscriptions
            .GroupBy(s => s.GetType().Name)
            .Select(g => new
            {
                Plan = g.Key,
                Count = g.Count()
            })
            .ToList<object>();
    }
    
    // RETENTION ANALYSIS
    
    public List<object> GetRetentionAnalysis()
    {
        return DataStore.Subscriptions
            .GroupBy(s => s.Status)
            .Select(g => new
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToList<object>();
    }
    
    // RESET SYSTEM
    public void ResetSystem()
    {
        DataStore.Subscriptions.Clear();
    }
    
    //  RESEED DATA
    public void ReseedData()
    {
        DataStore.Subscriptions.Clear();

        DataStore.Subscriptions.AddRange(new List<Subscription>
        {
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
        });
    }
}
