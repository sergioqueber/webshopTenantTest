# Multi-Tenant Webshop - Bachelor Thesis Demo

This project demonstrates a multi-tenancy architecture for ASP.NET Core, allowing multiple merchants/tenants to run separate webshops on the same application instance with complete data isolation.

## 🏗️ Project Structure

```
WebshopTest/
├── Controllers/              # API Controllers (HTTP layer)
│   ├── ProductsController.cs   - REST API for products (tenant-scoped)
│   └── TenantsController.cs    - REST API for tenant info
├── Services/                 # Business Logic Layer
│   ├── IProductService.cs      - Product service interface & DTOs
│   ├── ProductService.cs       - Product business logic
│   ├── ITenantService.cs       - Tenant service interface & DTOs
│   └── TenantService.cs        - Tenant business logic
├── Data/                     # Database & EF Core
│   ├── AppDbContext.cs         - Main database context
│   ├── ProductConfig.cs        - Product entity configuration
│   ├── TenantSaveChangesInterceptor.cs - Auto-sets TenantId on save
│   ├── EfTenantStore.cs        - Retrieves tenant info from DB
│   └── Seeder.cs               - Seeds demo data
├── Models/                   # Domain Models
│   ├── Tenant.cs               - Tenant entity
│   ├── Product.cs              - Product entity
│   └── IMustHaveTenant.cs      - Marker interface for tenant-scoped entities
├── Multitenancy/             # Multi-tenancy Infrastructure
│   ├── ICurrentTenant.cs       - Current tenant service interface
│   ├── CurrentTenant.cs        - Scoped tenant context holder
│   ├── ITenantStore.cs         - Tenant lookup interface
│   └── TenantMiddleware.cs     - Resolves tenant from request
├── Components/               # Blazor UI (Frontend)
│   ├── Pages/
│   │   ├── Home.razor          - Main product listing page
│   │   └── Error.razor         - Error page
│   ├── Layout/
│   └── App.razor
├── Program.cs                # Application startup & configuration
└── appsettings.json          # Configuration
```

## 🏛️ Architecture Pattern: Service-Controller

This project follows a **layered architecture** pattern:

### **Frontend → Controllers → Services → Data**

1. **Blazor Components (Frontend)**
   - Makes HTTP calls to API controllers
   - Displays data to users
   - Example: `Home.razor` calls `/api/products?tenant=demo1`

2. **Controllers (HTTP Layer)**
   - Handle HTTP requests/responses
   - Validate tenant context
   - Delegate business logic to services
   - Return appropriate status codes and DTOs

3. **Services (Business Logic Layer)**
   - Contain all business logic
   - Work with DTOs (Data Transfer Objects)
   - Validate tenant context
   - Call data layer (EF Core)
   - Independent of HTTP concerns (easily testable)

4. **Data Layer**
   - EF Core DbContext
   - Entity configurations
   - Query filters for tenant isolation
   - Database migrations

### **Benefits of This Architecture:**

✅ **Separation of Concerns** - Each layer has a single responsibility  
✅ **Testability** - Services can be unit tested without HTTP context  
✅ **Reusability** - Services can be called from controllers, background jobs, etc.  
✅ **Maintainability** - Easy to locate and modify business logic  
✅ **Security** - Business logic is centralized and validated in services  

## 🔑 Key Concepts

### 1. **Tenant Resolution** (`TenantMiddleware`)
- Resolves tenant from query string (`?tenant=demo1`) or header (`X-Tenant: demo1`)
- Sets tenant context for the current request scope

### 2. **Automatic Data Isolation** (`AppDbContext`)
- Uses EF Core query filters to automatically filter all `IMustHaveTenant` entities
- Only data for the current tenant is visible in queries

### 3. **Automatic Tenant Assignment** (`TenantSaveChangesInterceptor`)
- Automatically sets `TenantId` when adding or modifying tenant-scoped entities
- Prevents accidental cross-tenant data leaks

### 4. **Marker Interface Pattern** (`IMustHaveTenant`)
- Entities implementing this interface are automatically tenant-scoped
- Global query filters and save interceptors apply automatically

### 5. **DTOs (Data Transfer Objects)**
- Services expose DTOs instead of raw entities
- Prevents over-posting vulnerabilities
- Clean separation between internal models and API contracts

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQLite (embedded)

### Run the Application

```bash
dotnet run --project WebshopTest/WebshopTest.csproj
```

