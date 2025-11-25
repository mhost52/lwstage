using Microsoft.EntityFrameworkCore;
using MyFancyCV.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Item> Items { get; set; } = null!;
    public DbSet<User> Users { get; set; }
    public DbSet<CV> CVs { get; set; }
    public DbSet<PengalamanKerja> PengalamanKerja { get; set; }
    public DbSet<Person> People { get; set; }

    public DbSet<Education> Education { get; set; }
    public DbSet<Job> Jobs { get; set; }

    public DbSet<JobPosting> JobPostings { get; set; }

    public DbSet<Education> Educations { get; set; }
    public DbSet<Application> Applications { get; set; }

    public DbSet<Employer> Employer { get; set; }

    //quiz

    public DbSet<QuizResult> QuizResults { get; set; }
    public DbSet<AnswerRecord> AnswerRecords { get; set; }

    public DbSet<Question> Questions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Question>().HasData(
            new Question
            {
                Id = 1,
                Text = "Apa ibu kota Inggris?",
                OptionsJson = "[\"Bandung\", \"London\", \"Surabaya\", \"Medan\"]",
                CorrectOptionIndex = 1
            },
            new Question
            {
                Id = 2,
                Text = "Apa ibu kota Jawa Timur?",
                OptionsJson = "[\"Bandung\", \"Jakarta\", \"Surabaya\", \"Medan\"]",
                CorrectOptionIndex = 2
            }
        );

    }

}
