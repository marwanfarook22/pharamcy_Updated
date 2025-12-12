# Authentication & Authorization Documentation

Complete guide to authentication and authorization in the Pharmacy Inventory Management System.

## Overview

The system uses **JWT (JSON Web Tokens)** for authentication and **Role-Based Access Control (RBAC)** for authorization.

## Authentication Flow

### 1. User Registration

**Endpoint**: `POST /api/auth/register`

**Process:**

1. User submits registration form
2. Backend validates input
3. Password is hashed using BCrypt
4. User account is created
5. JWT token is generated and returned

**Request:**

```json
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "password123",
  "phone": "1234567890",
  "role": "Customer"
}
```

**Response:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "john@example.com",
  "fullName": "John Doe",
  "role": "Customer",
  "userId": 1
}
```

### 2. User Login

**Endpoint**: `POST /api/auth/login`

**Process:**

1. User submits credentials
2. Backend validates email and password
3. Password is verified using BCrypt
4. JWT token is generated and returned

**Request:**

```json
{
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "john@example.com",
  "fullName": "John Doe",
  "role": "Customer",
  "userId": 1
}
```

### 3. Token Usage

After receiving the token, include it in subsequent requests:

```
Authorization: Bearer <your-jwt-token>
```

## JWT Token Structure

### Token Claims

The JWT token contains the following claims:

```json
{
  "sub": "1", // User ID (Subject)
  "email": "john@example.com", // User email
  "role": "Customer", // User role
  "name": "John Doe", // User full name
  "iat": 1234567890, // Issued at timestamp
  "exp": 1234571490, // Expiration timestamp
  "iss": "PharmacyInventoryAPI", // Issuer
  "aud": "PharmacyInventoryClient" // Audience
}
```

### Token Configuration

Configured in `appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForPharmacyInventorySystem2024!",
    "Issuer": "PharmacyInventoryAPI",
    "Audience": "PharmacyInventoryClient",
    "ExpirationInMinutes": 60
  }
}
```

**Token Expiration**: 60 minutes (configurable)

## Password Security

### BCrypt Hashing

Passwords are hashed using **BCrypt.Net-Next**:

```csharp
// Hashing password
string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

// Verifying password
bool isValid = BCrypt.Net.BCrypt.Verify(password, passwordHash);
```

### Security Features

- **Salt**: BCrypt automatically generates unique salts
- **Cost Factor**: Default cost factor (10 rounds)
- **One-Way Hashing**: Passwords cannot be decrypted
- **Timing Attack Protection**: Constant-time comparison

## Authorization

### Role-Based Access Control (RBAC)

The system has three roles:

1. **Admin**

   - Full system access
   - User management
   - All CRUD operations

2. **Pharmacist**

   - Inventory management
   - Order management
   - Medicine management
   - Cannot manage users

3. **Customer**
   - Browse and purchase
   - View own orders
   - Product reviews
   - Refund requests

### Authorization Attributes

#### Require Authentication

```csharp
[Authorize]
public class MedicinesController : ControllerBase
{
    // All endpoints require authentication
}
```

#### Require Specific Roles

```csharp
[Authorize(Roles = "Admin,Pharmacist")]
[HttpPost]
public async Task<IActionResult> CreateMedicine(...)
{
    // Only Admin and Pharmacist can access
}
```

#### Role-Based Endpoint Access

```csharp
[HttpGet]
public async Task<IActionResult> GetOrders(...)
{
    var isAdmin = User.IsInRole("Admin") || User.IsInRole("Pharmacist");

    if (!isAdmin)
    {
        // Customers can only see their own orders
        query = query.Where(o => o.UserId == userId);
    }
}
```

## Frontend Authentication

### Token Storage

Tokens are stored in `localStorage`:

```javascript
// Store token after login
localStorage.setItem("token", response.data.token);
localStorage.setItem("user", JSON.stringify(response.data));

// Retrieve token
const token = localStorage.getItem("token");

// Remove token on logout
localStorage.removeItem("token");
localStorage.removeItem("user");
```

### Axios Interceptor

Automatic token injection via Axios interceptor:

```javascript
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});
```

### Auth Context

React Context for authentication state:

```jsx
const { user, token, login, logout, isAuthenticated } = useAuth();
```

**Usage:**

```jsx
// Login
await login(email, password);

// Logout
logout();

// Check authentication
if (isAuthenticated) {
  // Show authenticated content
}
```

## Protected Routes

### Frontend Protection

```jsx
<ProtectedRoute roles={["Admin", "Pharmacist"]}>
  <AdminDashboard />
