# Developer Store Backend API

This document describes the business rules, state transitions, use cases, exception flows, and data model for the Developer Store API.

## Bounded Contexts

Developer Store provides API routes to store and manage data for a web store. Each bounded context is detailed below:

* [User](#section_user)
* [Customer](#section_customer)
* [Product](#section_product)
* [Cart](#section_cart)
* [Order](#section_order)
* [Payment](#section_payment)
* [Shipping](#section_shipping)
* [Data Model](#section_data_model)

<a id="section_user"></a>
### User

User identity and authentication are provided by [Keycloak](https://www.keycloak.org) SSO. Developer Store must **not** store user credentials or authentication profiles locally; only the `keycloak_user_id` (UUID) is referenced for ownership and auditing.

**Roles:**
* `Admin`
* `Employee`
* `Customer`

<a id="section_customer"></a>
### Customer

A Customer represents an authenticated user profile containing contact details and shipping addresses, enabling them to create carts, place orders, make payments, and track shipments.

**Business Rules:**
* Only authenticated and valid Keycloak users can register as a customer.
* Each `keycloak_user_id` can have **only one** active customer profile.
* Customers must include full auditable fields (`created_at`, `created_by`, `updated_at`, `updated_by`, `deleted_at`, `deleted_by`).
* Customers can register multiple shipping addresses and contacts, but **only one** active address and **only one** active contact may be marked as `is_principal = true`.
* **Ownership Rule:** Users with the `Customer` role can only view and edit their own customer profile, addresses, and contacts.

#### Use Case: UC-01 — Manage Customer Profile, Address, and Contact

* **Primary Actors:** `Customer`, `Admin`, `Employee`
* **Preconditions:** User is authenticated via Keycloak SSO.

**Main Flow:**
1. The authenticated user submits profile data along with an initial shipping address and contact information.
2. The System validates that no active profile exists for the `keycloak_user_id`.
3. The System marks the initial address and contact as `is_principal = true` and saves the Customer record with audit metadata.
4. When adding or updating a new address/contact with `is_principal = true`, the System atomically sets `is_principal = false` on the previous principal record.

**Exception Flows:**
* **EF-01 — Duplicate Customer Profile:** If an active profile already exists for the `keycloak_user_id`, the System rejects the creation (`409 Conflict`).
* **EF-02 — Deletion of Principal Address or Contact:** If a user attempts to soft-delete their only principal address or contact while other records exist (or while active), the System blocks the deletion (`422 Unprocessable Entity`) until another record is promoted to `is_principal = true`.
* **EF-03 — Account Deletion with Active Orders:** If a user attempts to soft-delete a Customer profile that has orders in `OPEN`, `PAYMENT_PROCESSING`, `AWAITING_PAYMENT`, `PAID`, or `SHIPPING` status, the System rejects the request (`409 Conflict`).

**Valid Roles:** `Admin`, `Employee`, `Customer`

<a id="section_product"></a>
### Product

Product manages the store catalog, pricing, and inventory levels.

**Business Rules:**
* Only valid administrative users can create, update, or soft-delete products.
* Products must include full auditable fields (`created_at`, `created_by`, `updated_at`, `updated_by`, `deleted_at`, `deleted_by`).
* Active products cannot share the same `title` and `category` combination.
* **Inventory Management (Two-Step Reservation):**
  * Stock is tracked via `available_quantity` and `reserved_quantity`.
  * `available_quantity` is increased or adjusted manually by an authorized user.
  * When an **Order** is created, requested quantities move from `available_quantity` to `reserved_quantity`.
  * When **Payment** is approved, `reserved_quantity` is permanently deducted.
  * If an **Order** is canceled or expires before payment, `reserved_quantity` returns to `available_quantity`.

#### Use Case: UC-02 — Manage Product Catalog and Stock

* **Primary Actors:** `Admin`, `Employee`
* **Preconditions:** User is authenticated with `Admin` or `Employee` role.

**Main Flow:**
1. An `Admin` or `Employee` submits product details (`title`, `category`, `price`, `available_quantity`).
2. The System validates uniqueness of `(title, category)` among active products and ensures `price > 0` and `available_quantity >= 0`.
3. The System persists the product with audit fields.
4. For stock updates, the System applies optimistic/pessimistic locking to safely increment or adjust `available_quantity`.

**Exception Flows:**
* **EF-01 — Duplicate Product Title and Category:** If an active product with the same `title` and `category` already exists, the System rejects the operation (`409 Conflict`).
* **EF-02 — Concurrent Stock Update Conflict:** If two concurrent transactions attempt to modify `available_quantity` simultaneously, the System serializes the update or rejects the stale version (`409 Conflict`) to prevent negative stock.
* **EF-03 — Soft-Deleting a Product in Active Carts or Orders:**
  * If a product is soft-deleted while present in `ACTIVE` carts, the product is flagged as unavailable so affected carts cannot proceed to checkout without removing it.
  * If a product has `reserved_quantity > 0` (linked to pending orders), soft-deletion marks it unavailable for new carts while preserving integrity for existing orders.

**Valid Roles:** `Admin`, `Employee` (Read-only access for `Customer`)

<a id="section_cart"></a>
### Cart

Cart stores and manages product items selected by an authenticated user before checkout. Cart records are preserved for history and never physically deleted.

**Business Rules:**
* Only authenticated users with a valid Customer profile can create and manage carts.
* Carts must include full auditable fields (`created_at`, `created_by`, `updated_at`, `updated_by`, `deleted_at`, `deleted_by`).
* A customer can have **only one** `ACTIVE` cart at a time.
* Users can only add active products where `requested_quantity <= product.available_quantity`.
* Adding an existing product to the active cart increments its item quantity, provided the total does not exceed `product.available_quantity`.
* When a user clears all items from their active cart, the cart status transitions to `CLOSED`.
* When a user converts the active cart into an Order, the cart status transitions to `CLOSED`.
* **Ownership Rule:** Users with the `Customer` role can only view and modify their own cart.

#### Use Case: UC-03 — Manage Active Shopping Cart

* **Primary Actor:** `Customer` (or `Admin`/`Employee` on behalf of a customer)
* **Preconditions:** Customer profile exists and is active.

**Main Flow:**
1. The Customer adds a product and desired `quantity` to their cart.
2. If no `ACTIVE` cart exists for the Customer, the System creates one; otherwise, it retrieves the existing `ACTIVE` cart.
3. The System verifies that the product is active (`deleted_at IS NULL`) and `total_item_quantity <= product.available_quantity`.
4. The System adds or increments the item in `cart_item` and updates cart audit timestamps.

**Exception Flows:**
* **EF-01 — Insufficient Stock on Add/Increment:** If the requested quantity (or existing cart quantity + added quantity) exceeds `product.available_quantity`, the System rejects the update (`422 Unprocessable Entity`) and returns the maximum available stock.
* **EF-02 — Inactive or Soft-Deleted Product:** If the product was soft-deleted or has `available_quantity = 0`, the System rejects adding the item (`422 Unprocessable Entity`).
* **EF-03 — Stale Cart Validation at Checkout:** If stock drops or a product is soft-deleted *after* being added to the cart, attempting to convert the cart into an Order fails (`422 Unprocessable Entity`), prompting the Customer to adjust or remove unavailable items.

**Valid Roles:** `Admin`, `Employee`, `Customer`

<a id="section_order"></a>
### Order

Order manages customer purchases generated from an active cart and orchestrates the lifecycle across Payment and Shipping.

**Order Lifecycle States:**
`OPEN` $\rightarrow$ `PAYMENT_PROCESSING` / `AWAITING_PAYMENT` $\rightarrow$ `PAID` $\rightarrow$ `SHIPPING` $\rightarrow$ `COMPLETED` (or `CANCELED`)

**Business Rules:**
* Only authenticated users with a valid Customer profile can create orders.
* An order can only be created from a valid `ACTIVE` cart containing at least one item and a Customer with a principal shipping address.
* **Data Snapshot:** Upon order creation, the System freezes (copies) the current `unit_price` of each product into `order_item` and snapshots the customer's principal `shipping_address` into the order record.
* Upon order creation, the source cart is marked `CLOSED` and product stock moves from `available_quantity` to `reserved_quantity`.
* Users **cannot** edit order items or the shipping address once the order is created.
* Orders must include full auditable fields (`created_at`, `created_by`, `updated_at`, `updated_by`, `deleted_at`, `deleted_by`).
* **Ownership Rule:** Users with the `Customer` role can only view and cancel their own orders.

#### Use Case: UC-04 — Create and Cancel Order

* **Primary Actor:** `Customer`
* **Preconditions:** Customer has an `ACTIVE` cart with at least one valid item and a principal shipping address.

**Main Flow (Order Creation):**
1. The Customer requests checkout for their `ACTIVE` cart.
2. The System locks the target product rows, re-validates stock availability (`quantity <= available_quantity`) and product active status, and verifies the Customer's principal shipping address.
3. The System creates the Order in `OPEN` status with `order_item` price snapshots and `shipping_snapshot`.
4. The System moves item quantities from `product.available_quantity` to `product.reserved_quantity` and updates the Cart status to `CLOSED`.

**Alternative & Exception Flows:**
* **AF-01 — Customer Cancels Open Order:**
  1. The Customer requests cancellation of an order in `OPEN` or `AWAITING_PAYMENT` status.
  2. The System transitions the Order status to `CANCELED` and returns all item quantities from `product.reserved_quantity` back to `product.available_quantity`.
* **EF-01 — Empty Cart or Missing Principal Address:** If the cart has no items or the Customer lacks a principal shipping address, the System rejects order creation (`422 Unprocessable Entity`).
* **EF-02 — Race Condition on Stock During Checkout:** If another customer reserves the last available stock simultaneously, the transaction rolls back (`409 Conflict`) without closing the cart or creating the order.
* **EF-03 — Invalid Cancellation Attempt:** If the Customer attempts to cancel an order already in `PAYMENT_PROCESSING`, `PAID`, `SHIPPING`, or `COMPLETED` status, the System blocks cancellation (`422 Unprocessable Entity`).

**Valid Roles:** `Admin`, `Employee`, `Customer`

<a id="section_payment"></a>
### Payment

Payment handles financial transactions for an order. An order is only eligible for shipping once payment is approved.

**Business Rules:**
* **Idempotency:** Every payment attempt must generate a unique `idempotency_key` sent to the Payment Gateway to prevent duplicate charges.
* **Immutability of Approval:** An order can only transition to `PAID` when a linked payment record reaches `APPROVED` status.
* **Stock Confirmation:** Upon `APPROVED` status, the system permanently deducts the order's items from `product.reserved_quantity` and automatically initializes the **Shipping** record in `PREPARING` status.

#### Use Case: UC-05 — Process Payment for an Open Order

* **Primary Actor:** `Customer`
* **Secondary Actor:** Payment Gateway (External API)
* **Preconditions:** User is authenticated; Order belongs to the user, has status `OPEN` (or `AWAITING_PAYMENT`), and `total_amount > 0`.

**Main Flow (Synchronous Approval — e.g., Credit Card):**
1. The Customer accesses an `OPEN` order and selects **"Make Payment"**.
2. The System displays the consolidated `total_amount` and available payment methods (e.g., Credit Card, Pix).
3. The Customer selects a payment method, enters required payment details, and confirms.
4. The System transitions the order status to `PAYMENT_PROCESSING` (locking concurrent payment attempts) and submits the transaction with an `idempotency_key` to the Payment Gateway.
5. The Payment Gateway processes the charge and returns `APPROVED`.
6. The System records the transaction receipt (`APPROVED`), permanently deducts `reserved_quantity` from stock, transitions the order status to `PAID`, and triggers the **Shipping** flow (`PREPARING`).
7. The System displays the payment confirmation and receipt to the Customer.

**Alternative & Exception Flows:**
* **AF-01 — Asynchronous Payment (e.g., Pix / Boleto):**
  1. At Step 5, the Payment Gateway generates a QR Code/payment slip and returns `AWAITING_PAYMENT`.
  2. The System updates the order status to `AWAITING_PAYMENT` and displays payment instructions and expiration time to the Customer.
  3. Once paid externally, the Payment Gateway notifies the System via **Webhook**, resuming the Main Flow at Step 6. (If expired without payment, the order is canceled and reserved stock is released).
* **EF-01 — Payment Refused by Gateway:**
  1. At Step 5, the Payment Gateway returns `REFUSED` (e.g., insufficient funds, invalid card).
  2. The System records the failed attempt (`REFUSED` + reason) in the payment history.
  3. The System reverts the order status from `PAYMENT_PROCESSING` back to `OPEN`.
  4. The System notifies the Customer and allows selecting another payment method or retrying.
* **EF-02 — Gateway Timeout / Communication Failure:**
  1. At Step 4, the System does not receive a response within the timeout window.
  2. Before unlocking the order, the System queries the Payment Gateway using the `idempotency_key` to verify whether the charge succeeded.
  3. If approved, the System resumes at Step 6; if not found or failed, the System reverts the order status to `OPEN` and prompts the Customer to retry.

**Valid Roles:** `Admin`, `Customer` (restricted to own orders)

<a id="section_shipping"></a>
### Shipping

Shipping manages the fulfillment, dispatch, and delivery tracking of paid orders.

**Business Rules:**
* A shipment record is automatically created with status `PREPARING` as soon as the order reaches `PAID`.
* Orders cannot be dispatched (`SHIPPED`) without a valid `carrier` name and `tracking_code`.
* When delivery is confirmed (`DELIVERED`), the parent order transitions to `COMPLETED`.

#### Use Case: UC-06 — Fulfill and Complete Order Shipment

* **Primary Actors:** `Employee`, `Admin`, System
* **Secondary Actors:** `Customer`, Carrier / Logistics Webhook
* **Preconditions:** Order status is `PAID`; valid shipping address snapshot is attached to the order.

**Main Flow:**
1. Upon payment approval (`PAID`), the System initializes a Shipping record with status `PREPARING` using the order's shipping address snapshot.
2. An `Employee` or `Admin` views orders in `PREPARING` status, packs the items, and submits the `carrier` and `tracking_code` in the System.
3. The System updates the Shipping status to `SHIPPED`, transitions the Order status to `SHIPPING`, records `shipped_at`, and notifies the `Customer` with tracking details.
4. The `Customer` tracks shipment progress via the order details endpoint.
5. Upon delivery confirmation (via Carrier Webhook or manual confirmation by `Employee`/`Admin`), the System updates Shipping status to `DELIVERED`, records `delivered_at`, and transitions the Order status to `COMPLETED`.

**Alternative & Exception Flows:**
* **AF-01 — Failed Delivery Attempt:**
  1. The carrier reports an unsuccessful delivery attempt (e.g., recipient absent).
  2. The System logs the attempt in the shipping history, sets status to `DELIVERY_ATTEMPT_FAILED`, and notifies the `Customer`.
* **EF-01 — Returned or Lost Package:**
  1. The carrier confirms the package is lost or returned to sender.
  2. The System updates Shipping status to `RETURNED` (or `LOST`) and alerts an `Admin` to initiate a replacement shipment or payment refund (`REFUNDED`).

**Valid Roles:** `Admin`, `Employee` (Read-only tracking access for `Customer`)

<a id="section_data_model"></a>
### Data Model

#### Entity-Relationship Diagram

```
+-------------------+       +-------------------+       +-------------------+
|     CUSTOMER      |       | CUSTOMER_ADDRESS  |       |      PRODUCT      |
+-------------------+       +-------------------+       +-------------------+
| id (PK)           |1-----*| id (PK)           |       | id (PK)           |
| keycloak_user_id  |       | customer_id (FK)  |       | title             |
| full_name         |       | street, number    |       | category          |
| email, phone      |       | city, state, zip  |       | price             |
| created_by/at     |       | is_principal      |       | available_qty     |
| updated_by/at     |       | created_by/at     |       | reserved_qty      |
| deleted_by/at     |       | deleted_by/at     |       | created_by/at     |
+-------------------+       +-------------------+       | deleted_by/at     |
         | 1                                            +-------------------+
         |                                                       | 1
         +-----------------------+                               |
         | *                     | *                             | *
+-------------------+   +-------------------+           +-------------------+
|       CART        |   |      ORDERS       |           |     CART_ITEM     |
+-------------------+   +-------------------+           +-------------------+
| id (PK)           |1-1| id (PK)           |           | id (PK)           |
| customer_id (FK)  |---| cart_id (FK)      |           | cart_id (FK)      |
| status            |   | customer_id (FK)  |           | product_id (FK)   |
| created_by/at     |   | shipping_snapshot |           | quantity          |
| updated_by/at     |   | total_amount      |           +-------------------+
| deleted_by/at     |   | status            |           +-------------------+
+-------------------+   | created_by/at     |           |    ORDER_ITEM     |
                        | updated_by/at     |           +-------------------+
                        | deleted_by/at     |           | id (PK)           |
                        +-------------------+           | order_id (FK)     |
                           | 1          | 1             | product_id (FK)   |
                           |            |               | quantity          |
                           | *          | 1             | unit_price        |
                  +---------------+  +---------------+  +-------------------+
                  |    PAYMENT    |  |   SHIPPING    |
                  +---------------+  +---------------+
                  | id (PK)       |  | id (PK)       |
                  | order_id (FK) |  | order_id (FK) |
                  | idempotency_k |  | carrier       |
                  | method        |  | tracking_code |
                  | amount        |  | status        |
                  | status        |  | shipped_at    |
                  | gateway_tx_id |  | delivered_at  |
                  | failure_reason|  | created_by/at |
                  | created_by/at |  | updated_by/at |
                  +---------------+  +---------------+
```

#### Table Constraints & Indexes

1. **Standard Audit Columns (All Core Tables):** `created_at`, `created_by` (UUID), `updated_at`, `updated_by` (UUID), `deleted_at`, `deleted_by` (UUID).
2. **`customer` & `customer_address` / `customer_contact`:**
   * Unique index on `customer(keycloak_user_id) WHERE deleted_at IS NULL`.
   * Partial unique index on `(customer_id) WHERE is_principal = true AND deleted_at IS NULL`.
3. **`product`:**
   * Composite unique index on `(title, category) WHERE deleted_at IS NULL`.
   * Check constraints ensuring `available_qty >= 0` and `reserved_qty >= 0`.
4. **`cart`:**
   * Partial unique index on `(customer_id) WHERE status = 'ACTIVE' AND deleted_at IS NULL`.
5. **`orders`:**
   * Stores `shipping_snapshot` (JSONB) and references `cart_id` (unique) to prevent duplicate orders from the same cart.
6. **`payment`:**
   * `1:N` relationship with `orders` to retain history of refused attempts; unique index on `idempotency_key`.
7. **`shipping`:**
   * `1:1` (or `1:N` for reshipments) relationship with `orders`, created automatically when `orders.status = 'PAID'`.