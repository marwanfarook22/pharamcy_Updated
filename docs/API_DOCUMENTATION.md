# API Documentation

Complete API reference for the Smart Inventory & Expiry Management - Pharmacy Store System.

## Base URL

- **Development**: `http://localhost:5000/api` or `https://localhost:5001/api`
- **Production**: Configure in `appsettings.json`

## Authentication

Most endpoints require JWT authentication. Include the token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

### Getting a Token

1. Register: `POST /api/auth/register`
2. Login: `POST /api/auth/login`
3. Copy the `token` from the response
4. Include it in subsequent requests

## Response Format

All responses are in JSON format. Success responses typically return:

- `200 OK` - Success with data
- `201 Created` - Resource created
- `204 No Content` - Success without content

Error responses:

- `400 Bad Request` - Invalid request data
- `401 Unauthorized` - Missing or invalid token
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Endpoints Overview

The API provides 18 controllers with the following endpoints:

1. **Authentication** - `/api/auth`
2. **Medicines** - `/api/medicines`
3. **Batches** - `/api/batches`
4. **Categories** - `/api/categories`
5. **Brands** - `/api/brands`
6. **Suppliers** - `/api/suppliers`
7. **Cart** - `/api/cart`
8. **Orders** - `/api/orders`
9. **Payments** - `/api/payments`
10. **Coupons** - `/api/coupons`
11. **Expiry Alerts** - `/api/expiryalerts`
12. **Messages** - `/api/messages`
13. **Bills** - `/api/bills`
14. **Comments** - `/api/comments`
15. **Refund Requests** - `/api/refundrequests`
16. **Supplier Return Requests** - `/api/supplierreturnrequests`
17. **Banner Images** - `/api/bannerimages`
18. **Users** - `/api/users`

---

## 1. Authentication (`/api/auth`)

### Register User

**POST** `/api/auth/register`

**No Authentication Required**

Register a new user account.

**Request Body:**

```json
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "password123",
  "phone": "1234567890",
  "role": "Customer"
}
```

**Response:** `200 OK`

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "john@example.com",
  "fullName": "John Doe",
  "role": "Customer",
  "userId": 1
}
```

**Error Responses:**

- `400 Bad Request` - Email already exists or validation failed

---

### Login

**POST** `/api/auth/login`

**No Authentication Required**

Authenticate user and receive JWT token.

**Request Body:**

```json
{
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:** `200 OK`

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "john@example.com",
  "fullName": "John Doe",
  "role": "Customer",
  "userId": 1
}
```

**Error Responses:**

- `401 Unauthorized` - Invalid email or password

---

## 2. Medicines (`/api/medicines`)

### Get All Medicines

**GET** `/api/medicines?categoryId={id}&search={term}`

**Authentication Required**

Get list of all medicines with optional filtering.

**Query Parameters:**

- `categoryId` (optional) - Filter by category ID
- `search` (optional) - Search in name and description

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "name": "Paracetamol 500mg",
    "description": "Pain relief medication",
    "categoryId": 1,
    "categoryName": "Pain Relief",
    "brandId": 1,
    "brandName": "Generic",
    "unitPrice": 5.99,
    "imageUrl": "https://example.com/image.jpg",
    "totalStock": 150,
    "hasDiscount": false,
    "discountPercentage": null,
    "originalPrice": null,
    "createdAt": "2024-01-01T00:00:00Z"
  }
]
```

---

### Get Medicine by ID

**GET** `/api/medicines/{id}`

**Authentication Required**

Get detailed information about a specific medicine.

**Response:** `200 OK`

```json
{
  "id": 1,
  "name": "Paracetamol 500mg",
  "description": "Pain relief medication",
  "categoryId": 1,
  "categoryName": "Pain Relief",
  "brandId": 1,
  "brandName": "Generic",
  "unitPrice": 5.99,
  "imageUrl": "https://example.com/image.jpg",
  "totalStock": 150,
  "hasDiscount": false,
  "discountPercentage": null,
  "originalPrice": null,
  "createdAt": "2024-01-01T00:00:00Z"
}
```

