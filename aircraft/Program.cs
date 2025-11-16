namespace AirlineEFCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            Console.WriteLine("EF Core 9 setup is working!");
        }
    }
}
