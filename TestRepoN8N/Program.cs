// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("This is a test repository for n8n.");
Console.WriteLine(CalculateDiscount(1000, true, true));
 decimal CalculateDiscount(
    decimal orderAmount,
    bool isPremiumUser,
    bool isFestivalSeason)
{
    if (orderAmount <= 0)
    {
        return 0;
    }
    else if (isPremiumUser)
    {
        if (isFestivalSeason)
        {
            return orderAmount * 0.25m; // 25% discount
        }
        else
        {
            return orderAmount * 0.15m; // 15% discount
        }
    }
    else
    {
        if (isFestivalSeason)
        {
            return orderAmount * 0.10m; // 10% discount
        }
        else
        {
            return orderAmount * 0.05m; // 5% discount
        }
    }
}




