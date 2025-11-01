using Contracts.Common.Domain;
using Contracts.Domains;
using Identity.Domain.Common;
using Identity.Domain.Entities;
using Identity.Infrastructure.Identity;
using MassTransit;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Identity.Infrastructure.Data
{
    /// <summary>
    /// Application database context supporting TPT inheritance pattern
    /// Uses domain entities directly with ASP.NET Identity integration via TPT strategy
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ApplicationDbContext> _logger;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IServiceProvider serviceProvider)
            : base(options)
        {
            _serviceProvider = serviceProvider;
            _logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();
        }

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
        /// Override SaveChangesAsync to publish domain events immediately after save
        /// This ensures events are published in the same transaction
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Get entities with domain events before saving
            var allEntries = ChangeTracker.Entries().ToList();

            var aggregateBaseEntries = allEntries
                .Where(e => e.Entity is IAggregateBase)
                .ToList();

            var entitiesWithEvents = aggregateBaseEntries
                .Select(e => e.Entity as IAggregateBase)
                .Where(e => e != null && e.HasUncommittedDomainEvents())
                .ToList();


            foreach (var entity in entitiesWithEvents)
            {
                if (entity != null)
                {
                    var events = entity.GetUncommittedDomainEvents();

                }
            }

            // Save changes first

            var result = await base.SaveChangesAsync(cancellationToken);


            // Publish domain events after successful save
            if (entitiesWithEvents.Count > 0)
            {

                // Resolve IPublishEndpoint from service provider (lazy resolution)
                var publishEndpoint = _serviceProvider.GetService<IPublishEndpoint>();

                if (publishEndpoint != null)
                {


                    foreach (var entity in entitiesWithEvents)
                    {
                        if (entity == null) continue;

                        var domainEvents = entity.GetUncommittedDomainEvents();

                        foreach (var domainEvent in domainEvents)
                        {

                            await publishEndpoint.Publish(domainEvent, cancellationToken);

                        }

                        // Clear events after successful publish
                        entity.ClearDomainEvents();
                    }
                }
            }
            return result;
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
