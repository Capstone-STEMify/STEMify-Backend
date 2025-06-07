using Identity.Domain.Entities;
using Identity.Infrastructor.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructor.Persistence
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

            // Configure Value Objects inline to avoid namespace issues
            ConfigureValueObjects(builder);

            // Legacy ASP.NET Identity relationships (if needed)
            builder.Entity<ApplicationUser>()
                .HasOne<TeacherProfile>()
                .WithOne()
                .HasForeignKey<TeacherProfile>(p => p.Id);

            builder.Entity<ApplicationUser>()
                .HasOne<StudentProfile>()
                .WithOne()
                .HasForeignKey<StudentProfile>(p => p.Id);
            builder.Entity<ApplicationRole>().HasData(
               new ApplicationRole
               {
                   Id = Guid.NewGuid(),
                   Name = "Admin",
                   NormalizedName = "ADMIN",
                   ConcurrencyStamp = Guid.NewGuid().ToString()
               },
               new ApplicationRole
               {
                   Id = Guid.NewGuid(),
                   Name = "Teacher",
                   NormalizedName = "TEACHER",
                   ConcurrencyStamp = Guid.NewGuid().ToString()
               },
               new ApplicationRole
               {
                   Id = Guid.NewGuid(),
                   Name = "Student",
                   NormalizedName = "STUDENT",
                   ConcurrencyStamp = Guid.NewGuid().ToString()
               },
               new ApplicationRole
               {
                   Id = Guid.NewGuid(),
                   Name = "Staff",
                   NormalizedName = "STAFF",
                   ConcurrencyStamp = Guid.NewGuid().ToString()
               }
           );
        }

        private void ConfigureValueObjects(ModelBuilder builder)
        {
            // Configure User entity with Value Objects
            builder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);

                // Value Object Converters
                entity.Property(u => u.Email)
                    .HasConversion(
                        email => email.Value,
                        value => global::Identity.Domain.ValueObjects.Email.Create(value))
                    .HasColumnName("Email")
                    .HasMaxLength(256)
                    .IsRequired();

                entity.Property(u => u.UserName)
                    .HasConversion(
                        userName => userName.Value,
                        value => global::Identity.Domain.ValueObjects.UserName.Create(value))
                    .HasColumnName("UserName")
                    .HasMaxLength(50)
                    .IsRequired();

                // Enums
                entity.Property(u => u.Role).HasConversion<string>();
                entity.Property(u => u.Status).HasConversion<string>();

                // Relationships
                entity.HasOne(u => u.TeacherProfile)
                    .WithOne()
                    .HasForeignKey<TeacherProfile>(tp => tp.Id)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.StudentProfile)
                    .WithOne()
                    .HasForeignKey<StudentProfile>(sp => sp.Id)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.UserName).IsUnique();

                // Ignore Domain Events
                entity.Ignore(u => u.DomainEvents);
            });

            // Configure StudentProfile entity
            builder.Entity<StudentProfile>(entity =>
            {
                entity.ToTable("StudentProfiles");
                entity.HasKey(sp => sp.Id);

                entity.Property(sp => sp.FullName)
                    .HasConversion(
                        fullName => fullName.Value,
                        value => global::Identity.Domain.ValueObjects.FullName.Create(value))
                    .HasColumnName("FullName")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(sp => sp.Major).HasMaxLength(100);
                entity.Property(sp => sp.Bio).HasMaxLength(500);
            });

            // Configure TeacherProfile entity
            builder.Entity<TeacherProfile>(entity =>
            {
                entity.ToTable("TeacherProfiles");
                entity.HasKey(tp => tp.Id);

                entity.Property(tp => tp.FullName)
                    .HasConversion(
                        fullName => fullName.Value,
                        value => global::Identity.Domain.ValueObjects.FullName.Create(value))
                    .HasColumnName("FullName")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(tp => tp.Specialization).HasMaxLength(200);
                entity.Property(tp => tp.Bio).HasMaxLength(500);
            });
        }
    }
}
