# Employee Management System

A comprehensive, enterprise-grade Employee Management System built with **ASP.NET Core 8.0**, featuring complete CRUD operations, JWT authentication, role-based authorization, advanced reporting capabilities, and optimized performance.

## 🌟 Overview

This system provides a complete solution for managing employees, organizational structures, time tracking, medical records, and disciplinary actions. Built with modern software architecture principles, it offers a robust API backend with extensive features for HR management.

---

## 🚀 Key Features

### Core Functionality
- ✅ **Complete Employee Management** - Full CRUD operations with pagination, search, and filtering
- 🏢 **Organization Hierarchy** - Multi-level structure (General Department → Department → Branch)
- 🌍 **Location Management** - Geographic hierarchy (Country → City → Town)
- ⏰ **Time Tracking** - Vacation and overtime management with date range filtering
- ⚖️ **Discipline System** - Employee sanctions and disciplinary action tracking
- 🏥 **Medical Records** - Doctor appointments and medical history management
- 📊 **Advanced Reporting** - Analytics, summaries, and CSV exports
- 🔐 **Secure Authentication** - JWT-based authentication with refresh token support
- 👥 **Role-Based Access Control** - Admin and User role management

### Technical Features
- 🚀 **High Performance** - Response caching, database indexing, and compression
- 🛡️ **Security Hardened** - HTTPS enforcement, HSTS, security headers, and CORS configuration
- 📝 **API Documentation** - Interactive Swagger/OpenAPI documentation
- 🧪 **Comprehensive Testing** - Unit and integration tests with xUnit
- 🏗️ **Clean Architecture** - Separation of concerns with repository and service patterns
- 📦 **DTOs** - Data Transfer Objects for API request/response validation

---

## 📋 Technology Stack

| Category | Technology |
|----------|-----------|
| **Framework** | ASP.NET Core 8.0 Web API |
| **Database** | Entity Framework Core 8.0 with SQL Server |
| **Authentication** | JWT Bearer Tokens with Refresh Tokens |
| **Testing** | xUnit, Moq, InMemory Database |
| **Documentation** | Swagger/OpenAPI (Swashbuckle) |
| **Security** | Microsoft.IdentityModel.Tokens, ASP.NET Core Identity |
| **Performance** | Response Caching, Response Compression, Memory Cache |

---

## 🏗️ Project Architecture

```
EmployeeProject/
├── 📁 Server/                      # API Layer
│   ├── Controllers/                # 18 API Controllers
│   │   ├── AuthenticationController.cs
│   │   ├── EmployeeController.cs
│   │   ├── ReportsController.cs
│   │   ├── GeneralDepartmentController.cs
│   │   ├── DepartmentController.cs
│   │   ├── BranchController.cs
│   │   ├── CountryController.cs
│   │   ├── CityController.cs
│   │   ├── TownController.cs
│   │   ├── VacationController.cs
│   │   ├── VacationTypeController.cs
│   │   ├── OverTimeController.cs
│   │   ├── OverTimeTypeController.cs
│   │   ├── SanctionController.cs
│   │   ├── SanctionTypeController.cs
│   │   └── DoctorController.cs
│   ├── Program.cs                  # Application configuration
│   └── appsettings.json            # Configuration settings
│
├── 📁 ServerLibrary/               # Business Logic Layer
│   ├── Data/                       # Database Context
│   │   └── EmployeeDbContext.cs
│   ├── Repositories/               # Data Access Layer
│   │   ├── Contracts/              # Repository interfaces
│   │   └── Implementations/        # Repository implementations (15 repositories)
│   ├── Services/                   # Business Logic
│   │   ├── Contracts/              # Service interfaces
│   │   └── Implementations/        # Service implementations
│   └── Helpers/                    # Utility classes
│       └── JwtSection.cs
│
├── 📁 BaseLibrary/                 # Domain Layer
│   ├── Entities/                   # Domain Models (20 entities)
│   │   ├── Employee.cs
│   │   ├── GeneralDepartment.cs
│   │   ├── Department.cs
│   │   ├── Branch.cs
│   │   ├── Country.cs
│   │   ├── City.cs
│   │   ├── Town.cs
│   │   ├── Vacation.cs
│   │   ├── VacationType.cs
│   │   ├── OverTime.cs
│   │   ├── OverTimeType.cs
│   │   ├── Sanction.cs
│   │   ├── SanctionType.cs
│   │   ├── Doctor.cs
│   │   ├── ApplicationUser.cs
│   │   └── RefreshTokenInfo.cs
│   ├── DTOs/                       # Data Transfer Objects
│   └── Responses/                  # API Response models
│
└── 📁 Tests/                       # Testing Layer
    ├── Services/                   # Service tests
    └── EmployeeWebProject.Tests.csproj
```

