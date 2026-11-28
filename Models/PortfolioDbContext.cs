using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace Portfolio.Models
{
    public class PortfolioDbContext : DbContext
    {
        public PortfolioDbContext() : base("name=PortfolioDbContext") { }

        public DbSet<ProfileSettings> ProfileSettings { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnModelCreating(DbModelBuilder mb)
        {
            // keep table names = DbSet names
            mb.Entity<ProfileSettings>().Property(x => x.UpdatedAt).HasColumnType("datetime2");
            mb.Entity<Project>().Property(x => x.CreatedAt).HasColumnType("datetime2");
            mb.Entity<ContactMessage>().Property(x => x.CreatedAt).HasColumnType("datetime2");
            mb.Entity<AdminUser>().Property(x => x.LastLogin).HasColumnType("datetime2");
            base.OnModelCreating(mb);
        }
    }
}