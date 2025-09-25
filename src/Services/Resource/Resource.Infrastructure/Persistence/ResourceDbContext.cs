using Microsoft.EntityFrameworkCore;
using Resource.Domain.Entities;
using System.Reflection;

namespace Resource.Infrastructure.Persistence;

public partial class ResourceDbContext : DbContext
{
    public ResourceDbContext() { }

    public ResourceDbContext(DbContextOptions<ResourceDbContext> options)
        : base(options) { }

    public virtual DbSet<AgeRange> AgeRanges { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<LessonTopic> LessonTopics { get; set; }

    public virtual DbSet<LessonSkill> LessonSkills { get; set; }

    public virtual DbSet<LessonStandard> LessonStandards { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<Standard> Standards { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Content> Contents { get; set; }

    public virtual DbSet<Quiz> Quizzes { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Answer> Answers { get; set; }

    public virtual DbSet<CourseLearningOutcome> CourseLearningOutcomes { get; set; }

    public virtual DbSet<Curriculum> Curriculums { get; set; }

    public virtual DbSet<CurriculumCourse> CurriculumCourses { get; set; }

    public virtual DbSet<LearningOutcomeMapping> LearningOutcomeMappings { get; set; }

    public virtual DbSet<ProgramLearningOutcome> ProgramLearningOutcomes { get; set; }

    public virtual DbSet<Kit> Kits { get; set; }

    public virtual DbSet<KitImage> KitImages { get; set; }

    public virtual DbSet<CurriculumKit> CurriculumKits { get; set; }
    public virtual DbSet<LessonAsset> LessonAssets { get; set; }
    public virtual DbSet<LessonAssetTag> LessonAssetTags { get; set; }
    public virtual DbSet<Tag> Tags { get; set; }


    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    var builder = new ConfigurationBuilder()
    //        .SetBasePath(Directory.GetCurrentDirectory())
    //        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

    //    IConfigurationRoot configurationRoot = builder.Build();
    //    optionsBuilder.UseNpgsql(configurationRoot.GetConnectionString("stemifyresource"));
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

            entity.Property(e => e.Duration).HasDefaultValue(0);

            entity
                .Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.CourseStatus.Draft)
                .HasConversion<string>();
            entity
                .Property(e => e.Level)
                .HasDefaultValue(Resource.Domain.Enums.CourseLevel.Beginner)
                .HasConversion<string>();

            entity
                .Property(m => m.Code).IsRequired();

            entity
                .HasIndex(e => e.Code)
                .IsUnique();
        });

        modelBuilder.Entity<AgeRange>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Topic>(entity =>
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

        modelBuilder.Entity<Curriculum>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity
                .Property(e => e.LastModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity
                .Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.CurriculumStatus.Draft)
                .HasConversion<string>();

            entity
                .Property(m => m.Code).IsRequired();

            entity
                .HasIndex(e => e.Code)
                .IsUnique();
        });

        modelBuilder.Entity<ProgramLearningOutcome>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<CourseLearningOutcome>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<LearningOutcomeMapping>(entity =>
        {
            entity.HasKey(e => new { e.CLOId, e.PLOId });

            entity
                .HasOne(e => e.CourseLearningOutcome)
                .WithMany(c => c.LearningOutcomeMappings)
                .HasForeignKey(e => e.CLOId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.ProgramLearningOutcome)
                .WithMany(a => a.LearningOutcomeMappings)
                .HasForeignKey(e => e.PLOId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CurriculumCourse>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity
                .HasOne(e => e.Course)
                .WithMany(c => c.CurriculumCourses)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Curriculum)
                .WithMany(a => a.CurriculumCourses)
                .HasForeignKey(e => e.CurriculumId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint for {CourseId, CurriculumId}
            entity.HasIndex(e => new { e.CourseId, e.CurriculumId }).IsUnique();
        });

        modelBuilder.Entity<CurriculumKit>(entity =>
        {
            entity.HasKey(e => new { e.KitId, e.CurriculumId });

            entity
                .HasOne(e => e.Kit)
                .WithMany(c => c.CurriculumKits)
                .HasForeignKey(e => e.KitId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Curriculum)
                .WithMany(a => a.CurriculumKits)
                .HasForeignKey(e => e.CurriculumId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Kit>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<KitImage>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<LessonTopic>(entity =>
        {
            entity.HasKey(e => new { e.LessonId, e.TopicId });

            entity
                .HasOne(e => e.Lesson)
                .WithMany(c => c.LessonTopics)
                .HasForeignKey(e => e.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Topic)
                .WithMany(a => a.LessonTopics)
                .HasForeignKey(e => e.TopicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LessonSkill>(entity =>
        {
            entity.HasKey(e => new { e.LessonId, e.SkillId });

            entity
                .HasOne(e => e.Lesson)
                .WithMany(c => c.LessonSkills)
                .HasForeignKey(e => e.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Skill)
                .WithMany(a => a.LessonSkills)
                .HasForeignKey(e => e.SkillId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LessonStandard>(entity =>
        {
            entity.HasKey(e => new { e.LessonId, e.StandardId });

            entity
                .HasOne(e => e.Lesson)
                .WithMany(c => c.LessonStandards)
                .HasForeignKey(e => e.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity
                .HasOne(e => e.Standard)
                .WithMany(a => a.LessonStandards)
                .HasForeignKey(e => e.StandardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity
                .Property(e => e.LastModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.SectionStatus.Draft)
                .HasConversion<string>();

            entity.Property(e => e.IsVisibleToStudent)  
                .HasDefaultValue(true);
        });

        modelBuilder.Entity<Content>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.ContentStatus.Draft)
                .HasConversion<string>();
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity
                .Property(e => e.LastModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP AT TIME ZONE 'Asia/Ho_Chi_Minh'");

            entity
                .Property(e => e.Status)
                .HasDefaultValue(Resource.Domain.Enums.QuizStatus.Draft)
                .HasConversion<string>();

            entity.Property(e => e.TotalMarks).HasDefaultValue(100);

            entity.Property(e => e.PassingMarks).HasDefaultValue(80);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity
                .Property(e => e.QuestionType)
                .HasDefaultValue(Resource.Domain.Enums.QuestionType.MultipleChoice)
                .HasConversion<string>();
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });
    }
}
