# Employee Management System - Full Stack Submission

This repository contains the complete source code for the Employee Management System, built with a **.NET 8 (ASP.NET Core)** Backend and a **React/Vite** Frontend.

## Submission Contents

- **Source Code**: 
  - `backend/`: Complete backend source code utilizing Clean Architecture.
  - `frontend/`: Complete frontend SPA built with React and Vite.
- **SQL Scripts / Migrations**: The database is managed via Entity Framework Core Code-First Migrations (located in `backend/src/EmployeeManagement.Infrastructure/Migrations`). It automatically creates the schema and seeds default data on startup.
- **README Setup Instructions**: Detailed instructions are located inside each specific project folder:
  - [Backend Setup & Documentation](./backend/README.md)
  - [Frontend Setup & Documentation](./frontend/README.md)
- **AI Usage Log**: [View the mandatory AI Usage Log here](./AI_Usage_Log.md)

## Quick Start (Hybrid Mode)

If you wish to evaluate the project quickly using Docker for the database and running the applications natively:

1. **Start the SQL Server Database**
   ```bash
   cd docker
   docker-compose up sqlserver -d
   ```

2. **Start the Backend API** (Open a new terminal)
   ```bash
   cd backend/src/EmployeeManagement.API
   dotnet run
   ```
   *The database schema will automatically generate and seed the default admin account: `admin` / `Admin@123456`.*

3. **Start the Frontend UI** (Open a new terminal)
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
   *Access the application at `http://localhost:5173`.*

## Full Docker Deployment

You can also run both the Database and the Backend inside Docker:
```bash
cd docker
docker-compose up -d
```
*(The frontend is still launched natively via `npm run dev` for rapid UI development).*
