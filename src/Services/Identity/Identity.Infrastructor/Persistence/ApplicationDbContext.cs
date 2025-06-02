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

        public DbSet<TeacherProfile> TeacherProfiles { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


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
    }
}
