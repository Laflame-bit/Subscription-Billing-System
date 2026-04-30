namespace SubscriptionBillingSystem.Model;

public class PremiumPlan : Subscription
{
    public string SupportTier { get; set; }
    public int CloudStorageGB { get; set; }
    public decimal MonthlyRate { get; set; } = 18000;
}