---

### Create Medicine

**POST** `/api/medicines`

**Authentication Required** - Admin/Pharmacist only

Create a new medicine.

**Request Body:**

```json
{
  "name": "New Medicine",
  "description": "Medicine description",
  "categoryId": 1,
  "brandId": 1,
  "unitPrice": 10.99,
  "imageUrl": "https://example.com/image.jpg"
}
```

**Response:** `201 Created`

---

### Update Medicine

**PUT** `/api/medicines/{id}`

**Authentication Required** - Admin/Pharmacist only

Update an existing medicine.

**Request Body:**

```json
{
  "name": "Updated Medicine",
  "description": "Updated description",
  "categoryId": 1,
  "brandId": 1,
  "unitPrice": 12.99,
  "imageUrl": "https://example.com/new-image.jpg"
}
```

**Response:** `204 No Content`

---

### Delete Medicine

**DELETE** `/api/medicines/{id}`

**Authentication Required** - Admin/Pharmacist only

Delete a medicine and all associated batches.

**Response:** `200 OK`

```json
{
  "message": "Medicine 'Paracetamol 500mg' deleted successfully. Removed: 3 batch(es), 0 return request(s), and 5 order item(s)."
}
```

---

### Get Out of Stock Medicines

**GET** `/api/medicines/out-of-stock`

**Authentication Required** - Admin/Pharmacist only

Get all medicines with zero stock.

**Response:** `200 OK`

```json
[
  {
    "id": 5,
    "name": "Out of Stock Medicine",
    "totalStock": 0,
    "batchCount": 0
  }
]
```

---

### Get Low Stock Medicines

**GET** `/api/medicines/low-stock?threshold=10`

**Authentication Required** - Admin/Pharmacist only

Get medicines with stock below threshold.

**Query Parameters:**

- `threshold` (optional, default: 10) - Stock threshold

**Response:** `200 OK`

---

## 3. Batches (`/api/batches`)

### Get All Batches

**GET** `/api/batches?medicineId={id}`

**Authentication Required**

Get list of all batches, optionally filtered by medicine.

**Query Parameters:**

- `medicineId` (optional) - Filter by medicine ID

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "medicineId": 1,
    "medicineName": "Paracetamol 500mg",
    "batchNumber": "BATCH001",
    "expiryDate": "2024-12-31",
    "quantity": 100,
    "supplierId": 1,
    "supplierName": "PharmaCorp",
    "purchaseDate": "2024-01-01",
    "unitCost": 4.5
  }
]
```

---

### Get Batch by ID

**GET** `/api/batches/{id}`

**Authentication Required**

Get detailed information about a specific batch.

**Response:** `200 OK`

---

### Get Batches by FEFO

**GET** `/api/batches/fefo/{medicineId}`

**Authentication Required**

Get batches for a medicine sorted by expiry date (FEFO - First Expiry First Out).

**Response:** `200 OK`

```json
[
  {
    "id": 2,
    "expiryDate": "2024-06-30",
    "quantity": 50
  },
  {
    "id": 1,
    "expiryDate": "2024-12-31",
    "quantity": 100
  }
]
```

---

### Create Batch

**POST** `/api/batches`

**Authentication Required** - Admin/Pharmacist only

Create a new medicine batch.

**Request Body:**

```json
{
  "medicineId": 1,
  "batchNumber": "BATCH002",
  "expiryDate": "2025-12-31",
  "quantity": 200,
  "supplierId": 1,
  "purchaseDate": "2024-01-15",
  "unitCost": 4.5
}
```

**Response:** `201 Created`

**Note:** Automatically creates expiry alerts if batch is expiring within 30 days or already expired.

---

### Update Batch

**PUT** `/api/batches/{id}`

**Authentication Required** - Admin/Pharmacist only

Update an existing batch.

**Request Body:**

```json
{
  "quantity": 150,
  "expiryDate": "2025-12-31"
}
```

**Response:** `204 No Content`

---

### Delete Batch

**DELETE** `/api/batches/{id}`

**Authentication Required** - Admin/Pharmacist only

Delete a batch.

**Response:** `204 No Content`

---

## 4. Categories (`/api/categories`)

### Get All Categories

**GET** `/api/categories`

**Authentication Required**

Get list of all categories.

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "name": "Pain Relief",
    "description": "Medications for pain management"
  }
]
```

