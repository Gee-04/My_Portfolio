 using Microsoft.EntityFrameworkCore;
using PhumelelePortfolio.Models;

namespace PhumelelePortfolio.Data
{
    public class PortfolioDbContext : DbContext
    {
        public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
            : base(options) { }

        public DbSet<JourneyEvent> JourneyEvents { get; set; }
        public DbSet<MediaItem> MediaItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JourneyEvent>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.HasMany(e => e.MediaItems)
                      .WithOne(m => m.JourneyEvent)
                      .HasForeignKey(m => m.JourneyEventId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MediaItem>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.FileName).IsRequired().HasMaxLength(300);
                entity.Property(m => m.MediaType).IsRequired().HasMaxLength(20);
                entity.Ignore(m => m.FilePath);
            });
        }
    }

    public static class DbSeeder
    {
        public static void Seed(PortfolioDbContext context)
        {
            if (context.JourneyEvents.Any()) return;

            var events = new List<JourneyEvent>
            {
                new JourneyEvent
                {
                    Title = "Started BSc IT at UFS",
                    ShortDescription = "Began my academic journey in Computer Science & Informatics at the University of the Free State.",
                    FullDescription = "This was the beginning of everything. Walking onto the UFS campus for the first time as a BSc IT student was surreal. I knew nothing about C# or databases — just a passion for technology and problem-solving. Over the next few years, this place would shape who I am as a developer.",
                    EventDate = new DateTime(2022, 2, 1),
                    Category = "Milestone",
                    Location = "UFS, Bloemfontein",
                    IsFeatured = true,
                    SortOrder = 1
                },
                new JourneyEvent
                {
                    Title = "ITSA Hackathon — 1st Place",
                    ShortDescription = "Won first place at the ITSA Hackathon, leading the database design and implementation for our team's website solution.",
                    FullDescription = "One of my proudest moments. Our team entered the ITSA Hackathon and came out first. My main contribution was the database design and SQL Server implementation — under real deadline pressure. This experience showed me what I was capable of when collaborating under pressure. The feeling of delivering a working solution and winning was something I'll never forget.",
                    EventDate = new DateTime(2024, 8, 15),
                    Category = "Achievement",
                    Location = "UFS, Bloemfontein",
                    IsFeatured = true,
                    SortOrder = 2
                },
                new JourneyEvent
                {
                    Title = "Golden Key International Honour Society Invitation",
                    ShortDescription = "Received an invitation to join the Golden Key International Honour Society in recognition of top academic performance.",
                    FullDescription = "In 2026, I received an invitation from the Golden Key International Honour Society — an organisation that recognises students in the top 15% of their class globally. It was a moment of validation. All the late nights studying, the extra effort in every assignment — this showed it paid off. It reinforced my belief that academic excellence and practical development skills can go hand in hand.",
                    EventDate = new DateTime(2026, 1, 15),
                    Category = "Achievement",
                    Location = "International",
                    IsFeatured = true,
                    SortOrder = 3
                },
                new JourneyEvent
                {
                    Title = "Event Management System (ASP.NET MVC)",
                    ShortDescription = "Building a full event management system using ASP.NET MVC, Entity Framework, and SQL Server with Repository Pattern.",
                    FullDescription = "My current flagship project. An event management system built with ASP.NET MVC covering event registration, attendee management, and database integration. I'm applying Repository Pattern, MVC architecture, and Entity Framework — everything I've been learning. This is the project that's helping me solidify my understanding of enterprise software development patterns.",
                    EventDate = new DateTime(2025, 9, 1),
                    Category = "Project",
                    Location = "UFS, Bloemfontein",
                    IsFeatured = false,
                    SortOrder = 4
                },
                new JourneyEvent
                {
                    Title = "Book Reading Database System",
                    ShortDescription = "Designed a relational database for a Choose-Your-Own-Adventure reading platform with reader management and quest history.",
                    FullDescription = "A database design project that challenged me to think about complex relationships. Built for a Choose-Your-Own-Adventure platform — readers, books, reading progress, quest history — all normalised and connected through carefully designed foreign key relationships. It pushed my SQL Server skills significantly and gave me a strong appreciation for database design.",
                    EventDate = new DateTime(2025, 4, 1),
                    Category = "Project",
                    Location = "UFS, Bloemfontein",
                    IsFeatured = false,
                    SortOrder = 5
                },
                new JourneyEvent
                {
                    Title = "Joined ITSA Media & Marketing Subcommittee",
                    ShortDescription = "Became an active member of the Information Technology Student Association's Media & Marketing team.",
                    FullDescription = "Getting involved with ITSA as a Media & Marketing Subcommittee member was about more than just adding something to a CV. It was about being part of a tech community, helping shape how students see the IT department, and developing communication skills that pure coding can't teach you. It also opened doors — like the Hackathon — that changed my academic trajectory.",
                    EventDate = new DateTime(2023, 3, 1),
                    Category = "Leadership",
                    Location = "UFS, Bloemfontein",
                    IsFeatured = false,
                    SortOrder = 6
                },
                new JourneyEvent
                {
                    Title = "Final Year — Last Semester Ahead",
                    ShortDescription = "Completing the first semester of final year. One more semester stands between me and my BSc IT degree.",
                    FullDescription = "The finish line is in sight. First semester of final year is done and I'm heading into recess before my very last semester. It's a strange feeling — equal parts excitement and reflection. Every module, every project, every deadline has been building to this. The goal now: finish strong, complete my projects, and step into the industry ready.",
                    EventDate = new DateTime(2026, 6, 1),
                    Category = "Milestone",
                    Location = "UFS, Bloemfontein",
                    IsFeatured = true,
                    SortOrder = 7
                }
            };

            context.JourneyEvents.AddRange(events);
            context.SaveChanges();
        }
    }
}
