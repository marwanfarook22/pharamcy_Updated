# 6.3 Technical Implementation

## A. Backend Development (ASP.NET Core)

### Database Schema

The system uses Entity Framework Core (Code-First) with MySQL database. The following tables are implemented:

#### Core Tables:

**1. Users**

- Stores user accounts (Admin, Pharmacist, Customer)
- Fields: Id, FullName, Email, PasswordHash, Phone, Role, CreatedAt, PurchaseCount
- Relationships: One-to-Many with Carts, Orders, Comments, RefundRequests

**2. Medicines**

- Stores medicine/product information
- Fields: Id, Name, Description, CategoryId, BrandId, UnitPrice, ImageUrl, CreatedAt, HasDiscount, DiscountPercentage, OriginalPrice
- Relationships: Many-to-One with Categories and Brands, One-to-Many with MedicineBatches, CartItems, OrderItems

**3. MedicineBatches**

- Stores inventory batches with expiry dates (FEFO implementation)
- Fields: Id, MedicineId, BatchNumber, ExpiryDate, Quantity, SupplierId, PurchaseDate, UnitCost
- Relationships: Many-to-One with Medicines and Suppliers, One-to-Many with OrderItems and ExpiryAlerts

**4. Orders**

- Stores customer orders
- Fields: Id, UserId, OrderDate, Status, SubTotal, ShippingCost, DiscountAmount, CouponId, TotalAmount, PurchaseSource
- Relationships: Many-to-One with Users and Coupons, One-to-Many with OrderItems, Payments, Bills, RefundRequests

**5. OrderItems**

- Stores order line items (links orders to batches)
- Fields: Id, OrderId, MedicineId, BatchId, Quantity, UnitPrice
- Relationships: Many-to-One with Orders, Medicines, and MedicineBatches

**6. Payments**

- Stores payment records
- Fields: Id, OrderId, PaymentDate, Amount, Method
- Relationships: Many-to-One with Orders

**7. Bills**

- Stores invoices/bills for orders
- Fields: Id, OrderId, BillNumber, IssueDate, SubTotal, Tax, TotalAmount, Status
- Relationships: Many-to-One with Orders

**8. Categories**

- Stores medicine categories
- Fields: Id, Name, Description
- Relationships: One-to-Many with Medicines

**9. Brands**

- Stores medicine brands
- Fields: Id, Name, Description
- Relationships: One-to-Many with Medicines

**10. Suppliers**

- Stores supplier information
- Fields: Id, Name, Email, Phone, Address
- Relationships: One-to-Many with MedicineBatches

**11. Carts**

- Stores user shopping carts
- Fields: Id, UserId, CreatedAt
- Relationships: Many-to-One with Users, One-to-Many with CartItems

**12. CartItems**

- Stores items in shopping carts
- Fields: Id, CartId, MedicineId, Quantity
- Relationships: Many-to-One with Carts and Medicines

**13. Coupons**

- Stores discount coupons
- Fields: Id, Code, Name, DiscountType, DiscountValue, MinimumPurchase, MaximumDiscount, StartDate, EndDate, UsageLimit, UsedCount, IsActive, CreatedAt, CreatedByAdminId
- Relationships: Many-to-One with Users (admin creator), One-to-Many with Orders

**14. ExpiryAlerts**

- Stores expiry alerts for batches
- Fields: Id, BatchId, AlertType, AlertDate, IsResolved
- Relationships: Many-to-One with MedicineBatches

**15. Messages**

- Stores admin-to-user messages
- Fields: Id, UserId, AdminId, Subject, Content, IsRead, CreatedAt, ReadAt
- Relationships: Many-to-One with Users (recipient and sender)

**16. Comments**

- Stores product reviews/comments
- Fields: Id, MedicineId, UserId, Content, CreatedAt, UpdatedAt
- Relationships: Many-to-One with Medicines and Users

**17. RefundRequests**

- Stores customer refund requests
- Fields: Id, OrderId, UserId, Reason, Status, RequestDate, ResponseDate, RefundAmount, RefundMethod, Notes, AdminId
- Relationships: Many-to-One with Orders, Users (customer and admin)

