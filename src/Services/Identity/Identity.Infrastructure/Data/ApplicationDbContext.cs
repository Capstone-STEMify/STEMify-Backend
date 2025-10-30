using System.Reflection;
using Contracts.Domains;
using Identity.Domain.Common;
using Identity.Domain.Entities;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Data
{
    /// <summary>
    /// Application database context supporting TPT inheritance pattern
    /// Uses domain entities directly with ASP.NET Identity integration via TPT strategy
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public new DbSet<User> Users { get; set; } = null!;
        public DbSet<Teacher> Teachers { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Contact> Contacts { get; set; } = null!;
        public DbSet<JobRole> JobRoles { get; set; } = null!;
        public DbSet<BulkImportJob> BulkImportJobs { get; set; } = null!;
        public DbSet<Invitation> Invitations { get; set; } = null!;
        public DbSet<OrganizationUser> OrganizationUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure OpenIddict entities
            builder.UseOpenIddict<Guid>();

            // Apply all configurations from the Configurations folder
            // This includes TPT inheritance configurations
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Configure domain events handling
            ConfigureDomainEvents(builder);
        }

        /// <summary>
        /// Configure domain events handling for aggregate roots
        /// </summary>
        private static void ConfigureDomainEvents(ModelBuilder builder)
        {
            // Ignore DomainEvents collection in all aggregate roots
            builder.Ignore<DomainEvent>();

            // Find all entity types that implement IAggregateRoot and ignore DomainEvents
            var aggregateRootTypes = builder
                .Model.GetEntityTypes()
                .Where(e =>
                    e.ClrType.GetInterfaces()
                        .Any(i =>
                            i.IsGenericType
                            && i.GetGenericTypeDefinition() == typeof(IAggregateRoot<>)
                        )
                )
                .ToList();

            foreach (var entityType in aggregateRootTypes)
            {
                builder.Entity(entityType.ClrType).Ignore("DomainEvents");
            }
        }
    }
}
