# CleanCart API

A full-featured e-commerce REST API built with **Clean Architecture + CQRS** on .NET 9.

## Architecture

```
CleanCart.Domain          → Entities, Interfaces, Domain Events, Enums
CleanCart.Application     → CQRS Handlers, DTOs, Validators, AutoMapper Profiles
CleanCart.Infrastructure  → EF Core DbContext, Repositories, JWT, MockPaymentGateway, Dapper Reports
CleanCart.API             → Controllers, Swagger, Middleware, Program.cs
```

Dependency flow: `API → Infrastructure → Application → Domain`

---

## Prerequisites

- .NET 9 SDK
- SQL Server LocalDB (ships with Visual Studio) or any SQL Server instance
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

---

## Getting Started

### 1. Apply the database migration

Run from the solution root (`CleanCart/`):

```bash
dotnet ef database update \
  --project src/CleanCart.Infrastructure \
  --startup-project src/CleanCart.API
```

This creates the `CleanCartDb` database and seeds:
- **Admin user**: `admin@cleancart.com` / `Admin123!`
- **5 sample products** (Electronics, Footwear, Kitchen, Sports, Office)

### 2. Run the API

```bash
dotnet run --project src/CleanCart.API
```

Or press **F5** in Visual Studio / Rider.

### 3. Open Swagger UI

Navigate to: **https://localhost:7xxx/swagger** (port shown in console output)

---

## Full Test Flow in Swagger      curl -X 'POST' \
  'http://localhost:5153/api/auth/register' \
  -H 'accept: application/json' \
  -H 'Content-Type: application/json' \
  -d '{
  "email": "ayobambam@cleancart.com",
  "password": "AdminBam123",
  "firstName": "Ayo",
  "lastName": "Adeoyo",
  "role": "Admin"
}'

curl -X 'POST' \
  'http://localhost:5153/api/auth/register' \
  -H 'accept: application/json' \
  -H 'Content-Type: application/json' \
  -d '{
  "email": "ayo@cleancart.com",
  "password": "AdminBam123",
  "firstName": "Ayo",
  "lastName": "Adeoyo",
  "role": "Customer"
}'

curl -X 'POST' \
  'http://localhost:5153/api/auth/register' \
  -H 'accept: application/json' \
  -H 'Content-Type: application/json' \
  -d '{
  "email": "adebami@gmail.com",
  "password": "ayodam1234",
  "firstName": "ade",
  "lastName": "bam",
  "role": "Customer"
}'
{
  "id": "8783527a-daa7-4867-9c9b-3a6883965f59",
  "email": "abcde@gmail.com",
  "firstName": "abc",
  "lastName": "def",
  "role": "Customer"
}
### Step 1 — Login as Admin
```
POST /api/auth/login
{ "email": "admin@cleancart.com", "password": "Admin123!" }
```
Copy the `token` from the response.

### Step 2 — Authorize in Swagger
Click the **Authorize** button (top right) and enter:
```
Bearer <paste-your-token-here>
```

### Step 3 — Browse Products
```
GET /api/products?page=1&pageSize=10
GET /api/products?category=Electronics
GET /api/products?minPrice=20&maxPrice=100
```

### Step 4 — Register a Customer (optional)
```
POST /api/auth/register
{ "email": "you@example.com", "password": "Test123!", "firstName": "Jane", "lastName": "Doe", "role": "Customer" }
```
Login with the new account to get a customer JWT.

### Step 5 — Add Items to Cart
```
POST /api/cart/items
{ "productId": "<product-guid>", "quantity": 2 }
```

### Step 6 — View Cart
```
GET /api/cart
```

### Step 7 — Place Order
```
POST /api/orders
{ "shippingAddress": "123 Main St, Springfield, IL 62701" }
```
Note the returned `orderId`.

### Step 8 — Process Payment
```
POST /api/payments/process/{orderId}
```
- Orders under **$10,000** → Payment succeeds, order status → `Paid`
- Orders **$10,000+** → Payment fails, order status → `PaymentFailed` (retry allowed)

### Step 9 — Check Order Status
```
GET /api/orders/{orderId}/status
```
Returns full status history with timestamps.

### Step 10 — Admin: Change Order Status
```
PUT /api/admin/orders/{orderId}/status
{ "newStatus": 3, "note": "Shipped via FedEx" }
```
Status values: `0=Pending, 1=Confirmed, 2=Paid, 3=Shipped, 4=Delivered, 5=Cancelled, 6=PaymentFailed`