---

## 🔧 Setup & Installation

### Prerequisites
- **.NET 8.0 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server** - LocalDB or full instance
- **Visual Studio 2022** or **VS Code** (optional but recommended)

### Installation Steps

#### 1️⃣ Clone the Repository
```bash
git clone https://github.com/moaaz10esmail-cloud/EmployeeProject.git
cd EmployeeProject
```

#### 2️⃣ Configure Database Connection
Edit `Server/appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=EmployeeDB;Trusted_Connection=true;TrustServerCertificate=true"
  }
}
```

**Examples:**
- **LocalDB:** `Server=(localdb)\\MSSQLLocalDB;Database=EmployeeDB;Trusted_Connection=true;TrustServerCertificate=true`
- **SQL Server:** `Server=localhost;Database=EmployeeDB;User Id=sa;Password=YourPassword;TrustServerCertificate=true`

#### 3️⃣ Apply Database Migrations
```bash
# Navigate to project root
cd EmployeeProject

# Run migrations
dotnet ef database update --project ServerLibrary --startup-project Server
```

#### 4️⃣ Build the Solution
```bash
dotnet build EmployeeWebProject.sln
```

#### 5️⃣ Run the Application
```bash
dotnet run --project Server/Server.csproj
```

#### 6️⃣ Access the Application
- **API:** `https://localhost:7230`
- **Swagger UI:** `https://localhost:7230/swagger`

---

## 📚 API Documentation

### Authentication Endpoints (Public)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/authentication/register` | Register a new user account |
| `POST` | `/api/authentication/login` | Login and receive JWT token |
| `POST` | `/api/authentication/refresh-token` | Refresh expired access token |

### Employee Management (Protected - Requires Authentication)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/employee/all?pageNumber=1&pageSize=10&search=term` | Get paginated employees with search |
| `GET` | `/api/employee/single/{id}` | Get employee by ID |
| `GET` | `/api/employee/by-branch/{branchId}` | Get employees by branch |
| `GET` | `/api/employee/count` | Get total employee count |
| `POST` | `/api/employee/add` | Create new employee |
| `PUT` | `/api/employee/update` | Update existing employee |
| `DELETE` | `/api/employee/delete/{id}` | Delete employee |

### Organization Structure (Protected)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/generaldepartment/all` | Get all general departments |
| `GET` | `/api/department/all` | Get all departments |
| `GET` | `/api/branch/all` | Get all branches |
| `POST` | `/api/generaldepartment/add` | Create general department |
| `POST` | `/api/department/add` | Create department |
| `POST` | `/api/branch/add` | Create branch |

### Location Management (Protected)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/country/all` | Get all countries |
| `GET` | `/api/city/all` | Get all cities |
| `GET` | `/api/town/all` | Get all towns |
| `POST` | `/api/country/add` | Create country |
| `POST` | `/api/city/add` | Create city |
| `POST` | `/api/town/add` | Create town |

### Time Management (Protected)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/vacation/all` | Get all vacation records |
| `GET` | `/api/vacationtype/all` | Get vacation types |
| `GET` | `/api/overtime/all` | Get all overtime records |
| `GET` | `/api/overtimetype/all` | Get overtime types |
| `POST` | `/api/vacation/add` | Create vacation record |
| `POST` | `/api/overtime/add` | Create overtime record |

### Discipline Management (Protected)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/sanction/all` | Get all sanctions |
| `GET` | `/api/sanctiontype/all` | Get sanction types |
| `POST` | `/api/sanction/add` | Create sanction record |
| `PUT` | `/api/sanction/update` | Update sanction |
| `DELETE` | `/api/sanction/delete/{id}` | Delete sanction |

### Reports & Analytics (Protected)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/reports/employee-summary` | Get employee statistics by branch and town |
| `GET` | `/api/reports/overtime?startDate=2024-01-01&endDate=2024-12-31` | Get overtime report with date filtering |
| `GET` | `/api/reports/vacation-balance?employeeId=1` | Get vacation balance by employee |
| `GET` | `/api/reports/sanctions?startDate=2024-01-01` | Get sanction report with filtering |
| `GET` | `/api/reports/export/employees` | Export all employees to CSV |
| `GET` | `/api/reports/export/overtime?startDate=2024-01-01` | Export overtime records to CSV |

