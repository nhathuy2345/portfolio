using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using Portfolio.Helpers;

namespace Portfolio.Models
{
    public class PortfolioDbInitializer : CreateDatabaseIfNotExists<PortfolioDbContext>
    {
        protected override void Seed(PortfolioDbContext ctx)
        {
            ApplySqlDefaults(ctx);   // makes the DB "Edit Top 200 Rows"-friendly in SSMS
            SeedProfile(ctx);
            SeedSkills(ctx);
            SeedProjects(ctx);
            SeedExperiences(ctx);
            SeedAdmin(ctx);
            ctx.SaveChanges();
        }

        // ---------------------------------------------------------------- defaults
        private static void ApplySqlDefaults(PortfolioDbContext ctx)
        {
            const string sql = @"
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_ProfileSettings_AvailabilityStatus')
    ALTER TABLE dbo.ProfileSettings ADD CONSTRAINT DF_ProfileSettings_AvailabilityStatus DEFAULT (1) FOR AvailabilityStatus;
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_ProfileSettings_UpdatedAt')
    ALTER TABLE dbo.ProfileSettings ADD CONSTRAINT DF_ProfileSettings_UpdatedAt DEFAULT (GETDATE()) FOR UpdatedAt;

IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_Projects_IsFeatured')
    ALTER TABLE dbo.Projects ADD CONSTRAINT DF_Projects_IsFeatured DEFAULT (0) FOR IsFeatured;
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_Projects_DisplayOrder')
    ALTER TABLE dbo.Projects ADD CONSTRAINT DF_Projects_DisplayOrder DEFAULT (0) FOR DisplayOrder;
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_Projects_CreatedAt')
    ALTER TABLE dbo.Projects ADD CONSTRAINT DF_Projects_CreatedAt DEFAULT (GETDATE()) FOR CreatedAt;

IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_Skills_IsVisible')
    ALTER TABLE dbo.Skills ADD CONSTRAINT DF_Skills_IsVisible DEFAULT (1) FOR IsVisible;
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_Skills_DisplayOrder')
    ALTER TABLE dbo.Skills ADD CONSTRAINT DF_Skills_DisplayOrder DEFAULT (0) FOR DisplayOrder;

IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_Experiences_DisplayOrder')
    ALTER TABLE dbo.Experiences ADD CONSTRAINT DF_Experiences_DisplayOrder DEFAULT (0) FOR DisplayOrder;

IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_ContactMessages_IsRead')
    ALTER TABLE dbo.ContactMessages ADD CONSTRAINT DF_ContactMessages_IsRead DEFAULT (0) FOR IsRead;
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name='DF_ContactMessages_CreatedAt')
    ALTER TABLE dbo.ContactMessages ADD CONSTRAINT DF_ContactMessages_CreatedAt DEFAULT (GETDATE()) FOR CreatedAt;
";
            ctx.Database.ExecuteSqlCommand(sql);
        }

        // ---------------------------------------------------------------- profile
        private static void SeedProfile(PortfolioDbContext ctx)
        {
            if (ctx.ProfileSettings.Any()) return;

            ctx.ProfileSettings.Add(new ProfileSettings
            {
                FullName = "Nguyễn Đình Nhật Huy",
                Headline = "Full-Stack .NET & Software Developer",
                Bio = "I build production-grade web systems with ASP.NET MVC, Entity Framework and SQL Server — "
                                   + "obsessing over clean data models and interfaces that feel effortless. "
                                   + "Currently focused on scalable .NET architectures and pragmatic, dark-mode-first UI.",
                Location = "Ho Chi Minh City, Vietnam",
                AvailabilityStatus = true,
                StatusText = "Open to full-time & contract roles",
                Email = "nhatthuy.dev@gmail.com",
                GithubUrl = "https://github.com/nhatthuy-dev",
                LinkedinUrl = "https://linkedin.com/in/nhatthuy-dev",
                UpdatedAt = DateTime.Now
            });
        }

        // ----------------------------------------------------------------- skills
        private static void SeedSkills(PortfolioDbContext ctx)
        {
            if (ctx.Skills.Any()) return;

            var order = 0;
            Action<string, string> add = (name, cat) =>
                ctx.Skills.Add(new Skill { Name = name, Category = cat, DisplayOrder = order++, IsVisible = true });

            add("C#", "Backend");
            add("ASP.NET MVC 5", "Backend");
            add("Entity Framework 6", "Backend");
            add("Web API", "Backend");
            add("SQL Server", "Database");
            add("T-SQL / SSMS", "Database");
            add("HTML5", "Frontend");
            add("CSS3", "Frontend");
            add("Tailwind CSS", "Frontend");
            add("JavaScript (ES6+)", "Frontend");
            add("Git & GitHub", "Tools");
            add("Visual Studio", "Tools");
        }