### Step 11 — Admin Reports (Dapper read side)
```
GET /api/admin/reports/sales
GET /api/admin/reports/low-stock?threshold=5
```

### Step 12 — Seed Test Data (Development only)
```
POST /api/test/seed
```
Creates a test customer (`customer@test.com` / `Test123!`) and extra products.

---

## Testing In-App Notifications

Notifications are created automatically by domain events — no manual setup needed.
Every time an order is placed, a payment is processed, or an admin changes an order status,
a `UserNotification` row is written to the database and returned via the notifications API.

### Notification types

| Type value | Triggered by |
|---|---|
| `0` OrderPlaced | Placing an order |
| `1` OrderStatusChanged | Admin updating order status |
| `2` PaymentSucceeded | Successful payment |
| `3` PaymentFailed | Failed payment (amount ≥ $10,000) |

### Step-by-step test script in Swagger

> All steps below assume you are logged in as a **Customer** and have the JWT set in Authorize.
> Use `POST /api/test/seed` first if you need a quick test user and products.

---

**Step 1 — Register and login as a customer**
```
POST /api/auth/register
{
  "email": "notify-test@example.com",
  "password": "Test123!",
  "firstName": "Notify",
  "lastName": "Tester",
  "role": "Customer"
}
```
Then login:
```
POST /api/auth/login
{ "email": "notify-test@example.com", "password": "Test123!" }
```
Copy the token and click **Authorize** → `Bearer <token>`.

---

**Step 2 — Check notifications (should be empty)**
```
GET /api/notifications
```
Expected response:
```json
{ "items": [], "totalCount": 0, "unreadCount": 0, "page": 1, "pageSize": 20 }
```

---

**Step 3 — Add a product to cart and place an order**
```
POST /api/cart/items
{ "productId": "<any-product-guid-from-GET-/api/products>", "quantity": 1 }

POST /api/orders
{ "shippingAddress": "1 Test Street, Springfield" }
```
Note the returned `orderId`.

---

**Step 4 — Check notifications — OrderPlaced should appear**
```
GET /api/notifications
```
Expected: one unread notification with `type: 0` (OrderPlaced), title `"Order Confirmed"`.

```
GET /api/notifications/unread-count
```
Expected: `{ "unreadCount": 1 }`

---

**Step 5 — Process payment (triggers PaymentSucceeded notification)**
```
POST /api/payments/process/{orderId}
```
For a payment failure test, first create an order with total ≥ $10,000 by adding many high-value items.

---

**Step 6 — Check notifications again**
```
GET /api/notifications
```
Expected: two notifications — `OrderPlaced` and `PaymentSucceeded` (or `PaymentFailed`), both unread.
`unreadCount` should now be `2`.

---

**Step 7 — Admin changes order status (triggers OrderStatusChanged notification)**

Switch to an **Admin** JWT (login as `admin@cleancart.com` / `Admin123!`, re-authorize):
```
PUT /api/admin/orders/{orderId}/status
{ "newStatus": 3, "note": "Shipped via FedEx" }
```
Switch back to the **Customer** JWT and check notifications:
```
GET /api/notifications
```
Expected: three notifications. The newest has `type: 1` (OrderStatusChanged), title `"Order Status: Shipped"`.
`unreadCount` is now `3`.

---

**Step 8 — Mark a single notification as read**

Copy the `id` of any notification from the list above:
```
PUT /api/notifications/{notificationId}/read
```
Expected: `204 No Content`.

Call `GET /api/notifications/unread-count` — count drops by 1.

---

**Step 9 — Mark all notifications as read**
```
PUT /api/notifications/read-all
```
Expected: `204 No Content`.

```
GET /api/notifications/unread-count
```
Expected: `{ "unreadCount": 0 }`

```
GET /api/notifications
```
All items now have `"isRead": true` and a populated `readAt` timestamp.

---

**Step 10 — Verify console log output**

In the terminal where the API is running, you should see lines like:
```
[MockEmail]        To: notify-test@example.com | Subject: Order Confirmed | Body: ...
[InAppNotification] UserId=... | Type=OrderPlaced | Title=Order Confirmed
[MockEmail]        To: notify-test@example.com | Subject: Payment Received | Body: ...
[InAppNotification] UserId=... | Type=PaymentSucceeded | Title=Payment Received
[MockEmail]        To: notify-test@example.com | Subject: Order Status: Shipped | Body: ...
[InAppNotification] UserId=... | Type=OrderStatusChanged | Title=Order Status: Shipped
```

