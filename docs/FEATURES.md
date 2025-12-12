# Features Documentation

Comprehensive documentation of all features in the Smart Inventory & Expiry Management System.

## Table of Contents

1. [FEFO System](#fefo-system)
2. [Expiry Alerts](#expiry-alerts)
3. [Coupon System](#coupon-system)
4. [Shopping Cart](#shopping-cart)
5. [Order Processing](#order-processing)
6. [Payment Processing](#payment-processing)
7. [Refund Management](#refund-management)
8. [Supplier Returns](#supplier-returns)
9. [Messaging System](#messaging-system)
10. [Banner Management](#banner-management)
11. [User Roles & Permissions](#user-roles--permissions)
12. [Stock Management](#stock-management)
13. [Product Reviews](#product-reviews)
14. [Billing System](#billing-system)

---

## FEFO System

**First Expiry First Out** - Ensures oldest stock is sold first.

### How It Works

1. **Batch Tracking**: Each medicine batch has an `ExpiryDate`
2. **Order Processing**: When creating an order, batches are sorted by expiry date (oldest first)
3. **Automatic Selection**: System automatically selects batches with earliest expiry dates
4. **Stock Reduction**: Quantities are reduced from oldest batches first

### Implementation

```csharp
// Batches sorted by expiry date (FEFO)
var batches = await _context.MedicineBatches
    .Where(b => b.MedicineId == medicineId && b.Quantity > 0)
    .OrderBy(b => b.ExpiryDate)  // Oldest first
    .ToListAsync();
```

### API Endpoint

- **GET** `/api/batches/fefo/{medicineId}` - Get batches sorted by FEFO

### Benefits

- Reduces waste from expired products
- Ensures product freshness
- Complies with pharmaceutical regulations
- Automatic batch selection

---

## Expiry Alerts

Automated system for tracking and alerting about expiring and expired batches.

### Alert Types

1. **Near Expiry**: Batches expiring within 30 days
2. **Expired**: Batches past their expiry date

### Automatic Creation

Alerts are automatically created when:

- A new batch is created
- A batch is updated
- Manual check is triggered

### Alert Management

- **View Alerts**: Admin/Pharmacist can view all alerts
- **Filter**: Filter by unresolved alerts only
- **Resolve**: Mark alerts as resolved when handled
- **Manual Check**: Trigger check for all batches

### API Endpoints

- **GET** `/api/expiryalerts` - Get all alerts
- **GET** `/api/expiryalerts/{id}` - Get specific alert
- **PUT** `/api/expiryalerts/{id}/resolve` - Resolve/unresolve alert
- **POST** `/api/expiryalerts/check-all` - Manually check all batches

### Features

- Automatic alert generation
- Resolvable alerts for tracking
- Days until expiry calculation
- Batch information included

---

## Coupon System

Comprehensive discount coupon system with multiple discount types.

### Discount Types

1. **Percentage Discount**

   - Example: 25% off
   - Optional maximum discount cap
   - Calculated from subtotal

2. **Fixed Amount Discount**

   - Example: $10 off
   - Fixed discount amount
   - Cannot exceed subtotal

3. **Free Shipping**
   - Removes shipping cost
   - Discount equals shipping cost

### Coupon Features

- **Unique Codes**: Case-insensitive coupon codes
- **Date Range**: Start and end dates
- **Usage Limits**: Total usage limit per coupon
- **Minimum Purchase**: Optional minimum purchase requirement
- **Maximum Discount**: Cap for percentage discounts
- **Active/Inactive**: Toggle coupon status
- **Usage Tracking**: Automatic usage count

### Validation Rules

1. Coupon must be active
2. Current date must be within start/end date range
3. Usage count must be below limit (if set)
4. Subtotal must meet minimum purchase (if set)
5. Discount cannot exceed subtotal

### API Endpoints

- **GET** `/api/coupons` - Get all coupons (Admin)
- **GET** `/api/coupons/active` - Get active coupons (Users)
- **POST** `/api/coupons/validate` - Validate coupon code
- **POST** `/api/coupons` - Create coupon (Admin)
- **PUT** `/api/coupons/{id}` - Update coupon (Admin)
- **PATCH** `/api/coupons/{id}/toggle-status` - Toggle status (Admin)
- **DELETE** `/api/coupons/{id}` - Delete coupon (Admin)

### Usage Example

```json
{
  "code": "SAVE25",
  "name": "25% Off Sale",
  "discountType": "Percentage",
  "discountValue": 25,
  "minimumPurchase": 50,
  "maximumDiscount": 20,
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-12-31T23:59:59Z",
  "usageLimit": 100
}
```

---

## Shopping Cart

Full-featured shopping cart system.

### Features

- **Add Items**: Add medicines to cart
- **Update Quantity**: Modify item quantities
- **Remove Items**: Remove items from cart
- **Stock Validation**: Check stock before adding
- **Clear Cart**: Remove all items
- **Persistent**: Cart persists across sessions

### Stock Validation

Before adding to cart:

1. Check total available stock
2. Validate requested quantity
3. Return error if insufficient stock

### API Endpoints

- **GET** `/api/cart` - Get user's cart
- **POST** `/api/cart/items` - Add item to cart
- **PUT** `/api/cart/items/{itemId}` - Update cart item
- **DELETE** `/api/cart/items/{itemId}` - Remove item
- **DELETE** `/api/cart/clear` - Clear cart

### Cart Structure

```json
{
  "id": 1,
  "userId": 1,
  "items": [
    {
      "id": 1,
      "medicineId": 1,
      "medicineName": "Paracetamol 500mg",
      "unitPrice": 5.99,
      "quantity": 2,
      "subTotal": 11.98
    }
  ],
  "totalAmount": 11.98
}
```

---

## Order Processing

Complete order processing system with FEFO and coupon support.

### Order Flow

1. **Cart Validation**: Ensure cart is not empty
2. **Stock Check**: Validate stock availability
3. **FEFO Processing**: Select batches using FEFO
4. **Coupon Application**: Apply coupon if provided
5. **Shipping Calculation**: Calculate shipping cost
6. **Order Creation**: Create order and order items
7. **Stock Reduction**: Reduce batch quantities
8. **Payment Record**: Create payment record (if provided)
9. **Bill Generation**: Automatically generate bill
10. **Cart Clear**: Clear user's cart

### Shipping Cost Calculation

- Orders under $50: $10.00 shipping
- Orders $50-$100: $7.50 shipping
- Orders over $100: $5.00 shipping
- Free shipping with coupon

### Order Statuses

- **Pending**: Order created, awaiting payment
- **Paid**: Payment confirmed
- **Completed**: Order fulfilled

### API Endpoints

- **GET** `/api/orders` - Get all orders
- **GET** `/api/orders/{id}` - Get order by ID
- **POST** `/api/orders` - Create order from cart
- **PUT** `/api/orders/{id}/status` - Update order status (Admin)

### Order Structure

```json
{
  "id": 1,
  "userId": 1,
  "orderDate": "2024-01-01T00:00:00Z",
  "status": "Pending",
  "subTotal": 50.00,
  "shippingCost": 10.00,
  "discountAmount": 5.00,
  "totalAmount": 55.00,
  "couponCode": "SAVE10",
  "items": [...],
  "payments": [...]
}
```

---

## Payment Processing

Payment record system.

### Payment Methods

- **Cash**: Cash payment
- **Credit Card**: Credit/debit card
- **Wallet**: Digital wallet

### Features

- Payment records linked to orders
- Payment date tracking
- Payment amount tracking
- Multiple payments per order support

### API Endpoints

- **GET** `/api/payments` - Get all payments (Admin)
- **GET** `/api/payments/{id}` - Get payment by ID
- **POST** `/api/payments` - Create payment record

### Payment Structure

```json
{
  "id": 1,
  "orderId": 1,
  "paymentDate": "2024-01-01T00:00:00Z",
  "amount": 55.0,
  "method": "Credit Card"
}
```

---

## Refund Management

Customer refund request system.

### Refund Flow

1. **Customer Request**: Customer creates refund request
2. **Admin Review**: Admin reviews request
3. **Status Update**: Admin updates status (Approved/Rejected)
4. **Processing**: Refund processed
5. **Completion**: Refund completed

### Refund Statuses

- **Pending**: Request submitted
- **Approved**: Request approved
- **Rejected**: Request rejected
- **Processing**: Refund being processed
- **Completed**: Refund completed

### Refund Methods

- **Original Payment Method**: Refund to original payment
- **Cash**: Cash refund
- **Wallet**: Digital wallet refund
- **Credit**: Store credit

### API Endpoints

- **GET** `/api/refundrequests` - Get refund requests
- **GET** `/api/refundrequests/{id}` - Get refund request by ID
- **POST** `/api/refundrequests` - Create refund request
- **PUT** `/api/refundrequests/{id}/status` - Update status (Admin)

### Refund Request Structure

```json
{
  "id": 1,
  "orderId": 1,
  "userId": 1,
  "reason": "Wrong item received",
  "status": "Pending",
  "refundAmount": 55.0,
  "refundMethod": "Original Payment Method",
  "requestDate": "2024-01-01T00:00:00Z"
}
```

---

## Supplier Returns

Return requests to suppliers for defective or expired batches.

### Return Flow

1. **Create Request**: Admin creates return request
2. **Supplier Processing**: Supplier processes return
3. **Status Update**: Update return status
4. **Replacement**: Optionally create replacement batch

### Return Statuses

- **Pending**: Request submitted
- **Approved**: Request approved by supplier
- **Rejected**: Request rejected
- **Completed**: Return completed

### Features

- Link to specific batch
- Quantity tracking
- Reason documentation
- Replacement batch support
- Admin notes

### API Endpoints

- **GET** `/api/supplierreturnrequests` - Get return requests (Admin)
- **GET** `/api/supplierreturnrequests/{id}` - Get return request by ID
- **POST** `/api/supplierreturnrequests` - Create return request
- **PUT** `/api/supplierreturnrequests/{id}/status` - Update status

---

## Messaging System

Admin-to-user messaging system.

### Features

- **Send to Single User**: Send message to one user
- **Send to Multiple Users**: Bulk messaging
- **Read/Unread Status**: Track message status
- **Unread Count**: Badge showing unread count
- **Message History**: View all messages

### Message Features

- Subject and content
- Read/unread tracking
- Read timestamp
- Admin sender information
- User recipient information

### API Endpoints

- **GET** `/api/messages/my-messages` - Get user's messages
- **GET** `/api/messages/{id}` - Get specific message
- **PUT** `/api/messages/{id}/read` - Mark as read/unread
- **GET** `/api/messages/unread-count` - Get unread count
- **POST** `/api/messages` - Send message (Admin)
- **POST** `/api/messages/send-to-multiple` - Send to multiple (Admin)
- **GET** `/api/messages` - Get all messages (Admin)
- **DELETE** `/api/messages/{id}` - Delete message (Admin)

---

## Banner Management

Dynamic banner image management for the website.

### Features

- **Image Upload**: Upload banner images
- **Title & Description**: Banner metadata
- **Link URL**: Optional link for banner
- **Active/Inactive**: Toggle banner visibility
- **Display Order**: Control banner order

### API Endpoints

- **GET** `/api/bannerimages` - Get all banners
- **GET** `/api/bannerimages/{id}` - Get banner by ID
- **POST** `/api/bannerimages` - Create banner (Admin)
- **PUT** `/api/bannerimages/{id}` - Update banner (Admin)
- **DELETE** `/api/bannerimages/{id}` - Delete banner (Admin)

---

## User Roles & Permissions

Role-based access control system.

### Roles

1. **Admin**

   - Full system access
   - User management
   - All CRUD operations
   - System configuration

2. **Pharmacist**

   - Inventory management
   - Order management
   - Medicine management
   - Batch management
   - Cannot manage users

3. **Customer**
   - Browse medicines
   - Shopping cart
   - Place orders
   - View own orders
   - Product reviews
   - Refund requests

### Permission Matrix

| Feature          | Admin | Pharmacist | Customer |
| ---------------- | ----- | ---------- | -------- |
| View Medicines   | ✅    | ✅         | ✅       |
| Manage Medicines | ✅    | ✅         | ❌       |
| Manage Users     | ✅    | ❌         | ❌       |
| View Orders      | ✅    | ✅         | Own only |
| Manage Orders    | ✅    | ✅         | ❌       |
| Manage Coupons   | ✅    | ✅         | ❌       |
| View Cart        | ✅    | ✅         | ✅       |
| Place Orders     | ✅    | ✅         | ✅       |
| Manage Inventory | ✅    | ✅         | ❌       |

---

## Stock Management

Comprehensive stock tracking and management.

### Features

- **Batch-Level Tracking**: Stock tracked per batch
- **Total Stock Calculation**: Sum of all batch quantities
- **Stock Validation**: Check before cart/order
- **Low Stock Alerts**: Notifications for low stock
- **Out of Stock Tracking**: Track out of stock items

### Stock Operations

1. **Add Stock**: Create new batch
2. **Update Stock**: Update batch quantity
3. **Reduce Stock**: Automatic on order
4. **Stock Check**: Validate before operations

### API Endpoints

- **GET** `/api/medicines/out-of-stock` - Get out of stock medicines
- **GET** `/api/medicines/low-stock` - Get low stock medicines

---

## Product Reviews

Product review and comment system.

### Features

- **Add Reviews**: Customers can review products
- **View Reviews**: All users can view reviews
- **Delete Reviews**: Users can delete own reviews, admins can delete any

### API Endpoints

- **GET** `/api/comments?medicineId={id}` - Get comments for medicine
- **POST** `/api/comments` - Create comment
- **DELETE** `/api/comments/{id}` - Delete comment

---

## Billing System

Automatic bill/invoice generation.

### Features

- **Automatic Generation**: Bills created automatically on order
- **Unique Bill Numbers**: Format: BILL-YYYYMMDD-XXXX
- **Bill Details**: Subtotal, tax, total amount
- **Bill Status**: Issued, Paid, Cancelled

### Bill Number Format

```
BILL-20240101-0001
BILL-20240101-0002
...
```

### API Endpoints

- **GET** `/api/bills` - Get all bills
- **GET** `/api/bills/{id}` - Get bill by ID

---

## Feature Integration

All features work together seamlessly:

1. **Cart → Order**: Cart items become orders
2. **Order → FEFO**: Orders use FEFO for batch selection
3. **Order → Coupon**: Orders can apply coupons
4. **Order → Payment**: Orders create payment records
5. **Order → Bill**: Orders automatically generate bills
6. **Order → Refund**: Orders can have refund requests
7. **Batch → Alert**: Batches generate expiry alerts
8. **User → Messages**: Users receive admin messages

---

For more information:

- [API Documentation](API_DOCUMENTATION.md)
- [Database Schema](DATABASE_SCHEMA.md)
- [Getting Started Guide](GETTING_STARTED.md)