### Medical Records (Protected)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/doctor/all` | Get all doctor appointments |
| `GET` | `/api/doctor/single/{id}` | Get appointment by ID |
| `POST` | `/api/doctor/add` | Create doctor appointment |
| `PUT` | `/api/doctor/update` | Update appointment |
| `DELETE` | `/api/doctor/delete/{id}` | Delete appointment |

---

## 🔐 Authentication & Authorization

### Registration Flow

**Request:**
```json
POST /api/authentication/register
Content-Type: application/json

{
  "fullname": "John Doe",
  "email": "john.doe@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Response:**
```json
{
  "flag": true,
  "message": "Registration successful"
}
```

### Login Flow

**Request:**
```json
POST /api/authentication/login
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "SecurePassword123!"
}
```

**Response:**
```json
{
  "flag": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "abc123def456..."
}
```

### Using JWT Token

Include the token in the `Authorization` header for all protected endpoints:

```http
GET /api/employee/all
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Refresh Token Flow

**Request:**
```json
POST /api/authentication/refresh-token
Content-Type: application/json

{
  "token": "expired_access_token",
  "refreshToken": "valid_refresh_token"
}
```

**Response:**
```json
{
  "flag": true,
  "token": "new_access_token",
  "refreshToken": "new_refresh_token"
}
```

---

## 📊 Database Schema

### Core Entities

#### Employee
- **Fields:** Id, Name, CivilId, FileNumber, Address, TelephoneNumber, Photo, Other
- **Relationships:** Branch, Town, Vacations, Overtimes, Sanctions, Doctors

#### Organization Hierarchy
- **GeneralDepartment** → **Department** → **Branch**
- Each level maintains parent-child relationships

#### Location Hierarchy
- **Country** → **City** → **Town**
- Geographic organization for employee locations

#### Time Management
- **Vacation** - Employee vacation records with type and date range
- **VacationType** - Lookup table for vacation types
- **OverTime** - Overtime records with type and date range
- **OverTimeType** - Lookup table for overtime types

#### Discipline System
- **Sanction** - Disciplinary actions with type, date, and punishment details
- **SanctionType** - Lookup table for sanction types

#### Medical Records
- **Doctor** - Medical appointments with date and notes

#### Authentication
- **ApplicationUser** - User accounts with email and password
- **RefreshTokenInfo** - Refresh token storage
- **SystemRole** - Role definitions (Admin, User)
- **UserRole** - User-role assignments

---

## 🎯 Architecture & Design Patterns

### Layered Architecture
1. **Presentation Layer** (`Server/Controllers`) - API endpoints and request handling
2. **Business Logic Layer** (`ServerLibrary/Services`) - Business rules and validation
3. **Data Access Layer** (`ServerLibrary/Repositories`) - Database operations
4. **Domain Layer** (`BaseLibrary/Entities`) - Core business entities

### Design Patterns Implemented
- ✅ **Repository Pattern** - Abstraction over data access
- ✅ **Service Layer Pattern** - Business logic separation
- ✅ **Dependency Injection** - Loose coupling and testability
- ✅ **DTO Pattern** - Data transfer and validation
- ✅ **Generic Repository** - Reusable data access code

