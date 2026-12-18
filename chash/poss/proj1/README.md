https://chatgpt.com/share/6b24f884-90dc-83ec-bb82-412edde60681

# SwiftPOS — C# Point of Sale System

A learning/portfolio POS web application built with ASP.NET Core MVC, Entity Framework Core and SQLite.

## Requirements
- .NET 10 SDK
- Visual Studio 2026 (ASP.NET and web development workload) or VS Code
- Internet connection for Bootstrap CDN on first page load

## Run the application
1. Extract the ZIP file.
2. Open a terminal in the `PointOfSaleSystem` folder.
3. Run `dotnet restore`.
4. Run `dotnet run`.
5. Open the HTTPS or HTTP URL printed in the terminal (usually `https://localhost:7xxx`).

The application creates `pos.db` automatically and inserts sample products the first time it starts.

## Try the app
- Dashboard: see sales totals, transaction count and low-stock alerts.
- Products: add, edit, search and delete products.
- New Sale: click product tiles to add them to the cart; enter cash received; complete checkout.
- Sales History: filter sales by date and inspect individual transactions.
- Receipt: print the receipt after checkout.

Sample products are inserted automatically. Example SKU values: DRK001, DRK002, SNK001, SNK002, STN001, STN002.

## Important implementation notes
- Checkout prices are loaded from the database on the server. The browser sends only product IDs and quantities.
- Checkout validates stock and cash received, then saves the sale and decrements inventory in a database transaction.
- Tax is set to 0% in `Services/SalesService.cs`. Configure tax according to your jurisdiction and business requirements before real use.
- Currency display is set to MYR in the browser and follows the server's current culture for C# currency formatting.
- `EnsureCreated` is used to make first-run setup easy. For an evolving production application, replace it with EF Core migrations.
- This is a starter project, not production-ready payment software. Add authentication/authorization, audit logging, backups, concurrency protection, robust receipt numbering, tests, and secure deployment before real retail use.
- The sample does not connect to a payment gateway or physical barcode scanner. A USB scanner that types a SKU into the search field can be used as keyboard input.

## Main code walkthrough
1. `Program.cs` registers MVC, the SQLite EF Core context and the sales service; it creates the database and seeds sample products.
2. `Models/Product.cs` defines product data and validation rules.
3. `Models/Sale.cs` and `SaleItem` store the receipt header and its line items. Product name and price are snapshotted on the sale item so old receipts remain readable if a product is later renamed or repriced.
4. `Data/PosDbContext.cs` defines database tables and unique indexes for SKU and receipt number.
5. `Controllers/ProductsController.cs` implements product listing, searching, creation, editing and deletion.
6. `Views/Pos/Index.cshtml` renders the checkout screen. `wwwroot/js/pos.js` manages the cart in the browser and sends product IDs and quantities to the server.
7. `Services/SalesService.cs` is the critical checkout layer: it reloads products/prices, validates stock and cash, creates sale items, reduces stock, and commits everything together.
8. `Controllers/DashboardController.cs` and its view calculate and display business summaries.
9. `Controllers/SalesController.cs` provides sales history and transaction detail pages.

## Suggested next improvements
- ASP.NET Core Identity for staff login and roles (cashier/manager).
- EF Core migrations and SQL Server for multi-user deployment.
- Product categories as a separate table.
- Discount and tax configuration.
- Refunds, voids and cash drawer reconciliation.
- Unit/integration tests for checkout and inventory rules.
- Payment gateway integration using a provider's official SDK.
