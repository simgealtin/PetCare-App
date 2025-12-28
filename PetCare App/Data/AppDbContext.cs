using Microsoft.EntityFrameworkCore;
using PetCare_App.Models;

namespace PetCare_App.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
            Database.EnsureCreated();
        }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Vaccine> Vaccines { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<VetContact> VetContacts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            string path = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "petcare.db");

            
            optionsBuilder.UseSqlite($"Data Source= petcare_v3.db");
        }
    }
}