**18. SupplierReturnRequests**

- Stores return requests to suppliers
- Fields: Id, BatchId, MedicineId, SupplierId, Reason, Quantity, Status, RequestDate, ResponseDate, Notes, NewBatchNumber, AdminId
- Relationships: Many-to-One with MedicineBatches, Medicines, Suppliers, and Users

**19. BannerImages**

- Stores banner images for the website
- Fields: Id, ImageUrl, Title, Description, LinkUrl, IsActive, DisplayOrder, CreatedAt, UpdatedAt

### Controllers

The API implements the following controllers to handle business logic:

**1. AuthController**

- Handles user authentication and authorization
- Endpoints:
  - `POST /api/auth/register` - Register new user
  - `POST /api/auth/login` - Login and get JWT token

**2. OrdersController**

- Handles order management (CRUD, filtering, and status updates)
- Endpoints:
  - `GET /api/orders` - Get all orders (with optional status filter)
  - `GET /api/orders/{id}` - Get order by ID
  - `POST /api/orders` - Create new order from cart
  - `PUT /api/orders/{id}/status` - Update order status
  - `GET /api/orders/user/{userId}` - Get user's orders

**3. MedicinesController**

- Manages medicine-related operations
- Endpoints:
  - `GET /api/medicines` - Get all medicines (with optional category filter)
  - `GET /api/medicines/{id}` - Get medicine by ID
  - `POST /api/medicines` - Create medicine (Admin/Pharmacist only)
  - `PUT /api/medicines/{id}` - Update medicine (Admin/Pharmacist only)
  - `DELETE /api/medicines/{id}` - Delete medicine (Admin/Pharmacist only)

**4. BatchesController**

- Manages medicine batch operations and FEFO processing
- Endpoints:
  - `GET /api/batches` - Get all batches
  - `GET /api/batches/{id}` - Get batch by ID
  - `GET /api/batches/medicine/{medicineId}` - Get batches for a medicine
  - `GET /api/batches/fefo/{medicineId}` - Get batches sorted by FEFO
  - `POST /api/batches` - Create new batch (Admin/Pharmacist only)
  - `PUT /api/batches/{id}` - Update batch (Admin/Pharmacist only)

**5. PaymentsController**

- Handles payment processing
- Endpoints:
  - `GET /api/payments` - Get all payments
  - `GET /api/payments/{id}` - Get payment by ID
  - `GET /api/payments/order/{orderId}` - Get payments for an order
  - `POST /api/payments` - Create payment record

**6. BillsController**

- Manages bill/invoice operations
- Endpoints:
  - `GET /api/bills` - Get all bills
  - `GET /api/bills/{id}` - Get bill by ID
  - `GET /api/bills/order/{orderId}` - Get bill for an order
  - `POST /api/bills` - Generate bill for order

**7. CategoriesController**

- Manages category operations
- Endpoints:
  - `GET /api/categories` - Get all categories
  - `GET /api/categories/{id}` - Get category by ID
  - `POST /api/categories` - Create category (Admin/Pharmacist only)
  - `PUT /api/categories/{id}` - Update category (Admin/Pharmacist only)
  - `DELETE /api/categories/{id}` - Delete category (Admin/Pharmacist only)

**8. BrandsController**

- Manages brand operations
- Endpoints:
  - `GET /api/brands` - Get all brands
  - `GET /api/brands/{id}` - Get brand by ID
  - `POST /api/brands` - Create brand (Admin/Pharmacist only)
  - `PUT /api/brands/{id}` - Update brand (Admin/Pharmacist only)
  - `DELETE /api/brands/{id}` - Delete brand (Admin/Pharmacist only)

**9. SuppliersController**

- Manages supplier operations
- Endpoints:
  - `GET /api/suppliers` - Get all suppliers
  - `GET /api/suppliers/{id}` - Get supplier by ID
  - `POST /api/suppliers` - Create supplier (Admin/Pharmacist only)
  - `PUT /api/suppliers/{id}` - Update supplier (Admin/Pharmacist only)
  - `DELETE /api/suppliers/{id}` - Delete supplier (Admin/Pharmacist only)

