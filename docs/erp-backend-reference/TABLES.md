# Sparkle ERP database tables

Read [README.md](README.md) first for how these tables fit together. Every HTTP route is in [APIS.md](APIS.md).

Source: `GoldStringWebAppContext` in SparkleErpBackendNew (.NET 8, EF Core 8, SQL Server).
The SQL table name is the DbSet property name. There is no fluent `ToTable` rename in `OnModelCreating`.

Tenancy: each jewellery client has its own database. `OrganisationName` on client onboarding becomes the SQL catalog (`InitialCatalog`). Inside that database, `ClientCode` is still stored on almost every business row.

Weights, rates, and money amounts are stored mainly as `string`, not `decimal`. A new project should use decimal (or integer paise and milligrams) and keep the old string values only as a migration source.

Rows that inherit `BaseModel` also have `Id` (int identity), `CreatedOn`, `LastUpdated`, and `StatusType` (soft-active flag, default true).

DbSet count: **252**. Machine-readable copy: `tables.json`.

## Identity tables

Created by ASP.NET Identity because the context extends `IdentityDbContext<ApplicationUser>`. They are not declared as DbSets.

| Table | Entity | Purpose |
| --- | --- | --- |
| AspNetUsers | ApplicationUser (IdentityUser) | Login accounts via ASP.NET Identity |
| AspNetRoles | IdentityRole | Identity roles |
| AspNetUserRoles | IdentityUserRole | User-role map |
| AspNetUserClaims | IdentityUserClaim | User claims |
| AspNetUserLogins | IdentityUserLogin | External logins |
| AspNetUserTokens | IdentityUserToken | User tokens |
| AspNetRoleClaims | IdentityRoleClaim | Role claims |

`ApplicationUser` adds `ClientCode`, `EmployeeNumber`, `IsAdmin`, and `IsActive` on top of IdentityUser (`Id`, `UserName`, `Email`, `PasswordHash`, `PhoneNumber`, and the standard Identity columns).

## Index

### Company, branches, and tenancy (13)

One jewellery business (tenant) is a ClientOnboarding row. OrganisationName is also the SQL database name. Branches, counters, company GST profile, subscription, and app version live here.

- `AdvertisementPoints` (7 columns) — entity `AdvertisementPoints`
- `ClientOnboarding` (41 columns) — entity `ClientOnboarding`
- `ContactForms` (10 columns) — entity `ContactForm`
- `DemoRequests` (10 columns) — entity `DemoRequest`
- `SubscriptionPlans` (11 columns) — entity `SubscriptionPlans`
- `tblAppVersionConfig` (15 columns) — entity `tblAppVersionConfig`
- `tblBranchMaster` (28 columns) — entity `tblBranchMaster`
- `tblClientLocation` (10 columns) — entity `tblClientLocation`
- `tblCompanyDetails` (32 columns) — entity `tblCompanyInfo`
- `tblLocalDatabaseMigration` (16 columns) — entity `tblLocalDatabaseMigration`
- `tblPlan` (17 columns) — entity `tblPlan`
- `tblPlansUM` (10 columns) — entity `tblPlansUM`
- `tblSubscriptions` (16 columns) — entity `tblSubscriptions`

### Customers (8)

Retail customer master, extra addresses, price slabs, credit period, interest, and metal tounch (wastage) agreed with that customer.

- `tblCreditPeriod` (9 columns) — entity `tblCreditPeriod`
- `tblCustomer` (49 columns) — entity `tblCustomer`
- `tblCustomerAddress` (14 columns) — entity `tblCustomerAddress`
- `tblCustomerSlab` (10 columns) — entity `tblCustomerSlab`
- `tblCustomerSlabCollection` (9 columns) — entity `tblCustomerSlabCollection`
- `tblCustomerTounch` (23 columns) — entity `tblCustomerTounch`
- `tblCustVendStoneTounch` (20 columns) — entity `tblCustVendStoneTounch`
- `tblRateOfInterest` (9 columns) — entity `tblRateOfInterest`

### Employees and attendance (15)

Staff master, shifts, attendance, leave, miss-punch, holidays, calendar deductions, announcements, and in-app chat.

- `tblAnnouncement` (10 columns) — entity `tblAnnouncement`
- `tblCalenderDeduction` (10 columns) — entity `tblCalenderDeduction`
- `tblCalenderDeductionManager` (8 columns) — entity `tblCalenderDeductionManager`
- `tblChatGroup` (7 columns) — entity `tblChatGroup`
- `tblChatGroupMember` (7 columns) — entity `tblChatGroupMember`
- `tblChatMessage` (12 columns) — entity `tblChatMessage`
- `tblCounter` (15 columns) — entity `tblCounter`
- `tblDepartment` (9 columns) — entity `tblDepartment`
- `tblEmployee` (45 columns) — entity `tblEmployee`
- `tblEmployeeIncentiveTransaction` (34 columns) — entity `tblEmployeeIncentiveTransaction`
- `tblHoliday` (8 columns) — entity `tblHoliday`
- `tblLeaveRequest` (16 columns) — entity `tblLeaveRequest`
- `tblMarkAttendance` (14 columns) — entity `tblMarkAttendance`
- `tblMissPunchRequest` (13 columns) — entity `tblMissPunchRequest`
- `tblShiftTimeMaster` (8 columns) — entity `tblShiftTimeMaster`

### Gold scheme (5)

Monthly gold saving scheme: scheme master, customer enrollment, installments, maturity, and staff joining incentive.

- `tblGoldScheme` (30 columns) — entity `GoldScheme`
- `tblGoldSchemeEnrollment` (55 columns) — entity `tblGoldSchemeEnrollment`
- `tblGoldSchemeIncentiveConfiguration` (11 columns) — entity `GoldSchemeIncentiveConfiguration`
- `tblGoldSchemeInstallment` (22 columns) — entity `GoldSchemeInstallment`
- `tblGoldSchemeJoiningIncentiveRange` (9 columns) — entity `GoldSchemeJoiningIncentiveRange`

### Hallmark and refinery (4)

Items sent to a hallmark centre and received back, including rejects. Refinery batches are scrap or impure metal sent for melting.

- `tblHallMark` (44 columns) — entity `tblHallMark`
- `tblHallMarkReturn` (46 columns) — entity `tblHallMarkReturn`
- `tblRefineryBatches` (27 columns) — entity `tblRefineryBatches`
- `tblRefineryBatchProducts` (18 columns) — entity `tblRefineryBatchProducts`

### Loyalty, offers, and coupons (12)

Loyalty points earned and redeemed, promotional offers, gift stock, and coupons assigned to a customer.

- `tblAssignCoupon` (12 columns) — entity `tblAssignCoupon`
- `tblAssignCouponDetails` (8 columns) — entity `tblAssignCouponDetails`
- `tblCouponMaster` (21 columns) — entity `tblCouponMaster`
- `tblLoyalityPointsStock` (13 columns) — entity `tblLoyalityPointsStock`
- `tblLoyalityPointsUsed` (12 columns) — entity `tblLoyalityPointsUsed`
- `tblLoyaltyBranch` (8 columns) — entity `tblLoyaltyBranch`
- `tblLoyaltyCategory` (11 columns) — entity `tblLoyaltyCategory`
- `tblLoyaltyMaster` (21 columns) — entity `tblLoyaltyMaster`
- `tblOfferBranch` (8 columns) — entity `tblOfferBranch`
- `tblOfferGiftStock` (10 columns) — entity `tblOfferGiftStock`
- `tblOfferMaster` (13 columns) — entity `tblOfferMaster`
- `tblOfferUsage` (15 columns) — entity `tblOfferUsage`

### Metal transactions, issue, rate cut, and conversion (21)

Customer and vendor metal accounts: cash or metal receipt, gold or diamond or stone issued out, rate cut (lock a metal balance into rupees), returns, sample in or out, lot movement, and vendor conversion.

- `tblConversionReceive` (27 columns) — entity `tblConversionReceive`
- `tblConversionReceiveItem` (21 columns) — entity `tblConversionReceiveItem`
- `tblCustomerIssue` (22 columns) — entity `tblCustomerIssue`
- `tblCustomerIssueDetails` (36 columns) — entity `tblCustomerIssueDetails`
- `tblCustomerTransaction` (22 columns) — entity `tblCustomerTransaction`
- `tblCustRateCut` (13 columns) — entity `tblCustRateCut`
- `tblCustReturn` (23 columns) — entity `tblCustReturn`
- `tblCustReturnItem` (39 columns) — entity `tblCustReturnItem`
- `tblLotTransaction` (44 columns) — entity `tblLotTransaction`
- `tblRateConversion` (8 columns) — entity `tblRateConversion`
- `tblSampleTransaction` (20 columns) — entity `tblSampleTransaction`
- `tblSampleTransactionItem` (19 columns) — entity `tblSampleTransactionItem`
- `tblVendorConversionIssueDetails` (20 columns) — entity `tblVendorConversionIssueDetails`
- `tblVendorConversionIssues` (17 columns) — entity `tblVendorConversionIssue`
- `tblVendorDiamondIssue` (51 columns) — entity `tblVendorDiamondIssue`
- `tblVendorIssue` (21 columns) — entity `tblVendorIssue`
- `tblVendorIssueDetails` (33 columns) — entity `tblVendorIssueDetails`
- `tblVendorRateCut` (16 columns) — entity `tblVendorRateCut`
- `tblVendorReturnItem` (36 columns) — entity `tblVendorReturnItem`
- `tblVendorStoneIssue` (40 columns) — entity `tblVendorStoneIssue`
- `tblVendorTransaction` (20 columns) — entity `tblVendorTransaction`

### Orders and quotations (22)

Two generations exist. Older: tblOrder and tblQuotation. Current custom flow: tblCustomOrder, tblCustomOrderDetails, tblCustomQuotation, order issue to vendor, and order receive.

- `CustomerOrderDetails` (29 columns) — entity `CustomerOrderDetails`
- `CustomerOrderItemsDetails` (44 columns) — entity `CustomerOrderItemsDetails`
- `tblAppointmentBooking` (22 columns) — entity `tblAppointmentBooking`
- `tblBulkOrder` (36 columns) — entity `tblBulkOrder`
- `tblCustomOrder` (38 columns) — entity `tblCustomOrder`
- `tblCustomOrderDetails` (128 columns) — entity `tblCustomOrderDetails`
- `tblCustomQuotation` (70 columns) — entity `tblCustomQuotation`
- `tblOrder` (46 columns) — entity `tblOrder`
- `tblOrderCustom` (34 columns) — entity `tblOrderCustom`
- `tblOrderCustoms` (88 columns) — entity `tblOrderCustoms`
- `tblOrderDiamondDetails` (43 columns) — entity `tblOrderDiamondDetails`
- `tblOrderIssue` (24 columns) — entity `tblOrderIssue`
- `tblOrderIssueItem` (48 columns) — entity `tblOrderIssueItem`
- `tblOrderItem` (49 columns) — entity `tblOrderItem`
- `tblOrderReceive` (26 columns) — entity `tblOrderReceive`
- `tblOrderReceiveItem` (45 columns) — entity `tblOrderReceiveItem`
- `tblOrderStoneDetails` (44 columns) — entity `tblOrderStoneDetails`
- `tblQuotation` (50 columns) — entity `tblQuotation`
- `tblQuotationDetails` (101 columns) — entity `tblQuotationDetails`
- `tblQuotationDiamondDetails` (34 columns) — entity `tblQuotationDiamondDetails`
- `tblQuotationItem` (54 columns) — entity `tblQuotationItem`
- `tblQuotationStoneDetails` (32 columns) — entity `tblQuotationStoneDetails`

### Payments and messaging integrations (8)

Square payments, generic payment-gateway config, WhatsApp via WATI, and the WhatsApp service settings.

- `tblPaymentGatewayConfig` (16 columns) — entity `tblPaymentGatewayConfig`
- `tblSquareConfig` (12 columns) — entity `tblSquareConfig`
- `tblSquareImportedSale` (10 columns) — entity `tblSquareImportedSale`
- `tblSquarePaymentLink` (22 columns) — entity `tblSquarePaymentLink`
- `tblSquarePaymentLog` (16 columns) — entity `tblSquarePaymentLog`
- `tblWATIClientTemplates` (10 columns) — entity `tblWATIClientTemplates`
- `tblWATISetting` (9 columns) — entity `tblWATISetting`
- `tblWhatsAppService` (29 columns) — entity `tblWhatsAppService`

### Print, label, and export templates (13)

JSON print layouts for invoice, purchase, quotation, order, credit note, debit note, and repair, plus barcode or PRN label templates and Excel export column sets.

- `tblCreditNotePrintTemplate` (15 columns) — entity `tblCreditNotePrintTemplate`
- `tblCustomOrderPrintTemplate` (15 columns) — entity `tblCustomOrderPrintTemplate`
- `tblDebitNotePrintTemplate` (15 columns) — entity `tblDebitNotePrintTemplate`
- `tblDynamicColumnSelection` (8 columns) — entity `tblDynamicColumnSelection`
- `tblExcelExportTemplate` (9 columns) — entity `tblExcelExportTemplate`
- `tblLabelTemplate` (13 columns) — entity `tblLabelTemplate`
- `tblPrintTemplate` (12 columns) — entity `tblPrintTemplate`
- `tblPrnLabelFieldMap` (8 columns) — entity `tblPrnLabelFieldMap`
- `tblPrnLabelTemplate` (9 columns) — entity `tblPrnLabelTemplate`
- `tblPurchasePrintTemplate` (15 columns) — entity `tblPurchasePrintTemplate`
- `tblQuotationPrintTemplate` (15 columns) — entity `tblQuotationPrintTemplate`
- `tblRepairPrintTemplate` (15 columns) — entity `tblRepairPrintTemplate`
- `tblTemplates` (7 columns) — entity `tblTemplates`

### Product, SKU, and rate masters (35)

Catalog: category, collection, design, product, purity, SKU, packet, box, occasion, daily metal rate, tax, making charges, and diamond or stone attribute masters. SKU diamond and stone rows describe what a design should contain.

- `SKUDiamondDetails` (25 columns) — entity `SKUDiamondDetails`
- `SKUStoneDetails` (19 columns) — entity `SKUStoneDetails`
- `tblBankMaster` (13 columns) — entity `tblBankMaster`
- `tblBox` (20 columns) — entity `tblBox`
- `tblBoxContent` (17 columns) — entity `tblBoxContent`
- `tblCategory` (32 columns) — entity `tblCategory`
- `tblCollection` (12 columns) — entity `tblCollection`
- `tblCountry` (6 columns) — entity `tblCountry`
- `tblDailyRate` (13 columns) — entity `tblDailyRate`
- `tblDesign` (15 columns) — entity `tblDesign`
- `tblDiamondAttributes` (15 columns) — entity `tblDiamondAttributes`
- `tblDiamondDetails` (34 columns) — entity `tblDiamondDetails`
- `tblDiamondMaster` (26 columns) — entity `tblDiamondMaster`
- `tblDiamondRateTemplate` (37 columns) — entity `tblDiamondRateTemplate`
- `tblDiamondSizeWeightRate` (36 columns) — entity `tblDiamondSizeWeightRate`
- `tblDiamondSizeWeightRateTemplate` (5 columns) — entity `tblDiamondSizeWeightRateTemplate`
- `tblLabelGroup` (7 columns) — entity `tblLabelGroup`
- `tblLedgerTypes` (16 columns) — entity `tblLedgerTypes`
- `tblLedgerTypesDetails` (21 columns) — entity `tblLedgerTypesDetails`
- `tblMakingMaster` (18 columns) — entity `tblMakingMaster`
- `tblOccassion` (14 columns) — entity `tblOccassion`
- `tblPacketMaster` (17 columns) — entity `tblPacketMaster`
- `tblProducts` (48 columns) — entity `tblProducts`
- `tblPurity` (13 columns) — entity `tblPurity`
- `tblSKU` (75 columns) — entity `tblSKU`
- `tblSKUImages` (6 columns) — entity `tblSKUImages`
- `tblSKUStoneItem` (20 columns) — entity `tblSKUStoneItem`
- `tblSKUStoneMain` (16 columns) — entity `tblSKUStoneMain`
- `tblSKUVendor` (11 columns) — entity `tblSKUVendor`
- `tblState` (7 columns) — entity `tblState`
- `tblStoneAttributes` (14 columns) — entity `tblStoneAttributes`
- `tblStoneDetails` (24 columns) — entity `tblStoneDetails`
- `tblStoneMaster` (29 columns) — entity `tblStoneMaster`
- `tblTaxMaster` (13 columns) — entity `tblTaxMaster`
- `tblTaxMasterNew` (23 columns) — entity `tblTaxMasterNew`

### Purchase, lots, and karigar (18)

RD purchase is finished jewellery bought from a vendor. URD purchase is old gold or silver bought from a customer. Lots, lot diamond and stone lines, purchase orders, and karigar in or out are in this module.

- `PurchaseDiamondDetails` (31 columns) — entity `PurchaseDiamondDetails`
- `PurchaseLotDiamondDetails` (24 columns) — entity `PurchaseLotDiamondDetails`
- `PurchaseLotStoneDetails` (16 columns) — entity `PurchaseLotStoneDetails`
- `PurchaseStoneDetails` (28 columns) — entity `PurchaseStoneDetails`
- `tblAssignLot` (37 columns) — entity `tblAssignLot`
- `tblDiamondPurchase` (127 columns) — entity `tblDiamondPurchase`
- `tblKarigarInDetails` (44 columns) — entity `tblKarigarInDetails`
- `tblKarigarOutDetails` (31 columns) — entity `tblKarigarOutDetails`
- `tblPurchaseLot` (38 columns) — entity `tblPurchaseLot`
- `tblPurchaseOrder` (62 columns) — entity `tblPurchaseOrder`
- `tblPurchaseOrderDetails` (112 columns) — entity `tblPurchaseOrderDetails`
- `tblPurchaseOrderDiamond` (0 columns) — entity `tblPurchaseOrderDiamond`
- `tblPurchaseOrderStone` (31 columns) — entity `tblPurchaseOrderStone`
- `tblRDPurchase` (83 columns) — entity `tblRDPurchase`
- `tblRDPurchaseItem` (133 columns) — entity `tblRDPurchaseItem`
- `tblStonePurchase` (94 columns) — entity `tblStonePurchase`
- `tblURDPurchase` (55 columns) — entity `tblURDPurchase`
- `tblURDPurchaseDetails` (45 columns) — entity `tblURDPurchaseDetails`

### Repair (6)

Repair job header and items, plus issue to a karigar and return. tblRepaire is the older repair bill. tblCustomRepaire and tblRepairDetails are the later custom repair flow.

- `tblCustomRepaire` (38 columns) — entity `tblCustomRepaire`
- `tblRepairDetails` (112 columns) — entity `tblRepairDetails`
- `tblRepaire` (50 columns) — entity `tblRepaire`
- `tblRepaireItem` (54 columns) — entity `tblRepaireItem`
- `tblRepairIssue` (39 columns) — entity `tblRepairIssue`
- `tblRepairReturn` (39 columns) — entity `tblRepairReturn`

### Reports (2)

Saved custom stock report layouts. Most report APIs read the transactional tables and do not have their own tables.

- `tblCustomReportStructure` (9 columns) — entity `tblCustomReportStructure`
- `tblCustomStockReport` (8 columns) — entity `tblCustomStockReport`

### RFID devices and scanning (4)

Handheld RFID guns, which branch a gun is assigned to, scan transactions, and the RFID label layout.

- `tblRFIDDeviceAssignment` (11 columns) — entity `tblRFIDDeviceAssignment`
- `tblRFIDDevices` (15 columns) — entity `tblRFIDDevices`
- `tblRFIDGunTransactions` (25 columns) — entity `tblRFIDGunTransactions`
- `tblRFIDLabelTemplate` (12 columns) — entity `RFIDLabelTemplate`

### Sales, invoices, notes, and challan (18)

Tax invoice header and lines, payment rows, cutting-weight adjustment, invoice history, credit note, debit note, delivery challan, and e-invoice payload.

- `tblCreditNote` (28 columns) — entity `tblCreditNote`
- `tblCreditNoteDetails` (61 columns) — entity `tblCreditNoteDetails`
- `tblCreditNoteUsage` (12 columns) — entity `tblCreditNoteUsage`
- `tblDebitNote` (34 columns) — entity `tblDebitNote`
- `tblDebitNoteDetails` (45 columns) — entity `tblDebitNoteDetails`
- `tblDeliveryChallan` (78 columns) — entity `tblDeliveryChallan`
- `tblDeliveryChallanDetails` (98 columns) — entity `tblDeliveryChallanDetails`
- `tblDeliveryChallanReturn` (37 columns) — entity `tblDeliveryChallanReturn`
- `tblEinvoice` (10 columns) — entity `tblEinvoice`
- `tblInvoice` (97 columns) — entity `tblInvoice`
- `tblInvoiceCuttingDetails` (15 columns) — entity `tblInvoiceCuttingDetails`
- `tblInvoiceCuttingSummary` (11 columns) — entity `tblInvoiceCuttingSummary`
- `tblInvoiceDeliveryHistory` (17 columns) — entity `tblInvoiceDeliveryHistory`
- `tblInvoiceDetails` (157 columns) — entity `tblInvoiceDetails`
- `tblInvoiceHistory` (66 columns) — entity `tblInvoiceHistory`
- `tblInvoiceItemHistory` (69 columns) — entity `tblInvoiceItemHistory`
- `tblInvoicePaymentHistory` (70 columns) — entity `tblInvoicePaymentHistory`
- `tblPaymentMode` (88 columns) — entity `tblPaymentMode`

### Stock and RFID inventory (20)

Piece stock is tblLabelledStock (barcode or RFID tag, one row per item). Loose metal is tblUnlabelledStock. Loose diamonds and stones have their own stock tables. Stock transfer, stock history, and RFID stock-taking sit here.

- `tblDiamondStock` (43 columns) — entity `tblDiamondStock`
- `tblDiamondStockSummery` (18 columns) — entity `tblDiamondStockSummery`
- `tblLabelledStock` (173 columns) — entity `tblLabelledStock`
- `tblLabelStockSearchItem` (30 columns) — entity `tblLabelStockSearchItem`
- `tblLabelStockSearchSession` (16 columns) — entity `tblLabelStockSearchSession`
- `tblLotAuditReport` (23 columns) — entity `tblLotAuditReport`
- `tblMatchQuantity` (14 columns) — entity `tblMatchQuantity`
- `tblRFID` (7 columns) — entity `tblRFID`
- `tblRFIDdetails` (8 columns) — entity `tblRFIDdetails`
- `tblRFIDThirdParty` (8 columns) — entity `tblRFIDThirdParty`
- `tblStockHistory` (130 columns) — entity `tblStockHistory`
- `tblStockTransferDetail` (9 columns) — entity `tblStockTransferDetail`
- `tblStockTransferMaster` (17 columns) — entity `tblStockTransferMaster`
- `tblStockTransferTypes` (6 columns) — entity `tblStockTransferTypes`
- `tblStockVerification` (35 columns) — entity `tblStockVerification`
- `tblStoneStock` (34 columns) — entity `tblStoneStock`
- `tblStoneStockSummery` (14 columns) — entity `tblStoneStockSummery`
- `tblUnlabelledStock` (109 columns) — entity `tblUnlabelledStock`
- `tblUnlabelledStockSummery` (26 columns) — entity `tblUnlabelledStockSummery`
- `tblUnlabelledStockSummeryCopy` (26 columns) — entity `tblUnlabelledStockSummeryCopy`

### Users, roles, and permissions (26)

Login identity is AspNetUsers. Screen access is a second system: RMRoles, RMPage, RMPagePermissions, and field-level RMPagePermissionsFields. tblUser is the ERP user profile (often 80+ columns). tblRole is the older role list.

- `AccessRequestLog` (14 columns) — entity `AccessRequestLog`
- `ActivityLog` (16 columns) — entity `ActivityLog`
- `DefaultRMRoles` (8 columns) — entity `DefaultRMRoles`
- `RMPage` (14 columns) — entity `RMPage`
- `RMPageModules` (14 columns) — entity `RMPageModules`
- `RMPagePermissions` (22 columns) — entity `RMPagePermissions`
- `RMPagePermissionsFields` (17 columns) — entity `RMPagePermissionsFields`
- `RMRoles` (8 columns) — entity `RMRoles`
- `RMUserPermissions` (8 columns) — entity `RMUserPermissions`
- `tblCustomerModuleUserFieldAccess` (14 columns) — entity `tblCustomerModuleUserFieldAccess`
- `tblCustomModule` (12 columns) — entity `tblCustomModule`
- `tblFaceLogin` (26 columns) — entity `tblFaceLogin`
- `tblLogReport` (14 columns) — entity `tblLogReport`
- `tblModules` (19 columns) — entity `tblModules`
- `tblNotification` (22 columns) — entity `tblNotification`
- `tblNotificationRead` (9 columns) — entity `tblNotificationRead`
- `tblPageControls` (13 columns) — entity `tblPageControls`
- `tblProductActivity` (19 columns) — entity `tblProductActivity`
- `tblRequest` (18 columns) — entity `tblRequest`
- `tblRMUserMaster` (32 columns) — entity `tblRMUserMaster`
- `tblRole` (8 columns) — entity `tblRole`
- `tblRoleSequence` (10 columns) — entity `tblRoleSequence`
- `tblUser` (85 columns) — entity `tblUser`
- `tblUserLog` (14 columns) — entity `tblUserLog`
- `tblUserLoginHistory` (15 columns) — entity `tblUserLoginHistory`
- `tblUserPermissions` (18 columns) — entity `tblUserPermissions`

### Vendors (2)

Supplier and karigar master (tblVender) and the metal tounch agreed with that vendor. Issue, rate-cut, and return tables are in the transactions module.

- `tblVender` (39 columns) — entity `tblVender`
- `tblVendorTounch` (24 columns) — entity `tblVendorTounch`

---

## Company, branches, and tenancy

One jewellery business (tenant) is a ClientOnboarding row. OrganisationName is also the SQL database name. Branches, counters, company GST profile, subscription, and app version live here.

### `AdvertisementPoints`

