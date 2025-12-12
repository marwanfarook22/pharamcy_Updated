# System Architecture

This document describes the overall architecture of the Smart Inventory & Expiry Management - Pharmacy Store System.

## Overview

The system follows a **three-tier architecture** pattern:

- **Presentation Layer**: React frontend application
- **Business Logic Layer**: ASP.NET Core Web API
- **Data Layer**: MySQL database with Entity Framework Core

```
┌─────────────────────────────────────────────────────────┐
│                    Presentation Layer                    │
│              React Frontend (Port 3000)                 │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │Components│  │ Context  │  │ Services │            │
│  └──────────┘  └──────────┘  └──────────┘            │
└──────────────────────┬──────────────────────────────────┘
                       │ HTTP/REST API
                       │ (JWT Authentication)
┌──────────────────────┴──────────────────────────────────┐
│                  Business Logic Layer                    │
│          ASP.NET Core Web API (Port 5000)               │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │Controllers│ │ Services │  │   DTOs   │            │
│  └──────────┘  └──────────┘  └──────────┘            │
└──────────────────────┬──────────────────────────────────┘
                       │ Entity Framework Core
                       │ (ORM)
┌──────────────────────┴──────────────────────────────────┐
│                     Data Layer                           │
│              MySQL Database (Port 3306)                 │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐            │
│  │  Tables  │  │Relations│  │ Indexes  │            │
│  └──────────┘  └──────────┘  └──────────┘            │
└─────────────────────────────────────────────────────────┘
```

## Backend Architecture

### Technology Stack

- **Framework**: ASP.NET Core 8.0
- **ORM**: Entity Framework Core 8.0 (Pomelo provider for MySQL)
- **Authentication**: JWT Bearer Tokens
- **API Style**: RESTful API
- **Documentation**: Swagger/OpenAPI

### Project Structure

```
PharmacyInventory.API/
├── Controllers/          # API Controllers (18 controllers)
│   ├── AuthController.cs
│   ├── MedicinesController.cs
│   ├── BatchesController.cs
│   ├── OrdersController.cs
│   └── ... (15 more controllers)
├── Models/              # Entity Models (Domain Models)
│   ├── User.cs
│   ├── Medicine.cs
│   ├── MedicineBatch.cs
│   ├── Order.cs
│   └── ... (15 more models)
├── DTOs/                # Data Transfer Objects
│   ├── AuthDTOs.cs
│   ├── MedicineDTOs.cs
│   ├── OrderDTOs.cs
│   └── ... (15 more DTO files)
├── Data/                # Data Access Layer
│   ├── AppDbContext.cs  # EF Core DbContext
│   └── DbSeeder.cs      # Database seeding
├── Services/            # Business Logic Services
│   ├── IAuthService.cs
│   └── AuthService.cs
├── Migrations/          # EF Core Migrations
├── Program.cs           # Application entry point
└── appsettings.json     # Configuration
```

### Architecture Patterns

#### 1. **Repository Pattern (Implicit)**

- Entity Framework Core acts as the repository
- `AppDbContext` provides data access abstraction
- Controllers interact with `DbContext` directly

#### 2. **DTO Pattern**

- Separate DTOs for requests and responses
- Prevents over-posting and exposes only necessary data
- Located in `DTOs/` directory

#### 3. **Service Pattern**

- Business logic encapsulated in services
- Example: `AuthService` handles authentication logic
- Services are registered in `Program.cs`

#### 4. **Dependency Injection**

- Built-in DI container in ASP.NET Core
- Services registered in `Program.cs`
- Controllers receive dependencies via constructor injection

### Request Flow

```
Client Request
    │
    ├─► [Middleware Pipeline]
    │   ├─► HTTPS Redirection
    │   ├─► CORS
    │   ├─► Authentication (JWT)
    │   └─► Authorization (Roles)
    │
    ├─► [Controller]
    │   ├─► Validates request (ModelState)
    │   ├─► Calls Service/DbContext
    │   └─► Returns DTO response
    │
    ├─► [Service Layer] (if applicable)
    │   └─► Business logic processing
    │
    ├─► [DbContext]
    │   └─► Database operations via EF Core
    │
    └─► [Response]
        └─► JSON DTO returned to client
```

### Authentication & Authorization Flow

```
1. User Registration/Login
   │
   ├─► AuthController
   │   └─► AuthService
   │       ├─► Validates credentials
   │       ├─► Hashes password (BCrypt)
   │       └─► Generates JWT token
   │
2. Protected Endpoint Request
   │
   ├─► JWT Middleware
   │   ├─► Validates token
   │   ├─► Extracts claims (UserId, Role)
   │   └─► Sets User.Identity
   │
   └─► Authorization Filter
       └─► Checks role requirements
```

