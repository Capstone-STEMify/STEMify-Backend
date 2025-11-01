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
        private readonly ILogger<ApplicationDbContext>? _logger;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IServiceProvider serviceProvider)
            : base(options)
        {
            _serviceProvider = serviceProvider;
          
            _logger = serviceProvider.GetService<ILogger<ApplicationDbContext>>();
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

            // This includes TPT inheritance configurations
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            builder.AddInboxStateEntity();
            builder.AddOutboxMessageEntity();
            builder.AddOutboxStateEntity();

            // Configure domain events handling
            ConfigureDomainEvents(builder);
        }

        
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var allEntries = ChangeTracker.Entries().ToList();

            var aggregateBaseEntries = allEntries
                .Where(e => e.Entity is IAggregateBase)
                .ToList();

            var entitiesWithEvents = aggregateBaseEntries
                .Select(e => e.Entity as IAggregateBase)
                .Where(e => e != null && e.HasUncommittedDomainEvents())
                .ToList();

            var allDomainEvents = new List<Contracts.Abstractions.Event.IDomainEvent>();
            foreach (var entity in entitiesWithEvents)
            {
                if (entity == null) continue;
                var events = entity.GetUncommittedDomainEvents();
                if (events != null && events.Count > 0)
                {
                    allDomainEvents.AddRange(events);
                }
            }

            // Save entity changes first
            var result = await base.SaveChangesAsync(cancellationToken);
        
            // Clear events after successful save
            foreach (var entity in entitiesWithEvents)
            {
                if (entity != null)
                {
                    entity.ClearDomainEvents();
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
