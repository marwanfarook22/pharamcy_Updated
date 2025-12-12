# Database Schema Documentation

Complete database schema documentation for the Smart Inventory & Expiry Management System.

## Database Information

- **Database System**: MySQL 8.0+
- **Database Name**: `smart_inventory_db`
- **ORM**: Entity Framework Core 8.0 (Code-First)
- **Provider**: Pomelo.EntityFrameworkCore.MySql

## Entity Relationship Diagram

```
┌──────────┐         ┌──────────┐         ┌──────────┐
│   User   │         │ Category│         │  Brand   │
└────┬─────┘         └────┬─────┘         └────┬─────┘
     │                    │                    │
     │ 1:N                │ 1:N                │ 1:N
     │                    │                    │
     ▼                    ▼                    ▼
┌──────────┐         ┌──────────┐         ┌──────────┐
│   Cart   │         │ Medicine │         │ Medicine │
└──────────┘         └────┬─────┘         └──────────┘
                          │
                          │ 1:N
                          │
                          ▼
                   ┌──────────────┐
                   │MedicineBatch │
                   └──────┬───────┘
                          │
                          │ 1:N
                          │
                          ▼
                   ┌──────────────┐
                   │ ExpiryAlert  │
                   └──────────────┘

┌──────────┐         ┌──────────┐
│   User   │         │  Order   │
└────┬─────┘         └────┬─────┘
     │                    │
     │ 1:N                │ 1:N
     │                    │
     ▼                    ▼
┌──────────┐         ┌──────────┐
│  Order   │         │OrderItem│
└────┬─────┘         └──────────┘
     │
     │ 1:N
     │
     ▼
┌──────────┐
│ Payment  │
└──────────┘

┌──────────┐         ┌──────────┐
│  Order   │         │   Bill   │
└────┬─────┘         └──────────┘
     │
     │ 1:N
     │
     ▼
┌──────────┐
│   Bill   │
└──────────┘
```

## Tables

### 1. Users

Stores user accounts (Admin, Pharmacist, Customer).

| Column        | Type         | Constraints        | Description                       |
| ------------- | ------------ | ------------------ | --------------------------------- |
| Id            | INT          | PK, AUTO_INCREMENT | Primary key                       |
| FullName      | VARCHAR(100) |                    | User's full name                  |
| Email         | VARCHAR(150) | UNIQUE, NOT NULL   | User email (unique)               |
| PasswordHash  | VARCHAR(255) | NOT NULL           | BCrypt hashed password            |
| Phone         | VARCHAR(20)  |                    | Phone number                      |
| Role          | VARCHAR(50)  | NOT NULL           | Role: Admin, Pharmacist, Customer |
| CreatedAt     | DATETIME     | NOT NULL           | Account creation date             |
| PurchaseCount | INT          | DEFAULT 0          | Number of purchases               |

**Indexes:**

- Unique index on `Email`

**Relationships:**

- One-to-Many with `Carts`
- One-to-Many with `Orders`
- One-to-Many with `Comments`
- One-to-Many with `RefundRequests`

---

### 2. Categories

Stores medicine categories.

| Column      | Type         | Constraints        | Description          |
| ----------- | ------------ | ------------------ | -------------------- |
| Id          | INT          | PK, AUTO_INCREMENT | Primary key          |
| Name        | VARCHAR(150) | NOT NULL           | Category name        |
| Description | VARCHAR(255) |                    | Category description |

**Relationships:**

- One-to-Many with `Medicines`

---

### 3. Brands

Stores medicine brands.

| Column      | Type         | Constraints        | Description       |
| ----------- | ------------ | ------------------ | ----------------- |
| Id          | INT          | PK, AUTO_INCREMENT | Primary key       |
| Name        | VARCHAR(150) | NOT NULL           | Brand name        |
| Description | VARCHAR(255) |                    | Brand description |

**Relationships:**

- One-to-Many with `Medicines`

---

### 4. Suppliers

Stores supplier information.

