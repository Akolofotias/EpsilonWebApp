# EpsilonWebApp

A Blazor Web App (.NET 9) demonstrating full `Customer` CRUD operations, backed by SQL Server. It features a hybrid authentication model: Cookie auth for the Blazor UI and JWT-protected Web API.

**Repository:** https://github.com/Akolofotias/EpsilonWebApp

---

## Tech Stack

- **Framework**: .NET 9
- **UI**: Blazor Web App (Interactive Server & WebAssembly)
- **Data**: EF Core + SQL Server
- **Auth**:
  - **Cookie Auth**: Used for the Blazor Client UI.
  - **JWT Bearer Auth**: Used for securing the Web API.
- **Testing**: 
   - Unit tests (including `NamePrinter` tests).
   - Integration tests using `WebApplicationFactory`.

---

## Exercise 2 – Name printer (Employee / Manager)
The solution includes a generic name printer service that accepts types implementing `INamePrint` (e.g., `Employee`, `Manager`) and prints their name without needing to know the specific concrete type at compile time.
 ```csharp
    public string PrintName<T>(T entity) where T : INamePrint 
    { 
        return entity.Name; 
    }
 ```

---

##Features

### UI (Blazor)
- **Data Grid**: Uses `QuickGrid` with `PaginationState` and custom page buttons.
  - Location: 'Components/Pages/CustomerPages/Index.razor'
- **CRUD Operations**: Complete Create, Edit, Delete, Details flows.
- **Role-Based Access**: UI elements protected via '<AuthorizeView>' (e.g., Create/Edit/Delete restricted to `Admin`).

### API
- **Controller**: 'Controllers/CustomersController.cs'
- **Endpoints**:
  - `GET    /api/customers`
  - `GET    /api/customers/{id}`
  - `POST   /api/customers`
  - `PUT    /api/customers/{id}`
  - `DELETE /api/customers/{id}`
- **Security**: Protected with `[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]`.

### Architecture & Configuration
- **Database**: SQL Server configured via 'DbContextFactory' in 'Program.cs'.
- **Migrations**: Folder 'EpsilonWebApp/Migrations/*'. Includes Initial schema and User/Role seeding.
- **Authentication**:
  - 'AuthController': Handles cookie-based login for the UI.
  - 'ApiAuthController': Handles 'POST /api/auth/login' to issue JWT tokens.

---

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB)

### Installation

1. **Clone the repository**
   git clone https://github.com/Akolofotias/EpsilonWebApp.git
   
2. **Configure AppSettings**
   Update `appsettings.json` with your connection string and JWT secret.
   ```json
   {
     "ConnectionStrings": {
        "EpsilonWebAppContext": "Server=YOUR_SERVER;Database=EpsilonWebAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "Jwt": {
     "Key": "your-very-strong-secret-key-min-16-chars",
     "Issuer": "EpsilonWebApp",
     "Audience": "EpsilonWebAppClient",
     "ExpiryMinutes": "60"
     }
   }
   ```

3. **Apply Migrations**
   Create the database and apply the schema (including seeded users).
   ```bash 
   dotnet ef database update
   ```

##Default Credentials

The migration seeds the following users:

Admin User:
- **Username:** `admin`
- **Password:** `admin123`

Standard User:
- **Username:** `user`
- **Password:** `1234`
---

##API Quick Start

You can test the API using Postman, curl, or Swagger (if enabled).

### 1. Login to get JWT
**POST** `/api/auth/login`
**Content-Type:** `application/json`

```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response:**
```json
{ "token": "eyJhbGciOiJIUzI1NiIsInR..." }
```

### 2. Access Customers API
**GET** `/api/customers`
**Authorization:** `Bearer <JWT_TOKEN>`

---

### 3. Postman Collection
For easier testing, you can import the included Postman Collection:
[Download Postman Collection](./EpsilonWebApp/Docs/EpsilonWebApp.postman_collection.json)

---

## Tests

- Project: `EpsilonWebApp.Tests`
- **Unit tests**:
  - Validate application logic in isolation (e.g. services, helpers, validation).
   - Includes tests for the `NamePrinter` service (`NamePrinterTests`) that verify printing the `Name` for types implementing `INamePrint` (e.g. `Employee`, `Manager`).
- **Integration tests**:
  - `EpsilonWebApp.Tests/IntegrationTest/CustomersApiIntegrationTests.cs`
  - Scenarios:
    - `GET /api/customers` without JWT > `401 Unauthorized`
    - `GET /api/customers` with valid JWT > success
    - `POST /api/customers` + `DELETE /api/customers/{id}` with valid JWT > success