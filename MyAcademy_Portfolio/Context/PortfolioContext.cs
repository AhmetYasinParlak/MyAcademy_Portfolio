using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Context
{
    public class PortfolioContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Yasin\\SQLEXPRESS01;Database=PortfolioDbNight;integrated security=true;trust server certificate=true;");
        }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<HeroSection> HeroSections { get; set; }
    }
}
