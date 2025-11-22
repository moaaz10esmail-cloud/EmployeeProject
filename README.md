# EmployeeProject

A comprehensive Employee Management System built with ASP.NET Core 8.0, featuring complete CRUD operations, JWT authentication, role-based authorization, and advanced reporting capabilities.

## 🚀 Features

- **Complete Employee Management** - Full CRUD operations with pagination and search
- **Organization Structure** - Hierarchical management (General Department → Department → Branch)
- **Location Management** - Country → City → Town hierarchy
- **Time Management** - Vacation and overtime tracking with date range filtering
- **Discipline System** - Employee sanctions management with admin controls
- **Medical Records** - Doctor appointments and medical history tracking
- **Advanced Reporting** - Analytics, summaries, and CSV exports
- **JWT Authentication** - Secure token-based authentication with refresh tokens
- **Role-Based Authorization** - Admin and User role management
- **Performance Optimized** - Response caching, database indexes, and compression

## 📋 Tech Stack

- **Backend:** ASP.NET Core 8.0 Web API
- **Database:** Entity Framework Core with SQL Server
- **Authentication:** JWT Bearer tokens
- **Testing:** xUnit with Moq and InMemory database
- **Documentation:** Swagger/OpenAPI

## 🏗️ Project Structure

```
EmployeeWebProject/
├── Server/                 # API Controllers and Program.cs
├── ServerLibrary/          # Business logic, repositories, and services
│   ├── Data/              # DbContext and migrations
│   ├── Repositories/      # Data access layer
│   └── Services/          # Business logic layer
├── BaseLibrary/           # Shared entities and DTOs
│   ├── Entites/          # Domain models
│   └── DTOs/             # Data transfer objects
└── Tests/                 # Unit and integration tests
```

## 🔧 Setup & Installation

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/moaaz10esmail-cloud/EmployeeProject.git
   cd EmployeeProject
   ```

2. **Update connection string**
   Edit `Server/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=EmployeeDB;Trusted_Connection=true;TrustServerCertificate=true"
   }
   ```

3. **Run database migrations**
   ```bash
   dotnet ef database update -p ServerLibrary -s Server
   ```

4. **Build and run**
   ```bash
   dotnet build Server/Server.csproj
   dotnet run --project Server/Server.csproj
   ```

5. **Access Swagger UI**
   Navigate to: `https://localhost:7230/swagger`

## 📚 API Endpoints

### Authentication (Public)
- `POST /api/authentication/register` - Register new user
- `POST /api/authentication/login` - Login and get JWT token
- `POST /api/authentication/refresh-token` - Refresh expired token

### Employees (Protected)
- `GET /api/employee/all?pageNumber=1&pageSize=10&search=term` - Get paginated employees
- `GET /api/employee/single/{id}` - Get employee by ID
- `GET /api/employee/by-branch/{branchId}` - Filter by branch
- `POST /api/employee/add` - Create employee
- `PUT /api/employee/update` - Update employee
- `DELETE /api/employee/delete/{id}` - Delete employee

### Reports (Protected)
- `GET /api/reports/employee-summary` - Employee statistics
- `GET /api/reports/overtime` - Overtime analysis
- `GET /api/reports/vacation-balance` - Vacation balance
- `GET /api/reports/export/employees` - Export to CSV

*See Swagger documentation for complete API reference*

## 🔐 Authentication Flow

1. Register a new user:
   ```json
   POST /api/authentication/register
   {
     "fullname": "John Doe",
     "email": "john@example.com",
     "password": "SecurePass123!",
     "confirmPassword": "SecurePass123!"
   }
   ```

2. Login to get token:
   ```json
   POST /api/authentication/login
   {
     "email": "john@example.com",
     "password": "SecurePass123!"
   }
   ```

3. Use token in headers:
   ```
   Authorization: Bearer {your-jwt-token}
   ```

## 🧪 Testing

Run unit tests:
```bash
dotnet test Tests/EmployeeWebProject.Tests.csproj
```

## 📊 Database Schema

The system includes the following main entities:
- **Employee** - Core employee information
- **GeneralDepartment, Department, Branch** - Organization hierarchy
- **Country, City, Town** - Location hierarchy
- **Vacation, OverTime, Sanction** - Employee records
- **VacationType, OverTimeType, SanctionType** - Lookup tables
- **Doctor** - Medical appointments

## 🎯 Key Features

### Service Layer Architecture
- Separation of concerns with dedicated service layer
- DTOs for API request/response
- Input validation with data annotations

### Performance Optimizations
- Response caching on lookup endpoints
- Database indexes on frequently queried fields
- AsNoTracking for read-only queries
- Response compression

### Security
- JWT authentication with refresh tokens
- Role-based authorization (Admin/User)
- HTTPS enforcement with HSTS
- Security headers (X-Frame-Options, CSP, etc.)

## 📝 License

This project is licensed under the MIT License.

## 👨‍💻 Author

**Moaaz Esmail**
- GitHub: [@moaaz10esmail-cloud](https://github.com/moaaz10esmail-cloud)

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

---

**Built with ❤️ using ASP.NET Core**