| Column  | Type         | Constraints        | Description      |
| ------- | ------------ | ------------------ | ---------------- |
| Id      | INT          | PK, AUTO_INCREMENT | Primary key      |
| Name    | VARCHAR(150) | NOT NULL           | Supplier name    |
| Email   | VARCHAR(150) |                    | Supplier email   |
| Phone   | VARCHAR(20)  |                    | Supplier phone   |
| Address | VARCHAR(300) |                    | Supplier address |

**Relationships:**

- One-to-Many with `MedicineBatches`

---

### 5. Medicines

Stores medicine/product information.

| Column             | Type          | Constraints        | Description                    |
| ------------------ | ------------- | ------------------ | ------------------------------ |
| Id                 | INT           | PK, AUTO_INCREMENT | Primary key                    |
| Name               | VARCHAR(150)  | NOT NULL           | Medicine name                  |
| Description        | VARCHAR(255)  |                    | Medicine description           |
| CategoryId         | INT           | FK, NULL           | Foreign key to Categories      |
| BrandId            | INT           | FK, NULL           | Foreign key to Brands          |
| UnitPrice          | DECIMAL(10,2) | NOT NULL           | Selling price per unit         |
| ImageUrl           | VARCHAR(500)  |                    | Product image URL              |
| CreatedAt          | DATETIME      | NOT NULL           | Creation date                  |
| HasDiscount        | BOOLEAN       | DEFAULT FALSE      | Has active discount            |
| DiscountPercentage | DECIMAL(5,2)  |                    | Discount percentage            |
| OriginalPrice      | DECIMAL(10,2) |                    | Original price before discount |

**Indexes:**

- Foreign key index on `CategoryId`
- Foreign key index on `BrandId`

**Relationships:**

- Many-to-One with `Categories` (nullable)
- Many-to-One with `Brands` (nullable)
- One-to-Many with `MedicineBatches`
- One-to-Many with `CartItems`
- One-to-Many with `OrderItems`
- One-to-Many with `Comments`

---

### 6. MedicineBatches

Stores inventory batches with expiry dates (FEFO implementation).

| Column       | Type          | Constraints        | Description                |
| ------------ | ------------- | ------------------ | -------------------------- |
| Id           | INT           | PK, AUTO_INCREMENT | Primary key                |
| MedicineId   | INT           | FK, NOT NULL       | Foreign key to Medicines   |
| BatchNumber  | VARCHAR(100)  | NOT NULL           | Unique batch number        |
| ExpiryDate   | DATE          | NOT NULL           | Expiry date (FEFO sorting) |
| Quantity     | INT           | NOT NULL           | Available quantity         |
| SupplierId   | INT           | FK, NULL           | Foreign key to Suppliers   |
| PurchaseDate | DATE          |                    | Purchase date              |
| UnitCost     | DECIMAL(10,2) |                    | Cost per unit              |

**Indexes:**

- Foreign key index on `MedicineId`
- Foreign key index on `SupplierId`
- Index on `ExpiryDate` (for FEFO queries)

**Relationships:**

- Many-to-One with `Medicines` (CASCADE DELETE)
- Many-to-One with `Suppliers` (nullable)
- One-to-Many with `OrderItems`
- One-to-Many with `ExpiryAlerts`

**Key Features:**

- FEFO: Batches sorted by `ExpiryDate` for order processing
- Stock tracking at batch level

---

### 7. Carts

Stores user shopping carts.

| Column    | Type     | Constraints        | Description          |
| --------- | -------- | ------------------ | -------------------- |
| Id        | INT      | PK, AUTO_INCREMENT | Primary key          |
| UserId    | INT      | FK, NOT NULL       | Foreign key to Users |
| CreatedAt | DATETIME | NOT NULL           | Cart creation date   |

     **Relationships:**

     - Many-to-One with `Users` (CASCADE DELETE)
     - One-to-Many with `CartItems`

---

### 8. CartItems

Stores items in shopping carts.

| Column     | Type | Constraints        | Description              |
| ---------- | ---- | ------------------ | ------------------------ |
| Id         | INT  | PK, AUTO_INCREMENT | Primary key              |
| CartId     | INT  | FK, NOT NULL       | Foreign key to Carts     |
| MedicineId | INT  | FK, NOT NULL       | Foreign key to Medicines |
| Quantity   | INT  | NOT NULL           | Item quantity            |

