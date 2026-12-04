# Sparkle ERP API reference

Read [README.md](README.md) first for how these modules fit together. Table columns are in [TABLES.md](TABLES.md).

Source controllers: `GoldStringWebApp/Controllers`.
Almost every business call is **POST** with a JSON body. Property names stay PascalCase (`PropertyNamingPolicy = null`).
Typical JSON envelope when the action uses `ApiResponse<T>`: `{ Success, Message, Data }`. Many older actions return `Ok(result)` or `Ok(new { success, message })` directly.
Auth is JWT bearer (`Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`). Swagger UI is `/swagger`.

Endpoint count: **1156** across **38** controllers. Machine-readable copy: `apis.json`.

Not included: `CustomerDashBoardController` is an MVC `Controller` with no HTTP API actions. `WeatherForecastController` is the unused ASP.NET sample.

SignalR hubs:

- `/hubs/payment` — `SubscribeToPayment(clientCode, invoiceId, orderId)` / `UnsubscribeFromPayment`
- `/hubs/rfid` — `SubscribeToRFID(clientCode, deviceId)` / `UnsubscribeFromRFID`

## Controller index

| Controller | Endpoints | Base route |
| --- | ---: | --- |
| AdminController | 17 | (see section) |
| BoxRfidController | 12 | (see section) |
| CalenderMasterController | 18 | (see section) |
| ChatController | 3 | (see section) |
| ClientOnboardingController | 111 | (see section) |
| ContactFormController | 2 | (see section) |
| DemoRequestController | 4 | (see section) |
| DeviceController | 5 | (see section) |
| FaceLoginController | 3 | (see section) |
| InvoiceController | 184 | (see section) |
| LabelStockSearchController | 18 | (see section) |
| LabelTemplatesController | 9 | (see section) |
| LeaveRequestController | 7 | (see section) |
| LocalDatabaseMigrationController | 8 | (see section) |
| MarkAttendanceController | 2 | (see section) |
| MasterController | 9 | (see section) |
| MissPunchRequestController | 5 | (see section) |
| OrderController | 47 | (see section) |
| PaymentGatewayConfigController | 6 | (see section) |
| PrintTemplateAutomationController | 31 | (see section) |
| PrintTemplatesController | 7 | (see section) |
| PrnLabelController | 4 | (see section) |
| ProductMasterController | 301 | (see section) |
| ProductScanController | 14 | (see section) |
| RefineryController | 21 | (see section) |
| ReportsController | 39 | (see section) |
| RFIDDeviceController | 14 | (see section) |
| RFIDLabelTemplateController | 6 | (see section) |
| RoleManagementController | 24 | (see section) |
| SampleInOutController | 13 | (see section) |
| ShiftTimeMasterController | 5 | (see section) |
| SquareCatalogController | 6 | (see section) |
| SquarePaymentController | 12 | (see section) |
| TransactionController | 97 | (see section) |
| UserManagementController | 57 | (see section) |
| VendorConversionController | 21 | (see section) |
| WATIController | 9 | (see section) |
| WhitebooksController | 5 | (see section) |

---

## AdminController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Admin/BackupAllDatabases` | BackupAllDatabases |  |
| POST | `api/Admin/BackupClientDatabase` | BackupClientDatabase | [FromBody] ClientBackupRequest model |
| POST | `api/Admin/change-status` | ChangeStockStatus | [FromBody] ChangeStockStatusRequest request |
| DELETE | `api/Admin/DeleteUser/{clientCode}` | DeleteUser | string clientCode |
| GET | `api/Admin/GetAllClientDetails` | GetAllClientDetails |  |
| GET | `api/Admin/GetAllSparkleClientOnboarding` | GetAllSparkleClientOnboarding |  |
| GET | `api/Admin/GetAllUsers` | GetAllUsers |  |
| GET | `api/Admin/GetSparkleUserByClientCode/{clientCode}` | GetSparkleUserByClientCode | string clientCode |
| GET | `api/Admin/GetUserByClientCode/{clientCode}` | GetUserByClientCode | string clientCode |
| GET | `api/Admin/GetUserContactByUsername` | GetUserContactByUsername | [FromQuery] string userName |
| GET | `api/Admin/GetUserContacts` | GetUserContacts | [FromQuery] bool onlyAdmins = false |
| POST | `api/Admin/Login` | Login | [FromBody] AdminLoginModel model |
| POST | `api/Admin/Register` | Register | [FromBody] AdminRegisterModel model |
| POST | `api/Admin/SendEmailToClient` | SendEmailToClient | [FromBody] AdminEmailRequest request |
| POST | `api/Admin/UpdateClientTidValue` | UpdateClientTidValue | [FromBody] UpdateTidValueRequest request |
| POST | `api/Admin/UpdateRfidType` | UpdateRfidType | [FromBody] UpdateRfidTypeRequest request |
| PUT | `api/Admin/UpdateUser` | UpdateUser | [FromBody] UpdateUserModel model |

---

## BoxRfidController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/BoxRfid/AddProductsToBox` | AddProductsToBox | [FromBody] AddProductsToBoxRequest request |
| POST | `api/BoxRfid/DeleteBoxAndUnbox` | DeleteBoxAndUnbox | [FromBody] DeleteBoxAndUnboxRequest request |
| POST | `api/BoxRfid/GetBoxContents` | GetBoxContents | [FromBody] GetBoxContentsRequest request |
| POST | `api/BoxRfid/GetBoxDetails` | GetBoxDetails | [FromBody] GetBoxDetailsRequest request |
| POST | `api/BoxRfid/GetBoxList` | GetBoxList | [FromBody] GetBoxListRequest request |
| POST | `api/BoxRfid/GetDetailsByRfidCode` | GetDetailsByRfidCode | [FromBody] GetDetailsByRfidRequest request |
| POST | `api/BoxRfid/GetDetailsByRfidCodes` | GetDetailsByRfidCodes | [FromBody] GetDetailsByRfidCodesRequest request |
| POST | `api/BoxRfid/RemoveProductsFromBox` | RemoveProductsFromBox | [FromBody] RemoveProductsFromBoxRequest request |
| POST | `api/BoxRfid/ScanReusableRfidTray` | ScanReusableRfidTray | [FromBody] ScanReusableRfidTrayRequest request |
| POST | `api/BoxRfid/ScanRfidTray` | ScanRfidTray | [FromBody] ScanRfidTrayRequest request |
| POST | `api/BoxRfid/TransferBoxProducts` | TransferBoxProducts | [FromBody] TransferBoxProductsRequest request |
| POST | `api/BoxRfid/UnboxAllProducts` | UnboxAllProducts | [FromBody] UnboxAllProductsRequest request |

---

## CalenderMasterController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/CalenderMaster/AddAnnouncement` | AddAnnouncement | [FromBody] AddAnnouncementRequest request |
| POST | `api/CalenderMaster/AddCalenderDeduction` | AddCalenderDeduction | AddCalenderDeductionRequest model |
| POST | `api/CalenderMaster/AddCalenderDeductionManager` | AddCalenderDeductionManager | AddCalenderDeductionManagerRequest model |
| POST | `api/CalenderMaster/AddHoliday` | AddHoliday | [FromBody] AddHolidayRequest request |
| POST | `api/CalenderMaster/DeleteAnnouncement` | DeleteAnnouncement | [FromBody] DeleteAnnouncementRequest request |
| POST | `api/CalenderMaster/DeleteCalenderDeduction` | DeleteCalenderDeduction | DeleteCalenderDeductionRequest model |
| POST | `api/CalenderMaster/DeleteCalenderDeductionManager` | DeleteCalenderDeductionManager | DeleteCalenderDeductionManagerRequest model |
| POST | `api/CalenderMaster/DeleteHoliday` | DeleteHoliday | [FromBody] DeleteHolidayRequest request |
| POST | `api/CalenderMaster/GetAllAnnouncement` | GetAllAnnouncement | [FromBody] GetAllAnnouncementRequest request |
| POST | `api/CalenderMaster/GetAllCalenderDeduction` | GetAllCalenderDeduction | GetAllCalenderDeductionRequest model |
| POST | `api/CalenderMaster/GetAllCalenderDeductionManager` | GetAllCalenderDeductionManager | GetAllCalenderDeductionManagerRequest model |
| POST | `api/CalenderMaster/GetAllHoliday` | GetAllHoliday | [FromBody] GetAllHolidayRequest request |
| POST | `api/CalenderMaster/GetCalenderDeductionById` | GetCalenderDeductionById | GetCalenderDeductionByIdRequest model |
| POST | `api/CalenderMaster/GetCalenderDeductionManagerById` | GetCalenderDeductionManagerById | GetCalenderDeductionManagerByIdRequest model |
| POST | `api/CalenderMaster/GetHolidayById` | GetHolidayById | [FromBody] GetHolidayByIdRequest request |
| POST | `api/CalenderMaster/UpdateCalenderDeduction` | UpdateCalenderDeduction | UpdateCalenderDeductionRequest model |
| POST | `api/CalenderMaster/UpdateCalenderDeductionManager` | UpdateCalenderDeductionManager | UpdateCalenderDeductionManagerRequest model |
| POST | `api/CalenderMaster/UpdateHoliday` | UpdateHoliday | [FromBody] UpdateHolidayRequest request |

---

## ChatController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Chat/CreateGroup` | CreateGroup | [FromBody] CreateGroupRequest request |
| POST | `api/Chat/GetMessages` | GetMessages | [FromBody] GetMessagesRequest request |
| POST | `api/Chat/SendMessage` | SendMessage | [FromBody] SendMessageRequest request |

---

## ClientOnboardingController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/ClientOnboarding/AddAccessRequestLog` | AddAccessRequestLog | AccessRequestLog model |
| POST | `api/ClientOnboarding/AddActivityLog` | AddActivityLog | ActivityLog model |
| POST | `api/ClientOnboarding/AddAdvertisementpoint` | AddAdvertisementpoint | AdvertisementPoints model |
| POST | `api/ClientOnboarding/AddBankMaster` | AddBankMaster | tblBankMaster tblBankMaster |
| POST | `api/ClientOnboarding/AddBranchMaster` | AddBranchMaster | tblBranchMaster tblBranchMaster |
| POST | `api/ClientOnboarding/AddClientLocation` | AddClientLocation | [FromBody] ClientLocationViewModel model |
| POST | `api/ClientOnboarding/AddClientOnboarding` | AddClientOnboardingAsync |  |
| POST | `api/ClientOnboarding/AddCompanyDetails` | AddCompanyDetailsAsync |  |
| POST | `api/ClientOnboarding/AddCounter` | AddCounter | tblCounter model |
| POST | `api/ClientOnboarding/AddCustomer` | AddCustomer | tblCustomer model |
| POST | `api/ClientOnboarding/AddDepartment` | AddDepartment | tblDepartment model |
| POST | `api/ClientOnboarding/AddEmployee` | AddEmployee | tblEmployee model |
| POST | `api/ClientOnboarding/AddMultipleBranchAndCounter` | AddMultipleBranchAndCounter | BulkBranchCounterRequest request |
| POST | `api/ClientOnboarding/AddRateConversion` | AddRateConversion | tblRateConversion model |
| POST | `api/ClientOnboarding/AddRoles` | AddRoles | tblRole model |
| POST | `api/ClientOnboarding/AddSubscription` | AddSubscription | tblSubscriptions model |
| POST | `api/ClientOnboarding/AddSubScriptionPlan` | AddSubScriptionPlan | SubscriptionPlans model |
| POST | `api/ClientOnboarding/AddTaxMaster` | AddTaxMaster | tblTaxMaster model |
| POST | `api/ClientOnboarding/AddTaxMasterNew` | AddTaxMasterNew | List<tblTaxMasterNew> model |
| POST | `api/ClientOnboarding/AddUser` | AddUser | tblUser model |
| POST | `api/ClientOnboarding/AddUserLog` | AddAUserLog | tblUserLog model |
| POST | `api/ClientOnboarding/ClientOnboardingLogin` | ClientOnboardingLogin | tblUser employee |
| POST | `api/ClientOnboarding/DeleteAccessRequestLog` | DeleteAccessRequestLog | AccessRequestLog model |
| POST | `api/ClientOnboarding/DeleteActivityLog` | DeleteActivityLog | ActivityLog model |
| POST | `api/ClientOnboarding/DeleteAdvertisementpoint` | DeleteAdvertisementpoint | AdvertisementPoints model |
| POST | `api/ClientOnboarding/DeleteBankMaster` | DeleteBankMaster | tblBankMaster bankMaster |
| POST | `api/ClientOnboarding/DeleteBranchMaster` | DeleteBranchMaster | tblBranchMaster branchMaster |
| POST | `api/ClientOnboarding/DeleteClientOnboarding` | DeleteClientOnboardingAsync | ClientOnboarding clientOnboarding |
| POST | `api/ClientOnboarding/DeleteCompanyInfo` | DeleteCompanyInfo | tblCompanyInfo companyInfo |
| POST | `api/ClientOnboarding/DeleteCounter` | DeleteCounter | tblCounter model |
| POST | `api/ClientOnboarding/DeleteCustomer` | DeleteCustomer | [FromBody] tblCustomer model |
| POST | `api/ClientOnboarding/DeleteDepartment` | DeleteDepartment | tblDepartment model |
| POST | `api/ClientOnboarding/DeleteEmployee` | DeleteEmployee | tblEmployee model |
| POST | `api/ClientOnboarding/DeleteRateConversion` | DeleteRateConversion | tblRateConversion model |
| POST | `api/ClientOnboarding/DeleteRoles` | DeleteRoles | tblRole model |
| POST | `api/ClientOnboarding/DeleteSubscription` | DeleteSubscription | tblSubscriptions model |
| POST | `api/ClientOnboarding/DeleteSubScriptionPlan` | DeleteSubScriptionPlan | SubscriptionPlans model |
| POST | `api/ClientOnboarding/DeleteTaxMaster` | DeleteTaxMaster | tblTaxMaster model |
| POST | `api/ClientOnboarding/DeleteTaxMasterNew` | DeleteTaxMasterNew | tblTaxMasterNew model |
| POST | `api/ClientOnboarding/DeleteUser` | DeleteUser | tblUser model |
| POST | `api/ClientOnboarding/DeleteUserLog` | DeleteUserLog | tblUserLog model |
| POST | `api/ClientOnboarding/GetAccessRequestLog` | GetAccessRequestLog | AccessRequestLog model |
| POST | `api/ClientOnboarding/GetAccessRequestLogById` | GetAccessRequestLogById | AccessRequestLog model |
| POST | `api/ClientOnboarding/GetActivityLogById` | GetActivityLogById | ActivityLog model |
| POST | `api/ClientOnboarding/GetAdvertisementpointById` | GetAdvertisementpointById | AdvertisementPoints model |
| POST | `api/ClientOnboarding/GetAllActivityLog` | GetAllActivityLog | ActivityLog model |
| GET | `api/ClientOnboarding/GetAllAdvertisementpoint` | GetAllAdvertisementpoint |  |
| POST | `api/ClientOnboarding/GetAllBankMaster` | GetAllBankMaster | tblBankMaster tblBankMaster |
| POST | `api/ClientOnboarding/GetAllBranchMaster` | GetAllBranchMaster | tblBranchMaster model |
| GET | `api/ClientOnboarding/GetAllClients` | GetAllClients |  |
| POST | `api/ClientOnboarding/GetAllCompanyDetails` | GetAllCompanyDetails | tblCompanyInfo model |
| POST | `api/ClientOnboarding/GetAllCounters` | GetAllDepartment | tblCounter model |
| POST | `api/ClientOnboarding/GetAllCustomer` | GetAllCustomer | [FromBody] tblCustomer model |
| POST | `api/ClientOnboarding/GetAllDepartment` | GetAllDepartment | tblDepartment model |
| POST | `api/ClientOnboarding/GetAllEmployee` | GetAllEmployee | tblEmployee model |
| POST | `api/ClientOnboarding/GetAllRateConversion` | GetAllRateConversion | tblRateConversion model |
| POST | `api/ClientOnboarding/GetAllRoles` | GetAllRoles | tblRole model |
| GET | `api/ClientOnboarding/GetAllSubscription` | GetAllSubscription |  |
| GET | `api/ClientOnboarding/GetAllSubScriptionPlan` | GetSubScriptionPlan |  |
| POST | `api/ClientOnboarding/GetAllTaxMaster` | GetTaxMaster | tblTaxMaster model |
| POST | `api/ClientOnboarding/GetAllTaxMasterNew` | GetAllTaxMasterNew | tblTaxMasterNew model |
| POST | `api/ClientOnboarding/GetAllUser` | GetAllUser | [FromBody] tblUser model |
| POST | `api/ClientOnboarding/GetAllUserLog` | GetUserLog | tblUserLog model |
| POST | `api/ClientOnboarding/GetAppVersionConfig` | GetAppVersionConfig | [FromBody] AppVersionConfigGetRequest request |
| POST | `api/ClientOnboarding/GetBankMasterById` | GetBankMasterById | tblBankMaster model |
| POST | `api/ClientOnboarding/GetBranchMasterById` | GetBranchMasterById | tblBranchMaster model |
| POST | `api/ClientOnboarding/GetClientBasicByClientCode` | GetClientBasicByClientCode | [FromBody] ClientByCodeRequest model |
| POST | `api/ClientOnboarding/GetClientFullDetailsByClientCode` | GetClientFullDetailsByClientCode | [FromBody] ClientByCodeRequest model |
| POST | `api/ClientOnboarding/GetClientLocations` | GetClientLocations | [FromBody] ClientLocationViewModel model |
| POST | `api/ClientOnboarding/GetClientLoginAndPlanByClientCode` | GetClientLoginAndPlanByClientCode | [FromBody] ClientByCodeRequest model |
| POST | `api/ClientOnboarding/GetClientOnboardingById` | GetClientOnboardingById | ClientOnboarding clientOnboarding |
| POST | `api/ClientOnboarding/GetCompanyDetailsById` | GetCompanyDetailsById | tblCompanyInfo model |
| POST | `api/ClientOnboarding/GetCounterById` | GetCounterById | tblCounter model |
| POST | `api/ClientOnboarding/GetCustomerById` | GetCustomerById | [FromBody] tblCustomer model |
| POST | `api/ClientOnboarding/GetDepartmentById` | GetDepartmentById | tblDepartment model |
| POST | `api/ClientOnboarding/GetEmployeeById` | GetEmployeeById | tblEmployee model |
| POST | `api/ClientOnboarding/GetRateConversionById` | GetRateConversionById | tblRateConversion model |
| POST | `api/ClientOnboarding/GetRolesById` | GetRolesById | tblRole model |
| POST | `api/ClientOnboarding/GetSubscriptionById` | GetSubscriptionById | tblSubscriptions model |
| POST | `api/ClientOnboarding/GetSubScriptionPlanById` | GetSubScriptionPlanById | SubscriptionPlans model |
| POST | `api/ClientOnboarding/GetTaxMasterById` | GetTaxMasterById | tblTaxMaster model |
| POST | `api/ClientOnboarding/GetTaxMasterNewById` | GetTaxMasterNewById | tblTaxMasterNew model |
| POST | `api/ClientOnboarding/GetUserById` | GetUserById | tblUser model |
| POST | `api/ClientOnboarding/GetUserLogById` | GetUserLogById | tblUserLog model |
| GET | `api/ClientOnboarding/GetUserLoginHistory` | GetUserLoginHistory | string clientCode |
| POST | `api/ClientOnboarding/ImportCustomerList` | ImportCustomerList |  |
| POST | `api/ClientOnboarding/SaveAppVersionConfig` | SaveAppVersionConfig | [FromBody] AppVersionConfigSaveRequest request |
| POST | `api/ClientOnboarding/UpdateAccessRequestLog` | UpdateAccessRequestLog | AccessRequestLog model |
| POST | `api/ClientOnboarding/UpdateActivityLog` | UpdateActivityLog | ActivityLog model |
| POST | `api/ClientOnboarding/UpdateAdvertisementpoint` | UpdateAdvertisementpoint | AdvertisementPoints model |
| POST | `api/ClientOnboarding/UpdateBankMaster` | UpdateBankMaster | tblBankMaster bankMaster |
| POST | `api/ClientOnboarding/UpdateBranchDetails` | UpdateBranchDetails | tblUser model |
| POST | `api/ClientOnboarding/UpdateBranchMaster` | UpdateBranchMaster | tblBranchMaster branchMaster |
| POST | `api/ClientOnboarding/UpdateClientMigration` | UpdateClientMigration |  |
| POST | `api/ClientOnboarding/UpdateClientOnboarding` | UpdateClientOnboardingAsync |  |
| POST | `api/ClientOnboarding/UpdateCompanyInfo` | UpdateCompanyInfo |  |
| POST | `api/ClientOnboarding/UpdateCounter` | UpdateCounter | tblCounter model |
| POST | `api/ClientOnboarding/UpdateCustomer` | UpdateCustomer | [FromBody] tblCustomer model |
| POST | `api/ClientOnboarding/UpdateDepartment` | UpdateDepartment | tblDepartment model |
| POST | `api/ClientOnboarding/UpdateEmployee` | UpdateEmployee | tblEmployee model |
| POST | `api/ClientOnboarding/UpdateIsGstOnItem` | UpdateIsGstOnItem | tblUser model |
| POST | `api/ClientOnboarding/UpdateMultipleUser` | UpdateMultipleUsers | [FromBody] List<tblUser> models |
| POST | `api/ClientOnboarding/UpdateRateConversion` | UpdateRateConversion | tblRateConversion model |
| POST | `api/ClientOnboarding/UpdateRoles` | UpdateRoles | tblRole model |
| POST | `api/ClientOnboarding/UpdateSubscription` | UpdateSubscription | tblSubscriptions model |
| POST | `api/ClientOnboarding/UpdateSubScriptionPlan` | UpdateSubScriptionPlan | SubscriptionPlans model |
| POST | `api/ClientOnboarding/UpdateTaxMaster` | UpdateTaxMaster | tblTaxMaster model |
| POST | `api/ClientOnboarding/UpdateTaxMasterNew` | UpdateTaxMasterNew | tblTaxMasterNew model |
| POST | `api/ClientOnboarding/UpdateUser` | UpdateUser | tblUser model |
| POST | `api/ClientOnboarding/UpdateUserLog` | UpdateUserLog | tblUserLog model |
| POST | `api/ClientOnboarding/VerifyEmailAddress` | VerifyEmailAddress | tblEmployee model |

