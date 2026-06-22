# UserCore

An Azure Functions application built with .NET 8 following a modular monolith architecture with Domain-Driven Design (DDD) principles for user management with Brazilian CPF validation.

## 🏗️ Architecture

The project is organized as a **modular monolith**: each business module (`Users`) is self-contained with its own Domain, Application, and Infrastructure layers, while the `Host` project exposes them all through Azure Functions.

```
UserCore-DDD-dotnet/
├── src/
│   ├── Host/                        # Azure Functions host (composition root)
│   │   ├── Functions/
│   │   │   └── UserFunction.cs      # HTTP triggers (CreateUser, GetById, GetAll)
│   │   ├── Middleware/
│   │   │   └── GlobalExceptionHandler.cs  # Centralized exception handling
│   │   └── Program.cs               # Entry point, module registration
│   ├── Modules/
│   │   └── Users/                   # Users module
│   │       ├── Domain/
│   │       │   ├── User.cs          # Entity with business rules
│   │       │   ├── Cpf.cs           # Value Object (CPF validation)
│   │       │   └── IUserRepository.cs  # Repository contract
│   │       ├── Application/
│   │       │   ├── IUserService.cs
│   │       │   ├── UserService.cs
│   │       │   └── dto/
│   │       │       ├── UserRequestDTO.cs
│   │       │       └── UserResponseDTO.cs
│   │       ├── Infrastructure/
│   │       │   └── InMemoryUserRepository.cs  # In-memory persistence
│   │       └── UsersModule.cs       # DI registration for this module
│   └── Shared/
│       └── DomainException.cs       # Shared across all modules
└── tests/
    └── Users.Tests/
        ├── unit/                    # Domain, service, and repository tests
        ├── integration/             # Service + Repository integration tests
        └── e2e/                     # Full HTTP API tests
```

### Why a modular monolith?
Each module under `src/Modules` is isolated and could be extracted into its own service later. The `Host` project is the only place that knows about all modules — modules don't depend on each other directly.

## 🚀 Features

### Create User
- **Endpoint**: `POST /api/users`
- **Validations**: name required, age non-negative, valid CPF (11 digits + check digit verification)

### Get User by Id
- **Endpoint**: `GET /api/users/{id}`
- Returns `404 Not Found` when the user doesn't exist

### List All Users
- **Endpoint**: `GET /api/users`
- Returns an array (empty array if no users yet)

### Persistence
Users are currently stored **in memory** (`InMemoryUserRepository`), registered as a `Singleton` so data survives across requests within the same running process. Data is lost on restart — this is intentional for now and will be replaced by a real database later.

### CPF Validation
The `Cpf` Value Object implements:
- Normalization (removes non-numeric characters)
- Format validation (11 digits)
- Rejection of repeated-digit sequences (e.g. `111.111.111-11`)
- Check digit calculation and verification
- Automatic formatting (`xxx.xxx.xxx-xx`)

## 🛠️ Technologies

- **.NET 8**
- **Azure Functions v4** — isolated worker process
- **ASP.NET Core Integration** (`Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore`)
- **Application Insights**
- **xUnit** + **FluentAssertions**

## 📋 Requirements

- **.NET SDK 8.0**
- **Azure Functions Core Tools v4**
- **Node.js** (for Azure Functions Core Tools installation)

```bash
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

## 🔧 How to Run

### Run Locally
```bash
cd src/Host
func start
```

On startup, confirm the routes are registered correctly:
```
Functions:
        CreateUser:   [POST] http://localhost:7071/api/users
        GetAllUsers:  [GET]  http://localhost:7071/api/users
        GetUserById:  [GET]  http://localhost:7071/api/users/{id}
```

### Run Tests

```bash
# All tests
dotnet test

# Unit tests only
dotnet test --filter "Category=Unit|FullyQualifiedName~unit"

# Integration tests only
dotnet test --filter "Category=Integration"

# E2E tests only (requires func start running in another terminal)
dotnet test --filter "Category=E2E"
```

### Manual API Testing

**Create a user:**
```bash
curl -X POST http://localhost:7071/api/users \
  -H "Content-Type: application/json" \
  -d '{"Name":"João Silva","Age":30,"Cpf":"12345678909"}'