**10. CartController**

- Handles shopping cart operations
- Endpoints:
  - `GET /api/cart` - Get user's cart
  - `POST /api/cart/items` - Add item to cart
  - `PUT /api/cart/items/{id}` - Update cart item quantity
  - `DELETE /api/cart/items/{id}` - Remove item from cart
  - `DELETE /api/cart` - Clear cart

**11. CouponsController**

- Manages coupon operations
- Endpoints:
  - `GET /api/coupons` - Get all coupons
  - `GET /api/coupons/{id}` - Get coupon by ID
  - `GET /api/coupons/validate/{code}` - Validate coupon code
  - `POST /api/coupons` - Create coupon (Admin/Pharmacist only)
  - `PUT /api/coupons/{id}` - Update coupon (Admin/Pharmacist only)
  - `DELETE /api/coupons/{id}` - Delete coupon (Admin/Pharmacist only)

**12. ExpiryAlertsController**

- Manages expiry alert operations
- Endpoints:
  - `GET /api/expiryalerts` - Get all alerts
  - `GET /api/expiryalerts/{id}` - Get alert by ID
  - `GET /api/expiryalerts/unresolved` - Get unresolved alerts
  - `POST /api/expiryalerts/check-all` - Check all batches for alerts
  - `PUT /api/expiryalerts/{id}/resolve` - Resolve alert

**13. UsersController**

- Manages user operations
- Endpoints:
  - `GET /api/users` - Get all users (Admin only)
  - `GET /api/users/{id}` - Get user by ID
  - `PUT /api/users/{id}` - Update user
  - `DELETE /api/users/{id}` - Delete user (Admin only)

**14. MessagesController**

- Manages message operations
- Endpoints:
  - `GET /api/messages` - Get user's messages
  - `GET /api/messages/{id}` - Get message by ID
  - `POST /api/messages` - Send message (Admin to user)
  - `PUT /api/messages/{id}/read` - Mark message as read

**15. CommentsController**

- Manages product comment/review operations
- Endpoints:
  - `GET /api/comments` - Get all comments
  - `GET /api/comments/medicine/{medicineId}` - Get comments for a medicine
  - `POST /api/comments` - Create comment
  - `PUT /api/comments/{id}` - Update comment
  - `DELETE /api/comments/{id}` - Delete comment

**16. RefundRequestsController**

- Manages refund request operations
- Endpoints:
  - `GET /api/refundrequests` - Get all refund requests
  - `GET /api/refundrequests/{id}` - Get refund request by ID
  - `GET /api/refundrequests/user/{userId}` - Get user's refund requests
  - `POST /api/refundrequests` - Create refund request
  - `PUT /api/refundrequests/{id}/status` - Update refund status (Admin/Pharmacist only)

**17. SupplierReturnRequestsController**

- Manages supplier return request operations
- Endpoints:
  - `GET /api/supplierreturnrequests` - Get all return requests
  - `GET /api/supplierreturnrequests/{id}` - Get return request by ID
  - `POST /api/supplierreturnrequests` - Create return request (Admin/Pharmacist only)
  - `PUT /api/supplierreturnrequests/{id}/status` - Update return status (Admin/Pharmacist only)

**18. BannerImagesController**

- Manages banner image operations
- Endpoints:
  - `GET /api/bannerimages` - Get all banner images
  - `GET /api/bannerimages/{id}` - Get banner by ID
  - `GET /api/bannerimages/active` - Get active banners
  - `POST /api/bannerimages` - Create banner (Admin/Pharmacist only)
  - `PUT /api/bannerimages/{id}` - Update banner (Admin/Pharmacist only)
  - `DELETE /api/bannerimages/{id}` - Delete banner (Admin/Pharmacist only)

### Models

The system implements the following Entity Framework Core models with relationships:

**1. User Model**

- Relationships:
  - One-to-Many with `Cart`
  - One-to-Many with `Order`
  - One-to-Many with `Comment`
  - One-to-Many with `RefundRequest`
  - One-to-Many with `Message` (as recipient and sender)

**2. Medicine Model**