---

### Get Category by ID

**GET** `/api/categories/{id}`

**Authentication Required**

Get detailed information about a category.

**Response:** `200 OK`

---

### Create Category

**POST** `/api/categories`

**Authentication Required** - Admin/Pharmacist only

**Request Body:**

```json
{
  "name": "New Category",
  "description": "Category description"
}
```

**Response:** `201 Created`

---

### Update Category

**PUT** `/api/categories/{id}`

**Authentication Required** - Admin/Pharmacist only

**Request Body:**

```json
{
  "name": "Updated Category",
  "description": "Updated description"
}
```

**Response:** `204 No Content`

---

### Delete Category

**DELETE** `/api/categories/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

## 5. Brands (`/api/brands`)

### Get All Brands

**GET** `/api/brands`

**Authentication Required**

Get list of all brands.

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "name": "Generic",
    "description": "Generic brand"
  }
]
```

---

### Get Brand by ID

**GET** `/api/brands/{id}`

**Authentication Required**

**Response:** `200 OK`

---

### Create Brand

**POST** `/api/brands`

**Authentication Required** - Admin/Pharmacist only

**Request Body:**

```json
{
  "name": "New Brand",
  "description": "Brand description"
}
```

**Response:** `201 Created`

---

### Update Brand

**PUT** `/api/brands/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

### Delete Brand

**DELETE** `/api/brands/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

## 6. Suppliers (`/api/suppliers`)

### Get All Suppliers

**GET** `/api/suppliers`

**Authentication Required**

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "name": "PharmaCorp International",
    "email": "contact@pharmacorp.com",
    "phone": "+1-800-555-0101",
    "address": "123 Pharma St"
  }
]
```

---

### Get Supplier by ID

**GET** `/api/suppliers/{id}`

**Authentication Required**

**Response:** `200 OK`

---

### Create Supplier

**POST** `/api/suppliers`

**Authentication Required** - Admin/Pharmacist only

**Request Body:**

```json
{
  "name": "New Supplier",
  "email": "contact@supplier.com",
  "phone": "+1-800-555-0102",
  "address": "456 Supplier Ave"
}
```

**Response:** `201 Created`

---

### Update Supplier

**PUT** `/api/suppliers/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

### Delete Supplier

**DELETE** `/api/suppliers/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

## 7. Cart (`/api/cart`)

### Get Cart

**GET** `/api/cart`

**Authentication Required**

Get current user's shopping cart.

**Response:** `200 OK`

```json
{
  "id": 1,
  "userId": 1,
  "createdAt": "2024-01-01T00:00:00Z",
  "items": [
    {
      "id": 1,
      "medicineId": 1,
      "medicineName": "Paracetamol 500mg",
      "unitPrice": 5.99,
      "quantity": 2,
      "subTotal": 11.98,
      "imageUrl": "https://example.com/image.jpg"
    }
  ],
  "totalAmount": 11.98
}
```

---

### Add Item to Cart

**POST** `/api/cart/items`

**Authentication Required**

Add a medicine to the cart.

**Request Body:**

```json
{
  "medicineId": 1,
  "quantity": 2
}
```

**Response:** `200 OK`

```json
{
  "id": 1,
  "medicineId": 1,
  "medicineName": "Paracetamol 500mg",
  "unitPrice": 5.99,
  "quantity": 2,
  "subTotal": 11.98
}
```

**Error Responses:**

- `400 Bad Request` - Insufficient stock or medicine not found

---

### Update Cart Item

**PUT** `/api/cart/items/{itemId}`

**Authentication Required**

Update quantity of a cart item.

**Request Body:**

```json
{
  "quantity": 3
}
```

**Response:** `200 OK`

---

### Remove Item from Cart

**DELETE** `/api/cart/items/{itemId}`

**Authentication Required**

Remove an item from the cart.

**Response:** `204 No Content`

---

### Clear Cart

**DELETE** `/api/cart/clear`

**Authentication Required**

Remove all items from the cart.

**Response:** `204 No Content`

---

## 8. Orders (`/api/orders`)

### Get All Orders

**GET** `/api/orders?status={status}`

**Authentication Required**

Get list of orders. Customers see only their orders. Admins/Pharmacists see all orders.

**Query Parameters:**

- `status` (optional) - Filter by status (Pending, Paid, Completed)

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "userId": 1,
    "userName": "John Doe",
    "orderDate": "2024-01-01T00:00:00Z",
    "status": "Pending",
    "subTotal": 50.0,
    "shippingCost": 10.0,
    "discountAmount": 5.0,
    "totalAmount": 55.0,
    "couponCode": "SAVE10",
    "items": [
      {
        "id": 1,
        "medicineId": 1,
        "medicineName": "Paracetamol 500mg",
        "batchNumber": "BATCH001",
        "quantity": 2,
        "unitPrice": 5.99,
        "subTotal": 11.98
      }
    ],
    "payments": []
  }
]
```

