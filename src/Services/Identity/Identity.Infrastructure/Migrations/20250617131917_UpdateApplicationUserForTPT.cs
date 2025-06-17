using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateApplicationUserForTPT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use raw SQL to handle foreign key constraints safely
            // This approach is idempotent and safe for production
            migrationBuilder.Sql(
                @"
                -- Drop FK_StudentProfiles_Users_Id if it exists
                DO $$ 
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.table_constraints 
                        WHERE constraint_name = 'FK_StudentProfiles_Users_Id' 
                        AND table_name = 'StudentProfiles'
                    ) THEN
                        ALTER TABLE ""StudentProfiles"" DROP CONSTRAINT ""FK_StudentProfiles_Users_Id"";
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Drop FK_TeacherProfiles_Users_Id if it exists
                DO $$ 
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.table_constraints 
                        WHERE constraint_name = 'FK_TeacherProfiles_Users_Id' 
                        AND table_name = 'TeacherProfiles'
                    ) THEN
                        ALTER TABLE ""TeacherProfiles"" DROP CONSTRAINT ""FK_TeacherProfiles_Users_Id"";
                    END IF;
                END $$;
            "
            );

            // Drop Users table if it exists
            migrationBuilder.Sql(
                @"
                DROP TABLE IF EXISTS ""Users"";
            "
            );

            // Add columns to AspNetUsers if they don't exist
            migrationBuilder.Sql(
                @"
                -- Add CreatedAt column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'CreatedAt'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT '0001-01-01 00:00:00+00';
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add EmailConfirmedAt column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'EmailConfirmedAt'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""EmailConfirmedAt"" timestamp with time zone NULL;
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add LastLoginAt column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'LastLoginAt'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""LastLoginAt"" timestamp with time zone NULL;
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add Role column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'Role'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""Role"" integer NOT NULL DEFAULT 0;
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add Status column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'Status'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""Status"" integer NOT NULL DEFAULT 0;
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add StudentProfileId column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'StudentProfileId'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""StudentProfileId"" uuid NULL;
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add TeacherProfileId column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'TeacherProfileId'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""TeacherProfileId"" uuid NULL;
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add UpdatedAt column if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns 
                        WHERE table_name = 'AspNetUsers' AND column_name = 'UpdatedAt'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD COLUMN ""UpdatedAt"" timestamp with time zone NOT NULL DEFAULT '0001-01-01 00:00:00+00';
                    END IF;
                END $$;
            "
            );

            // Create indexes if they don't exist
            migrationBuilder.Sql(
                @"
                -- Create IX_AspNetUsers_StudentProfileId index if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM pg_indexes 
                        WHERE tablename = 'AspNetUsers' AND indexname = 'IX_AspNetUsers_StudentProfileId'
                    ) THEN
                        CREATE INDEX ""IX_AspNetUsers_StudentProfileId"" ON ""AspNetUsers"" (""StudentProfileId"");
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Create IX_AspNetUsers_TeacherProfileId index if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM pg_indexes 
                        WHERE tablename = 'AspNetUsers' AND indexname = 'IX_AspNetUsers_TeacherProfileId'
                    ) THEN
                        CREATE INDEX ""IX_AspNetUsers_TeacherProfileId"" ON ""AspNetUsers"" (""TeacherProfileId"");
                    END IF;
                END $$;
            "
            );

            // Add foreign key constraints if they don't exist
            migrationBuilder.Sql(
                @"
                -- Add FK_AspNetUsers_StudentProfiles_StudentProfileId if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.table_constraints 
                        WHERE constraint_name = 'FK_AspNetUsers_StudentProfiles_StudentProfileId' 
                        AND table_name = 'AspNetUsers'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD CONSTRAINT ""FK_AspNetUsers_StudentProfiles_StudentProfileId"" 
                        FOREIGN KEY (""StudentProfileId"") REFERENCES ""StudentProfiles"" (""Id"");
                    END IF;
                END $$;
            "
            );

            migrationBuilder.Sql(
                @"
                -- Add FK_AspNetUsers_TeacherProfiles_TeacherProfileId if it doesn't exist
                DO $$ 
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM information_schema.table_constraints 
                        WHERE constraint_name = 'FK_AspNetUsers_TeacherProfiles_TeacherProfileId' 
                        AND table_name = 'AspNetUsers'
                    ) THEN
                        ALTER TABLE ""AspNetUsers"" ADD CONSTRAINT ""FK_AspNetUsers_TeacherProfiles_TeacherProfileId"" 
                        FOREIGN KEY (""TeacherProfileId"") REFERENCES ""TeacherProfiles"" (""Id"");
                    END IF;
                END $$;
            "
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_StudentProfiles_StudentProfileId",
                table: "AspNetUsers"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_TeacherProfiles_TeacherProfileId",
                table: "AspNetUsers"
            );

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_StudentProfileId",
                table: "AspNetUsers"
            );

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TeacherProfileId",
                table: "AspNetUsers"
            );

            migrationBuilder.DropColumn(name: "CreatedAt", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "EmailConfirmedAt", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "LastLoginAt", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "Role", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "Status", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "StudentProfileId", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "TeacherProfileId", table: "AspNetUsers");

            migrationBuilder.DropColumn(name: "UpdatedAt", table: "AspNetUsers");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP",
                        comment: "User creation timestamp"
                    ),
                    Email = table.Column<string>(
                        type: "character varying(320)",
                        maxLength: 320,
                        nullable: false,
                        comment: "User email address"
                    ),
                    EmailConfirmedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true,
                        comment: "Email confirmation timestamp"
                    ),
                    LastLoginAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true,
                        comment: "User last login timestamp"
                    ),
                    Role = table.Column<string>(
                        type: "character varying(20)",
                        maxLength: 20,
                        nullable: false,
                        comment: "User role"
                    ),
                    Status = table.Column<string>(
                        type: "character varying(20)",
                        maxLength: 20,
                        nullable: false,
                        comment: "User status"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP",
                        comment: "User last update timestamp"
                    ),
                    UserName = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false,
                        comment: "User name"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true
            );

            migrationBuilder.CreateIndex(name: "IX_Users_Role", table: "Users", column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role_Status",
                table: "Users",
                columns: new[] { "Role", "Status" }
            );

            migrationBuilder.CreateIndex(name: "IX_Users_Status", table: "Users", column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true
            );

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_Users_Id",
                table: "StudentProfiles",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherProfiles_Users_Id",
                table: "TeacherProfiles",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );
        }
    }
}
