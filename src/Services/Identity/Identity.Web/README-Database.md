# Database Setup Guide

## PostgreSQL Setup

### Option 1: Local PostgreSQL Installation

1. **Install PostgreSQL:**
   - Download from: https://www.postgresql.org/download/
   - Install with default settings
   - Set password for 'postgres' user to `admin`

2. **Create Database:**
   ```sql
   CREATE DATABASE "STEMifyIdentity";
   ```

3. **Update Connection String:**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=STEMifyIdentity;Username=postgres;Password=admin"
   }
   ```

### Option 2: Docker PostgreSQL

1. **Run PostgreSQL in Docker:**
   ```bash
   docker run --name stemify-postgres \
     -e POSTGRES_PASSWORD=admin \
     -e POSTGRES_DB=STEMifyIdentity \
     -p 5432:5432 \
     -d postgres:16
   ```

2. **Connection String (same as above):**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=STEMifyIdentity;Username=postgres;Password=admin"
   }
   ```

### Option 3: Use Aspire (Recommended)

1. **Run via AppHost:**
   ```bash
   cd src/Services/STEMify-Backend/STEMify-Backend.AppHost
   dotnet run
   ```
   
   Aspire will automatically:
   - Start PostgreSQL container
   - Create database
   - Configure connection strings
   - Apply migrations

## Running the Application

### Standalone Mode:
```bash
cd src/Services/Identity/Identity.Web
dotnet run
```

### Aspire Mode:
```bash
cd src/Services/STEMify-Backend/STEMify-Backend.AppHost
dotnet run
```

## Default Test Users

After successful migration and seeding:

- **Admin**: admin@stemify.com / Admin123!
- **Teacher**: teacher@stemify.com / Teacher123!  
- **Student**: student@stemify.com / Student123!

## Troubleshooting

### Common Issues:

1. **Password authentication failed:**
   - Check PostgreSQL password in connection string
   - Ensure PostgreSQL is running
   - Verify user permissions

2. **Database does not exist:**
   - Create database manually or let migrations create it
   - Check database name in connection string

3. **Connection refused:**
   - Verify PostgreSQL is running on port 5432
   - Check firewall settings
   - Ensure correct host in connection string

### Reset Database:
```sql
DROP DATABASE IF EXISTS "STEMifyIdentity";
CREATE DATABASE "STEMifyIdentity";
```

Then restart the application to re-run migrations and seeding. 