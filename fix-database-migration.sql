-- =====================================================================
-- STEMify Identity Database Migration Fix Script
-- =====================================================================
-- This script safely handles the TPT migration issues for production
-- It can be run multiple times safely (idempotent)
-- Version: 1.0
-- Date: 2025-06-17
-- Purpose: Fix constraint conflicts in UpdateApplicationUserForTPT migration
-- =====================================================================

-- Step 1: Check and drop problematic foreign key constraints if they exist
DO $$ 
BEGIN
    RAISE NOTICE 'Starting database migration fix...';
    
    -- Drop FK_StudentProfiles_Users_Id if it exists
    IF EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_StudentProfiles_Users_Id' 
        AND table_name = 'StudentProfiles'
        AND table_schema = 'public'
    ) THEN
        EXECUTE 'ALTER TABLE "StudentProfiles" DROP CONSTRAINT "FK_StudentProfiles_Users_Id"';
        RAISE NOTICE 'Dropped constraint FK_StudentProfiles_Users_Id';
    ELSE
        RAISE NOTICE 'Constraint FK_StudentProfiles_Users_Id does not exist (OK)';
    END IF;
    
    -- Drop FK_TeacherProfiles_Users_Id if it exists
    IF EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_TeacherProfiles_Users_Id' 
        AND table_name = 'TeacherProfiles'
        AND table_schema = 'public'
    ) THEN
        EXECUTE 'ALTER TABLE "TeacherProfiles" DROP CONSTRAINT "FK_TeacherProfiles_Users_Id"';
        RAISE NOTICE 'Dropped constraint FK_TeacherProfiles_Users_Id';
    ELSE
        RAISE NOTICE 'Constraint FK_TeacherProfiles_Users_Id does not exist (OK)';
    END IF;
END $$;

-- Step 2: Drop Users table if it exists (safe operation)
DROP TABLE IF EXISTS "Users";

-- Step 3: Ensure AspNetUsers has all required columns
DO $$ 
BEGIN
    -- Add CreatedAt column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'CreatedAt' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "CreatedAt" timestamp with time zone NOT NULL DEFAULT '0001-01-01 00:00:00+00';
        RAISE NOTICE 'Added CreatedAt column to AspNetUsers';
    ELSE
        RAISE NOTICE 'CreatedAt column already exists (OK)';
    END IF;

    -- Add EmailConfirmedAt column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'EmailConfirmedAt' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "EmailConfirmedAt" timestamp with time zone NULL;
        RAISE NOTICE 'Added EmailConfirmedAt column to AspNetUsers';
    ELSE
        RAISE NOTICE 'EmailConfirmedAt column already exists (OK)';
    END IF;

    -- Add LastLoginAt column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'LastLoginAt' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "LastLoginAt" timestamp with time zone NULL;
        RAISE NOTICE 'Added LastLoginAt column to AspNetUsers';
    ELSE
        RAISE NOTICE 'LastLoginAt column already exists (OK)';
    END IF;

    -- Add Role column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'Role' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "Role" integer NOT NULL DEFAULT 0;
        RAISE NOTICE 'Added Role column to AspNetUsers';
    ELSE
        RAISE NOTICE 'Role column already exists (OK)';
    END IF;

    -- Add Status column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'Status' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "Status" integer NOT NULL DEFAULT 0;
        RAISE NOTICE 'Added Status column to AspNetUsers';
    ELSE
        RAISE NOTICE 'Status column already exists (OK)';
    END IF;

    -- Add StudentProfileId column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'StudentProfileId' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "StudentProfileId" uuid NULL;
        RAISE NOTICE 'Added StudentProfileId column to AspNetUsers';
    ELSE
        RAISE NOTICE 'StudentProfileId column already exists (OK)';
    END IF;

    -- Add TeacherProfileId column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'TeacherProfileId' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "TeacherProfileId" uuid NULL;
        RAISE NOTICE 'Added TeacherProfileId column to AspNetUsers';
    ELSE
        RAISE NOTICE 'TeacherProfileId column already exists (OK)';
    END IF;

    -- Add UpdatedAt column if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'AspNetUsers' AND column_name = 'UpdatedAt' AND table_schema = 'public'
    ) THEN
        ALTER TABLE "AspNetUsers" ADD COLUMN "UpdatedAt" timestamp with time zone NOT NULL DEFAULT '0001-01-01 00:00:00+00';
        RAISE NOTICE 'Added UpdatedAt column to AspNetUsers';
    ELSE
        RAISE NOTICE 'UpdatedAt column already exists (OK)';
    END IF;
END $$;