Entity `AdvertisementPoints`. Inherits `BaseModel`. Source: `DataTransferObject\Models\AdvertisementPoints.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| AdvertisementPointValue | `string` |
| AdvertisementPointAmount | `string` |
| Discount | `string` |

### `ClientOnboarding`

Entity `ClientOnboarding`. Inherits `BaseModel`. Source: `DataTransferObject\Models\ClientOnboarding.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| RDPurchaseFormat | `string` |
| FirstName | `string` |
| LastName | `string` |
| Mobile | `string` |
| ClientEmail | `string` |
| UserName | `string` |
| Password | `string` |
| WebsiteAddress | `string` |
| StreetAddress | `string` |
| Town | `string` |
| City | `string` |
| State | `string` |
| Country | `string` |
| PostalCode | `string` |
| PanNo | `string` |
| GSTNo | `string` |
| AadharNo | `string` |
| Plan | `string` |
| EcommerceUrl | `string` |
| EmailForOTP | `string` |
| BaseCurrency | `string` |
| ProfilePic | `string` |
| ClientType | `string` |
| OrganisationName | `string` |
| OrganisationDetails | `string` |
| AdvertisementPointBalance | `string` |
| BalanceAmt | `string` |
| FineSilver | `string` |
| FineGold | `string` |
| AdvanceAmt | `string` |
| PlanStartDate | `string` |
| PlanExpiryDate | `string` |
| PaymentStatus | `string` |
| LabelFormat | `string` |
| InvoiceFormat | `string` |
| RfidType | `string` |

### `ContactForms`

Entity `ContactForm`. Source: `DataTransferObject\DTOs\RequestDTOs\ContactForm.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| Industry | `string` |
| Message | `string` |
| Email | `string` |
| PhoneNumber | `string` |
| CountryCode | `string?` |
| TermsAccepted | `bool` |
| CreatedAt | `DateTime` |
| IsProcessed | `bool` |
| ProcessedAt | `DateTime?` |

### `DemoRequests`

Entity `DataTransferObject.DTOs.RequestDTOs.DemoRequest`. Source: `DataTransferObject\DTOs\RequestDTOs\DemoRequest.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| FullName | `string` |
| Email | `string` |
| PhoneNumber | `string` |
| BusinessType | `string` |
| CompanyName | `string?` |
| AdditionalRequirements | `string?` |
| CreatedAt | `DateTime` |
| IsProcessed | `bool` |
| ProcessedAt | `DateTime?` |

### `SubscriptionPlans`

Entity `SubscriptionPlans`. Inherits `BaseModel`. Source: `DataTransferObject\Models\SubscriptionPlans.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PlanName | `string` |
| PlanDetails | `string` |
| PlanPrice | `string` |
| PlanIndex | `string` |
| PlanTimePeriod | `string` |
| AmcCharges | `string` |
| Status | `string` |

### `tblAppVersionConfig`

Entity `tblAppVersionConfig`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblAppVersionConfig.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| AndroidCurrentVersion | `string` |
| AndroidMinimumSupportedVersion | `string` |
| AndroidLatestVersion | `string` |
| AndroidForceUpdate | `bool` |
| AndroidStoreUrl | `string` |
| IosCurrentVersion | `string` |
| IosMinimumSupportedVersion | `string` |
| IosLatestVersion | `string` |
| IosForceUpdate | `bool` |
| IosStoreUrl | `string` |

### `tblBranchMaster`

Entity `tblBranchMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblBranchMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BranchCode | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| BranchName | `string` |
| BranchType | `string` |
| BranchHead | `string` |
| BranchAddress | `string` |
| PhoneNumber | `string` |
| MobileNumber | `string` |
| FaxNumber | `string` |
| Country | `string` |
| Town | `string` |
| State | `string` |
| City | `string` |
| Street | `string` |
| Area | `string` |
| PostalCode | `string` |
| GSTIN | `string` |
| BranchEmailId | `string` |
| BranchStatus | `string` |
| FinancialYear | `string` |
| BranchLoginStatus | `string` |
| CounterNumber | `string` |
| CounterName | `string` |

Relations: Counters : List<BranchCounterInfo>

### `tblClientLocation`

Entity `tblClientLocation`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblClientLocation.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserId | `int?` |
| BranchId | `int?` |
| Latitude | `string` |
| Longitude | `string` |
| Address | `string` |

### `tblCompanyDetails`

Entity `tblCompanyInfo`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCompanyInfo.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CompCode | `string` |
| CompName | `string` |
| CompShortName | `string` |
| CompOwnerName | `string` |
| CompRegisteredAddress | `string` |
| CompFactoryAddress | `string` |
| CompMobileNo | `string` |
| CompPhoneNo | `string` |
| CompRegistrationNo | `string` |
| CompYearOfEstablishment | `string` |
| CompEmail | `string` |
| CompGSTINNo | `string` |
| CompPanNo | `string` |
| CompAddharNo | `string` |
| CompLogo | `string` |
| CompWebsite | `string` |
| CompVATNo | `string` |
| CompCGSTNo | `string` |
| CompStatus | `string` |
| Town | `string` |
| Country | `string` |
| State | `string` |
| City | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TransactionSeries | `string` |
| CompLoginStatus | `string` |

### `tblLocalDatabaseMigration`

Entity `tblLocalDatabaseMigration`. Inherits `BaseModel`. Source: `DataTransferObject\Models\LocalDatabaseMigration.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| ServerName | `string` |
| DatabaseName | `string` |
| LocalTableName | `string` |
| MappingConfiguration | `string` |
| Status | `string` |
| TotalRecords | `int` |
| ProcessedRecords | `int` |
| FailedRecords | `int` |
| LastSyncDate | `DateTime?` |
| ErrorLog | `string` |
| ConnectionString | `string` |

### `tblPlan`

Entity `tblPlan`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPlan.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| PlanName | `string` |
| Description | `string` |
| Price | `string` |
| UsersAllowed | `int` |
| IsBillingEnabled | `bool` |
| IsBarcodingEnabled | `bool` |
| IsAccountingEnabled | `bool` |
| IsStockTransferEnabled | `bool` |
| IsRFIDStockVerificationEnabled | `bool` |
| IsGoldSchemeEnabled | `bool` |
| IsRFIDEnabled | `bool` |
| IsRFIDAPIDashboardEnabled | `bool` |

### `tblPlansUM`

Entity `tblPlansUM`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPlansUM.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PlanName | `string?` |
| Price | `string?` |
| UserAllowed | `int?` |
| ProvidedModules | `string?` |
| ClientCode | `string?` |
| UserId | `int?` |

### `tblSubscriptions`

Entity `tblSubscriptions`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSubscriptions.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SubscriptionName | `string` |
| SubscriptionDetails | `string` |
| SubscriptionAmount | `string` |
| StartDate | `string` |
| EndDate | `string` |
| Discount | `string` |
| PaymentMode | `string` |
| PaymentDetails | `string` |
| BankName | `string` |
| PaymentStatus | `string` |
| ClientCode | `string` |
| AmcCharges | `string` |

---

## Customers

Retail customer master, extra addresses, price slabs, credit period, interest, and metal tounch (wastage) agreed with that customer.

### `tblCreditPeriod`

Entity `tblCreditPeriod`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCreditPeriod.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CreditPeriod | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |

### `tblCustomer`

Entity `tblCustomer`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomer.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| FirstName | `string` |
| LastName | `string` |
| MiddleName | `string` |
| Gender | `string` |
| DateOfBirth | `string` |
| PerAddStreet | `string` |
| PerAddTown | `string` |
| PerAddState | `string` |
| PerAddPincode | `string` |
| CurrAddStreet | `string` |
| CurrAddTown | `string` |
| CurrAddPincode | `string` |
| CurrAddState | `string` |
| Area | `string` |
| City | `string` |
| Country | `string` |
| Mobile | `string` |
| Email | `string` |
| Password | `string` |
| CustomerLoginId | `string` |
| GstNo | `string` |
| PanNo | `string` |
| AadharNo | `string` |
| BalanceAmount | `string` |
| AdvanceAmount | `string` |
| Discount | `string` |
| CreditPeriod | `string` |
| FineGold | `string` |
| FineSilver | `string` |
| ClientCode | `string` |
| VendorId | `int` |
| AddToVendor | `bool` |
| CustomerSlabId | `int` |
| CreditPeriodId | `int` |
| RateOfInterestId | `int` |
| Remark | `string` |
| BranchId | `int?` |
| OnlineStatus | `string` |
| MaritalStatus | `string` |
| DateOfMarriage | `string` |
| CountryCode | `string` |
| FirmName | `string` |
| CustomerDateOfBirth | `DateTime?` |
| AnniversaryDate | `DateTime?` |
| NomineePhoneNumber | `string` |

Relations: Addresses : List<tblCustomerAddress>

### `tblCustomerAddress`

Entity `tblCustomerAddress`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerAddress.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| Street | `string` |
| Area | `string` |
| City | `string` |
| Town | `string` |
| State | `string` |
| Country | `string` |
| Pincode | `string` |
| IsDefault | `bool` |
| ClientCode | `string` |

Relations: Customer : tblCustomer

### `tblCustomerSlab`

Entity `tblCustomerSlab`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerSlab.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerSlabName | `string` |
| FullStoneLess | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |

### `tblCustomerSlabCollection`

Entity `tblCustomerSlabCollection`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerSlabCollection.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SlabId | `int` |
| CollectionId | `int` |
| CollectionWastage | `string` |
| ClientCode | `string` |
| EmployeeId | `int` |

### `tblCustomerTounch`

Entity `tblCustomerTounch`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerTounch.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| ClientCode | `string` |
| PurityId | `int` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MakingFixedWastage | `string` |
| MakingPercentage | `string` |
| StockKeepingUnit | `string` |
| CompanyId | `int` |
| WastageWt | `string` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| DiamondSizeWeightRateTemplateName | `string` |
| DiamondSizeWeightRateTemplateId | `int?` |
| FinePercentage | `decimal` |

### `tblCustVendStoneTounch`

Entity `tblCustVendStoneTounch`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustVendStoneTounch.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| VendorId | `int` |
| StoneId | `int` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| StoneLessPercent | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneCategory | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneRatePerPiece | `decimal` |
| StoneWeightType | `string` |

### `tblRateOfInterest`

Entity `tblRateOfInterest`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRateOfInterest.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| RateOfInterest | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |

---

## Employees and attendance

Staff master, shifts, attendance, leave, miss-punch, holidays, calendar deductions, announcements, and in-app chat.

### `tblAnnouncement`

Entity `tblAnnouncement`. Source: `DataTransferObject\Models\tblAnnouncement.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| Title | `string` |
| Category | `string` |
| Content | `string` |
| Author | `string` |
| Date | `DateTime?` |
| CreatedOn | `DateTime?` |
| LastUpdated | `DateTime?` |
| StatusType | `bool?` |

### `tblCalenderDeduction`

Entity `tblCalenderDeduction`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCalenderDeduction.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CalenderDeductionManagerId | `int?` |
| Date | `DateTime` |
| LeaveCategory | `string` |
| DeductionRatioPercentage | `decimal` |
| SelectCalendarColor | `string` |

### `tblCalenderDeductionManager`

Entity `tblCalenderDeductionManager`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCalenderDeductionManager.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| LeaveCategory | `string` |
| DeductionRatioPercentage | `decimal` |
| SelectCalendarColor | `string` |

### `tblChatGroup`

Entity `tblChatGroup`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblChatGroup.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| GroupName | `string` |
| CreatedBy | `string` |

### `tblChatGroupMember`

Entity `tblChatGroupMember`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblChatGroupMember.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| ChatGroupId | `int?` |
| MemberEmployeeId | `string` |

### `tblChatMessage`

Entity `tblChatMessage`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblChatMessage.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| FromEmployeeId | `string` |
| FromEmployeeName | `string` |
| ToEmployeeId | `string` |
| TargetType | `string` |
| Text | `string` |
| Attachment | `string` |
| Timestamp | `DateTime?` |

### `tblCounter`

Entity `tblCounter`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCounter.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CompanyId | `int` |
| BranchId | `int` |
| CounterNumber | `string` |
| CounterName | `string` |
| CounterDescription | `string` |
| CounterStatus | `string` |
| CounterLoginStatus | `string` |
| FinancialYear | `string` |
| BranchName | `string` |
| BranchAddress | `string` |

### `tblDepartment`

Entity `tblDepartment`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDepartment.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DeptName | `string` |
| DeptCode | `string` |
| DeptHead | `string` |
| Description | `string` |
| ClientCode | `string` |

### `tblEmployee`

Entity `tblEmployee`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblEmployee.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| RDPurchaseFormat | `string` |
| CompanyNo | `string` |
| BranchNo | `string` |
| CompCode | `string` |
| BranchCode | `string` |
| EmployeeCode | `string` |
| FirstName | `string` |
| LastName | `string` |
| EmpEmail | `string` |
| MobileNumber | `string` |
| Town | `string` |
| StreetAddress | `string` |
| City | `string` |
| State | `string` |
| Country | `string` |
| AadharNo | `string` |
| PanNo | `string` |
| DateOfBirth | `string` |
| Gender | `string` |
| Designation | `string` |
| WorkLocation | `string` |
| Department | `string` |
| ReportingTo | `string` |
| BankName | `string` |
| AccountName | `string` |
| BankAccountNo | `string` |
| BranchName | `string` |
| IfscCode | `string` |
| JoiningDate | `string` |
| Salary | `string` |
| UserName | `string` |
| Password | `string` |
| Password2 | `string` |
| SeatingLocation | `string` |
| FinancialYear | `string` |
| LabelFormat | `string` |
| InvoiceFormat | `string` |
| RoleId | `int` |
| SuperAdmin | `int` |
| Counter | `string` |

### `tblEmployeeIncentiveTransaction`

Entity `tblEmployeeIncentiveTransaction`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblEmployeeIncentiveTransaction.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| EmployeeId | `int` |
| EmployeeName | `string` |
| InvoiceId | `int?` |
| InvoiceDetailsId | `int?` |
| InvoiceNo | `string` |
| ItemCode | `string` |
| CategoryId | `int?` |
| CategoryName | `string` |
| ProductId | `int?` |
| ProductName | `string` |
| BranchId | `int?` |
| BranchName | `string` |
| TransactionType | `string` |
| IncentiveAmount | `decimal?` |
| BalanceBefore | `decimal?` |
| BalanceAfter | `decimal?` |
| Remarks | `string` |
| SourceType | `string` |
| ReferenceNo | `string` |
| GoldSchemeId | `int?` |
| GoldSchemeName | `string` |
| GoldSchemeEnrollmentId | `int?` |
| GoldSchemeInstallmentId | `int?` |
| EnrollmentNo | `string` |
| CustomerId | `int?` |
| CustomerName | `string` |
| GoldSchemeIncentiveType | `string` |
| GoldSchemeIncentivePercentage | `decimal?` |
| GoldSchemeIncentiveRangeId | `int?` |

### `tblHoliday`

Entity `tblHoliday`. Source: `DataTransferObject\Models\tblHoliday.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| HolidayName | `string` |
| HolidayDate | `DateTime?` |
| Description | `string` |
| CreatedOn | `DateTime?` |
| LastUpdated | `DateTime?` |
| StatusType | `bool?` |

### `tblLeaveRequest`

Entity `tblLeaveRequest`. Source: `DataTransferObject\Models\tblLeaveRequest.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| EmployeeId | `int?` |
| UserId | `int?` |
| FromDate | `DateTime?` |
| ToDate | `DateTime?` |
| RequestForHalfDay | `bool?` |
| LeaveType | `string` |
| Attachment | `string` |
| Reason | `string` |
| Status | `string` |
| ApprovedBy | `int?` |
| ApproveRemark | `string` |
| CreatedOn | `DateTime?` |
| LastUpdated | `DateTime?` |
| StatusType | `bool?` |

### `tblMarkAttendance`

Entity `tblMarkAttendance`. Source: `DataTransferObject\Models\tblMarkAttendance.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| EmployeeId | `int?` |
| UserId | `int?` |
| PunchType | `string` |
| PunchTime | `TimeSpan?` |
| PunchDate | `DateTime?` |
| Latitude | `decimal?` |
| Longitude | `decimal?` |
| PhotoAttachment | `string` |
| LocationStatus | `string` |
| CreatedOn | `DateTime?` |
| LastUpdated | `DateTime?` |
| StatusType | `bool?` |

### `tblMissPunchRequest`

Entity `tblMissPunchRequest`. Source: `DataTransferObject\Models\tblMissPunchRequest.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| EmployeeId | `int?` |
| UserId | `int?` |
| SelectDate | `DateTime?` |
| Time | `TimeSpan?` |
| Remark | `string` |
| Status | `string` |
| ApprovedBy | `int?` |
| ApproveRemark | `string` |
| CreatedOn | `DateTime?` |
| LastUpdated | `DateTime?` |
| StatusType | `bool?` |

### `tblShiftTimeMaster`

Entity `tblShiftTimeMaster`. Source: `DataTransferObject\Models\tblShiftTimeMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| ShiftName | `string` |
| StartTime | `TimeSpan?` |
| EndTime | `TimeSpan?` |
| CreatedOn | `DateTime?` |
| LastUpdated | `DateTime?` |
| StatusType | `bool?` |

---

## Gold scheme

Monthly gold saving scheme: scheme master, customer enrollment, installments, maturity, and staff joining incentive.

### `tblGoldScheme`

Entity `GoldScheme`. Inherits `BaseModel`. Source: `DataTransferObject\Models\GoldScheme.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BranchId | `int?` |
| Category | `string` |
| CategoryId | `int?` |
| ClientCode | `string` |
| SchemeName | `string` |
| SchemeType | `string` |
| RateType | `string` |
| Karat | `string` |
| InstallmentMonths | `int` |
| BenefitsInMonths | `int` |
| SchemeMaturityInMonths | `string` |
| SchemeAmountPerMonth | `string` |
| Delivery | `string` |
| CutOffDate | `DateTime?` |
| CutOffDay | `int?` |
| SchemeCreationDate | `DateTime` |
| SchemeCancellationDate | `DateTime?` |
| IncentiveCategory | `string` |
| RateOfIncentive | `string` |
| IncentivePercentage | `decimal?` |
| IncentiveOn | `string` |
| IncentiveType | `string` |
| LumsumUnitValue | `decimal?` |
| JoiningIncentiveOn | `string` |
| JoiningIncentiveType | `string` |
| JoiningIncentiveLumpsumValue | `decimal?` |

Relations: IncentiveConfigurations : List<GoldSchemeIncentiveConfiguration>

### `tblGoldSchemeEnrollment`

Entity `tblGoldSchemeEnrollment`. Inherits `BaseModel`. Source: `DataTransferObject\Models\GoldScheme.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BranchId | `int?` |
| EnrollmentId | `int` |
| CustomerId | `int` |
| SchemaId | `int` |
| ClientCode | `string` |
| SchemeStaretDate | `DateTime` |
| SchemeMaturityDate | `DateTime` |
| InvestmentAmount | `string` |
| MaturityAmount | `string` |
| FinancialYear | `string` |
| EnrollCount | `string` |
| IncentiveConfigurationId | `int?` |
| IncentiveCategory | `string` |
| RateOfIncentive | `string` |
| BenefitAmount | `decimal?` |
| BenefitPercentage | `decimal?` |
| NomineeName | `string` |
| NomineeRelation | `string` |
| SalesPersonId | `int?` |
| SalesmanIncentivePercentage | `decimal?` |
| SalesmanIncentiveAmount | `decimal?` |
| ExpectedMaturityDate | `DateTime?` |
| ShiftedMonths | `int?` |
| TotalPaidAmount | `decimal?` |
| TotalBookedMetalWeight | `decimal?` |
| MaturityMetalWeight | `decimal?` |
| IsMaturityBenefitApplied | `bool` |
| MaturityBenefitCategory | `string` |
| MaturityBenefitRate | `string` |
| AppliedBenefitAmount | `decimal?` |
| AppliedMaturityAmount | `decimal?` |
| MaturityBenefitAppliedOn | `DateTime?` |
| MaturityStatus | `string` |
| MaturityClosedOn | `DateTime?` |
| MaturityClosedBy | `int?` |
| MaturityInvoiceNo | `string` |
| MaturityRemarks | `string` |
| AppliedFineGold | `decimal?` |
| AppliedFineSilver | `decimal?` |
| ExtendedMaturityDate | `DateTime?` |
| SalesmanIncentiveType | `string` |
| SalesmanIncentiveRangeId | `int?` |
| PrematureMaturityDate | `DateTime?` |
| SchemeStatus | `string` |
| CancellationAmount | `decimal?` |
| SalesPersonName | `string` |
| CancellationDate | `DateTime?` |
| CancellationReason | `string` |
| CustomerDateOfBirth | `DateTime?` |
| AnniversaryDate | `DateTime?` |
| NomineePhoneNumber | `string` |

### `tblGoldSchemeIncentiveConfiguration`

Entity `GoldSchemeIncentiveConfiguration`. Inherits `BaseModel`. Source: `DataTransferObject\Models\GoldScheme.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| SchemeId | `int` |
| CategoryName | `string` |
| RateOfIncentive | `string` |
| IncentivePercentage | `decimal?` |
| LabourChargesPercentage | `decimal?` |
| DiscountOnLabourPercentage | `decimal?` |

### `tblGoldSchemeInstallment`

Entity `GoldSchemeInstallment`. Inherits `BaseModel`. Source: `DataTransferObject\Models\GoldScheme.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| InstallmentId | `int` |
| ClientCode | `string` |
| EnrollmentId | `int` |
| InstallmentDate | `DateTime` |
| PaymentDate | `DateTime` |
| SchemeName | `string` |
| CustomerName | `string` |
| CutOffDate | `DateTime?` |
| IsShifted | `bool?` |
| ShiftedReason | `string` |
| PaidAmount | `decimal?` |
| MetalRatePerGram | `decimal?` |
| BookedMetalWeight | `decimal?` |
| IncentiveAmount | `decimal?` |
| ReceiptNo | `string` |
| CustomerId | `int` |
| SchemeId | `int` |
| BranchId | `int?` |

### `tblGoldSchemeJoiningIncentiveRange`

Entity `GoldSchemeJoiningIncentiveRange`. Source: `DataTransferObject\Models\GoldSchemeJoiningIncentiveRange.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| SchemeId | `int` |
| FromAmount | `decimal` |
| ToAmount | `decimal` |
| IncentivePercentage | `decimal` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |

---

## Hallmark and refinery

Items sent to a hallmark centre and received back, including rejects. Refinery batches are scrap or impure metal sent for melting.

### `tblHallMark`

Entity `tblHallMark`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblHallMark.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int?` |
| HallMarkNo | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| VendorId | `int` |
| SKUId | `int` |
| EmployeeId | `int` |
| PurchaseItemId | `int` |
| Quantity | `string` |
| Pieces | `int?` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| SKUName | `string` |
| VendorName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| DiamondWeight | `string` |
| Status | `string` |
| LotNumber | `string` |
| Remark | `string` |
| Description | `string` |
| HallmarkStatus | `bool` |
| IsReconcile | `bool` |
| ReconcileDate | `DateTime` |
| ReturnDate | `string` |
| OrdRcvVendorId | `int?` |
| OrdRcvVendName | `string` |
| CustomerId | `int?` |
| CustomerName | `string` |
| OrderNo | `string` |
| OrderItemId | `int?` |

### `tblHallMarkReturn`

Entity `tblHallMarkReturn`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblHallMarkReturn.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int?` |
| HallMarkNo | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| VendorId | `int` |
| SKUId | `int` |
| EmployeeId | `int` |
| PurchaseItemId | `int` |
| Quantity | `string` |
| Pieces | `int?` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| VendorName | `string` |
| SKUName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| DiamondWeight | `string` |
| Status | `string` |
| LotNumber | `string` |
| Remark | `string` |
| Description | `string` |
| HallmarkStatus | `bool` |
| ReturnDate | `string` |
| HallMarkId | `int` |
| DamagedQuantity | `string` |
| DamagedGrossWt | `string` |
| OrdRcvVendorId | `int?` |
| OrdRcvVendName | `string` |
| CustomerId | `int?` |
| CustomerName | `string` |
| OrderNo | `string` |
| OrderItemId | `int?` |
| IsHallmarkReject | `bool?` |

### `tblRefineryBatches`

Entity `tblRefineryBatches`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRefineryBatches.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| BatchNo | `string` |
| TotalProducts | `string` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| TotalStoneWt | `string` |
| TotalFineWt | `string` |
| EmployeeName | `string?` |
| CounterName | `string?` |
| BranchName | `string?` |
| AssignedToEmployeeDate | `string?` |
| ReturnedFromEmployeeDate | `string?` |
| RefineryName | `string?` |
| AssignedToRefineryDate | `string?` |
| ReturnedFromRefineryDate | `string?` |
| ExpectedReturn | `string` |
| ActualReturn | `string` |
| RefineryCharges | `string` |
| TouchReport | `string?` |
| Notes | `string?` |
| ReportType | `string?` |
| MeltingWt | `string?` |
| ReportImage | `string?` |

### `tblRefineryBatchProducts`

Entity `tblRefineryBatchProducts`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRefineryBatchProducts.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BatchId | `int` |
| URDId | `int` |
| ClientCode | `string` |
| URDNo | `string` |
| BillDate | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| FineWt | `string` |
| CategoryId | `int` |
| CategoryName | `string` |
| RatePerGram | `string` |
| Amount | `string` |
| FinePercent | `string` |

---

## Loyalty, offers, and coupons

Loyalty points earned and redeemed, promotional offers, gift stock, and coupons assigned to a customer.

### `tblAssignCoupon`

Entity `tblAssignCoupon`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblAssignCoupon.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CouponCode | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| CouponId | `int?` |
| CustomerId | `string` |
| ValidFrom | `string` |
| ValidTo | `string` |
| Status | `string` |

### `tblAssignCouponDetails`

Entity `tblAssignCouponDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblAssignCouponDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| AssignCouponId | `int?` |
| CustomerId | `int?` |
| IsUsed | `bool?` |
| CouponId | `int?` |

### `tblCouponMaster`

Entity `tblCouponMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCouponMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CouponBranch | `string` |
| CouponName | `string` |
| CouponCode | `string` |
| DiscountPercentage | `string` |
| Amount | `string` |
| Status | `int` |
| EntryDate | `DateTime?` |
| ValidFrom | `DateTime?` |
| ValidTo | `DateTime?` |
| MinimumPurchaseAmount | `string` |
| CategoryId | `string` |
| CategoryName | `string` |
| PurityId | `string` |
| PurityName | `string` |
| CategoriesJson | `string` |
| PuritiesJson | `string` |

