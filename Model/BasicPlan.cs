namespace SubscriptionBillingSystem.Model;

public class BasicPlan : Subscription
{
    public decimal MonthlyRate { get; set; } = 9000;
}