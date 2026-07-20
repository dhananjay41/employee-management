# Employee Management System - Backend API

A robust, enterprise-grade RESTful API built with **.NET 8 (ASP.NET Core)** following **Clean Architecture** principles.

## Features

- **Clean Architecture**: Separation of concerns across Domain, Application, Infrastructure, and API layers.
- **Authentication & Authorization**: Secure JWT-based authentication with Role-based access control (RBAC).
- **Database**: SQL Server integration using Entity Framework Core.
- **Cloud Storage**: Seamless image/file uploads to Cloudinary.
- **Logging & Monitoring**: Comprehensive structured logging using Serilog, plus built-in health checks.
- **Docker Support**: Ready to deploy with full Docker and Docker Compose configurations.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker & Docker Compose](https://www.docker.com/) (Optional, but recommended for database)
- SQL Server (or use the provided Docker container)

## Environment Variables (.env)

If using Docker Compose, create a `.env` file in the `docker` directory based on the following template:

```env
# Database Settings
DB_PASSWORD=YourStrong@Passw0rd

# Cloudinary Storage
CLOUDINARY_CLOUD_NAME=your_cloud_name
CLOUDINARY_API_KEY=your_api_key
CLOUDINARY_API_SECRET=your_api_secret

# JWT Settings
JWT_SECRET=YourSuperSecretKeyForJwtAuthenticationThatIsLongEnough!
```

If running natively, ensure these values are configured in `backend/src/EmployeeManagement.API/appsettings.json` or via User Secrets.

## Local Setup Instructions

### Option 1: Full Docker Setup (Easiest)

1. Navigate to the `docker` folder.
2. Run the full stack:
   ```bash
   docker-compose up -d
   ```
3. The API will be available at `http://localhost:5000`.

### Option 2: Hybrid (Docker Database + Native API)

1. Start just the database container:
   ```bash
   cd docker
   docker-compose up sqlserver -d
   ```
2. Navigate to the API project directory:
   ```bash
   cd backend/src/EmployeeManagement.API
   ```
3. Run the application:
   ```bash
   dotnet run
   ```

## Default Credentials

The database is automatically seeded upon first run. Use the following default admin credentials:

- **Username**: `admin`
- **Password**: `Admin@123456`

## API Documentation

Once the backend is running, you can access the Swagger UI interface to explore and test all API endpoints:

- **URL**: `http://localhost:5000/swagger`

## Project Structure

- `EmployeeManagement.Domain`: Core entities, interfaces, and exceptions.
- `EmployeeManagement.Application`: Business logic, Services, DTOs, and mappings.
- `EmployeeManagement.Infrastructure`: EF Core DbContext, Migrations, Repositories, and External Services (Cloudinary).
- `EmployeeManagement.API`: Controllers, Middleware, Program.cs, and Dependency Injection setup.