### `tblLoyalityPointsStock`

Entity `tblLoyalityPointsStock`. Source: `DataTransferObject\Models\tblLoyalityPointsStock.cs`.

| Column | Type |
| --- | --- |
| Id | `long` |
| InvoiceId | `long` |
| InvoiceNo | `string` |
| CustomerId | `long` |
| BranchId | `long` |
| LoyaltyId | `int?` |
| LoyaltySchemeName | `string` |
| GeneratedPts | `decimal` |
| UsedLoyalityPts | `decimal` |
| RemainingPoints | `decimal` |
| ExpiryDate | `DateTime?` |
| CreatedDate | `DateTime` |
| UpdateDate | `DateTime` |

### `tblLoyalityPointsUsed`

Entity `tblLoyalityPointsUsed`. Source: `DataTransferObject\Models\tblLoyalityPointsUsed.cs`.

| Column | Type |
| --- | --- |
| Id | `long` |
| InvoiceId | `long` |
| InvoiceNo | `string` |
| CustomerId | `long` |
| BranchId | `long` |
| CustomerName | `string` |
| LoyaltyId | `int?` |
| LoyaltySchemeName | `string` |
| UsedPoints | `decimal` |
| UsedAmount | `decimal` |
| CreatedDate | `DateTime` |
| UpdateDate | `DateTime` |

### `tblLoyaltyBranch`

Entity `tblLoyaltyBranch`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLoyaltyBranch.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LoyaltyId | `int?` |
| BranchId | `int?` |
| BranchName | `string` |
| ClientCode | `string` |

### `tblLoyaltyCategory`

Entity `tblLoyaltyCategory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLoyaltyCategory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LoyaltyId | `int?` |
| CategoryId | `int?` |
| CategoryName | `string` |
| PurityId | `int?` |
| PurityName | `string` |
| LoyaltyPercent | `decimal?` |
| ClientCode | `string` |

### `tblLoyaltyMaster`

Entity `tblLoyaltyMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLoyaltyMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LoyaltySchemeName | `string` |
| CalculationType | `string` |
| LoyaltyPercent | `decimal?` |
| EnableMinPurchase | `bool?` |
| MinPurchaseAmount | `decimal?` |
| MinRedeemBillAmount | `decimal?` |
| RedeemPercent | `decimal` |
| RedeemApplyOn | `string` |
| PointConversionRate | `decimal?` |
| AllowLifetimeRedeem | `bool?` |
| RedeemWithinDays | `int?` |
| PriorityNo | `int?` |
| IsActive | `bool?` |
| EffectiveFromDate | `DateTime?` |
| EffectiveToDate | `DateTime?` |
| Remarks | `string` |
| ClientCode | `string` |

### `tblOfferBranch`

Entity `tblOfferBranch`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOfferBranch.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OfferId | `int` |
| BranchId | `int` |
| BranchName | `string` |
| ClientCode | `string` |

### `tblOfferGiftStock`

Entity `tblOfferGiftStock`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOfferGiftStock.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OfferId | `int?` |
| GiftId | `int?` |
| GiftName | `string` |
| TotalQuantity | `int?` |
| UsedQuantity | `int?` |
| ClientCode | `string` |

### `tblOfferMaster`

Entity `tblOfferMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOfferMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| OfferName | `string` |
| MinPurchaseAmount | `decimal?` |
| FromDate | `DateTime?` |
| ToDate | `DateTime?` |
| Priority | `int?` |
| IsActive | `bool?` |
| GiftJson | `string` |
| MaxGiftSelection | `int?` |

### `tblOfferUsage`

Entity `tblOfferUsage`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOfferUsage.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OfferId | `int?` |
| OfferName | `string?` |
| InvoiceId | `int?` |
| InvoiceNo | `string?` |
| CustomerId | `int?` |
| CustomerName | `string?` |
| GiftId | `int?` |
| GiftName | `string?` |
| BranchId | `int?` |
| BranchName | `string?` |
| ClientCode | `string?` |

---

## Metal transactions, issue, rate cut, and conversion

Customer and vendor metal accounts: cash or metal receipt, gold or diamond or stone issued out, rate cut (lock a metal balance into rupees), returns, sample in or out, lot movement, and vendor conversion.

### `tblConversionReceive`

Entity `tblConversionReceive`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblConversionReceive.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ReceivetranId | `int` |
| ClientCode | `string` |
| VendorId | `int` |
| BranchId | `int` |
| BranchName | `string` |
| Date | `DateTime` |
| FineGold | `decimal` |
| FineSilver | `decimal` |
| BalanceAmount | `decimal` |
| AdvanceAmount | `decimal` |
| TotalAmount | `decimal` |
| TaxableAmount | `decimal` |
| Discount | `decimal` |
| CourierCharges | `decimal` |
| TaxName | `string` |
| TaxId | `int` |
| TaxPercentage | `decimal` |
| IsTax | `bool` |
| IsTcs | `bool` |
| TaxAmount | `decimal` |
| TcsAmount | `decimal` |
| TransactionType | `string` |
| Description | `string` |

### `tblConversionReceiveItem`

Entity `tblConversionReceiveItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblConversionReceiveItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ReceivetranId | `int` |
| CategoryId | `int` |
| PurityId | `int` |
| ClientCode | `string` |
| Category | `string` |
| Purity | `string` |
| GrossWt | `decimal` |
| Quantity | `decimal` |
| RatePerGram | `decimal` |
| FinePercent | `decimal` |
| WastagePercent | `decimal` |
| FinePlusWt | `decimal` |
| ConversionCharges | `decimal` |
| OtherCharges | `decimal` |
| TotalAmount | `decimal` |
| Remark | `string` |
| ConvIssueDetailId | `int?` |

### `tblCustomerIssue`

Entity `tblCustomerIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| SampleStatus | `string` |
| CustomerId | `int` |
| BranchId | `int?` |
| Quantity | `int` |
| TotalWt | `string` |
| PackingWeight | `string` |
| Status | `string` |
| FineWastagePercent | `string` |
| FineWastageWt | `string` |
| TotalStoneWeight | `string` |
| SampleOutNo | `string` |
| TotalDiamondWeight | `string` |
| ReturnDate | `string` |
| ClientCode | `string` |
| Description | `string` |
| SampleInDate | `DateTime?` |

Relations: IssueDetails : ICollection<tblCustomerIssueDetails>

### `tblCustomerIssueDetails`

Entity `tblCustomerIssueDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerIssueDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerIssueId | `int` |
| ItemCode | `string` |
| SKU | `string` |
| SKUId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| VendorId | `int` |
| CustomerId | `int` |
| Quantity | `int?` |
| GrossWt | `string` |
| NetWt | `string` |
| TotalWt | `string?` |
| FinePercentage | `string?` |
| WastegePercentage | `string?` |
| StoneWeight | `string` |
| DiamondWeight | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| FineWastageWt | `string` |
| RatePerGram | `string` |
| Pieces | `string` |
| SampleOutNo | `string` |
| Status | `string` |
| MetalAmount | `string` |
| SampleStatus | `string` |
| Description | `string` |
| ClientCode | `string` |
| SampleInDate | `DateTime?` |
| BranchId | `int?` |
| LabelledStockId | `int` |

Relations: CustomerIssue : tblCustomerIssue

### `tblCustomerTransaction`

Entity `tblCustomerTransaction`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomerTransaction.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| Amount | `decimal` |
| ClientCode | `string` |
| FinancialYear | `string?` |
| CustomerTransactionNo | `string?` |
| TransactionType | `string?` |
| Description | `string?` |
| PaymentType | `string` |
| TotalFineSilver | `string` |
| TotalFineGold | `string` |
| MetalType | `string` |
| TransactionNo | `string` |
| BalanceAmt | `string` |
| TransactionDetails | `string` |
| TotalBalanceMetal | `string` |
| TransactionNumber | `string` |
| PaymentMode | `string` |
| BranchId | `int?` |

### `tblCustRateCut`

Entity `tblCustRateCut`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustRateCut.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MetalType | `string` |
| CustomerId | `int?` |
| Rate | `string` |
| Weight | `string` |
| Amount | `string` |
| ClientCode | `string` |
| Status | `string` |
| Description | `string` |
| BranchId | `int?` |

### `tblCustReturn`

Entity `tblCustReturn`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustReturn.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| BranchId | `int?` |
| CustomerId | `int` |
| CustomerName | `string` |
| ReturnNo | `string` |
| ReturnDate | `string` |
| InvoiceNumber | `string` |
| TotalQuantity | `string` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| TotalStoneWeight | `string` |
| TotalDiamondWeight | `string` |
| TotalAmount | `string` |
| PaidAmount | `string` |
| BalanceAmount | `string` |
| Remark | `string` |
| CounterId | `int?` |
| EmployeeId | `int?` |
| Status | `string` |

### `tblCustReturnItem`

Entity `tblCustReturnItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustReturnItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustReturnId | `int?` |
| ItemCode | `string` |
| SKU | `string` |
| TotalItemAmount | `string` |
| FinePercentage | `string` |
| ItemDetails | `string` |
| SKUId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| VendorId | `int` |
| CustomerId | `int` |
| Quantity | `int?` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| DiamondWeight | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| FineWastageWt | `string` |
| RatePerGram | `string` |
| Pieces | `string` |
| MRP | `string` |
| URDAmount | `string` |
| HallmarkAmount | `string` |
| WastagePercentage | `string` |
| MakingWt | `string` |
| Status | `string` |
| MetalAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| InvoiceNumber | `string` |
| BranchId | `int?` |
| CustomerName | `string` |

### `tblLotTransaction`

Entity `tblLotTransaction`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLotTransaction.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| PurityId | `int` |
| VendorId | `int` |
| LabelledStockId | `int` |
| ItemCode | `string` |
| Remark | `string` |
| TotalWt | `string` |
| PackingWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| SKU | `string` |
| CategoryName | `string` |
| ProducteName | `string` |
| DesignName | `string` |
| PurityName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| Image | `string` |
| Pieces | `string` |
| FinePercentage | `string` |
| WastagePercentage | `string` |
| FineWastageWt | `string` |
| LotNo | `string` |
| TransactionType | `string` |
| Status | `string` |
| Description | `string` |
| SKUId | `int?` |
| Quantity | `string` |
| ReceiveDate | `string` |
| BranchId | `int?` |
| VendorName | `string` |
| RatePerGm | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| MakingAmount | `string` |
| MetalAmount | `string` |
| TotalAmount | `string` |

### `tblRateConversion`

Entity `tblRateConversion`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRateConversion.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CurrencyName | `string` |
| CurrencySymbol | `string` |
| Multiplier | `string` |
| ClientCode | `string` |

### `tblSampleTransaction`

Entity `tblSampleTransaction`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSampleTransaction.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| SampleLotNo | `string` |
| PartyType | `string` |
| PartyId | `int` |
| PartyNameSnapshot | `string` |
| IssueDate | `DateTime` |
| ExpectedReturnDate | `DateTime?` |
| ClosedDate | `DateTime?` |
| Remarks | `string` |
| BranchId | `int?` |
| CounterId | `int?` |
| UserId | `int?` |
| TotalItems | `int` |
| ReturnedItems | `int` |
| PendingItems | `int` |
| Status | `string` |

### `tblSampleTransactionItem`

Entity `tblSampleTransactionItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSampleTransactionItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SampleTransactionId | `int` |
| LabelledStockId | `int` |
| ItemCode | `string` |
| SKUId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| OutDate | `DateTime` |
| InDate | `DateTime?` |
| ItemStatus | `string` |
| OutByUserId | `int?` |
| InByUserId | `int?` |
| Remarks | `string` |
| ClientCode | `string` |

### `tblVendorConversionIssueDetails`

Entity `tblVendorConversionIssueDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorConversionIssueDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| VendorTransactionId | `int` |
| ConversionId | `int` |
| RequiredPurityID | `int` |
| EstimatedWeight | `decimal` |
| CategoryId | `int` |
| CategoryName | `string` |
| PurityId | `int` |
| PurityName | `string` |
| GrossWeight | `decimal` |
| Quantity | `int` |
| FinePercent | `decimal` |
| WastagePercent | `decimal` |
| FineWeight | `decimal` |
| Remark | `string` |
| RequiredPurity | `string` |
| ExpectedFinePer | `decimal?` |

### `tblVendorConversionIssues`

Entity `tblVendorConversionIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorConversionIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| VendorId | `int` |
| VendorName | `string` |
| BranchId | `int` |
| BranchName | `string` |
| TransactionDate | `DateTime` |
| FineGold | `decimal` |
| FineSilver | `decimal` |
| BalanceAmount | `decimal` |
| AdvanceAmount | `decimal` |
| Description | `string` |
| ConversionNumber | `string` |
| TransactionType | `string` |

### `tblVendorDiamondIssue`

Entity `tblVendorDiamondIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorDiamondIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondSellRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondSellAmount | `string` |
| DiamondPurchaseAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| CustomOrderId | `int` |
| CompanyId | `int?` |
| CounterId | `int?` |
| BranchId | `int?` |
| WeightGroupId | `int?` |
| SieveGroupId | `int?` |
| DiamondNameId | `int?` |
| SizeGroupId | `int?` |
| EmployeeId | `int?` |
| DiamondMargin | `string` |
| DiamondStatus | `string` |
| ReturnDiamondWeight | `string` |
| ReturnDiamondPieces | `string` |
| ReturnAmount | `string` |
| ReturnStatus | `bool?` |
| Status | `string` |
| CustomerId | `int?` |
| VendorId | `int?` |
| DiamondSieve | `string` |
| OrderNo | `string` |
| TransactionType | `string` |
| OrderItemId | `int?` |
| BulkOrderId | `int?` |
| BulkOrderNo | `string` |
| ProductName | `string` |
| BulkOrderProductName | `string` |
| RemainingDiamondWeight | `string` |
| RemainingDiamondPieces | `string` |
| RemainingDiamondAmount | `string` |
| RemainingDiamondStatus | `bool?` |
| IsCustomerDiamond | `bool?` |
| CustomerDiamondId | `int?` |

### `tblVendorIssue`

Entity `tblVendorIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| SampleStatus | `string` |
| VendorId | `int` |
| Quantity | `int` |
| TotalWt | `string` |
| PackingWeight | `string` |
| Status | `string` |
| FineWastagePercent | `string` |
| FineWastageWt | `string` |
| TotalStoneWeight | `string` |
| SampleOutNo | `string` |
| TotalDiamondWeight | `string` |
| ReturnDate | `string` |
| ClientCode | `string` |
| Description | `string` |
| BranchId | `int?` |

### `tblVendorIssueDetails`

Entity `tblVendorIssueDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorIssueDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| VendorIssueId | `int` |
| ItemCode | `string` |
| SKU | `string` |
| SKUId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| VendorId | `int` |
| CustomerId | `int` |
| Quantity | `int?` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| DiamondWeight | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| FineWastageWt | `string` |
| RatePerGram | `string` |
| Pieces | `string` |
| SampleOutNo | `string` |
| Status | `string` |
| MetalAmount | `string` |
| SampleStatus | `string` |
| Description | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| TotalWt | `string` |
| sampleInDate | `DateTime?` |

Relations: VendorIssue : tblVendorIssue

### `tblVendorRateCut`

Entity `tblVendorRateCut`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorRateCut.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MetalType | `string` |
| VendorId | `int?` |
| Rate | `string` |
| Weight | `string` |
| Amount | `string` |
| ClientCode | `string` |
| ExpectedAmount | `string` |
| RateCutType | `string` |
| RateCutNo | `string` |
| Status | `string` |
| Description | `string` |
| BranchId | `int?` |

### `tblVendorReturnItem`

Entity `tblVendorReturnItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorReturnItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ItemCode | `string` |
| SKU | `string` |
| TotalItemAmount | `string` |
| FinePercentage | `string` |
| ItemDetails | `string` |
| SKUId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| VendorId | `int` |
| CustomerId | `int` |
| Quantity | `int?` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| DiamondWeight | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| FineWastageWt | `string` |
| RatePerGram | `string` |
| Pieces | `string` |
| MRP | `string` |
| URDAmount | `string` |
| HallmarkAmount | `string` |
| WastagePercentage | `string` |
| MakingWt | `string` |
| Status | `string` |
| MetalAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| BranchId | `int?` |

### `tblVendorStoneIssue`

Entity `tblVendorStoneIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorStoneIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| Status | `string` |
| StoneId | `int?` |
| TransactionType | `string` |
| StoneRate | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneAmount | `string` |
| Description | `string` |
| OrderItemId | `int?` |
| ClientCode | `string` |
| CustomOrderId | `int?` |
| StoneLessPercent | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneRatePerPiece | `string` |
| StoneRateKarate | `string` |
| StoneStatus | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| OrderNo | `string` |
| BulkOrderId | `int?` |
| BulkOrderNo | `string` |
| RemainingStoneWeight | `string` |
| RemainingStonePieces | `string` |
| RemainingStoneAmount | `string` |
| RemainingStoneStatus | `bool?` |
| IsCustomerStone | `bool?` |
| CustomerStoneId | `int?` |
| StoneShapeName | `string` |
| StoneColorName | `string` |
| StoneSizeName | `string` |
| BranchId | `int?` |

### `tblVendorTransaction`

Entity `tblVendorTransaction`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorTransaction.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| VendorId | `int` |
| Amount | `decimal` |
| ClientCode | `string` |
| VendorTransactionNo | `string` |
| FinancialYear | `string` |
| TransactionType | `string` |
| PaymentType | `string` |
| TotalFineGold | `string` |
| TotalFineSilver | `string` |
| TransactionNumber | `string` |
| TransactionDetails | `string` |
| BalanceAmount | `string` |
| BranchId | `int?` |
| PaymentMode | `string` |
| Description | `string` |
| MetalType | `string` |

---

## Orders and quotations

Two generations exist. Older: tblOrder and tblQuotation. Current custom flow: tblCustomOrder, tblCustomOrderDetails, tblCustomQuotation, order issue to vendor, and order receive.

### `CustomerOrderDetails`

Entity `CustomerOrderDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\CustomerOrderDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderNo | `string` |
| VatType | `string` |
| CustomerId | `int` |
| Remark | `string` |
| OrderDate | `string` |
| DeliveryDate | `string` |
| CategoryId | `int` |
| TotalWt | `string` |
| OldGoldTotalNetwt | `string` |
| AdvanceFineWt | `string` |
| BalanceWt | `string` |
| TotalMakingAmt | `string` |
| TotalRateAmount | `string` |
| TotalAmt | `string` |
| AdvancePayment | `string` |
| BalanceAmount | `string` |
| OrderStatus | `string` |
| CounterId | `int` |
| BranchId | `int` |
| FinancialYear | `string` |
| TotalAdvanceAmt | `string` |
| GstAmt | `string` |
| EmpId | `int` |
| BatchNo | `string` |
| ClientCode | `string` |

### `CustomerOrderItemsDetails`

Entity `CustomerOrderItemsDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\CustomerOrderItemsDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderId | `int` |
| CategoryId | `int` |
| LabelStockId | `int` |
| ItemLabelCode | `string` |
| PurityPercent | `string` |
| PurityId | `int` |
| NetWeight | `string` |
| StoneWt | `string` |
| GrossWt | `string` |
| FineWt | `string` |
| AdvFineWtAmt | `string` |
| BillType | `string` |
| Making | `string` |
| Rate | `string` |
| Size | `string` |
| Image | `string` |
| AmountSingleItem | `string` |
| DiamondWeight | `string` |
| DiamondQuantity | `string` |
| Mrp | `string` |
| Quantity | `string` |
| TotalAmount | `string` |
| AssignStatus | `string` |
| OrderItemStatus | `string` |
| CounterId | `int` |
| BranchId | `int` |
| FinancialYear | `string` |
| MeltingStatus | `string` |
| FixedMaking | `string` |
| FixedWt | `string` |
| MakingPercentage | `string` |
| MakingPercentWt | `string` |
| CatalogId | `string` |
| DesignName | `string` |
| PageNo | `string` |
| Insil | `string` |
| BatchNo | `string` |
| StoneAmt | `string` |
| ClientCode | `string` |
| OrderNo | `string` |

### `tblAppointmentBooking`

Entity `tblAppointmentBooking`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblAppointmentBooking.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderId | `int?` |
| OrderNo | `string` |
| CustomerId | `int?` |
| CustomerName | `string` |
| MobileNo | `string` |
| AppointmentDate | `DateTime?` |
| AppointmentTime | `TimeSpan?` |
| Status | `string` |
| OrderStatus | `string` |
| Remarks | `string` |
| BranchId | `int?` |
| BranchName | `string` |
| ClientCode | `string` |
| SubmittedOn | `DateTime?` |
| AssignedEmployeeId | `int?` |
| AssignedEmployeeName | `string` |
| CreatedBy | `string` |
| ModifiedBy | `string` |

### `tblBulkOrder`

Entity `tblBulkOrder`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblBulkOrder.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BulkOrderNo | `string` |
| SKUId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| PurityId | `int` |
| DesignId | `int` |
| VendorId | `int` |
| VendorName | `string` |
| CategoryName | `string` |
| PurityName | `string` |
| DesignName | `string` |
| ProductName | `string` |
| SKU | `string` |
| TotalWt | `string` |
| PackingWt | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| NetWt | `string` |
| Quantity | `string` |
| Size | `string` |
| Length | `string` |
| TypeOfColour | `string` |
| Screw | `string` |
| PolishType | `string` |
| Rhodium | `string` |
| Remark | `string` |
| Image | `string` |
| Description | `string` |
| Status | `string` |
| ClientCode | `string` |
| BranchId | `int?` |

### `tblCustomOrder`

Entity `tblCustomOrder`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomOrder.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderNo | `string` |
| OrderDate | `DateTime` |
| DeliveryDate | `DateTime` |
| LabelSKU | `string` |
| Category | `string` |
| Product | `string` |
| Design | `string` |
| Purity | `string` |
| ClientCode | `string` |
| GrossWt | `decimal` |
| StoneWt | `decimal` |
| NetWt | `decimal` |
| SizeOrLength | `string` |
| City | `string` |
| RatePerGram | `decimal` |
| MakingPerGram | `decimal` |
| FixedMaking | `decimal` |
| MakingPercent | `decimal` |
| StoneAmount | `decimal` |
| ScrewType | `string` |
| Polish | `string` |
| Remark | `string` |
| SampleWt | `decimal` |
| Rodium | `string` |
| HallmarkAmt | `decimal` |
| StoneName | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StonePieces | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondWt | `string` |
| DiamondPieces | `string` |

### `tblCustomOrderDetails`

Entity `tblCustomOrderDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomOrderDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomOrderId | `int?` |
| totalGstAmount | `string` |
| finalPrice | `string` |
| MRP | `string` |
| CategoryName | `string` |
| OrderStatus | `string` |
| OrderBy | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| ProductId | `int?` |
| CustomerId | `int?` |
| MetalRate | `string` |
| MakingCharg | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| PackingWeight | `string` |
| MetalAmount | `string` |
| OldGoldPurchase | `bool?` |
| RatePerGram | `string` |
| Amount | `string` |
| SaleEmployeeId | `int?` |
| BillType | `string` |
| TotalDiamondWeight | `string` |
| TotalStonePieces | `string` |
| StoneLessPercent | `string` |
| PurProductId | `int?` |
| UnlProductId | `int?` |
| FinePercentage | `string` |
| HallmarkAmount | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| CategoryId | `int?` |
| PurityId | `int?` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| Rhodium | `string` |
| Polish | `string` |
| DiamondAmount | `string` |
| DiamondRate | `string` |
| SKUId | `int?` |
| SKU | `string` |
| FineWastageWt | `string` |
| TotalItemAmount | `string` |
| ClientCode | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| FixedWt | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondWt | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondDescription | `string` |
| FixedMaking | `string` |
| NetAmount | `string` |
| GSTAmount | `string` |
| TotalAmount | `string` |
| Purity | `string` |
| DesignName | `string` |
| Image | `string` |
| CompanyId | `int?` |
| BranchId | `int?` |
| CounterId | `int?` |
| EmployeeId | `int?` |
| LabelledStockId | `int?` |
| SampleWt | `string` |
| Length | `string` |
| MakingCharges | `string` |
| ScrewType | `string` |
| OrederId | `int?` |
| BalanceGold | `string` |
| ConvertAmt | `string` |
| Pieces | `string` |
| StoneWt | `string` |
| DesignId | `int?` |
| PacketId | `int?` |
| MakingFixed | `string` |
| TypesOdColors | `string` |
| DeliverDate | `DateTime?` |
| OrderDate | `DateTime?` |
| PurityName | `string` |
| BranchName | `string` |
| Exhibition | `string` |
| OrderNo | `string` |
| VendorId | `int?` |
| DueDate | `string` |
| Remark | `string` |
| Status | `string` |
| TIDNumber | `string` |
| RFIDCode | `string` |
| ItemOrderNo | `string` |
| IsHallmark | `bool?` |
| HallmarkStatus | `string` |
| IssueDate | `DateTime?` |
| VendorReceivedDate | `DateTime?` |
| DeliveredStatus | `bool?` |
| InvoiceId | `int?` |
| InvoiceNo | `string` |
| VendorName | `string` |
| CancelledOrder | `bool` |
| CancelledDate | `DateTime?` |
| SaleEmpName | `string` |
| ManufacturingStatus | `string` |
| URDNo | `string` |
| UrdAmt | `string` |

Relations: CustomOrder : tblOrderCustoms

### `tblCustomQuotation`

Entity `tblCustomQuotation`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomQuotation.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| QuotationNo | `string` |
| Date | `DateTime` |
| ClientCode | `string` |
| CustomerName | `string` |
| MobileNo | `string` |
| FineGold | `string` |
| AdvanceAmt | `string` |
| BalanceAmt | `string` |
| CustomerId | `int` |
| TotalAmount | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GST | `string` |
| ReceivedAmount | `string` |
| QuotationStatus | `string` |
| Visibility | `string` |
| MRP | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| CategoryId | `int` |
| DeliveryAddress | `string` |
| BillType | `string` |
| UrdPurchaseAmt | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| SaleType | `string` |
| QuotationDate | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| QuotationCount | `string` |
| TotalNetAmount | `string` |
| TotalGSTAmount | `string` |
| TotalPurchaseAmount | `string` |
| PurchaseStatus | `string` |
| GSTApplied | `string` |
| Discount | `string` |
| TotalBalanceMetal | `string` |
| BalanceAmount | `string` |
| TotalFineMetal | `string` |
| CourierCharge | `string` |
| TDS | `string` |
| AdditionTaxApplied | `string` |
| FineSilver | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `tblOrder`

