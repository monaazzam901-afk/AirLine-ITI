using aircraft.DataBaseContext;
using AirlineEFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineEFCore
{
    public class AppDbContext : DbContext
    {
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmpQualifications> EmpQualifications { get; set; }
        public DbSet<AirlinePhones> AirlinePhones { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AircraftRoutes> AircraftRoutes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=AirlineDB;Trusted_Connection=True;");
        }
    }
}