## Frontend Architecture

### Technology Stack

- **Framework**: React 18.2
- **Build Tool**: Vite 7.2
- **Routing**: React Router DOM 6.20
- **State Management**: React Context API
- **HTTP Client**: Axios
- **Styling**: Tailwind CSS 3.3
- **Forms**: React Hook Form
- **Icons**: FontAwesome

### Project Structure

```
frontend/
├── src/
│   ├── components/          # React Components
│   │   ├── admin/          # Admin dashboard components
│   │   ├── auth/           # Login/Register components
│   │   ├── cart/           # Shopping cart
│   │   ├── checkout/       # Checkout process
│   │   ├── medicines/      # Medicine listing
│   │   ├── products/       # Product details
│   │   ├── layout/         # Layout components (Navbar, Footer)
│   │   └── ... (more feature folders)
│   ├── context/            # React Context Providers
│   │   ├── AuthContext.jsx
│   │   └── ChatbotContext.jsx
│   ├── services/           # API Service Layer
│   │   └── api.js          # Axios instance and API methods
│   ├── utils/              # Utility Functions
│   │   ├── ProtectedRoute.jsx
│   │   ├── dateUtils.js
│   │   └── emailService.js
│   ├── App.jsx             # Main App component
│   ├── main.jsx            # Application entry point
│   └── index.css           # Global styles
├── public/                 # Static assets
├── package.json
├── vite.config.js          # Vite configuration
└── tailwind.config.js       # Tailwind CSS configuration
```

### Component Architecture

#### 1. **Component Organization**

- Feature-based folder structure
- Each feature has its own folder
- Shared components in `layout/`

#### 2. **State Management**

- **Context API** for global state (Auth, Chatbot)
- **Local State** (useState) for component-specific state
- **React Query** for server state caching (optional)

#### 3. **Routing**

- React Router for client-side routing
- Protected routes via `ProtectedRoute` component
- Role-based route access

### Data Flow

```
User Interaction
    │
    ├─► Component Event Handler
    │   │
    │   ├─► API Service Call (api.js)
    │   │   ├─► Axios Request
    │   │   ├─► JWT Token (from localStorage)
    │   │   └─► Error Handling
    │   │
    │   └─► Update State
    │       ├─► Context (global state)
    │       └─► Local State (component state)
    │
    └─► UI Update
        └─► Re-render Component
```

### API Integration Pattern

```javascript
// services/api.js - Centralized API configuration
const api = axios.create({
  baseURL: API_BASE_URL,
  headers: { "Content-Type": "application/json" },
});

// Request interceptor - adds JWT token
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Response interceptor - handles errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Redirect to login
    }
    return Promise.reject(error);
  }
);
```

## Database Architecture

### Database System

- **Database**: MySQL 8.0+
- **ORM**: Entity Framework Core (Code-First)
- **Provider**: Pomelo.EntityFrameworkCore.MySql

### Schema Design

#### Core Entities

1. **User** - System users (Admin, Pharmacist, Customer)
2. **Medicine** - Product catalog
3. **MedicineBatch** - Inventory batches with expiry dates
4. **Category** - Medicine categories
5. **Brand** - Medicine brands
6. **Supplier** - Suppliers
7. **Cart** - Shopping carts
8. **CartItem** - Cart items
9. **Order** - Customer orders
10. **OrderItem** - Order line items
11. **Payment** - Payment records
12. **Bill** - Invoices/bills
13. **Coupon** - Discount coupons
14. **ExpiryAlert** - Expiry notifications
15. **Message** - Admin-to-user messages
16. **Comment** - Product reviews
17. **RefundRequest** - Customer refunds
18. **SupplierReturnRequest** - Returns to suppliers
19. **BannerImage** - Banner images

### Relationships

```
User (1) ──< (N) Cart
User (1) ──< (N) Order
User (1) ──< (N) Comment
User (1) ──< (N) RefundRequest

Medicine (1) ──< (N) MedicineBatch
Medicine (1) ──< (N) CartItem
Medicine (1) ──< (N) OrderItem
Medicine (1) ──< (N) Comment

Category (1) ──< (N) Medicine
Brand (1) ──< (N) Medicine
Supplier (1) ──< (N) MedicineBatch

Order (1) ──< (N) OrderItem
Order (1) ──< (N) Payment
Order (1) ──< (N) Bill
Order (1) ──< (N) RefundRequest

Coupon (1) ──< (N) Order

MedicineBatch (1) ──< (N) OrderItem
MedicineBatch (1) ──< (N) ExpiryAlert
```