Entity `tblOrder`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrder.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| Price | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GovTax | `string` |
| ReceivedAmount | `string` |
| OrderStatus | `string` |
| OnlineStatus | `string` |
| MRP | `string` |
| Rate | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| CategoryName | `string` |
| InvoiceNo | `string` |
| DeliveryAddress | `string` |
| Count | `string` |
| HUIDCode | `string` |
| BillType | `string` |
| PurchaseAmt | `string` |
| AmountDeduction | `string` |
| PurchaseProductId | `int` |
| PurchaseProductName | `string` |
| PurchaseProductNetWt | `string` |
| PurchaseProductAmount | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BlanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| SaleType | `string` |
| InvoiceData | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |

### `tblOrderCustom`

Entity `tblOrderCustom`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderCustom.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| Category | `string` |
| Product | `string` |
| Design | `string` |
| Purity | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| NetWt | `string` |
| Size | `string` |
| Length | `string` |
| Quantity | `string` |
| Rate | `string` |
| Making | `string` |
| FixedMaking | `string` |
| FixedWt | `string` |
| MakingPercent | `string` |
| DiamondPieces | `string` |
| DiamondAmount | `string` |
| StoneAmt | `string` |
| ScrewType | `string` |
| Polish | `string` |
| Rhodium | `string` |
| SampleWt | `string` |
| Remarks | `string` |
| ClientCode | `string` |
| BillType | `string` |
| OrderNo | `string` |
| FinancialYear | `string` |
| OrderCount | `string` |

### `tblOrderCustoms`

Entity `tblOrderCustoms`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderCustoms.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CustomerId | `int?` |
| TotalAmount | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GST | `string` |
| OrderStatus | `string` |
| MRP | `string` |
| TDS | `string` |
| PurchaseStatus | `string` |
| GSTApplied | `string` |
| Discount | `string` |
| TotalNetAmount | `string` |
| TotalGSTAmount | `string` |
| TotalPurchaseAmount | `string` |
| ReceivedAmount | `string` |
| TotalBalanceMetal | `string` |
| BalanceAmount | `string` |
| TotalFineMetal | `string` |
| CourierCharge | `string` |
| SaleType | `string` |
| OrderDate | `DateTime` |
| OrderCount | `string` |
| AdditionTaxApplied | `string` |
| CategoryId | `int?` |
| OrderNo | `string` |
| URDNo | `string` |
| DeliveryAddress | `string` |
| BillType | `string` |
| UrdPurchaseAmt | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BalanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| FineSilver | `string` |
| FineGold | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| PaidMetal | `string` |
| PaidAmount | `string` |
| TotalAdvanceAmt | `string` |
| TaxableAmount | `string` |
| Category | `string` |
| TDSAmount | `string` |
| Remark | `string` |
| VendorId | `int?` |
| SaleEmployeeId | `int?` |
| UrdGrossWt | `string` |
| UrdQuantity | `string` |
| UrdNetWt | `string` |
| UrdStoneWt | `string` |
| UrdWt | `string` |
| UrdAmt | `string` |
| BranchId | `int?` |
| gstCheckboxConfirm | `string` |
| GstDiscount | `string` |
| CounterId | `int?` |
| EmployeeId | `int?` |
| IssueDate | `DateTime?` |
| VendorReceivedDate | `DateTime?` |
| DeliveredStatus | `bool?` |
| CancelledOrder | `bool` |
| CancelledDate | `DateTime?` |
| VendorName | `string` |
| IsHallmark | `bool?` |
| RfidCode | `string` |
| TidNumber | `string` |

### `tblOrderDiamondDetails`

Entity `tblOrderDiamondDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderDiamondDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderItemId | `int?` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondSellRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondSellAmount | `string` |
| DiamondPurchaseAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| CustomOrderId | `int` |
| LabelledStockId | `int?` |
| CompanyId | `int?` |
| CounterId | `int?` |
| BranchId | `int?` |
| EmployeeId | `int?` |
| DiamondMargin | `string` |
| TotalDiamondWeight | `string` |
| DiamondStatus | `string` |
| CustomerId | `int?` |
| VendorId | `int?` |
| ReturnDiamondWeight | `string` |
| ReturnDiamondPieces | `string` |
| ReturnAmount | `string` |
| ReturnStatus | `bool?` |
| DiamondSieve | `string` |
| Status | `string` |
| OrderNo | `string` |
| TransactionType | `string` |
| BulkOrderId | `int?` |
| BulkOrderNo | `string` |
| CustomerName | `string` |
| VendorName | `string` |

Relations: OrderItem : tblCustomOrderDetails

### `tblOrderIssue`

Entity `tblOrderIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderNo | `string` |
| OrderId | `int?` |
| ClientCode | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| BranchId | `int?` |
| DueDate | `DateTime?` |
| TotalGrossWt | `string` |
| TotalStoneWt | `string` |
| TotalDiamondWeight | `string` |
| TotalNetWt | `string` |
| TotalStonePieces | `string` |
| TotalDiamondPieces | `string` |
| TotalStoneAmount | `string` |
| TotalDiamondAmount | `string` |
| TotalLabourCharges | `string` |
| TotalOtherCharges | `string` |
| TotalKundanWt | `string` |
| TotalAmount | `string` |
| OrderStatus | `string` |

### `tblOrderIssueItem`

Entity `tblOrderIssueItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderIssueItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderIssueId | `int` |
| OrderNo | `string` |
| OrderId | `int?` |
| OrderItemId | `int?` |
| DueDate | `DateTime?` |
| SKUID | `int?` |
| SKUCode | `string` |
| CategoryId | `int?` |
| CategoryName | `string` |
| ProductId | `int?` |
| ProductName | `string` |
| PurityId | `int?` |
| PurityName | `string` |
| DesignId | `int?` |
| DesignName | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| StonePieces | `string` |
| DiamondWeight | `string` |
| DiamondPieces | `string` |
| NetWt | `string` |
| FinePercent | `string` |
| WastagePercent | `string` |
| FinePlusWastageWt | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| LabourCharges | `string` |
| OtherCharges | `string` |
| KundanWt | `string` |
| MakingPerGram | `string` |
| TotalMakingAmount | `string` |
| ClientCode | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| BranchId | `int?` |
| IsHallmark | `bool` |
| OrderStatus | `string` |
| OrderDate | `DateTime?` |
| Pieces | `int?` |
| Remark | `string` |
| DeliveryDate | `DateTime?` |
| CustomerName | `string` |
| Quantity | `int?` |
| Images | `string` |

### `tblOrderItem`

Entity `tblOrderItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MRP | `string` |
| CategoryName | `string` |
| OrderStatus | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| OrderId | `int` |
| ProductId | `int` |
| CustomerId | `int` |
| Rate | `string` |
| MakingCharge | `string` |
| Purity | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| WastageWt | `string` |
| BillType | `string` |
| PurProductNetWt | `string` |
| PurProductGrossWt | `string` |
| PurProductAmt | `string` |
| PurProductId | `string` |
| UnlProductNetWt | `string` |
| UnlProductGrossWt | `string` |
| UnlProductAmt | `string` |
| UnlProductId | `string` |
| FinePercentage | `string` |
| PurchaseInvoiceNo | `string` |
| HallmarkAmt | `string` |
| HallmarkNO | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |

### `tblOrderReceive`

Entity `tblOrderReceive`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderReceive.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderNo | `string` |
| OrderId | `int?` |
| ClientCode | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| BranchId | `int?` |
| TotalGrossWt | `string` |
| TotalStoneWt | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalNetWt | `string` |
| TotalStoneAmount | `string` |
| TotalDiamondAmount | `string` |
| TotalLabourCharges | `string` |
| TotalOtherCharges | `string` |
| TotalKundanWt | `string` |
| TotalAmount | `string` |
| IsTax | `bool?` |
| IsTDS | `bool?` |
| TaxPercent | `decimal?` |
| TDSPercent | `decimal?` |

### `tblOrderReceiveItem`

Entity `tblOrderReceiveItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderReceiveItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderRecieveId | `int` |
| OrderNo | `string` |
| OrderId | `int?` |
| BranchId | `int?` |
| OrderItemId | `int?` |
| SKUID | `int?` |
| SKUCode | `string` |
| CategoryId | `int?` |
| CategoryName | `string` |
| ProductId | `int?` |
| ProductName | `string` |
| PurityId | `int?` |
| PurityName | `string` |
| DesignId | `int?` |
| DesignName | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| StonePieces | `string` |
| DiamondWeight | `string` |
| DiamondPieces | `string` |
| NetWt | `string` |
| FinePercent | `string` |
| WastagePercent | `string` |
| FinePlusWastageWt | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| LabourCharges | `string` |
| OtherCharges | `string` |
| KundanWt | `string` |
| MakingPerGram | `string` |
| TotalMakingAmount | `string` |
| ClientCode | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| IsHallmark | `bool?` |
| TotalItemAmount | `decimal?` |
| RatePerGm | `decimal?` |
| IsRateCut | `bool?` |
| IsLabelled | `bool?` |
| Pieces | `int?` |
| Quantity | `int?` |

### `tblOrderStoneDetails`

Entity `tblOrderStoneDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOrderStoneDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OrderItemId | `int?` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| LabelledStockId | `int?` |
| CustomOrderId | `int` |
| CompanyId | `int?` |
| CounterId | `int?` |
| BranchId | `int?` |
| EmployeeId | `int?` |
| StoneLessPercent | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneRatePerPiece | `string` |
| StoneRateKarate | `string` |
| StoneStatus | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneId | `int?` |
| Status | `string` |
| OrderNo | `string` |
| BulkOrderNo | `string` |
| BulkOrderId | `int?` |
| TransactionType | `string` |
| ReturnStoneWeight | `string` |
| ReturnStonePieces | `string` |
| ReturnAmount | `string` |
| StoneShapeName | `string` |
| StoneColorName | `string` |
| StoneSizeName | `string` |
| ReturnStatus | `bool?` |
| CustomerName | `string` |
| VendorName | `string` |

Relations: OrderItem : tblCustomOrderDetails

### `tblQuotation`

Entity `tblQuotation`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblQuotation.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| TotalAmount | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GST | `string` |
| ReceivedAmount | `string` |
| QuotationStatus | `string` |
| Visibility | `string` |
| MRP | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| CategoryId | `int` |
| QuotationNo | `string` |
| DeliveryAddress | `string` |
| BillType | `string` |
| UrdPurchaseAmt | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BalanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| SaleType | `string` |
| QuotationDate | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| ClientCode | `string` |
| QuotationCount | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `tblQuotationDetails`

Entity `tblQuotationDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblQuotationDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MRP | `string` |
| CategoryName | `string` |
| QuotationStatus | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| ProductId | `int` |
| CustomerId | `int` |
| MetalRate | `string` |
| MakingCharg | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| PackingWeight | `string` |
| MetalAmount | `string` |
| OldGoldPurchase | `bool?` |
| RatePerGram | `string` |
| Amount | `string` |
| BillType | `string` |
| PurProductNetWt | `string` |
| PurProductGrossWt | `string` |
| PurProductAmt | `string` |
| PurProductId | `int` |
| UnlProductNetWt | `string` |
| UnlProductGrossWt | `string` |
| UnlProductAmt | `string` |
| UnlProductId | `int` |
| FinePercentage | `string` |
| PurchaseInvoiceNo | `string` |
| HallmarkAmount | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| CategoryId | `int` |
| PurityId | `int` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| SKUId | `int` |
| SKU | `string` |
| FineWastageWt | `string` |
| TotalItemAmount | `string` |
| ClientCode | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| MetalName | `string` |
| NetAmount | `string` |
| GSTAmount | `string` |
| TotalAmount | `string` |
| Purity | `string` |
| DesignName | `string` |
| CompanyId | `int` |
| BranchId | `int` |
| CounterId | `int` |
| EmployeeId | `int` |
| LabelledStockId | `int` |
| FineSilver | `string` |
| FineGold | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| ConvertAmt | `string` |
| Pieces | `string` |
| Image | `string` |
| StoneLessPercent | `string` |
| DesignId | `int` |
| PacketId | `int` |
| Quotationid | `int` |

### `tblQuotationDiamondDetails`

Entity `tblQuotationDiamondDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblQuotationDiamondDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondSellRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondSellAmount | `string` |
| DiamondPurchaseAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| Quotationid | `int` |
| LabelledStockId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| DiamondMargin | `string` |
| TotalDiamondWeight | `string` |
| DiamondStatus | `string` |
| CustomerId | `int?` |
| VendorId | `int?` |
| CustVendDiamondId | `int?` |
| DiamondSieve | `string` |
| Status | `string` |
| QuotationNo | `string` |

### `tblQuotationItem`

Entity `tblQuotationItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblQuotationItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MRP | `string` |
| CategoryName | `string` |
| QuotationStatus | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| ProductId | `int` |
| CustomerId | `int` |
| Rate | `string` |
| MakingCharg | `string` |
| Purity | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| WastageWt | `string` |
| BillType | `string` |
| PurProductNetWt | `string` |
| PurProductGrossWt | `string` |
| PurProductAmt | `string` |
| PurProductId | `int` |
| UnlProductNetWt | `string` |
| UnlProductGrossWt | `string` |
| UnlProductAmt | `string` |
| UnlProductId | `int` |
| FinePercentage | `string` |
| PurchaseQuotationNo | `string` |
| HallmarkAmt | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| ClientCode | `string` |
| QuotationId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `tblQuotationStoneDetails`

Entity `tblQuotationStoneDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblQuotationStoneDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| LabelledStockId | `int` |
| Quotationid | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| StoneLessPercent | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneRatePerPiece | `string` |
| StoneRateKarate | `string` |
| StoneStatus | `string` |
| VendorId | `int?` |
| CustomerId | `int?` |
| CustVendStoneId | `int?` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneId | `int?` |
| Status | `string` |
| QuotationNo | `string` |

---

## Payments and messaging integrations

Square payments, generic payment-gateway config, WhatsApp via WATI, and the WhatsApp service settings.

### `tblPaymentGatewayConfig`

Entity `tblPaymentGatewayConfig`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPaymentGatewayConfig.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| GatewayType | `string` |
| Environment | `string` |
| AccessToken | `string` |
| ApplicationId | `string` |
| SecretKey | `string` |
| PublishableKey | `string` |
| LocationId | `string` |
| DeviceId | `string` |
| WebhookSignatureKey | `string` |
| Currency | `string` |
| IsActive | `bool` |

### `tblSquareConfig`

Entity `tblSquareConfig`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSquareConfig.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| Environment | `string` |
| AccessToken | `string` |
| ApplicationId | `string` |
| LocationId | `string` |
| DeviceId | `string` |
| DeviceName | `string` |
| IsActive | `bool` |

### `tblSquareImportedSale`

Entity `tblSquareImportedSale`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSquareImportedSale.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| SquareOrderId | `string` |
| SquareInvoiceId | `string` |
| SparkleInvoiceId | `int?` |
| SparkleInvoiceNo | `string` |
| ImportedOn | `DateTime` |

### `tblSquarePaymentLink`

Entity `tblSquarePaymentLink`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSquarePaymentLink.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| OrderId | `int` |
| InvoiceId | `int` |
| Amount | `decimal` |
| Currency | `string` |
| PaymentLinkId | `string` |
| PaymentLinkUrl | `string` |
| SquareOrderId | `string` |
| SquarePaymentId | `string` |
| Status | `string` |
| ReferenceId | `string` |
| CustomerName | `string` |
| CustomerMobile | `string` |
| SendChannel | `string` |
| SendStatus | `string` |
| RawResponse | `string` |
| RawWebhook | `string` |
| PaymentConformation | `string` |

### `tblSquarePaymentLog`

Entity `tblSquarePaymentLog`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSquarePaymentLog.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| InvoiceId | `int` |
| SquareCheckoutId | `string` |
| SquarePaymentId | `string` |
| SquareDeviceId | `string` |
| Amount | `decimal` |
| Currency | `string` |
| Status | `string` |
| ReferenceId | `string` |
| RawResponse | `string` |
| RawWebhook | `string` |
| PaymentConformation | `string` |

### `tblWATIClientTemplates`

Entity `tblWATIClientTemplates`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblWATIClientTemplates.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateDisplayName | `string` |
| Language | `string` |
| ParametersJson | `string` |
| IsActive | `bool` |

### `tblWATISetting`

Entity `tblWATISetting`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblWATISetting.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| WatiBaseUrl | `string` |
| WatiToken | `string` |
| WatiTenantId | `string` |
| WatiRegisteredNumber | `string` |

### `tblWhatsAppService`

Entity `tblWhatsAppService`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblWhatsAppService.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserId | `int` |
| UserName | `string` |
| BranchId | `int?` |
| BranchName | `string` |
| WhatsAppApiUrl | `string` |
| AppKey | `string` |
| AuthKey | `string` |
| TemplateId | `string` |
| Language | `string` |
| MobileTo | `string` |
| MobileNumber | `string` |
| FileUrl | `string` |
| VariableKey1 | `string` |
| VariableKey2 | `string` |
| VariableKey3 | `string` |
| VariableKey4 | `string` |
| VariableKey5 | `string` |
| VariableKey6 | `string` |
| Button1Type | `string` |
| Button1Value | `string` |
| Button2Type | `string` |
| Button2Value | `string` |
| CreatedBy | `string` |
| UpdatedBy | `string` |

---

## Print, label, and export templates

JSON print layouts for invoice, purchase, quotation, order, credit note, debit note, and repair, plus barcode or PRN label templates and Excel export column sets.

### `tblCreditNotePrintTemplate`

Entity `tblCreditNotePrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCreditNotePrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| Description | `string` |
| IsDefault | `bool` |
| IsActive | `bool` |
| PageJson | `string` |
| ElementsJson | `string` |
| Version | `string` |
| BranchId | `int?` |
| CategoryId | `int?` |

### `tblCustomOrderPrintTemplate`

Entity `tblCustomOrderPrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomOrderPrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| Description | `string` |
| IsDefault | `bool` |
| IsActive | `bool` |
| PageJson | `string` |
| ElementsJson | `string` |
| Version | `string` |
| BranchId | `int?` |
| CategoryId | `int?` |

### `tblDebitNotePrintTemplate`

Entity `tblDebitNotePrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDebitNotePrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| Description | `string` |
| IsDefault | `bool` |
| IsActive | `bool` |
| PageJson | `string` |
| ElementsJson | `string` |
| Version | `string` |
| BranchId | `int?` |
| CategoryId | `int?` |

### `tblDynamicColumnSelection`

Entity `tblDynamicColumnSelection`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDynamicColumnSelection.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserId | `int` |
| PageName | `string` |
| ColumnsJson | `string` |

### `tblExcelExportTemplate`

Entity `tblExcelExportTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblExcelExportTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| FieldsJson | `string` |
| IsDefault | `bool` |
| UserId | `int` |

### `tblLabelTemplate`

Entity `tblLabelTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLabelTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryId | `int` |
| ProductId | `int` |
| SaveOption | `string` |
| TemplateName | `string` |
| Version | `string` |
| Layout | `string` |
| BindingKeys | `string` |
| Images | `string` |
| ClientCode | `string` |

### `tblPrintTemplate`

Entity `tblPrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryId | `int` |
| PrintType | `PrintType` |
| HeaderImage | `string` |
| Layout | `string` |
| TemplateName | `string` |
| Version | `string` |
| DefaultKey | `string` |
| IsDefault | `bool` |

### `tblPrnLabelFieldMap`

Entity `tblPrnLabelFieldMap`. Source: `DataTransferObject\Models\tblPrnLabelTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| TemplateId | `int` |
| ClientCode | `string` |
| Placeholder | `string` |
| StockField | `string` |
| Transform | `string` |
| StatusType | `bool` |
| CreatedOn | `DateTime` |

### `tblPrnLabelTemplate`

Entity `tblPrnLabelTemplate`. Source: `DataTransferObject\Models\tblPrnLabelTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| TemplateName | `string` |
| PrnBody | `string` |
| PrnBodyBase64 | `string` |
| IsDefault | `bool` |
| StatusType | `bool` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |

### `tblPurchasePrintTemplate`

Entity `tblPurchasePrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPurchasePrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| Description | `string` |
| IsDefault | `bool` |
| IsActive | `bool` |
| PageJson | `string` |
| ElementsJson | `string` |
| Version | `string` |
| BranchId | `int?` |
| CategoryId | `int?` |

### `tblQuotationPrintTemplate`

Entity `tblQuotationPrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblQuotationPrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| Description | `string` |
| IsDefault | `bool` |
| IsActive | `bool` |
| PageJson | `string` |
| ElementsJson | `string` |
| Version | `string` |
| BranchId | `int?` |
| CategoryId | `int?` |

### `tblRepairPrintTemplate`

Entity `tblRepairPrintTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRepairPrintTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| Description | `string` |
| IsDefault | `bool` |
| IsActive | `bool` |
| PageJson | `string` |
| ElementsJson | `string` |
| Version | `string` |
| BranchId | `int?` |
| CategoryId | `int?` |

### `tblTemplates`

Entity `tblTemplates`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblTemplates.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TemplateName | `string` |
| TemplateData | `string` |
| ClientCode | `string` |

---

## Product, SKU, and rate masters

Catalog: category, collection, design, product, purity, SKU, packet, box, occasion, daily metal rate, tax, making charges, and diamond or stone attribute masters. SKU diamond and stone rows describe what a design should contain.

### `SKUDiamondDetails`

Entity `SKUDiamondDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\SKUDiamondDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondAmount | `string` |
| DiamondPurchaseAmt | `string` |
| Description | `string` |
| ClientCode | `string` |
| SKUId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| Sleve | `string` |

### `SKUStoneDetails`

Entity `SKUStoneDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\SKUStoneDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| SKUStoneMainId | `int` |
| StoneMasterId | `int` |
| SKUId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| Status | `string` |

### `tblBankMaster`

Entity `tblBankMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblBankMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BankName | `string` |
| AccountName | `string` |
| BankAccountNo | `string` |
| BranchName | `string` |
| MobileNumber | `string` |
| AccountType | `string` |
| BranchAddress | `string` |
| IfscCode | `string` |
| ClientCode | `string` |

### `tblBox`

Entity `tblBox`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblBox.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryId | `int` |
| BoxName | `string` |
| EmptyWeight | `string` |
| ProductId | `int` |
| CompanyId | `int` |
| BranchId | `int` |
| Description | `string` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| RFIDCode | `string` |
| HexCode | `string` |
| TIDNumber | `string` |
| TaggedOn | `DateTime?` |
| LastScannedOn | `DateTime?` |
| IsRfidTagged | `bool` |

### `tblBoxContent`

Entity `tblBoxContent`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblBoxContent.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BoxId | `int` |
| LabelledStockId | `int` |
| ItemCode | `string` |
| ProductHexCode | `string` |
| ProductRfidCode | `string` |
| ProductTidNumber | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| AddedOn | `DateTime` |
| AddedBy | `string` |
| RemovedOn | `DateTime?` |
| Status | `string` |
| ClientCode | `string` |

### `tblCategory`

Entity `tblCategory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCategory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryName | `string` |
| Description | `string` |
| ShortName | `string` |
| ParentCategory | `string` |
| Slug | `string` |
| Status | `string` |
| ClientCode | `string` |
| HSNCode | `string` |
| EmployeeCode | `string` |
| DeclaredOpeningNetWt | `string` |
| DeclaredOpeningAmount | `string` |
| OpeningGrossWt | `string` |
| OpeningNetWt | `string` |
| OpeningFineWt | `string` |
| PurchaseGrossWt | `string` |
| PurchaseNetWt | `string` |
| PurchaseFineWt | `string` |
| SaleGrossWt | `string` |
| SaleNetWt | `string` |
| SaleFineWt | `string` |
| ClosingGrossWt | `string` |
| ClosingNetWt | `string` |
| ClosingFineWt | `string` |
| DeclaredClosingNetWt | `string` |
| DeclaredClosingAmount | `string` |
| FinancialYear | `string` |
| SequenceId | `int?` |
| IsDiamond | `bool?` |

### `tblCollection`

Entity `tblCollection`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCollection.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CollectionName | `string` |
| CompanyId | `int` |
| BranchId | `int` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| Description | `string` |
| Slug | `string` |

### `tblCountry`

Entity `tblCountry`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCountry.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CountryName | `string` |
| ClientCode | `string` |

### `tblDailyRate`

Entity `tblDailyRate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDailyRate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| EmployeeCode | `string` |
| ClientCode | `string` |
| PurityName | `string` |
| CategoryName | `string` |
| FinePercentage | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| Rate | `string` |
| UpdatedDate | `string` |

### `tblDesign`

Entity `tblDesign`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDesign.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignName | `string` |
| Description | `string` |
| Slug | `string` |
| LabelCode | `string` |
| Status | `string` |
| ClientCode | `string` |
| MinQuantity | `string` |
| MinWeight | `string` |
| EmployeeCode | `string` |

### `tblDiamondAttributes`

Entity `tblDiamondAttributes`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondAttributes.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondAttribute | `string` |
| DiamondValue | `string` |
| DiamondShortName | `string` |
| DiamondShape | `string` |
| DiamondGFrom | `string` |
| DiamondGTo | `string` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| EmployeeId | `int` |
| CounterId | `int` |

### `tblDiamondDetails`

Entity `tblDiamondDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LabelledStockId | `int` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondSellRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondSellAmount | `string` |
| DiamondPurchaseAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| DiamondMargin | `string` |
| TotalDiamondWeight | `string` |
| DiamondSleve | `string` |
| DiamondDeduct | `string` |
| DiamondRate | `string` |
| DiamondAmount | `string` |
| DiamondPacket | `string` |
| DiamondBox | `string` |
| DiamondDescription | `string` |
| DiamondSettingType | `string` |

Relations: LabelledStock : tblLabelledStock

### `tblDiamondMaster`

Entity `tblDiamondMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondAmount | `string` |
| DiaPurchaseAmt | `string` |
| Description | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| DiamondMargin | `string` |
| TotalDiamondWeight | `string` |
| DiamondCategory | `string` |

### `tblDiamondRateTemplate`

