using Identity.Domain.Entities;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Identity.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Domain Entities  
        public new DbSet<User> Users { get; set; }
        public DbSet<TeacherProfile> TeacherProfiles { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply all configurations from the Configurations folder
            // This follows the Clean Architecture pattern used in Classroom service
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Legacy ASP.NET Identity relationships (if needed for existing data)
            ConfigureLegacyRelationships(builder);
        }

        /// <summary>
        /// Configure legacy ASP.NET Identity relationships for backward compatibility
        /// This ensures existing data relationships are maintained during migration
        /// </summary>
        private static void ConfigureLegacyRelationships(ModelBuilder builder)
        {
            builder.Entity<ApplicationUser>()
                .HasOne<TeacherProfile>()
                .WithOne()
                .HasForeignKey<TeacherProfile>(p => p.Id);

            builder.Entity<ApplicationUser>()
                .HasOne<StudentProfile>()
                .WithOne()
                .HasForeignKey<StudentProfile>(p => p.Id);
        }
    }
}
