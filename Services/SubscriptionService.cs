using System.Data;
using SubscriptionBillingSystem.Data;
using SubscriptionBillingSystem.Model;

namespace SubscriptionBillingSystem.Services;

public class SubscriptionService
{
    // VIEW ALL
    public List<Subscription> GetAll()
    {
        return DataStore.Subscriptions;
    }
    
    // GET BY ID
    public Subscription GetById(string id) 
    {
        return DataStore.Subscriptions.FirstOrDefault(s => s.SubscriptionID == id);
    }
    
    // CREATE (Registering new Subscription)

    public bool AddBasic(string customerName)
    {
        var newId = "SUB" + (DataStore.Subscriptions.Count + 1).ToString("D3");

        var sub = new BasicPlan
        {
            SubscriptionID = newId,
            CustomerName = customerName,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddMonths(1),
            Status = "Active"
        };

        DataStore.Subscriptions.Add(sub);
        return true;
    }

    public bool AddPremium(string customerName, string supportTier, int storage)
    {
        var newId = "SUB" + (DataStore.Subscriptions.Count + 1).ToString("D3");

        var sub = new PremiumPlan
        {
            SubscriptionID = newId,
            CustomerName = customerName,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddMonths(1),
            Status = "Active",
            SupportTier = supportTier,
            CloudStorageGB = storage
        };

        DataStore.Subscriptions.Add(sub);
        return true;
    }


    // UPGRADE (Basic---Premium)
    public bool UpgradeToPremium(string id)
    {
        var sub = DataStore.Subscriptions.FirstOrDefault(s => s.SubscriptionID == id);
        if (sub == null) return false;

        if (sub.Status == "Expired") return false;

        if (sub is PremiumPlan) return false;

        var upgraded = new PremiumPlan()
        {
            SubscriptionID = sub.SubscriptionID,
            CustomerName = sub.CustomerName,
            StartDate = sub.StartDate,
            EndDate = sub.EndDate,
            Status = sub.Status,
            SupportTier = "Gold",
            CloudStorageGB = 50
        };

        DataStore.Subscriptions.Remove(sub);
        DataStore.Subscriptions.Add(upgraded);
        
        return true; 
    }
    
    // Cancel --- Ending the Billing Cycle
    public bool Cancel(string id)
    {
        var sub = GetById(id);
        
        if (sub == null) return  false;

        sub.Status = "Pending Cancellation";
        return true;
    }
    
    // RENEW---- Extending Subscription

    public bool Renew(string id)
    {
        var sub = GetById(id);

        if (sub == null) return false;

        sub.EndDate = sub.EndDate.AddMonths(1);
        sub.Status = "Active";
        return true;
    }
    
    // DELETE 

    public bool Delete(string id)
    {
        var sub = GetById(id);
        
        if (sub == null) return false;
        
        DataStore.Subscriptions.Remove(sub);
        return true;
    }
    
    // MONTHLY REVENUE

    public decimal GetMonthlyRevenue()
    {
        return DataStore.Subscriptions.Where(s => s.Status == "Active").Sum(s =>
        {
            if (s is BasicPlan) return 9000;
            if (s is PremiumPlan p) return 18000 + (p.CloudStorageGB * 100);
            return 0;
        });
    }
    
    // ACTIVE SUBSCRIPTION

    public List<Subscription> GetSubscriptions()
    {
        return DataStore.Subscriptions.Where(s => s.EndDate > DateTime.Now && s.Status == "Active").ToList();
    }
    
    // EXPIRED PLANS
    
    public List<Subscription> GetExpiredSubscriptions()
    {
        return GetSubscriptions().Where(s => s.EndDate < DateTime.Now).ToList();
    }
    
    // PLAN DISTRIBUTION

    public List<object> GetPlanDistribution()
    {
        return DataStore.Subscriptions.GroupBy(s => s.GetType().Name).Select(g => new
            {
                Plan = g.Key,
                Count = g.Count()
            })
            .ToList<object>();
    }
    
    // CUSTOMER GROUPING

    public List<object> GroupByCustomer()
    {
        return DataStore.Subscriptions.GroupBy(s => s.CustomerName).Select(g => new
        {
            Customer = g.Key,
            TotalSubscriptions = g.Count()
        })
            .ToList<object>();
    }
    
    // HIGH VALUE TIERS

    public List<Subscription> GetHighValuePlans()
    {
        return DataStore.Subscriptions.Where(s => s is PremiumPlan && s.Status == "Active").ToList();
    }
    
    // AVERAGE REVENUE PER USER

    public decimal GetAverageRevenuePerUser()
    {
        return DataStore.Subscriptions.Average(s =>
        {
            if (s is BasicPlan) return 9000;
            if (s is PremiumPlan p) return 18000 + (p.CloudStorageGB * 100);
            return 0m;
        });
    }
    
    // EXPIRING SOON --- within 30 days

    public List<Subscription> GetExpiringSoon()
    {
        return DataStore.Subscriptions.Where(s => s.EndDate > DateTime.Now && s.EndDate <= DateTime.Now.AddDays(30)).ToList();
    }
}