# AI Usage Log

This document records the usage of AI during the development, debugging, and setup of the Employee Management System, as per submission requirements.

## 1. Prompts Used
- *"I want only run my project in local, no any deploy, no live. Database I want to run with docker."*
- *"What is happening in my terminal? (bash: dotnet: command not found)"*
- *"401 error: { \"username\": \"admin@employeemgmt.com\", \"password\": \"Admin@123456\" }"*
- *"I want to run backend also with docker."*
- *"Create both readme file backend and frontend, all env example, setup, feature, like a best readme file."*
- *"Write also AI Usage Log (Mandatory)..."*

## 2. Accepted AI Suggestions
- **Database Segregation via Docker**: Accepted the AI's suggestion to tear down the monolithic `docker-compose` stack (which was failing on the backend container) and bring up just the `sqlserver` container in isolation to ensure a stable database environment for local development.
- **Entity Framework Core Migrations Generation**: Accepted the suggestion to install the `Microsoft.EntityFrameworkCore.Design` (v8.0.11) package into the API project and generate the `InitialCreate` migration when the backend crashed with `Invalid object name 'Roles'`. This successfully allowed the `DatabaseSeeder.cs` logic to run.
- **Login Credentials Correction**: Accepted the suggestion that the API's `AuthController` validates against the literal `Username` field (`"admin"`), not the `Email` address (`"admin@employeemgmt.com"`). 
- **Documentation Generation**: Accepted the creation of comprehensive README files for both the frontend and backend, including environment variable templates and setup instructions.

## 3. Modified AI Suggestions
- **Container Strategy**: The AI originally attempted to fix a `docker-compose up` error by trying to adjust paths for a full-stack Docker deployment. I modified this by explicitly requesting a *Hybrid* approach (Frontend and Backend running natively, Database in Docker), which the AI then successfully pivoted to. Later, this was modified again to run the Backend in Docker alongside the database, while keeping the Frontend native.

## 4. Rejected AI Suggestions with Reasons
- **Running Backend in `Git Bash`**: The AI suggested using `Git Bash` to run `dotnet run` by passing the absolute path to the `.NET SDK`. This was rejected in favor of simply using standard Windows `PowerShell` because PowerShell natively reads the global Windows Environment `PATH` variables, making command execution much cleaner without absolute paths.

## 5. Validation Performed Before Accepting AI-Generated Code
- **Database Health Checks**: Before accepting the Docker DB configuration, the container's health status was verified using `docker ps` to ensure the SQL Server was actually accessible on port `1433`.
- **API Container Build Verification**: Before accepting the backend Docker integration, the `docker logs ems-backend` output was validated to confirm that the Entity Framework Core migrations were successfully applied (`Database migrated successfully`) and no Segmentation Faults (`exit code 139`) occurred on startup.
- **Authentication Testing**: The suggested default credentials (`admin` / `Admin@123456`) were manually tested via HTTP POST to the `/api/v1/auth/login` endpoint to verify that a `200 OK` and a valid JWT token were returned instead of a `401 Unauthorized` response.