Entity `tblDiamondRateTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondRateTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondType | `string` |
| Shape | `string` |
| ClarityFrom | `string` |
| ClarityTo | `string` |
| ColorFrom | `string` |
| ColorTo | `string` |
| WeightFrom | `decimal?` |
| WeightTo | `decimal?` |
| P1Rate | `decimal?` |
| P2Rate | `decimal?` |
| P3Rate | `decimal?` |
| P4Rate | `decimal?` |
| P5Rate | `decimal?` |
| P6Rate | `decimal?` |
| P7Rate | `decimal?` |
| P8Rate | `decimal?` |
| P9Rate | `decimal?` |
| P10Rate | `decimal?` |
| S1Rate | `decimal?` |
| S2Rate | `decimal?` |
| S3Rate | `decimal?` |
| S4Rate | `decimal?` |
| S5Rate | `decimal?` |
| S6Rate | `decimal?` |
| S7Rate | `decimal?` |
| S8Rate | `decimal?` |
| S9Rate | `decimal?` |
| S10Rate | `decimal?` |
| ClientCode | `string` |
| CompanyId | `int?` |
| CounterId | `int?` |
| BranchId | `int?` |
| EmployeeId | `int?` |

### `tblDiamondSizeWeightRate`

Entity `tblDiamondSizeWeightRate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondSizeWeightRate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| EmployeeId | `int` |
| CounterId | `int` |
| DiamondMargin | `string` |
| Sleve | `string?` |
| DiamondShape | `int?` |
| DiamondClarity | `string?` |
| DiamondColor | `string?` |
| DiamondCut | `string?` |
| SettingType | `string?` |
| DiamondSizeWeightRateTemplateId | `int?` |
| DiamondName | `string?` |
| DiamondNameId | `int?` |
| DiamondShapeId | `int?` |
| DiamondClarityId | `int?` |
| DiamondColorId | `int?` |
| DiamondCutId | `int?` |
| SettingTypeId | `int?` |
| SieveGroup | `string?` |
| SieveGroupId | `int?` |
| SizeGroupId | `int?` |
| SizeGroup | `string?` |
| WeightGroup | `string?` |
| WegihtGroupId | `int?` |
| DiamondRate | `string?` |
| DiamondShapeName | `string?` |

### `tblDiamondSizeWeightRateTemplate`

Entity `tblDiamondSizeWeightRateTemplate`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondSizeWeightRateTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TemplateName | `string` |

### `tblLabelGroup`

Entity `tblLabelGroup`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLabelGroup.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| GroupName | `string` |
| BranchId | `int?` |
| ClientCode | `string` |

### `tblLedgerTypes`

Entity `tblLedgerTypes`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLedgerTypes.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| Status | `string` |
| FinancialYear | `string` |
| TaxMasterId | `int` |
| MemberId | `int` |
| LedgerType | `string` |
| CrDr | `string` |
| SubGroup | `string` |
| PrimaryGroup | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |

### `tblLedgerTypesDetails`

Entity `tblLedgerTypesDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLedgerTypesDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| FinancialYear | `string` |
| TaxMasterId | `int` |
| GstType | `string` |
| GstAmount | `string` |
| GstPercent | `string` |
| InvoiceNo | `string` |
| Source | `string` |
| GoldWeight | `string` |
| SilverWeight | `string` |
| StoneWeight | `string` |
| DiamondWeight | `string` |
| OtherMetalWeight | `string` |
| SourceNo | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |

### `tblMakingMaster`

Entity `tblMakingMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblMakingMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CategoryId | `int` |
| CategoryName | `string` |
| SkuId | `int` |
| SkuName | `string` |
| MakingCode | `string` |
| MakingPercentage | `decimal` |
| MakingPerGram | `decimal` |
| FixedMakingAmount | `decimal` |
| FixWastage | `decimal` |
| Status | `int` |
| ProductsJson | `string` |
| DesignsJson | `string` |
| PuritiesJson | `string` |

### `tblOccassion`

Entity `tblOccassion`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblOccassion.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| OccassionName | `string` |
| CompanyId | `int` |
| BranchId | `int` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| Description | `string` |
| Slug | `string` |
| FromDate | `string` |
| ToDate | `string` |

### `tblPacketMaster`

Entity `tblPacketMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPacketMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SKUId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| BoxId | `int?` |
| PacketName | `string` |
| EmptyWeight | `string` |
| Status | `string` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| EmployeeId | `int` |
| Description | `string` |
| BoxName | `string` |

### `tblProducts`

Entity `tblProducts`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblProducts.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryId | `int` |
| ProductName | `string` |
| ShortName | `string` |
| Description | `string` |
| Slug | `string` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| DeclaredOpeningNetWt | `string` |
| DeclaredOpeningAmount | `string` |
| OpeningGrossWt | `string` |
| OpeningNetWt | `string` |
| OpeningFineWt | `string` |
| StockInGrossWt | `string` |
| StockInNetWt | `string` |
| StockInFineWt | `string` |
| SaleGrossWt | `string` |
| SaleNetWt | `string` |
| SaleFineWt | `string` |
| ClosingGrossWt | `string` |
| ClosingNetWt | `string` |
| ClosingFineWt | `string` |
| DeclaredClosingNetWt | `string` |
| DeclaredClosingAmount | `string` |
| FinancialYear | `string` |
| Clarity | `string` |
| Shape | `string` |
| Color | `string` |
| ClarityName | `string` |
| ShapeName | `string` |
| ColorName | `string` |
| DiamondType | `string` |
| StoneWeightType | `string` |
| StonePieces | `string` |
| StoneWeight | `string` |
| StoneRate | `string` |
| StoneRatePerPiece | `string` |
| StoneAmount | `string` |
| StoneSettingType | `string` |
| StoneStatusType | `string` |
| Size | `string` |
| SizeName | `string` |
| ProductType | `string` |
| HSNCode | `string` |

### `tblPurity`

Entity `tblPurity`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPurity.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PurityName | `string` |
| CategoryId | `int` |
| ShortName | `string` |
| Description | `string` |
| FinePercentage | `string` |
| TodaysRate | `string` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeCode | `string` |

### `tblSKU`

Entity `tblSKU`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSKU.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StockKeepingUnit | `string` |
| EmployeeId | `int` |
| SketchNo | `string` |
| Description | `string` |
| ProductRemark | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| PurityId | `int` |
| Colour | `string` |
| Size | `string` |
| HSNCode | `string` |
| MetalName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| CollectionName | `string` |
| OccassionName | `string` |
| Gender | `string` |
| MRP | `string` |
| Images | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MakingFixedWastage | `string` |
| MakingPercentage | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| Featured | `string` |
| Pieces | `string` |
| HallmarkAmount | `string` |
| HUIDCode | `string` |
| BoxId | `string` |
| Quantity | `string` |
| BlackBeads | `string` |
| Height | `string` |
| Width | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| MetalRate | `string` |
| PurchaseCost | `string` |
| Margin | `string` |
| BranchName | `string` |
| BoxName | `string` |
| EstimatedDays | `string` |
| OfferPrice | `string` |
| Ranking | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| Status | `string` |
| ClientCode | `string` |
| VendorId | `int` |
| MinQuantity | `string` |
| MinWeight | `string` |
| WeightCategories | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| OtherWeight | `string` |
| PouchWeight | `string` |
| StoneLessPercent | `string` |
| ClipWeight | `string` |
| CollectionId | `int` |
| CollectionNameSKU | `string` |
| MainImageUrl | `string` |
| MainSKUImageId | `int?` |
| MakingCode | `string` |
| MakingId | `int?` |

### `tblSKUImages`

Entity `tblSKUImages`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSKUImages.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SKUId | `int` |
| ImageUrl | `string` |

### `tblSKUStoneItem`

Entity `tblSKUStoneItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSKUStoneItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| SKUStoneMainId | `int` |
| StoneMasterId | `int` |
| SKUId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| Status | `string` |
| StoneLessPercent | `string` |

### `tblSKUStoneMain`

Entity `tblSKUStoneMain`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSKUStoneMain.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneMainName | `string` |
| StoneMainWeight | `string` |
| StoneMainPieces | `string` |
| StoneMainRate | `string` |
| StoneMainAmount | `string` |
| StoneMainDescription | `string` |
| SKUId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| ClientCode | `string` |
| EmployeeId | `int` |

### `tblSKUVendor`

Entity `tblSKUVendor`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblSKUVendor.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SKUId | `int` |
| VendorId | `int` |
| ClientCode | `string` |
| VendorName | `string` |
| BranchId | `int` |
| CompanyId | `int` |
| EmployeeId | `int` |

### `tblState`

Entity `tblState`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblState.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CountryId | `int` |
| StateName | `string` |
| ClientCode | `string` |

### `tblStoneAttributes`

Entity `tblStoneAttributes`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStoneAttributes.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneAttribute | `string` |
| StoneValue | `string` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| EmployeeId | `int` |
| CounterId | `int` |
| StoneShape | `string` |
| StoneGFrom | `string` |
| StoneGTo | `string` |

### `tblStoneDetails`

Entity `tblStoneDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStoneDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LabelledStockId | `int` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| StoneLessPercent | `string` |
| StoneStatusType | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneRatePerPiece | `string` |
| StoneRateKarate | `string` |
| StoneDeduct | `string` |
| StoneWeightType | `string` |

Relations: LabelledStock : tblLabelledStock

### `tblStoneMaster`

Entity `tblStoneMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStoneMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| StoneLessPercent | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneCategory | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneStatusType | `string` |
| StoneRatePerPiece | `string` |
| StoneWeightType | `string` |
| StoneRateKarate | `string` |
| StoneShapeName | `string` |
| StoneColorName | `string` |
| StoneSizeName | `string` |

### `tblTaxMaster`

Entity `tblTaxMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblTaxMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TaxName | `string` |
| Rate | `string` |
| TaxType | `string` |
| Country | `string` |
| State | `string` |
| Description | `string` |
| ClientCode | `string` |
| CategoryId | `int` |
| FinancialYearFormat | `string` |

### `tblTaxMasterNew`

Entity `tblTaxMasterNew`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblTaxMasterNew.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| Country | `string` |
| State | `string` |
| TaxType | `string` |
| ServiceName | `string` |
| TaxName | `string` |
| HSNCode | `string` |
| SACCode | `string` |
| Category | `string` |
| Rate | `string` |
| FinancialYearStart | `string` |
| FinancialYearEnd | `string` |
| Description | `string` |
| LabourChargesVendor | `string` |
| LabourChargesCustomer | `string` |
| Status | `bool` |
| BranchId | `int` |
| CategoryId | `int` |
| FinancialYearFormat | `string` |

---

## Purchase, lots, and karigar

RD purchase is finished jewellery bought from a vendor. URD purchase is old gold or silver bought from a customer. Lots, lot diamond and stone lines, purchase orders, and karigar in or out are in this module.

### `PurchaseDiamondDetails`

Entity `PurchaseDiamondDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\PurchaseDiamondDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondAmount | `string` |
| DiamondPurchaseAmt | `string` |
| Description | `string` |
| ClientCode | `string` |
| PurchaseItemId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| Packet | `string` |
| Box | `string` |
| DiamondCategory | `string` |
| DiamondBox | `string` |
| DiamondPacket | `string` |
| DiamondSleve | `string` |
| DiamondDescription | `string` |

### `PurchaseLotDiamondDetails`

Entity `PurchaseLotDiamondDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\PurchaseLotDiamondDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondCut | `string` |
| DiamondShape | `string` |
| DiamondSize | `string` |
| Certificate | `string` |
| SettingType | `string` |
| DiamondAmount | `string` |
| DiamondPurchaseAmt | `string` |
| Description | `string` |
| ClientCode | `string` |
| PurchaseLotId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `PurchaseLotStoneDetails`

Entity `PurchaseLotStoneDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\PurchaseLotStoneDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| PurchaseLotId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `PurchaseStoneDetails`

Entity `PurchaseStoneDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\PurchaseStoneDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| RDPurchaseItemId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| Packet | `string` |
| Box | `string` |
| StoneCategory | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneRatePerPiece | `string` |
| StoneWeightType | `string` |
| StoneRateWt | `string` |
| StoneRatePcs | `string` |

### `tblAssignLot`

Entity `tblAssignLot`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblAssignLot.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserId | `int?` |
| Status | `string` |
| Date | `string` |
| GrnBillNo | `int?` |
| VendorName | `string` |
| VendorId | `int?` |
| LotNo | `int?` |
| GrossWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| NetWt | `string` |
| Description | `string` |
| EmployeeId | `int?` |
| EmployeeName | `string` |
| TotalGrWt | `string` |
| TotalQty | `string` |
| AssignedGrWt | `string` |
| AssignedQty | `string` |
| RemGrWt | `string` |
| RemQty | `string` |
| LblGrWt | `string` |
| LblQty | `string` |
| DiffGrWt | `string` |
| DiffNetWt | `string` |
| BranchId | `int?` |
| CompanyId | `int?` |
| CounterId | `int?` |
| PurchaseEntryId | `int?` |
| AssignedBy | `int?` |
| UpdatedBy | `int?` |
| SkusJson | `string` |
| ItemsJson | `string` |

### `tblDiamondPurchase`

Entity `tblDiamondPurchase`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondPurchase.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| Testing | `string` |
| Pieces | `string` |
| PouchWeight | `string` |
| MakingPercentage | `string` |
| MakingFixedWastage | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MetalRate | `string` |
| FinePercent | `string` |
| Quantity | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| WastageWt | `string` |
| FineGoldWt | `string` |
| FineSilverWt | `string` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| FineOtherMetalWt | `string` |
| TotalStoneAmt | `string` |
| TotalItemAmt | `string` |
| FineWt | `string` |
| FineWastageWt | `string` |
| RDPurchaseId | `int` |
| DiamondNameId | `int?` |
| DiamondSleve | `string?` |
| DiamondClarityId | `int?` |
| DiamondColourId | `int?` |
| DiamondShapeId | `int?` |
| DiamondCutId | `int?` |
| DiamondSettingTypeId | `int?` |
| DiamondPacket | `string` |
| DiamondBox | `string` |
| DiamondSleeveId | `int?` |
| DiamondSleeveGroupId | `int?` |
| DiamondSizeId | `int?` |
| DiamondSleeveGroup | `string?` |
| DiamondPacketId | `int?` |
| DiamondBoxId | `int?` |
| CategoryName | `string` |
| ProductName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| Status | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| FinePure | `bool` |
| ClientCode | `string` |
| StockKeepingUnit | `string` |
| ItemCode | `string` |
| AddToUnlabelled | `string` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondAmount | `string` |
| MetalId | `int` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| HallmarkAmt | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| MRP | `string` |
| WastageParcent | `string` |
| VendorId | `int` |
| SKUId | `int` |
| EmployeeId | `int` |
| ConvertAmount | `bool` |
| LotNumber | `string` |
| UnlabelledSilverWeight | `string` |
| UnlabelledGoldWeight | `string` |
| UnlabelledOtherMetalWeight | `string` |
| AssignedGoldWeight | `string` |
| AssignedSilverWeight | `string` |
| AssignedOtherMetalWeight | `string` |
| AssignedDiamondWeight | `string` |
| TaxId | `int` |
| TaxPercentage | `string` |
| AvailableGrossWeight | `string` |
| AvailableNetWeight | `string` |
| AvailableStoneWeight | `string` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| DiamondSize | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| MetalName | `string` |
| TotalDiamondWeight | `decimal?` |
| TotalDiamondAmount | `decimal?` |
| TotalDiamondQty | `decimal?` |
| TotalDiamondRate | `decimal?` |
| PackingWeight | `decimal?` |
| StoneNameId | `string?` |
| StoneShapeId | `int?` |
| StoneShapeName | `string?` |
| StoneColourId | `int?` |
| StoneColourName | `string?` |
| StoneSize | `string?` |
| StoneSizeId | `int?` |
| StoneRateWt | `string?` |
| StoneRatePc | `string?` |
| DiamondStockWeight | `string` |
| DiamondRemainingWeight | `string` |
| DiamondStockPieces | `string` |
| DiamondRemainingPieces | `string` |
| PurchaseItemId | `int?` |
| StockKeepingUnitName | `string` |

### `tblKarigarInDetails`

Entity `tblKarigarInDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblKarigarInDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| KarigarId | `int` |
| KarigarOutNo | `string` |
| OrderId | `int` |
| MetalId | `int` |
| ProductId | `int` |
| PurityId | `int` |
| GrossWt | `string` |
| NetWt | `string` |
| KFineWt | `string` |
| KFinePercnt | `string` |
| KWastagePercentage | `string` |
| KWastgWt | `string` |
| TounchWt | `string` |
| MakingCharges | `string` |
| PendingMetal | `string` |
| KarigarInStatus | `string` |
| BranchId | `int` |
| FinancialYear | `string` |
| CompanyId | `int` |
| LabelStockId | `int` |
| ItemLableCode | `string` |
| Quantity | `string` |
| StoneAmount | `string` |
| MakingPerGm | `string` |
| FixedMaking | `string` |
| FixedWt | `string` |
| TotalItemAmt | `string` |
| StoneWt | `string` |
| MetalRate | `string` |
| KundanWt | `string` |
| KundanAmt | `string` |
| DiaMetalId | `int` |
| DiaMetalAmt | `string` |
| MetalAmount | `string` |
| DiamondAmount | `string` |
| TotalDiamond | `string` |
| DiaRate | `string` |
| DiamondQty | `string` |
| DiaWt | `string` |
| ClientCode | `string` |

### `tblKarigarOutDetails`

Entity `tblKarigarOutDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblKarigarOutDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| KarigarOutNo | `string` |
| AgainstOrderNo | `string` |
| KarigarId | `int` |
| ElementId | `int` |
| SilverFineWt | `string` |
| Purity | `string` |
| Wastage | `string` |
| DiamondWt | `string` |
| TotalDiamond | `string` |
| GoldFineWt | `string` |
| FineWithWastage | `string` |
| Cash | `string` |
| Note | `string` |
| RecievedBy | `string` |
| BalanceGold | `string` |
| BalanceSilver | `string` |
| BalanceCash | `string` |
| KarigarExpectedDate | `string` |
| KarigarOutStatus | `string` |
| CounterId | `int` |
| BranchId | `int` |
| FinancialYear | `string` |
| AssignTo | `string` |
| KarigarName | `string` |
| CompanyId | `int` |
| AgainstOrderId | `int` |
| ClientCode | `string` |

### `tblPurchaseLot`

Entity `tblPurchaseLot`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPurchaseLot.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PacketNumber | `string` |
| VendorId | `int` |
| RDPurchaseId | `int` |
| StockKeepingUnit | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| Status | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondAmount | `string` |
| MetalId | `int` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| AssignedEmployeeId | `string` |
| LotNumber | `string` |
| EmployeeId | `int` |
| RDPurchaseItemId | `int` |
| TaxId | `int` |
| TaxPercentage | `string` |
| AvailableGrossWt | `string` |
| AvailableNetWt | `string` |
| AvailableStoneWt | `string` |

### `tblPurchaseOrder`

Entity `tblPurchaseOrder`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPurchaseOrder.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TotalNetAmount | `string` |
| TotalGSTAmount | `string` |
| TotalAmount | `string` |
| TotalPurchaseAmount | `string` |
| VendorId | `int` |
| OrderType | `string` |
| Remark | `string` |
| BalanceGold | `string` |
| BalanceSilver | `string` |
| BalanceAmount | `string` |
| TotalFineSilver | `string` |
| TotalFineGold | `string` |
| InwardNo | `string` |
| OrderStatus | `string` |
| Status | `string` |
| PurchaseDate | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| TotalWtReceive | `string` |
| TotalFineWithWstageWt | `string` |
| TotalPurchasePrice | `string` |
| TotalHallmarkAmount | `string` |
| TotalTagWeight | `string` |
| TotalFindingWeight | `string` |
| TotalLanyardWeight | `string` |
| TotalFineOtherMetal | `string` |
| BalanceOtherMetal | `string` |
| DebitOtherMetal | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| TotalNetWt | `string` |
| TotalGrossWt | `string` |
| TotalDiamondNetWt | `string` |
| TotalWt | `string` |
| CourierCharge | `string` |
| TCS | `string` |
| GSTApplied | `string` |
| PurchaseTransactionAmtType | `string` |
| AdditionTaxApplied | `string` |
| TransactionDetails | `string` |
| BalanceMetal | `string` |
| PaidMetal | `string` |
| MetalType | `string` |
| WastagePercentage | `string` |
| PaymentMode | `string` |
| Discount | `string` |
| Quantity | `string` |
| TotalPaidAmt | `string` |
| CategoryId | `int?` |
| CategoryName | `string` |
| PurchaseOrderNo | `string` |

Relations: PurchaseOrderDetails : ICollection<tblPurchaseOrderDetails>

### `tblPurchaseOrderDetails`

Entity `tblPurchaseOrderDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPurchaseOrderDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PurchaseOrderId | `int` |
| PurchaseOrderNo | `string` |
| Pieces | `string` |
| PouchWeight | `string` |
| MakingPercentage | `string` |
| MakingFixedWastage | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MetalRate | `string` |
| FinePercent | `string` |
| Quantity | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| WastageWt | `string` |
| FineGoldWt | `string` |
| FineSilverWt | `string` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| FineOtherMetalWt | `string` |
| TotalStoneAmt | `string` |
| TotalItemAmt | `string` |
| FineWt | `string` |
| FineWastageWt | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| Status | `string` |
| PurchaseStatus | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| ItemCode | `string` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondAmount | `string` |
| MetalId | `int` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| HallmarkAmt | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| MRP | `string` |
| WastagePercent | `string` |
| VendorId | `int` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| DiamondSize | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondDescription | `string` |
| MetalName | `string` |
| StoneNameId | `string?` |
| StoneShapeId | `int?` |
| StoneShapeName | `string?` |
| StoneColourId | `int?` |
| StoneColourName | `string?` |
| StoneSize | `string?` |
| StoneSizeId | `int?` |
| StoneRateWt | `string?` |
| StoneRatePc | `string?` |
| DiamondNameId | `int?` |
| DiamondSleve | `string` |
| DiamondClarityId | `int?` |
| DiamondColourId | `int?` |
| DiamondShapeId | `int?` |
| DiamondCutId | `int?` |
| DiamondSettingTypeId | `int?` |
| DiamondPacket | `string` |
| DiamondBox | `string` |
| DiamondSleeveId | `int?` |
| DiamondSleeveGroupId | `int?` |
| DiamondSizeId | `int?` |
| DiamondSleeveGroup | `string` |
| SKUId | `int?` |
| EmployeeId | `int?` |
| TaxId | `int?` |
| TaxPercentage | `string` |
| AvailableGrossWeight | `string` |
| AvailableNetWeight | `string` |
| AvailableStoneWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| TotalDiamondWeight | `decimal?` |
| TotalDiamondAmount | `decimal?` |
| TotalDiamondQty | `decimal?` |
| TotalDiamondRate | `decimal?` |
| PackingWeight | `decimal?` |
| DiamondPacketId | `int?` |
| DiamondBoxId | `int?` |
| StockKeepingUnitName | `string` |

Relations: PurchaseOrder : tblPurchaseOrder; Stones : ICollection<tblPurchaseOrderStone>; Diamonds : ICollection<tblPurchaseOrderDiamond>

### `tblPurchaseOrderDiamond`

Entity `tblPurchaseOrderDiamond`. Source: `entity class was not found in source`.

The DbSet is declared, but there is no `tblPurchaseOrderDiamond` class. Purchase-order diamond lines are carried by `PurchaseOrderDiamondViewModel`.

No scalar columns were parsed from source.

### `tblPurchaseOrderStone`

Entity `tblPurchaseOrderStone`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPurchaseOrderStone.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| PurchaseOrderItemId | `int` |
| PurchaseStatus | `string` |
| Status | `string` |
| PurchaseOrderNo | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| Packet | `string` |
| Box | `string` |
| StoneCategory | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneRatePerPiece | `string` |
| StoneWeightType | `string` |
| StoneRateWt | `string` |
| StoneRatePcs | `string` |

Relations: PurchaseOrderItem : tblPurchaseOrderDetails

### `tblRDPurchase`

