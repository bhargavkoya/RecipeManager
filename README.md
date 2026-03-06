# Recipe Manager

A full-stack culinary management application built with .NET 8, React, and Clean Architecture principles.

## 🚀 Features
- **Clean Architecture**: Domain, Application, Infrastructure, and API layers.
- **CQRS**: Command Query Responsibility Segregation using MediatR.
- **Authentication**: JWT-based auth with support for local login and OAuth (Google, GitHub).
- **Recipes**: Fully searchable recipe collection with difficulty tracking and metadata.
- **Favorites & Ratings**: Save recipes to your collection and rate them (1-5 stars).
- **Image Uploads**: Powered by Cloudinary for high-performance recipe visuals.
- **UI**: Modern, dark-themed React application with Sidebar navigation, Tailwind CSS, and Lucide icons.
- **Docker**: Containerized setup for easy local development and production.
- **CI/CD**: GitHub Actions pipeline for building, testing, and verifying Docker containers.
- **Verification**: Unit tests using xUnit, Moq, and FluentAssertions.

## 📁 Project Structure
- `RecipeManager.API`: ASP.NET Core Web API / Controllers / Auth Config.
- `RecipeManager.Application`: CQRS Handlers / DTOs / Mapping / Validators.
- `RecipeManager.Domain`: Core entities / Enums / Repository Interfaces.
- `RecipeManager.Infrastructure`: EF Core / Identity Implementation / external Auth.
- `RecipeManager.UI`: React / TypeScript / Tailwind CSS / Axios.
- `RecipeManager.UnitTests`: Unit tests for Application and Infrastructure.

## 🛠️ Getting Started

### Prerequisites
- .NET 8.0 SDK
- Node.js (v20+)
- PostgreSQL (or use a different provider by updating `ApplicationDbContext`)

### Setup Backend
1. Navigate to `RecipeManager.API`.
2. Update `appsettings.json` with your database connection string and OAuth credentials.
3. Run migrations: `dotnet ef database update` (if migrations exist, or `dotnet run` to let it auto-scaffold if configured).
4. Start the API: `dotnet run`.

### Setup Frontend
1. Navigate to `RecipeManager.UI`.
2. Install dependencies: `npm install`.
3. Start the dev server: `npm run dev`.

### Running with Docker
1. Ensure Docker Desktop is running.
2. Create a `.env` file or set environment variables for Cloudinary.
3. Run: `docker-compose up --build`.
4. Access the UI at `http://localhost:80`.

## 📚 Documentation

Comprehensive documentation is available in the [`docs/`](./docs/) directory:

- **[Architecture](./docs/ARCHITECTURE.md)**: System architecture and design patterns
- **[Request Flow](./docs/REQUEST_FLOW.md)**: How requests are processed
- **[Authentication](./docs/AUTHENTICATION.md)**: Authentication and authorization flows
- **[API Documentation](./docs/API_DOCUMENTATION.md)**: Complete API reference
- **[Database Schema](./docs/DATABASE_SCHEMA.md)**: Database structure and relationships
- **[Setup Guide](./docs/SETUP_GUIDE.md)**: Detailed setup and configuration instructions

Start with the [Documentation Index](./docs/README.md) for a complete overview.

## 📜 License
MIT
