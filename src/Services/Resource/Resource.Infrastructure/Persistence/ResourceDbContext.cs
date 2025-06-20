using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Resource.Domain.Entities;

namespace Resource.Infrastructure.Persistence;

public partial class ResourceDbContext : DbContext
{
    public ResourceDbContext() { }

    public ResourceDbContext(DbContextOptions<ResourceDbContext> options)
        : base(options) { }

    public virtual DbSet<AgeRange> AgeRanges { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseAgeRange> CourseAgeRanges { get; set; }

    public virtual DbSet<CourseCategory> CourseCategories { get; set; }

    public virtual DbSet<CourseSkill> CourseSkills { get; set; }

    public virtual DbSet<CourseStandard> CourseStandards { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<Standard> Standards { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Content> Contents { get; set; }

    public virtual DbSet<Quiz> Quizzes { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Answer> Answers { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    var builder = new ConfigurationBuilder()
    //        .SetBasePath(Directory.GetCurrentDirectory())
    //        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

    //    IConfigurationRoot configurationRoot = builder.Build();
    //    optionsBuilder.UseNpgsql(configurationRoot.GetConnectionString("DefaultConnection"));
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity
                .Property(e => e.LastModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity.Property(e => e.NumberOfSection).HasDefaultValue(0);

            entity.Property(e => e.Duration).HasDefaultValue(0);

            entity
                .Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.CourseStatus.Draft)
                .HasConversion<string>();

            entity.Property(e => e.DownloadCount).HasDefaultValue(0);

            entity.Property(e => e.IsPublic).HasDefaultValue(false);
        });

        modelBuilder.Entity<AgeRange>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Standard>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<CourseAgeRange>(entity =>
        {
            entity.HasKey(e => new { e.CourseId, e.AgeRangeId });

            entity
                .HasOne(e => e.Course)
                .WithMany(c => c.CourseAgeRanges)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.AgeRange)
                .WithMany(a => a.CourseAgeRanges)
                .HasForeignKey(e => e.AgeRangeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CourseCategory>(entity =>
        {
            entity.HasKey(e => new { e.CourseId, e.CategoryId });

            entity
                .HasOne(e => e.Course)
                .WithMany(c => c.CourseCategories)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Category)
                .WithMany(a => a.CourseCategories)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CourseSkill>(entity =>
        {
            entity.HasKey(e => new { e.CourseId, e.SkillId });

            entity
                .HasOne(e => e.Course)
                .WithMany(c => c.CourseSkills)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Skill)
                .WithMany(a => a.CourseSkills)
                .HasForeignKey(e => e.SkillId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CourseStandard>(entity =>
        {
            entity.HasKey(e => new { e.CourseId, e.StandardId });

            entity
                .HasOne(e => e.Course)
                .WithMany(c => c.CourseStandards)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Standard)
                .WithMany(a => a.CourseStandards)
                .HasForeignKey(e => e.StandardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity.Property(e => e.LastModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.SectionStatus.Draft)
                .HasConversion<string>();
        });

        modelBuilder.Entity<Content>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.ContentStatus.Draft)
                .HasConversion<string>();
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity.Property(e => e.LastModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity.Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.QuizStatus.Draft)
                .HasConversion<string>();

            entity.Property(e => e.TotalMarks)
                .HasDefaultValue(100);

            entity.Property(e => e.PassingMarks)
                .HasDefaultValue(80);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.QuestionType)
                .HasDefaultValue(Resource.Domain.Enums.QuestionType.MultipleChoice)
                .HasConversion<string>();
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();
        });
    }
}