- Relationships:
  - Many-to-One with `Category` (nullable)
  - Many-to-One with `Brand` (nullable)
  - One-to-Many with `MedicineBatch`
  - One-to-Many with `CartItem`
  - One-to-Many with `OrderItem`
  - One-to-Many with `Comment`

**3. MedicineBatch Model**

- Relationships:
  - Many-to-One with `Medicine` (CASCADE DELETE)
  - Many-to-One with `Supplier` (nullable)
  - One-to-Many with `OrderItem`
  - One-to-Many with `ExpiryAlert`

**4. Order Model**

- Relationships:
  - Many-to-One with `User` (CASCADE DELETE)
  - Many-to-One with `Coupon` (nullable)
  - One-to-Many with `OrderItem`
  - One-to-Many with `Payment`
  - One-to-Many with `Bill`
  - One-to-Many with `RefundRequest`

**5. OrderItem Model**

- Relationships:
  - Many-to-One with `Order` (CASCADE DELETE)
  - Many-to-One with `Medicine` (RESTRICT DELETE)
  - Many-to-One with `MedicineBatch` (RESTRICT DELETE)

**6. Payment Model**

- Relationships:
  - Many-to-One with `Order` (CASCADE DELETE)

**7. Bill Model**

- Relationships:
  - Many-to-One with `Order` (CASCADE DELETE)

**8. Category Model**

- Relationships:
  - One-to-Many with `Medicine`

**9. Brand Model**

- Relationships:
  - One-to-Many with `Medicine`

**10. Supplier Model**

- Relationships:
  - One-to-Many with `MedicineBatch`

**11. Cart Model**

- Relationships:
  - Many-to-One with `User` (CASCADE DELETE)
  - One-to-Many with `CartItem`

**12. CartItem Model**

- Relationships:
  - Many-to-One with `Cart` (CASCADE DELETE)
  - Many-to-One with `Medicine` (CASCADE DELETE)

**13. Coupon Model**

- Relationships:
  - Many-to-One with `User` (admin creator, nullable)
  - One-to-Many with `Order`

**14. ExpiryAlert Model**

- Relationships:
  - Many-to-One with `MedicineBatch` (CASCADE DELETE)

**15. Message Model**

- Relationships:
  - Many-to-One with `User` (recipient, CASCADE DELETE)
  - Many-to-One with `User` (sender/admin, nullable)

**16. Comment Model**

- Relationships:
  - Many-to-One with `Medicine` (CASCADE DELETE)
  - Many-to-One with `User` (CASCADE DELETE)

**17. RefundRequest Model**

- Relationships:
  - Many-to-One with `Order` (RESTRICT DELETE)
  - Many-to-One with `User` (customer, RESTRICT DELETE)
  - Many-to-One with `User` (admin, nullable)

**18. SupplierReturnRequest Model**

- Relationships:
  - Many-to-One with `MedicineBatch` (RESTRICT DELETE)
  - Many-to-One with `Medicine` (RESTRICT DELETE)
  - Many-to-One with `Supplier` (RESTRICT DELETE)
  - Many-to-One with `User` (admin, nullable)

**19. BannerImage Model**

- Standalone entity with no foreign key relationships

### Routes

Routes are defined using attribute routing in controllers with the `[Route("api/[controller]")]` pattern. The main route groups are:

**Authentication Routes:**

- `/api/auth/register` - User registration
- `/api/auth/login` - User login

**Order Management Routes:**

- `/api/orders` - Order CRUD operations
- `/api/orders/{id}` - Get/update specific order
- `/api/orders/{id}/status` - Update order status

**Medicine Management Routes:**

- `/api/medicines` - Medicine CRUD operations
- `/api/medicines/{id}` - Get/update specific medicine

**Batch Management Routes:**

- `/api/batches` - Batch CRUD operations
- `/api/batches/fefo/{medicineId}` - Get batches sorted by FEFO

**Payment Routes:**

- `/api/payments` - Payment operations
- `/api/payments/order/{orderId}` - Get payments for order

**Bill Routes:**

- `/api/bills` - Bill operations
- `/api/bills/order/{orderId}` - Get bill for order

**Dashboard Routes:**