---

### Get Order by ID

**GET** `/api/orders/{id}`

**Authentication Required**

Get detailed information about a specific order.

**Response:** `200 OK`

---

### Create Order

**POST** `/api/orders`

**Authentication Required**

Create an order from the current user's cart. Uses FEFO (First Expiry First Out) to select batches.

**Request Body:**

```json
{
  "paymentMethod": "Credit Card",
  "couponCode": "SAVE10"
}
```

**Request Body Fields:**

- `paymentMethod` (optional) - Payment method
- `couponCode` (optional) - Coupon code to apply

**Response:** `200 OK` - Returns created order

**Process:**

1. Validates cart is not empty
2. Processes items using FEFO (oldest batches first)
3. Validates stock availability
4. Applies coupon if provided
5. Calculates shipping cost
6. Creates order and order items
7. Reduces batch quantities
8. Creates payment record (if payment method provided)
9. Generates bill automatically
10. Clears cart

**Error Responses:**

- `400 Bad Request` - Cart is empty or insufficient stock

---

### Update Order Status

**PUT** `/api/orders/{id}/status`

**Authentication Required** - Admin/Pharmacist only

Update order status.

**Request Body:**

```json
{
  "status": "Paid"
}
```

**Response:** `204 No Content`

---

## 9. Payments (`/api/payments`)

### Get All Payments

**GET** `/api/payments?orderId={id}`

**Authentication Required** - Admin/Pharmacist only

Get list of all payments, optionally filtered by order.

**Query Parameters:**

- `orderId` (optional) - Filter by order ID

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "orderId": 1,
    "paymentDate": "2024-01-01T00:00:00Z",
    "amount": 55.0,
    "method": "Credit Card",
    "status": "Paid"
  }
]
```

---

### Get Payment by ID

**GET** `/api/payments/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `200 OK`

---

### Create Payment

**POST** `/api/payments`

**Authentication Required**

Create a payment record.

**Request Body:**

```json
{
  "orderId": 1,
  "amount": 55.0,
  "method": "Credit Card"
}
```

**Response:** `201 Created`

---

## 10. Coupons (`/api/coupons`)

### Get All Coupons

**GET** `/api/coupons?activeOnly={true}`

**Authentication Required** - Admin/Pharmacist only

Get list of all coupons.

**Query Parameters:**

- `activeOnly` (optional) - Filter active coupons only

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "code": "SAVE25",
    "name": "25% Off Sale",
    "discountType": "Percentage",
    "discountValue": 25,
    "minimumPurchase": 50,
    "maximumDiscount": 20,
    "startDate": "2024-01-01T00:00:00Z",
    "endDate": "2024-12-31T23:59:59Z",
    "usageLimit": 100,
    "usedCount": 5,
    "isActive": true
  }
]
```

---

### Get Active Coupons

**GET** `/api/coupons/active`

**Authentication Required**

Get all active and valid coupons (for users).

**Response:** `200 OK`

---

### Get Coupon by ID

**GET** `/api/coupons/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `200 OK`

