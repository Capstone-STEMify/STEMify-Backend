using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for User entity
/// Defines database mapping and constraints following Clean Architecture principles
/// </summary>
public class UserConfiguration : BaseGuidEntityConfiguration<User>
{
	public override void Configure(EntityTypeBuilder<User> builder)
	{
		// Apply base entity configuration (ID, common properties)
		base.Configure(builder);

		// Table mapping
		builder.ToTable("Users");

		// Configure Value Object properties
		ConfigureValueObjectProperties(builder);

		// Configure enum properties
		ConfigureEnumProperties(builder);

		// Configure date properties
		ConfigureDateProperties(builder);

		// Configure unique constraints and indexes
		ConfigureIndexes(builder);

		// Configure navigation properties and relationships
		ConfigureRelationships(builder);
	}

	/// <summary>
	/// Configure Value Object properties with proper conversion
	/// </summary>
	private static void ConfigureValueObjectProperties(EntityTypeBuilder<User> builder)
	{
		builder.Property(u => u.Email)
			.HasConversion(
				email => email.Value,
				value => global::Identity.Domain.ValueObjects.Email.Create(value))
			.HasColumnName("Email")
			.HasMaxLength(256)
			.IsRequired()
			.HasComment("User email address (Value Object)");

		builder.Property(u => u.UserName)
			.HasConversion(
				userName => userName.Value,
				value => global::Identity.Domain.ValueObjects.UserName.Create(value))
			.HasColumnName("UserName")
			.HasMaxLength(50)
			.IsRequired()
			.HasComment("User display name (Value Object)");
	}

	/// <summary>
	/// Configure enum properties with proper conversion
	/// </summary>
	private static void ConfigureEnumProperties(EntityTypeBuilder<User> builder)
	{
		builder.Property(u => u.Role)
			.IsRequired()
			.HasConversion<string>()
			.HasColumnType("varchar(20)")
			.HasComment("User role (Student, Teacher, Staff, Admin, Guest)");

		builder.Property(u => u.Status)
			.IsRequired()
			.HasConversion<string>()
			.HasColumnType("varchar(20)")
			.HasComment("User status (Pending, Active, Disabled, Deleted, Locked)");
	}

	/// <summary>
	/// Configure date properties with proper defaults and comments
	/// </summary>
	private static void ConfigureDateProperties(EntityTypeBuilder<User> builder)
	{
		builder.Property(u => u.CreatedAt)
			.IsRequired()
			.HasDefaultValueSql("CURRENT_TIMESTAMP")
			.ValueGeneratedOnAdd()
			.HasComment("User account creation timestamp");

		builder.Property(u => u.UpdatedAt)
			.IsRequired()
			.HasDefaultValueSql("CURRENT_TIMESTAMP")
			.ValueGeneratedOnAddOrUpdate()
			.HasComment("User account last update timestamp");

		builder.Property(u => u.LastLoginAt)
			.HasComment("User last login timestamp");

		builder.Property(u => u.EmailConfirmedAt)
			.HasComment("Email confirmation timestamp");
	}

	/// <summary>
	/// Configure unique constraints and indexes for performance
	/// </summary>
	private static void ConfigureIndexes(EntityTypeBuilder<User> builder)
	{
		// Unique constraint on email
		builder.HasIndex(u => u.Email)
			.IsUnique()
			.HasDatabaseName("IX_Users_Email_Unique");

		// Unique constraint on username
		builder.HasIndex(u => u.UserName)
			.IsUnique()
			.HasDatabaseName("IX_Users_UserName_Unique");

		// Index on role for filtering
		builder.HasIndex(u => u.Role)
			.HasDatabaseName("IX_Users_Role");

		// Index on status for filtering
		builder.HasIndex(u => u.Status)
			.HasDatabaseName("IX_Users_Status");

		// Composite index for role and status filtering
		builder.HasIndex(u => new { u.Role, u.Status })
			.HasDatabaseName("IX_Users_Role_Status");

		// Index on LastLoginAt for analytics
		builder.HasIndex(u => u.LastLoginAt)
			.HasDatabaseName("IX_Users_LastLoginAt");

		// Index on CreatedAt for reports
		builder.HasIndex(u => u.CreatedAt)
			.HasDatabaseName("IX_Users_CreatedAt");
	}

	/// <summary>
	/// Configure navigation properties and relationships
	/// </summary>
	private static void ConfigureRelationships(EntityTypeBuilder<User> builder)
	{
		// User -> TeacherProfile (One-to-Zero-or-One)
		builder.HasOne(u => u.TeacherProfile)
			.WithOne()
			.HasForeignKey<TeacherProfile>(tp => tp.Id)
			.OnDelete(DeleteBehavior.Cascade);

		// User -> StudentProfile (One-to-Zero-or-One)
		builder.HasOne(u => u.StudentProfile)
			.WithOne()
			.HasForeignKey<StudentProfile>(sp => sp.Id)
			.OnDelete(DeleteBehavior.Cascade);
	}
}