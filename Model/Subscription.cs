namespace SubscriptionBillingSystem.Model;

public class Subscription
{
    public string SubscriptionID { get; set; }
    public string CustomerName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }
}