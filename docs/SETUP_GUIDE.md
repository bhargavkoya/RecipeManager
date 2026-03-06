# Setup Guide

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Backend Setup](#backend-setup)
3. [Frontend Setup](#frontend-setup)
4. [Database Setup](#database-setup)
5. [Configuration](#configuration)
6. [Running the Application](#running-the-application)
7. [Docker Setup](#docker-setup)
8. [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Required Software

- **.NET 8.0 SDK**: [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js** (v20+): [Download](https://nodejs.org/)
- **PostgreSQL** (v14+): [Download](https://www.postgresql.org/download/)
- **Git**: [Download](https://git-scm.com/)

### Optional Software

- **Docker Desktop**: For containerized deployment
- **Visual Studio 2022** or **VS Code**: IDE
- **Postman** or **Insomnia**: API testing

---

## Backend Setup

### Step 1: Clone Repository

```bash
git clone https://github.com/bhargavkoya/RecipeManager.git
cd RecipeManager
```

### Step 2: Restore NuGet Packages

```bash
dotnet restore
```

### Step 3: Configure Database Connection

Edit `RecipeManager.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=recipe_manager_db;Username=your_username;Password=your_password"
  }
}
```

### Step 4: Run Database Migrations

```bash
cd RecipeManager.API
dotnet ef database update --project ../RecipeManager.Infrastructure
```

**Note**: If migrations don't exist, EF Core will create the database schema automatically on first run.

### Step 5: Configure JWT Settings

Edit `RecipeManager.API/appsettings.json`:

```json
{
  "JwtSettings": {
    "Secret": "your-secret-key-minimum-32-characters-long-for-security",
    "Issuer": "RecipeManager",
    "Audience": "RecipeManagerClient",
    "ExpiryMinutes": 60
  }
}
```

**Important**: Use a strong secret key in production!

### Step 6: Configure OAuth (Optional)

#### Google OAuth

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a new project or select existing
3. Enable Google+ API
4. Create OAuth 2.0 credentials
5. Add authorized redirect URIs

Edit `appsettings.json`:

```json
{
  "GoogleSettings": {
    "ClientId": "your-google-client-id.apps.googleusercontent.com"
  }
}
```

#### GitHub OAuth

1. Go to GitHub Settings → Developer settings → OAuth Apps
2. Create a new OAuth App
3. Set Authorization callback URL

Edit `appsettings.json`:

```json
{
  "GitHubSettings": {
    "ClientId": "your-github-client-id"
  }
}
```

### Step 7: Configure Cloudinary (Optional)

1. Sign up at [Cloudinary](https://cloudinary.com/)
2. Get your API credentials

Edit `appsettings.json`:

```json
{
  "CloudinarySettings": {
    "CloudName": "your-cloud-name",
    "ApiKey": "your-api-key",
    "ApiSecret": "your-api-secret"
  }
}
```

### Step 8: Run Backend

```bash
cd RecipeManager.API
dotnet run
```

Backend will be available at: `https://localhost:5001` or `http://localhost:5000`

---

## Frontend Setup

### Step 1: Navigate to UI Directory

```bash
cd RecipeManager.UI
```

### Step 2: Install Dependencies

```bash
npm install
```

### Step 3: Configure API URL

Create `.env` file (or edit existing):

```env
VITE_API_URL=http://localhost:5000/api
```

### Step 4: Run Frontend

```bash
npm run dev
```

Frontend will be available at: `http://localhost:5173`

---

## Database Setup

### PostgreSQL Installation

#### Windows

1. Download PostgreSQL from [official website](https://www.postgresql.org/download/windows/)
2. Run installer
3. Remember the postgres user password

#### macOS

```bash
brew install postgresql
brew services start postgresql
```

#### Linux (Ubuntu/Debian)

```bash
sudo apt-get update
sudo apt-get install postgresql postgresql-contrib
sudo service postgresql start
```

### Create Database

```bash
# Connect to PostgreSQL
psql -U postgres

# Create database
CREATE DATABASE recipe_manager_db;

# Create user (optional)
CREATE USER recipe_user WITH PASSWORD 'your_password';
GRANT ALL PRIVILEGES ON DATABASE recipe_manager_db TO recipe_user;

# Exit
\q
```

### Verify Database

```bash
psql -U postgres -d recipe_manager_db -c "\dt"
```

---

## Configuration

### Backend Configuration Files

#### `appsettings.json` (Production)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=recipe_manager_db;Username=admin;Password=admin123"
  },
  "JwtSettings": {
    "Secret": "production-secret-key-minimum-32-characters",
    "Issuer": "RecipeManager",
    "Audience": "RecipeManagerClient",
    "ExpiryMinutes": 60
  },
  "GoogleSettings": {
    "ClientId": "your-google-client-id"
  },
  "GitHubSettings": {
    "ClientId": "your-github-client-id"
  },
  "CloudinarySettings": {
    "CloudName": "your-cloud-name",
    "ApiKey": "your-api-key",
    "ApiSecret": "your-api-secret"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning"
    }
  }
}
```

#### `appsettings.Development.json` (Development)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=recipe_manager_db_dev;Username=admin;Password=admin123"
  },
  "JwtSettings": {
    "Secret": "dev-secret-key-minimum-32-characters-for-development-only"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft": "Information"
    }
  }
}
```

### Frontend Configuration

#### `.env` (Development)

```env
VITE_API_URL=http://localhost:5000/api
```

#### `.env.production` (Production)

```env
VITE_API_URL=https://api.yourdomain.com/api
```

---

## Running the Application

### Development Mode

#### Terminal 1: Backend

```bash
cd RecipeManager.API
dotnet watch run
```

#### Terminal 2: Frontend

```bash
cd RecipeManager.UI
npm run dev
```

### Access Points

- **Frontend**: http://localhost:5173
- **Backend API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger

---

## Docker Setup

### Prerequisites

- Docker Desktop installed and running

### Using Docker Compose

1. **Create `.env` file** (if not exists):

```env
POSTGRES_USER=admin
POSTGRES_PASSWORD=admin123
POSTGRES_DB=recipe_manager_db
CLOUDINARY_CLOUD_NAME=your-cloud-name
CLOUDINARY_API_KEY=your-api-key
CLOUDINARY_API_SECRET=your-api-secret
```

2. **Build and Run**:

```bash
docker-compose up --build
```

3. **Access Application**:

- Frontend: http://localhost:80
- Backend API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

### Individual Docker Containers

#### Backend

```bash
cd RecipeManager.API
docker build -t recipe-manager-api .
docker run -p 5000:5000 recipe-manager-api
```

#### Frontend

```bash
cd RecipeManager.UI
docker build -t recipe-manager-ui .
docker run -p 80:80 recipe-manager-ui
```

---

## Troubleshooting

### Common Issues

#### 1. Database Connection Failed

**Error**: `Npgsql.NpgsqlException: Connection refused`

**Solution**:
- Verify PostgreSQL is running: `pg_isready`
- Check connection string in `appsettings.json`
- Verify database exists: `psql -U postgres -l`

#### 2. Migration Errors

**Error**: `No migrations found`

**Solution**:
```bash
# Create initial migration
dotnet ef migrations add InitialCreate --project RecipeManager.Infrastructure --startup-project RecipeManager.API

# Apply migration
dotnet ef database update --project RecipeManager.Infrastructure --startup-project RecipeManager.API
```

#### 3. JWT Token Invalid

**Error**: `401 Unauthorized`

**Solution**:
- Check JWT secret in `appsettings.json`
- Verify token is being sent in Authorization header
- Check token expiration time

#### 4. CORS Errors

**Error**: `CORS policy blocked`

**Solution**:
- Verify CORS configuration in `Program.cs`
- Check frontend URL matches allowed origins
- Ensure credentials are included in requests

#### 5. Frontend Can't Connect to API

**Error**: `Network Error` or `CORS Error`

**Solution**:
- Verify `VITE_API_URL` in `.env` file
- Check backend is running
- Verify API URL matches backend port

#### 6. OAuth Not Working

**Error**: `External authentication failed`

**Solution**:
- Verify OAuth credentials in `appsettings.json`
- Check redirect URIs match OAuth provider settings
- Ensure OAuth provider APIs are enabled

#### 7. Image Upload Fails

**Error**: `Cloudinary upload failed`

**Solution**:
- Verify Cloudinary credentials in `appsettings.json`
- Check Cloudinary account is active
- Verify image file size limits

---

## Development Workflow

### Making Changes

1. **Backend Changes**:
   ```bash
   cd RecipeManager.API
   dotnet watch run  # Auto-reloads on changes
   ```

2. **Frontend Changes**:
   ```bash
   cd RecipeManager.UI
   npm run dev  # Hot module replacement
   ```

3. **Database Changes**:
   ```bash
   # Create migration
   dotnet ef migrations add MigrationName --project RecipeManager.Infrastructure --startup-project RecipeManager.API
   
   # Apply migration
   dotnet ef database update --project RecipeManager.Infrastructure --startup-project RecipeManager.API
   ```

### Testing

#### Backend Tests

```bash
cd RecipeManager.UnitTests
dotnet test
```

#### Frontend Tests

```bash
cd RecipeManager.UI
npm test
```

---

## Production Deployment

### Checklist

- [ ] Update `appsettings.Production.json` with production values
- [ ] Set strong JWT secret (minimum 32 characters)
- [ ] Configure production database connection
- [ ] Set up HTTPS/SSL certificates
- [ ] Configure CORS for production domain
- [ ] Set up environment variables
- [ ] Configure logging (Serilog)
- [ ] Set up monitoring and alerting
- [ ] Configure database backups
- [ ] Set up CI/CD pipeline

### Environment Variables

Set these in your production environment:

```bash
ConnectionStrings__DefaultConnection=...
JwtSettings__Secret=...
GoogleSettings__ClientId=...
GitHubSettings__ClientId=...
CloudinarySettings__CloudName=...
CloudinarySettings__ApiKey=...
CloudinarySettings__ApiSecret=...
```

---

## Next Steps

- Read [ARCHITECTURE.md](./ARCHITECTURE.md) to understand the architecture
- Read [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) for API endpoints
- Read [AUTHENTICATION.md](./AUTHENTICATION.md) for authentication setup
- Read [DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md) for database structure

---

## Support

For issues or questions:
- Check [Troubleshooting](#troubleshooting) section
- Review existing documentation
- Open an issue on GitHub