### Key Principles
- **SOLID Principles** - Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- **DRY (Don't Repeat Yourself)** - Code reusability through generics and base classes
- **Separation of Concerns** - Clear boundaries between layers

---

## ⚡ Performance Optimizations

### Caching Strategy
```csharp
// Response caching for lookup tables
builder.Services.AddResponseCaching();

// Memory cache for frequently accessed data
builder.Services.AddMemoryCache();
```

### Database Optimization
- **Indexes** on frequently queried fields (Name, CivilId, FileNumber)
- **AsNoTracking()** for read-only queries
- **Eager Loading** with Include() to prevent N+1 queries
- **Pagination** to limit result sets

### Response Compression
```csharp
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});
```

---

## 🛡️ Security Features

### JWT Configuration
- **Token Expiration:** Configurable in `appsettings.json`
- **Refresh Tokens:** Long-lived tokens for seamless re-authentication
- **Secure Key Storage:** Symmetric key for token signing

### Security Headers
```csharp
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Referrer-Policy: no-referrer
```

### HTTPS & HSTS
- **HTTPS Redirection** - All HTTP requests redirected to HTTPS
- **HSTS (HTTP Strict Transport Security)** - Enforced in production

### CORS Configuration
```csharp
// Configured for Blazor WebAssembly client
AllowedOrigins: http://localhost:5149, https://localhost:7230
AllowCredentials: true
```

---

## 🧪 Testing

### Running Tests
```bash
# Run all tests
dotnet test Tests/EmployeeWebProject.Tests.csproj

# Run with detailed output
dotnet test Tests/EmployeeWebProject.Tests.csproj --verbosity detailed

# Run with code coverage
dotnet test Tests/EmployeeWebProject.Tests.csproj --collect:"XPlat Code Coverage"
```

### Test Structure
- **Unit Tests** - Service layer business logic
- **Integration Tests** - Repository and database operations
- **InMemory Database** - Fast, isolated test execution
- **Mocking** - Moq framework for dependency mocking

---

## 🚀 Deployment

### Production Checklist
- [ ] Update `appsettings.json` with production connection string
- [ ] Change JWT secret key to a strong, unique value
- [ ] Configure CORS for production domain
- [ ] Enable HTTPS and HSTS
- [ ] Set up database backups
- [ ] Configure logging and monitoring
- [ ] Review security headers
- [ ] Test all endpoints in production environment

### Environment Variables (Recommended)
```bash
# Connection String
ConnectionStrings__DefaultConnection="Server=prod-server;Database=EmployeeDB;..."

# JWT Configuration
JwtSection__Key="your-production-secret-key"
JwtSection__Issuer="https://your-production-domain.com"
JwtSection__Audience="https://your-production-domain.com"
```

### Deployment Options
- **Azure App Service** - Managed hosting with easy scaling
- **Docker** - Containerized deployment
- **IIS** - Traditional Windows hosting
- **Linux/Nginx** - Cross-platform hosting

---

## 📖 Usage Examples

### Example 1: Create an Employee

```bash
# 1. Login first
curl -X POST https://localhost:7230/api/authentication/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "Admin123!"
  }'

# 2. Create employee (use token from login response)
curl -X POST https://localhost:7230/api/employee/add \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "name": "Jane Smith",
    "civilId": "123456789",
    "fileNumber": "EMP001",
    "address": "123 Main St",
    "telephoneNumber": "+1234567890",
    "branchId": 1,
    "townId": 1
  }'
```

### Example 2: Get Employee Report

```bash
curl -X GET "https://localhost:7230/api/reports/employee-summary" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Example 3: Export Data to CSV

```bash
curl -X GET "https://localhost:7230/api/reports/export/employees" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -o employees.csv
```

---

## 🔍 Troubleshooting

### Common Issues

#### Database Connection Failed
```
Error: Cannot open database "EmployeeDB" requested by the login
```
**Solution:** Verify SQL Server is running and connection string is correct

#### JWT Token Expired
```
Error: 401 Unauthorized
```
**Solution:** Use the refresh token endpoint to get a new access token

#### Migration Failed
```
Error: Unable to create migrations
```
**Solution:** Ensure EF Core tools are installed:
```bash
dotnet tool install --global dotnet-ef
```

---

## 🤝 Contributing

Contributions are welcome! Please follow these guidelines:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/AmazingFeature`)
3. **Commit** your changes (`git commit -m 'Add some AmazingFeature'`)
4. **Push** to the branch (`git push origin feature/AmazingFeature`)
5. **Open** a Pull Request

### Code Standards
- Follow C# coding conventions
- Write unit tests for new features
- Update documentation as needed
- Ensure all tests pass before submitting PR

---

## 📝 License

This project is licensed under the **MIT License** - see the LICENSE file for details.

---

## 👨‍💻 Author

**Moaaz Esmail**
- GitHub: [@moaaz10esmail-cloud](https://github.com/moaaz10esmail-cloud)
- Email: moaaz10esmail@gmail.com

---

## 🙏 Acknowledgments

- ASP.NET Core Team for the excellent framework
- Entity Framework Core for robust ORM capabilities
- JWT for secure authentication standards
- xUnit and Moq for testing frameworks

---

## 📞 Support

If you encounter any issues or have questions:
1. Check the [Troubleshooting](#-troubleshooting) section
2. Review the [API Documentation](#-api-documentation)
3. Open an issue on GitHub
4. Contact the author

---

## 🗺️ Roadmap

Future enhancements planned:
- [ ] Blazor WebAssembly frontend
- [ ] Real-time notifications with SignalR
- [ ] Advanced analytics dashboard
- [ ] Email notifications for important events
- [ ] Document management system
- [ ] Mobile app (iOS/Android)
- [ ] Multi-language support
- [ ] Advanced reporting with charts

---

**Built with ❤️ using ASP.NET Core 8.0**

*Last Updated: December 2024*