- Dashboard data is aggregated from multiple endpoints:
  - `/api/orders` - Order statistics
  - `/api/payments` - Payment statistics
  - `/api/medicines` - Medicine statistics
  - `/api/expiryalerts/unresolved` - Alert statistics

**Report Routes:**

- Reports are generated via:
  - `/api/orders` with date filters - Transaction reports
  - `/api/payments` with date filters - Earnings reports
  - `/api/bills` with date filters - Invoice reports

### Additional Implementation Details

**1. FEFO (First Expiry First Out) Implementation**

- Batches are sorted by `ExpiryDate` when processing orders
- Ensures oldest stock is sold first
- Implemented in `BatchesController` with dedicated FEFO endpoint

**2. Expiry Alert System**

- Automatic alert creation when batches are added/updated
- Alerts for batches expiring within 30 days ("Near Expiry")
- Alerts for expired batches ("Expired")
- Resolvable alerts for tracking

**3. Stock Management**

- Stock tracked at batch level (`MedicineBatches.Quantity`)
- Total stock calculated from sum of batch quantities
- Stock validation before cart addition and order creation

**4. Authentication & Authorization**

- JWT Bearer token authentication
- Role-based authorization (Admin, Pharmacist, Customer)
- Password hashing with BCrypt
- Token expiration: 60 minutes (configurable)

**5. Database Context**

- `AppDbContext` extends `DbContext` from Entity Framework Core
- Configured with MySQL using Pomelo provider
- Code-First migrations for database schema management
- Automatic database seeding on application startup

**6. Services**

- `AuthService` - Handles authentication logic, password hashing, and JWT token generation
- Registered in dependency injection container
- Can be extended for additional business logic services

**7. DTOs (Data Transfer Objects)**

- Separate DTOs for requests and responses
- Prevents over-posting and exposes only necessary data
- Located in `DTOs/` directory
- Examples: `OrderDto`, `MedicineDto`, `PaymentDto`, `BillDto`, etc.

**8. Middleware Pipeline**

- HTTPS Redirection
- CORS (configured for React frontend)
- Authentication (JWT)
- Authorization (Role-based)
- Swagger/OpenAPI documentation (development only)

## B. Frontend Development (React)

The frontend is built using React 18.2 with Vite 7.2 as the build tool. The application uses a component-based architecture with React Router for navigation.

### Dashboard View

The Admin Dashboard (`AdminDashboard.jsx`) provides comprehensive analytics and management capabilities:

**Key Metrics Display:**

- **Total Orders**: Count of all orders in the system
- **Total Medicines**: Count of all products in inventory
- **Total Revenue**: Sum of all paid and completed orders
- **Pending Orders**: Count of orders awaiting processing
- **Expired Alerts**: Count of batches that have expired
- **Expiring Soon**: Count of batches expiring within 30 days

**Charts and Visualizations (using Recharts):**

1. **Earnings Statistics (Line/Bar Chart)**

   - Implemented in `BestSellingProducts.jsx` component
   - Displays revenue trends over time
   - Shows top-selling products by quantity and revenue
   - Uses `BarChart` from Recharts library
   - Data aggregated from order history

2. **Payment Breakdown (Pie Chart)**

   - Payment method distribution visualization
   - Shows breakdown of Cash, Card, and Online payments
   - Implemented using `PieChart` component from Recharts
   - Color-coded segments for different payment methods

3. **Best Selling Products Analysis**
   - Bar chart showing top 10 products by quantity sold
   - Pie chart showing revenue distribution for top 5 products
   - Interactive tooltips with detailed product information
   - Real-time data from order history

**Dashboard Components:**

- Statistics cards with icons (Lucide React)
- Recent orders table
- Expiry alerts list
- Best customers list
- Quick action buttons

### Order Management Page

The Order Management page (`OrderManagement.jsx`) provides comprehensive order administration:

**Table View Features:**

- Responsive table displaying all orders
- Sortable columns (Order ID, Date, Customer, Status, Total)
- Expandable rows for order details
- Real-time status updates

**Filter Options:**

