namespace Portfolio.Migrations
{
    using System.Data.Entity.Migrations;

    /// <summary>
    /// Baseline migration — represents the schema that already exists on the production DB.
    /// Up() / Down() are intentionally empty so EF marks this migration as applied
    /// without touching the existing tables.
    ///
    /// HOW TO USE ON AN EXISTING DATABASE:
    ///   Run once in Package Manager Console:
    ///   Update-Database -TargetMigration InitialCreate
    ///   (This writes a row to __MigrationHistory without running any DDL.)
    ///
    /// For a brand-new database, all tables are created by PortfolioDbInitializer
    /// (CreateDatabaseIfNotExists), then this migration is marked applied automatically.
    ///
    /// Future schema changes: Add-Migration &lt;Name&gt; → Update-Database
    /// </summary>
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            // Intentionally empty — schema already exists on production DB.
        }

        public override void Down()
        {
            // Intentionally empty.
        }
    }
}