The application will:
1. Create/migrate the SQLite database
2. Seed demo tenants (`demo1`, `demo2`)
3. Start the web server

### Test the API

**Get Products (tenant-scoped):**
```bash
# Get products for demo1
curl 'http://localhost:5000/api/products?tenant=demo1'

# Get products for demo2 (different data)
curl 'http://localhost:5000/api/products?tenant=demo2'

# Using header instead
curl -H 'X-Tenant: demo1' 'http://localhost:5000/api/products'
```

**Get Specific Product:**
```bash
curl 'http://localhost:5000/api/products/{id}?tenant=demo1'
```

**Create Product:**
```bash
curl -X POST 'http://localhost:5000/api/products?tenant=demo1' \
  -H 'Content-Type: application/json' \
  -d '{"sku":"T1-004","name":"Baseball Cap","price":14.99}'
```

**Update Product:**
```bash
curl -X PUT 'http://localhost:5000/api/products/{id}?tenant=demo1' \
  -H 'Content-Type: application/json' \
  -d '{"name":"Updated Name","price":24.99}'
```

**Delete Product:**
```bash
curl -X DELETE 'http://localhost:5000/api/products/{id}?tenant=demo1'
```

**Get All Tenants (not tenant-scoped):**
```bash
curl 'http://localhost:5000/api/tenants'
```

### Access the UI

Navigate to:
- `http://localhost:5000/?tenant=demo1` - Demo Shop 1
- `http://localhost:5000/?tenant=demo2` - Demo Shop 2

## 📝 How to Add New Features

### Adding a New Tenant-Scoped Entity

1. **Create the entity model** (implement `IMustHaveTenant`):
```csharp
// Models/Order.cs
public class Order : IMustHaveTenant
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public decimal Total { get; set; }
}
```

2. **Add to DbContext**:
```csharp
// Data/AppDbContext.cs
public DbSet<Order> Orders => Set<Order>();
```

3. **Create service interface and DTOs**:
```csharp
// Services/IOrderService.cs
public interface IOrderService
{
    Task<List<OrderDto>> GetOrdersAsync();
    Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
}
```

4. **Implement the service**:
```csharp
// Services/OrderService.cs
public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _tenant;
    
    // Implementation...
}
```

5. **Create controller**:
```csharp
// Controllers/OrdersController.cs
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    // Implementation...
}
```

6. **Register service in Program.cs**:
```csharp
builder.Services.AddScoped<IOrderService, OrderService>();
```

That's it! The entity is automatically tenant-scoped.

## 🎓 Bachelor Thesis Context

This project showcases a **Row-Level Multi-Tenancy** approach with a **Service-Controller Architecture**:

### Multi-Tenancy Approach:
- ✅ All tenants share the same database and tables
- ✅ Data is isolated at the row level using `TenantId` column
- ✅ Tenant context is resolved per HTTP request
- ✅ Query filters ensure complete data isolation
- ✅ Interceptors prevent accidental cross-tenant writes

### Architectural Approach:
- ✅ **Layered Architecture** - Clear separation between presentation, business, and data layers
- ✅ **Dependency Injection** - Loose coupling between components
- ✅ **Repository Pattern** - Services abstract database operations
- ✅ **DTO Pattern** - Clean API contracts separate from internal models
- ✅ **Middleware Pattern** - Cross-cutting concerns (tenant resolution)

**Benefits:**
- Simple deployment (single application instance)
- Cost-effective (shared resources)
- Easy to maintain and update
- Testable business logic
- Scales well for moderate number of tenants

**Trade-offs:**
- Requires careful implementation to prevent data leaks
- All tenants share same schema
- Performance can be impacted by one tenant's load

## 📦 Technologies Used

- **ASP.NET Core 9.0** - Web framework
- **Entity Framework Core** - ORM with query filters
- **Blazor Server** - Interactive UI
- **SQLite** - Embedded database
- **Dependency Injection** - Service management
- **REST API** - HTTP communication between frontend and backend

## 🔒 Security Considerations

1. **Always validate tenant access** in controllers/services
2. **Never trust client-provided tenant identifiers** without authentication
3. **Use query filters** for automatic data isolation
4. **DTOs prevent over-posting** - only expose safe properties
5. **Services validate tenant context** before operations
6. **Test cross-tenant scenarios** thoroughly
7. Consider adding user authentication and tenant-user relationships for production use

## 📄 License

This is a demonstration project for academic purposes.
