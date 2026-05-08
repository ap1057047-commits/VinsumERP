# ERP Application

A production-ready ERP application built with .NET Core Web API and Next.js, featuring JWT authentication, role-based authorization, and dynamic menu rendering based on user permissions.

## Tech Stack

### Backend
- **.NET Core Web API** (latest)
- **Entity Framework Core** (Code-First)
- **SQL Server** database
- **JWT Authentication** with refresh tokens
- **Clean Architecture** (Domain, Application, Infrastructure, API)
- **CQRS** with MediatR
- **FluentValidation** for request validation
- **Serilog** for logging
- **Swagger/OpenAPI** documentation

### Frontend
- **Next.js 14** (App Router)
- **React** with TypeScript
- **TailwindCSS** for styling
- **React Query** for data fetching
- **Redux Toolkit** for state management
- **Axios** with interceptors
- **React Hook Form** with Zod validation

## Features

- **Authentication & Authorization**
  - JWT-based authentication with refresh tokens
  - Policy-based authorization (CRUD permissions per user, branch, menu)
  - Role-based access control (Admin, Manager, Employee)

- **Dynamic Menu System**
  - Menus are dynamically rendered in the header based on user's branch and authorization policies
  - Visual indicators for CRUD permissions (Create, Read, Update, Delete)
  - Responsive design with mobile-friendly navigation

- **Multi-branch Support**
  - Users can be assigned to multiple branches
  - Different permissions per branch
  - Branch selector in the header

## Project Structure

```
erp-application/
├── src/
│   ├── Backend/
│   │   ├── ERP.API/                 # Web API layer
│   │   ├── ERP.Application/         # Application layer (CQRS, DTOs)
│   │   ├── ERP.Domain/              # Domain entities and business logic
│   │   └── ERP.Infrastructure/      # Data access and external services
│   └── Frontend/
│       └── erp-frontend/            # Next.js application
└── ERPApplication.sln
```

## Setup Instructions

### Prerequisites

- .NET 9.0 SDK
- SQL Server (LocalDB or full instance)
- Node.js 18+ and npm
- Git

### Backend Setup

1. **Navigate to the backend directory:**
   ```bash
   cd src/Backend
   ```

2. **Update the connection string** in `ERP.API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ERPApplication;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Create the database:**
   ```bash
   cd ERP.API
   dotnet ef database update
   ```

4. **Run the API:**
   ```bash
   dotnet run
   ```

   The API will be available at `http://localhost:5000`
   Swagger documentation: `http://localhost:5000/swagger`

### Frontend Setup

1. **Navigate to the frontend directory:**
   ```bash
   cd src/Frontend/erp-frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Run the development server:**
   ```bash
   npm run dev
   ```

   The frontend will be available at `http://localhost:3000`

## Demo Credentials

The application comes with pre-seeded demo users:

| Role | Username | Password | Permissions |
|------|----------|----------|-------------|
| Admin | admin@erp.com | Admin@123 | Full CRUD access to all menus |
| Manager | manager@erp.com | Manager@123 | Read access to most menus, Update access to Users |
| Employee | employee@erp.com | Employee@123 | Read-only access to Dashboard and Branches |

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `GET /api/auth/me` - Get current user info

### Swagger Documentation
Visit `http://localhost:5000/swagger` for complete API documentation.

## Key Features Implementation

### 1. Policy-based Authorization
The system uses the `AuthorizationPolicy` table to control CRUD permissions:
- Each policy defines permissions for a specific (User, Branch, Menu) combination
- Permissions are checked at the API level before executing operations
- Frontend dynamically renders UI elements based on permissions

### 2. Dynamic Menu Rendering
- Menus are fetched based on user's assigned branches
- Only menus with `CanRead` permission are displayed in the header
- Visual indicators show available CRUD operations
- Responsive design with mobile navigation

### 3. JWT Authentication
- Access tokens with 1-hour expiration
- Refresh token support (implementation ready for extension)
- Automatic token refresh on 401 responses

### 4. Clean Architecture
- **Domain Layer**: Entities and business logic
- **Application Layer**: CQRS commands/queries, DTOs, validation
- **Infrastructure Layer**: Data access, external services
- **API Layer**: Controllers, middleware, configuration

### 5. Redux Toolkit State Management
- Centralized state management with Redux Toolkit
- Persistent authentication state
- Type-safe state and actions
- Optimized performance with Redux Toolkit's built-in optimizations

## Development

### Adding New Features

1. **Domain Entities**: Add to `ERP.Domain/Entities/`
2. **DTOs**: Add to `ERP.Application/DTOs/`
3. **Commands/Queries**: Add to `ERP.Application/Commands/` or `ERP.Application/Queries/`
4. **Handlers**: Add to `ERP.Application/Handlers/`
5. **Controllers**: Add to `ERP.API/Controllers/`
6. **Frontend Pages**: Add to `src/app/` (Next.js App Router)
7. **Redux Slices**: Add to `src/store/slices/` for new state management

### Database Migrations

```bash
cd src/Backend/ERP.API
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Production Deployment

### Backend
- Use proper JWT secret keys
- Configure production database connection
- Set up proper logging
- Configure CORS for production domains

### Frontend
- Set `NEXT_PUBLIC_API_URL` environment variable
- Build for production: `npm run build`
- Deploy to Vercel, Netlify, or your preferred hosting

## Security Considerations

- JWT tokens are stored in localStorage (consider httpOnly cookies for production)
- Password hashing uses SHA256 (consider bcrypt for production)
- CORS is configured to allow all origins (restrict for production)
- Database connection uses Windows Authentication (configure for production)

## Contributing

1. Follow Clean Architecture principles
2. Use CQRS pattern for new features
3. Add proper validation using FluentValidation
4. Write unit tests for business logic
5. Update documentation for new features
6. Use Redux Toolkit for state management
7. Follow TypeScript best practices

## License

This project is for educational and demonstration purposes.
