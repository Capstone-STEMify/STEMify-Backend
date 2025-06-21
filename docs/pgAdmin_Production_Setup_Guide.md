# pgAdmin Production Setup Guide for STEMify

## Overview

This guide explains how to deploy and use pgAdmin for database administration in STEMify's Azure Container Apps production environment.

## 🚀 Quick Deployment

### Option 1: Using PowerShell Script (Recommended)

```powershell
# Deploy with default settings
.\scripts\deploy-pgadmin.ps1

# Deploy with custom passwords
.\scripts\deploy-pgadmin.ps1 -Password "MySecureAdmin123!" -PostgresPassword "MySecureDB123!"
```

### Option 2: Manual Azure Deployment

```bash
# Set environment variables
export PGADMIN_PASSWORD="admin"
export POSTGRES_PASSWORD="admin"

# Deploy pgAdmin service
azd deploy pgadmin --no-prompt
```

### Option 3: Deploy All Services Including pgAdmin

```bash
# Deploy entire application including pgAdmin
azd deploy --no-prompt
```

## 🌐 Accessing pgAdmin

After successful deployment:

1. **Get pgAdmin URL:**
   ```bash
   azd show --output table
   # Look for pgadmin service endpoint
   ```

2. **Access pgAdmin:**
   - URL: `https://pgadmin.<your-container-apps-domain>`
   - Email: `admin@stemify.com`
   - Password: Your configured `PGADMIN_PASSWORD`

## 🗄️ Database Server Configuration

Once logged into pgAdmin, add PostgreSQL servers:

### Server 1: STEMify Identity Database
- **Name:** STEMify Identity
- **Host:** `stemify-postgres`
- **Port:** `5432`
- **Username:** `postgres`
- **Password:** Your `POSTGRES_PASSWORD`
- **Database:** `stemifyidentity`

### Server 2: STEMify Classroom Database
- **Name:** STEMify Classroom
- **Host:** `stemify-postgres`
- **Port:** `5432`
- **Username:** `postgres`
- **Password:** Your `POSTGRES_PASSWORD`
- **Database:** `stemifyclassroom`

### Server 3: STEMify Resource Database
- **Name:** STEMify Resource
- **Host:** `stemify-postgres`
- **Port:** `5432`
- **Username:** `postgres`
- **Password:** Your `POSTGRES_PASSWORD`
- **Database:** `stemifyresource`

## 🔒 Security Considerations

### Production Security Checklist

- [ ] **Strong Passwords:** Use complex passwords for both pgAdmin and PostgreSQL
- [ ] **Environment Variables:** Store passwords in Azure Key Vault or GitHub Secrets
- [ ] **Network Security:** pgAdmin is accessible via HTTPS only
- [ ] **Access Control:** Consider IP restrictions if needed
- [ ] **Regular Updates:** Monitor for pgAdmin security updates

### Environment Variables Security

```yaml
# In GitHub Secrets or Azure Key Vault
PGADMIN_PASSWORD: "YourSecureAdminPassword123!"
POSTGRES_PASSWORD: "YourSecureDBPassword123!"
```

### Recommended Password Policy

```
- Minimum 12 characters
- Mix of uppercase, lowercase, numbers, symbols
- Avoid dictionary words
- Rotate regularly
- Use unique passwords for each environment
```

## 📊 Database Administration Tasks

### Common Tasks in pgAdmin

1. **View Database Tables:**
   ```sql
   SELECT table_name FROM information_schema.tables 
   WHERE table_schema = 'public';
   ```

2. **Check User Data:**
   ```sql
   -- Identity database
   SELECT "Id", "UserName", "Email", "EmailConfirmed" 
   FROM "AspNetUsers" LIMIT 10;
   ```

3. **Backup Database:**
   - Right-click database → Backup
   - Choose format and options
   - Download backup file

4. **Monitor Performance:**
   ```sql
   -- Check active connections
   SELECT * FROM pg_stat_activity;
   
   -- Check database size
   SELECT pg_size_pretty(pg_database_size('stemifyidentity'));
   ```

## 🛠️ Troubleshooting

### pgAdmin Won't Start

1. **Check Container Status:**
   ```bash
   az containerapp show --name pgadmin --resource-group <your-rg> --query "properties.runningStatus"
   ```

2. **View Container Logs:**
   ```bash
   az containerapp logs show --name pgadmin --resource-group <your-rg>
   ```

3. **Restart Container:**
   ```bash
   az containerapp revision restart --name pgadmin --resource-group <your-rg>
   ```

### Cannot Connect to PostgreSQL

1. **Verify PostgreSQL is Running:**
   ```bash
   azd show --output table
   # Check stemify-postgres status
   ```

2. **Check Network Connectivity:**
   - Ensure both pgAdmin and PostgreSQL are in same Container Apps Environment
   - Use internal hostname: `stemify-postgres`
   - Port should be `5432`

3. **Verify Credentials:**
   ```bash
   # Check environment variables
   azd env get-values
   ```

### Password Authentication Failed

1. **Sync Passwords:**
   ```bash
   # Use the fix script to sync all passwords
   .\scripts\fix-postgres-auth.ps1 -Password "YourPassword"
   ```

2. **Manual Password Reset:**
   ```bash
   # Set consistent passwords
   azd env set POSTGRES_PASSWORD "YourNewPassword"
   azd env set PGADMIN_PASSWORD "YourAdminPassword"
   
   # Redeploy PostgreSQL first
   azd deploy stemify-postgres --no-prompt
   
   # Then redeploy pgAdmin
   azd deploy pgadmin --no-prompt
   ```

## 🔄 Maintenance

### Regular Maintenance Tasks

1. **Weekly:**
   - Check disk usage in databases
   - Review slow query logs
   - Backup critical data

2. **Monthly:**
   - Update pgAdmin container image
   - Review access logs
   - Rotate passwords if needed

3. **Quarterly:**
   - Full database backup
   - Performance review
   - Security audit

### Updating pgAdmin

```bash
# Update pgAdmin container
azd deploy pgadmin --no-prompt
```

### Removing pgAdmin

```bash
# Remove pgAdmin from production
az containerapp delete --name pgadmin --resource-group <your-rg> --yes
```

## 📚 Additional Resources

- [pgAdmin Documentation](https://www.pgadmin.org/docs/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Azure Container Apps Documentation](https://docs.microsoft.com/en-us/azure/container-apps/)
- [STEMify Database Schema Documentation](./DATABASE_SCHEMA.md)

## 🆘 Emergency Procedures

### Production Database Emergency Access

If pgAdmin is unavailable but you need immediate database access:

```bash
# Direct container shell access
az containerapp exec --name stemify-postgres --resource-group <your-rg> --command "/bin/bash"

# Inside container, use psql
psql -U postgres -d stemifyidentity
```

### Quick Database Health Check

```sql
-- Check all databases
SELECT datname, numbackends, xact_commit, xact_rollback 
FROM pg_stat_database;

-- Check replication status (if applicable)
SELECT * FROM pg_stat_replication;
``` 