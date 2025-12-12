# Troubleshooting Guide

Common issues and solutions for the Pharmacy Inventory Management System.

## Table of Contents

1. [Database Issues](#database-issues)
2. [Backend Issues](#backend-issues)
3. [Frontend Issues](#frontend-issues)
4. [Authentication Issues](#authentication-issues)
5. [API Issues](#api-issues)
6. [Performance Issues](#performance-issues)
7. [Deployment Issues](#deployment-issues)

## Database Issues

### Issue: Cannot Connect to Database

**Symptoms:**

- Error: "Unable to connect to database"
- Connection timeout
- "Access denied" error

**Solutions:**

1. **Check MySQL Service**

   ```bash
   # Windows (XAMPP)
   # Check XAMPP Control Panel - MySQL should be running

   # Linux
   sudo systemctl status mysql
   sudo systemctl start mysql
   ```

2. **Verify Connection String**

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=smart_inventory_db;User=root;Password=;Port=3306;"
     }
   }
   ```

   - Check server name (localhost or IP)
   - Verify database name exists
   - Check username and password
   - Verify port (default: 3306)

3. **Check Database Exists**

   ```sql
   SHOW DATABASES;
   ```

   If database doesn't exist:

   ```sql
   CREATE DATABASE smart_inventory_db;
   ```

4. **Check User Permissions**

   ```sql
   GRANT ALL PRIVILEGES ON smart_inventory_db.* TO 'root'@'localhost';
   FLUSH PRIVILEGES;
   ```

5. **Check Firewall**
   - Ensure port 3306 is not blocked
   - Check Windows Firewall or iptables

---

### Issue: Migration Fails

**Symptoms:**

- Error during `dotnet ef database update`
- "Table already exists" error
- Foreign key constraint errors

**Solutions:**

1. **Check EF Core Tools Installed**

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef --version
   ```

2. **Check Database Connection**

   - Verify connection string is correct
   - Ensure database is accessible

3. **Check Existing Tables**

   ```sql
   SHOW TABLES;
   ```

   If tables exist but migration fails:

   ```bash
   # Remove last migration
   dotnet ef migrations remove

   # Or drop and recreate database (WARNING: Data loss)
   DROP DATABASE smart_inventory_db;
   CREATE DATABASE smart_inventory_db;
   dotnet ef database update
   ```

4. **Check Migration Files**

   - Ensure migration files are in `Migrations/` folder
   - Verify migration files are not corrupted

5. **Use Verbose Mode**
   ```bash
   dotnet ef database update --verbose
   ```
   This shows detailed error messages.

---

### Issue: Foreign Key Constraint Errors

**Symptoms:**

- "Cannot delete or update a parent row"
- Foreign key constraint violation

**Solutions:**

1. **Check Dependencies**

   - Ensure no child records exist
   - Delete child records first

2. **Check Cascade Settings**

   - Review foreign key constraints in `AppDbContext.cs`
   - Some relationships use CASCADE, others use RESTRICT

3. **Delete in Correct Order**
   - Delete child records first
   - Then delete parent records

---

## Backend Issues

### Issue: Application Won't Start

**Symptoms:**

- Error on startup
- Application crashes immediately
- Port already in use

**Solutions:**

1. **Check .NET SDK Version**

   ```bash
   dotnet --version
   ```

   Should be 8.0.x

2. **Check Dependencies**

   ```bash
   dotnet restore
   ```

3. **Check Port Availability**

   - Default ports: 5000 (HTTP), 5001 (HTTPS)
   - Change port in `Properties/launchSettings.json` if needed

4. **Check Configuration**

   - Verify `appsettings.json` exists
   - Check connection string is valid
   - Verify JWT settings are configured

5. **Check Logs**
   - Check console output for errors
   - Check application logs

---

### Issue: Swagger Not Loading

**Symptoms:**

- Swagger UI shows error
- "Failed to load API definition"

**Solutions:**

1. **Check Development Environment**

   ```csharp
   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI();
   }
   ```

   Ensure you're running in Development mode.

2. **Check HTTPS**

   - Swagger may require HTTPS
   - Try: `https://localhost:5001/swagger`

3. **Check CORS**
   - Verify CORS is configured
   - Check CORS policy name matches

---

### Issue: Seed Data Not Loading

**Symptoms:**

- Database is empty after startup
- No default users/categories

**Solutions:**

1. **Check Seeder Execution**

   - Check `Program.cs` for seeder call
   - Verify seeder only runs if tables are empty

2. **Check Database State**

   ```sql
   SELECT COUNT(*) FROM Users;
   ```

   If tables have data, seeder won't run.

3. **Manually Trigger Seeder**
   - Clear specific tables
   - Restart application

---

## Frontend Issues

### Issue: Frontend Can't Connect to Backend

**Symptoms:**

- "Network Error" in browser console
- API calls fail
- CORS errors

**Solutions:**

1. **Check Backend is Running**

   - Verify backend is running on port 5000
   - Check backend logs for errors

2. **Check API URL**

   ```javascript
   // Check in services/api.js
   const API_BASE_URL = import.meta.env.VITE_API_URL || "/api";
   ```

   - Verify environment variable is set
   - Check proxy configuration in `vite.config.js`

3. **Check CORS Configuration**

   ```csharp
   // Backend Program.cs
   policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
   ```

   - Ensure frontend origin is in CORS policy
   - Check CORS is enabled

4. **Check Proxy Configuration**
   ```javascript
   // vite.config.js
   proxy: {
     '/api': {
       target: 'http://localhost:5000',
       changeOrigin: true
     }
   }
   ```

---

### Issue: Build Fails

**Symptoms:**

- `npm run build` fails
- Type errors
- Module not found errors

**Solutions:**

1. **Clear Cache**

   ```bash
   rm -rf node_modules dist
   npm install
   npm run build
   ```

2. **Check Node Version**

   ```bash
   node --version
   ```

   Should be 18+ for React 18

3. **Check Dependencies**

   ```bash
   npm install
   ```

4. **Check for Type Errors**
   - Fix TypeScript errors
   - Check ESLint warnings

---

### Issue: Routes Not Working

**Symptoms:**

- 404 errors on routes
- Routes not loading

**Solutions:**

1. **Check React Router Configuration**

   - Verify routes are defined in `App.jsx`
   - Check route paths are correct

2. **Check Web Server Configuration**

   - For production, configure URL rewrite
   - All routes should serve `index.html`

3. **Check Base Path**
   - Verify base path in router configuration
   - Check if app is served from subdirectory

---

## Authentication Issues

### Issue: Token Expired

**Symptoms:**

- 401 Unauthorized errors
- User logged out unexpectedly

**Solutions:**

1. **Check Token Expiration**

   - Default: 60 minutes
   - Login again to get new token

2. **Implement Token Refresh** (Future)
   - Add refresh token mechanism
   - Auto-refresh before expiration

---

### Issue: Invalid Token

**Symptoms:**

- 401 Unauthorized errors
- "Invalid token" message

**Solutions:**

1. **Check Token Format**

   ```
   Authorization: Bearer <token>
   ```

   - Ensure "Bearer " prefix
   - No extra spaces

2. **Check Token Storage**

   ```javascript
   const token = localStorage.getItem("token");
   ```

   - Verify token is stored correctly
   - Check token hasn't been corrupted

3. **Check Secret Key**
   - Verify JWT secret key matches
   - Check `appsettings.json` configuration

---

### Issue: Access Denied (403)

**Symptoms:**

- 403 Forbidden errors
- "Access denied" message

**Solutions:**

1. **Check User Role**

   - Verify user has required role
   - Check role in token claims

2. **Check Authorization Attributes**

   ```csharp
   [Authorize(Roles = "Admin,Pharmacist")]
   ```

   - Verify endpoint requires correct role
   - Check user role matches

3. **Check Resource Ownership**
   - For customer endpoints, verify user owns resource
   - Check user ID matches

---

## API Issues

### Issue: Endpoint Returns 404

**Symptoms:**

- 404 Not Found errors
- Endpoint not found

**Solutions:**

1. **Check Route Configuration**

   ```csharp
   [Route("api/[controller]")]
   ```

   - Verify route attribute
   - Check controller name

2. **Check HTTP Method**

   - Verify correct HTTP method (GET, POST, etc.)
   - Check method attribute matches

3. **Check Base URL**
   - Verify API base URL is correct
   - Check proxy configuration

---

### Issue: Validation Errors

**Symptoms:**

- 400 Bad Request
- Model validation errors

**Solutions:**

1. **Check Request Body**

   - Verify JSON format is correct
   - Check required fields are present

2. **Check Data Types**

   - Verify data types match model
   - Check date formats

3. **Check Validation Rules**
   - Review model validation attributes
   - Ensure data meets requirements

---

## Performance Issues

### Issue: Slow Database Queries

**Symptoms:**

- Slow API responses
- Database timeouts

**Solutions:**

1. **Add Indexes**

   ```sql
   CREATE INDEX idx_expiry_date ON MedicineBatches(ExpiryDate);
   ```

2. **Optimize Queries**

   - Use `Include()` for eager loading
   - Avoid N+1 queries
   - Use projections to DTOs

3. **Check Database Size**
   - Large tables may need optimization
   - Consider archiving old data

---

### Issue: Slow Frontend Loading

**Symptoms:**

- Slow page loads
- Laggy UI

**Solutions:**

1. **Optimize Bundle Size**

   ```bash
   npm run build
   # Check bundle size
   ```

2. **Enable Code Splitting**

   - Use lazy loading for routes
   - Split large components

3. **Optimize Images**
   - Compress images
   - Use appropriate formats
   - Lazy load images

---

## Deployment Issues

### Issue: Application Won't Start in Production

**Solutions:**

1. **Check .NET Runtime**

   - Verify .NET 8.0 Runtime is installed
   - Not just SDK

2. **Check Configuration**

   - Verify `appsettings.Production.json`
   - Check environment variables

3. **Check Permissions**
   - Verify application has file permissions
   - Check database access

---

### Issue: Database Connection Fails in Production

**Solutions:**

1. **Check Connection String**

   - Verify production connection string
   - Check credentials are correct

2. **Check Network**

   - Verify database server is accessible
   - Check firewall rules

3. **Check SSL**
   - Some databases require SSL
   - Configure SSL in connection string

---

## General Troubleshooting Tips

### 1. Check Logs

- **Backend**: Check console output or log files
- **Frontend**: Check browser console (F12)
- **Database**: Check MySQL error logs

### 2. Verify Configuration

- Check all configuration files
- Verify environment variables
- Check connection strings

### 3. Test Incrementally

- Test database connection
- Test backend API
- Test frontend separately
- Test integration

### 4. Clear Cache

- Clear browser cache
- Clear npm cache: `npm cache clean --force`
- Clear .NET cache: `dotnet clean`

### 5. Restart Services

- Restart MySQL service
- Restart backend application
- Restart frontend dev server

---

## Getting Help

If you're still experiencing issues:

1. **Check Documentation**

   - Review relevant documentation
   - Check API documentation

2. **Search Issues**

   - Search existing GitHub issues
   - Check if issue is already reported

3. **Create Issue**
   - Provide detailed error messages
   - Include steps to reproduce
   - Include environment details

---

For more information:

- [Getting Started Guide](GETTING_STARTED.md)
- [API Documentation](API_DOCUMENTATION.md)
- [Deployment Guide](DEPLOYMENT.md)