### Key Design Decisions

1. **FEFO Implementation**

   - Batches sorted by `ExpiryDate` when processing orders
   - Ensures oldest stock is sold first

2. **Expiry Alerts**

   - Automatic alert creation on batch create/update
   - Separate alerts for "Near Expiry" (30 days) and "Expired"
   - Resolvable alerts for tracking

3. **Stock Management**

   - Stock tracked at batch level
   - Total stock calculated from sum of batch quantities
   - Stock validation before cart addition

4. **Order Processing**
   - Orders created from cart
   - FEFO batch selection
   - Automatic bill generation
   - Coupon application

## Security Architecture

### Authentication

- **JWT Bearer Tokens**
- Token expiration: 60 minutes (configurable)
- Password hashing: BCrypt
- Token stored in localStorage (frontend)

### Authorization

- **Role-Based Access Control (RBAC)**
- Roles: Admin, Pharmacist, Customer
- Attribute-based authorization: `[Authorize(Roles = "Admin,Pharmacist")]`

### Data Protection

- **Input Validation**: Model validation in controllers
- **SQL Injection Protection**: EF Core parameterized queries
- **CORS Configuration**: Restricted to specific origins
- **HTTPS**: Enforced in production

## Deployment Architecture

### Development

```
┌─────────────┐         ┌─────────────┐         ┌─────────────┐
│   Browser   │ ──────► │  Frontend   │ ──────► │   Backend   │
│  (Port 3000)│         │  (Vite Dev) │         │  (Port 5000)│
└─────────────┘         └─────────────┘         └─────────────┘
                                                         │
                                                         ▼
                                                  ┌─────────────┐
                                                  │   MySQL     │
                                                  │  (Port 3306)│
                                                  └─────────────┘
```

### Production (Recommended)

```
┌─────────────┐         ┌─────────────┐         ┌─────────────┐
│   CDN/      │ ──────► │  Frontend   │         │   Backend   │
│  Static Host│         │  (Built)    │         │  (Kestrel)  │
└─────────────┘         └─────────────┘         └─────────────┘
                                                         │
                                                         ▼
                                                  ┌─────────────┐
                                                  │   MySQL     │
                                                  │  (Server)   │
                                                  └─────────────┘
```

## Performance Considerations

1. **Database Indexing**

   - Indexes on foreign keys
   - Unique indexes on email, coupon codes
   - Indexes on frequently queried fields

2. **EF Core Optimizations**

   - Eager loading with `Include()`
   - Query projection to DTOs
   - Asynchronous operations

3. **Frontend Optimizations**
   - Code splitting (Vite)
   - Lazy loading routes
   - Image optimization
   - API response caching

## Scalability

### Horizontal Scaling

- **Backend**: Stateless API, can scale horizontally
- **Frontend**: Static files, can be served from CDN
- **Database**: MySQL replication for read scaling

### Vertical Scaling

- Increase server resources
- Database connection pooling
- Caching layer (Redis) for future implementation

## Technology Choices Rationale

### Backend: ASP.NET Core

- **Performance**: High-performance web framework
- **Cross-platform**: Runs on Windows, Linux, macOS
- **Ecosystem**: Rich .NET ecosystem
- **Type Safety**: Strong typing with C#
- **ORM**: EF Core provides excellent developer experience

### Frontend: React

- **Component Reusability**: Modular component architecture
- **Ecosystem**: Large package ecosystem
- **Performance**: Virtual DOM for efficient updates
- **Developer Experience**: Excellent tooling and community

### Database: MySQL

- **Reliability**: Proven, stable database
- **Performance**: Good performance for relational data
- **Compatibility**: Works well with EF Core
- **Cost**: Open-source, free to use

## Future Enhancements

1. **Caching Layer**: Redis for session and data caching
2. **Message Queue**: For async processing (emails, notifications)
3. **Microservices**: Split into smaller services if needed
4. **API Gateway**: For API management and rate limiting
5. **Monitoring**: Application performance monitoring (APM)
6. **Logging**: Centralized logging (Serilog, ELK stack)

---

For more details on specific components, see:

- [API Documentation](API_DOCUMENTATION.md)
- [Frontend Documentation](FRONTEND_DOCUMENTATION.md)
- [Database Schema](DATABASE_SCHEMA.md)