</ProtectedRoute>
```

**ProtectedRoute Component:**

- Checks if user is authenticated
- Verifies user has required roles
- Redirects to login if not authorized

### Backend Protection

All protected endpoints require:

1. Valid JWT token in Authorization header
2. Token not expired
3. User has required role (if specified)

## Error Handling

### Authentication Errors

**401 Unauthorized** - Returned when:

- Token is missing
- Token is invalid
- Token is expired

**Response:**

```json
{
  "message": "Invalid email or password"
}
```

### Authorization Errors

**403 Forbidden** - Returned when:

- User doesn't have required role
- User tries to access another user's resource

**Response:**

```json
{
  "message": "Access denied"
}
```

## Token Refresh

Currently, tokens do not auto-refresh. When a token expires:

1. User receives 401 Unauthorized
2. Frontend redirects to login
3. User must login again

**Future Enhancement**: Implement refresh tokens for seamless token renewal.

## Security Best Practices

### 1. Token Storage

- ✅ Store tokens in `localStorage` (current implementation)
- ⚠️ Consider `httpOnly` cookies for enhanced security (future)

### 2. Token Transmission

- ✅ Always use HTTPS in production
- ✅ Include token in Authorization header
- ❌ Never include token in URL parameters

### 3. Password Requirements

**Current**: No enforced requirements

**Recommended**:

- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- At least one special character

### 4. Token Expiration

- Current: 60 minutes
- Consider shorter expiration for sensitive operations
- Implement refresh tokens for better UX

### 5. Rate Limiting

**Current**: No rate limiting

**Recommended**: Implement rate limiting for:

- Login attempts
- Registration attempts
- API requests

## Testing Authentication

### Using Swagger UI

1. Open Swagger UI: `https://localhost:5001/swagger`
2. Click "Authorize" button
3. Enter: `Bearer <your-token>`
4. Click "Authorize"
5. Test protected endpoints

### Using cURL

```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@pharmacy.com","password":"Admin123!"}'

# Use token
curl -X GET http://localhost:5000/api/medicines \
  -H "Authorization: Bearer <token>"
```

### Using Postman

1. Create POST request to `/api/auth/login`
2. Add credentials in body
3. Copy token from response
4. Add token to Authorization header: `Bearer <token>`
5. Test protected endpoints

## Default Test Credentials

After database seeding:

**Admin:**

- Email: `admin@pharmacy.com`
- Password: `Admin123!`

**Pharmacist:**

- Email: `pharmacist@pharmacy.com`
- Password: `Pharmacist123!`

**Customer:**

- Email: `customer@example.com`
- Password: `Customer123!`

## Troubleshooting

### Issue: Token Expired

**Symptoms**: 401 Unauthorized errors

**Solution**:

- Login again to get new token
- Implement token refresh (future)

### Issue: Invalid Token

**Symptoms**: 401 Unauthorized errors

**Solution**:

- Verify token format: `Bearer <token>`
- Check token hasn't been tampered with
- Ensure token is from correct issuer

### Issue: Access Denied

**Symptoms**: 403 Forbidden errors

**Solution**:

- Verify user has required role
- Check authorization attributes on endpoint
- Ensure user is accessing own resources (for customer endpoints)

### Issue: Token Not Sent

**Symptoms**: 401 Unauthorized errors

**Solution**:

- Check Axios interceptor is configured
- Verify token is in localStorage
- Check Authorization header format

## Configuration

### Backend Configuration

`appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForPharmacyInventorySystem2024!",
    "Issuer": "PharmacyInventoryAPI",
    "Audience": "PharmacyInventoryClient",
    "ExpirationInMinutes": 60
  }
}
```

**Important**: Change `SecretKey` in production!

### Frontend Configuration

No special configuration needed. Token handling is automatic via interceptors.

## Production Considerations

### 1. Secret Key

- Use strong, randomly generated secret key
- Store in environment variables or secure key vault
- Never commit to version control

### 2. HTTPS

- Always use HTTPS in production
- Configure SSL certificates
- Enforce HTTPS redirects

### 3. Token Security

- Consider shorter expiration times
- Implement refresh tokens
- Use httpOnly cookies (optional)

### 4. Rate Limiting

- Implement rate limiting
- Prevent brute force attacks
- Monitor suspicious activity

### 5. Logging

- Log authentication attempts
- Log authorization failures
- Monitor for security threats

---

For more information:

- [API Documentation](API_DOCUMENTATION.md)
- [Getting Started Guide](GETTING_STARTED.md)
- [Deployment Guide](DEPLOYMENT.md)