- **Status Filter**: Filter by order status (All, Pending, Paid, Completed, Cancelled)
- **Date Filter**: Filter orders by date range
- **Search**: Search by order ID, customer name, or product name
- **Status Dropdown**: Quick filter by status

**Action Buttons:**

- **Order Completion**: Update order status to "Completed"
- **Order Cancellation**: Update order status to "Cancelled"
- **View Details**: Modal popup with full order information
- **Status Update**: Dropdown to change order status

**Order Details Modal:**

- Complete order information
- Customer details
- Order items with quantities and prices
- Payment information
- Shipping details
- Order timeline

### Revenue Statistics View

The Revenue Statistics view displays comprehensive financial analytics:

**Total Earnings Breakdown:**

- **Cash Payments**: Total revenue from cash transactions
- **Card Payments**: Total revenue from credit/debit card transactions
- **Online Payments**: Total revenue from online payment methods
- **Wallet Payments**: Placeholder for future wallet integration

**Summary Cards:**

- Clear, color-coded cards for each payment method
- Percentage breakdown of payment methods
- Total revenue display
- Date range filtering
- Real-time updates

**Implementation:**

- Data fetched from `/api/payments` endpoint
- Aggregated by payment method
- Visual representation using cards and charts
- Exportable data for reporting

### Reports Page

The Reports functionality provides comprehensive data export and analysis:

**Export Options:**

- **Excel Export**: Export order, payment, and revenue data to Excel format
- **PDF Export**: Generate PDF reports for transactions and earnings
- **CSV Export**: Export data in CSV format for spreadsheet applications

**Filter Options:**

- **Year Filter**: Filter reports by specific year
- **Date Range**: Custom date range selection
- **Payment Type**: Filter by payment method (Cash, Card, Online, Wallet)
- **Order Status**: Filter by order status
- **Category**: Filter by medicine category

**Report Types:**

- Transaction Reports: Detailed order and payment transactions
- Earnings Reports: Revenue breakdown by period and method
- Product Reports: Sales performance by product
- Customer Reports: Purchase history by customer

**Implementation:**

- Frontend filtering and data preparation
- Backend API endpoints for filtered data retrieval
- Client-side export using libraries (e.g., xlsx, jsPDF)
- Server-side PDF generation (optional)

## C. Payment Integration

The system implements a flexible payment processing architecture:

### Payment Methods

**1. Cash Payments**

- Recorded as "Cash" payment method
- Payment status automatically updated to "Paid" upon order creation
- No external gateway required
- Immediate payment confirmation
- Implemented in `Checkout.jsx` component

**2. Digital Payments (Card)**

- Credit/Debit card payment option
- Payment method stored as "Card"
- Placeholder for future payment gateway integration
- Payment status tracked in database
- Implemented in checkout flow

**3. Online Payments**

- Online payment gateway option
- Payment method stored as "Online"
- Ready for integration with payment gateways:
  - **PayPal**: PayPal SDK integration (optional)
  - **Stripe**: Stripe payment processing (optional)
  - **Other Gateways**: Configurable for various payment providers
- Payment verification and webhook handling

**4. Wallet/Offline Payments**

- Placeholder for future wallet system integration
- Payment method stored as "Wallet"
- Framework ready for digital wallet implementation
- Offline payment tracking

### Payment Processing Flow

1. **Order Creation**: Order created with selected payment method
2. **Payment Record**: Payment record created in `Payments` table
3. **Status Update**: Order status updated based on payment method
4. **Confirmation**: Payment confirmation sent to customer
5. **Receipt Generation**: Bill/invoice generated for completed payments

### Payment Gateway Integration (Future)

**PayPal Integration:**

- PayPal SDK integration
- Secure payment processing
- Webhook handling for payment confirmations
- Refund processing

**Stripe Integration:**

- Stripe API integration
- Secure card processing
- 3D Secure authentication
- Subscription support (if needed)

**Implementation Notes:**

- Payment gateway credentials stored securely in environment variables
- Payment webhooks for real-time status updates
- Secure payment data handling (PCI compliance)
- Transaction logging for audit trail

## D. Testing

The system implements comprehensive testing strategies:

### Backend Testing (ASP.NET Core)

**Unit Testing:**