        // --------------------------------------------------------------- projects
        private static void SeedProjects(PortfolioDbContext ctx)
        {
            if (ctx.Projects.Any()) return;

            ctx.Projects.AddRange(new[]
            {
                new Project
                {
                    Title              = "SpringFlower — ASP.NET MVC 5 E-Commerce Platform",
                    Slug               = "springflower-ecommerce",
                    ShortDescription   = "Full-stack flower commerce platform with catalog, cart, checkout, order tracking and an admin back-office. Built on a normalized SQL Server schema with EF6 Code First.",
                    TechStack          = "C#, ASP.NET MVC 5, Entity Framework 6, SQL Server, Tailwind CSS, JavaScript",
                    LiveDemoUrl        = "https://springflower.demo.nhatthuy.dev",
                    GithubUrl          = "https://github.com/nhatthuy-dev/springflower",
                    IsFeatured         = true,
                    DisplayOrder       = 1,
                    CreatedAt          = DateTime.Now.AddMonths(-4)
                },
                new Project
                {
                    Title              = "InventorySync — Warehouse API",
                    Slug               = "inventory-sync-api",
                    ShortDescription   = "RESTful inventory service with role-based access, optimistic concurrency and scheduled reconciliation jobs.",
                    TechStack          = "C#, Web API 2, EF6, SQL Server, Serilog",
                    GithubUrl          = "https://github.com/nhatthuy-dev/inventorysync",
                    IsFeatured         = false,
                    DisplayOrder       = 2,
                    CreatedAt          = DateTime.Now.AddMonths(-8)
                },
                new Project
                {
                    Title              = "DevMetrics — Engineering Dashboard",
                    Slug               = "devmetrics",
                    ShortDescription   = "Lightweight analytics dashboard that aggregates GitHub + CI signals into a single monochrome ops view.",
                    TechStack          = "C#, ASP.NET MVC 5, SQL Server, Tailwind CSS, Chart.js",
                    GithubUrl          = "https://github.com/nhatthuy-dev/devmetrics",
                    IsFeatured         = false,
                    DisplayOrder       = 3,
                    CreatedAt          = DateTime.Now.AddMonths(-11)
                }
            });
        }

        // ------------------------------------------------------------ experiences
        private static void SeedExperiences(PortfolioDbContext ctx)
        {
            if (ctx.Experiences.Any()) return;

            ctx.Experiences.AddRange(new[]
            {
                new Experience
                {
                    Period        = "2025 — Present",
                    RoleOrDegree  = "Full-Stack .NET Developer",
                    Organization  = "Freelance / Contract",
                    Description   = "Designing and shipping ASP.NET MVC and EF6 systems for SMB clients — from schema design in SSMS to Tailwind-based admin dashboards.",
                    DisplayOrder  = 1
                },
                new Experience
                {
                    Period        = "2023 — 2025",
                    RoleOrDegree  = "Software Engineering Intern → Junior Developer",
                    Organization  = "Ho Chi Minh City",
                    Description   = "Maintained legacy .NET Framework applications, optimized T-SQL stored procedures and migrated ad-hoc reports into a unified dashboard.",
                    DisplayOrder  = 2
                },
                new Experience
                {
                    Period        = "2019 — 2023",
                    RoleOrDegree  = "B.Eng. in Software Engineering",
                    Organization  = "University of Information Technology",
                    Description   = "Focused on database systems, software architecture and web application development.",
                    DisplayOrder  = 3
                }
            });
        }

        // ------------------------------------------------------------------ admin
        private static void SeedAdmin(PortfolioDbContext ctx)
        {
            if (ctx.AdminUsers.Any()) return;

            // Read seed password from Web.config → never hardcode credentials in source
            var seedPwd = ConfigurationManager.AppSettings["Seed:AdminPassword"]
                          ?? "Admin@123";   // fallback for local dev only
            ctx.AdminUsers.Add(new AdminUser
            {
                Username     = "admin",
                PasswordHash = PasswordHasher.Hash(seedPwd),
                LastLogin    = null
            });
        }
    }
}