---

### Validate Coupon

**POST** `/api/coupons/validate`

**Authentication Required**

Validate a coupon code and calculate discount.

**Request Body:**

```json
{
  "code": "SAVE25",
  "subtotal": 100.0
}
```

**Response:** `200 OK`

```json
{
  "isValid": true,
  "coupon": {
    "id": 1,
    "code": "SAVE25",
    "name": "25% Off Sale",
    "discountType": "Percentage",
    "discountValue": 25
  },
  "discountAmount": 20.0,
  "errorMessage": null
}
```

---

### Create Coupon

**POST** `/api/coupons`

**Authentication Required** - Admin/Pharmacist only

Create a new coupon.

**Request Body:**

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

**Discount Types:**

- `Percentage` - Percentage discount (0-100)
- `FixedAmount` - Fixed amount discount
- `FreeShipping` - Free shipping discount

**Response:** `201 Created`

---

### Update Coupon

**PUT** `/api/coupons/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

### Toggle Coupon Status

**PATCH** `/api/coupons/{id}/toggle-status`

**Authentication Required** - Admin/Pharmacist only

Activate or deactivate a coupon.

**Response:** `200 OK`

---

### Delete Coupon

**DELETE** `/api/coupons/{id}`

**Authentication Required** - Admin/Pharmacist only

Delete a coupon (only if unused).

**Response:** `204 No Content`

---

## 11. Expiry Alerts (`/api/expiryalerts`)

### Get All Alerts

**GET** `/api/expiryalerts?unresolvedOnly={true}`

**Authentication Required** - Admin/Pharmacist only

Get list of expiry alerts.

**Query Parameters:**

- `unresolvedOnly` (optional) - Filter unresolved alerts only

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "batchId": 1,
    "batchNumber": "BATCH001",
    "medicineName": "Paracetamol 500mg",
    "expiryDate": "2024-06-30",
    "alertType": "Near Expiry",
    "alertDate": "2024-01-01T00:00:00Z",
    "isResolved": false,
    "daysUntilExpiry": 30
  }
]
```

---

### Get Alert by ID

**GET** `/api/expiryalerts/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `200 OK`

---

### Resolve/Unresolve Alert

**PUT** `/api/expiryalerts/{id}/resolve`

**Authentication Required** - Admin/Pharmacist only

Mark an alert as resolved or unresolved.

**Request Body:**

```json
{
  "isResolved": true
}
```

**Response:** `204 No Content`

---

### Check All Batches for Expiry

**POST** `/api/expiryalerts/check-all`

**Authentication Required** - Admin/Pharmacist only

Manually trigger expiry check for all batches.

**Response:** `200 OK`

```json
{
  "message": "Expiry check completed",
  "alertsCreated": 5,
  "alertsUpdated": 2
}
```

---

## 12. Messages (`/api/messages`)

### Get My Messages

**GET** `/api/messages/my-messages?unreadOnly={true}`

**Authentication Required**

Get current user's messages.

**Query Parameters:**

- `unreadOnly` (optional) - Filter unread messages only

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "adminId": 1,
    "adminName": "Admin User",
    "subject": "Order Update",
    "content": "Your order has been shipped!",
    "isRead": false,
    "createdAt": "2024-01-01T00:00:00Z",
    "readAt": null
  }
]
```

---

### Get Message by ID

**GET** `/api/messages/{id}`

**Authentication Required**

Get a specific message (users can only access their own).

**Response:** `200 OK`

---

### Mark Message as Read

**PUT** `/api/messages/{id}/read`

\*\*Authentication Required`

Mark a message as read or unread.

**Request Body:**

```json
{
  "isRead": true
}
```

**Response:** `204 No Content`

---

### Get Unread Count

**GET** `/api/messages/unread-count`

\*\*Authentication Required`

Get count of unread messages.