Entity `tblRDPurchase`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRDPurchase.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LotNumber | `string` |
| TotalNetAmount | `string` |
| PurchaseEntryDate | `string` |
| VoucherNo | `string` |
| TotalGSTAmount | `string` |
| TotalAmount | `string` |
| Quantity | `string` |
| TotalPurchaseAmount | `string` |
| InvoiceFile | `string` |
| InvoiceNo | `string` |
| VendorId | `int` |
| PurchaseType | `string` |
| Discount | `string` |
| Remark | `string` |
| BalanceGold | `string` |
| BalanceSilver | `string` |
| BalanceAmount | `string` |
| TotalFineSilver | `string` |
| TotalFineGold | `string` |
| InwardNo | `string` |
| PurchaseStatus | `string` |
| DebitGold | `string` |
| DebitSilver | `string` |
| DebitAmount | `string` |
| PurchaseDate | `string` |
| ClientCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int?` |
| EmployeeId | `int` |
| TotalWtReceive | `string` |
| TotalFineWithWstageWt | `string` |
| TotalPurchasePrice | `string` |
| TotalHallmarkAmount | `string` |
| TotalTagWeight | `string` |
| TotalFindingWeight | `string` |
| TotalLanyardWeight | `string` |
| UnlabelledSilverWeight | `string` |
| UnlabelledGoldWeight | `string` |
| UnlabelledOtherMetalWeight | `string` |
| TotalFineOtherMetal | `string` |
| GSTApplied | `string` |
| BalanceOtherMetal | `string` |
| DebitOtherMetal | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| AssignedGoldWeight | `string` |
| AssignedSilverWeight | `string` |
| AssignedOtherMetalWeight | `string` |
| AssignedDiamondWeight | `string` |
| CourierCharge | `string` |
| TCS | `string` |
| PurchaseTransactionAmtType | `string` |
| AdditionTaxApplied | `string` |
| VendorName | `string` |
| TotalNetWt | `string` |
| TotalGrossWt | `string` |
| TotalDiamondNetWt | `string` |
| TotalWt | `string` |
| StockKeepingUnitName | `string` |
| TotalPaidAmt | `string` |
| CategoryId | `int?` |
| CategoryName | `string?` |
| TransactionDetails | `string` |
| BalanceMetal | `string` |
| PaidMetal | `string` |
| MetalType | `string` |
| WastagePercentage | `string` |
| PaymentMode | `string` |
| PurchaseOrderNo | `string` |
| PurchaseOrderId | `int?` |
| IsApproved | `bool?` |
| Description | `string` |
| GRNNo | `string` |
| directAddStock | `bool?` |

### `tblRDPurchaseItem`

Entity `tblRDPurchaseItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRDPurchaseItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| Testing | `string` |
| Pieces | `string` |
| PouchWeight | `string` |
| MakingPercentage | `string` |
| MakingFixedWastage | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MetalRate | `string` |
| FinePercent | `string` |
| Quantity | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int?` |
| WastageWt | `string` |
| FineGoldWt | `string` |
| FineSilverWt | `string` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| FineOtherMetalWt | `string` |
| TotalStoneAmt | `string` |
| TotalItemAmt | `string` |
| FineWt | `string` |
| FineWastageWt | `string` |
| RDPurchaseId | `int` |
| DiamondNameId | `int?` |
| DiamondSleve | `string?` |
| DiamondClarityId | `int?` |
| DiamondColourId | `int?` |
| DiamondShapeId | `int?` |
| DiamondCutId | `int?` |
| DiamondSettingTypeId | `int?` |
| DiamondPacket | `string?` |
| DiamondBox | `string?` |
| DiamondSleeveId | `int?` |
| DiamondSleeveGroupId | `int?` |
| DiamondSizeId | `int?` |
| DiamondSleeveGroup | `string?` |
| CategoryName | `string` |
| ProductName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| Status | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| FinePure | `bool` |
| ClientCode | `string` |
| StockKeepingUnit | `string` |
| ItemCode | `string` |
| AddToUnlabelled | `string` |
| DiamondName | `string` |
| DiamondWeight | `string` |
| DiamondRate | `string` |
| DiamondPieces | `string` |
| DiamondAmount | `string` |
| MetalId | `int` |
| StoneName | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| HallmarkAmt | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| MRP | `string` |
| WastageParcent | `string` |
| VendorId | `int` |
| SKUId | `int` |
| EmployeeId | `int` |
| ConvertAmount | `bool` |
| LotNumber | `string` |
| UnlabelledSilverWeight | `string` |
| UnlabelledGoldWeight | `string` |
| UnlabelledOtherMetalWeight | `string` |
| AssignedGoldWeight | `string` |
| AssignedSilverWeight | `string` |
| AssignedOtherMetalWeight | `string` |
| AssignedDiamondWeight | `string` |
| TaxId | `int` |
| TaxPercentage | `string` |
| AvailableGrossWeight | `string` |
| AvailableNetWeight | `string` |
| AvailableStoneWeight | `string` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| DiamondSize | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| MetalName | `string` |
| TotalDiamondWeight | `decimal?` |
| TotalDiamondAmount | `decimal?` |
| TotalDiamondQty | `decimal?` |
| TotalDiamondRate | `decimal?` |
| PackingWeight | `decimal?` |
| DiamondPacketId | `int?` |
| DiamondBoxId | `int?` |
| StoneNameId | `string` |
| StoneShapeId | `int?` |
| StoneShapeName | `string` |
| StoneColourId | `int?` |
| StoneColourName | `string` |
| StoneSize | `string` |
| StoneSizeId | `int?` |
| StoneRateWt | `string` |
| StoneRatePc | `string` |
| PurchaseOrderNo | `string` |
| PurchaseOrderItemId | `int?` |
| StockKeepingUnitName | `string` |
| PurchaseStatus | `string` |
| VendorName | `string` |
| IsHallMark | `bool?` |
| HallMarkStatus | `string` |
| TotalStoneWeight | `decimal?` |
| TotalStoneQty | `decimal?` |
| TotalStoneRate | `decimal?` |
| StoneDescription | `string` |

Relations: PurchaseStoneDetails : List<PurchaseStoneDetails>; PurchaseDiamondDetails : List<PurchaseDiamondDetails>

### `tblStonePurchase`

Entity `tblStonePurchase`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStonePurchase.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| Testing | `string` |
| Pieces | `string` |
| PouchWeight | `string` |
| MakingPercentage | `string` |
| MakingFixedWastage | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MetalRate | `string` |
| FinePercent | `string` |
| Quantity | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| WastageWt | `string` |
| FineGoldWt | `string` |
| FineSilverWt | `string` |
| FineOtherMetalWt | `string` |
| TotalWt | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| TotalItemAmt | `string` |
| FineWt | `string` |
| FineWastageWt | `string` |
| RDPurchaseId | `int` |
| StoneName | `string` |
| StoneNameId | `string?` |
| StoneShapeId | `int?` |
| StoneShapeName | `string?` |
| StoneColourId | `int?` |
| StoneColourName | `string?` |
| StoneSize | `string?` |
| StoneSizeId | `int?` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneRateWt | `string` |
| StoneRatePc | `string` |
| StoneAmount | `string` |
| Status | `string` |
| VendorId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| EmployeeId | `int` |
| FinePure | `bool` |
| ConvertAmount | `bool` |
| ClientCode | `string` |
| StockKeepingUnit | `string` |
| StockKeepingUnitName | `string` |
| ItemCode | `string` |
| LotNumber | `string` |
| AddToUnlabelled | `string` |
| HallmarkAmt | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| MRP | `string` |
| WastageParcent | `string` |
| SKUId | `int` |
| MetalId | `int` |
| MetalName | `string` |
| UnlabelledGoldWeight | `string` |
| UnlabelledSilverWeight | `string` |
| UnlabelledOtherMetalWeight | `string` |
| AssignedGoldWeight | `string` |
| AssignedSilverWeight | `string` |
| AssignedOtherMetalWeight | `string` |
| TaxId | `int` |
| TaxPercentage | `string` |
| AvailableGrossWeight | `string` |
| AvailableNetWeight | `string` |
| AvailableStoneWeight | `string` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| PackingWeight | `decimal?` |
| StoneStockWeight | `string` |
| StoneRemainingWeight | `string` |
| StoneStockPieces | `string` |
| StoneRemainingPieces | `string` |
| TotalStoneAmt | `string` |
| TotalStoneWeight | `decimal?` |
| TotalStoneQty | `decimal?` |
| TotalStoneRate | `decimal?` |
| StoneDescription | `string` |
| PurchaseItemId | `int?` |

### `tblURDPurchase`

Entity `tblURDPurchase`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblURDPurchase.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CategoryId | `int?` |
| CategoryName | `string` |
| ProductId | `int?` |
| ProductName | `string` |
| Quantity | `string` |
| TotalWt | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| NetWt | `string` |
| FinePercent | `string` |
| FineWt | `string` |
| URDNo | `string` |
| PackingWeight | `string` |
| CustomerId | `int?` |
| CustomerName | `string` |
| TotalPackingWt | `string` |
| TotalGrossWt | `string` |
| UrdWt | `string` |
| UrdAmt | `string` |
| GstApplied | `bool?` |
| gstCheckboxConfirm | `string` |
| AdditionalTax | `bool?` |
| CuriArcharge | `string` |
| TotalPaidAmt | `string` |
| Discount | `string` |
| GstDiscount | `string` |
| TotalBillAmt | `string` |
| TotalGstAmount | `string` |
| GoldRate | `string` |
| MakingPercentage | `string` |
| MakingFixedWastage | `string` |
| MakingFixedAmount | `string` |
| MakingPerGram | `string` |
| GSTAmount | `string` |
| NetAmount | `string` |
| TotalAmount | `string` |
| PurchaseAmount | `string` |
| InvoiceId | `int?` |
| Purity | `string` |
| PurchaseInvoiceNo | `string` |
| PurchaseCount | `string` |
| Status | `string` |
| CompanyId | `int?` |
| CounterId | `int?` |
| BranchId | `int?` |
| EmployeeId | `int?` |
| Date | `string` |
| CustomOrderId | `int?` |
| Description | `string` |
| PaymentMode | `string` |

### `tblURDPurchaseDetails`

Entity `tblURDPurchaseDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblURDPurchaseDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| URDPurchaseId | `int?` |
| StoneWt | `string` |
| NetWt | `string` |
| URDNo | `string` |
| TotalWt | `string` |
| CategoryName | `string` |
| CategoryId | `int?` |
| ProductId | `int?` |
| ProductName | `string` |
| GrossWt | `string` |
| FineWt | `string` |
| FinePercent | `string` |
| Quantity | `string` |
| PackingWt | `string` |
| RatePerGram | `string` |
| ClientCode | `string` |
| TotalPackingWt | `string` |
| TotalAmount | `string` |
| PurchaseAmount | `string` |
| TotalGrossWt | `string` |
| Purity | `string` |
| InvoiceId | `int?` |
| PurchaseInvoiceNo | `string` |
| BranchId | `int?` |
| CompanyId | `int?` |
| CustomerId | `int?` |
| EmployeeId | `int?` |
| CounterId | `int?` |
| Status | `string` |
| UrdWt | `string` |
| UrdAmt | `string` |
| TotalPaidAmt | `string` |
| TotalBillAmt | `string` |
| gstCheckboxConfirm | `string` |
| PurchaseCount | `string` |
| NetAmount | `string` |
| TotalGstAmount | `string` |
| GoldRate | `string` |
| Amount | `string` |
| PurityId | `int?` |
| PurityName | `string` |

---

## Repair

Repair job header and items, plus issue to a karigar and return. tblRepaire is the older repair bill. tblCustomRepaire and tblRepairDetails are the later custom repair flow.

### `tblCustomRepaire`

Entity `tblCustomRepaire`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomRepaire.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| RepaireNo | `string` |
| ClientCode | `string` |
| CustomerId | `int?` |
| VendorId | `int?` |
| DeliveryDate | `DateTime` |
| RepairDate | `DateTime?` |
| SKUID | `int` |
| DesignId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| PurityId | `int` |
| BranchId | `int?` |
| TotalWt | `string` |
| PackingWt | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| NetWt | `string` |
| SizeOrLength | `string` |
| Quantity | `int` |
| RepairAmount | `string` |
| TotalItemAmount | `string` |
| Offer | `string` |
| GST | `string` |
| CourierCharge | `string` |
| BillType | `string` |
| FinancialYear | `string` |
| Status | `string` |
| Remark | `string` |
| RepairCount | `string` |
| TotalNetAmount | `string` |
| BalanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |

Relations: RepairDetails : ICollection<tblRepairDetails>

### `tblRepairDetails`

Entity `tblRepairDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRepairDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| RepairId | `int?` |
| totalGstAmount | `string` |
| finalPrice | `string` |
| MRP | `string` |
| CategoryName | `string` |
| RepairStatus | `string` |
| RepairBy | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| ProductId | `int?` |
| CustomerId | `int?` |
| MetalRate | `string` |
| MakingCharg | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| PackingWeight | `string` |
| MetalAmount | `string` |
| OldGoldPurchase | `bool?` |
| RatePerGram | `string` |
| Amount | `string` |
| BillType | `string` |
| TotalDiamondWeight | `string` |
| TotalStonePieces | `string` |
| StoneLessPercent | `string` |
| PurProductId | `int?` |
| UnlProductId | `int?` |
| FinePercentage | `string` |
| HallmarkAmount | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| CategoryId | `int?` |
| PurityId | `int?` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| Rhodium | `string` |
| Polish | `string` |
| DiamondAmount | `string` |
| DiamondRate | `string` |
| SKUId | `int?` |
| SKU | `string` |
| FineWastageWt | `string` |
| TotalItemAmount | `string` |
| ClientCode | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| FixedWt | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondWt | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondDescription | `string` |
| FixedMaking | `string` |
| NetAmount | `string` |
| GSTAmount | `string` |
| TotalAmount | `string` |
| Purity | `string` |
| DesignName | `string` |
| CompanyId | `int?` |
| BranchId | `int?` |
| CounterId | `int?` |
| EmployeeId | `int?` |
| LabelledStockId | `int?` |
| SampleWt | `string` |
| Remarks | `string` |
| MakingCharges | `string` |
| ScrewType | `string` |
| BalanceGold | `string` |
| ConvertAmt | `string` |
| Pieces | `string` |
| StoneWt | `string` |
| DesignId | `int?` |
| PacketId | `int?` |
| CustomOrderId | `int?` |
| VendorId | `int?` |
| MakingFixed | `string` |
| DeliveryDate | `DateTime?` |
| RepairDate | `DateTime?` |
| RepairStatue | `string` |
| PurProductNetWt | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondSellAmount | `string` |
| RepaireNo | `string` |
| RepairCount | `string` |
| Status | `string` |
| DueDate | `string` |

Relations: Vendor : tblVender; CustomRepaire : tblCustomRepaire

### `tblRepaire`

Entity `tblRepaire`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRepaire.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| TotalAmount | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GST | `string` |
| ReceivedAmount | `string` |
| RepaireStatus | `string` |
| Visibility | `string` |
| MRP | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| CategoryId | `int` |
| RepaireNo | `string` |
| DeliveryAddress | `string` |
| BillType | `string` |
| UrdPurchaseAmt | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BalanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| SaleType | `string` |
| RepaireDate | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| ClientCode | `string` |
| RepaireCount | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `tblRepaireItem`

Entity `tblRepaireItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRepairetem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MRP | `string` |
| CategoryName | `string` |
| RepaireStatus | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| ProductId | `int` |
| CustomerId | `int` |
| Rate | `string` |
| MakingCharg | `string` |
| Purity | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| WastageWt | `string` |
| BillType | `string` |
| PurProductNetWt | `string` |
| PurProductGrossWt | `string` |
| PurProductAmt | `string` |
| PurProductId | `int` |
| UnlProductNetWt | `string` |
| UnlProductGrossWt | `string` |
| UnlProductAmt | `string` |
| UnlProductId | `int` |
| FinePercentage | `string` |
| PurchaseRepaireNo | `string` |
| HallmarkAmt | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| ClientCode | `string` |
| RepaireId | `int` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |

### `tblRepairIssue`

Entity `tblRepairIssue`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRepairIssue.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int?` |
| RepairNo | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| VendorId | `int` |
| SKUId | `int` |
| EmployeeId | `int` |
| PurchaseItemId | `int` |
| Quantity | `string` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| VendorName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| DiamondWeight | `string` |
| Status | `string` |
| LotNumber | `string` |
| Remark | `string` |
| Description | `string` |
| RepairStatus | `bool` |
| LabelledStockId | `int?` |
| ItemCode | `string` |
| UrdItemId | `int?` |
| UrdId | `int?` |
| UrdNo | `string` |
| TransactionType | `string` |

### `tblRepairReturn`

Entity `tblRepairReturn`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRepairReturn.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| PurityId | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int?` |
| RepairNo | `string` |
| CounterId | `int` |
| BranchId | `int` |
| CompanyId | `int` |
| VendorId | `int` |
| SKUId | `int` |
| EmployeeId | `int` |
| PurchaseItemId | `int` |
| Quantity | `string` |
| TotalWt | `string` |
| DesignName | `string` |
| PurityName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| VendorName | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| DiamondWeight | `string` |
| Status | `string` |
| LotNumber | `string` |
| Remark | `string` |
| Description | `string` |
| RepairStatus | `bool` |
| LabelledStockId | `int?` |
| ItemCode | `string` |
| UrdItemId | `int?` |
| UrdId | `int?` |
| UrdNo | `string` |
| TransactionType | `string` |

---

## Reports

Saved custom stock report layouts. Most report APIs read the transactional tables and do not have their own tables.

### `tblCustomReportStructure`

Entity `tblCustomReportStructure`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomReportStructure.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserId | `string` |
| Module | `string` |
| ReportName | `string` |
| ReportCol | `string` |

### `tblCustomStockReport`

Entity `tblCustomStockReport`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomStockReport.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TemplateName | `string` |
| ClientCode | `string` |
| Status | `string` |
| TemplateFields | `string` |

---

## RFID devices and scanning

Handheld RFID guns, which branch a gun is assigned to, scan transactions, and the RFID label layout.

### `tblRFIDDeviceAssignment`

Entity `tblRFIDDeviceAssignment`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRFIDDeviceAssignment.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| DeviceId | `int` |
| DeviceCode | `string` |
| BranchId | `int` |
| BranchName | `string` |
| CounterId | `int` |
| CounterName | `string` |

### `tblRFIDDevices`

Entity `tblRFIDDevices`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRFIDDevices.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| DeviceType | `string` |
| DeviceCode | `string` |
| DeviceActivationDate | `string` |
| DeviceDeactivationDate | `string` |
| DeviceStatus | `string` |
| DeviceSerialNo | `string` |
| DeviceBuildNo | `string` |
| DeviceModel | `string` |
| ClientCode | `string` |
| MobileNo | `string` |
| FCMToken | `string` |

Relations: Assignments : List<tblRFIDDeviceAssignment>

### `tblRFIDGunTransactions`

Entity `tblRFIDGunTransactions`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRFIDThirdParty.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CategoryId | `string` |
| ProductId | `string` |
| RFIDNumber | `string` |
| ItemCode | `string` |
| BoxName | `string` |
| GrossWt | `string` |
| StoneWeight | `string` |
| StoneAmount | `string` |
| NetWt | `string` |
| Image | `string` |
| TidValue | `string` |
| ClientCode | `string` |
| DeviceName | `string` |
| Status | `string` |
| HallmarkAmount | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| MakingFixedAmt | `string` |
| MRP | `string` |
| TotalDiamondAmount | `string` |
| TotalDiamondWeight | `string` |

### `tblRFIDLabelTemplate`

Entity `RFIDLabelTemplate`. Source: `DataTransferObject\Models\RFIDLabelTemplate.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| TemplateName | `string` |
| TemplateType | `string` |
| PrnCode | `string` |
| SaveOption | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| Version | `string` |
| CreatedOn | `DateTime` |
| IsActive | `bool` |
| FieldReplacementsJson | `string` |

---

## Sales, invoices, notes, and challan

Tax invoice header and lines, payment rows, cutting-weight adjustment, invoice history, credit note, debit note, delivery challan, and e-invoice payload.

### `tblCreditNote`

Entity `tblCreditNote`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCreditNote.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CustomerId | `int` |
| BranchId | `int?` |
| FineMetal | `string` |
| TaxableAmount | `string` |
| PaidMetal | `string` |
| GST | `string` |
| BalanceMetal | `string` |
| TDS | `string` |
| AdvanceMetal | `string` |
| Discount | `string` |
| CourierMetal | `string` |
| TotalAmount | `string` |
| CreditNoteNo | `string` |
| PaidAmount | `string` |
| BalanceAmount | `string` |
| TotalPayableAmt | `string` |
| InvoiceNo | `string` |
| InvoiceType | `string` |
| Reason | `string` |
| Reference | `string` |
| TotalGSTAmount | `string` |
| CreditNoteDate | `DateTime` |
| InvoiceId | `int?` |

### `tblCreditNoteDetails`

Entity `tblCreditNoteDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCreditNoteDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CreditNoteId | `int` |
| ClientCode | `string` |
| CustomerId | `int` |
| SKUId | `int` |
| CategoryId | `int` |
| DesignId | `int` |
| ProductId | `int` |
| PurityId | `int` |
| InvoiceId | `int` |
| SKUName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| DesignName | `string` |
| PurityName | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| NetWt | `string` |
| Quantity | `string` |
| Pieces | `string` |
| RateperGm | `string` |
| FinePercentage | `string` |
| MakingPercentage | `string` |
| MakingPerGm | `string` |
| FixedWastage | `string` |
| FixedAmount | `string` |
| StonePieces | `string` |
| StoneAmount | `string` |
| Hallmark | `string` |
| MetalAmount | `string` |
| TotalMakingAmt | `string` |
| TotalItemAmt | `string` |
| FineWt | `string` |
| ItemCode | `string` |
| WastageWt | `string` |
| FineWastage | `string` |
| MRP | `string` |
| CreaditNo | `string` |
| CreditType | `string` |
| CreditAmount | `string` |
| PaymentMode | `string` |
| Status | `string` |
| CreditGold | `string` |
| CreditSilver | `string` |
| Remark | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| TransactionDate | `DateTime` |
| TotalWt | `string` |
| DiamondAmt | `string` |
| IsApproved | `bool?` |
| IsLabelled | `bool?` |
| IsReconcile | `bool?` |
| InvoiceNo | `string` |
| InvoiceItemId | `int?` |

### `tblCreditNoteUsage`

Entity `tblCreditNoteUsage`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCreditNoteUsage.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CreditNoteId | `int?` |
| InvoiceId | `int?` |
| CustomerId | `int?` |
| ClientCode | `string` |
| UsedAmount | `string` |
| PaymentModeType | `string` |
| InvoiceNumber | `string` |
| Remarks | `string` |

### `tblDebitNote`

Entity `tblDebitNote`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDebitNote.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CustomerId | `int` |
| DebitNoteNo | `string` |
| BillNo | `string` |
| BillType | `string` |
| CreditNoteNo | `string` |
| OrderNo | `string` |
| DebitNoteDate | `DateTime` |
| TotalGSTAmount | `string` |
| FineMetal | `string` |
| TaxableAmount | `string` |
| PaidMetal | `string` |
| GST | `string` |
| BalanceMetal | `string` |
| TDS | `string` |
| AdvanceMetal | `string` |
| Discount | `string` |
| CourierMetal | `string` |
| TotalAmount | `string` |
| PaidAmount | `string` |
| BalanceAmount | `string` |
| VendorId | `int` |
| VendorName | `string` |
| TotalItemAmount | `string` |
| Remark | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int?` |
| EmployeeId | `int` |
| TransactionDate | `DateTime` |

Relations: DebitNoteDetails : ICollection<tblDebitNoteDetails>

### `tblDebitNoteDetails`

Entity `tblDebitNoteDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDebitNoteDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| DebitNoteId | `int` |
| BillNo | `string` |
| BillType | `string` |
| SKUID | `int` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| PurityId | `int` |
| BranchId | `int?` |
| SKUName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| DesignName | `string` |
| PurityName | `string` |
| GrossWt | `string` |
| StoneWt | `string` |
| DiamondWt | `string` |
| NetWt | `string` |
| Qty | `string` |
| DiamondAmt | `string` |
| TotalWt | `string` |
| Pieces | `string` |
| RateperGm | `string` |
| FinePercentage | `string` |
| MakingPercentage | `string` |
| MakingPerGm | `string` |
| FixedWastage | `string` |
| FixedAmount | `string` |
| StonePieces | `string` |
| StoneAmount | `string` |
| Hallmark | `string` |
| MetalAmount | `string` |
| TotalMakingAmt | `string` |
| TotalItemAmt | `string` |
| FineWt | `string` |
| WastageWt | `string` |
| FineWastage | `string` |
| MRP | `string` |
| Quantity | `string` |
| Debitdate | `DateTime` |

Relations: DebitNote : tblDebitNote

### `tblDeliveryChallan`

Entity `tblDeliveryChallan`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDeliveryChallan.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| VendorId | `int` |
| BranchId | `int?` |
| TotalAmount | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GST | `string` |
| ReceivedAmount | `string` |
| ChallanStatus | `string` |
| Visibility | `string` |
| MRP | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| TotalNetAmount | `string` |
| TotalGSTAmount | `string` |
| TotalPurchaseAmount | `string` |
| PurchaseStatus | `string` |
| GSTApplied | `string` |
| Discount | `string` |
| TotalBalanceMetal | `string` |
| BalanceAmount | `string` |
| TotalFineMetal | `string` |
| CourierCharge | `string` |
| TDS | `string` |
| URDNo | `string` |
| gstCheckboxConfirm | `string` |
| AdditionTaxApplied | `string` |
| CategoryId | `int` |
| InvoiceNo | `string` |
| DeliveryAddress | `string` |
| BillType | `string` |
| UrdPurchaseAmt | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| TotalAdvanceAmount | `string` |
| TotalAdvancePaid | `string` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BalanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| SaleType | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| ClientCode | `string` |
| ChallanNo | `string` |
| InvoiceCount | `string` |
| FineSilver | `string` |
| FineGold | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| TotalPaidMetal | `string` |
| TotalPaidAmount | `string` |
| UrdWt | `string` |
| UrdAmt | `string` |
| TransactionAmtType | `string` |
| TransactionMetalType | `string` |
| Description | `string` |
| CustomerName | `string` |
| MetalType | `string` |
| IsDeleted | `bool` |

Relations: ChallanDetails : ICollection<tblDeliveryChallanDetails>

### `tblDeliveryChallanDetails`

