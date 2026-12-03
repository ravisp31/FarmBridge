#  FarmBridge — Direct Bulk Crop Marketplace

FarmBridge is a B2B agricultural bulk crop marketplace built with **ASP.NET MVC**, **C#**, **Entity Framework**, and **MS SQL Server**. It connects local farmers directly with apartments, restaurants, and bulk buyers—eliminating middlemen and providing real-time inventory tracking.

##  Key Features

 **Role-Based Access (Farmer & Buyer):** Separate workflows for farmers posting harvests and bulk buyers placing orders.
 **Interactive Crop Marketplace:**
  - Quick category filtering (**All Produce**, **Vegetables**, **Fruits**, **Grains & Pulses**) and location search by village or district.
  - Instant availability modal popup (**"Harvest Available!"** / **"All Produce Available!"**) with smooth auto-scroll to matching listings.
 **Automated Stock & Price Engine:**
  - Real-time total payable calculation (`OrderQuantityKg × PricePerKg`).
  - Automatic stock deduction when a bulk order is confirmed.
 **Full Order Management (CRUD) & Workflow Tracker:**
  - Live status progression: **Confirmed → Dispatched → Delivered**.
  - **Edit Order Details:** Update buyer contact info or order quantity with automatic price recalculation and stock adjustment.
  - **Delete / Cancel Order:** Automatically restores cancelled order quantities back to the farmer's available crop stock.
##  Tech Stack

- **Backend:** C#, ASP.NET MVC 5 (.NET Framework)
- **ORM / Data Access:** Entity Framework 6
- **Database:** Microsoft SQL Server / LocalDB (`FarmBridgeDB`)
- **Frontend:** Razor Views (`.cshtml`), HTML5, CSS3, JavaScript
##  Project Structure

```text
FarmBridge/
├── FarmBridge/
│   ├── Controllers/       # AccountController, CropsController, OrdersController
│   ├── Models/            # UserAccount, Crop, BulkOrder, FarmBridgeContext
│   ├── Views/             # Razor UI views for Marketplace, Orders, and Auth
│   └── Web.config         # Database connection string configuration
├── FarmBridge.slnx        # Visual Studio Solution file
└── FarmBridge.sql         # SQL Server database & table setup script
