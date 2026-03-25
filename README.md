# Priority Integration Demo

This solution contains a working starter project for the interview exercise:

- **PriorityIntegration.Api** - ASP.NET Core Web API + EF Core + SQL Server LocalDB
- **PriorityIntegration.Blazor** - Blazor monitoring UI for orders and logs

## What it does

- Receives external order JSON
- Prevents duplicates by `ExternalOrderId`
- Validates customer existence via a mock Priority service
- Validates total amount against line items
- Stores orders and integration logs in SQL Server
- Shows orders and logs in a simple Blazor page

## Run order

### 1. Open the solution
Open `PriorityIntegration.sln` in Visual Studio 2022.

### 2. Restore NuGet packages
Visual Studio should restore packages automatically.

### 3. Start the API
Set `PriorityIntegration.Api` as startup project and run it once.

The API uses this default connection string:

```json
Server=(localdb)\\MSSQLLocalDB;Database=PriorityIntegrationDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

That usually works on a standard Visual Studio installation with LocalDB.

### 4. Check Swagger
Open Swagger and test `POST /api/orders/import` with this sample JSON:

```json
{
  "externalOrderId": "ORD-1001",
  "customerId": "CUST-001",
  "customerName": "Test Customer",
  "items": [
    {
      "sku": "A100",
      "description": "Product A",
      "quantity": 2,
      "price": 50
    }
  ],
  "totalAmount": 100,
  "orderDate": "2026-03-25T10:00:00"
}
```

### 5. Start the Blazor project
Then run `PriorityIntegration.Blazor`.

The default API base URL in `PriorityIntegration.Blazor/appsettings.json` is:

```json
https://localhost:7159
```

If your API starts on another port, update that value.

## Quick test scenarios

### Successful import
Use `customerId = CUST-001` and matching total.

### Customer not found
Use `customerId = BAD-CUSTOMER`.

### Duplicate request
Send the same `externalOrderId` twice.

## Notes

- The Priority ERP integration is mocked behind `IPriorityService`.
- The API automatically applies the included EF migration on startup.
- I did not compile this inside the current environment, so if Visual Studio picks a different local HTTPS port for the API, only the Blazor config may need one small change.
