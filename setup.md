# Setup Instructions

Use this guide to set up the Recipe Manager project on your local machine.

## 📋 Prerequisites
- **.NET 8.0 SDK** or higher.
- **Node.js** (v20.x or higher) and **npm**.
- **PostgreSQL** database (running instance).
- An IDE (VS Code, Visual Studio, or JetBrains Rider).

## 🗄️ Database Setup
1. Ensure PostgreSQL is running.
2. The default connection string in `appsettings.json` points to:
   `Host=localhost;Database=RecipeManager;Username=postgres;Password=postgres`
3. To apply migrations:
   ```bash
   dotnet ef database update --project RecipeManager.Infrastructure --startup-project RecipeManager.API
   ```

## 🔑 External Authentication (Google/GitHub)
To use OAuth login, you must provide valid credentials in `RecipeManager.API/appsettings.json`:

```json
"GoogleSettings": {
  "ClientId": "YOUR_CLIENT_ID",
  "ClientSecret": "YOUR_CLIENT_SECRET"
},
"GitHubSettings": {
  "ClientId": "YOUR_CLIENT_ID",
  "ClientSecret": "YOUR_CLIENT_SECRET"
},
"Cloudinary": {
  "CloudName": "YOUR_CLOUD_NAME",
  "ApiKey": "YOUR_API_KEY",
  "ApiSecret": "YOUR_API_SECRET"
}
```

### 🖼️ Cloudinary Setup
1. Create a free account at [Cloudinary](https://cloudinary.com/).
2. Find your `CloudName`, `ApiKey`, and `ApiSecret` in the Dashboard.
3. Paste them into `appsettings.json` or set as environment variables.

### 🛠️ How to get OAuth Credentials

#### Google Cloud Console
1. Go to the [Google Cloud Console](https://console.cloud.google.com/).
2. Create a new project or select an existing one.
3. Go to **APIs & Services > OAuth consent screen**.
   - Select **External** and fill in the required app information.
4. Go to **APIs & Services > Credentials**.
5. Click **+ CREATE CREDENTIALS** and select **OAuth client ID**.
6. Select **Web application** as the application type.
7. Under **Authorized redirect URIs**, add:
   - `https://localhost:5001/signin-google` (for local development)
8. Click **Create** to receive your `ClientId` and `ClientSecret`.

#### GitHub Developer Settings
1. Log in to GitHub and go to **Settings > Developer settings > OAuth Apps**.
2. Click **New OAuth App**.
3. Fill in the application details:
   - **Homepage URL**: `http://localhost:5173` (or your UI URL)
   - **Authorization callback URL**: `https://localhost:5001/api/auth/external-login/github` (or your API callback endpoint)
4. Click **Register application**.
5. You will see your **Client ID**. Click **Generate a new client secret** to get your `ClientSecret`.

## 🚀 Running the Application

### 1. Start the Backend (API)
```bash
cd RecipeManager.API
dotnet run
```
The API will be available at `https://localhost:5001` (or verify via console output). Swagger is available at `/swagger`.

### 3. Run with Docker (Recommended)
This is the easiest way to run the full stack including the database.
```bash
# In the root directory
docker-compose up --build
```
- **UI**: `http://localhost`
- **API**: `http://localhost:5000`
- **Database**: `localhost:5432` (Username: `postgres`, Password: `password`)

## 🧪 Running Tests
```bash
dotnet test
```

## 🛠️ Common Troubleshooting
- **CORS Issues**: Ensure the `AllowedHosts` in `appsettings.json` and CORS policy in `Program.cs` align with your UI port.
- **JWT Errors**: Ensure the `Secret` in `appsettings.json` is at least 32 characters long.
- **Migrations**: If `dotnet ef` is not installed, run `dotnet tool install --global dotnet-ef`.