---

## ContactFormController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| GET | `api/ContactForm/GetAllContactForms` | GetAllContactForms |  |
| POST | `api/ContactForm/submit` | SubmitContactForm | [FromBody] ContactFormRequest model |

---

## DemoRequestController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| GET | `api/DemoRequest/GetAllDemoRequests` | GetAllDemoRequests |  |
| GET | `api/DemoRequest/{id}` | GetDemoRequestById | int id |
| PUT | `api/DemoRequest/{id}/process` | ProcessDemoRequest | int id |
| POST | `api/DemoRequest/submit` | SubmitDemoRequest | [FromBody] DemoRequestRequest model |

---

## DeviceController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Device/AddRFIDData` | AddRFIDData | List<tblRFIDThirdParty> model |
| POST | `api/Device/BulkUploadRFIDData` | BulkUploadRFIDData |  |
| POST | `api/Device/DeleteAllRFID` | DeleteRFID | [FromBody] DeleteRfidRequest model |
| POST | `api/Device/GetAllRFID` | GetAllRFID | tblRFIDThirdParty model |
| POST | `api/Device/ImportRFIDData` | ImportRFIDData |  |

---

## FaceLoginController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/FaceLogin/AddFace` | AddFace | [FromBody] tblFaceLogin model |
| POST | `api/FaceLogin/GetAllFaceLogin` | GetAllFaceLogin | [FromBody] FaceLoginListRequest request |
| POST | `api/FaceLogin/GetFaceDetails` | GetFaceDetails | [FromBody] tblFaceLogin model |

---

## InvoiceController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Invoice/AddAssignLots` | AddAssignLots | [FromBody] List<AssignLotViewModel> models |
| POST | `api/Invoice/AddCreditNote` | AddWarehouse | CreditNoteViewModel model |
| POST | `api/Invoice/AddCustomerTounch` | AddCustomerTounch | List<CustomerTounchViewModel> model |
| POST | `api/Invoice/AddDebitNote` | AddDebit | DebitNoteViewModel model |
| POST | `api/Invoice/AddDeliveryChallan` | AddDeliveryChallan | [FromBody] DeliveryChallanViewModel model |
| POST | `api/Invoice/AddDeliveryChallanReturn` | AddDeliveryChallanReturn | [FromBody] List<DeliveryChallanReturnViewModel> models |
| POST | `api/Invoice/AddEinvoice` | AddEinvoice | [FromBody] EinvoiceViewModel model |
| POST | `api/Invoice/AddInvoiceItem` | AddInvoiceItem | List<tblInvoiceDetails> model |
| POST | `api/Invoice/AddInvoiceNew` | AddInvoiceNew | InvoiceViewModel model |
| POST | `api/Invoice/AddOrder` | AddOrder | CustomerOrderDetails model |
| POST | `api/Invoice/AddOrderItem` | AddOrderItem |  |
| POST | `api/Invoice/AddPaymentMode` | AddPaymentMode | List<tblPaymentMode> model |
| POST | `api/Invoice/AddPurchaseDiamondDetails` | AddPurchaseDiamondDetails | List<PurchaseDiamondDetails> model |
| POST | `api/Invoice/AddPurchaseLot` | AddPurchaseLot | List<PurchaseLotViewModel> model |
| POST | `api/Invoice/AddPurchaseStoneDetails` | AddPurchaseStoneDetails | List<PurchaseStoneDetails> model |
| POST | `api/Invoice/AddQuotation` | AddQuotation | tblQuotation model |
| POST | `api/Invoice/AddQuotationItem` | AddQuotationItem | List<tblQuotationItem> model |
| POST | `api/Invoice/AddRdPurchase` | AddRdPurchase |  |
| POST | `api/Invoice/AddRdPurchaseItem` | AddRdPurchaseItem | [FromBody] RDPurchaseRequest request |
| POST | `api/Invoice/AddRdPurchaseOnly` | AddRdPurchaseOnly | [FromBody] RDPurchaseModel model |
| POST | `api/Invoice/AddRepaire` | AddRepaire | [FromBody] RepairViewModel model |
| POST | `api/Invoice/AddRepaireItem` | AddRepaireItem | List<tblRepaireItem> model |
| POST | `api/Invoice/AddSKUDiamondDetails` | AddSKUDiamondDetails | List<SKUDiamondDetails> model |
| POST | `api/Invoice/AddSKUStoneDetails` | AddSKUStoneDetails | List<SKUStoneDetails> model |
| POST | `api/Invoice/AddURDPurchase` | AddURDPurchase | [FromBody] URDPurchaseRequest request |
| POST | `api/Invoice/AddVendorTounch` | AddVendorTounch | List<VendorTounchViewModel> model |
| POST | `api/Invoice/alltemplate` | GetAllTemplates | [FromBody] TemplateFilterViewModel model |
| POST | `api/Invoice/AssignCoupon` | AddAssignCoupon | SaveAssignCouponRequest model |
| POST | `api/Invoice/CreateTemplate` | CreateTemplate | [FromBody] TemplateViewModel vm |
| POST | `api/Invoice/DeleteAssignLot` | DeleteAssignLot | [FromBody] AssignLotFilterModel model |
| POST | `api/Invoice/DeleteCustomerTounch` | DeleteCustomerTounch | List<tblCustomerTounch> model |
| POST | `api/Invoice/DeleteDebitNode` | DeleteDebitNoteAsync | int id, [FromQuery] string clientCode |
| POST | `api/Invoice/DeleteDeliveryChallan` | DeleteDelevery | [FromBody] DeleteDeliveryChallanRequest model |
| POST | `api/Invoice/DeleteEinvoice` | HardDeleteEinvoice | [FromBody] EinvoiceViewModel request |
| POST | `api/Invoice/DeleteInvoice` | DeleteInvoice | [FromBody] DeleteInvoiceRequest model |
| POST | `api/Invoice/DeleteInvoiceItem` | DeleteInvoiceItem | List<tblInvoiceDetails> model |
| POST | `api/Invoice/DeleteOrder` | DeleteOrder | CustomerOrderDetails model |
| POST | `api/Invoice/DeleteOrderItem` | DeleteOrderItem | CustomerOrderItemsDetails model |
| POST | `api/Invoice/DeletePaymentMode` | DeletePaymentMode | tblPaymentMode model |
| POST | `api/Invoice/DeletePurchaseDiamondDetails` | DeletePurchaseDiamondDetails | PurchaseDiamondDetails model |
| POST | `api/Invoice/DeletePurchaseStoneDetails` | DeletePurchaseStoneDetails | PurchaseStoneDetails model |
| POST | `api/Invoice/DeleteQuotation` | DeleteQuotation | tblQuotation model |
| POST | `api/Invoice/DeleteQuotationItem` | DeleteQuotationItem | List<tblQuotationItem> model |
| POST | `api/Invoice/DeleteRDPurchase` | DeleteRDPurchase | tblRDPurchase model |
| POST | `api/Invoice/DeleteRDPurchaseItem` | DeleteRDPurchaseItem | tblRDPurchaseItem model |
| POST | `api/Invoice/DeleteRepaireItem` | DeleteRepaireItem | List<tblRepaireItem> model |
| POST | `api/Invoice/DeleteSKUDiamondDetails` | DeleteSKUDiamondDetails | SKUDiamondDetails model |
| POST | `api/Invoice/DeleteSKUStoneDetails` | DeleteSKUStoneDetails | SKUStoneDetails model |
| POST | `api/Invoice/DeleteURDPurchase` | DeleteURDPurchase | [FromBody] URDPurchaseRequest request |
| POST | `api/Invoice/DeleteVendorTounch` | DeleteVendorTounch | List<tblVendorTounch> model |
| POST | `api/Invoice/DeleteWarehouse` | DeleteWarehouse | tblPurchaseLot model |
| POST | `api/Invoice/GenerateInvoice` | GenerateInvoice | InvoiceViewModel model |
| POST | `api/Invoice/GetAllAssignCoupons` | GetAllAssignCoupons | AssignCouponModel model |
| POST | `api/Invoice/GetAllAssignLot` | GetAllAssignLot | [FromBody] AssignLotFilterModel filter |
| POST | `api/Invoice/GetAllChallanNos` | GetAllChallanIdsAndNos | [FromBody] ChallanFilterRequest request |
| POST | `api/Invoice/GetAllCreditNoteNumbers` | GetAllCreditNoteNumbers | [FromBody] CreditNoteFilterRequest request |
| POST | `api/Invoice/GetAllCreditNotes` | GetAllCreditNotes | [FromBody] CreditNoteViewModel model |
| POST | `api/Invoice/GetAllCustomerTounch` | GetAllCustomerTounch | CustomerTounchViewModel model |
| POST | `api/Invoice/GetAllCuttingWt` | GetAllCuttingWt | [FromBody] GetAllCuttingWtRequest request |
| POST | `api/Invoice/GetAllDebitNoteNos` | GetAllDebitNoteNos | [FromBody] DebitNoteViewModel request |
| POST | `api/Invoice/GetAllDebitNotes` | GetAllDebitNotes | [FromBody] DebitNoteViewModel model |
| POST | `api/Invoice/GetAllDeliveryChallan` | GetAllDeliveryChallan | [FromBody] DeliveryChallanViewModel model |
| POST | `api/Invoice/GetAllDeliveryChallanReturn` | GetAllDeliveryChallanReturn | [FromBody] DeliveryChallanReturnViewModel filter |
| POST | `api/Invoice/GetAllDiamondPurchaseItem` | GetAllDiamondPurchaseItem | [FromBody] PurchaseDiamondModel request |
| POST | `api/Invoice/GetAllEinvoice` | GetAllEinvoice | [FromBody] EinvoiceViewModel request |
| POST | `api/Invoice/GetAllInvoice` | GetAllInvoice | InvoiceViewModel model |
| POST | `api/Invoice/GetAllInvoiceItem` | GetAllInvoiceItem | tblInvoiceDetails model |
| POST | `api/Invoice/GetAllInvoiceNo` | GetAllInvoiceNos | [FromBody] ClientCodeRequest request |
| POST | `api/Invoice/GetAllLoyaltyPoints` | GetAllLoyaltyPoints | [FromBody] GetAllLoyaltyPointsRequest request |
| POST | `api/Invoice/GetAllOrder` | GetAllOrder | CustomerOrderDetails model |
| POST | `api/Invoice/GetAllOrderItem` | GetAllOrderItem | CustomerOrderItemsDetails model |
| POST | `api/Invoice/GetAllPaymentMode` | GetAllPaymentMode | tblPaymentMode model |
| POST | `api/Invoice/GetAllPurchaseDiamondDetails` | GetAllPurchaseDiamondDetails | PurchaseDiamondDetails model |
| POST | `api/Invoice/GetAllPurchaseLot` | GetAllPurchaseLot | tblPurchaseLot model |
| POST | `api/Invoice/GetAllPurchaseStoneDetails` | GetAllPurchaseStoneDetails | PurchaseStoneDetails model |
| POST | `api/Invoice/GetAllQuotation` | GetAllQuotation | tblQuotation model |
| POST | `api/Invoice/GetAllQuotationItem` | GetAllQuotationItem | tblQuotationItem model |
| POST | `api/Invoice/GetAllRDPurchase` | GetAllRDPurchase | RDPurchaseViewModel model |
| POST | `api/Invoice/GetAllRDPurchaseItem` | GetAllRDPurchaseItem | PurchaseItemViewModel model |
| POST | `api/Invoice/GetAllRepaire` | GetAllRepaire | RepairViewModel model |
| POST | `api/Invoice/GetAllRepaireItem` | GetAllRepaireItem | tblRepaireItem model |
| POST | `api/Invoice/GetAllRepaireNo` | GetAllRepaireNo | [FromBody] RepaireNoFilterRequest request |
| POST | `api/Invoice/GetAllRepairItems` | GetAllRepairItems | [FromBody] RepairItem model |
| POST | `api/Invoice/GetAllSKUDiamondDetails` | GetAllSKUDiamondDetails | SKUDiamondDetails model |
| POST | `api/Invoice/GetAllSKUStoneDetails` | GetAllSKUStoneDetails | SKUStoneDetails model |
| POST | `api/Invoice/GetAllUrdNo` | GetAllUrdNo | [FromBody] ClientCodeRequest model |
| POST | `api/Invoice/GetAllURDPurchase` | GetAllURDPurchase | [FromBody] URDPurchaseRequest request |
| POST | `api/Invoice/GetAllVendorTounch` | GetAllVendorTounch | tblVendorTounch model |
| POST | `api/Invoice/GetAssignCouponById` | GetAssignCouponById | AssignCouponModel model |
| POST | `api/Invoice/GetAssignLotEmployees` | GetAssignLotEmployees | [FromBody] AssignLotFilterModel model |
| POST | `api/Invoice/GetByIdAssignLot` | GetByIdAssignLot | [FromBody] AssignLotViewModel model |
| POST | `api/Invoice/GetCreditNoteById` | GetCreditNoteById | CreditNoteViewModel model |
| POST | `api/Invoice/GetCreditNotesByCustomer` | GetCreditNotesByCustomer | [FromBody] CreditNoteCustomerWiseViewModel model |
| POST | `api/Invoice/GetCustomerLoyaltyBalance` | GetCustomerLoyaltyBalance | [FromBody] LoyaltyBalanceRequest request |
| POST | `api/Invoice/GetCustomerTounchById` | GetCustomerTounchById | CustomerTounchViewModel model |
| POST | `api/Invoice/GetCustomerTounchBySKU` | GetCustomerTounchBySKU | tblCustomerTounch model |
| POST | `api/Invoice/GetDebitNoteById` | GetDebitNoteById | [FromBody] DebitNoteViewModel request |
| POST | `api/Invoice/GetDeliveryChallanById` | GetDeliveryChallanById | [FromBody] DeliveryChallanViewModel model |
| POST | `api/Invoice/GetDeliveryChallanItemCodes` | GetDeliveryChallanItemCodes | [FromBody] DeliveryChallanItemCodeRequest request |
| POST | `api/Invoice/GetDeliveryChallanReturnById` | GetDeliveryChallanReturnById | [FromBody] DeliveryChallanReturnViewModel model |
| POST | `api/Invoice/GetEinvoiceById` | GetEinvoiceById | [FromBody] EinvoiceViewModel request |
| POST | `api/Invoice/GetInvoiceById` | GetInvoiceById | InvoiceViewModel model |
| POST | `api/Invoice/GetInvoiceByIdAfterCreditNote` | GetInvoiceByIdAfterCreditNote | InvoiceViewModel model |
| POST | `api/Invoice/GetInvoiceDetailsByItemCode` | GetInvoiceDetailsByItemCodes | [FromBody] InvoiceItemCodeRequest request |
| POST | `api/Invoice/GetInvoiceHistory` | GetInvoiceHistory | [FromBody] GetInvoiceHistoryRequest model |
| POST | `api/Invoice/GetInvoiceItemById` | GetInvoiceItemById | tblInvoiceDetails model |
| POST | `api/Invoice/GetInvoiceItemCodes` | GetInvoiceItemCodes | [FromBody] InvoiceRequestModel request |
| POST | `api/Invoice/GetLabelledStockByLot` | GetStockByLot | [FromBody] GetStockByLotRequest request |
| POST | `api/Invoice/GetLastChallanNo` | GetLastChallanNo | [FromBody] LastChallanNoRequest request |
| POST | `api/Invoice/GetLastCreditNoteNo` | GetLastCreditNoteNo | CreditNoteViewModel model |
| POST | `api/Invoice/GetLastURDNo` | GetLastURDNo | [FromBody] tblURDPurchase model |
| POST | `api/Invoice/GetLotRemainingItemWise` | GetLotRemainingItemWise | [FromBody] GetLotRemainingItemWiseRequest request |
| POST | `api/Invoice/GetOrderById` | GetOrderById | CustomerOrderDetails model |
| POST | `api/Invoice/GetOrderItemById` | GetOrderItemById | CustomerOrderItemsDetails model |
| POST | `api/Invoice/GetPaymentModeById` | GetPaymentModeById | tblPaymentMode model |
| POST | `api/Invoice/GetPurchaseDiamondDetailsById` | GetPurchaseDiamondDetailsById | PurchaseDiamondDetails model |
| POST | `api/Invoice/GetPurchaseLotById` | GetPurchaseLotById | tblPurchaseLot model |
| POST | `api/Invoice/GetPurchaseSku` | GetAssignLotSku | [FromBody] AssignLotFilterModel model |
| POST | `api/Invoice/GetPurchaseStoneDetailsById` | GetPurchaseStoneDetailsById | PurchaseStoneDetails model |
| POST | `api/Invoice/GetQuotationById` | GetQuotationById | tblQuotation model |
| POST | `api/Invoice/GetQuotationItemById` | GetQuotationItemById | tblQuotationItem model |
| POST | `api/Invoice/GetRDPurchaseById` | GetRDPurchaseById | tblRDPurchase model |
| POST | `api/Invoice/GetRDPurchaseItemById` | GetRDPurchaseById | tblRDPurchaseItem model |
| POST | `api/Invoice/GetRDPurchaseItemByPurchaseId` | GetRDPurchaseItemByPurchaseId | tblRDPurchaseItem model |
| POST | `api/Invoice/GetRepaireById` | GetRepaireById | RepairViewModel model |
| POST | `api/Invoice/GetRepaireItemById` | GetRepaireItemById | tblRepaireItem model |
| POST | `api/Invoice/GetSKUDiamondDetailsById` | GetSKUDiamondDetailsById | SKUDiamondDetails model |
| POST | `api/Invoice/GetSKUStoneDetailsById` | GetSKUStoneDetailsById | SKUStoneDetails model |
| GET | `api/Invoice/GetSquarePaymentHistory` | GetSquarePaymentHistory | [FromQuery] string clientCode, [FromQuery] DateTime? date |
| POST | `api/Invoice/GetUndeliveredInvoiceItems` | GetUndeliveredInvoiceItems | [FromBody] GetUndeliveredInvoiceItemsRequest model |
| POST | `api/Invoice/GetURDPurchaseById` | GetURDPurchaseById | [FromBody] URDPurchaseRequest request |
| POST | `api/Invoice/GetURDReport` | GetURDReport | [FromBody] URDReportFilter filter |
| POST | `api/Invoice/GetVendorsFromRDPurchase` | GetVendorsFromRDPurchase | [FromBody] AssignLotFilterModel model |
| POST | `api/Invoice/GetVendorTounchById` | GetVendorTounchById | tblVendorTounch model |
| POST | `api/Invoice/GetVendorTounchBySKU` | GetVendorTounchBySKU | tblVendorTounch model |
| POST | `api/Invoice/LastDebitnumber` | GetLastDebitNoteNumber | [FromBody] DebitNoteViewModel model |
| POST | `api/Invoice/LastGRNNo` | LastGRNNo | [FromBody] RDPurchaseModel model |
| POST | `api/Invoice/LastInvoiceNo` | LastInvoiceNo | InvoiceViewModel model |
| POST | `api/Invoice/LastInvoiceNoNew` | LastInvoiceNoNew | LastInvoiceRequest request |
| POST | `api/Invoice/LastLotNumber` | LastLotNumber | [FromBody] RDPurchaseModel model |
| POST | `api/Invoice/LastRepairNo` | LastRepairNo | RepairViewModel model |
| POST | `api/Invoice/LotRemFromLabelledStock` | LotRemFromLabelledStock | [FromBody] LotRemFromLabelledStock request |
| POST | `api/Invoice/MakePayment` | MakePayment | List<tblRDPurchase> model |
| POST | `api/Invoice/ProcessLoyaltyPointsGeneration` | ProcessLoyaltyPointsGeneration | [FromBody] LoyaltyInvoiceProcessRequest request |
| POST | `api/Invoice/ProcessLoyaltyPointsRedemption` | ProcessLoyaltyPointsRedemption | [FromBody] LoyaltyInvoiceRedemptionRequest request |
| POST | `api/Invoice/ReceivePayment` | ReceivePayment | List<tblRDPurchase> model |
| POST | `api/Invoice/RemWtList` | GetRemWtList | [FromBody] AssignLotFilterModel request |
| GET | `api/Invoice/thirdPartyPayymentHistory` | thirdPartyPayymentHistory | [FromQuery] string clientCode, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] string cursor, [FromQuery] int limit = 100 |
| POST | `api/Invoice/UpdateAssignCoupon` | UpdateAssignCoupon | SaveAssignCouponRequest model |
| POST | `api/Invoice/UpdateAssignLot` | UpdateAssignLot | [FromBody] AssignLotViewModel model |
| POST | `api/Invoice/UpdateAssignLotStatus` | UpdateAssignLotStatus | [FromBody] AssignLotViewModel model |
| POST | `api/Invoice/UpdateBarcodeItemStatus` | UpdateBarcodeItemStatus | List<tblLabelledStock> model |
| POST | `api/Invoice/UpdateCreditNote` | UpdateCreditNote | [FromBody] CreditNoteViewModel model |
| POST | `api/Invoice/UpdateCreditNoteReconcileStatus` | UpdateCreditNoteReconcileStatus | [FromBody] ReconcileRequestModel model |
| POST | `api/Invoice/UpdateCustomerTounch` | UpdateCustomerTounch | List<CustomerTounchViewModel> model |
| POST | `api/Invoice/UpdateDebitNote` | UpdateDebitNote | [FromBody] DebitNoteViewModel model |
| POST | `api/Invoice/UpdateDeliveryChallan` | UpdateDeliveryChallan | [FromBody] DeliveryChallanViewModel model |
| POST | `api/Invoice/UpdateDeliveryChallanReturn` | UpdateDeliveryChallanReturn | [FromBody] DeliveryChallanReturnViewModel model |
| POST | `api/Invoice/UpdateDeliveryPendingInvoiceItems` | DeliverPendingInvoiceItems | [FromBody] DeliverInvoiceItemsRequest model |
| POST | `api/Invoice/UpdateEinvoice` | UpdateEinvoice | [FromBody] EinvoiceViewModel model |
| POST | `api/Invoice/UpdateInvoice` | UpdateInvoice | InvoiceViewModel model |
| POST | `api/Invoice/UpdateInvoiceItem` | UpdateInvoiceItem | List<tblInvoiceDetails> model |
| POST | `api/Invoice/UpdateIsLabelled` | UpdateIsLabelled | [FromBody] BulkUpdateIsLabelledRequest request |
| POST | `api/Invoice/UpdateOrder` | UpdateOrder | CustomerOrderDetails model |
| POST | `api/Invoice/UpdateOrderItem` | UpdateOrderItem |  |
| POST | `api/Invoice/UpdatePaymentMode` | UpdatePaymentMode | List<tblPaymentMode> model |
| POST | `api/Invoice/UpdatePurchaseDiamondDetails` | UpdatePurchaseDiamondDetails | List<PurchaseDiamondDetails> model |
| POST | `api/Invoice/UpdatePurchaseLot` | UpdatePurchaseLot | List<PurchaseLotViewModel> model |
| POST | `api/Invoice/UpdatePurchaseStoneDetails` | UpdatePurchaseStoneDetails | List<PurchaseStoneDetails> model |
| POST | `api/Invoice/UpdateQuotation` | UpdateQuotation | tblQuotation model |
| POST | `api/Invoice/UpdateQuotationItem` | UpdateQuotationItem | List<tblQuotationItem> model |
| POST | `api/Invoice/UpdateRDPurchase` | UpdateRDPurchase | [FromBody] RDPurchaseModel model |
| POST | `api/Invoice/UpdateRdPurchaseItem` | UpdateRdPurchaseItem | [FromBody] RDPurchaseRequest request |
| POST | `api/Invoice/UpdateRdPurchaseOnly` | UpdateRdPurchaseOnly | [FromBody] RDPurchaseModel model |
| POST | `api/Invoice/UpdateRepaire` | UpdateRepair | RepairViewModel model |
| POST | `api/Invoice/UpdateRepairItems` | UpdateRepairItems | [FromBody] List<tblRepairDetails> modelList |
| POST | `api/Invoice/UpdateSKUDiamondDetails` | UpdateSKUDiamondDetails | List<SKUDiamondDetails> model |
| POST | `api/Invoice/UpdateSKUStoneDetails` | UpdateSKUStoneDetails | List<SKUStoneDetails> model |
| POST | `api/Invoice/UpdateStockStatus` | UpdateStockStatus | [FromBody] UpdateStockStatusViewModel model |
| POST | `api/Invoice/UpdateURDPurchase` | UpdateURDPurchase | [FromBody] URDPurchaseRequest request |
| POST | `api/Invoice/UpdateVendorTounch` | UpdateVendorTounch | List<VendorTounchViewModel> model |
| POST | `api/Invoice/UploadInvoicePdfByClientCode` | UploadInvoicePdfByClientCode |  |
| POST | `api/Invoice/UploadTemporaryPdf` | UploadTemporaryPdf |  |
| POST | `api/Invoice/UserWiseAssignLotDetails` | UserWiseAssignLotDetails | [FromBody] VendorTouchRequest request |

