using System.Reflection;
using Classroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Classroom.Infrastructure.Persistence
{
    public class ClassroomDbContext : DbContext
    {
        public ClassroomDbContext(DbContextOptions<ClassroomDbContext> options)
            : base(options) { }

        // DbSet properties for your entities go here
        public DbSet<Domain.Entities.Classroom> Classrooms { get; set; }
        public DbSet<ClassroomResource> ClassroomResources { get; set; }
        public DbSet<Annoucement> Annoucements { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
