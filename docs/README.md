# Recipe Manager Documentation

Welcome to the Recipe Manager documentation! This directory contains comprehensive documentation to help you understand, set up, and work with the Recipe Manager codebase.

## 📚 Documentation Index

### Core Documentation

1. **[ARCHITECTURE.md](./ARCHITECTURE.md)**
   - Clean Architecture overview
   - Layer structure and responsibilities
   - Design patterns (CQRS, Repository, DI)
   - Technology stack
   - Dependency flow

2. **[REQUEST_FLOW.md](./REQUEST_FLOW.md)**
   - Complete request lifecycle
   - Command flow (write operations)
   - Query flow (read operations)
   - Validation pipeline
   - Error handling

3. **[AUTHENTICATION.md](./AUTHENTICATION.md)**
   - Authentication methods (Local, Google, GitHub)
   - JWT token flow
   - Login workflows
   - Registration flow
   - Authorization and security

4. **[API_DOCUMENTATION.md](./API_DOCUMENTATION.md)**
   - Complete API endpoint reference
   - Request/response formats
   - Authentication requirements
   - Error handling
   - Code examples

5. **[DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md)**
   - Entity relationship diagram
   - Table structures
   - Relationships and foreign keys
   - Indexes for performance
   - Migrations guide

6. **[SETUP_GUIDE.md](./SETUP_GUIDE.md)**
   - Prerequisites
   - Backend setup
   - Frontend setup
   - Database configuration
   - Docker setup
   - Troubleshooting

7. **[QUICK_REFERENCE.md](./QUICK_REFERENCE.md)**
   - Common commands
   - File locations
   - Key classes reference
   - API endpoints quick reference
   - Configuration quick reference

## 🚀 Quick Start

1. **New to the project?** Start with [SETUP_GUIDE.md](./SETUP_GUIDE.md)
2. **Want to understand architecture?** Read [ARCHITECTURE.md](./ARCHITECTURE.md)
3. **Need API details?** Check [API_DOCUMENTATION.md](./API_DOCUMENTATION.md)
4. **Working on authentication?** See [AUTHENTICATION.md](./AUTHENTICATION.md)

## 📖 Documentation Structure

```
docs/
├── README.md                 # This file - documentation index
├── ARCHITECTURE.md          # System architecture and design patterns
├── REQUEST_FLOW.md          # Request processing workflows
├── AUTHENTICATION.md        # Authentication and authorization
├── API_DOCUMENTATION.md     # API endpoint reference
├── DATABASE_SCHEMA.md       # Database structure and schema
├── SETUP_GUIDE.md           # Setup and configuration guide
└── QUICK_REFERENCE.md       # Quick reference for common tasks
```

## 🎯 Key Concepts

### Clean Architecture
The application follows Clean Architecture principles with clear layer separation:
- **Domain Layer**: Core business entities (no dependencies)
- **Application Layer**: Use cases and business logic (CQRS)
- **Infrastructure Layer**: Data access and external services
- **API Layer**: HTTP endpoints and request handling

### CQRS Pattern
Commands and Queries are separated:
- **Commands**: Write operations (Create, Update, Delete)
- **Queries**: Read operations (Get, List, Search)

### Authentication
Multiple authentication methods:
- Local (email/password with BCrypt)
- Google OAuth
- GitHub OAuth

All methods return JWT tokens for stateless authentication.

## 🔍 Finding Information

### By Topic

- **Architecture & Design**: [ARCHITECTURE.md](./ARCHITECTURE.md)
- **How Requests Work**: [REQUEST_FLOW.md](./REQUEST_FLOW.md)
- **Authentication**: [AUTHENTICATION.md](./AUTHENTICATION.md)
- **API Endpoints**: [API_DOCUMENTATION.md](./API_DOCUMENTATION.md)
- **Database**: [DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md)
- **Setup & Config**: [SETUP_GUIDE.md](./SETUP_GUIDE.md)

### By Role

- **Developer**: Start with [SETUP_GUIDE.md](./SETUP_GUIDE.md), then [ARCHITECTURE.md](./ARCHITECTURE.md)
- **API Consumer**: See [API_DOCUMENTATION.md](./API_DOCUMENTATION.md)
- **Database Admin**: Check [DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md)
- **DevOps**: Review [SETUP_GUIDE.md](./SETUP_GUIDE.md) Docker section

## 📝 Contributing

When adding new features or making changes:

1. Update relevant documentation files
2. Add examples if introducing new patterns
3. Update API documentation for new endpoints
4. Update database schema docs for schema changes

## 🔗 External Resources

- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [React Documentation](https://react.dev/)

## 📞 Support

For questions or issues:
- Check the relevant documentation file
- Review [SETUP_GUIDE.md](./SETUP_GUIDE.md) Troubleshooting section
- Open an issue on GitHub

---

**Last Updated**: January 2024
**Version**: 1.0.0