---

## LabelStockSearchController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| GET | `api/LabelStockSearch/Check` | Check |  |
| POST | `api/LabelStockSearch/ClearSearchSession` | ClearSearchSession | [FromBody] ClearSearchSessionRequest request |
| POST | `api/LabelStockSearch/DirectSearch` | DirectSearch | [FromBody] DirectSearchLabelStockRequest request |
| POST | `api/LabelStockSearch/GetAllClientSearchItems` | GetAllClientSearchItems | [FromBody] ClientSearchItemsRequest request |
| GET | `api/LabelStockSearch/GetAllClientSearchItems` | GetAllClientSearchItemsGet | [FromQuery] string clientCode, [FromQuery] int? branchId = null, [FromQuery] Guid? searchSessionId = null, [FromQuery] string searchQuery = null, [FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null |
| GET | `api/LabelStockSearch/GetAllItems` | GetAllItemsGet | [FromQuery] string clientCode, [FromQuery] Guid searchSessionId, [FromQuery] int? batchNo = null, [FromQuery] string searchQuery = null |
| POST | `api/LabelStockSearch/GetAllItems` | GetAllItemsPost | [FromBody] GetSearchSessionRequest request |
| GET | `api/LabelStockSearch/GetAllSessions` | GetAllSessions | [FromQuery] string clientCode, [FromQuery] int? branchId = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20 |
| GET | `api/LabelStockSearch/GetClientItemCodes` | GetClientItemCodesGet | [FromQuery] string clientCode, [FromQuery] int? branchId = null, [FromQuery] Guid? searchSessionId = null, [FromQuery] string searchQuery = null, [FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null |
| POST | `api/LabelStockSearch/GetClientItemCodes` | GetClientItemCodesPost | [FromBody] ClientSearchItemsRequest request |
| GET | `api/LabelStockSearch/GetSearchCount` | GetSearchCountGet | [FromQuery] string clientCode, [FromQuery] Guid searchSessionId, [FromQuery] string searchQuery = null, [FromQuery] int? batchNo = null |
| POST | `api/LabelStockSearch/GetSearchCount` | GetSearchCountPost | [FromBody] GetSearchSessionRequest request |
| POST | `api/LabelStockSearch/GetSearchSession` | GetSearchSession | [FromBody] GetSearchSessionRequest request |
| GET | `api/LabelStockSearch/GetSearchSession` | GetSearchSessionGet | [FromQuery] string clientCode, [FromQuery] Guid searchSessionId, [FromQuery] int? batchNo = null, [FromQuery] string searchQuery = null |
| POST | `api/LabelStockSearch/RemoveBatch` | RemoveBatch | [FromBody] RemoveSearchBatchRequest request |
| POST | `api/LabelStockSearch/RemoveItem` | RemoveItem | [FromBody] RemoveSearchItemRequest request |
| POST | `api/LabelStockSearch/RemoveItemsFromBatch` | RemoveItemsFromBatch | [FromBody] RemoveItemsFromBatchRequest request |
| POST | `api/LabelStockSearch/SearchAndAddBatch` | SearchAndAddBatch | [FromBody] SearchAndAddBatchRequest request |

---

## LabelTemplatesController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/LabelTemplates/AddLabelTemplate` | AddLabelTemplate | [FromForm] CreateLabelTemplateDto dto |
| POST | `api/LabelTemplates/DeleteLabelTemplate` | DeleteLabelTemplate | LabelTemplateRequestModel model |
| POST | `api/LabelTemplates/GenerateLabel` | GenerateLabel | [FromBody] GenerateLabelTemplateRequest request |
| POST | `api/LabelTemplates/GetAllLabelTemplates` | GetAllLabelTemplates | LabelTemplateRequestModel model |
| POST | `api/LabelTemplates/GetLabelTemplateById` | GetLabelTemplateById | LabelTemplateRequestModel model |
| POST | `api/LabelTemplates/GetLabelTemplatesByCategory` | GetLabelTemplatesByCategory | LabelTemplateRequestModel model |
| POST | `api/LabelTemplates/GetLabelTemplatesByProduct` | GetLabelTemplatesByProduct | LabelTemplateRequestModel model |
| POST | `api/LabelTemplates/GetLabelTemplatesBySaveOption` | GetLabelTemplatesBySaveOption | LabelTemplateRequestModel model |
| POST | `api/LabelTemplates/UpdateLabelTemplate` | UpdateLabelTemplate | [FromForm] UpdateLabelTemplateDto dto |

---

## LeaveRequestController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/LeaveRequest/AddLeaveRequest` | AddLeaveRequest | [FromBody] AddLeaveRequestRequest request |
| POST | `api/LeaveRequest/ApproveRejectRequest` | ApproveRejectRequest | [FromBody] ApproveRejectRequestRequest request |
| POST | `api/LeaveRequest/DeleteLeaveRequest` | DeleteLeaveRequest | [FromBody] DeleteLeaveRequestRequest request |
| POST | `api/LeaveRequest/GetAllLeaveRequest` | GetAllLeaveRequest | [FromBody] GetAllLeaveRequestRequest request |
| POST | `api/LeaveRequest/GetAllRequests` | GetAllRequests | [FromBody] GetAllRequestsRequest request |
| POST | `api/LeaveRequest/GetLeaveRequestById` | GetLeaveRequestById | [FromBody] GetLeaveRequestByIdRequest request |
| POST | `api/LeaveRequest/UpdateLeaveRequest` | UpdateLeaveRequest | [FromBody] UpdateLeaveRequestRequest request |

---

## LocalDatabaseMigrationController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/LocalDatabaseMigration/ConnectLocalDatabase` | ConnectLocalDatabase | [FromBody] LocalDatabaseConnectionRequest request |
| DELETE | `api/LocalDatabaseMigration/DeleteMigrationConfiguration/{configurationId}` | DeleteMigrationConfiguration | int configurationId |
| POST | `api/LocalDatabaseMigration/ExecuteStoredProcedureAndStore` | ExecuteStoredProcedureAndStore | [FromBody] ExecuteStoredProcedureRequest request |
| GET | `api/LocalDatabaseMigration/GetAvailableFieldMappings` | GetAvailableFieldMappings |  |
| GET | `api/LocalDatabaseMigration/GetMigrationConfigurations/{clientCode}` | GetMigrationConfigurations | string clientCode |
| POST | `api/LocalDatabaseMigration/GetTableDetails` | GetTableDetails | [FromBody] GetTableDetailsRequest request |
| POST | `api/LocalDatabaseMigration/MapAndStoreLocalData` | MapAndStoreLocalData | [FromBody] MapAndStoreRequest request |
| PUT | `api/LocalDatabaseMigration/UpdateMigrationConfiguration` | UpdateMigrationConfiguration | [FromBody] tblLocalDatabaseMigration configuration |

---

## MarkAttendanceController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/MarkAttendance/AddMarkAttendance` | AddMarkAttendance | [FromBody] AddMarkAttendanceRequest request |
| POST | `api/MarkAttendance/GetAllMarkAttendance` | GetAllMarkAttendance | [FromBody] GetAllMarkAttendanceRequest request |

---

## MasterController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Master/AddLoyalty` | AddLoyalty | LoyaltyMasterRequestDTO model |
| POST | `api/Master/AddOffer` | AddOffer | OfferMasterRequestDTO model |
| POST | `api/Master/GetAllLoyalty` | GetAllLoyalty | LoyaltyMasterRequestDTO model |
| POST | `api/Master/GetAllOffer` | GetAllOffer | OfferMasterRequestDTO model |
| POST | `api/Master/GetLoyaltyById` | GetLoyaltyById | LoyaltyMasterRequestDTO model |
| POST | `api/Master/GetOfferById` | GetOfferById | OfferMasterRequestDTO model |
| POST | `api/Master/HardDeleteOffer` | DeleteOffer | OfferMasterRequestDTO model |
| POST | `api/Master/UpdateLoyalty` | UpdateLoyalty | LoyaltyMasterRequestDTO model |
| POST | `api/Master/UpdateOffer` | UpdateOffer | OfferMasterRequestDTO model |

---

## MissPunchRequestController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/MissPunchRequest/AddMissPunchRequest` | AddMissPunchRequest | [FromBody] AddMissPunchRequestRequest request |
| POST | `api/MissPunchRequest/DeleteMissPunchRequest` | DeleteMissPunchRequest | [FromBody] DeleteMissPunchRequestRequest request |
| POST | `api/MissPunchRequest/GetAllMissPunchRequest` | GetAllMissPunchRequest | [FromBody] GetAllMissPunchRequestRequest request |
| POST | `api/MissPunchRequest/GetMissPunchRequestById` | GetMissPunchRequestById | [FromBody] GetMissPunchRequestByIdRequest request |
| POST | `api/MissPunchRequest/UpdateMissPunchRequest` | UpdateMissPunchRequest | [FromBody] UpdateMissPunchRequestRequest request |

---

## OrderController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Order/AllOrdersCount` | AllOrdersCount | [FromBody] AllOrdersCountRequest model |
| POST | `api/Order/GetOrderMetricDetails` | GetOrderMetricDetails | [FromBody] OrderMetricRequest model |
| POST | `api/Order/UpdateCancelledOrder` | UpdateCancelledOrder | [FromBody] CancelOrderRequest model |
| POST | `api/Order/UpdateCustomOrderItemDeliveryStatus` | UpdateCustomOrderItemDeliveryStatus | [FromBody] UpdateCustomOrderItemDeliveryStatusRequest model |
| POST | `api/Order/AddAppointmentBooking` | AddAppointmentBooking | List<AppointmentBookingRequestDTO> model |
| POST | `api/Order/AddCustomOrder` | AddCustomOrder | CustomOrderViewModel model |
| POST | `api/Order/AddOrderIssue` | AddOrderIssue | [FromBody] SaveOrderIssueRequest model |
| POST | `api/Order/AddOrderReceive` | AddOrderReceive | [FromBody] SaveOrderReceiveRequest model |
| POST | `api/Order/AddPurchaseOrder` | AddPurchaseOrder | PurchaseOrderViewModel model |
| POST | `api/Order/AddQuotation` | AddQuotation | QuotationViewModel model |
| POST | `api/Order/Delete` | DeleteQuotation | QuotationViewModel model |
| POST | `api/Order/DeleteCustomOrder` | DeleteCustomOrder | [FromBody] DeleteCustomOrderRequest request |
| POST | `api/Order/GetAllAppointmentBooking` | GetAllAppointmentBooking | AppointmentBookingRequestDTO model |
| POST | `api/Order/GetAllCustomOrderItems` | GetAllCustomOrderItems | [FromBody] CustomOrderViewModel model |
| POST | `api/Order/GetAllNonHallmarkItems` | GetAllNonHallmarkItems | [FromBody] ClientCodeRequestsDTO model |
| POST | `api/Order/GetAllOrderDiamonds` | GetAllOrderDiamonds | [FromBody] CustomOrderViewModel model |
| POST | `api/Order/GetAllOrderIssue` | GetAllOrderIssue | [FromBody] OrderIssueModel model |
| POST | `api/Order/GetAllOrderNumbers` | GetAllOrderNumbers | [FromBody] OrderNumberViewModel model |
| POST | `api/Order/GetAllOrderReceive` | GetAllOrderReceive | [FromBody] OrderReceiveModel model |
| POST | `api/Order/GetAllOrders` | GetAllOrders | CustomOrderViewModel model |
| POST | `api/Order/GetAllOrderStones` | GetAllOrderStones | [FromBody] CustomOrderViewModel model |
| POST | `api/Order/GetAllPurchaseOrder` | GetAllPurchaseOrder | PurchaseOrderViewModel model |
| POST | `api/Order/GetAllQuotation` | GetAllQuotation | QuotationViewModel model |
| POST | `api/Order/GetAllReceivedNonHallmarkItems` | GetAllReceivedNonHallmarkItems | [FromBody] OrderReceiveModel model |
| POST | `api/Order/GetAppointmentBookingById` | GetAppointmentBookingById | AppointmentBookingRequestDTO model |
| POST | `api/Order/GetCustomOrderById` | GetCustomOrderById | CustomOrderViewModel model |
| POST | `api/Order/GetOrderIssueById` | GetOrderIssueById | [FromBody] OrderIssueModel model |
| POST | `api/Order/GetOrderReceiveById` | GetOrderReceiveById | [FromBody] OrderReceiveModel model |
| POST | `api/Order/GetPurchaseOrderById` | GetPurchaseOrderById | PurchaseOrderViewModel model |
| POST | `api/Order/GetQuotationByID` | GetQuotationByID | QuotationViewModel model |
| POST | `api/Order/GetVendorIssuedBulkOrders` | GetVendorIssuedBulkOrders | [FromBody] ClientCodeRequest model |
| POST | `api/Order/GetVendorIssuedBulkOrdersNo` | GetVendorIssuedBulkOrdersNo | [FromBody] VendorOrderRequestModel model |
| POST | `api/Order/GetVendorIssuedCustomOrderItems` | GetVendorIssuedCustomOrderItems | [FromBody] ClientCodeRequest model |
| POST | `api/Order/GetVendorIssueDetailsByBulkOrderIds` | GetVendorIssueDetailsByBulkOrderIds | [FromBody] VendorIssueBulkOrderRequestModel model |
| POST | `api/Order/GetVendorIssueDetailsByOrderItemId` | GetVendorIssueDetailsByOrderItemid | [FromBody] VendorIssueDetailRequestModel model |
| POST | `api/Order/GetVendorIssuedOrderNo` | GetVendorIssuedOrderNo | [FromBody] VendorOrderRequestModel model |
| POST | `api/Order/HardDeleteAppointmentBooking` | DeleteAppointmentBooking | AppointmentBookingRequestDTO model |
| POST | `api/Order/LastOrderNo` | LastOrderNo | CustomOrderViewModel model |
| POST | `api/Order/LastPurchaseOrderNo` | LastPurchaseOrderNo | [FromBody] QuotationViewModel model |
| POST | `api/Order/LastQuotationNo` | LastQuotationNo | QuotationViewModel model |
| POST | `api/Order/UpdateAppointmentBooking` | UpdateAppointmentBooking | List<AppointmentBookingRequestDTO> model |
| POST | `api/Order/UpdateCustomOrder` | UpdateCustomOrder | [FromBody] CustomOrderViewModel model |
| POST | `api/Order/UpdateCustomOrderDetails` | UpdateCustomOrderDetails | [FromBody] List<UpdateCustomOrderDetailViewModel> modelList |
| POST | `api/Order/UpdateOrderIssue` | UpdateOrderIssue | [FromBody] SaveOrderIssueRequest model |
| POST | `api/Order/UpdateOrderReceive` | UpdateOrderReceive | [FromBody] SaveOrderReceiveRequest model |
| POST | `api/Order/UpdatePurchaseOrder` | UpdatePurchaseOrder | PurchaseOrderViewModel model |
| POST | `api/Order/UpdateQuotation` | UpdateQuotation | [FromBody] QuotationViewModel model |

---

## PaymentGatewayConfigController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/PaymentGatewayConfig/Add` | Add | [FromBody] PaymentGatewayConfigRequest request |
| POST | `api/PaymentGatewayConfig/Delete` | Delete | [FromQuery] string clientCode, [FromQuery] int id |
| POST | `api/PaymentGatewayConfig/GetAll` | GetAll | [FromBody] PaymentGatewayConfigFilter filter |
| GET | `api/PaymentGatewayConfig/GetById` | GetById | [FromQuery] string clientCode, [FromQuery] int id |
| DELETE | `api/PaymentGatewayConfig/HardDelete` | HardDelete | [FromQuery] string clientCode, [FromQuery] int id |
| POST | `api/PaymentGatewayConfig/Update` | Update | [FromBody] PaymentGatewayConfigRequest request |

---

## PrintTemplateAutomationController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/PrintTemplateAutomation/creditNoteAdd` | CreditNoteAdd | [FromBody] CreditNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/creditNoteDelete` | CreditNoteDelete | [FromBody] GetCreditNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/creditNoteGetAll` | CreditNoteGetAll | [FromBody] GetCreditNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/creditNoteGetById` | CreditNoteGetById | [FromBody] GetCreditNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/creditNoteUpdate` | CreditNoteUpdate | [FromBody] UpdateCreditNotePrintTemplateDto request |
| POST | `api/PrintTemplateAutomation/customOrderAdd` | Add | [FromBody] CustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/customOrderDelete` | Delete | [FromBody] GetCustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/customOrderGetAll` | GetAll | [FromBody] GetCustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/customOrderGetById` | GetById | [FromBody] GetCustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/customOrderUpdate` | Update | [FromBody] UpdateCustomOrderPrintTemplateDto request |
| POST | `api/PrintTemplateAutomation/debitNoteAdd` | DebitNoteAdd | [FromBody] DebitNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/debitNoteDelete` | DebitNoteDelete | [FromBody] GetDebitNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/debitNoteGetAll` | DebitNoteGetAll | [FromBody] GetDebitNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/debitNoteGetById` | DebitNoteGetById | [FromBody] GetDebitNotePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/debitNoteUpdate` | DebitNoteUpdate | [FromBody] UpdateDebitNotePrintTemplateDto request |
| POST | `api/PrintTemplateAutomation/purchaseAdd` | PurchaseAdd | [FromBody] PurchasePrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/purchaseDelete` | PurchaseDelete | [FromBody] GetCustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/purchaseGetAll` | PurchaseGetAll | [FromBody] GetCustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/purchaseGetById` | PurchaseGetById | [FromBody] GetCustomOrderPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/purchaseUpdate` | PurchaseUpdate | [FromBody] UpdatePurchasePrintTemplateDto request |
| POST | `api/PrintTemplateAutomation/quotationAdd` | QuotationAdd | [FromBody] QuotationPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/quotationDelete` | QuotationDelete | [FromBody] GetQuotationPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/quotationGetAll` | QuotationGetAll | [FromBody] GetQuotationPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/quotationGetById` | QuotationGetById | [FromBody] GetQuotationPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/quotationUpdate` | QuotationUpdate | [FromBody] UpdateQuotationPrintTemplateDto request |
| POST | `api/PrintTemplateAutomation/repairAdd` | RepairAdd | [FromBody] RepairPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/repairDelete` | RepairDelete | [FromBody] GetRepairPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/repairGetAll` | RepairGetAll | [FromBody] GetRepairPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/repairGetById` | RepairGetById | [FromBody] GetRepairPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/repairGetDefault` | RepairGetDefault | [FromBody] GetRepairPrintTemplateRequestDto request |
| POST | `api/PrintTemplateAutomation/repairUpdate` | RepairUpdate | [FromBody] UpdateRepairPrintTemplateDto request |

---

## PrintTemplatesController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/PrintTemplates/AddPrintTemplate` | AddPrintTemplate | [FromForm] CreatePrintTemplateDto dto |
| POST | `api/PrintTemplates/DeletePrintTemplate` | DeletePrintTemplate | [FromBody] PrintTemplateRequestModel model |
| POST | `api/PrintTemplates/GenerateLabel` | GenerateLabel | [FromBody] GeneratePrintLabelRequest request |
| POST | `api/PrintTemplates/GetAllPrintTemplates` | GetAllPrintTemplates | [FromBody] PrintTemplateRequestModel model |
| POST | `api/PrintTemplates/GetDefaultPrintTemplate` | GetDefaultPrintTemplate | [FromBody] PrintTemplateRequestModel model |
| POST | `api/PrintTemplates/GetPrintTemplateById` | GetPrintTemplateById | [FromBody] PrintTemplateRequestModel model |
| POST | `api/PrintTemplates/UpdatePrintTemplate` | UpdatePrintTemplate | [FromForm] UpdatePrintTemplateDto dto |

---

## PrnLabelController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/PrnLabel/DownloadPrn` | DownloadPrn | [FromBody] DownloadPrnRequest request |
| POST | `api/PrnLabel/GetStockFields` | GetStockFields |  |
| POST | `api/PrnLabel/GetTemplates` | GetTemplates | [FromBody] GetPrnTemplateRequest request |
| POST | `api/PrnLabel/SaveTemplate` | SaveTemplate | [FromBody] SavePrnTemplateRequest request |

---

## ProductMasterController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/ProductMaster/AddSchemeInstallment` | AddSchemeInstallment | [FromBody] GoldSchemeInstallmentViewModel model |
| POST | `api/ProductMaster/CancelGoldScheme` | CancelGoldScheme | [FromBody] CancelGoldSchemeRequest request |
| POST | `api/ProductMaster/UpdateSchemeInstallment` | UpdateSchemeInstallment | [FromBody] GoldSchemeInstallmentViewModel model |
| POST | `api/ProductMaster/AddBoxMaster` | AddBoxMaster | tblBoxDTO model |
| POST | `api/ProductMaster/AddCategoryMaster` | AddCategoryMaster | tblCategory tblCategory |
| POST | `api/ProductMaster/AddCollection` | AddCollection | CollectionRequest model |
| POST | `api/ProductMaster/AddCountry` | AddCountry | tblCountry model |
| POST | `api/ProductMaster/AddCreditPeriod` | AddCreditPeriod | tblCreditPeriod model |
| POST | `api/ProductMaster/AddCustomerSlab` | AddCustomerSlab | tblCustomerSlab model |
| POST | `api/ProductMaster/AddDailyRate` | AddDailyRate | tblDailyRate model |
| POST | `api/ProductMaster/AddDesign` | AddDesign | tblDesign model |
| POST | `api/ProductMaster/AddDiamondAttributes` | AddDiamondAttributes | tblDiamondAttributes model |
| POST | `api/ProductMaster/AddDiamondDetails` | AddDiamondDetails | tblDiamondDetails model |
| POST | `api/ProductMaster/AddDiamondMaster` | AddDiamondMaster | tblDiamondMaster model |
| POST | `api/ProductMaster/AddDiamondSizeWeightRate` | AddDiamondSizeWeightRate | tblDiamondSizeWeightRate model |
| POST | `api/ProductMaster/AddDiamondStock` | AddDiamondStocks | [FromBody] List<DiamondStockViewModel> models |
| POST | `api/ProductMaster/AddDynamicColumnSelection` | AddDynamicColumnSelection | [FromBody] DynamicColumnSelectionViewModel model |
| POST | `api/ProductMaster/AddEnrollment` | AddEnrollment | [FromBody] GoldSchemeEnrollmentViewModel model |
| POST | `api/ProductMaster/AddGoldScheme` | AddGoldScheme | [FromBody] GoldScheme model |
| POST | `api/ProductMaster/AddKarigarOutDetails` | AddKarigarOutDetails | tblKarigarOutDetails model |
| POST | `api/ProductMaster/AddLabeledStock` | AddLabeledStock |  |
| POST | `api/ProductMaster/AddLedger` | AddLedger | tblLedgerTypes model |
| POST | `api/ProductMaster/AddLedgerDetails` | AddLedgerDetails | tblLedgerTypesDetails model |
| POST | `api/ProductMaster/AddMonthlyEmiGoldScheme` | AddMonthlyEmiGoldScheme | [FromBody] MonthlyEmiGoldSchemeRequest model |
| POST | `api/ProductMaster/AddOccassion` | AddOccassion | tblOccassion model |
| POST | `api/ProductMaster/AddPacketMaster` | AddPacketMaster | tblPacketMaster model |
| POST | `api/ProductMaster/AddPartyDetails` | AddPartyDetails | tblVender model |
| POST | `api/ProductMaster/AddProductMaster` | AddProductMaster | tblProducts model |
| POST | `api/ProductMaster/AddPurityMaster` | AddPurityMaster | tblPurity purity |
| POST | `api/ProductMaster/AddRateOfInterest` | AddRateOfInterest | tblRateOfInterest model |
| POST | `api/ProductMaster/AddRFIDData` | AddRFIDData | List<tblRFID> model |
| POST | `api/ProductMaster/AddSKU` | AddSKU | SKUViewModel model |
| POST | `api/ProductMaster/AddSKUStoneMain` | AddSKUStoneMain | List<tblSKUStoneMain> model |
| POST | `api/ProductMaster/AddState` | AddState | tblState model |
| POST | `api/ProductMaster/AddStockTransfer` | AddStockTransfer | StockTransferTypeViewModel model |
| POST | `api/ProductMaster/AddStockVerification` | AddOrUpdateStockVerificationMultiStatusAsync | [FromBody] StockVerificationMultiStatusRequest request |
| POST | `api/ProductMaster/AddStockVerificationBySession` | AddStockVerificationWithBatch | [FromBody] StockVerificationUpsertRequest request |
| POST | `api/ProductMaster/AddStockVerificationWithBatchFile` | AddStockVerificationWithBatchFile | IFormFile jsonFile, [FromForm] string ClientCode, [FromForm] int? CounterId, [FromForm] string CounterName, [FromForm] int? BranchId, [FromForm] string BranchName, [FromForm] string DeviceCode, [FromForm] int? BoxId, [FromForm] string BoxName, [FromForm] int? PocketId, [FromForm] int? PacketId |
| POST | `api/ProductMaster/AddStoneAttributes` | AddStoneAttributes | tblStoneAttributes model |
| POST | `api/ProductMaster/AddStoneDetails` | AddStoneDetails | tblStoneDetails model |
| POST | `api/ProductMaster/AddStoneMaster` | AddStoneMaster | tblStoneMaster model |
| POST | `api/ProductMaster/AddUnlabelledStock` | AddUnlabelledStock | List<UnlabelledStockEntryViewModel> model |
| POST | `api/ProductMaster/ApplyMaturityBenefit` | ApplyMaturityBenefit | [FromBody] ApplyMaturityBenefitRequest request |
| POST | `api/ProductMaster/ApproveStockTransfer` | ApproveStockTransfer | ApproveStockTransferRequest model |
| POST | `api/ProductMaster/AuthLogin` | Login | [FromBody] LoginInfo model |
| POST | `api/ProductMaster/AuthRegister` | Register | [FromBody] RegisterModel model |
| POST | `api/ProductMaster/branch-labelled-stocks/search` | SearchBranchLabelledStocks | [FromBody] BranchLabelledStockFastRequest model |
| POST | `api/ProductMaster/CancelStockTransferMasterDetails` | CancelStockTransferMasterDetails | StockTransferTypeViewModel model |
| POST | `api/ProductMaster/CheckGoldSchemeBenefits` | CheckGoldSchemeBenefits | [FromBody] CheckGoldSchemeBenefitsRequest request |
| POST | `api/ProductMaster/CreateLabelGroup` | CreateLabelGroup | [FromBody] LabelledStockGroupRequest model |
| POST | `api/ProductMaster/CreateSquareCheckout` | CreateSquareCheckout | SquareCheckoutRequest model |
| DELETE | `api/ProductMaster/delete-all` | DeleteAllStockVerifications | [FromQuery] string clientCode |
| DELETE | `api/ProductMaster/DeleteAllStockForClient` | DeleteAllStockForClient | [FromQuery] string ClientCode |
| POST | `api/ProductMaster/DeleteBoxMaster` | DeleteBoxMaster | tblBox model |
| POST | `api/ProductMaster/DeleteCategoryMaster` | DeleteCategoryMaster | tblCategory tblCategory |
| POST | `api/ProductMaster/DeleteCollection` | DeleteCollection | tblCollection model |
| POST | `api/ProductMaster/DeleteCountry` | DeleteCountry | tblCountry model |
| POST | `api/ProductMaster/DeleteCreditPeriod` | DeleteCreditPeriod | tblCreditPeriod model |
| POST | `api/ProductMaster/DeleteCustomerSlab` | DeleteCustomerSlab | tblCustomerSlab model |
| POST | `api/ProductMaster/DeleteDailyRate` | DeleteDailyRate | tblDailyRate model |
| POST | `api/ProductMaster/DeleteDesign` | DeleteDesign | tblDesign model |
| POST | `api/ProductMaster/DeleteDiamondAttributes` | DeleteDiamondAttributes | tblDiamondAttributes model |
| POST | `api/ProductMaster/DeleteDiamondDetails` | DeleteDiamondDetails | tblDiamondDetails model |
| POST | `api/ProductMaster/DeleteDiamondMaster` | DeleteDiamondMaster | tblDiamondMaster model |
| POST | `api/ProductMaster/DeleteDiamondSizeWeightRate` | DeleteDiamondSizeWeightRate | tblDiamondSizeWeightRate model |
| POST | `api/ProductMaster/DeleteDiamondSizeWeightRateTemplate` | DeleteDiamondSizeWeightRateTemplate | tblDiamondSizeWeightRateTemplateViewModel model |
| POST | `api/ProductMaster/DeleteDiamondStocks` | DeleteDiamondStocks | [FromBody] DeleteDiamondStockRequest request |
| POST | `api/ProductMaster/DeleteDynamicColumnSelection` | DeleteDynamicColumnSelection | [FromBody] DynamicColumnSelectionViewModel model |
| POST | `api/ProductMaster/DeleteEnrollment` | DeleteEnrollment | [FromBody] GoldSchemeEnrollmentViewModel model |
| POST | `api/ProductMaster/DeleteExcelExportTemplate` | DeleteExcelExportTemplate | [FromBody] ExcelExportTemplateRequest model |
| POST | `api/ProductMaster/DeleteGoldSchemeById` | DeleteGoldSchemeById | [FromBody] GoldSchemeByIdRequest request |
| POST | `api/ProductMaster/DeleteKarigarDetails` | DeleteKarigarDetails | tblKarigarInDetails model |
| POST | `api/ProductMaster/DeleteKarigarInDetails` | DeleteKarigarInDetails | tblKarigarInDetails model |
| POST | `api/ProductMaster/DeleteKarigarOutDetails` | DeleteKarigarOutDetails | tblKarigarOutDetails model |
| POST | `api/ProductMaster/DeleteLabeledStock` | DeleteLabeledStock | [FromBody] List<tblLabelledStock> model |
| POST | `api/ProductMaster/DeleteLabelGroup` | DeleteLabelGroup | [FromBody] DeleteLabelGroupRequest model |
| POST | `api/ProductMaster/DeleteLabelledStockItems` | DeleteLabelledStockItems | [FromBody] DeleteLabelledStockRequest request |
| POST | `api/ProductMaster/DeleteLedger` | DeleteLedger | tblLedgerTypes model |
| POST | `api/ProductMaster/DeleteLedgerDetails` | DeleteLedgerDetails | tblLedgerTypesDetails model |
| POST | `api/ProductMaster/DeleteMultipleUnlabelledStock` | DeleteMultipleUnlabelledStock | [FromBody] DeleteMultipleStockRequest request |
| POST | `api/ProductMaster/DeleteOccassion` | DeleteOccassion | tblOccassion model |
| POST | `api/ProductMaster/DeleteOldStockVerification` | DeleteOldStockVerification | [FromBody] StockVerificationMultiStatusRequest request |
| POST | `api/ProductMaster/DeletePacketMaster` | DeletePacketMaster | tblPacketMaster model |
| POST | `api/ProductMaster/DeletePartyDetails` | DeletePartyDetails | tblVender model |
| POST | `api/ProductMaster/DeleteProductMaster` | DeleteProductMaster | tblProducts model |
| POST | `api/ProductMaster/DeletePurityMaster` | DeletePurityMaster | tblPurity purity |
| POST | `api/ProductMaster/DeleteRateOfInterest` | DeleteRateOfInterest | tblRateOfInterest model |
| POST | `api/ProductMaster/DeleteRFIDbyDeviceName` | DeleteRFIDbyDeviceName | tblRFIDThirdParty model |
| POST | `api/ProductMaster/DeleteSchemeInstallment` | DeleteSchemeInstallment | [FromBody] GoldSchemeInstallment model |
| POST | `api/ProductMaster/DeleteSKU` | DeleteSKU | tblSKU model |
| DELETE | `api/ProductMaster/DeleteSKUImage` | DeleteSKUImage | int imageId, string clientCode |
| POST | `api/ProductMaster/DeleteSKUStoneMain` | DeleteSKUStoneMain | tblSKUStoneMain model |
| POST | `api/ProductMaster/DeleteState` | DeleteState | tblState model |
| DELETE | `api/ProductMaster/DeleteStockForClientByBranch` | DeleteStockForClientByBranch | [FromQuery] string ClientCode, [FromQuery] string BranchName |
| POST | `api/ProductMaster/DeleteStockVerificationByDate` | DeleteStockVerificationByDate | [FromBody] DeleteStockVerificationByDateRequest request |
| POST | `api/ProductMaster/DeleteStoneAttributes` | DeleteStoneAttributes | tblStoneAttributes model |
| POST | `api/ProductMaster/DeleteStoneDetails` | DeleteStoneDetails | tblStoneDetails model |
| POST | `api/ProductMaster/DeleteStoneMaster` | DeleteStoneMaster | tblStoneMaster model |
| POST | `api/ProductMaster/DeleteUploadedImage` | DeleteUploadedImage |  |
| POST | `api/ProductMaster/EditUploadedImages` | EditUploadedImages |  |
| POST | `api/ProductMaster/ExportLabelledStockToExcel` | ExportLabelledStockToExcel | [FromBody] GetAllLabeledStockByFilterReqeust model |
| POST | `api/ProductMaster/GetActiveLabelledStockByFilter` | GetActiveLabelledStockByFilter | [FromBody] GetAllLabeledStockByFilterReqeust model |
| POST | `api/ProductMaster/GetAllBatches` | GetAllBatches | [FromBody] StockVerificationBatchQuery request |
| POST | `api/ProductMaster/GetAllBoxMaster` | GetAllBoxMaster | tblBoxDTO model |
| POST | `api/ProductMaster/GetAllCategory` | GetAllCategory | tblCategory tblCategory |
| POST | `api/ProductMaster/GetAllCollection` | GetAllCollection | CollectionRequest model |
| POST | `api/ProductMaster/GetAllCountry` | GetAllCountry | tblCountry model |
| POST | `api/ProductMaster/GetAllCreditPeriod` | GetAllCreditPeriod | tblCreditPeriod model |
| POST | `api/ProductMaster/GetAllCustomerSlab` | GetAllCustomerSlab | tblCustomerSlab model |
| POST | `api/ProductMaster/GetAllDailyRate` | GetAllDailyRate | tblDailyRate model |
| POST | `api/ProductMaster/GetAllDesign` | GetAllDesign | tblDesign model |
| POST | `api/ProductMaster/GetAllDiamondAttributes` | GetAllDiamondAttributes | tblDiamondAttributes model |
| POST | `api/ProductMaster/GetAllDiamondDetails` | GetAllDiamondDetails | tblDiamondDetails model |
| POST | `api/ProductMaster/GetAllDiamondDetailsById` | GetAllDiamondDetailsById | tblDiamondDetails model |
| POST | `api/ProductMaster/GetAllDiamondMaster` | GetAllDiamondMaster | tblDiamondMaster model |
| POST | `api/ProductMaster/GetAllDiamondSizeWeightRate` | GetAllDiamondSizeWeightRate | tblDiamondSizeWeightRate model |
| POST | `api/ProductMaster/GetAllDiamondStock` | GetAllDiamondStock | [FromBody] DiamondStockViewModel model |
| POST | `api/ProductMaster/GetAllDiamondStockSummery` | GetAllDiamondStockSummery | [FromBody] DiamondStockSummeryViewModel model |
| POST | `api/ProductMaster/GetAllDynamicColumnSelection` | GetAllDynamicColumnSelectionByClientCode | [FromBody] DynamicColumnSelectionViewModel model |
| POST | `api/ProductMaster/GetAllEnrollments` | GetAllEnrollments | [FromBody] GoldSchemeEnrollmentViewModel model |
| POST | `api/ProductMaster/GetAllGoldSchemes` | GetAllGoldSchemes | [FromBody] GoldScheme request |
| POST | `api/ProductMaster/GetAllKarigarInDetails` | GetAllKarigarInDetails | tblKarigarInDetails model |
| POST | `api/ProductMaster/GetAllKarigarInDetailsById` | GetAllKarigarInDetailsById | tblKarigarInDetails model |
| POST | `api/ProductMaster/GetAllKarigarOutDetails` | GetAllKarigarOutDetails | tblKarigarOutDetails model |
| POST | `api/ProductMaster/GetAllKarigarOutDetailsById` | GetAllKarigarOutDetailsById | tblKarigarOutDetails model |
| POST | `api/ProductMaster/GetAllLabeledStock` | GetAllLabeledStock | GetAllLabeledStockByFilterReqeust model |
| POST | `api/ProductMaster/GetAllLabeledStockByFilter` | GetAllLabeledStockByFilter | GetAllLabeledStockByFilterReqeust model |
| POST | `api/ProductMaster/GetAllLabeledStockFast` | GetAllLabeledStockFast | [FromBody] GetAllLabeledStockByFilterReqeust model |
| POST | `api/ProductMaster/GetAllLabeledStock-Optimized` | GetAllLabeledStockOptimized | GetAllLabeledStockByFilterReqeust model |
| POST | `api/ProductMaster/GetAllLabelGroups` | GetAllLabelGroups | [FromBody] LabelGroupFilterRequest model |
| POST | `api/ProductMaster/GetAllLatestBatchWise` | GetLatestBatch | [FromBody] LatestBatchRequest request |
| POST | `api/ProductMaster/GetAllLedger` | GetAllLedger | tblLedgerTypes model |
| POST | `api/ProductMaster/GetAllLedgerDetails` | GetAllLedgerDetails | tblLedgerTypesDetails model |
| POST | `api/ProductMaster/GetAllMatchedProducts` | GetAllMatchedProducts | [FromBody] AllMatchedProductRequest request |
| POST | `api/ProductMaster/GetAllOccassion` | GetAllOccassion | tblOccassion model |
| POST | `api/ProductMaster/GetAllPacketMaster` | GetAllPacketMaster | tblPacketMaster model |
| POST | `api/ProductMaster/GetAllPartyDetails` | GetAllPartyDetails | tblVender model |
| POST | `api/ProductMaster/GetAllProductMaster` | GetAllProductMaster | tblProducts model |
| POST | `api/ProductMaster/GetAllPurity` | GetAllPurity | tblPurity purity |
| POST | `api/ProductMaster/GetAllRateOfInterest` | GetAllRateOfInterest | tblRateOfInterest model |
| POST | `api/ProductMaster/GetAllRFID` | GetAllRFID | tblRFID model |
| POST | `api/ProductMaster/GetAllRFIDByDeviceName` | GetAllRFIDByDeviceName | tblRFIDThirdParty model |
| POST | `api/ProductMaster/GetAllSchemeInstallments` | GetAllSchemeInstallments | [FromBody] GoldSchemeInstallment request |
| POST | `api/ProductMaster/GetAllSKU` | GetAllSKU | SKUViewModel model |
| POST | `api/ProductMaster/GetAllSKUById` | GetAllSKUById | tblSKU model |
| POST | `api/ProductMaster/GetAllSKUStoneMain` | GetAllSKUStoneMain | tblSKUStoneMain model |
| GET | `api/ProductMaster/GetAllSKUWithImages` | GetAllSKUWithImages | [FromQuery] string clientCode |
| POST | `api/ProductMaster/GetAllSoldLabelledStock` | GetAllSoldLabelledStock | [FromBody] tblLabelledStock model |
| POST | `api/ProductMaster/GetAllState` | GetAllState | tblState model |
| POST | `api/ProductMaster/GetAllStockAndroid` | GetAllStockAndroid | [FromBody] ClientCodeRequest model |
| POST | `api/ProductMaster/GetAllStockTransfers` | GetAllStockTransfers | GetAllStockTransfersRequest request |
| POST | `api/ProductMaster/GetAllStockVerification` | GetAllStockVerification | [FromBody] StockVerificationFilter filter |
| POST | `api/ProductMaster/GetAllStockVerificationBySession` | GetStockVerificationBatches | [FromBody] StockVerificationBatchQuery request |
| POST | `api/ProductMaster/GetAllStoneAttributes` | GetAllStoneAttributes | tblStoneAttributes model |
| POST | `api/ProductMaster/GetAllStoneDetails` | GetAllStoneDetails | tblStoneDetails model |
| POST | `api/ProductMaster/GetAllStoneDetailsById` | GetAllStoneDetailsById | tblStoneDetails model |
| POST | `api/ProductMaster/GetAllStoneMaster` | GetAllStoneMaster | tblStoneMaster model |
| POST | `api/ProductMaster/GetAllUnlabelledStock` | GetAllUnlabelledStock | tblUnlabelledStock model |
| POST | `api/ProductMaster/GetAllUnlabelledStockByFilter` | GetAllUnlabelledStockByFilter | GetAllUnlabelledStockByFilterRequest model |
| POST | `api/ProductMaster/GetAllUnlabelledStockSummery` | GetAllUnlabelledStockSummery | [FromBody] GetUnlabelledStockSummeryRequest request |
| POST | `api/ProductMaster/GetAllUsedAndUnusedTag` | GetAllUsedAndUnused | RFIDUsageRequest model |
| POST | `api/ProductMaster/GetBarcodeByTid` | GetBarcodeByTid | [FromBody] RFIDByTidRequest model |
| POST | `api/ProductMaster/GetBatchedLabelledStock` | GetBatchedLabelledStock | tblLabelledStock model |
| POST | `api/ProductMaster/GetBoxMasterById` | GetBoxMasterById | tblBoxDTO model |
| POST | `api/ProductMaster/GetBranchAddresses` | GetBranchAddresses | [FromBody] GetBranchAddressesRequest request |
| GET | `api/ProductMaster/GetBranchAddresses` | GetBranchAddressesGet | [FromQuery] string clientCode |
| POST | `api/ProductMaster/GetCategoryById` | GetCategoryById | tblCategory tblCategory |
| POST | `api/ProductMaster/GetCollectionById` | GetCollectionById | tblCollection model |
| POST | `api/ProductMaster/GetCollectionReport` | GetCollectionReport | [FromBody] CollectionReportView request |
| POST | `api/ProductMaster/GetCombinedSV` | GetCombinedStockVerification | [FromBody] CombinedRequest request |
| POST | `api/ProductMaster/GetConsolidationStockVerificationReport` | GetConsolidationStockVerificationReport | [FromBody] ConsolidationStockVerificationReportRequest request |
| POST | `api/ProductMaster/GetCountryById` | GetCountryById | tblCountry model |
| POST | `api/ProductMaster/GetCreditPeriodById` | GetCreditPeriodById | tblCreditPeriod model |
| POST | `api/ProductMaster/GetCustomerSlabById` | GetCustomerSlabById | tblCustomerSlab model |
| POST | `api/ProductMaster/GetDailyRateById` | GetDailyRateById | tblDailyRate model |
| POST | `api/ProductMaster/GetDesignById` | GetDesignById | tblDesign model |
| POST | `api/ProductMaster/GetDiamondAttributesById` | GetDiamondAttributesById | tblDiamondAttributes model |
| POST | `api/ProductMaster/GetDiamondMasterById` | GetDiamondMasterById | tblDiamondMaster model |
| POST | `api/ProductMaster/GetDiamondSizeWeightRateById` | GetDiamondSizeWeightRateById | tblDiamondSizeWeightRate model |
| POST | `api/ProductMaster/GetDiamondSizeWeightRateTemplate` | GetDiamondSizeWeightRateTemplate | GetDiamondSizeWeightRateTemplateRequest request |
| POST | `api/ProductMaster/GetDiamondStockById` | GetDiamondStockById | [FromBody] DiamondStockViewModel model |
| POST | `api/ProductMaster/GetEnrollmentById` | GetEnrollmentById | [FromBody] GoldSchemeEnrollmentViewModel model |
| POST | `api/ProductMaster/GetExcelExportFields` | GetExcelExportFields | [FromBody] ExcelExportTemplateRequest model |
| POST | `api/ProductMaster/GetExcelExportTemplateById` | GetExcelExportTemplateById | [FromBody] ExcelExportTemplateRequest model |
| POST | `api/ProductMaster/GetExcelExportTemplates` | GetExcelExportTemplates | [FromBody] ExcelExportTemplateRequest model |
| POST | `api/ProductMaster/GetGoldSchemeById` | GetGoldSchemeById | [FromBody] GoldSchemeByIdRequest request |
| POST | `api/ProductMaster/GetGoldSchemeDashboard` | GetGoldSchemeDashboard | [FromBody] GoldSchemeDashboardRequestDTO request |
| POST | `api/ProductMaster/GetLabeledStockById` | GetLabeledStockById | tblLabelledStock model |
| POST | `api/ProductMaster/GetLabelGroupById` | GetLabelGroupById | [FromBody] LabelGroupByIdRequest model |
| POST | `api/ProductMaster/GetLabelledStockByTIDNumbers` | GetLabelledStockByTIDNumbers | [FromBody] GetLabelledStockByTIDRequest model |
| POST | `api/ProductMaster/GetLedgerById` | GetLedgerById | tblLedgerTypes model |
| POST | `api/ProductMaster/GetLedgerDetailsById` | GetLedgerDetailsById | tblLedgerTypesDetails model |
| POST | `api/ProductMaster/GetMatchedConsolidationStockVerificationReport` | GetMatchedConsolidationStockVerificationReport | [FromBody] ConsolidationStockVerificationReportRequest request |
| POST | `api/ProductMaster/GetMaturityBenefitOptions` | GetMaturityBenefitOptions | [FromBody] MaturityBenefitOptionRequest request |
| POST | `api/ProductMaster/GetMaturityClosed` | GetMaturityClosed | [FromBody] DataTransferObject.DTOs.RequestDTOs.MaturityBenefitFilter filter |
| POST | `api/ProductMaster/GetOccassionById` | GetOccassionById | tblOccassion model |
| POST | `api/ProductMaster/GetPacketMasterById` | GetPacketMasterById | tblPacketMaster model |
| POST | `api/ProductMaster/GetPartyDetailsById` | GetPartyDetailsById | tblVender model |
| POST | `api/ProductMaster/GetProductMasterById` | GetProductMasterById | tblProducts model |
| POST | `api/ProductMaster/GetPurityById` | GetPurityById | tblPurity purity |
| POST | `api/ProductMaster/GetRateOfInterestById` | GetRateOfInterestById | tblRateOfInterest model |
| POST | `api/ProductMaster/GetRFIDTransactionDetails` | GetRFIDTransactionDetails | RFIDGunTransaction model |
| POST | `api/ProductMaster/GetSchemeInstallmentById` | GetSchemeInstallmentById | [FromBody] GoldSchemeInstallment model |
| GET | `api/ProductMaster/GetSKUImages` | GetSKUImages | int skuId, string clientCode |
| POST | `api/ProductMaster/GetSKUStoneMainById` | GetSKUStoneMainById | tblSKUStoneMain model |
| GET | `api/ProductMaster/GetSquareDevices` | GetSquareDevices | string clientCode |
| POST | `api/ProductMaster/GetStateById` | GetStateById | tblState model |
| POST | `api/ProductMaster/GetStockNotifications` | GetStockNotifications | [FromBody] NotificationRequest request |
| POST | `api/ProductMaster/GetStockReport` | GetStockReport | LabelledStockReportViewModel model |
| POST | `api/ProductMaster/GetStockSummaryDesignSkuWise` | GetStockSummaryDesignSkuWise | [FromBody] StockThresholdRequest request |
| POST | `api/ProductMaster/GetStockTakingMatchedList` | GetStockTakingMatchedList | [FromBody] StockTakingMatchedListRequest request |
| GET | `api/ProductMaster/GetStockTakingMatchedList` | GetStockTakingMatchedListGet | [FromQuery] string clientCode, [FromQuery] string branchAddress, [FromQuery] string stockTakingDate, [FromQuery] string counterNumber = null, [FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0 |
| POST | `api/ProductMaster/GetStockTakingMatchedListByBranchId` | GetStockTakingMatchedListByBranchId | [FromBody] StockTakingMatchedByBranchIdRequest request |
| GET | `api/ProductMaster/GetStockTakingMatchedListByBranchId` | GetStockTakingMatchedListByBranchIdGet | [FromQuery] string clientCode, [FromQuery] int branchId, [FromQuery] int counterId, [FromQuery] int boxId, [FromQuery] int pocketId, [FromQuery] int packetId, [FromQuery] string stockTakingDate, [FromQuery] string date |
| POST | `api/ProductMaster/GetStockTakingUnmatchedList` | GetStockTakingUnmatchedList | [FromBody] StockTakingMatchedListRequest request |
| GET | `api/ProductMaster/GetStockTakingUnmatchedList` | GetStockTakingUnmatchedListGet | [FromQuery] string clientCode, [FromQuery] string branchAddress, [FromQuery] string stockTakingDate |
| POST | `api/ProductMaster/GetStockTakingUnmatchedListByBranchId` | GetStockTakingUnmatchedListByBranchId | [FromBody] StockTakingMatchedByBranchIdRequest request |
| GET | `api/ProductMaster/GetStockTakingUnmatchedListByBranchId` | GetStockTakingUnmatchedListByBranchIdGet | [FromQuery] string clientCode, [FromQuery] int branchId, [FromQuery] int counterId, [FromQuery] int boxId, [FromQuery] int pocketId, [FromQuery] int packetId, [FromQuery] string stockTakingDate, [FromQuery] string date |
| POST | `api/ProductMaster/GetStockTransfersItem` | GetStockTransfersItem | GetStockTransferItemRequest request |
| POST | `api/ProductMaster/GetStockTransferTypes` | GetStockTransferTypes | tblStockTransferTypes model |
| POST | `api/ProductMaster/GetStockVerificationByBranch` | GetStockVerificationByBranch | [FromBody] StockVerificationByBranchRequest request |
| POST | `api/ProductMaster/GetStockVerificationById` | GetStockVerificationById | [FromBody] StockVerificationByIdRequest request |
| POST | `api/ProductMaster/GetStockVerificationReport` | GetStockVerificationReport | [FromBody] StockVerificationReportRequest request |
| POST | `api/ProductMaster/GetStoneAttributesById` | GetStoneAttributesById | tblStoneAttributes model |
| POST | `api/ProductMaster/GetStoneMasterById` | GetStoneMasterById | tblStoneMaster model |
| POST | `api/ProductMaster/GetTenureCompletedMaturityList` | GetTenureCompletedMaturityList | [FromBody] TenureCompletedMaturityRequestDTO request |
| POST | `api/ProductMaster/GetTidByBarcode` | GetTidByBarcode | [FromBody] RFIDByBarcodeRequest model |
| POST | `api/ProductMaster/GetUnlabelledById` | GetUnlabelledById | tblUnlabelledStock model |
| POST | `api/ProductMaster/GetUploadedImages` | GetUploadedImages |  |
| POST | `api/ProductMaster/history-report` | RFIDHistoryReport | [FromBody] RFIDHistoryReportRequest req |
| POST | `api/ProductMaster/ImportLabelledStock` | ImportLabelledStock |  |
| POST | `api/ProductMaster/ImportVenderList` | ImportVenderList |  |
| POST | `api/ProductMaster/InsertBulkLabelledStock` | InsertBulkLabelledStock |  |
| POST | `api/ProductMaster/InsertLabelledStock` | InsertLabelledStock | List<LabelledStockEntryViewModel> model |
| POST | `api/ProductMaster/InsertLabelledStockWithFile` | InsertLabelledStockWithFile | [FromForm] IFormFile jsonFile, [FromForm] string ClientCode |
| POST | `api/ProductMaster/MapItemCodeToProductCode` | MapItemCodeToProductCode | [FromBody] ClientCodeRequestsDTO request |
| POST | `api/ProductMaster/MarkNotificationsAsRead` | MarkNotificationsAsRead | [FromBody] MarkNotificationRequest request |
| POST | `api/ProductMaster/PaireCustomerVendorId` | PaireCustomerVendorId | PaireCustomerVendorViewModel model |
| POST | `api/ProductMaster/Replaceimages` | Replaceimages | tblLabelledStock model |
| POST | `api/ProductMaster/ResetReadNotifications` | ResetReadNotifications | [FromBody] ResetNotificationRequest request |
| POST | `api/ProductMaster/SaveDiamondSizeWeightRateTemplate` | SaveDiamondSizeWeightRateTemplate | tblDiamondSizeWeightRateTemplateViewModel model |
| POST | `api/ProductMaster/SaveExcelExportTemplate` | SaveExcelExportTemplate | [FromBody] ExcelExportTemplateRequest model |
| POST | `api/ProductMaster/SaveRFIDTransactionDetails` | SaveRFIDTransactionDetails | List<RFIDGunTransaction> model |
| GET | `api/ProductMaster/SecureData` | SecureData |  |
| POST | `api/ProductMaster/send-reminder` | SendInstallmentReminder | [FromBody] GoldSchemeReminderRequest model |
| POST | `api/ProductMaster/SetDefaultExcelExportTemplate` | SetDefaultExcelExportTemplate | [FromBody] ExcelExportTemplateRequest model |
| POST | `api/ProductMaster/SyncLabelledStockTIDFromRfidTable` | SyncLabelledStockTIDFromRfidTable | [FromBody] ClientCodeRequestsDTO request |
| GET | `api/ProductMaster/TestSquareConnection` | TestSquareConnection | string clientCode |
| POST | `api/ProductMaster/TestSquareWebhook` | TestSquareWebhook | [FromBody] JsonElement payload |
| POST | `api/ProductMaster/UpdateBoxMaster` | UpdateBoxMaster | tblBoxDTO model |
| POST | `api/ProductMaster/UpdateCategoryMaster` | UpdateCategoryMaster | tblCategory tblCategory |
| POST | `api/ProductMaster/UpdateCollection` | UpdateCollection | CollectionRequest model |
| POST | `api/ProductMaster/UpdateCountry` | UpdateCountry | tblCountry model |
| POST | `api/ProductMaster/UpdateCreditPeriod` | UpdateCreditPeriod | tblCreditPeriod model |
| POST | `api/ProductMaster/UpdateCustomerSlab` | UpdateCustomerSlab | tblCustomerSlab model |
| POST | `api/ProductMaster/UpdateDailyRate` | UpdateDailyRate | tblDailyRate model |
| POST | `api/ProductMaster/UpdateDailyRates` | UpdateDailyRates | List<tblDailyRate> model |
| POST | `api/ProductMaster/UpdateDesign` | UpdateDesign | tblDesign model |
| POST | `api/ProductMaster/UpdateDiamondAttributes` | UpdateDiamondAttributes | tblDiamondAttributes model |
| POST | `api/ProductMaster/UpdateDiamondDetails` | UpdateDiamondDetails | tblDiamondDetails model |
| POST | `api/ProductMaster/UpdateDiamondMaster` | UpdateDiamondMaster | tblDiamondMaster model |
| POST | `api/ProductMaster/UpdateDiamondSizeWeightRate` | UpdateDiamondSizeWeightRate | tblDiamondSizeWeightRate model |
| POST | `api/ProductMaster/UpdateDiamondStock` | UpdateDiamondStock | [FromBody] List<DiamondStockViewModel> models |
| POST | `api/ProductMaster/UpdateDynamicColumnSelection` | UpdateDynamicColumnSelection | [FromBody] DynamicColumnSelectionViewModel model |
| POST | `api/ProductMaster/UpdateEnrollment` | UpdateEnrollment | [FromBody] GoldSchemeEnrollmentViewModel model |
| POST | `api/ProductMaster/UpdateGoldScheme` | UpdateGoldScheme | [FromBody] GoldScheme model |
| POST | `api/ProductMaster/UpdateKarigarInDetails` | UpdateKarigarInDetails | tblKarigarInDetails model |
| POST | `api/ProductMaster/UpdateKarigarOutDetails` | UpdateKarigarOutDetails | tblKarigarOutDetails model |
| POST | `api/ProductMaster/UpdateLabeledStock` | UpdateLabeledStock | List<LabelledStockEntryViewModel> model |
| POST | `api/ProductMaster/UpdateLabelGroup` | UpdateLabelGroup | [FromBody] LabelledStockGroupRequest model |
| POST | `api/ProductMaster/UpdateLabelledStockFromRFIDGun` | UpdateLabelledStockFromRFIDGun | List<tblLabelledStock> model |
| POST | `api/ProductMaster/UpdateLabelledStockMakingValues` | UpdateLabelledStockMakingValues | UpdateLabelledStockMakingRequest model |
| POST | `api/ProductMaster/UpdateLabelledStockSquareIds` | UpdateLabelledStockSquareIds | [FromBody] UpdateLabelledStockSquareIdsRequest request |
| POST | `api/ProductMaster/UpdateLabelledStockStatus` | UpdateLabelledStockStatus | [FromBody] List<UpdateLabelledStockStatusRequest> request |
| POST | `api/ProductMaster/UpdateLabelStockStatus` | UpdateLabelStockStatus | [FromBody] List<UpdateLabelledStockStatusRequest> requestList |
| POST | `api/ProductMaster/UpdateLedger` | UpdateLedger | tblLedgerTypes model |
| POST | `api/ProductMaster/UpdateLedgerDetails` | UpdateLedgerDetails | tblLedgerTypesDetails model |
| POST | `api/ProductMaster/UpdateOccassion` | UpdateOccassion | tblOccassion model |
| POST | `api/ProductMaster/UpdatePacketMaster` | UpdatePacketMaster | tblPacketMaster model |
| POST | `api/ProductMaster/UpdatePartyDetails` | UpdatePartyDetails | tblVender model |
| POST | `api/ProductMaster/UpdateProductMaster` | UpdateProductMaster | tblProducts model |
| POST | `api/ProductMaster/UpdatePurityMaster` | UpdatePurityMaster | tblPurity purity |
| POST | `api/ProductMaster/UpdateRateOfInterest` | UpdateRateOfInterest | tblRateOfInterest model |
| POST | `api/ProductMaster/UpdateRFIDGunEPCValue` | UpdateRFIDGunEPCValue | List<RFIDGunTransaction> model |
| POST | `api/ProductMaster/UpdateRFIDTransactionDetails` | UpdateRFIDTransactionDetails | List<RFIDGunTransaction> model |
| POST | `api/ProductMaster/UpdateSKU` | UpdateSKU | SKUViewModel model |
| PUT | `api/ProductMaster/UpdateSKUImage` | UpdateSKUImage | int imageId, string newImageUrl, string clientCode |
| POST | `api/ProductMaster/UpdateSKUStoneMain` | UpdateSKUStoneMain | List<tblSKUStoneMain> model |
| POST | `api/ProductMaster/UpdateState` | UpdateState | tblState model |
| POST | `api/ProductMaster/UpdateStockTransferMasterDetails` | UpdateStockTransferMasterDetails | StockTransferTypeViewModel model |
| POST | `api/ProductMaster/UpdateStockVerificationById` | UpdateStockVerificationById | [FromBody] UpdateStockVerificationRequest request |
| POST | `api/ProductMaster/UpdateStoneAttributes` | UpdateStoneAttributes | tblStoneAttributes model |
| POST | `api/ProductMaster/UpdateStoneDetails` | UpdateStoneDetails | tblStoneDetails model |
| POST | `api/ProductMaster/UpdateStoneMaster` | UpdateStoneMaster | tblStoneMaster model |
| POST | `api/ProductMaster/UpdateTIDFromInvertedHexCode` | UpdateTIDFromInvertedHexCode | [FromBody] ClientCodeRequestsDTO request |
| POST | `api/ProductMaster/UpdateUnlabelledStock` | UpdateUnlabelledStock | tblUnlabelledStock model |
| POST | `api/ProductMaster/UpdateUnlabelledStockStatus` | UpdateUnlabelledStockStatus | UpdateUnlabelledStockStatusRequest request |
| POST | `api/ProductMaster/UploadBulkProductImagesByItemCode` | UploadBulkProductImagesByItemCode |  |
| POST | `api/ProductMaster/UploadImagesByClientCode` | UploadImagesByClientCode |  |
| POST | `api/ProductMaster/UploadItemWiseImages` | UploadItemWiseImages |  |
| POST | `api/ProductMaster/UploadSKUImageByClientCode` | UploadSKUImageByClientCode |  |

---

## ProductScanController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| GET | `api/ProductScan/Check` | Check |  |
| POST | `api/ProductScan/GetBranchAddresses` | GetBranchAddresses | [FromBody] GetBranchAddressesRequest request |
| GET | `api/ProductScan/GetBranchAddresses` | GetBranchAddressesGet | [FromQuery] string clientCode |
| GET | `api/ProductScan/GetByItemCode/{itemCode}` | GetByItemCode | [FromRoute] string itemCode, [FromQuery] string? clientCode = null |
| POST | `api/ProductScan/GetStockTakingMatchedList` | GetStockTakingMatchedList | [FromBody] StockTakingMatchedListRequest request |
| GET | `api/ProductScan/GetStockTakingMatchedList` | GetStockTakingMatchedListGet | [FromQuery] string clientCode, [FromQuery] string branchAddress, [FromQuery] string stockTakingDate, [FromQuery] string counterNumber = null, [FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0 |
| POST | `api/ProductScan/GetStockTakingMatchedListByBranchId` | GetStockTakingMatchedListByBranchId | [FromBody] StockTakingMatchedByBranchIdRequest request |
| GET | `api/ProductScan/GetStockTakingMatchedListByBranchId` | GetStockTakingMatchedListByBranchIdGet | [FromQuery] string clientCode, [FromQuery] int branchId, [FromQuery] int counterId, [FromQuery] int boxId, [FromQuery] int pocketId, [FromQuery] int packetId, [FromQuery] string stockTakingDate, [FromQuery] string date |
| POST | `api/ProductScan/GetStockTakingUnmatchedList` | GetStockTakingUnmatchedList | [FromBody] StockTakingMatchedListRequest request |
| GET | `api/ProductScan/GetStockTakingUnmatchedList` | GetStockTakingUnmatchedListGet | [FromQuery] string clientCode, [FromQuery] string branchAddress, [FromQuery] string stockTakingDate |
| POST | `api/ProductScan/GetStockTakingUnmatchedListByBranchId` | GetStockTakingUnmatchedListByBranchId | [FromBody] StockTakingMatchedByBranchIdRequest request |
| GET | `api/ProductScan/GetStockTakingUnmatchedListByBranchId` | GetStockTakingUnmatchedListByBranchIdGet | [FromQuery] string clientCode, [FromQuery] int branchId, [FromQuery] int counterId, [FromQuery] int boxId, [FromQuery] int pocketId, [FromQuery] int packetId, [FromQuery] string stockTakingDate, [FromQuery] string date |
| POST | `api/ProductScan/Scan` | Scan | [FromBody] ProductScanRequest request |
| GET | `api/ProductScan/Scan` | ScanGet | [FromQuery] string code, [FromQuery] string? clientCode = null |

---

## RefineryController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Refinery/AssignToEmployee` | AssignToEmployee | [FromBody] BatchAssignEmployeeRequest request |
| POST | `api/Refinery/AssignToRefinery` | AssignToRefinery | [FromBody] BatchAssignRefineryRequest request |
| POST | `api/Refinery/CreateBatch` | CreateBatch | [FromBody] BatchCreateRequest request |
| DELETE | `api/Refinery/DeleteAssignEmployee` | DeleteAssignEmployee | [FromBody] DeleteAssignEmployeeRequest request |
| DELETE | `api/Refinery/DeleteBatch` | DeleteBatch | [FromBody] DeleteBatchRequest request |
| POST | `api/Refinery/GetAllAssignToEmployee` | GetAllAssignToEmployee | [FromBody] GetAllAssignToEmployeeRequest request |
| POST | `api/Refinery/GetAllBatches` | GetAllBatches | [FromBody] GetAllBatchesRequest request |
| GET | `api/Refinery/GetAllBatchesAndProductsByClientCode/{clientCode}` | GetAllBatchesAndProductsByClientCode | string clientCode |
| POST | `api/Refinery/GetAllProductsAssignedToRefinery` | GetAllProductsAssignedToRefinery | [FromBody] GetAllProductsAssignedToRefineryRequest request |
| POST | `api/Refinery/GetAllReturnsFromEmployees` | GetAllReturnsFromEmployees | [FromBody] GetAllReturnsFromEmployeesRequest request |
| POST | `api/Refinery/GetAllStockReturnedFromEmployee` | GetAllStockReturnedFromEmployee | [FromBody] GetAllStockReturnedFromEmployeeRequest request |
| POST | `api/Refinery/GetAllStockReturnedFromRefinery` | GetAllStockReturnedFromRefinery | [FromBody] GetAllStockReturnedFromRefineryRequest request |
| POST | `api/Refinery/GetAssignStockByEmployeeName` | GetAssignStockByEmployeeName | [FromBody] GetAssignStockByEmployeeNameRequest request |
| POST | `api/Refinery/GetBatchById` | GetBatchById | [FromBody] GetBatchByIdRequest request |
| POST | `api/Refinery/GetRefineryReport` | GetRefineryReport | [FromBody] GetRefineryReportRequest request |
| POST | `api/Refinery/GetRefineryReportFiltered` | GetRefineryReportFiltered | [FromBody] GetRefineryReportFilteredRequest request |
| POST | `api/Refinery/GetRefineryReportSummary` | GetRefineryReportSummary | [FromBody] GetRefineryReportSummaryRequest request |
| POST | `api/Refinery/ReturnFromEmployee` | ReturnFromEmployee | [FromBody] BatchReturnEmployeeRequest request |
| POST | `api/Refinery/ReturnFromRefinery` | ReturnFromRefinery | [FromBody] BatchReturnRefineryRequest request |
| PUT | `api/Refinery/UpdateAssignEmployee` | UpdateAssignEmployee | [FromBody] UpdateAssignEmployeeRequest request |
| PUT | `api/Refinery/UpdateBatch` | UpdateBatch | [FromBody] UpdateBatchRequest request |

---

## ReportsController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Reports/AddCustomReportStructure` | AddCustomReportStructure | CustomReportStructureViewModel model |
| POST | `api/Reports/AddCustomStockReport` | AddCustomStockReport | [FromBody] CustomStockReportViewModel model |
| POST | `api/Reports/CustomerDashboardChart` | CustomerDashboardChart | [FromBody] CustomerDashboardRequest model |
| POST | `api/Reports/CustomerDashboardCustomers` | CustomerDashboardCustomers | [FromBody] CustomerDashboardRequest model |
| POST | `api/Reports/CustomerDashboardDuePayments` | CustomerDashboardDuePayments | [FromBody] CustomerDashboardRequest model |
| POST | `api/Reports/CustomerDashboardRecentActivity` | CustomerDashboardRecentActivity | [FromBody] CustomerDashboardRequest model |
| POST | `api/Reports/CustomerDashboardSummary` | CustomerDashboardSummary | [FromBody] CustomerDashboardRequest model |
| POST | `api/Reports/CustomerLedgerReport` | CustomerLedgerReport | CustomerLedgerReportView model |
| POST | `api/Reports/DeleteCustomReportStructure` | DeleteCustomReportStructure | [FromBody] CustomReportStructureViewModel model |
| POST | `api/Reports/GetAllCustomReportStructure` | GetAllCustomReportStructure | [FromBody] CustomReportStructureViewModel model |
| POST | `api/Reports/GetAllCustomStockReports` | GetAllCustomStockReports | [FromBody] CustomStockReportViewModel request |
| POST | `api/Reports/GetCategoryWiseMetal` | GetCategoryWiseMetalTotals | [FromQuery] string clientCode |
| POST | `api/Reports/GetCategoryWiseMetalHallmarkStatusTotals` | GetCategoryWiseMetalHallmarkStatusTotals | [FromBody] ClientCodeRequest req |
| POST | `api/Reports/GetCategoryWiseMetalTotals` | GetCategoryWiseMetalTotals | [FromBody] ClientCodeRequest req |
| GET | `api/Reports/GetCategoryWiseMetalTotalsDebit` | GetCategoryWiseMetalTotalsDebit | [FromQuery] string clientCode |
| POST | `api/Reports/GetCategoryWisePureMetalTotals` | GetCategoryWisePureMetalTotals | [FromBody] ClientCodeRequest req |
| POST | `api/Reports/GetCustomReportStructureById` | GetCustomReportStructureById | [FromBody] CustomReportStructureViewModel model |
| POST | `api/Reports/GetCustomStockReportById` | GetCustomStockReportById | [FromBody] CustomStockReportViewModel request |
| POST | `api/Reports/GetLotsWithRemainingWeight` | GetLotsWithRemainingWeight | [FromBody] LotAuditRequest model |
| POST | `api/Reports/GetStockHistoryReport` | GetStockHistoryReport | [FromBody] StockHistoryReportRequest model |
| POST | `api/Reports/GetStockReportSummary` | GetStockReportSummary | ClientCodeRequest model |
| POST | `api/Reports/LotAuditReport` | LotAuditReport | LotAuditReportView model |
| POST | `api/Reports/LotAuditReportNew` | LotAuditReportNew | [FromBody] LotAuditRequest model |
| POST | `api/Reports/oldMetalSummary` | GetMetalSummary | [FromQuery] string clientCode |
| POST | `api/Reports/saleReports` | GetSaleReport | [FromBody] SaleReportView model |
| POST | `api/Reports/SKUStockReport` | SKUStockReport | SKUStockReport model |
| POST | `api/Reports/SKUVendorwiseReport` | SKUVendorwiseReport | SKUKarigarwiseReportModel model |
| POST | `api/Reports/StockReportByBox` | StockReportByBox | BoxWiseStockReportparm model |
| POST | `api/Reports/StockReportByCategory` | StockReportByCategory | CategoryWiseStockReport model |
| POST | `api/Reports/StockReportByDesign` | StockReportByDesign | DesignWiseStockReport model |
| POST | `api/Reports/StockReportByPacket` | StockReportByPacket | PacketWiseStockReportParam model |
| POST | `api/Reports/StockReportByProduct` | StockReportByProduct | ProductWiseStockReport model |
| POST | `api/Reports/StockReportByPurity` | StockReportByPurity | PurityWiseStockReport model |
| POST | `api/Reports/StockTransferHistoryReport` | StockTransferHistoryReport | GetAllStockTransfersRequest model |
| POST | `api/Reports/UpdateCustomReportStructure` | UpdateCustomReportStructure | CustomReportStructureViewModel model |
| POST | `api/Reports/UpdateCustomStockReport` | UpdateCustomStockReport | [FromBody] CustomStockReportViewModel model |
| POST | `api/Reports/UpdateLotApprovalStatus` | UpdateLotApprovalStatus | [FromBody] UpdateLotApprovalRequest model |
| POST | `api/Reports/VendorOutStandingReport` | VendorOutStandingReport | VendorOutStandingView model |
| POST | `api/Reports/VendorPurchaseRegisterReport` | VendorPurchaseRegisterReport | LotAuditReportView model |

---

## RFIDDeviceController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/RFIDDevice/AddRFID` | AddRFID | [FromBody] List<tblRFIDdetails> models |
| POST | `api/RFIDDevice/AddRFIDDevice` | AddRFIDDevice | tblRFIDDevices devices |
| POST | `api/RFIDDevice/AssignRFIDDeviceToBranchCounter` | AssignRFIDDeviceToBranchCounter | RFIDDeviceAssignmentRequest request |
| POST | `api/RFIDDevice/DeleteRFIDByClientAndDevice` | DeleteRFIDByClientAndDevice | tblRFIDdetails model |
| POST | `api/RFIDDevice/DeleteRFIDDevice` | DeleteRFIDDevice | tblRFIDDevices devices |
| POST | `api/RFIDDevice/GetAllRFIDDetails` | GetAllRFIDDetails | [FromBody] tblRFIDdetails model |
| POST | `api/RFIDDevice/GetAllRFIDDevice` | GetAllRfIDDevice | tblRFIDDevices model |
| POST | `api/RFIDDevice/Getbyid` | GetbyId | [FromBody] tblRFIDdetails model |
| POST | `api/RFIDDevice/GetRFIDDeviceAssignments` | GetRFIDDeviceAssignments | RFIDDeviceAssignmentQuery request |
| POST | `api/RFIDDevice/GetRFIDDevicesById` | GetRFIDDevicesById | tblRFIDDevices model |
| POST | `api/RFIDDevice/RFIDDeviceLogin` | RFIDDeviceLogin | tblRFIDDevices devices |
| POST | `api/RFIDDevice/RFIDWebhook` | RFIDWebhook | [FromBody] List<tblRFIDdetails> models |
| POST | `api/RFIDDevice/UpdateRFIDDevice` | UpdateRFIDDevice | tblRFIDDevices devices |
| POST | `api/RFIDDevice/UpdateRFIDDeviceFCMToken` | UpdateRFIDDeviceFCMToken | tblRFIDDevices devices |

---

## RFIDLabelTemplateController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/RFIDLabelTemplate/AddTemplate` | AddTemplate | [FromBody] AddRFIDLabelTemplateRequest request |
| POST | `api/RFIDLabelTemplate/DeleteTemplate` | DeleteTemplate | [FromBody] GetTemplateById payload |
| POST | `api/RFIDLabelTemplate/GenerateLabels` | GenerateLabels | [FromBody] GenerateLabelRequest request |
| POST | `api/RFIDLabelTemplate/GetAllTemplates` | GetAllTemplates | [FromBody] GetAllTemplate payload |
| POST | `api/RFIDLabelTemplate/GetTemplateById` | GetTemplateByIdAsync | [FromBody] GetTemplateById payload |
| POST | `api/RFIDLabelTemplate/UpdateTemplate` | UpdateTemplate | [FromBody] AddRFIDLabelTemplateRequest request |

---

## RoleManagementController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/RoleManagement/AddAllUserPermissions` | AddAllUserPermissions | RMUserAllPagePermissionsViewModel model |
| POST | `api/RoleManagement/AddAllUserPermissionsNew` | AddAllUserPermissionsNew | [FromBody] RMUserAllPagePermissionsViewModel model |
| POST | `api/RoleManagement/AddNewRole` | AddCategoryMaster | RMRoles rmRoles |
| POST | `api/RoleManagement/AddPageDetails` | AddPageDetails | [FromBody] List<RMPage> models |
| POST | `api/RoleManagement/AddPageRolePermissions` | AddPageRolePermissions | RMPagePermissionsViewModel model |
| POST | `api/RoleManagement/AddRoleSequence` | AddRoleSequence | RoleSequenceRequestDTO model |
| POST | `api/RoleManagement/AssignUserRolePermissions` | AssignUserRolePermissions | RMUserPermissions model |
| POST | `api/RoleManagement/DeleteNewRole` | DeleteNewRole | RMRoles role |
| POST | `api/RoleManagement/DeletePageDetails` | DeletePageDetails | [FromBody] DeletePagePermissionRequest request |
| POST | `api/RoleManagement/DeletePagePermissions` | DeletePagePermissions | [FromBody] DeletePagePermissionRequest request |
| POST | `api/RoleManagement/DeleteRoleSequence` | DeleteRoleSequence | RoleSequenceRequestDTO model |
| POST | `api/RoleManagement/GetAllEmployees` | GetAllEmployees | tblEmployee model |
| POST | `api/RoleManagement/GetAllNewRolesDetails` | GetAllNewRolesDetails | RMRoles model |
| POST | `api/RoleManagement/GetAllPageDetails` | GetAllPageDetails | RMPage model |
| POST | `api/RoleManagement/GetAllPlans` | GetAllPlans | PlanViewModel model |
| POST | `api/RoleManagement/GetAllRoleSequence` | GetAllRoleSequence | RoleSequenceRequestDTO model |
| POST | `api/RoleManagement/GetAllUserPermissions` | GetAllUserPermissions | RMUserAllPagePermissionsViewModel model |
| POST | `api/RoleManagement/GetAllUserPermissions-Optimized` | GetAllUserPermissionsOptimized | RMUserAllPagePermissionsViewModel model |
| POST | `api/RoleManagement/GetAllUserRolePermissions` | GetAllUserRolePermissions | RMUserPermissions model |
| POST | `api/RoleManagement/GetRoleSequenceById` | GetRoleSequenceById | RoleSequenceRequestDTO model |
| POST | `api/RoleManagement/HardDeleteRoleSequence` | HardDeleteRoleSequence | RoleSequenceRequestDTO model |
| POST | `api/RoleManagement/UpdateEmployeeStatus` | UpdateEmployeeStatus | tblEmployee model |
| POST | `api/RoleManagement/UpdateNewRole` | UpdateNewRole | RMRoles rmRoles |
| POST | `api/RoleManagement/UpdateRoleSequence` | UpdateRoleSequence | RoleSequenceRequestDTO model |

---

## SampleInOutController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/RFIDDashboard/SampleInOut/CreateSampleIn` | CreateSampleIn | [FromBody] CreateSampleInRequest request |
| POST | `api/RFIDDashboard/SampleInOut/CreateSampleOut` | CreateSampleOut | [FromBody] CreateSampleOutRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetAllCustomers` | GetAllCustomers | [FromBody] SamplePartyListRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetAllEmployees` | GetAllEmployees | [FromBody] SamplePartyListRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetAllSampleOutList` | GetAllSampleOutList | [FromBody] AllSampleOutListRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetAllVendors` | GetAllVendors | [FromBody] SamplePartyListRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetPendingItems` | GetPendingItems | [FromBody] PendingSamplesRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetPendingSampleOutLotNosByParty` | GetPendingSampleOutLotNosByParty | [FromBody] PartyPendingSampleLotsRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetSampleLotByNo` | GetSampleLotByNo | [FromBody] SampleLotRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetSampleLotItems` | GetSampleLotItems | [FromBody] SampleLotItemsRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetSampleOutLots` | GetSampleOutLots | [FromBody] SampleLotsRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetSampleOutNextNumber` | GetSampleOutNextNumber | [FromBody] SampleNextLotNoRequest request |
| POST | `api/RFIDDashboard/SampleInOut/GetSampleReport` | GetSampleReport | [FromBody] SampleReportRequest request |

---

## ShiftTimeMasterController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/ShiftTimeMaster/AddShiftTimeMaster` | AddShiftTimeMaster | [FromBody] AddShiftTimeMasterRequest request |
| POST | `api/ShiftTimeMaster/DeleteShiftTimeMaster` | DeleteShiftTimeMaster | [FromBody] DeleteShiftTimeMasterRequest request |
| POST | `api/ShiftTimeMaster/GetAllShiftTimeMaster` | GetAllShiftTimeMaster | [FromBody] GetAllShiftTimeMasterRequest request |
| POST | `api/ShiftTimeMaster/GetShiftTimeMasterById` | GetShiftTimeMasterById | [FromBody] GetShiftTimeMasterByIdRequest request |
| POST | `api/ShiftTimeMaster/UpdateShiftTimeMaster` | UpdateShiftTimeMaster | [FromBody] UpdateShiftTimeMasterRequest request |

---

## SquareCatalogController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/SquareCatalog/Forward` | Forward | [FromBody] SquareForwardRequest request |
| POST | `api/SquareCatalog/ImportItem` | ImportItem | [FromBody] SquareCatalogClientRequest request |
| POST | `api/SquareCatalog/ImportSaleAsInvoice` | ImportSaleAsInvoice | [FromBody] SquareImportSaleAsInvoiceRequest request |
| POST | `api/SquareCatalog/ListItems` | ListItems | [FromBody] SquareCatalogClientRequest request |
| POST | `api/SquareCatalog/SyncInventory` | SyncInventory | [FromBody] SquareCatalogClientRequest request |
| POST | `api/SquareCatalog/SyncOrders` | SyncOrders | [FromBody] SquareCatalogClientRequest request |

---

## SquarePaymentController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| GET | `api/SquarePayment/CheckPaymentLinkStatus` | CheckPaymentLinkStatus | [FromQuery] string clientCode, [FromQuery] string squarePaymentId, [FromQuery] string paymentId |
| POST | `api/SquarePayment/CreatePaymentLink` | CreatePaymentLink | [FromBody] SquarePaymentLinkRequest request |
| POST | `api/SquarePayment/DeactivatePaymentLink` | DeactivatePaymentLink | [FromBody] DeactivateSquarePaymentLinkRequest request |
| POST | `api/SquarePayment/GetLinkedSquarePayments` | GetLinkedSquarePayments | [FromBody] LinkedSquarePaymentFilterRequest request |
| GET | `api/SquarePayment/GetMappedTransactions` | GetMappedTransactions | [FromQuery] string clientCode, [FromQuery] string type, [FromQuery] int? invoiceId, [FromQuery] int? orderId, [FromQuery] int? id, [FromQuery] string squarePaymentId |
| POST | `api/SquarePayment/GetMappedTransactions/conformation` | UpdateMappedTransactionConformation | [FromBody] MappedTransactionConformationRequest request |
| GET | `api/SquarePayment/GetPaymentDetail` | GetPaymentDetail | [FromQuery] string clientCode, [FromQuery] int? id, [FromQuery] int? invoiceId, [FromQuery] int? orderId, [FromQuery] string squarePaymentId |
| POST | `api/SquarePayment/GetPaymentHistory` | GetPaymentHistory | [FromBody] SquarePaymentHistoryFilterRequest request |
| POST | `api/SquarePayment/GetPaymentStatus` | GetPaymentStatus | [FromBody] SquarePaymentStatusRequest request |
| POST | `api/SquarePayment/LinkSquarePaymentToInvoice` | LinkSquarePaymentToInvoice | [FromBody] LinkSquarePaymentRequest request |
| POST | `api/SquarePayment/TestPaymentNotification` | TestPaymentNotification | [FromBody] PaymentStatusNotification request |
| POST | `api/SquarePayment/Webhook` | Webhook | [FromBody] JsonElement payload |

---

## TransactionController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/Transaction/AddBulkOrder` | AddBulkOrders | [FromBody] List<BulkOrderViewModel> models |
| POST | `api/Transaction/AddCustomerIssue` | AddCustomerIssue | CustomerIssueViewModel model |
| POST | `api/Transaction/AddCustomerTransaction` | AddCustomerTransaction | AddCustomerTransactionViewModel model |
| POST | `api/Transaction/AddCustRateCut` | AddCustRateCut | [FromBody] CustRateCutViewModel model |
| POST | `api/Transaction/AddCustReturnItems` | AddCustReturnItems | [FromBody] CustReturnViewModel model |
| POST | `api/Transaction/AddCustVendDiamonds` | AddCustVendDiamonds | List<AddCustVendDiamondViewModel> models |
| POST | `api/Transaction/AddCustVendStones` | AddCustVendStones | [FromBody] List<AddCustVendStoneViewModel> models |
| POST | `api/Transaction/AddHallmarkIssue` | AddHallmarkIssue | [FromBody] List<HallmarkIssueReturnViewModel> models |
| POST | `api/Transaction/AddHallmarkReturn` | AddHallmarkReturn | [FromBody] List<HallmarkIssueReturnViewModel> models |
| POST | `api/Transaction/AddLotTransactions` | AddLotTransactions | List<LotRepaireViewModel> models |
| POST | `api/Transaction/AddRepairIssue` | AddRepairIssue | [FromBody] List<RepairIssueReturnViewModel> models |
| POST | `api/Transaction/AddRepairReturn` | AddRepairReturn | [FromBody] List<RepairIssueReturnViewModel> models |
| POST | `api/Transaction/AddVendorDiamondIssue` | AddVendorDiamondIssue | [FromBody] List<VendorDiamondIssueViewModel> models |
| POST | `api/Transaction/AddVendorRateCut` | AddVendorRateCut | [FromBody] VendorRateCutViewModel model |
| POST | `api/Transaction/AddVendorReturnItems` | AddVendorReturnItems | [FromBody] List<VendorReturnViewModel> models |
| POST | `api/Transaction/AddVendorSampleIssue` | AddVendorIssue | VendorIssueViewModel model |
| POST | `api/Transaction/AddVendorStoneIssue` | AddVendorStoneIssue | [FromBody] List<VendorStoneIssueViewModel> models |
| POST | `api/Transaction/AddVendorTransaction` | AddVendorTransaction | AddVendorTransactionViewModel model |
| POST | `api/Transaction/GetAllBulkOrder` | GetAllBulkOrder | [FromBody] BulkOrderViewModel model |
| POST | `api/Transaction/GetAllBulkOrderNos` | GetAllBulkOrderNos | [FromBody] BulkOrderNoRequest model |
| POST | `api/Transaction/GetAllCustomerIssue` | GetAllCustomerIssue | CustomerIssueViewModel model |
| POST | `api/Transaction/GetAllCustomerTransaction` | GetAllCustomerTransaction | CustomerTransactionViewModel model |
| POST | `api/Transaction/GetAllCustRateCut` | GetAllCustRateCut | [FromBody] CustRateCutViewModel model |
| POST | `api/Transaction/GetAllCustReturnItem` | GetAllCustReturnItem | [FromBody] CustReturnViewModel model |
| POST | `api/Transaction/GetAllCustSampleOutNo` | GetAllCustSampleOutNo | [FromBody] GetCustSampleOutNoRequest model |
| POST | `api/Transaction/GetAllCustVendDiamond` | GetAllCustVendDiamond | [FromBody] AddCustVendDiamondViewModel model |
| POST | `api/Transaction/GetAllCustVendStone` | GetAllCustVendStone | [FromBody] AddCustVendStoneViewModel model |
| POST | `api/Transaction/GetAllHallMarkIssue` | GetAllHallMarkIssue | HallmarkIssueReturnViewModel model |
| POST | `api/Transaction/GetAllHallMarkNos` | GetAllHallMarkNos | [FromBody] HallMarkNoFilterRequest request |
| POST | `api/Transaction/GetAllHallMarkReturn` | GetAllHallMarkReturn | [FromBody] HallmarkIssueReturnViewModel model |
| POST | `api/Transaction/GetAllIssueItemDetails` | GetAllIssueItemDetails | CustomerIssueItemViewModel model |
| POST | `api/Transaction/GetAllLotNumbers` | GetLotNumbers | [FromBody] PurchaseDiamondModel model |
| POST | `api/Transaction/GetAllLotTransactionLotNos` | GetAllLotTransactionLotNos | [FromBody] PurchaseDiamondModel model |
| POST | `api/Transaction/GetAllLotTransactions` | GetAllLotTransactions | [FromBody] LotRepaireViewModel model |
| POST | `api/Transaction/GetAllRepairIssue` | GetAllRepairIssue | [FromBody] RepairIssueReturnViewModel filter |
| POST | `api/Transaction/GetAllRepairNos` | GetAllRepairNos | [FromBody] RepairIssueReturnViewModel filter |
| POST | `api/Transaction/GetAllRepairReturn` | GetAllRepairReturn | [FromBody] RepairIssueReturnViewModel filter |
| POST | `api/Transaction/GetAllStockLotNumbers` | GetAllStockLotNumbers | [FromBody] PurchaseDiamondModel model |
| POST | `api/Transaction/GetAllTransactions` | GetAllTransactions | [FromBody] AddCustomerTransactionViewModel filter |
| POST | `api/Transaction/GetAllVendorDiamondIssue` | GetAllVendorDiamondIssue | [FromBody] VendorDiamondIssueViewModel model |
| POST | `api/Transaction/GetAllVendorIssueItemDetails` | GetAllVendorIssueItemDetails | [FromBody] VendorIssueItemViewModel model |
| POST | `api/Transaction/GetAllVendorRateCut` | GetAllVendorRateCut | [FromBody] VendorRateCutViewModel model |
| POST | `api/Transaction/GetAllVendorReturnItem` | GetAllVendorReturnItem | [FromBody] VendorReturnViewModel filter |
| POST | `api/Transaction/GetAllVendorSampleIssue` | GetAllVendorIssue | VendorIssueViewModel model |
| POST | `api/Transaction/GetAllVendorSampleOutNo` | GetAllVendorSampleOutNo | [FromBody] GetVendorSampleOutNoRequest model |
| POST | `api/Transaction/GetAllVendorStoneIssue` | GetAllVendorStoneIssue | [FromBody] VendorStoneIssueViewModel model |
| POST | `api/Transaction/GetAllVendorTransaction` | GetAllVendorTransaction | VendorTransactionViewModel model |
| POST | `api/Transaction/GetAllVendorTransactions` | GetAllVendorTransactions | [FromBody] AddVendorTransactionViewModel filter |
| POST | `api/Transaction/GetAvailableHallMarkIssue` | GetAvailableHallMarkIssue | [FromBody] HallmarkIssueReturnViewModel model |
| POST | `api/Transaction/GetBulkOrderById` | GetBulkOrderById | [FromBody] BulkOrderViewModel model |
| POST | `api/Transaction/GetCustLastSampleOutNo` | GetCustLastSampleOutNo | [FromBody] ClientCodeRequest model |
| POST | `api/Transaction/GetCustomerIssueById` | GetCustomerIssueById | CustomerIssueViewModel model |
| POST | `api/Transaction/GetCustomerTransactionById` | GetCustomerTransactionById | AddCustomerTransactionViewModel model |
| POST | `api/Transaction/GetCustRateCutById` | GetCustRateCutById | [FromBody] CustRateCutViewModel model |
| POST | `api/Transaction/GetCustReturnItemById` | GetCustReturnItemById | [FromBody] CustReturnViewModel model |
| POST | `api/Transaction/GetCustVendDiamondById` | GetCustVendDiamondById | [FromBody] AddCustVendDiamondViewModel model |
| POST | `api/Transaction/GetCustVendStoneById` | GetCustVendStoneById | [FromBody] AddCustVendStoneViewModel model |
| POST | `api/Transaction/GetHallMarkBalanceById` | GetHallMarkBalanceById | [FromBody] HallMarkBalanceRequest request |
| POST | `api/Transaction/GetHallMarkIssueById` | GetHallMarkIssueById | HallmarkIssueReturnViewModel model |
| POST | `api/Transaction/GetHallMarkReturnById` | GetHallMarkReturnById | [FromBody] HallmarkIssueReturnViewModel model |
| POST | `api/Transaction/GetItemCodesByLotNumber` | GetItemCodesByLotNumber | [FromBody] LotItemCodeRequest model |
| POST | `api/Transaction/GetLastBulkOrderNo` | GetLastBulkOrderNo | [FromBody] ClientCodeRequest request |
| POST | `api/Transaction/GetLastHallmarkNo` | GetLastHallmarkNo | [FromBody] HallmarkRequestModel request |
| POST | `api/Transaction/GetLastRepairNo` | GetLastRepairNo | [FromBody] RepairIssueReturnViewModel model |
| POST | `api/Transaction/GetLastVendSampleOutNo` | GetLastVendSampleOutNo | [FromBody] ClientCodeRequest model |
| POST | `api/Transaction/GetLotTransactionById` | GetLotTransactionById | [FromBody] LotRepaireViewModel model |
| POST | `api/Transaction/GetRepairIssueById` | GetRepairIssueById | [FromBody] RepairIssueReturnViewModel model |
| POST | `api/Transaction/GetRepairReturnById` | GetRepairReturnById | [FromBody] RepairIssueReturnViewModel model |
| POST | `api/Transaction/GetVendorDiamondIssueById` | GetVendorDiamondIssueById | [FromBody] VendorDiamondIssueViewModel model |
| POST | `api/Transaction/GetVendorRateCutById` | GetVendorRateCutById | [FromBody] VendorRateCutViewModel model |
| POST | `api/Transaction/GetVendorReturnItemById` | GetVendorReturnItemById | [FromBody] VendorReturnViewModel model |
| POST | `api/Transaction/GetVendorSampleIssueById` | GetVendorIssueById | VendorIssueViewModel model |
| POST | `api/Transaction/GetVendorStoneIssueById` | GetVendorStoneIssueById | [FromBody] VendorStoneIssueViewModel model |
| POST | `api/Transaction/GetVendorTransactionById` | GetVendorTransactionById | AddVendorTransactionViewModel model |
| POST | `api/Transaction/LastCustomerTransactionNo` | LastCustomerTransactionNo | CustomerViewModel model |
| POST | `api/Transaction/LastVendorRateCutNo` | LastVendorRateCutNo | [FromBody] VendorRateCutViewModel model |
| POST | `api/Transaction/LastVendorTransactionNo` | LastVendorTransactionNo | VendorViewModel model |
| POST | `api/Transaction/UpdateBulkOrder` | UpdateBulkOrders | [FromBody] List<BulkOrderViewModel> models |
| POST | `api/Transaction/UpdateCustomerIssue` | UpdateCustomerIssue | CustomerIssueViewModel model |
| POST | `api/Transaction/UpdateCustomerTransaction` | UpdateCustomerTransaction | AddCustomerTransactionViewModel model |
| POST | `api/Transaction/UpdateCustRateCut` | UpdateCustRateCut | [FromBody] CustRateCutViewModel model |
| POST | `api/Transaction/UpdateCustReturnItem` | UpdateCustReturnItem | [FromBody] CustReturnItemViewModel model |
| POST | `api/Transaction/UpdateCustVendDiamonds` | UpdateCustVendDiamonds | [FromBody] List<AddCustVendDiamondViewModel> models |
| POST | `api/Transaction/UpdateCustVendStones` | UpdateCustVendStones | [FromBody] List<AddCustVendStoneViewModel> models |
| POST | `api/Transaction/UpdateHallmarkIssue` | UpdateHallmarkIssue | [FromBody] List<HallmarkIssueReturnViewModel> models |
| POST | `api/Transaction/UpdateHallmarkRejectById` | RejectHallMarkReturn | [FromBody] HallmarkRejectRequestDTO request |
| POST | `api/Transaction/UpdateHallmarkReturn` | UpdateHallmarkReturn | [FromBody] List<HallmarkIssueReturnViewModel> models |
| POST | `api/Transaction/UpdateHallMarkStatus` | UpdateHallMarkStatus | [FromBody] UpdateHallMarkStatusRequest model |
| POST | `api/Transaction/UpdateLotTransactions` | UpdateLotTransactions | [FromBody] List<LotRepaireViewModel> models |
| POST | `api/Transaction/UpdateRepairIssue` | UpdateRepairIssue | [FromBody] List<RepairIssueReturnViewModel> models |
| POST | `api/Transaction/UpdateRepairReturn` | UpdateRepairReturn | [FromBody] List<RepairIssueReturnViewModel> models |
| POST | `api/Transaction/UpdateVendorDiamondIssue` | UpdateVendorDiamondIssue | [FromBody] List<VendorDiamondIssueViewModel> models |
| POST | `api/Transaction/UpdateVendorRateCut` | UpdateVendorRateCut | [FromBody] VendorRateCutViewModel model |
| POST | `api/Transaction/UpdateVendorReturnItem` | UpdateVendorReturnItem | [FromBody] VendorReturnViewModel model |
| POST | `api/Transaction/UpdateVendorSampleIssue` | UpdateVendorIssue | VendorIssueViewModel model |
| POST | `api/Transaction/UpdateVendorStoneIssue` | UpdateVendorStoneIssue | [FromBody] List<VendorStoneIssueViewModel> models |
| POST | `api/Transaction/UpdateVendorTransaction` | UpdateVendorTransaction | AddVendorTransactionViewModel model |

---

## UserManagementController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/UserManagement/AddAllUserLogReport` | AddAllUserLogReport | [FromBody] List<LogReportModel> models |
| POST | `api/UserManagement/AddDefaultRMRoles` | AddRoleToMaster | [FromBody] DefaultRMRoles model |
| POST | `api/UserManagement/AddPageModuleToMaster` | AddPageModuleToMaster | [FromBody] RMPageModules model |
| POST | `api/UserManagement/AddPlansUM` | AddPlanUM | [FromBody] tblPlansUM model |
| POST | `api/UserManagement/AddProductActivity` | AddProductActivity | [FromBody] tblProductActivity model |
| POST | `api/UserManagement/AddRMPageModule` | AddPageModule | [FromBody] RMPageModules model |
| POST | `api/UserManagement/AddRMPagePermissionsFields` | AddRMPagePermissionsFields | [FromBody] RMPagePermissionsFields model |
| POST | `api/UserManagement/AddRMPagePermissionsFieldsToMaster` | AddRMPagePermissionsFieldsToMaster | [FromBody] RMPagePermissionsFields model |
| POST | `api/UserManagement/AddRoleWiseUserPermission` | AddAllUserPermission | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/AddRoleWiseUserPermissionMaster` | AddRoleWiseUserPermissionMaster | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/AddSingleUserLogReport` | AddLogReport | [FromBody] LogReportModel model |
| POST | `api/UserManagement/AddSingleUserRequest` | AddRequest | [FromBody] RequestModel model |
| POST | `api/UserManagement/AddUser` | AddUser | [FromBody] RMUserMasterViewModel model |
| POST | `api/UserManagement/AssignModuleAndFieldsToUser` | AssignModuleAndFieldsToUser | [FromBody] AssignUserFieldAccessViewModel model |
| POST | `api/UserManagement/AssignMultipleModulesAndFields` | AssignMultipleModulesAndFields | [FromBody] List<AssignUserFieldAccessViewModel> models |
| POST | `api/UserManagement/clientcodes` | GetAllClientCodes |  |
| POST | `api/UserManagement/DeleteDefaultRMRoles` | DeleteRoleInMaster | [FromBody] IdRequest request |
| POST | `api/UserManagement/DeleteMasterRolePermissionMaster` | DeleteMasterRolePermission | [FromBody] IdRequest request |
| POST | `api/UserManagement/DeletePageModuleFromMaster` | DeletePageModuleFromMaster | [FromBody] RMPageModules model |
| POST | `api/UserManagement/DeleteRMPagePermissionsFieldsFromMaster` | DeleteRMPagePermissionsFieldsFromMaster | [FromBody] RMPagePermissionsFields model |
| POST | `api/UserManagement/DeleteUserRolePermission` | DeleteUserRolePermission | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/GetAllDefaultRMRoles` | GetAllDefaultRMRoles |  |
| POST | `api/UserManagement/GetAllFieldPermissions` | GetAllFieldPermissions | Management model |
| POST | `api/UserManagement/GetAllLogReport` | GetAllLogReportsByClientCode | [FromBody] GetAllDataByUserId request |
| POST | `api/UserManagement/GetAllMasterRolePermissionsMaster` | GetAllMasterRolePermissions |  |
| POST | `api/UserManagement/GetAllModulesWithFields` | GetAllModulesWithFields |  |
| POST | `api/UserManagement/GetAllNotification` | GetAllNotification | [FromBody] GetAllDataByUserId request |
| POST | `api/UserManagement/GetAllPageModules` | GetAllPageModules |  |
| POST | `api/UserManagement/GetAllPlansUM` | GetAllPlansUM | [FromBody] tblPlansUM request |
| POST | `api/UserManagement/GetAllRequest` | GetAllRequestsByClientCode | [FromBody] GetAllDataByUserId request |
| POST | `api/UserManagement/GetAllRMPagePermissionsFields` | GetAllRMPagePermissionsFields |  |
| POST | `api/UserManagement/GetAllUser` | GetAllUsers | tblUser model |
| POST | `api/UserManagement/GetAllUserLogReport&Request` | GetAllUserLogReport | [FromBody] GetAllLogReportModel model |
| POST | `api/UserManagement/GetAllUserRole` | GetAllUserRolePermissions | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/GetAllUsers` | GetAllUsers | RMModel model |
| POST | `api/UserManagement/GetLogReportById` | GetLogReportById | [FromBody] GetAllLogReportModel request |
| POST | `api/UserManagement/GetMasterRolePermissionByIdMaster` | GetMasterRolePermissionById | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/GetModuleAndFieldAccessById` | GetModuleAndFieldAccessById | [FromBody] GetModuleAccessRequest model |
| POST | `api/UserManagement/GetPlanUMById` | GetPlanUMById | [FromBody] tblPlansUM request |
| POST | `api/UserManagement/GetProductActivityForMultipleUser` | GetAllProductActivities | [FromBody] tblProductActivity request |
| POST | `api/UserManagement/GetProductActivityForSingleUser` | GetProductActivityById | [FromBody] tblProductActivity request |
| POST | `api/UserManagement/GetRequestById` | GetRequestById | [FromBody] GetAllLogReportModel request |
| POST | `api/UserManagement/GetUserById` | GetUserById | UserModel model |
| POST | `api/UserManagement/GetUserRolePermissionById` | GetUserRolePermissionById | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/InsertDefaultRoles` | InsertDefaultRoles | [FromBody] RMRoles request |
| POST | `api/UserManagement/UpdateDefaultRMRoles` | UpdateRoleInMaster | [FromBody] DefaultRMRoles model |
| POST | `api/UserManagement/UpdateModuleAndFieldAccess` | UpdateModuleAndFieldAccess | [FromBody] AssignUserFieldAccessViewModel model |
| POST | `api/UserManagement/UpdateNotification` | UpdateNotification | [FromBody] tblNotification model |
| POST | `api/UserManagement/UpdatePageModuleInMaster` | UpdatePageModuleInMaster | [FromBody] RMPageModules model |
| POST | `api/UserManagement/UpdatePlanUM` | UpdatePlanUM | [FromBody] tblPlansUM model |
| POST | `api/UserManagement/UpdateProductActivity` | UpdateProductActivity | [FromBody] tblProductActivity model |
| POST | `api/UserManagement/UpdateRMPagePermissionsFieldsInMaster` | UpdateRMPagePermissionsFieldsInMaster | [FromBody] List<RMPagePermissionsFields> models |
| POST | `api/UserManagement/UpdateRoleWiseUserPermissionMaster` | UpdateRoleWiseUserPermissionMaster | [FromBody] UserRolePermissionViewModel request |
| POST | `api/UserManagement/UpdateSingleUserLogReport` | UpdateLogReport | [FromBody] LogReportModel model |
| POST | `api/UserManagement/UpdateSingleUserRequest` | UpdateRequest | [FromBody] RequestModel model |
| POST | `api/UserManagement/UpdateUser` | UpdateUser | RMUserMasterViewModel model |
| POST | `api/UserManagement/UpdateUserRolePermission` | UpdateUserRolePermission | [FromBody] UserRolePermissionViewModel request |

---

## VendorConversionController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/VendorConversion/AddCoupon` | AddCoupon | [FromBody] CouponViewModel model |
| POST | `api/VendorConversion/AddMaking` | AddMaking | [FromBody] MakingMasterViewModel model |
| POST | `api/VendorConversion/AddVendorConversionIssue` | AddVendorTransaction | VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/AddVendorConversionReceive` | AddReceiveConversion | [FromBody] ConversionReceiveViewModel model |
| POST | `api/VendorConversion/DeleteCoupon` | DeleteCoupon | CouponMViewModel model |
| POST | `api/VendorConversion/DeleteMaking` | DeleteMaking | MakingViewModel model |
| POST | `api/VendorConversion/GetAllConversionNumbersByVendor` | GetAllConversionNumbersByVendor | [FromBody] VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/GetAllCoupon` | GetAllCoupon | CouponMViewModel model |
| POST | `api/VendorConversion/GetAllIssueConversion` | GetAllIssueConversion | VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/GetAllMaking` | GetAllMaking | [FromBody] MakingViewModel model |
| POST | `api/VendorConversion/GetAllReceiveConversion` | GetAllReceiveConversion | ConversionReceiveViewModel model |
| POST | `api/VendorConversion/GetCouponById` | GetCouponById | CouponMViewModel model |
| POST | `api/VendorConversion/GetIssueConversionById` | GetIssueConversionById | VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/GetMakingById` | GetMakingById | MakingViewModel model |
| POST | `api/VendorConversion/GetPendingIssueConversion` | GetPendingIssueConversion | [FromBody] VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/GetReceiveConversionById` | GetCustomOrderById | ConversionReceiveViewModel model |
| POST | `api/VendorConversion/LastConversionNo` | LastOrderNo | VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/UpdateCoupon` | UpdateCoupon | CouponViewModel model |
| POST | `api/VendorConversion/UpdateIssueConversion` | UpdateVendorTransaction | [FromBody] VendorConversionIssueViewModel model |
| POST | `api/VendorConversion/UpdateMaking` | UpdateMaking | MakingMasterViewModel model |
| POST | `api/VendorConversion/UpdateReceiveConversion` | UpdateReceiveConversion | [FromBody] ConversionReceiveViewModel model |

---

## WATIController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| POST | `api/WATI/AddWhatsAppUM` | AddWhatsAppService | WhatsAppServiceRequestDTO model |
| POST | `api/WATI/GetAllWhatsAppUM` | GetAllWhatsAppService | WhatsAppServiceRequestDTO model |
| POST | `api/WATI/GetWhatsAppUMById` | GetWhatsAppServiceById | WhatsAppServiceRequestDTO model |
| POST | `api/WATI/HardDeleteWhatsAppUM` | HardDeleteWhatsAppService | WhatsAppServiceRequestDTO model |
| POST | `api/WATI/SendInvoice` | SendInvoice | [FromBody] SingleWhatsappRequest request |
| POST | `api/WATI/SendSessionMessage` | SendSessionMessage | [FromBody] SingleWhatsappTextRequest request |
| POST | `api/WATI/SendTemplatePDF` | SendTemplate | [FromBody] WhatsappSendByIdModel model |
| POST | `api/WATI/SoftDeleteWhatsAppUM` | DeleteWhatsAppService | WhatsAppServiceRequestDTO model |
| POST | `api/WATI/UpdateWhatsAppUM` | UpdateWhatsAppService | WhatsAppServiceRequestDTO model |

---

## WhitebooksController

| Verb | Route | Method | Body / parameters |
| --- | --- | --- | --- |
| PATCH | `api/whitebooks/{**path}` | Proxy | string path |
| DELETE | `api/whitebooks/{**path}` | Proxy | string path |
| PUT | `api/whitebooks/{**path}` | Proxy | string path |
| GET | `api/whitebooks/{**path}` | Proxy | string path |
| POST | `api/whitebooks/{**path}` | Proxy | string path |

