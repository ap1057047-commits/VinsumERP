# Quick Setup Guide

## Prerequisites
- .NET 9.0 SDK
- SQL Server (LocalDB or full instance)
- Node.js 18+ and npm

## Quick Start

### 1. Backend Setup
```bash
cd src/Backend/ERP.API
dotnet ef database update
dotnet run
```
The API will be available at `http://localhost:5000`
Swagger docs: `http://localhost:5000/swagger`

### 2. Frontend Setup
```bash
cd src/Frontend/erp-frontend
npm install
npm run dev
```
The frontend will be available at `http://localhost:3000`

## Demo Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | admin@erp.com | Admin@123 |
| Manager | manager@erp.com | Manager@123 |
| Employee | employee@erp.com | Employee@123 |

## Features Demonstrated

1. **JWT Authentication** - Login with demo credentials
2. **Policy-based Authorization** - Different CRUD permissions per user
3. **Dynamic Menu Rendering** - Menus in header based on user's branch and permissions
4. **Multi-branch Support** - Users can be assigned to multiple branches
5. **Clean Architecture** - Domain, Application, Infrastructure, API layers
6. **CQRS Pattern** - Commands and Queries with MediatR
7. **Modern Frontend** - Next.js 14, React Query, Redux Toolkit, TailwindCSS
8. **Responsive Design** - Mobile-friendly navigation in header

## Architecture

- **Backend**: .NET Core Web API with Clean Architecture
- **Frontend**: Next.js 14 with App Router
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT with refresh token support
- **Authorization**: Policy-based CRUD permissions
- **State Management**: Redux Toolkit for auth, React Query for data
- **Navigation**: Header-based menu system with branch selector
- **Styling**: TailwindCSS with responsive design
