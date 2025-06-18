using System;
using System.Linq;
using System.Reflection;
using Contracts.Domains;
using Identity.Domain.Entities;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<TeacherProfile> TeacherProfiles { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply all configurations from the Configurations folder
            // This follows the Clean Architecture pattern used in Classroom service
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Ignore DomainEvents collection in all aggregate roots
            builder.Ignore<DomainEvent>();
            builder
                .Model.GetEntityTypes()
                .Where(e => IsAssignableFromGenericType(e.ClrType, typeof(AggregateRoot<>)))
                .ToList()
                .ForEach(e =>
                    builder.Entity(e.ClrType).Ignore(nameof(AggregateRoot<Guid>.DomainEvents))
                );

            // Legacy ASP.NET Identity relationships (if needed for existing data)
            ConfigureLegacyRelationships(builder);
        }

        /// <summary>
        /// Configure legacy ASP.NET Identity relationships for backward compatibility
        /// This ensures existing data relationships are maintained during migration
        /// </summary>
        private static void ConfigureLegacyRelationships(ModelBuilder builder)
        {
            builder
                .Entity<ApplicationUser>()
                .HasOne<TeacherProfile>()
                .WithOne()
                .HasForeignKey<TeacherProfile>(p => p.Id);

            builder
                .Entity<ApplicationUser>()
                .HasOne<StudentProfile>()
                .WithOne()
                .HasForeignKey<StudentProfile>(p => p.Id);
        }

        // Helper method to check if a type is assignable to a generic type
        private static bool IsAssignableFromGenericType(Type givenType, Type genericType)
        {
            if (givenType.IsGenericType && givenType.GetGenericTypeDefinition() == genericType)
                return true;

            foreach (var interfaceType in givenType.GetInterfaces())
            {
                if (
                    interfaceType.IsGenericType
                    && interfaceType.GetGenericTypeDefinition() == genericType
                )
                    return true;
            }

            if (givenType.BaseType == null)
                return false;

            return IsAssignableFromGenericType(givenType.BaseType, genericType);
        }
    }
}