### Notification cleanup
`NotificationCleanupService` runs every 24 hours and deletes notifications older than 30 days:
```
[NotificationCleanup] Service started. Purge interval: 1.00:00:00, Retention: 30 days
[NotificationCleanup] Purged notifications older than 30 days at 2024-01-31 00:00:00
```

---

## Testing Admin Order Processing

Admins have full, unrestricted access to every order — they can view, process payments, and
change status without being the order owner. Customers are restricted to their own orders.

### Admin order management surface

| Endpoint | Description |
|---|---|
| `GET /api/admin/orders` | List all orders |
| `GET /api/admin/orders/{orderId}` | View any single order |
| `GET /api/admin/orders/{orderId}/status` | Full status history for any order |
| `PUT /api/admin/orders/{orderId}/status` | Change order status |
| `POST /api/admin/orders/{orderId}/process-payment` | Process payment for any order |
| `GET /api/admin/orders/{orderId}/payment-status` | View payment status for any order |

### Ownership enforcement on customer endpoints

| Endpoint | Customer | Admin |
|---|---|---|
| `POST /api/payments/process/{orderId}` | Own orders only — `403` otherwise | Bypassed |
| `GET /api/payments/status/{orderId}` | Own orders only — `403` otherwise | Bypassed |

---

### Step-by-step test script in Swagger

> You will need two browser tabs or two Swagger Authorize sessions — one for the **Customer** JWT and one for the **Admin** JWT.

---

**Step 1 — Seed test data**
```
POST /api/test/seed
```
This creates `customer@test.com` / `Test123!` and extra products in one call.

---

**Step 2 — Login as Customer and place an order**

Login as customer:
```
POST /api/auth/login
{ "email": "customer@test.com", "password": "Test123!" }
```
Authorize with the customer token. Then add to cart and place an order:
```
POST /api/cart/items
{ "productId": "<product-guid-from-GET-/api/products>", "quantity": 1 }

POST /api/orders
{ "shippingAddress": "42 Customer Lane, Springfield" }
```
Note the returned `orderId`.

---

**Step 3 — Verify customer ownership enforcement**

Try to view payment status before any payment exists — this confirms the ownership check works:
```
GET /api/payments/status/{orderId}
```
Expected: `404` (no payment yet — correct).

Now try to access another user's order ID (use any random GUID):
```
POST /api/payments/process/00000000-0000-0000-0000-000000000099
```
Expected: `404` (order not found — correct, not a `403` leak).

---

**Step 4 — Login as Admin and view the customer's order**

Login as admin:
```
POST /api/auth/login
{ "email": "admin@cleancart.com", "password": "Admin123!" }
```
Re-authorize with the admin token. Then:
```
GET /api/admin/orders
```
Find the customer's order in the list and copy its `id`.

```
GET /api/admin/orders/{orderId}
```
Expected: full order details including items, status, and shipping address.

---

**Step 5 — Admin processes payment for the customer's order**
```
POST /api/admin/orders/{orderId}/process-payment
```
No request body needed.

Expected response: a `paymentTransactionId` (GUID).

Console output:
```
[MockPaymentGateway] Processing payment for Order ... | Amount: $xx.xx
[MockPaymentGateway] Payment SUCCEEDED for Order ...
[MockEmail] To: customer@test.com | Subject: Payment Received | Body: ...
[InAppNotification] UserId=... | Type=PaymentSucceeded | Title=Payment Received
```

---

**Step 6 — Admin checks payment status**
```
GET /api/admin/orders/{orderId}/payment-status
```
Expected response:
```json
{
  "orderId": "...",
  "orderNumber": "ORD-...",
  "status": 1,
  "amount": 89.99,
  "failureReason": null,
  "processedAt": "2024-..."
}
```
`status: 1` = `PaymentSucceeded`.

---

**Step 7 — Admin checks full order status history**
```
GET /api/admin/orders/{orderId}/status
```
Expected: history entries showing `Pending → Paid` with timestamps and notes.

---

**Step 8 — Admin advances the order through the lifecycle**
```
PUT /api/admin/orders/{orderId}/status
{ "newStatus": 1, "note": "Order confirmed by warehouse" }
```
Then ship it:
```
PUT /api/admin/orders/{orderId}/status
{ "newStatus": 3, "note": "Dispatched via FedEx, tracking: FX123456" }
```
Then deliver:
```
PUT /api/admin/orders/{orderId}/status
{ "newStatus": 4, "note": "Delivered successfully" }
```