**Relationships:**

- Many-to-One with `Carts` (CASCADE DELETE)
- Many-to-One with `Medicines` (CASCADE DELETE)

---

### 9. Orders

Stores customer orders.

| Column         | Type          | Constraints        | Description                       |
| -------------- | ------------- | ------------------ | --------------------------------- |
| Id             | INT           | PK, AUTO_INCREMENT | Primary key                       |
| UserId         | INT           | FK, NOT NULL       | Foreign key to Users              |
| OrderDate      | DATETIME      | NOT NULL           | Order creation date               |
| Status         | VARCHAR(50)   | NOT NULL           | Status: Pending, Paid, Completed  |
| SubTotal       | DECIMAL(12,2) | NOT NULL           | Subtotal before shipping/discount |
| ShippingCost   | DECIMAL(12,2) | NOT NULL           | Shipping cost                     |
| DiscountAmount | DECIMAL(12,2) |                    | Discount from coupon              |
| CouponId       | INT           | FK, NULL           | Foreign key to Coupons            |
| TotalAmount    | DECIMAL(12,2) | NOT NULL           | Final total amount                |
| PurchaseSource | VARCHAR(50)   |                    | Source: Website, Pharmacy         |

**Indexes:**

- Foreign key index on `UserId`
- Foreign key index on `CouponId`
- Index on `Status` (for filtering)

**Relationships:**

- Many-to-One with `Users` (CASCADE DELETE)
- Many-to-One with `Coupons` (nullable)
- One-to-Many with `OrderItems`
- One-to-Many with `Payments`
- One-to-Many with `Bills`
- One-to-Many with `RefundRequests`

---

### 10. OrderItems

Stores order line items (links orders to batches).

| Column     | Type          | Constraints        | Description                    |
| ---------- | ------------- | ------------------ | ------------------------------ |
| Id         | INT           | PK, AUTO_INCREMENT | Primary key                    |
| OrderId    | INT           | FK, NOT NULL       | Foreign key to Orders          |
| MedicineId | INT           | FK, NOT NULL       | Foreign key to Medicines       |
| BatchId    | INT           | FK, NOT NULL       | Foreign key to MedicineBatches |
| Quantity   | INT           | NOT NULL           | Quantity ordered               |
| UnitPrice  | DECIMAL(10,2) | NOT NULL           | Price at time of order         |

**Relationships:**

- Many-to-One with `Orders` (CASCADE DELETE)
- Many-to-One with `Medicines` (RESTRICT DELETE)
- Many-to-One with `MedicineBatches` (RESTRICT DELETE)

**Key Features:**

- Links orders to specific batches (FEFO tracking)
- Stores price at time of order (price history)

---

### 11. Payments

Stores payment records.

| Column      | Type          | Constraints        | Description                               |
| ----------- | ------------- | ------------------ | ----------------------------------------- |
| Id          | INT           | PK, AUTO_INCREMENT | Primary key                               |
| OrderId     | INT           | FK, NOT NULL       | Foreign key to Orders                     |
| PaymentDate | DATETIME      | NOT NULL           | Payment date                              |
| Amount      | DECIMAL(12,2) | NOT NULL           | Payment amount                            |
| Method      | VARCHAR(50)   | NOT NULL           | Payment method: Cash, Credit Card, Wallet |

**Relationships:**

- Many-to-One with `Orders` (CASCADE DELETE)

---

### 12. Bills

Stores invoices/bills for orders.

| Column      | Type          | Constraints        | Description                                     |
| ----------- | ------------- | ------------------ | ----------------------------------------------- |
| Id          | INT           | PK, AUTO_INCREMENT | Primary key                                     |
| OrderId     | INT           | FK, NOT NULL       | Foreign key to Orders                           |
| BillNumber  | VARCHAR(100)  | UNIQUE, NOT NULL   | Unique bill number (format: BILL-YYYYMMDD-XXXX) |
| IssueDate   | DATETIME      | NOT NULL           | Bill issue date                                 |
| SubTotal    | DECIMAL(12,2) | NOT NULL           | Subtotal                                        |
| Tax         | DECIMAL(12,2) | DEFAULT 0          | Tax amount                                      |
| TotalAmount | DECIMAL(12,2) | NOT NULL           | Total amount                                    |
| Status      | VARCHAR(50)   | NOT NULL           | Status: Issued, Paid, Cancelled                 |