- Controller unit tests using xUnit or NUnit
- Service layer testing
- Model validation testing
- DTO mapping tests

**Test Coverage:**

- **Revenue Calculations**: Tests ensure accurate revenue calculations
  - Total revenue aggregation
  - Payment method breakdown
  - Date range filtering accuracy
- **Dashboard Data**: Tests verify real-time data accuracy
  - Order statistics
  - Product counts
  - Alert counts
- **Filter Functionality**: Tests for order and earnings filters
  - Status filtering
  - Date range filtering
  - Payment method filtering

**Integration Testing:**

- API endpoint testing
- Database integration tests
- Authentication and authorization tests
- Payment processing tests

**Test Commands:**

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test PharmacyInventory.API.Tests
```

### Frontend Testing (React)

**Component Testing:**

- React component unit tests using Jest and React Testing Library
- Dashboard component tests
- Order management component tests
- Form validation tests

**Integration Testing:**

- API integration tests
- User flow tests
- Payment flow tests

**E2E Testing:**

- End-to-end tests using Cypress or Playwright
- Complete user journey tests
- Admin workflow tests

**Test Commands:**

```bash
# Run tests
npm test

# Run with coverage
npm test -- --coverage

# Run E2E tests
npm run test:e2e
```

### Test Scenarios

**Revenue Calculation Tests:**

- Verify total revenue calculation from orders
- Test payment method breakdown accuracy
- Validate date range filtering
- Test currency formatting

**Dashboard Data Tests:**

- Verify real-time data updates
- Test statistics accuracy
- Validate chart data rendering
- Test filter application

**Order Management Tests:**

- Test order status updates
- Verify order filtering
- Test order cancellation
- Validate order completion

**Payment Processing Tests:**

- Test cash payment recording
- Verify payment status updates
- Test payment method selection
- Validate payment confirmation

## 6.4 User Flow

### Admin User Flow

**1. Admin Login**

- Admin navigates to login page
- Enters credentials (email and password)
- System authenticates using JWT
- Admin redirected to dashboard
- Dashboard displays:
  - Total earnings summary
  - Order statistics
  - Payment breakdown
  - Key metrics cards

**2. Admin Manages Orders**

- Admin navigates to Order Management page
- Views all orders in table format
- Applies filters:
  - Filter by status (Pending, Paid, Completed, Cancelled)
  - Filter by date range
  - Search by order ID or customer name
- Updates order statuses:
  - Mark orders as completed
  - Cancel orders if needed
  - View detailed order information

**3. Admin Views Revenue**

- Admin navigates to Revenue Statistics
- Views total earnings breakdown:
  - Cash payments total
  - Digital payments total
  - Online payments total
- Reviews payment method distribution
- Analyzes revenue trends over time
- Exports revenue reports

**4. Admin Generates Reports**

- Admin navigates to Reports page
- Selects report type (Transactions, Earnings, Products)
- Applies filters:
  - Year selection
  - Date range
  - Payment type
  - Order status
- Generates and exports reports:
  - Excel format for data analysis
  - PDF format for documentation
  - CSV format for spreadsheet import

### Customer User Flow

**1. Customer Registration/Login**

- Customer registers new account or logs in
- System authenticates and creates session
- Customer redirected to medicine catalog

**2. Customer Browses Products**

- Views medicine listings
- Filters by category or brand
- Searches for specific medicines
- Views product details

**3. Customer Places Order**

- Adds items to shopping cart
- Reviews cart contents
- Proceeds to checkout
- Selects payment method (Cash, Card, Online)
- Confirms order
- Receives order confirmation

**4. Customer Tracks Orders**

- Views order history
- Checks order status
- Views order details
- Requests refunds if needed

## 6.5 Deployment

### Backend Deployment (ASP.NET Core)

**Production Server Setup:**

- Deploy ASP.NET Core API to hosting platform:
  - **Azure App Service**: Recommended for .NET applications
  - **AWS Elastic Beanstalk**: Alternative cloud hosting
  - **DigitalOcean**: VPS hosting option
  - **cPanel/Shared Hosting**: Traditional hosting (with .NET support)

**Database Setup:**

- MySQL database on production server
- Connection string configuration in `appsettings.json`
- Database migrations applied:
  ```bash
  dotnet ef database update
  ```
- Seed data initialization (optional)

**Configuration:**

- Environment variables for sensitive data
- JWT secret key configuration
- CORS settings for production domain
- HTTPS/SSL certificate setup
- Connection string for production database

**Deployment Steps:**

1. Build production release:
   ```bash
   dotnet publish -c Release
   ```
2. Deploy to server
3. Configure environment variables
4. Run database migrations
5. Start application service
6. Configure reverse proxy (Nginx/IIS)

### Frontend Deployment (React)

**Static Hosting:**

- Build production bundle:
  ```bash
  npm run build
  ```
- Deploy `dist/` folder to:
  - **Vercel**: Recommended for React apps
  - **Netlify**: Alternative static hosting
  - **Azure Static Web Apps**: Microsoft hosting
  - **GitHub Pages**: Free hosting option
  - **cPanel**: Traditional web hosting

**Configuration:**

- Set `VITE_API_URL` environment variable
- Configure API endpoint for production
- Enable HTTPS
- Configure CORS on backend

**CDN Integration:**

- Serve static assets from CDN
- Optimize images and assets
- Enable caching headers

### Database Deployment

**MySQL Setup:**

- Create production database
- Import schema using migrations
- Configure backup strategy
- Set up replication (optional)
- Configure connection pooling

**Security:**

- Secure database credentials
- Enable SSL connections
- Configure firewall rules
- Regular backup schedule

## 6.6 Final Notes

### System Scalability

The Smart Inventory & Expiry Management System is designed to be:

**Scalable Architecture:**

- **Horizontal Scaling**: Stateless API design allows multiple server instances
- **Database Scaling**: MySQL replication for read scaling
- **Caching Layer**: Ready for Redis integration for performance
- **CDN Integration**: Static assets served from CDN
- **Future Vendor Orders**: Database schema supports vendor integration
- **API Gateway**: Ready for API gateway integration for rate limiting

**Performance Optimizations:**

- Database indexing on frequently queried fields
- EF Core query optimization
- Frontend code splitting and lazy loading
- API response caching
- Image optimization

### Security Measures

**Built-in Security Features:**

- **CSRF Protection**: ASP.NET Core built-in CSRF protection
- **Input Validation**: Model validation on all endpoints
- **SQL Injection Protection**: EF Core parameterized queries
- **XSS Protection**: React's built-in XSS protection
- **Authentication**: JWT token-based authentication
- **Authorization**: Role-based access control
- **Password Security**: BCrypt hashing
- **HTTPS**: Enforced in production
- **CORS**: Configured for specific origins

**Security Best Practices:**

- Environment variables for sensitive data
- Secure API endpoints
- Regular security updates
- Audit logging
- Error handling without exposing sensitive information

### User Experience

**Clean and Simple Dashboard UI:**

- **Intuitive Navigation**: Clear menu structure
- **Responsive Design**: Works on desktop, tablet, and mobile
- **Real-time Updates**: Live data updates without page refresh
- **Visual Feedback**: Toast notifications for actions
- **Loading States**: Loading indicators during data fetching
- **Error Handling**: User-friendly error messages
- **Accessibility**: WCAG compliance considerations

**Admin Dashboard Features:**

- Quick access to key metrics
- Visual data representation (charts and graphs)
- Efficient order management
- Comprehensive reporting tools
- Easy navigation between sections

### Future Enhancements

**Potential Additions:**

- Real-time notifications (WebSocket)
- Advanced analytics dashboard
- Mobile app (React Native)
- Email notifications
- SMS notifications
- Inventory forecasting
- Automated reordering
- Multi-language support
- Advanced reporting with AI insights

---

For more detailed information, see:

- [Database Schema Documentation](DATABASE_SCHEMA.md)
- [API Documentation](API_DOCUMENTATION.md)
- [Frontend Documentation](FRONTEND_DOCUMENTATION.md)
- [Architecture Documentation](ARCHITECTURE.md)
- [Getting Started Guide](GETTING_STARTED.md)
