namespace Portfolio.Migrations
{
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<Portfolio.Models.PortfolioDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Portfolio.Models.PortfolioDbContext";
        }

        protected override void Seed(Portfolio.Models.PortfolioDbContext context)
        {
            // Seeding is handled by PortfolioDbInitializer (runs only on CreateDatabaseIfNotExists).
            // Add any idempotent data updates here when needed.
        }
    }
}