**Indexes:**

- Unique index on `BillNumber`
- Foreign key index on `OrderId`

**Relationships:**

- Many-to-One with `Orders` (CASCADE DELETE)

---

### 13. Coupons

Stores discount coupons.

| Column           | Type          | Constraints        | Description                                 |
| ---------------- | ------------- | ------------------ | ------------------------------------------- |
| Id               | INT           | PK, AUTO_INCREMENT | Primary key                                 |
| Code             | VARCHAR(50)   | UNIQUE, NOT NULL   | Unique coupon code                          |
| Name             | VARCHAR(200)  | NOT NULL           | Coupon name                                 |
| DiscountType     | VARCHAR(50)   | NOT NULL           | Type: Percentage, FixedAmount, FreeShipping |
| DiscountValue    | DECIMAL(10,2) | NOT NULL           | Discount value                              |
| MinimumPurchase  | DECIMAL(10,2) |                    | Minimum purchase required                   |
| MaximumDiscount  | DECIMAL(10,2) |                    | Maximum discount cap (for percentage)       |
| StartDate        | DATETIME      | NOT NULL           | Coupon start date                           |
| EndDate          | DATETIME      |                    | Coupon end date (nullable)                  |
| UsageLimit       | INT           |                    | Total usage limit (nullable)                |
| UsedCount        | INT           | DEFAULT 0          | Current usage count                         |
| IsActive         | BOOLEAN       | DEFAULT TRUE       | Active status                               |
| CreatedAt        | DATETIME      | NOT NULL           | Creation date                               |
| CreatedByAdminId | INT           | FK, NULL           | Foreign key to Users (admin)                |

**Indexes:**

- Unique index on `Code`
- Foreign key index on `CreatedByAdminId`

**Relationships:**

- Many-to-One with `Users` (admin creator, nullable)
- One-to-Many with `Orders`

---

### 14. ExpiryAlerts

Stores expiry alerts for batches.

| Column     | Type        | Constraints        | Description                    |
| ---------- | ----------- | ------------------ | ------------------------------ |
| Id         | INT         | PK, AUTO_INCREMENT | Primary key                    |
| BatchId    | INT         | FK, NOT NULL       | Foreign key to MedicineBatches |
| AlertType  | VARCHAR(50) | NOT NULL           | Type: Expired, Near Expiry     |
| AlertDate  | DATETIME    | NOT NULL           | Alert creation date            |
| IsResolved | BOOLEAN     | DEFAULT FALSE      | Resolution status              |

**Indexes:**

- Foreign key index on `BatchId`
- Index on `IsResolved` (for filtering)

**Relationships:**

- Many-to-One with `MedicineBatches` (CASCADE DELETE)

**Key Features:**

- Automatic creation on batch create/update
- "Near Expiry" alerts for batches expiring within 30 days
- "Expired" alerts for expired batches
- Resolvable alerts for tracking

---

### 15. Messages

Stores admin-to-user messages.

| Column    | Type          | Constraints        | Description                         |
| --------- | ------------- | ------------------ | ----------------------------------- |
| Id        | INT           | PK, AUTO_INCREMENT | Primary key                         |
| UserId    | INT           | FK, NOT NULL       | Foreign key to Users (recipient)    |
| AdminId   | INT           | FK, NULL           | Foreign key to Users (sender/admin) |
| Subject   | VARCHAR(200)  | NOT NULL           | Message subject                     |
| Content   | VARCHAR(2000) | NOT NULL           | Message content                     |
| IsRead    | BOOLEAN       | DEFAULT FALSE      | Read status                         |
| CreatedAt | DATETIME      | NOT NULL           | Creation date                       |
| ReadAt    | DATETIME      |                    | Read timestamp (nullable)           |

**Indexes:**

- Foreign key index on `UserId`
- Foreign key index on `AdminId`
- Index on `IsRead` (for filtering)

**Relationships:**

