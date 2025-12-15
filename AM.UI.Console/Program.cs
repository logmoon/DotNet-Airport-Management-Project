using AM.ApplicationCore.Domain;
using AM.Infrastructure;

public static class Program
{
    public static void Main(string[] args)
    {
        AMContext context = new AMContext();
        context.Flights.Add(TestData.Flight1);
        context.SaveChanges();
        Console.WriteLine(context.Flights.First());
    }
}