**Response:** `200 OK`

```json
{
  "count": 3
}
```

---

### Send Message (Admin)

**POST** `/api/messages`

**Authentication Required** - Admin/Pharmacist only

Send a message to a user.

**Request Body:**

```json
{
  "userId": 5,
  "subject": "Order Update",
  "content": "Your order #123 has been shipped!"
}
```

**Response:** `201 Created`

---

### Send Message to Multiple Users (Admin)

**POST** `/api/messages/send-to-multiple`

**Authentication Required** - Admin/Pharmacist only

Send a message to multiple users.

**Request Body:**

```json
{
  "userIds": [1, 2, 3, 4, 5],
  "subject": "System Maintenance",
  "content": "The system will be under maintenance on Sunday."
}
```

**Response:** `201 Created`

---

### Get All Messages (Admin)

**GET** `/api/messages?userId={id}&unreadOnly={true}`

**Authentication Required** - Admin/Pharmacist only

Get all messages with optional filters.

**Query Parameters:**

- `userId` (optional) - Filter by user ID
- `unreadOnly` (optional) - Filter unread messages only

**Response:** `200 OK`

---

### Delete Message (Admin)

**DELETE** `/api/messages/{id}`

**Authentication Required** - Admin/Pharmacist only

Delete a message.

**Response:** `204 No Content`

---

## 13. Bills (`/api/bills`)

### Get All Bills

**GET** `/api/bills?orderId={id}`

**Authentication Required**

Get list of bills. Customers see only their bills. Admins see all.

**Query Parameters:**

- `orderId` (optional) - Filter by order ID

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "orderId": 1,
    "billNumber": "BILL-20240101-0001",
    "issueDate": "2024-01-01T00:00:00Z",
    "subTotal": 50.0,
    "tax": 0,
    "totalAmount": 55.0,
    "status": "Issued"
  }
]
```

---

### Get Bill by ID

**GET** `/api/bills/{id}`

\*\*Authentication Required`

**Response:** `200 OK`

---

## 14. Comments (`/api/comments`)

### Get Comments for Medicine

**GET** `/api/comments?medicineId={id}`

\*\*Authentication Required`

Get comments/reviews for a medicine.

**Query Parameters:**

- `medicineId` (required) - Medicine ID

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "medicineId": 1,
    "userId": 1,
    "userName": "John Doe",
    "content": "Great product!",
    "createdAt": "2024-01-01T00:00:00Z"
  }
]
```

---

### Create Comment

**POST** `/api/comments`

\*\*Authentication Required`

Add a comment/review for a medicine.

**Request Body:**

```json
{
  "medicineId": 1,
  "content": "Great product! Very effective."
}
```

**Response:** `201 Created`

---

### Delete Comment

**DELETE** `/api/comments/{id}`

\*\*Authentication Required`

Delete own comment or admin can delete any.

**Response:** `204 No Content`

---

## 15. Refund Requests (`/api/refundrequests`)

### Get All Refund Requests

**GET** `/api/refundrequests?status={status}`

\*\*Authentication Required`

Get refund requests. Customers see only their requests. Admins see all.

**Query Parameters:**

- `status` (optional) - Filter by status (Pending, Approved, Rejected, etc.)

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "orderId": 1,
    "userId": 1,
    "userName": "John Doe",
    "reason": "Wrong item received",
    "status": "Pending",
    "requestDate": "2024-01-01T00:00:00Z",
    "refundAmount": 55.0,
    "refundMethod": "Original Payment Method",
    "orderItems": []
  }
]
```

---

### Get Refund Request by ID

**GET** `/api/refundrequests/{id}`

\*\*Authentication Required`

**Response:** `200 OK`

---

### Create Refund Request

**POST** `/api/refundrequests`

\*\*Authentication Required`

Create a refund request for an order.

**Request Body:**

```json
{
  "orderId": 1,
  "reason": "Wrong item received",
  "refundMethod": "Original Payment Method"
}
```

**Response:** `201 Created`

---

### Update Refund Request Status