- Many-to-One with `Users` (recipient, CASCADE DELETE)
- Many-to-One with `Users` (sender/admin, nullable)

---

### 16. Comments

Stores product reviews/comments.

| Column     | Type          | Constraints        | Description                 |
| ---------- | ------------- | ------------------ | --------------------------- |
| Id         | INT           | PK, AUTO_INCREMENT | Primary key                 |
| MedicineId | INT           | FK, NOT NULL       | Foreign key to Medicines    |
| UserId     | INT           | FK, NOT NULL       | Foreign key to Users        |
| Content    | VARCHAR(1000) | NOT NULL           | Comment content             |
| CreatedAt  | DATETIME      | NOT NULL           | Creation date               |
| UpdatedAt  | DATETIME      |                    | Last update date (nullable) |

**Relationships:**

- Many-to-One with `Medicines` (CASCADE DELETE)
- Many-to-One with `Users` (CASCADE DELETE)

---

### 17. RefundRequests

Stores customer refund requests.

| Column       | Type          | Constraints        | Description                                                |
| ------------ | ------------- | ------------------ | ---------------------------------------------------------- |
| Id           | INT           | PK, AUTO_INCREMENT | Primary key                                                |
| OrderId      | INT           | FK, NOT NULL       | Foreign key to Orders                                      |
| UserId       | INT           | FK, NOT NULL       | Foreign key to Users                                       |
| Reason       | VARCHAR(500)  | NOT NULL           | Refund reason                                              |
| Status       | VARCHAR(50)   | NOT NULL           | Status: Pending, Approved, Rejected, Processing, Completed |
| RequestDate  | DATETIME      | NOT NULL           | Request date                                               |
| ResponseDate | DATETIME      |                    | Response date (nullable)                                   |
| RefundAmount | DECIMAL(12,2) |                    | Refund amount                                              |
| RefundMethod | VARCHAR(50)   |                    | Method: Original Payment Method, Cash, Wallet, Credit      |
| Notes        | VARCHAR(1000) |                    | Admin notes                                                |
| AdminId      | INT           | FK, NULL           | Foreign key to Users (admin who processed)                 |

**Indexes:**

- Foreign key index on `OrderId`
- Foreign key index on `UserId`
- Foreign key index on `AdminId`
- Index on `Status` (for filtering)

**Relationships:**

- Many-to-One with `Orders` (RESTRICT DELETE)
- Many-to-One with `Users` (customer, RESTRICT DELETE)
- Many-to-One with `Users` (admin, nullable)

---

### 18. SupplierReturnRequests

Stores return requests to suppliers.

| Column         | Type         | Constraints        | Description                                    |
| -------------- | ------------ | ------------------ | ---------------------------------------------- |
| Id             | INT          | PK, AUTO_INCREMENT | Primary key                                    |
| BatchId        | INT          | FK, NOT NULL       | Foreign key to MedicineBatches                 |
| MedicineId     | INT          | FK, NOT NULL       | Foreign key to Medicines                       |
| SupplierId     | INT          | FK, NOT NULL       | Foreign key to Suppliers                       |
| Reason         | VARCHAR(200) | NOT NULL           | Return reason                                  |
| Quantity       | INT          | NOT NULL           | Quantity to return                             |
| Status         | VARCHAR(50)  | NOT NULL           | Status: Pending, Approved, Rejected, Completed |
| RequestDate    | DATETIME     | NOT NULL           | Request date                                   |
| ResponseDate   | DATETIME     |                    | Response date (nullable)                       |
| Notes          | VARCHAR(500) |                    | Admin notes                                    |
| NewBatchNumber | VARCHAR(100) |                    | New batch number if replacement                |
| AdminId        | INT          | FK, NULL           | Foreign key to Users (admin)                   |

**Relationships:**

- Many-to-One with `MedicineBatches` (RESTRICT DELETE)
- Many-to-One with `Medicines` (RESTRICT DELETE)
- Many-to-One with `Suppliers` (RESTRICT DELETE)
- Many-to-One with `Users` (admin, nullable)

---

### 19. BannerImages

Stores banner images for the website.

