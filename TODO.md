# TODO for ShopApi Backend

- [x] Create Models folder with entity classes (ApplicationUser, Customer, InventoryItem, Bill, BillItem)
- [x] Create Data folder with ApplicationDbContext
- [x] Create Controllers folder with AuthController, BillController, CustomerController, InventoryController
- [x] Update appsettings.json with database connection string if needed
- [x] Run and test the API

## Fix InvalidCastException (Int32 to Decimal in InventoryController)

- [ ] Add explicit [Column(TypeName = "decimal(18,2)")] to BillItem.Price in Models/BillItem.cs for consistency
- [ ] Rebuild project: cd to backend && dotnet build
- [ ] Add EF migration: dotnet ef migrations add UpdateDecimalColumns
- [ ] Update database: dotnet ef database update
- [ ] Test endpoints: GET /api/Inventory and GET /api/Bill (no cast errors)