Entity `tblDeliveryChallanDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDeliveryChallanDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MRP | `string` |
| CategoryName | `string` |
| ChallanStatus | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| ChallanId | `int` |
| ProductId | `int` |
| CustomerId | `int` |
| MetalRate | `string` |
| MakingCharg | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| PackingWeight | `string` |
| MetalAmount | `string` |
| OldGoldPurchase | `bool?` |
| RatePerGram | `string` |
| Amount | `string` |
| ChallanType | `string` |
| FinePercentage | `string` |
| PurchaseInvoiceNo | `string` |
| HallmarkAmount | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| CategoryId | `int` |
| PurityId | `int` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| SKUId | `int` |
| SKU | `string` |
| FineWastageWt | `string` |
| TotalItemAmount | `string` |
| ItemAmount | `string` |
| ItemGSTAmount | `string` |
| ClientCode | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondName | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| MetalName | `string` |
| NetAmount | `string` |
| GSTAmount | `string` |
| TotalAmount | `string` |
| Purity | `string` |
| DesignName | `string` |
| CompanyId | `int` |
| BranchId | `int` |
| CounterId | `int` |
| EmployeeId | `int` |
| LabelledStockId | `int` |
| FineSilver | `string` |
| FineGold | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| ConvertAmt | `string` |
| Pieces | `string` |
| StoneLessPercent | `string` |
| DesignId | `int` |
| PacketId | `int` |
| TIDNumber | `string` |
| RFIDCode | `string` |
| CustomerName | `string` |

Relations: Challan : tblDeliveryChallan

### `tblDeliveryChallanReturn`

Entity `tblDeliveryChallanReturn`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDeliveryChallanReturn.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ItemCode | `string` |
| SKU | `string` |
| TotalItemAmount | `string` |
| FinePercentage | `string` |
| ItemDetails | `string` |
| SKUId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| VendorId | `int` |
| CustomerId | `int` |
| Quantity | `int?` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWeight | `string` |
| DiamondWeight | `string` |
| StoneAmount | `string` |
| DiamondAmount | `string` |
| FineWastageWt | `string` |
| RatePerGram | `string` |
| Pieces | `string` |
| MRP | `string` |
| URDAmount | `string` |
| HallmarkAmount | `string` |
| WastagePercentage | `string` |
| MakingWt | `string` |
| Status | `string` |
| MetalAmount | `string` |
| Description | `string` |
| ClientCode | `string` |
| ChallanNo | `string` |
| BranchId | `int?` |

### `tblEinvoice`

Entity `tblEinvoice`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblEinvoice.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| UserName | `string` |
| Password | `string` |
| GSTIN | `string` |
| ClientCode | `string` |
| AllowEinvoice | `bool?` |
| UserId | `int?` |

### `tblInvoice`

Entity `tblInvoice`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoice.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| VendorId | `int` |
| BranchId | `int?` |
| TotalAmount | `string` |
| PaymentMode | `string` |
| Offer | `string` |
| Qty | `string` |
| GST | `string` |
| ReceivedAmount | `string` |
| InvoiceStatus | `string` |
| Visibility | `string` |
| MRP | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| TotalNetAmount | `string` |
| TotalGSTAmount | `string` |
| TotalPurchaseAmount | `string` |
| PurchaseStatus | `string` |
| GSTApplied | `string` |
| Discount | `string` |
| TotalBalanceMetal | `string` |
| BalanceAmount | `string` |
| TotalFineMetal | `string` |
| CourierCharge | `string` |
| TDS | `string` |
| GstDiscout | `string?` |
| gstCheckboxConfirm | `string` |
| AdditionTaxApplied | `string` |
| CategoryId | `int` |
| InvoiceNo | `string` |
| DeliveryAddress | `string` |
| BillType | `string` |
| UrdPurchaseAmt | `string` |
| BilledBy | `string` |
| SoldBy | `string` |
| TotalAdvanceAmount | `string` |
| TotalAdvancePaid | `string` |
| SoldById | `int?` |
| CreditSilver | `string` |
| CreditGold | `string` |
| CreditAmount | `string` |
| BalanceAmt | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| TotalSaleGold | `string` |
| TotalSaleSilver | `string` |
| TotalSaleUrdGold | `string` |
| TotalSaleUrdSilver | `string` |
| SaleType | `string` |
| InvoiceDate | `string` |
| FinancialYear | `string` |
| BaseCurrency | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| ClientCode | `string` |
| InvoiceCount | `string` |
| FineSilver | `string` |
| FineGold | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| TotalPaidMetal | `string` |
| TotalPaidAmount | `string` |
| TransactionAmtType | `string` |
| TransactionMetalType | `string` |
| Description | `string` |
| MetalType | `string` |
| URDNo | `string` |
| UrdWt | `string` |
| UrdAmt | `string` |
| UrdQuantity | `string` |
| UrdGrossWt | `string` |
| UrdNetWt | `string` |
| UrdStoneWt | `string` |
| InvoicePdf | `string` |
| CreditNoteNo | `string` |
| CreditNoteAmount | `decimal?` |
| DeliveryStatus | `string` |
| IsDeleted | `bool?` |
| QuotationId | `int?` |
| QuotationNo | `string` |
| CouponId | `int?` |
| CouponCode | `string` |
| OfferId | `int?` |
| OfferName | `string` |
| CustomerName | `string` |
| LoyalityId | `int?` |
| LoyalitySchmename | `string` |
| TotalMakingAmount | `string` |

### `tblInvoiceCuttingDetails`

Entity `tblInvoiceCuttingDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoiceCuttingDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| InvoiceCuttingSummaryId | `int` |
| InvoiceId | `int` |
| InvoiceItemId | `int` |
| ItemCode | `string` |
| CustomerId | `int?` |
| ClientCode | `string` |
| BranchId | `int?` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| CategoryId | `int?` |
| PurityId | `int?` |

### `tblInvoiceCuttingSummary`

Entity `tblInvoiceCuttingSummary`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoiceCuttingSummary.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| InvoiceId | `int` |
| InvoiceNo | `string` |
| CustomerId | `int?` |
| ClientCode | `string` |
| BranchId | `int?` |
| TotalCuttingGrossWt | `string` |
| TotalCuttingNetWt | `string` |

### `tblInvoiceDeliveryHistory`

Entity `tblInvoiceDeliveryHistory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoiceDeliveryHistory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| InvoiceId | `int` |
| InvoiceItemId | `int` |
| InvoiceNo | `string` |
| OrderNo | `string` |
| OrderItemId | `int?` |
| DeliveredQty | `decimal?` |
| DeliveredBy | `int?` |
| DeliveredByName | `string` |
| Remarks | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| GrossWt | `decimal?` |
| NetWt | `decimal?` |

### `tblInvoiceDetails`

Entity `tblInvoiceDetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoiceDetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| MRP | `string` |
| CategoryName | `string` |
| InvoiceStatus | `string` |
| ProductName | `string` |
| Quantity | `string` |
| HSNCode | `string` |
| ItemCode | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| InvoiceId | `int` |
| ProductId | `int` |
| CustomerId | `int` |
| MetalRate | `string` |
| MakingCharg | `string` |
| Price | `string` |
| HUIDCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| Size | `string` |
| StoneAmount | `string` |
| TotalWt | `string` |
| PackingWeight | `string` |
| MetalAmount | `string` |
| OldGoldPurchase | `bool?` |
| RatePerGram | `string` |
| Amount | `string` |
| BillType | `string` |
| PurProductNetWt | `string` |
| PurProductGrossWt | `string` |
| PurProductAmt | `string` |
| PurProductId | `int` |
| UnlProductNetWt | `string` |
| UnlProductGrossWt | `string` |
| UnlProductAmt | `string` |
| UnlProductId | `int` |
| FinePercentage | `string` |
| PurchaseInvoiceNo | `string` |
| HallmarkAmount | `string` |
| HallmarkNo | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| Description | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| BaseCurrency | `string` |
| CategoryId | `int` |
| PurityId | `int` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| SKUId | `int` |
| SKU | `string` |
| FineWastageWt | `string` |
| TotalItemAmount | `string` |
| ItemAmount | `string` |
| ItemGSTAmount | `string` |
| ClientCode | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| MetalName | `string` |
| NetAmount | `string` |
| GSTAmount | `string` |
| TotalAmount | `string` |
| Purity | `string` |
| DesignName | `string` |
| CompanyId | `int` |
| BranchId | `int` |
| CounterId | `int` |
| EmployeeId | `int` |
| LabelledStockId | `int` |
| FineSilver | `string` |
| FineGold | `string` |
| DebitSilver | `string` |
| DebitGold | `string` |
| BalanceSilver | `string` |
| BalanceGold | `string` |
| ConvertAmt | `string` |
| Pieces | `string` |
| StoneLessPercent | `string` |
| DesignId | `int` |
| PacketId | `int` |
| DiamondName | `string` |
| MRPWithoutGst | `string` |
| SieveGroup | `string` |
| SizeGroup | `string` |
| WeightGroup | `string` |
| WeightGroupId | `int?` |
| SieveGroupId | `int?` |
| DiamondNameId | `int?` |
| SizeGroupId | `int?` |
| DDiamondShape | `string` |
| DDiamondShapeId | `int?` |
| DDiamondColour | `string` |
| DDiamondColourId | `int?` |
| DDiamondClarity | `string` |
| DDiamondClarityId | `int?` |
| DDiamondSleve | `string` |
| DDiamondSleveId | `int?` |
| DDiamondSize | `string` |
| DDiamondSizeId | `int?` |
| DDiamondSleveGroup | `string` |
| DDiamondSleveGroupId | `int?` |
| DDiamondWeight | `string` |
| DDiamondPieces | `string` |
| DDiamondRate | `string` |
| DDiamondAmount | `string` |
| DDiamondCut | `string` |
| DDiamondCutId | `int?` |
| DDiamondPacket | `string` |
| DDiamondPacketId | `int?` |
| DDiamondBox | `string` |
| DDiamondBoxId | `int?` |
| DDiamondDescription | `string` |
| URDNo | `string` |
| SStoneNameId | `int?` |
| SStoneName | `string` |
| SStoneShapeId | `int?` |
| SStoneShape | `string` |
| SStoneColourId | `int?` |
| SStoneColourName | `string` |
| SStoneSizeId | `int?` |
| SStoneSize | `string` |
| SStoneWeight | `string` |
| SStonePieces | `string` |
| SStoneRate | `string` |
| SStoneAmount | `string` |
| SStoneDescription | `string` |
| StoneNameId | `int?` |
| StoneWeightGroupId | `int?` |
| StoneSizeGroupId | `int?` |
| OrderItemId | `int?` |
| OrderNo | `string` |
| DeliveredStatus | `bool?` |
| QuotationItemId | `int?` |
| CreditNoteId | `int?` |
| CreditNoteItemId | `int?` |

### `tblInvoiceHistory`

Entity `tblInvoiceHistory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoiceHistory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| HistoryGroupId | `Guid` |
| InvoiceId | `int` |
| InvoiceNo | `string` |
| ActionType | `string` |
| ChangedOn | `DateTime` |
| ChangedBy | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| CounterId | `int?` |
| EmployeeId | `int?` |
| CompanyId | `int?` |
| CustomerId | `int?` |
| VendorId | `int?` |
| BillType | `string` |
| InvoiceStatus | `string` |
| PaymentMode | `string` |
| SaleType | `string` |
| FinancialYear | `string` |
| InvoiceDate | `DateTime?` |
| Qty | `string` |
| TotalAmount | `string` |
| ReceivedAmount | `string` |
| BalanceAmt | `string` |
| BalanceAmount | `string` |
| Discount | `string` |
| CourierCharge | `string` |
| GST | `string` |
| TDS | `string` |
| TotalNetAmount | `string` |
| TotalGSTAmount | `string` |
| TotalPurchaseAmount | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| StoneWt | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondAmount | `string` |
| TotalDiamondPieces | `string` |
| TotalBalanceMetal | `string` |
| TotalFineMetal | `string` |
| TotalPaidMetal | `string` |
| TotalPaidAmount | `string` |
| CreditAmount | `string` |
| CreditGold | `string` |
| CreditSilver | `string` |
| BalanceGold | `string` |
| BalanceSilver | `string` |
| FineGold | `string` |
| FineSilver | `string` |
| DebitGold | `string` |
| DebitSilver | `string` |
| UrdAmt | `string` |
| UrdWt | `string` |
| UrdPurchaseAmt | `string` |
| MetalType | `string` |
| TransactionAmtType | `string` |
| TransactionMetalType | `string` |
| CreditNoteNo | `string` |
| CreditNoteAmount | `decimal?` |
| SnapshotJson | `string` |

### `tblInvoiceItemHistory`

Entity `tblInvoiceItemHistory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoiceItemHistory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| HistoryGroupId | `Guid` |
| InvoiceHistoryId | `int?` |
| InvoiceId | `int` |
| InvoiceItemId | `int` |
| InvoiceNo | `string` |
| ActionType | `string` |
| ChangedOn | `DateTime` |
| ChangedBy | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| CustomerId | `int?` |
| LabelledStockId | `int?` |
| UnlProductId | `int?` |
| ProductId | `int?` |
| CategoryId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| SKUId | `int?` |
| BillType | `string` |
| InvoiceStatus | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| DesignName | `string` |
| Purity | `string` |
| ItemCode | `string` |
| ProductCode | `string` |
| ProductNo | `string` |
| HSNCode | `string` |
| HUIDCode | `string` |
| SKU | `string` |
| Quantity | `string` |
| Pieces | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| TotalWt | `string` |
| PackingWeight | `string` |
| FineWastageWt | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| MetalRate | `string` |
| RatePerGram | `string` |
| MakingCharg | `string` |
| MakingPerGram | `string` |
| MakingPercentage | `string` |
| MakingFixedAmt | `string` |
| MakingFixedWastage | `string` |
| StoneAmount | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondAmount | `string` |
| TotalDiamondPieces | `string` |
| ItemAmount | `string` |
| ItemGSTAmount | `string` |
| TotalItemAmount | `string` |
| Amount | `string` |
| Price | `string` |
| MRP | `string` |
| MRPWithoutGst | `string` |
| OrderNo | `string` |
| OrderItemId | `int?` |
| DeliveredStatus | `bool?` |
| Description | `string` |
| SnapshotJson | `string` |

### `tblInvoicePaymentHistory`

Entity `tblInvoicePaymentHistory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblInvoicePaymentHistory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| HistoryGroupId | `Guid` |
| InvoiceHistoryId | `int?` |
| InvoiceId | `int?` |
| InvoicePaymentId | `int` |
| InvoiceNo | `string` |
| ActionType | `string` |
| ChangedOn | `DateTime` |
| ChangedBy | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| CounterId | `int?` |
| EmployeeId | `int?` |
| CompanyId | `int?` |
| CustomerId | `int?` |
| VendorId | `int?` |
| PaymentModeType | `string` |
| PaymentSource | `string` |
| CreditDebit | `string` |
| TransactionType | `string` |
| BillType | `string` |
| PaymentVisibility | `string` |
| FinancialYear | `string` |
| InvoiceNumber | `string` |
| Amount | `string` |
| FineGold | `string` |
| FineSilver | `string` |
| FineOtherMetal | `string` |
| GoldRate | `string` |
| SilverRate | `string` |
| OtherMetalRate | `string` |
| GoldAmount | `string` |
| SilverAmount | `string` |
| OtherMetalAmount | `string` |
| OldGoldGrossWt | `string` |
| OldSilverGrossWt | `string` |
| OtherMetalGrossWt | `string` |
| GoldPurity | `string` |
| SilverPurity | `string` |
| OtherMetalPurity | `string` |
| MetalType | `string` |
| MetalPurityId | `int?` |
| MetalPurityName | `string` |
| BankId | `int?` |
| CardPercentage | `string` |
| CardBankName | `string` |
| CardNo | `string` |
| CardPayeeName | `string` |
| ChequeBankName | `string` |
| ChequeBankAccountNo | `string` |
| ChequeNo | `string` |
| ChequePayeeName | `string` |
| ChequeClearStatus | `string` |
| RtgsBankName | `string` |
| RtgsAccountName | `string` |
| RtgsAccountNo | `string` |
| RtgsReferenceNo | `string` |
| TransactionDate | `DateTime?` |
| Description | `string` |
| Status | `string` |
| Branch | `string` |
| InwardNo | `string` |
| OrderId | `int?` |
| RDPurchaseId | `int?` |
| CustomerName | `string` |
| VendorName | `string` |
| SnapshotJson | `string` |

### `tblPaymentMode`

Entity `tblPaymentMode`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPaymentMode.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| PaymentModeType | `string` |
| PaymentSource | `string` |
| CreditDebit | `string` |
| Amount | `string` |
| CustomerTransactionId | `int?` |
| VendorTransactionId | `int?` |
| RepairId | `int?` |
| ReceivetranId | `int?` |
| TransactionType | `string` |
| InvoiceNumber | `string` |
| BillType | `string` |
| PaymentVisibility | `string` |
| FinancialYear | `string` |
| Branch | `string` |
| FineGold | `string` |
| FineSilver | `string` |
| FineOtherMetal | `string` |
| SilverRate | `string` |
| GoldRate | `string` |
| OtherMetalRate | `string` |
| GoldAmount | `string` |
| SilverAmount | `string` |
| OtherMetalAmount | `string` |
| OldGoldGrossWt | `string` |
| OldSilverGrossWt | `string` |
| OtherMetalGrossWt | `string` |
| GoldPurity | `string` |
| SilverPurity | `string` |
| OtherMetalPurity | `string` |
| VendorId | `int` |
| InvoiceId | `int?` |
| InwardNo | `string` |
| OrderId | `int` |
| CustomerName | `string` |
| VendorName | `string` |
| RDPurchaseId | `int` |
| Status | `string` |
| Description | `string` |
| BranchId | `int?` |
| CounterId | `int` |
| EmployeeId | `int` |
| CompanyId | `int` |
| ClientCode | `string` |
| BankId | `int` |
| CardPercentage | `string` |
| ChequeBankName | `string` |
| ChequeBankAccountNo | `string` |
| ChequeNo | `string` |
| ChequePayeeName | `string` |
| ChequeClearStatus | `string` |
| CardBankName | `string` |
| CardNo | `string` |
| CardPayeeName | `string` |
| RtgsBankName | `string` |
| RtgsAccountName | `string` |
| RtgsAccountNo | `string` |
| MetalType | `string` |
| RtgsReferenceNo | `string` |
| CustomOrderId | `int?` |
| GoldSchemeInstallmentId | `int?` |
| SchemeEnrollmentId | `int?` |
| tblURDPurchaseId | `int?` |
| CustReturnId | `int?` |
| TransactionDate | `DateTime` |
| TransactionDetails | `string` |
| AccountNumber | `string` |
| TransactionNumber | `string` |
| UPINo | `string` |
| ChallanId | `int?` |
| MetalPurityId | `int?` |
| MetalPurityName | `string` |
| OrderReceiveId | `int?` |
| CourierCharge | `string` |
| GoldNetWt | `string` |
| SilverNetWt | `string` |
| CreditNoteId | `int?` |
| OrderIssueId | `int?` |
| CardCommission | `decimal?` |
| ChargesAmount | `decimal?` |
| ChargesPercent | `decimal?` |
| PaymentModeDate | `string` |
| BankName | `string` |
| UsedLoyaltyPoints | `decimal?` |

---

## Stock and RFID inventory

Piece stock is tblLabelledStock (barcode or RFID tag, one row per item). Loose metal is tblUnlabelledStock. Loose diamonds and stones have their own stock tables. Stock transfer, stock history, and RFID stock-taking sit here.

### `tblDiamondStock`

Entity `tblDiamondStock`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondStock.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int?` |
| VendorId | `int?` |
| LotId | `int?` |
| DiamondId | `int?` |
| DiamondName | `string` |
| VendorName | `string` |
| Status | `string` |
| PurchaseStatus | `bool` |
| LotName | `string` |
| ClientCode | `string` |
| DiamondShape | `string` |
| DiamondShapeName | `string` |
| DiamondClarity | `string` |
| DiamondClarityName | `string` |
| DiamondColour | `string` |
| DiamondColourName | `string` |
| DiamondSleve | `string` |
| DiamondSleveName | `string` |
| DiamondSize | `string` |
| DiamondSizeName | `string` |
| DiamondWeight | `string` |
| DiamondPieces | `string` |
| DiamondAmount | `string` |
| DiamondRate | `string` |
| DiamondPacket | `string` |
| DiamondPacketName | `string` |
| DiamondBox | `string` |
| DiamondBoxName | `string` |
| DiamondDescription | `string` |
| PurchaseId | `int?` |
| PurchaseItemId | `int?` |
| SieveGroup | `string` |
| SizeGroup | `string` |
| WeightGroup | `string` |
| WeightGroupId | `int?` |
| SieveGroupId | `int?` |
| DiamondNameId | `int?` |
| SizeGroupId | `int?` |
| PurchaseDiamondItemId | `int?` |

### `tblDiamondStockSummery`

Entity `tblDiamondStockSummery`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblDiamondStockSummery.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| SieveGroup | `string` |
| DiamondName | `string` |
| SizeGroup | `string` |
| WeightGroup | `string` |
| WeightGroupId | `int?` |
| SieveGroupId | `int?` |
| DiamondNameId | `int?` |
| SizeGroupId | `int?` |
| TotalDiamondWeight | `string` |
| TotalDiamondAmount | `string` |
| TotalDiamondPieces | `string` |
| Status | `string` |
| BranchId | `int?` |

### `tblLabelledStock`

Entity `tblLabelledStock`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLabelledStock.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PurchaseId | `int?` |
| LotNumber | `string` |
| ProductTitle | `string` |
| ItemCode | `string` |
| HSNCode | `string` |
| Description | `string` |
| ProductCode | `string` |
| MetalName | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| PurityId | `int` |
| Colour | `string` |
| Size | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| WeightCategory | `decimal?` |
| CollectionName | `string` |
| OccassionName | `string` |
| Gender | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MakingFixedWastage | `string` |
| MakingPercentage | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneRatePerPiece | `string` |
| StoneWeightType | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneCategory | `string` |
| DiamondCategory | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| Featured | `string` |
| Pieces | `string` |
| HallmarkAmount | `string` |
| HUIDCode | `string` |
| CertificateNo | `string` |
| MRP | `string` |
| VendorId | `int` |
| BoxId | `int` |
| TIDNumber | `string` |
| RFIDCode | `string` |
| SearchQuery | `string` |
| Images | `string` |
| BlackBeads | `string` |
| Height | `string` |
| Width | `string` |
| OrderedItemId | `string` |
| OrderNo | `string` |
| UrdNo | `string` |
| UrdId | `int?` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| MetalRate | `string` |
| DeptId | `int` |
| PurchaseCost | `string` |
| Margin | `string` |
| BranchName | `string` |
| BoxName | `string` |
| EstimatedDays | `string` |
| OfferPrice | `string` |
| Rating | `string` |
| SKU | `string` |
| SKUId | `int` |
| Ranking | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeId | `int` |
| UpdatedFrom | `string` |
| count | `int` |
| Quantity | `int` |
| MetalId | `int` |
| WarehouseId | `int` |
| TaxId | `int` |
| TaxPercentage | `string` |
| OtherWeight | `string` |
| PouchWeight | `string` |
| PurityName | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| FinePercent | `string` |
| WastagePercent | `string` |
| PacketId | `int` |
| SalesmanId | `int?` |
| CollectionId | `int?` |
| CollectionNameSKU | `string` |
| PackingWeight | `decimal?` |
| TotalWeight | `decimal?` |
| DiamondSleveName | `string` |
| DiamondSizeName | `string` |
| DiamondRate | `string` |
| DiamondAmount | `string` |
| DiamondBoxName | `string` |
| DiamondPacketName | `string` |
| HexCode | `string` |
| SoldDate | `DateTime?` |
| BulkOrderNo | `string` |
| PurchasedWastageWt | `string` |
| BulkOrderId | `int?` |
| UserId | `int?` |
| LabelGroupId | `int?` |
| VideoUrl | `string` |
| StockCode | `string` |
| Year | `string` |
| DiamondStockSummeryId | `int?` |
| DiamondPacketId | `int?` |
| DiamondBoxId | `int?` |
| DiamondSieveId | `int?` |
| DiamondSieveGroupId | `int?` |
| DiamondSizeGroupId | `int?` |
| DiamondWeightGroupId | `int?` |
| DiamondNameId | `int?` |
| PurchaseItemId | `int?` |
| DiamondName | `string` |
| IsLooseDiamond | `bool?` |
| UnlabelledStockId | `int?` |
| IsLooseStone | `bool?` |
| StoneStockSummeryId | `int?` |
| StoneId | `int?` |
| StoneShapeId | `int?` |
| StoneColourId | `int?` |
| StoneSizeId | `int?` |
| StoneSellRate | `string` |
| StoneAmount | `string` |
| StoneName | `string` |
| StoneSizeGroupId | `int?` |
| StoneSizeGroupName | `string` |
| StoneWeightGroupId | `int?` |
| StoneWeightGroupName | `string` |
| IsUnlabelled | `bool?` |
| MakingCodeName | `string` |
| MakingCodeValue | `int?` |
| RatePerGram | `string` |
| FromDate | `DateTime?` |
| ToDate | `DateTime?` |
| PageNumber | `int` |
| PageSize | `int` |
| ListType | `string` |
| SquareItemId | `string` |
| SquareVariationId | `string` |
| SquareSku | `string` |
| SquareSyncedOn | `DateTime?` |

Relations: ItemCodes : List<string>; StoneDetails : ICollection<tblStoneDetails>; DiamondDetails : ICollection<tblDiamondDetails>

### `tblLabelStockSearchItem`

Entity `tblLabelStockSearchItem`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLabelStockSearchItem.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SearchSessionId | `Guid` |
| BatchId | `Guid` |
| BatchNo | `int` |
| ClientCode | `string` |
| ItemCode | `string` |
| RFIDCode | `string` |
| TIDNumber | `string` |
| LabelledStockId | `int?` |
| ProductTitle | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| DesignName | `string` |
| PurityName | `string` |
| GrossWeight | `decimal?` |
| NetWeight | `decimal?` |
| MRP | `string` |
| Images | `string` |
| Status | `string` |
| BranchId | `int?` |
| BranchName | `string` |
| CounterId | `int?` |
| CounterName | `string` |
| BoxId | `int?` |
| BoxName | `string` |
| ScannedAt | `DateTime?` |
| Notes | `string` |

### `tblLabelStockSearchSession`

Entity `tblLabelStockSearchSession`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLabelStockSearchSession.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| SearchSessionId | `Guid` |
| SessionName | `string` |
| ClientCode | `string` |
| BranchId | `int?` |
| BranchName | `string` |
| CounterId | `int?` |
| CounterName | `string` |
| UserId | `int?` |
| DeviceCode | `string` |
| TotalItems | `int` |
| TotalGrossWeight | `decimal` |
| TotalNetWeight | `decimal` |

### `tblLotAuditReport`

Entity `tblLotAuditReport`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLotAuditReport.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PurchaseEntryDate | `string` |
| PurchaseTotalWt | `string` |
| PurchasePackingWt | `string` |
| PurchaseGrossWt | `string` |
| PurchaseNetWt | `string` |
| VendorName | `string` |
| LotNumber | `string` |
| StockTotalWt | `string` |
| StockPackingWt | `string` |
| StockGrossWt | `string` |
| StockNetWt | `string` |
| Remark | `string` |
| IsApproved | `bool` |
| Difference | `string` |
| ClientCode | `string` |
| SaleGrossWt | `string` |
| SaleQuantity | `string` |
| NetWtDifference | `string` |
| Quantity | `string` |

### `tblMatchQuantity`

Entity `tblMatchQuantity`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblMatchQuantity.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| ItemCode | `string?` |
| GrossWeight | `decimal?` |
| NetWeight | `decimal?` |
| Pieces | `int?` |
| MatchQty | `int?` |
| CounterId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |

### `tblRFID`

Entity `tblRFID`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRFID.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BarcodeNumber | `string` |
| TidValue | `string` |
| ClientCode | `string` |

### `tblRFIDdetails`

Entity `tblRFIDdetails`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRFIDdetails.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| DeviceId | `string` |
| TIDValue | `string` |
| RFIDCode | `string` |

