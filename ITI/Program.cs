using ITI.Columns;

namespace ITI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext_ITI();
            Console.WriteLine("DbContext for ITI project is ready!");

        }
    }
}
