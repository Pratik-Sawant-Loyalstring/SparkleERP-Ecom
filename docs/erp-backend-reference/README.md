# Sparkle ERP backend reference

Complete reference of `SparkleErpBackendNew` (solution `GoldStringWebApp.sln`), saved so the new Sparkle project can reuse the same business model.

| File | What it contains |
| --- | --- |
| This file | Architecture, how the jewellery data fits together, and the main APIs |
| [TABLES.md](TABLES.md) | All 252 tables with every column and type |
| [APIS.md](APIS.md) | All 1,156 HTTP endpoints, grouped by controller, with the request type |
| [tables.json](tables.json) | Same table catalog in JSON |
| [apis.json](apis.json) | Same endpoint catalog in JSON |

Source path: `C:\Users\sagar\OneDrive\Desktop\Sparkle_All_Backend_Code\All Backend Code\SparkleErpBackendNew`

## Solution layout

ASP.NET Core 8 Web API. EF Core 8 against SQL Server. Four projects:

| Project | Role |
| --- | --- |
| `GoldStringWebApp` | Controllers, JWT, Swagger, SignalR hubs, `Program.cs` |
| `BusinessAccessLayer` | Services (`Service\` and `IServices\`). About 100 services. |
| `DataAccessLayer` | `GoldStringWebAppContext` and repositories |
| `DataTransferObject` | Entity classes and view models. Entities are the database tables. |

Request path: Controller → service → EF `DbSet` → SQL Server.

JSON keeps PascalCase (`PropertyNamingPolicy = null`). A typical newer response is `{ Success, Message, Data }`. Older actions return the entity or `{ success, message }` directly.

Auth is JWT bearer (`Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`). Swagger is at `/swagger`.

Live updates:

- `/hubs/payment` — `SubscribeToPayment(clientCode, invoiceId, orderId)`
- `/hubs/rfid` — `SubscribeToRFID(clientCode, deviceId)`

`CustomerDashBoardController` is an MVC controller with no API actions. Customer dashboard data is on `ReportsController`. `WeatherForecastController` is the unused ASP.NET sample.

## Tenancy

Each jewellery company is one database. `ClientOnboarding.OrganisationName` is copied into the SQL connection as `InitialCatalog`. The same server hosts many client databases.

`ClientCode` is still written on almost every business row inside that database. Branch is the next scope (`BranchId` on stock, invoice, and users). Counter is the sales desk (`tblCounter`).

`POST api/ClientOnboarding/AddClientOnboarding` creates the client, then `EnsureDatabaseColumns` alters that client's database and seeds default categories and print templates. `POST api/Admin/BackupClientDatabase` and `BackupAllDatabases` back those databases up. `LocalDatabaseMigrationController` moves a client between a local database and the server.

## How a piece of jewellery is stored

Catalog and stock are different things.

1. **Masters** describe the design: `tblCategory` → `tblProducts` → `tblDesign` → `tblSKU`. Purity is `tblPurity`. Collection, occasion, packet, and box are extra groupings. Diamond and stone masters (`tblDiamondMaster`, `tblStoneMaster`, attributes, size-weight-rate) price loose stones.
2. **SKU stone and diamond rows** (`SKUStoneDetails`, `SKUDiamondDetails`, `tblSKUStoneMain`) say what a design should contain.
3. **A physical piece** is one `tblLabelledStock` row: `ItemCode`, `RFIDCode`, `TIDNumber`, gross and net weight, making, MRP, `BranchId`, `Status`, `SKUId`, `Images`. This is the sellable unit and the RFID tag.
4. **Loose metal** (not tagged) is `tblUnlabelledStock`, with a summary in `tblUnlabelledStockSummery`. Loose diamonds and stones use `tblDiamondStock` and `tblStoneStock`.

`tblDailyRate` is the day's gold, silver, and other metal rate. `tblCustomerTounch` and `tblVendorTounch` are the wastage (tounch) agreed with that party. `tblMakingMaster` is the making-charge slab.

Weights, rates, and rupee amounts are stored as **string** on most tables (`GrossWt`, `NetWt`, `TotalAmount`, `MRP`). `StatusType` on `BaseModel` is the soft-active flag (`true` means active). Many rows also have a separate `Status` string for the business state (in stock, sold, issued).

## Main business flows

### 1. Company setup

`ClientOnboardingController` (111 endpoints) is the tenant setup API, not only the signup form. It creates and edits company, branch, counter, department, employee, customer, tax, bank, role, user, subscription, and rate conversion.

Important calls: `AddClientOnboarding`, `ClientOnboardingLogin`, `AddCompanyDetails`, `AddBranchMaster`, `AddCounter`, `AddTaxMasterNew`, `GetClientFullDetailsByClientCode`.

SaaS operator calls live on `AdminController`: `Register`, `Login`, `GetAllClientDetails`, `BackupClientDatabase`, `UpdateRfidType`, `change-status`.

### 2. Catalog and rates

`ProductMasterController` (301 endpoints) is the largest API. It is the catalog, stock, RFID, gold scheme, ledger, and stock-taking controller.

Catalog: `AddCategoryMaster`, `AddProductMaster`, `AddDesign`, `AddSKU`, `AddPurityMaster`, `AddCollection`, `AddDailyRate`, `UpdateDailyRates`, `UploadSKUImageByClientCode`.

### 3. Purchase into stock

Finished jewellery from a vendor is an **RD purchase** (`tblRDPurchase`, `tblRDPurchaseItem`). Old gold or silver from a customer is a **URD purchase** (`tblURDPurchase`). Loose diamonds and stones are `tblDiamondPurchase` and `tblStonePurchase`.

A purchase is split into a lot (`tblPurchaseLot`). Tagged pieces from that lot become `tblLabelledStock`. Untagged metal becomes `tblUnlabelledStock`. Karigar receipt and issue are `tblKarigarInDetails` and `tblKarigarOutDetails`.

APIs are split:

- Invoice controller: `AddRdPurchase`, `AddRdPurchaseItem`, `AddPurchaseLot`, `AddURDPurchase`, `GetLabelledStockByLot`
- Product master: `AddLabeledStock`, `InsertLabelledStock`, `ImportLabelledStock`, `AddUnlabelledStock`, `AddDiamondStock`

### 4. Sale

The current invoice create is `POST api/Invoice/AddInvoiceNew`. Header is `tblInvoice` (97 columns). Lines are `tblInvoiceDetails` (157 columns). Payments are `tblPaymentMode` (this table is a payment line, not a small lookup) and `tblInvoicePaymentHistory`.

Related invoice calls: `UpdateInvoice`, `GetInvoiceById`, `LastInvoiceNoNew`, `MakePayment`, `ReceivePayment`, `AddInvoiceItem`, `GetInvoiceHistory`, `UpdateBarcodeItemStatus` (marks the tag sold).

Credit note: `AddCreditNote`, `GetCreditNoteById`. Debit note: `AddDebitNote`. Delivery challan: `AddDeliveryChallan`. GST e-invoice is stored in `tblEinvoice` and proxied through `api/whitebooks/{path}` (Whitebooks).

Loyalty on the bill: `ProcessLoyaltyPointsGeneration`, `ProcessLoyaltyPointsRedemption`.

### 5. Custom order and quotation

Two generations exist. Use the custom set for new work.

| Generation | Tables | API |
| --- | --- | --- |
| Older | `tblOrder`, `tblOrderItem`, `tblQuotation`, `tblQuotationItem` | `api/Invoice/AddOrder`, `AddQuotation` |
| Current | `tblCustomOrder`, `tblCustomOrderDetails`, `tblCustomQuotation`, `tblQuotationDetails` | `api/Order/AddCustomOrder`, `AddQuotation` |

Order given to a vendor or karigar: `api/Order/AddOrderIssue`. Finished work coming back: `AddOrderReceive`. Wholesale or job-work quantity orders: `api/Transaction/AddBulkOrder`. Store appointments: `api/Order/AddAppointmentBooking`.

### 6. Customer and vendor metal account

Jewellers keep a metal balance, not only a rupee balance.

| Action | Meaning | API |
| --- | --- | --- |
| Customer or vendor transaction | Cash or metal received or paid | `api/Transaction/AddCustomerTransaction`, `AddVendorTransaction` |
| Issue | Metal, diamond, or stone given out | `AddCustomerIssue`, `AddVendorDiamondIssue`, `AddVendorStoneIssue` |
| Rate cut | Lock a metal balance into rupees at today's rate | `AddCustRateCut`, `AddVendorRateCut` |
| Return | Goods coming back | `AddCustReturnItems`, `AddVendorReturnItems` |
| Sample in or out | Goods sent for approval | `AddVendorSampleIssue`, and `api/RFIDDashboard/SampleInOut` |
| Conversion | Vendor converts one form of metal into another | `api/VendorConversion/AddVendorConversionIssue`, `AddVendorConversionReceive` |

Tounch (wastage percent) is `api/Invoice/AddCustomerTounch` and `AddVendorTounch`.

### 7. Repair, hallmark, refinery

Repair bill: `api/Invoice/AddRepaire`. Sending the job to a karigar and taking it back: `api/Transaction/AddRepairIssue`, `AddRepairReturn`. The later custom repair shape is `tblCustomRepaire` and `tblRepairDetails`.

Hallmark: `AddHallmarkIssue`, `AddHallmarkReturn`, `UpdateHallmarkRejectById`. The hallmark unique id on a tag is `HUIDCode` on labelled stock.

Refinery (melt scrap): `api/Refinery` — 21 endpoints for batches and the products inside a batch (`tblRefineryBatches`, `tblRefineryBatchProducts`).

### 8. RFID and stock taking

A gun is `tblRFIDDevices`, assigned by `tblRFIDDeviceAssignment`. Each scan is `tblRFIDGunTransactions`. The live stream is the `/hubs/rfid` hub.

Stock taking writes `tblStockVerification` and compares tags with labelled stock. Main calls on `ProductMasterController`: `AddStockVerification`, `AddStockVerificationBySession`, `GetStockTakingMatchedList`, `GetStockTakingUnmatchedList`, `GetLabeledStockById`, `GetBarcodeByTid`, `GetTidByBarcode`.

Box-level RFID is `BoxRfidController`. Finding a tag in the showroom is `LabelStockSearchController`.

### 9. Gold scheme, loyalty, offers

Gold saving scheme: `api/ProductMaster/AddGoldScheme`, `AddEnrollment`, `AddSchemeInstallment`, `ApplyMaturityBenefit`, `GetGoldSchemeDashboard`. Tables: `tblGoldScheme`, `tblGoldSchemeEnrollment`, `tblGoldSchemeInstallment`.

Loyalty and offers: `api/Master/AddLoyalty`, `AddOffer`. Coupons: `api/VendorConversion/AddCoupon` and `api/Invoice/AssignCoupon`.

### 10. Users and permissions

Two layers:

- **Login:** `AspNetUsers` (`ApplicationUser` plus `ClientCode`, `EmployeeNumber`, `IsAdmin`, `IsActive`). Face login is `tblFaceLogin` and `api/FaceLogin`.
- **Screen rights:** `RMRoles`, `RMPage`, `RMPagePermissions`, `RMPagePermissionsFields`, `RMUserPermissions`. Managed by `RoleManagementController` and `UserManagementController` (`AssignModuleAndFieldsToUser`, `AddRoleWiseUserPermission`).

`tblUser` (85 columns) is the ERP user profile. `tblRole` is the older role list. Plans exist twice: `SubscriptionPlans` / `tblSubscriptions`, and `tblPlan` / `tblPlansUM`.

### 11. Print, WhatsApp, Square

Print layouts are JSON on `tblPrintTemplate` and the per-document tables (purchase, quotation, order, credit note, debit note, repair). Label layouts are `tblLabelTemplate`, `tblPrnLabelTemplate`, and `tblRFIDLabelTemplate`.

WhatsApp invoices go through `api/WATI/SendInvoice` and `SendTemplatePDF`. Square catalog and payment links are `SquareCatalogController` and `SquarePaymentController`. Gateway keys are `api/PaymentGatewayConfig`.

## Table modules

Full columns are in [TABLES.md](TABLES.md). Counts:

| Module | Tables |
| --- | ---: |
| Product, SKU, and rate masters | 35 |
| Users, roles, and permissions | 26 |
| Orders and quotations | 22 |
| Metal transactions, issue, rate cut, and conversion | 21 |
| Stock and RFID inventory | 20 |
| Purchase, lots, and karigar | 18 |
| Sales, invoices, notes, and challan | 18 |
| Employees and attendance | 15 |
| Company, branches, and tenancy | 13 |
| Print, label, and export templates | 13 |
| Loyalty, offers, and coupons | 12 |
| Customers | 8 |
| Payments and messaging integrations | 8 |
| Repair | 6 |
| Gold scheme | 5 |
| Hallmark and refinery | 4 |
| RFID devices and scanning | 4 |
| Vendors | 2 |
| Reports | 2 |

Plus 7 ASP.NET Identity tables (`AspNetUsers` and the related role, claim, login, and token tables).

`tblPurchaseOrderDiamond` is declared on the context, but the entity class does not exist. Diamond lines for a purchase order are the `PurchaseOrderDiamondViewModel`.

Header and line pairs to keep together: invoice, RD purchase, URD, quotation, order, custom order, credit note, debit note, delivery challan, repair, vendor issue, customer issue, stock transfer, refinery batch, gold scheme enrollment.

## API modules

Full routes are in [APIS.md](APIS.md). Almost every business call is **POST** under `api/{Controller}/{Action}` with a JSON body that includes `ClientCode`.

| Controller | Calls | What it actually does |
| --- | ---: | --- |
| `ProductMasterController` | 301 | Catalog, SKU, rates, labelled and unlabelled stock, RFID, stock transfer, stock taking, gold scheme, ledger |
| `InvoiceController` | 184 | Invoice, payment, RD and URD purchase, lot, quotation, older order, repair bill, credit and debit note, challan, tounch, loyalty |
| `ClientOnboardingController` | 111 | Tenant, company, branch, counter, employee, customer, tax, user, subscription |
| `TransactionController` | 97 | Customer and vendor metal account, rate cut, issue, return, hallmark, repair issue, bulk order, lot movement |
| `UserManagementController` | 57 | Users, module and field permissions, plans, activity log |
| `OrderController` | 47 | Custom order, purchase order, quotation, order issue and receive, appointment |
| `ReportsController` | 39 | Stock, SKU, sale, customer ledger, vendor outstanding, customer dashboard |
| `PrintTemplateAutomationController` | 31 | Generate and fill print templates |
| `RoleManagementController` | 24 | RM roles and page permissions |
| `VendorConversionController` | 21 | Metal conversion, plus coupon and making-charge master |
| `RefineryController` | 21 | Refinery batches |
| `CalenderMasterController` | 18 | Holiday and attendance calendar deductions |
| `LabelStockSearchController` | 18 | Find a tag in stock |
| `AdminController` | 17 | Operator login, client list, database backup |
| `ProductScanController` | 14 | Scan a product tag |
| `RFIDDeviceController` | 14 | Register and assign RFID guns |
| `SampleInOutController` | 13 | Sample in and out. Base route is `api/RFIDDashboard/SampleInOut` |
| `SquarePaymentController` | 12 | Square payment links |
| `BoxRfidController` | 12 | RFID at box level |
| `MasterController` | 9 | Loyalty and offers |
| `WATIController` | 9 | WhatsApp send and template settings |
| `LabelTemplatesController` | 9 | Barcode label layouts |
| `LocalDatabaseMigrationController` | 8 | Per-client database migration |
| `PrintTemplatesController` | 7 | Invoice print layouts |
| `LeaveRequestController` | 7 | Leave requests |
| `RFIDLabelTemplateController` | 6 | RFID label layouts |
| `SquareCatalogController` | 6 | Import Square items and sync stock and orders |
| `PaymentGatewayConfigController` | 6 | Gateway credentials |
| `WhitebooksController` | 5 | GST proxy at `api/whitebooks/{path}` |
| `ShiftTimeMasterController` | 5 | Shift master |
| `DeviceController` | 5 | Device registration |
| `MissPunchRequestController` | 5 | Missed punch requests |
| `PrnLabelController` | 4 | PRN (raw printer) labels |
| `DemoRequestController` | 4 | Website demo requests |
| `FaceLoginController` | 3 | Face login enrollment and match |
| `ChatController` | 3 | Staff chat |
| `ContactFormController` | 2 | Website contact form |
| `MarkAttendanceController` | 2 | Punch in and out |

A few actions use `[HttpPost]` plus a separate `[Route("Name")]`. Their URL is still `api/{Controller}/{MethodName}` (`AddSchemeInstallment`, `UpdateSchemeInstallment`, `CancelGoldScheme`, `UpdateCustomOrderItemDeliveryStatus`, `UpdateCancelledOrder`, `GetAllOrdersCount`, `GetOrderMetricDetails`).

## What the new project should take from this

For a storefront, the ERP objects that matter are:

| Store concept | ERP source |
| --- | --- |
| Category | `tblCategory` |
| Product / design | `tblProducts`, `tblDesign`, `tblSKU`, `tblSKUImages` |
| Sellable piece | `tblLabelledStock` (`ItemCode`, `RFIDCode`, `Status`, `MRP`, `OfferPrice`, `Images`, `BranchId`) |
| Metal price | `tblDailyRate` |
| Customer | `tblCustomer`, `tblCustomerAddress` |
| Cart checkout | `tblInvoice` + `tblInvoiceDetails` + `tblPaymentMode` |
| Custom order | `tblCustomOrder` + `tblCustomOrderDetails` |
| Gold scheme | `tblGoldScheme` + enrollment + installment |

Do not copy the string money and weight columns forward. Parse them into decimals on the way in.

Do not merge the old and new order, quotation, and repair tables. The current ones are `tblCustomOrder`, `tblCustomQuotation`, and `tblCustomRepaire`. The `tblOrder` / `tblQuotation` / `tblRepaire` set is the older bill flow still served by `InvoiceController`.

`ProductMasterController` and `InvoiceController` are grab-bags. A new API should split catalog, stock, purchase, invoice, and scheme into their own modules instead of copying those two controllers.
