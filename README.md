Subscription Billing System:

Overview-

This is a console application built with C#. The system is used to manage customer subscriptions, including creating plans, upgrading, and viewing analytics like revenue and active users.

Inheritance Design-

I used inheritance to structure the different subscription types. There is a base class called "Subscription" which contains the common properties such as SubscriptionId, CustomerName, StartDate, EndDate, and Status.

Then I created two derived classes:

- BasicPlan
- PremiumPlan

The PremiumPlan has additional properties like SupportTier and CloudStorageGB. This approach helps to avoid repeating code and makes it easier to manage different plan types.

LINQ Usage-

LINQ was used throughout the project to handle data operations instead of using loops. For example, I used LINQ to:

- Filter active and expired subscriptions
- Calculate total monthly revenue
- Count active users
- Group subscriptions by plan type
- Find subscriptions that are expiring soon
- Calculate average revenue per user

Using LINQ made the code cleaner and easier to read.

Admin Functionality-

The system includes an admin panel where different operations can be performed. These include:

- Viewing all subscribers
- Checking monthly revenue
- Viewing active users
- Seeing plan distribution and retention analysis
- Resetting the system
- Re-seeding the data

The admin panel also allows creating new subscriptions and upgrading plans, while the main logic is handled in the service layer.

Conclusion

This project helped me understand how to apply inheritance, LINQ, and separation of concerns in a practical way. It also shows how a simple subscription system can be structured in a clean and organized manner.

