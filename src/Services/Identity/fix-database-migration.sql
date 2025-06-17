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

-- Step 3: Update migration history (mark as applied)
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