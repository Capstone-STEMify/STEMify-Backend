using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using System.Reflection;

namespace Product.Infrastructure.Persistence
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext() { }

        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options) { }

        public virtual DbSet<PlanProduct> PlanProducts { get; set; }
        public virtual DbSet<KitProduct> KitProducts { get; set; }
        public virtual DbSet<EducationalProduct> EducationalProducts { get; set; }
        public virtual DbSet<Domain.Entities.Product> Products { get; set; }
        public virtual DbSet<Component> Components { get; set; }
        public virtual DbSet<KitImage> KitImages { get; set; }
        public virtual DbSet<InventoryReservation> InventoryReservations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Domain.Entities.Product>();
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