-- Step 4: Create indexes if they don't exist
DO $$ 
BEGIN
    -- Create IX_AspNetUsers_StudentProfileId index if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM pg_indexes 
        WHERE tablename = 'AspNetUsers' AND indexname = 'IX_AspNetUsers_StudentProfileId'
    ) THEN
        CREATE INDEX "IX_AspNetUsers_StudentProfileId" ON "AspNetUsers" ("StudentProfileId");
        RAISE NOTICE 'Created index IX_AspNetUsers_StudentProfileId';
    ELSE
        RAISE NOTICE 'Index IX_AspNetUsers_StudentProfileId already exists (OK)';
    END IF;

    -- Create IX_AspNetUsers_TeacherProfileId index if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM pg_indexes 
        WHERE tablename = 'AspNetUsers' AND indexname = 'IX_AspNetUsers_TeacherProfileId'
    ) THEN
        CREATE INDEX "IX_AspNetUsers_TeacherProfileId" ON "AspNetUsers" ("TeacherProfileId");
        RAISE NOTICE 'Created index IX_AspNetUsers_TeacherProfileId';
    ELSE
        RAISE NOTICE 'Index IX_AspNetUsers_TeacherProfileId already exists (OK)';
    END IF;
END $$;

-- Step 5: Add foreign key constraints if they don't exist
DO $$ 
BEGIN
    -- Add FK_AspNetUsers_StudentProfiles_StudentProfileId if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_AspNetUsers_StudentProfiles_StudentProfileId' 
        AND table_name = 'AspNetUsers'
        AND table_schema = 'public'
    ) THEN
        -- Check if StudentProfiles table exists before adding constraint
        IF EXISTS (
            SELECT 1 FROM information_schema.tables 
            WHERE table_name = 'StudentProfiles' AND table_schema = 'public'
        ) THEN
            ALTER TABLE "AspNetUsers" ADD CONSTRAINT "FK_AspNetUsers_StudentProfiles_StudentProfileId" 
            FOREIGN KEY ("StudentProfileId") REFERENCES "StudentProfiles" ("Id");
            RAISE NOTICE 'Added constraint FK_AspNetUsers_StudentProfiles_StudentProfileId';
        ELSE
            RAISE NOTICE 'StudentProfiles table does not exist, skipping FK constraint';
        END IF;
    ELSE
        RAISE NOTICE 'Constraint FK_AspNetUsers_StudentProfiles_StudentProfileId already exists (OK)';
    END IF;

    -- Add FK_AspNetUsers_TeacherProfiles_TeacherProfileId if it doesn't exist
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_AspNetUsers_TeacherProfiles_TeacherProfileId' 
        AND table_name = 'AspNetUsers'
        AND table_schema = 'public'
    ) THEN
        -- Check if TeacherProfiles table exists before adding constraint
        IF EXISTS (
            SELECT 1 FROM information_schema.tables 
            WHERE table_name = 'TeacherProfiles' AND table_schema = 'public'
        ) THEN
            ALTER TABLE "AspNetUsers" ADD CONSTRAINT "FK_AspNetUsers_TeacherProfiles_TeacherProfileId" 
            FOREIGN KEY ("TeacherProfileId") REFERENCES "TeacherProfiles" ("Id");
            RAISE NOTICE 'Added constraint FK_AspNetUsers_TeacherProfiles_TeacherProfileId';
        ELSE
            RAISE NOTICE 'TeacherProfiles table does not exist, skipping FK constraint';
        END IF;
    ELSE
        RAISE NOTICE 'Constraint FK_AspNetUsers_TeacherProfiles_TeacherProfileId already exists (OK)';
    END IF;
END $$;

-- Step 6: Update migration history (mark as applied)
-- This prevents EF Core from trying to run the problematic migration again
DO $$ 
BEGIN
    -- Check if __EFMigrationsHistory table exists
    IF EXISTS (
        SELECT 1 FROM information_schema.tables 
        WHERE table_name = '__EFMigrationsHistory' AND table_schema = 'public'
    ) THEN
        -- Insert migration record if it doesn't exist
        IF NOT EXISTS (
            SELECT 1 FROM "__EFMigrationsHistory" 
            WHERE "MigrationId" = '20250617131917_UpdateApplicationUserForTPT'
        ) THEN
            INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
            VALUES ('20250617131917_UpdateApplicationUserForTPT', '8.0.16');
            RAISE NOTICE 'Marked migration 20250617131917_UpdateApplicationUserForTPT as applied';
        ELSE
            RAISE NOTICE 'Migration 20250617131917_UpdateApplicationUserForTPT already marked as applied';
        END IF;
    ELSE
        RAISE NOTICE '__EFMigrationsHistory table does not exist, will be created by EF Core';
    END IF;
END $$;

-- Final step: Report completion
DO $$ 
BEGIN
    RAISE NOTICE '=====================================================================';
    RAISE NOTICE 'Database migration fix completed successfully!';
    RAISE NOTICE 'You can now run your application safely.';
    RAISE NOTICE '=====================================================================';
END $$; 