Status values: `0=Pending, 1=Confirmed, 2=Paid, 3=Shipped, 4=Delivered, 5=Cancelled, 6=PaymentFailed`

---

**Step 9 — Switch back to Customer JWT and verify notifications**

Re-authorize with the customer token:
```
GET /api/notifications
```
Expected: notifications for `OrderPlaced`, `PaymentSucceeded`, and three `OrderStatusChanged`
entries (Confirmed, Shipped, Delivered) — all unread.

```
GET /api/notifications/unread-count
```
Expected: `{ "unreadCount": 5 }`

---

**Step 10 — Test payment failure path (admin)**

Place a new order as the customer with a product quantity that pushes total ≥ $10,000,
then as admin:
```
POST /api/admin/orders/{newOrderId}/process-payment
```
Expected: transaction ID returned, but order status becomes `PaymentFailed`.

```
GET /api/admin/orders/{newOrderId}/payment-status
```
Expected: `"status": 2` (Failed) with a `failureReason` explaining the threshold.

To retry, process payment again after the issue is resolved — the gateway will succeed
once the order total drops below $10,000 (adjust stock/quantity via admin inventory endpoint).

---

## Testing Logout & Token Revocation

### How it works
When you call `POST /api/auth/logout`, the current token's `jti` (JWT ID) is written to the `RevokedTokens` table. The revocation middleware checks every subsequent request against that table. Even if the token hasn't expired yet, it will be rejected with `401`.

A background service (`TokenCleanupService`) runs every hour and deletes rows whose natural expiry has passed, keeping the table lean.

### Step-by-step in Swagger

**1. Login and authorize**
```
POST /api/auth/login
{ "email": "admin@cleancart.com", "password": "Admin123!" }
```
Copy the `token`. Click **Authorize** in Swagger and enter `Bearer <token>`.

**2. Confirm the token works**
```
GET /api/admin/users
```
Should return the user list with `200 OK`.

**3. Logout**
```
POST /api/auth/logout
```
No request body needed — the token is read from the `Authorization` header automatically.
You will receive `204 No Content`.

**4. Try the same protected endpoint again (same token, same Swagger session)**
```
GET /api/admin/users
```
You will now receive:
```json
{ "status": 401, "message": "Token has been revoked. Please log in again." }
```

**5. Login again to get a fresh token**
```
POST /api/auth/login
{ "email": "admin@cleancart.com", "password": "Admin123!" }
```
Click **Authorize** again, paste the new token, and all protected endpoints work normally.

### Admin user management endpoints
All three require an `Admin` JWT in the Authorize header:

| Endpoint | Returns |
|---|---|
| `GET /api/admin/users` | All registered users |
| `GET /api/admin/users/customers` | Customers only |
| `GET /api/admin/users/admins` | Admins only |

### Token cleanup
The `TokenCleanupService` logs its activity to the console:
```
[TokenCleanup] Service started. Purge interval: 01:00:00
[TokenCleanup] Expired revoked tokens purged at 2024-01-01 13:00:00
```
Revoked tokens are automatically removed once their original expiry time passes, so the `RevokedTokens` table never accumulates stale rows.

---

## Mock Services

| Service | Behaviour |
|---|---|
| **MockPaymentGateway** | Succeeds for amount < $10,000; fails for ≥ $10,000 |
| **MockNotificationService** | Logs emails/SMS to console via `ILogger` |

Watch the console output for `[MockEmail]` and `[MockPaymentGateway]` log lines.

---

## Key Packages

| Package | Version | Purpose |
|---|---|---|
| MediatR | 12.4.1 | CQRS pipeline |
| FluentValidation | 11.11.0 | Request validation |
| AutoMapper | 16.1.1 | Entity ↔ DTO mapping |
| EF Core SqlServer | 9.0.4 | ORM + migrations |
| Dapper | 2.1.66 | Read-side reports |
| BCrypt.Net-Next | 4.0.3 | Password hashing |
| Swashbuckle | 7.3.1 | Swagger UI |
| JwtBearer | 9.0.4 | JWT authentication |

---

## Connection String

Configured in `appsettings.json`:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CleanCartDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

Change to any SQL Server instance as needed.