### `tblRFIDThirdParty`

Entity `tblRFIDThirdParty`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRFIDThirdParty.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| BarcodeNumber | `string` |
| TID | `string` |
| ClientCode | `string` |
| DeviceName | `string` |

### `tblStockHistory`

Entity `tblStockHistory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStockHistory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| LabelledStockId | `int` |
| ProductTitle | `string` |
| ItemCode | `string` |
| HSNCode | `string` |
| Description | `string` |
| ProductCode | `string` |
| MetalName | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| PurityId | `int` |
| Colour | `string` |
| Size | `string` |
| GrossWt | `string` |
| NetWt | `string` |
| WeightCategory | `decimal?` |
| CollectionName | `string` |
| OccassionName | `string` |
| Gender | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MakingFixedWastage | `string` |
| MakingPercentage | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneRatePerPiece | `string` |
| StoneWeightType | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneCategory | `string` |
| DiamondCategory | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| Featured | `string` |
| Pieces | `string` |
| HallmarkAmount | `string` |
| HUIDCode | `string` |
| MRP | `string` |
| VendorId | `int` |
| BoxId | `int` |
| TIDNumber | `string` |
| RFIDCode | `string` |
| Images | `string` |
| BlackBeads | `string` |
| Height | `string` |
| Width | `string` |
| OrderedItemId | `string` |
| OrderNo | `string` |
| UrdNo | `string` |
| UrdId | `int?` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| MetalRate | `string` |
| LotNumber | `string` |
| DeptId | `int` |
| PurchaseCost | `string` |
| Margin | `string` |
| BranchName | `string` |
| BoxName | `string` |
| EstimatedDays | `string` |
| OfferPrice | `string` |
| Rating | `string` |
| SKU | `string` |
| SKUId | `int` |
| Ranking | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| Status | `string` |
| StockStatus | `string` |
| ClientCode | `string` |
| EmployeeId | `int` |
| UpdatedFrom | `string` |
| count | `int` |
| Quantity | `int` |
| MetalId | `int` |
| WarehouseId | `int` |
| TaxId | `int` |
| TaxPercentage | `string` |
| OtherWeight | `string` |
| PouchWeight | `string` |
| PurityName | `string` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| TagWeight | `string` |
| FindingWeight | `string` |
| LanyardWeight | `string` |
| FinePercent | `string` |
| WastagePercent | `string` |
| PacketId | `int` |
| SalesmanId | `int?` |
| CollectionId | `int?` |
| CollectionNameSKU | `string` |
| PackingWeight | `decimal?` |
| TotalWeight | `decimal?` |
| DiamondSleveName | `string` |
| DiamondSizeName | `string` |
| DiamondRate | `string` |
| DiamondAmount | `string` |
| DiamondBoxName | `string` |
| DiamondPacketName | `string` |
| HexCode | `string` |
| SoldDate | `DateTime?` |
| BulkOrderNo | `string` |
| BulkOrderId | `int?` |
| StockUpdateDate | `DateTime?` |
| DiamondDeduct | `string` |

### `tblStockTransferDetail`

Entity `tblStockTransferDetail`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStockTransferDetail.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StockTransferMasterId | `int` |
| StockId | `int` |
| IsApproved | `bool?` |
| RequestStatus | `int?` |
| StockTransferCancel | `int?` |

### `tblStockTransferMaster`

Entity `tblStockTransferMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStockTransferMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StockTransferTypeId | `int` |
| StockType | `string` |
| Source | `int` |
| Destination | `int` |
| TransferByEmployee | `string` |
| TransferedToBranch | `string` |
| ReceivedByEmployee | `string` |
| Remarks | `string` |
| ClientCode | `string` |
| Direction | `int` |
| TransferToEmployee | `string` |
| StockTransferDate | `string` |
| StockTransferCancel | `int?` |

### `tblStockTransferTypes`

Entity `tblStockTransferTypes`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStockTransferTypes.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| TransferType | `string` |
| ClientCode | `string` |

### `tblStockVerification`

Entity `tblStockVerification`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStockVerification.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ItemCode | `string` |
| ClientCode | `string` |
| Status | `string` |
| CounterId | `int?` |
| CategoryId | `int?` |
| ProductId | `int?` |
| DesignId | `int?` |
| PurityId | `int?` |
| CompanyId | `int?` |
| BranchId | `int?` |
| CounterName | `string` |
| CategoryName | `string` |
| ProductName | `string` |
| DesignName | `string` |
| PurityName | `string` |
| CompanyName | `string` |
| BranchName | `string` |
| GrossWeight | `decimal?` |
| NetWeight | `decimal?` |
| Quantity | `int?` |
| TIDNumber | `string` |
| RFIDCode | `string` |
| BoxId | `int?` |
| BoxName | `string` |
| PocketId | `int?` |
| ScanBatchId | `Guid?` |
| DeviceId | `int?` |
| DeviceCode | `string` |
| DeviceName | `string` |
| CounterNumber | `string` |
| BranchAddress | `string` |

### `tblStoneStock`

Entity `tblStoneStock`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStoneStock.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| CustomerId | `int` |
| BranchId | `int?` |
| VendorId | `int` |
| LotId | `int` |
| LotName | `string` |
| ClientCode | `string` |
| VendorName | `string` |
| Status | `bool` |
| PurchaseStatus | `bool` |
| StoneName | `string` |
| StoneNameId | `int?` |
| StoneShapeId | `int?` |
| StoneShapeName | `string` |
| StoneSizeId | `int?` |
| StoneSizeName | `string` |
| StoneColourId | `int?` |
| StoneColourName | `string` |
| SizeGroupId | `int?` |
| SizeGroup | `string` |
| StoneWeight | `string` |
| StonePieces | `string` |
| StoneRate | `string` |
| StoneAmount | `string` |
| StonePacket | `string` |
| StonePacketName | `string` |
| StoneBox | `string` |
| StoneBoxName | `string` |
| PurchaseItemId | `int?` |
| PurchaseId | `int?` |
| StoneDescription | `string` |

### `tblStoneStockSummery`

Entity `tblStoneStockSummery`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblStoneStockSummery.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| StoneName | `string` |
| StoneNameId | `int?` |
| SizeGroup | `string` |
| SizeGroupId | `int?` |
| ClientCode | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| Status | `bool` |
| BranchId | `int?` |

### `tblUnlabelledStock`

Entity `tblUnlabelledStock`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUnlabelledStock.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ProductTitle | `string` |
| GroupCode | `string` |
| HSNCode | `string` |
| Description | `string` |
| ProductCode | `string` |
| MetalName | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| PurityId | `int` |
| Colour | `string` |
| Size | `string` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| CollectionName | `string` |
| OccasionName | `string` |
| Gender | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MakingFixedWastage | `string` |
| MakingPercentage | `string` |
| TotalStoneWeight | `string` |
| TotalStoneAmount | `string` |
| TotalStonePieces | `string` |
| TotalDiamondWeight | `string` |
| TotalDiamondPieces | `string` |
| TotalDiamondAmount | `string` |
| Featured | `string` |
| Pieces | `string` |
| HallmarkAmount | `string` |
| HUIDCode | `string` |
| MRP | `string` |
| VendorId | `int` |
| BoxId | `int` |
| TIDNumber | `string` |
| RFIDCode | `string` |
| Quantity | `string` |
| Images | `string` |
| BlackBeads | `string` |
| Height | `string` |
| Width | `string` |
| OrderedItemId | `string` |
| CuttingGrossWt | `string` |
| CuttingNetWt | `string` |
| MetalRate | `string` |
| LotNumber | `string` |
| DeptId | `int` |
| PurchaseCost | `string` |
| Margin | `string` |
| BranchName | `string` |
| BoxName | `string` |
| EstimatedDays | `string` |
| OfferPrice | `string` |
| Rating | `string` |
| SKU | `string` |
| Ranking | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| Status | `string` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| UpdatedFrom | `string` |
| FinePercentage | `string` |
| WastagePercentage | `string` |
| FinePlusWastageWeight | `string` |
| MetalId | `int` |
| WarehouseId | `int` |
| DiamondSize | `string` |
| DiamondWeight | `string` |
| DiamondPurchaseRate | `string` |
| DiamondSellRate | `string` |
| DiamondClarity | `string` |
| DiamondColour | `string` |
| DiamondShape | `string` |
| DiamondCut | `string` |
| DiamondSettingType | `string` |
| DiamondCertificate | `string` |
| DiamondPieces | `string` |
| DiamondPurchaseAmount | `string` |
| DiamondSellAmount | `string` |
| DiamondDescription | `string` |
| ClipWeight | `string` |
| ClipQuantity | `string` |
| SKUId | `int` |
| FinePercent | `string` |
| WastagePercent | `string` |
| PacketId | `int` |
| SalesmanId | `int?` |
| StoneColour | `string` |
| StoneShape | `string` |
| StoneSize | `string` |
| StoneRatePerPiece | `string` |
| StoneWeightType | `string` |
| StoneCertificate | `string` |
| StoneSettingType | `string` |
| StoneCategory | `string` |
| DiamondCategory | `string` |
| TotalWt | `string` |
| PackingWt | `string` |
| PageNumber | `int?` |
| PageSize | `int?` |
| FromDate | `string?` |
| ToDate | `string?` |
| SearchQuery | `string?` |

### `tblUnlabelledStockSummery`

Entity `tblUnlabelledStockSummery`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUnlabelledStockSummery.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| PurityId | `int` |
| DesignId | `int` |
| BranchId | `int` |
| CounterId | `int` |
| PackingWt | `string` |
| TotalWt | `string` |
| PacketId | `int` |
| VendorId | `int` |
| BoxId | `int` |
| Quantity | `string` |
| CompanyId | `int` |
| Status | `string` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| TotalDiamondWeight | `string` |
| TotalStoneWeight | `string` |
| TotalStonePieces | `string` |
| TotalDiamondPieces | `string` |
| Pieces | `string` |

### `tblUnlabelledStockSummeryCopy`

Entity `tblUnlabelledStockSummeryCopy`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUnlabelledStockSummeryCopy.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| CategoryId | `int` |
| ProductId | `int` |
| PurityId | `int` |
| DesignId | `int` |
| BranchId | `int` |
| CounterId | `int` |
| PackingWt | `string` |
| TotalWt | `string` |
| PacketId | `int` |
| VendorId | `int` |
| BoxId | `int` |
| Quantity | `string` |
| CompanyId | `int` |
| Status | `string` |
| TotalGrossWt | `string` |
| TotalNetWt | `string` |
| TotalDiamondWeight | `string` |
| TotalStoneWeight | `string` |
| TotalStonePieces | `string` |
| TotalDiamondPieces | `string` |
| Pieces | `string` |

---

## Users, roles, and permissions

Login identity is AspNetUsers. Screen access is a second system: RMRoles, RMPage, RMPagePermissions, and field-level RMPagePermissionsFields. tblUser is the ERP user profile (often 80+ columns). tblRole is the older role list.

### `AccessRequestLog`

Entity `AccessRequestLog`. Inherits `BaseModel`. Source: `DataTransferObject\Models\AccessRequestLog.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| ModuleName | `string` |
| ApproversEmployeeCode | `string` |
| ApprovalReason | `string` |
| ApprovalDescription | `string` |
| ApprovalStatus | `string` |

### `ActivityLog`

Entity `ActivityLog`. Inherits `BaseModel`. Source: `DataTransferObject\Models\ActivityLog.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| ModuleName | `string` |
| ActivityOldString | `string` |
| ActivityNewString | `string` |
| ActivityReason | `string` |
| ActivityDescription | `string` |
| ApproversEmployeeCode | `string` |
| ApprovalStatus | `string` |

### `DefaultRMRoles`

Entity `DefaultRMRoles`. Inherits `BaseModel`. Source: `DataTransferObject\Models\DefaultRMRoles.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| RoleId | `int` |
| RoleName | `string` |
| RoleDescription | `string` |
| ClientCode | `string` |

### `RMPage`

Entity `RMPage`. Inherits `BaseModel`. Source: `DataTransferObject\Models\RMPage.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PageId | `int` |
| PageName | `string` |
| PageDisplayName | `string` |
| PageDescription | `string` |
| ClientCode | `string` |
| Create | `bool?` |
| Edit | `bool?` |
| Delete | `bool?` |
| Full | `bool?` |
| isMobView | `bool?` |

### `RMPageModules`

Entity `RMPageModules`. Inherits `BaseModel`. Source: `DataTransferObject\Models\ViewModel\RMPageModules.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PageId | `int` |
| PageName | `string` |
| PageDisplayName | `string` |
| PageDescription | `string` |
| ClientCode | `string` |
| Create | `bool?` |
| Edit | `bool?` |
| Delete | `bool?` |
| Full | `bool?` |
| isMobView | `bool?` |

### `RMPagePermissions`

Entity `RMPagePermissions`. Inherits `BaseModel`. Source: `DataTransferObject\Models\RMPagePermissions.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| PermissionId | `string` |
| PageId | `int?` |
| UserId | `int?` |
| RoleId | `int?` |
| PagePermission | `string` |
| keyControl | `string` |
| ControlLabel | `string` |
| ControlPlaceholder | `string` |
| ControlPriority | `int?` |
| ControlType | `string` |
| ControlVisibility | `string` |
| ControlPlace | `string` |
| ClientCode | `string` |
| Create | `bool?` |
| Edit | `bool?` |
| Delete | `bool?` |
| Full | `bool?` |
| isMobView | `bool?` |

### `RMPagePermissionsFields`

Entity `RMPagePermissionsFields`. Inherits `BaseModel`. Source: `DataTransferObject\Models\ViewModel\RMPagePermissionsFields.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| PermissionId | `string` |
| UserId | `int` |
| RoleId | `int` |
| PageId | `int` |
| PagePermission | `string` |
| keyControl | `string` |
| ControlLabel | `string` |
| ControlPlaceholder | `string` |
| ControlPriority | `int` |
| ControlType | `string` |
| ControlVisibility | `string` |
| ControlPlace | `string` |

### `RMRoles`

Entity `RMRoles`. Inherits `BaseModel`. Source: `DataTransferObject\Models\RMRoles.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| RoleId | `int` |
| ClientCode | `string` |
| RoleName | `string` |
| RoleDescription | `string` |

### `RMUserPermissions`

Entity `RMUserPermissions`. Inherits `BaseModel`. Source: `DataTransferObject\Models\RMUserPermissions.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| UserId | `int?` |
| RoleId | `int?` |
| PermissionId | `string` |
| ClientCode | `string` |

### `tblCustomerModuleUserFieldAccess`

Entity `tblCustomerModuleUserFieldAccess`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomModule.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserId | `int` |
| ModuleId | `int` |
| FieldBlock | `string` |
| FieldKey | `string` |
| FieldName | `string` |
| Sequence | `int` |
| Type | `string` |
| Placeholder | `string` |
| Visibility | `string` |

### `tblCustomModule`

Entity `tblCustomModule`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblCustomModule.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| Icon | `string` |
| Name | `string` |
| MainModule | `string` |
| ModuleDisabledFromMain | `bool` |
| ModuleHideFromMain | `bool` |
| Status | `string` |
| Plains | `string` |

### `tblFaceLogin`

Entity `tblFaceLogin`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblFaceLogin.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| UserId | `int` |
| EmployeeId | `int?` |
| ClientCode | `string` |
| Name | `string` |
| Username | `string` |
| BranchId | `int?` |
| UserType | `string` |
| EmployeeJson | `string` |
| Width | `int` |
| Height | `int` |
| FaceWidth | `int` |
| FaceHeight | `int` |
| Top | `int` |
| Left | `int` |
| Right | `int` |
| Bottom | `int` |
| SmilingProbability | `double` |
| LeftEyeOpenProbability | `double` |
| RightEyeOpenProbability | `double` |
| FaceTimestamp | `string` |
| FaceTimeMs | `long` |
| Embedding | `string` |

### `tblLogReport`

Entity `tblLogReport`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblLogReport.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| Date | `string` |
| DayIn | `string` |
| DayOut | `string` |
| Location | `string` |
| Remarks | `string` |
| UserId | `int` |
| Username | `string` |
| FirstName | `string` |
| LastName | `string` |

### `tblModules`

Entity `tblModules`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblModules.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| RMUserPermissionId | `int` |
| PageId | `int?` |
| PageName | `string` |
| PageDisplayName | `string` |
| PagePermission | `string` |
| RoleId | `int?` |
| PermissionId | `string` |
| ClientCode | `string` |
| menuPath | `string` |
| isInMenu | `bool?` |
| Create | `bool?` |
| Edit | `bool?` |
| Delete | `bool?` |
| Full | `bool?` |
| isMobView | `bool?` |

Relations: UserPermission : tblUserPermissions; PageControls : List<tblPageControls>

### `tblNotification`

Entity `tblNotification`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblNotification.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| RequestId | `int?` |
| Date | `string` |
| RequestType | `string` |
| Module | `string` |
| Description | `string` |
| Status | `string` |
| ApprovedBy | `string` |
| Remaks | `string` |
| ApprovedByUserId | `int?` |
| ApprovedByUserName | `string` |
| UserId | `int?` |
| Username | `string` |
| FirstName | `string` |
| LastName | `string` |
| RFIDCode | `string` |
| ItemCode | `string` |
| Action | `string` |

### `tblNotificationRead`

Entity `tblNotificationRead`. Source: `DataTransferObject\Models\tblNotificationRead.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| ClientCode | `string` |
| Message | `string` |
| Type | `string` |
| BranchId | `int?` |
| DesignId | `int?` |
| SKUId | `int?` |
| IsRead | `bool` |
| ReadOn | `DateTime` |

### `tblPageControls`

Entity `tblPageControls`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblPageControls.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ModuleId | `int` |
| Key | `string` |
| Label | `string` |
| Placeholder | `string` |
| Priority | `int` |
| Type | `string` |
| Visibility | `string` |
| Place | `string` |
| Size | `string` |

Relations: Module : tblModules

### `tblProductActivity`

Entity `tblProductActivity`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblProductActivity.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| Date | `string` |
| RFIDCode | `string` |
| ItemCode | `string` |
| Action | `string` |
| ApprovedBy | `string` |
| ApprovedByUserId | `int?` |
| ApprovedByUserName | `string` |
| Module | `string` |
| Description | `string` |
| Status | `string` |
| UserId | `int?` |
| Username | `string` |
| FirstName | `string` |
| LastName | `string` |

### `tblRequest`

Entity `tblRequest`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRequest.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| Date | `string` |
| RequestType | `string` |
| Module | `string` |
| Description | `string` |
| Status | `string` |
| ApprovedBy | `string` |
| Remarks | `string` |
| UserId | `int` |
| Username | `string` |
| FirstName | `string` |
| LastName | `string` |
| ApprovedByUserId | `int?` |
| ApprovedByUserName | `string` |

### `tblRMUserMaster`

Entity `tblRMUserMaster`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRMUserMaster.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| UserId | `int` |
| ClientCode | `string` |
| FirstName | `string` |
| LastName | `string` |
| Email | `string` |
| EmployeeId | `string` |
| Role | `string` |
| RoleId | `int` |
| ReportingTo | `string` |
| DefaultCompany | `string` |
| DefaultCompanyId | `int` |
| DefaultBranch | `string` |
| DefaultBranchId | `int` |
| DefaultCounter | `string` |
| DefaultCounterId | `int` |
| Username | `string` |
| Password | `string` |
| ConfirmPassword | `string` |
| DayIn | `string` |
| DayOut | `string` |
| LastLogin | `string` |
| CompanySelectionJson | `string` |
| BranchSelectionJson | `string` |
| CounterJson | `string` |
| SubscribeState | `bool` |
| LoginAccess | `bool` |
| SpecialUserAccess | `bool` |
| UserType | `string` |

### `tblRole`

Entity `tblRole`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRole.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| DepartmentId | `int` |
| Role | `string` |
| Description | `string` |

### `tblRoleSequence`

Entity `tblRoleSequence`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblRoleSequence.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| RoleName | `string` |
| Sequence | `int?` |
| IsFixed | `bool?` |
| CreatedBy | `string` |
| ModifiedBy | `string` |

### `tblUser`

Entity `tblUser`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUser.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| FirstName | `string` |
| LastName | `string` |
| Email | `string` |
| EmployeeId | `int?` |
| Role | `string` |
| CustomRole | `string` |
| RoleId | `int?` |
| ReportingTo | `string` |
| IsUpdate | `int?` |
| DefaultCompany | `string` |
| DefaultCompanyId | `int?` |
| DefaultBranch | `string` |
| DefaultBranchId | `int?` |
| DefaultCounter | `string` |
| DefaultCounterId | `int?` |
| Username | `string` |
| Password | `string` |
| ConfirmPassword | `string` |
| DayIn | `string` |
| DayOut | `string` |
| LastLogin | `string` |
| CompanySelectionJson | `string` |
| BranchSelectionJson | `string` |
| CounterJson | `string` |
| GSTSelectionJson | `string` |
| SubscribeState | `bool?` |
| LoginAccess | `bool?` |
| SpecialUserAccess | `bool?` |
| UserType | `string` |
| Town | `string` |
| StreetAddress | `string` |
| City | `string` |
| State | `string` |
| Country | `string` |
| AadharNo | `string` |
| PanNo | `string` |
| DateOfBirth | `string` |
| Gender | `string` |
| Designation | `string` |
| WorkLocation | `string` |
| Department | `string` |
| BankName | `string` |
| AccountName | `string` |
| BankAccountNo | `string` |
| BranchName | `string` |
| IfscCode | `string` |
| JoiningDate | `string` |
| Salary | `string` |
| SeatingLocation | `string` |
| FinancialYear | `string` |
| LabelFormat | `string` |
| InvoiceFormat | `string` |
| SuperAdmin | `int?` |
| Counter | `string` |
| RDPurchaseFormat | `string` |
| CompanyNo | `string` |
| BranchNo | `string` |
| CompCode | `string` |
| BranchCode | `string` |
| EmployeeCode | `string` |
| MobileNumber | `string` |
| Password2 | `string` |
| IsGstOnItem | `bool?` |
| ManualAdjustmentMode | `string` |
| PurLotAuditReportAccess | `bool?` |
| DirectPurToStock | `bool?` |
| AllowAssignLot | `bool?` |
| CategoryRatesDashborad | `bool?` |
| OrderAppointment | `bool?` |
| CustomOrdersDashborad | `bool?` |
| StatisticsDashborad | `bool?` |
| SampleOutDashborad | `bool?` |
| PendingRepairsDashborad | `bool?` |
| CustomerBalanceDashborad | `bool?` |
| AllowInternalStockTransfer | `bool?` |
| AllowExternalStockTransfer | `bool?` |
| UserPermissionRoleId | `int?` |
| UserPermissionRole | `string` |
| IsReconciliation | `bool?` |
| DeviceId | `string` |

### `tblUserLog`

Entity `tblUserLog`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUserLog.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| EmployeeCode | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| LoginStatus | `string` |
| LastLogin | `string` |
| CompanyLoginStatus | `string` |
| BranchLoginStatus | `string` |
| CounterLoginStatus | `string` |

### `tblUserLoginHistory`

Entity `tblUserLoginHistory`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUserLoginHistory.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| UserId | `int` |
| EmployeeId | `int?` |
| ClientCode | `string` |
| Username | `string` |
| Role | `string` |
| LoginDateTime | `DateTime` |
| IpAddress | `string` |
| DeviceId | `string` |
| UserAgent | `string` |
| Status | `string` |
| Remarks | `string` |

### `tblUserPermissions`

Entity `tblUserPermissions`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblUserPermissions.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| ClientCode | `string` |
| UserRole | `string` |
| PurLotAuditReportAccess | `bool?` |
| DirectPurToStock | `bool?` |
| AllowAssignLot | `bool?` |
| AllowInternalStockTransfer | `bool?` |
| AllowExternalStockTransfer | `bool?` |
| CategoryRatesDashborad | `bool?` |
| OrderAppointment | `bool?` |
| CustomOrdersDashborad | `bool?` |
| StatisticsDashborad | `bool?` |
| SampleOutDashborad | `bool?` |
| PendingRepairsDashborad | `bool?` |
| CustomerBalanceDashborad | `bool?` |

Relations: Modules : List<tblModules>

---

## Vendors

Supplier and karigar master (tblVender) and the metal tounch agreed with that vendor. Issue, rate-cut, and return tables are in the transactions module.

### `tblVender`

Entity `tblVender`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVender.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| VendorCode | `string` |
| VendorName | `string` |
| VendorPanNo | `string` |
| ContactNo | `string` |
| Email | `string` |
| Address | `string` |
| State | `string` |
| City | `string` |
| Country | `string` |
| FirmName | `string` |
| FirmDetails | `string` |
| GSTNo | `string` |
| CGSTNo | `string` |
| VendorType | `string` |
| OnlineStatus | `string` |
| BalanceAmt | `string` |
| FineSilver | `string` |
| FineGold | `string` |
| InwardNo | `string` |
| AdvanceAmt | `string` |
| InwardGold | `string` |
| InwardSilver | `string` |
| ClientCode | `string` |
| CustomerId | `int` |
| AddToCustomer | `bool` |
| AadharNumber | `string` |
| ShortName | `string` |
| Remarks | `string` |
| Street | `string` |
| Area | `string` |
| Town | `string` |
| Pincode | `string` |
| Rateofinterest | `string` |
| CustomerCreditPeriod | `string` |
| KarigarType | `string` |

### `tblVendorTounch`

Entity `tblVendorTounch`. Inherits `BaseModel`. Source: `DataTransferObject\Models\tblVendorTounch.cs`.

| Column | Type |
| --- | --- |
| Id | `int` |
| CreatedOn | `DateTime` |
| LastUpdated | `DateTime` |
| StatusType | `bool` |
| VendorId | `int` |
| CategoryId | `int` |
| PurityId | `int` |
| ProductId | `int` |
| DesignId | `int` |
| ClientCode | `string` |
| WastageWt | `string` |
| MakingFixedAmt | `string` |
| MakingPerGram | `string` |
| MakingFixedWastage | `string` |
| MakingPercentage | `string` |
| StockKeepingUnit | `string` |
| CompanyId | `int` |
| CounterId | `int` |
| BranchId | `int` |
| EmployeeId | `int` |
| FinePure | `bool` |
| DiamondSizeWeightRateTemplateName | `string` |
| DiamondSizeWeightRateTemplateId | `int?` |
| FinePercentage | `decimal` |