| Column       | Type         | Constraints        | Description                 |
| ------------ | ------------ | ------------------ | --------------------------- |
| Id           | INT          | PK, AUTO_INCREMENT | Primary key                 |
| ImageUrl     | VARCHAR(500) | NOT NULL           | Banner image URL            |
| Title        | VARCHAR(200) |                    | Banner title                |
| Description  | VARCHAR(500) |                    | Banner description          |
| LinkUrl      | VARCHAR(500) |                    | Link URL (nullable)         |
| IsActive     | BOOLEAN      | DEFAULT TRUE       | Active status               |
| DisplayOrder | INT          | DEFAULT 0          | Display order               |
| CreatedAt    | DATETIME     | NOT NULL           | Creation date               |
| UpdatedAt    | DATETIME     |                    | Last update date (nullable) |

**Indexes:**

- Index on `IsActive` and `DisplayOrder` (for sorting)

---

## Key Design Decisions

### 1. FEFO Implementation

- `MedicineBatches.ExpiryDate` is indexed for efficient FEFO queries
- Orders process batches sorted by `ExpiryDate` (oldest first)
- `OrderItems` links orders to specific batches for tracking

### 2. Stock Management

- Stock tracked at batch level (`MedicineBatches.Quantity`)
- Total stock calculated from sum of batch quantities
- Stock validation before cart addition and order creation

### 3. Price History

- `OrderItems.UnitPrice` stores price at time of order
- Prevents price changes from affecting historical orders

### 4. Soft Deletes

- Some entities use status fields instead of hard deletes
- `ExpiryAlerts.IsResolved` for tracking resolved alerts
- `Coupons.IsActive` for deactivating without deletion

### 5. Audit Fields

- `CreatedAt` on most entities for audit trail
- `UpdatedAt` on entities that can be modified
- `RequestDate` and `ResponseDate` for request tracking

## Indexes

### Performance Indexes

1. **Users.Email** - Unique index for fast login lookups
2. **MedicineBatches.ExpiryDate** - For FEFO sorting
3. **Orders.Status** - For filtering orders by status
4. **ExpiryAlerts.IsResolved** - For filtering unresolved alerts
5. **Messages.IsRead** - For filtering unread messages
6. **Coupons.Code** - Unique index for coupon validation

## Foreign Key Constraints

### Cascade Delete

- `Carts` → `Users` (delete user, delete carts)
- `CartItems` → `Carts` (delete cart, delete items)
- `CartItems` → `Medicines` (delete medicine, delete cart items)
- `MedicineBatches` → `Medicines` (delete medicine, delete batches)
- `OrderItems` → `Orders` (delete order, delete items)
- `Payments` → `Orders` (delete order, delete payments)
- `Bills` → `Orders` (delete order, delete bills)
- `ExpiryAlerts` → `MedicineBatches` (delete batch, delete alerts)
- `Comments` → `Medicines` (delete medicine, delete comments)
- `Comments` → `Users` (delete user, delete comments)
- `Messages` → `Users` (delete user, delete messages)

### Restrict Delete

- `OrderItems` → `Medicines` (cannot delete medicine with orders)
- `OrderItems` → `MedicineBatches` (cannot delete batch with orders)
- `RefundRequests` → `Orders` (cannot delete order with refunds)
- `SupplierReturnRequests` → `MedicineBatches` (cannot delete batch with returns)

### Set Null

- `Medicines` → `Categories` (delete category, set null)
- `Medicines` → `Brands` (delete brand, set null)
- `MedicineBatches` → `Suppliers` (delete supplier, set null)
- `Orders` → `Coupons` (delete coupon, set null)

## Seed Data

The database is automatically seeded on first startup with:

- 4 users (1 Admin, 1 Pharmacist, 2 Customers)
- 8 categories
- 5 suppliers
- 23 medicines
- Sample batches

See [Seed Data Documentation](../backend/PharmacyInventory.API/SEED_DATA.md) for details.

## Migration Strategy

The database uses Entity Framework Core migrations:

```bash
# Create migration
dotnet ef migrations add <MigrationName>

# Apply migration
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

---

For more information:

- [Getting Started Guide](GETTING_STARTED.md)
- [API Documentation](API_DOCUMENTATION.md)
- [Features Documentation](FEATURES.md)