**PUT** `/api/refundrequests/{id}/status`

**Authentication Required** - Admin/Pharmacist only

Update refund request status.

**Request Body:**

```json
{
  "status": "Approved",
  "notes": "Refund processed"
}
```

**Response:** `204 No Content`

---

## 16. Supplier Return Requests (`/api/supplierreturnrequests`)

### Get All Supplier Return Requests

**GET** `/api/supplierreturnrequests?status={status}`

**Authentication Required** - Admin/Pharmacist only

Get supplier return requests.

**Response:** `200 OK`

---

### Get Supplier Return Request by ID

**GET** `/api/supplierreturnrequests/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `200 OK`

---

### Create Supplier Return Request

**POST** `/api/supplierreturnrequests`

**Authentication Required** - Admin/Pharmacist only

Create a return request to supplier.

**Request Body:**

```json
{
  "batchId": 1,
  "medicineId": 1,
  "supplierId": 1,
  "reason": "Defective batch",
  "quantity": 10
}
```

**Response:** `201 Created`

---

### Update Supplier Return Request Status

**PUT** `/api/supplierreturnrequests/{id}/status`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

## 17. Banner Images (`/api/bannerimages`)

### Get All Banner Images

**GET** `/api/bannerimages?activeOnly={true}`

\*\*Authentication Required`

Get list of banner images.

**Query Parameters:**

- `activeOnly` (optional) - Filter active banners only

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "imageUrl": "https://example.com/banner.jpg",
    "title": "Summer Sale",
    "description": "50% off on all items",
    "linkUrl": "/sale",
    "isActive": true,
    "displayOrder": 1
  }
]
```

---

### Get Banner Image by ID

**GET** `/api/bannerimages/{id}`

\*\*Authentication Required`

**Response:** `200 OK`

---

### Create Banner Image

**POST** `/api/bannerimages`

**Authentication Required** - Admin/Pharmacist only

**Request Body:**

```json
{
  "imageUrl": "https://example.com/banner.jpg",
  "title": "Summer Sale",
  "description": "50% off on all items",
  "linkUrl": "/sale",
  "isActive": true,
  "displayOrder": 1
}
```

**Response:** `201 Created`

---

### Update Banner Image

**PUT** `/api/bannerimages/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

### Delete Banner Image

**DELETE** `/api/bannerimages/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `204 No Content`

---

## 18. Users (`/api/users`)

### Get All Users

**GET** `/api/users`

**Authentication Required** - Admin/Pharmacist only

Get list of all users.

**Response:** `200 OK`

```json
[
  {
    "id": 1,
    "fullName": "John Doe",
    "email": "john@example.com",
    "phone": "1234567890",
    "role": "Customer",
    "createdAt": "2024-01-01T00:00:00Z",
    "purchaseCount": 5
  }
]
```

---

### Get User by ID

**GET** `/api/users/{id}`

**Authentication Required** - Admin/Pharmacist only

**Response:** `200 OK`

---

### Update User

**PUT** `/api/users/{id}`

**Authentication Required** - Admin/Pharmacist only

Update user information.

**Request Body:**

```json
{
  "fullName": "John Updated",
  "phone": "9876543210",
  "role": "Customer"
}
```

**Response:** `204 No Content`

---

## Error Handling

All endpoints follow consistent error response format:

```json
{
  "message": "Error description",
  "error": "Detailed error message (in development)"
}
```

Common HTTP status codes:

- `200 OK` - Success
- `201 Created` - Resource created
- `204 No Content` - Success without content
- `400 Bad Request` - Invalid request
- `401 Unauthorized` - Authentication required
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Rate Limiting

Currently, there is no rate limiting implemented. For production, consider implementing rate limiting middleware.

## API Versioning

The API does not currently use versioning. All endpoints are under `/api/`. For future versions, consider using `/api/v1/`, `/api/v2/`, etc.

---

For more information, see:

- [Authentication Guide](AUTHENTICATION.md)
- [Features Documentation](FEATURES.md)
- [Swagger UI](https://localhost:5001/swagger) (when running locally)