```

**Get a user by id:**
```bash
curl http://localhost:7071/api/users/{id}
```

**List all users:**
```bash
curl http://localhost:7071/api/users
```

#### Using the `.http` request collection
A ready-to-use [`requests.http`](./requests.http) file is included at the project root, covering all endpoints (success and error cases). With [VS Code REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) installed (or Visual Studio's native `.http` support), open the file, make sure `func start` is running, and click **Send Request** above any block to see the response inline.

## 📋 Response Structure

### Success — Create/Get (200 OK)
```json
{
  "id": "guid-generated",
  "name": "João Silva",
  "age": 30,
  "cpf": "123.456.789-09"
}
```

### Not Found (404)
```json
{
  "code": 404,
  "message": "User not found"
}
```

### Validation Error (400 Bad Request)
```json
{
  "code": 400,
  "message": "Invalid CPF",
  "timestamp": "2026-06-19T10:00:00Z"
}
```

## 🧪 Test Suite

Tests follow the test pyramid pattern across three layers:

- **Unit** — `Cpf`, `User`, `UserService`, `InMemoryUserRepository`: fast, isolated, no HTTP or shared state
- **Integration** — `UserService` wired to a real `InMemoryUserRepository`, no HTTP involved
- **E2E** — full HTTP round trip against a running `func start` instance

## 🎯 Applied Principles

- **Modular Monolith**: independent modules under a single deployable host
- **Domain-Driven Design**: rich domain modeling, Value Objects, repository pattern
- **SOLID**: dependency inversion via `IUserRepository` / `IUserService`
- **Centralized Exception Handling**: `GlobalExceptionHandler` middleware translates `DomainException` into HTTP 400 consistently across all endpoints
- **Test Pyramid**: Unit > Integration > E2E

## 🔍 Technical Details

### Exception Handling
`GlobalExceptionHandler` is registered as Functions Worker middleware in `Program.cs` and wraps every function invocation:
- Catches `DomainException` → `400 Bad Request` with structured JSON
- Catches any other unhandled exception → `500 Internal Server Error`
- Functions themselves stay free of try/catch for domain errors; only request-shape validation (empty/invalid body) is handled locally in `UserFunction`

### Dependency Injection
Each module exposes an `Add{Module}Module()` extension method (e.g. `AddUsersModule()`), called once from `Program.cs`. This keeps `Program.cs` as the single composition root without leaking module internals.

```csharp
builder.Services.AddUsersModule();
```

### CPF Value Object
Implements the official Brazilian CPF validation algorithm:
1. Removes non-numeric characters
2. Verifies 11-digit length
3. Rejects repeated-digit sequences
4. Calculates first check digit
5. Calculates second check digit
6. Formats for display

## ☁️ Azure Deployment

### Prerequisites
- Azure CLI installed and logged in
- PowerShell
- .NET 8 SDK

### Deploy to Azure Functions

```powershell
$RG_NAME="usercore-ddd-rg"
$APP_NAME="usercore-ddd-funcapp"
$LOCATION="eastus"
$RUNTIME="dotnet-isolated"
$APPINSIGHTS_NAME="${APP_NAME}-ai"
$STORAGE_NAME="usercoreddddsa$(Get-Date -Format 'yyyymmdd')"

az group create -n $RG_NAME -l $LOCATION

az storage account create -n $STORAGE_NAME -l $LOCATION -g $RG_NAME --sku Standard_LRS

az monitor app-insights component create --app $APPINSIGHTS_NAME -l $LOCATION -g $RG_NAME --kind web

az functionapp create -n $APP_NAME -g $RG_NAME -c $LOCATION --storage-account $STORAGE_NAME --runtime $RUNTIME --runtime-version 8 --functions-version 4 --app-insights $APPINSIGHTS_NAME --os-type windows

dotnet publish src/Host -c Release -o ./publish

Compress-Archive -Path .\publish\* -DestinationPath .\publish.zip -Force

az functionapp deployment source config-zip -g $RG_NAME -n $APP_NAME --src .\publish.zip
```

### Post-Deployment
```
https://usercore-ddd-funcapp.azurewebsites.net/api/users
```

To test in Postman/Thunder Client after deployment, include the `x-functions-key` header:
```bash
az functionapp keys list -g usercore-ddd-rg -n usercore-ddd-funcapp --query 'functionKeys.default' -o tsv
```

## 📌 Roadmap
- [ ] Replace `InMemoryUserRepository` with a real database (e.g. EF Core + SQL Server)
- [ ] Add update/delete endpoints
- [ ] Add pagination to `GET /api/users`