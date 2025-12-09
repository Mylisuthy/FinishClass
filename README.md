# EduTrack S.A.S - Academic Management System

EduTrack is an advanced solution for managing students, academic programs, and enrollment, featuring an Admin Dashboard with AI capabilities and a Student Portal with PDF generation.

## Features

### 1. Admin Web Portal (ASP.NET Core MVC)
- **Identity Authentication**: Secure admin login.
- **Student Management**: CRUD operations for students.
- **Excel Import**: Bulk upload students from `.xlsx` files.
- **AI Dashboard**: Real-time stats and Natural Language Query interface (simulated/mocked integration).

### 2. Student REST API (ASP.NET Core WebAPI)
- **Public Endpoints**: View Programs, Register.
- **Protected Endpoints**: Login (JWT), View Profile, Download Academic PDF.
- **Email Notification**: Sends welcome email upon registration.

### 3. Student Frontend (React + Vite)
- **Modern UI**: Styled with classic school colors (Navy Blue & Gold).
- **Functionality**: Login, Register, View Programs, Download PDF.

## Architecture
- **Clean Architecture + DDD**:
  - `Domain`: Enterprise Logic (Entities, Value Objects).
  - `Application`: Business Logic (Services, DTOs).
  - `Infrastructure`: DbContext, Repositories, External Services.
  - `Web`: Admin UI.
  - `Api`: Student API.
- **Database**: PostgreSQL 15.
- **Containerization**: Docker & Docker Compose.

## Prerequisites
- Docker & Docker Compose
- .NET 9.0 SDK (for local dev)
- Node.js 18+ (for local dev)

## How to Run

### Option 1: Docker Compose (Recommended)
1. Navigate to the solution root.
2. Run:
   ```bash
   docker-compose up --build
   ```
3. Access the services:
   - **Student API (Swagger)**: `http://localhost:5000/swagger`
   - **Student Frontend (React)**: `http://localhost:3000`
   - **Admin Web Portal**: `http://localhost:5001`

### Option 2: Local Development
1. Start PostgreSQL locally or use Docker for DB only.
2. Update `appsettings.json` connection strings if needed.
3. Run API: `dotnet run --project EduTrack.Api`
4. Run Web: `dotnet run --project EduTrack.Web`
5. Run Frontend: `cd EduTrack.Frontend && npm run dev`

---

## Step-by-Step Usage Guide

### 1. Using the Student Backend API (Swagger)
The API uses JWT Authentication. Follow these steps to test it via Swagger:

1.  **Open Swagger**: Go to [http://localhost:5000/swagger](http://localhost:5000/swagger).
2.  **Register a Student**:
    *   Expand `POST /api/students/register`.
    *   Click **Try it out**.
    *   Enter a JSON body (e.g., `{"email": "test@student.com", "password": "Pass123!...", ...}`).
    *   Execute.
3.  **Login to Get Token**:
    *   Expand `POST /api/students/login`.
    *   Enter the email and document number you just registered.
    *   Execute. **Copy the "token"** string from the response body.
4.  **Authorize**:
    *   Click the green **Authorize** button at the top right.
    *   Type `Bearer YOUR_COPIED_TOKEN_HERE` (e.g., `Bearer eyJhbGci...`).
    *   Click **Authorize** and then **Close**.
5.  **Access Secured Endpoints**:
    *   Now you can try `GET /api/students/profile` or `GET /api/students/pdf`.
    *   Execute to see your data.

### 2. Using the Student Frontend (React)
This is the interface for students.

1.  **Access the App**: Go to [http://localhost:3000](http://localhost:3000).
2.  **Register/Login**: Use the Sign-Up or Login forms.
3.  **Dashboard**: Once logged in, you will see your academic summary + programs.
4.  **Download PDF**: Click the **Download Academic Report** button to generate a PDF via the backend.

### 3. Using the Admin Web Portal
This is for school administrators.

1.  **Access the Portal**: Go to [http://localhost:5001](http://localhost:5001).
2.  **Login**:
    *   **Email**: `admin@edutrack.com`
    *   **Password**: `Admin123!`
3.  **Manage Students**:
    *   Navigate to the **Students** tab.
    *   Use **Create New** to add a student manually.
    *   Use **Import Excel** to upload a `.xlsx` file with student data.
4.  **AI Dashboard**:
    *   On the main Dashboard, find the "Ask AI" search bar.
    *   Try a query like: *"How many active students?"* or *"Show me engineering students"*.
    *   The system (mocked) will interpret the query and show results.

---

## Testing
Run unit tests for the backend logic:
```bash
dotnet test
```

## Configuration

You can configure the application using `appsettings.json` (for local development) or Environment Variables (ideal for Docker).

### Key Settings

| Setting | Key in `appsettings.json` | Env Variable (Docker) | Description |
| :--- | :--- | :--- | :--- |
| **Database** | `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | PostgreSQL connection string. |
| **JWT Key** | `Jwt:Key` | `Jwt__Key` | Secret key for signing tokens (min 32 chars). |
| **JWT Issuer** | `Jwt:Issuer` | `Jwt__Issuer` | Token issuer (e.g., EduTrackApi). |
| **JWT Audience** | `Jwt:Audience` | `Jwt__Audience` | Token audience (e.g., EduTrackStudents). |
| **SMTP Host** | `Email:SmtpHost` | `Email__SmtpHost` | SMTP server address. |
| **SMTP User** | `Email:SmtpUser` | `Email__SmtpUser` | SMTP username. |
| **SMTP Pass** | `Email:SmtpPass` | `Email__SmtpPass` | SMTP password. |

### How to Change

**Option A: For Local Development (`appsettings.json`)**
1.  Open `EduTrack.Api/appsettings.json` or `EduTrack.Web/appsettings.json`.
2.  Modify the values directly in the JSON file.
    ```json
    "Jwt": {
      "Key": "MyNewSuperSecretKey..."
    }
    ```

**Option B: For Docker (`docker-compose.yml`)**
1.  Open `docker-compose.yml`.
2.  Under `environment`, add or modify the variables. use `__` (double underscore) to represent nesting.
    ```yaml
    environment:
      - Jwt__Key=MySecretOneForDocker...
      - Email__SmtpHost=smtp.gmail.com
    ```

# 1. Detener y borrar contenedores y el volumen de datos antiguo
docker-compose down -v

# 2. Levantar todo nuevamente (descargará postgres:17 y configurará el puerto 5433)
docker-compose up --build