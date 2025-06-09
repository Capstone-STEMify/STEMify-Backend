# 🧹 Clean Database Restart Guide - Best Practices

## 🎯 **When to Use This Guide**
- After migration architecture changes (Web → Infrastructure)
- When experiencing role/seed data issues
- When migrations are conflicting
- For clean development environment setup

---

## 🚀 **Method 1: Environment Variable Reset (Recommended)**

### **Step 1: Set Environment Variable**
```bash
# Windows PowerShell
$env:FORCE_DB_RECREATE="true"

# Windows CMD
set FORCE_DB_RECREATE=true

# Linux/macOS
export FORCE_DB_RECREATE=true
```

### **Step 2: Start AppHost**
```bash
cd src/Services/STEMify-Backend/STEMify-Backend.AppHost
dotnet run
```

### **Step 3: Clean Up Environment Variable**
```bash
# Windows PowerShell
Remove-Item Env:FORCE_DB_RECREATE

# Windows CMD  
set FORCE_DB_RECREATE=

# Linux/macOS
unset FORCE_DB_RECREATE
```

---

## 🐳 **Method 2: Complete Docker Reset**

### **Clean All Docker Resources:**
```bash
# Stop AppHost first
# Ctrl+C or stop the application

# Remove all containers, networks, images, and volumes
docker system prune -a --volumes

# Verify cleanup
docker ps -a
docker volume ls
docker image ls
```

### **Restart AppHost:**
```bash
cd src/Services/STEMify-Backend/STEMify-Backend.AppHost
dotnet run
```

---

## 🛠️ **Method 3: Manual Migration Reset**

### **Reset Migrations Only:**
```bash
cd src/Services/Identity/Identity.Infrastructure

# Remove migration (if needed)
dotnet ef migrations remove --startup-project ../Identity.Web

# Recreate migration  
dotnet ef migrations add InitialCreate --startup-project ../Identity.Web

# Apply to database
dotnet ef database update --startup-project ../Identity.Web
```

---

## ✅ **Verification Steps**

### **1. Check Database Connection:**
```bash
# Look for these logs in AppHost console:
[INF] 🎯 Database Mode: Aspire Container (STEMifyIdentity)
[INF] ✅ Database initialized successfully!
```

### **2. Verify Roles Seeded:**
```sql
-- Connect to PostgreSQL (pgAdmin or psql)
SELECT * FROM "AspNetRoles";

-- Should show:
-- Admin, Student, Teacher, Staff
```

### **3. Check Applied Migrations:**
```sql
SELECT * FROM "__EFMigrationsHistory";

-- Should only show Infrastructure migrations:
-- 20250604160856_ValueObjectMappingConfiguration
```

### **4. Test Identity Service:**
```bash
# Should start without errors
# Check Identity endpoint: https://localhost:7001
```

---

## 🏗️ **Architecture Benefits**

### ✅ **Clean Separation:**
- ✅ **Migrations**: Infrastructure project only
- ✅ **No conflicts**: Old Web migrations removed  
- ✅ **Version control**: Single source of truth
- ✅ **Maintainable**: Clear architecture boundaries

### ✅ **Environment Safety:**
- ✅ **Development**: Force recreate with env var
- ✅ **Production**: No automatic deletion
- ✅ **Controlled**: Explicit opt-in behavior
- ✅ **Logged**: Clear visibility of operations

---

## 📊 **Expected Results**

### **Database Schema:**
```sql
Tables Created:
├── AspNetUsers              (Identity tables)
├── AspNetRoles              (with Staff role ✅)
├── Users                    (Domain entities with Value Objects)
├── StudentProfiles          (FullName as VARCHAR(100))
├── TeacherProfiles          (FullName as VARCHAR(100))
└── OpenIddict tables        (OAuth/OIDC)
```

### **Seeded Roles:**
```sql
AspNetRoles:
├── Admin    (ADMIN)
├── Student  (STUDENT)  
├── Teacher  (TEACHER)
└── Staff    (STAFF)     ← This should appear ✅
```

---

## 🔧 **Troubleshooting**

### **Issue: Staff role still missing**
```bash
# 1. Check migration contains seed data
grep -r "Staff.*STAFF" src/Services/Identity/Identity.Infrastructure/Migrations/

# 2. Verify environment variable is working
echo $FORCE_DB_RECREATE  # Should be 'true'

# 3. Check AppHost logs for deletion message
# Look for: "🗑️ Database deleted successfully."
```

### **Issue: Connection errors**
```bash
# 1. Verify PostgreSQL container
docker ps | grep postgres

# 2. Check connection string
# AppHost logs: "🔗 Connection: Host=..."

# 3. Wait longer for container startup
# PostgreSQL needs ~30 seconds to be ready
```

---

## 🎯 **Best Practices Summary**

1. **✅ Always use Infrastructure migrations** (not Web project)
2. **✅ Clean old migrations** before architecture changes
3. **✅ Use environment variables** for controlled operations
4. **✅ Verify seeded data** after reset
5. **✅ Document the process** for team consistency

**This approach ensures clean, maintainable, and professional database management.** 🚀 