# Samples Directory

![Samples](https://img.shields.io/badge/Samples-Examples-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![Database](https://img.shields.io/badge/Database-Multi--Provider-green)

## 📁 Overview

This directory contains sample code, configurations, and data for the **Innovasjon Forskning Stiftelsen** platform. These samples are designed to help you understand the platform's architecture, test functionality, and accelerate your development process.

## 🏗️ Directory Structure

```
samples/
├── 📂 configuration/          # Sample configuration files
│   ├── appsettings.Development.json
│   └── docker-compose.yml
├── 📂 clients/               # Sample client implementations
│   ├── dotnet-client/
│   │   └── SampleClient.cs
│   └── angular-client/
│       └── sample-service.ts
├── 📂 data/                  # Sample database data
│   └── sample-data.sql
└── 📄 README.md              # This file
```

## 🚀 Quick Start

### 1. Development Configuration

Copy the development configuration to get started quickly:

```bash
# Copy development configuration
cp samples/configuration/appsettings.Development.json src/InnovationResearchEcosystem.API/

# Update connection strings as needed for your environment
```

### 2. Run Dependencies with Docker

Start required services using Docker Compose:

```bash
# Start SQL Server and PostgreSQL
docker-compose -f samples/configuration/docker-compose.yml up -d

# Verify services are running
docker ps
```

### 3. Initialize Sample Data

Run the sample SQL scripts to populate your database with test data:

```sql
-- Execute in your database management tool
-- or use the .NET CLI to run migrations
dotnet ef database update
```

## 📋 Sample Details

### 🔧 Configuration Samples

#### `appsettings.Development.json`
- **Purpose**: Development environment configuration
- **Features**:
  - Database connection settings for multiple providers
  - Protocol configurations (REST, WebSocket, MCP)
  - JWT settings for authentication
  - Norwegian Tax API integration settings
- **Usage**: Copy to your project root and modify as needed

#### `docker-compose.yml`
- **Purpose**: Local development environment setup
- **Services**:
  - SQL Server 2022
  - PostgreSQL 15
- **Usage**: `docker-compose -f samples/configuration/docker-compose.yml up -d`

### 💻 Client Samples

#### .NET Client (`/clients/dotnet-client/`)
- **File**: `SampleClient.cs`
- **Purpose**: Demonstrate API consumption from .NET applications
- **Features**:
  - User creation example
  - Competition data retrieval
  - HTTP client configuration
- **Usage**: Reference in your .NET client applications

#### Angular Client (`/clients/angular-client/`)
- **File**: `sample-service.ts`
- **Purpose**: Show frontend integration patterns
- **Features**:
  - TypeScript service examples
  - HTTP request patterns
  - Error handling
- **Usage**: Reference in your Angular/TypeScript applications

### 🗃️ Data Samples

#### `sample-data.sql`
- **Purpose**: Populate database with realistic test data
- **Contents**:
  - Sample users (fitness enthusiasts, trainers, experts)
  - Competition examples
  - User profile data
  - Ready-to-use test scenarios
- **Usage**: Execute in your database to create test data

## 🎯 Usage Examples

### Using the .NET Sample Client

```csharp
// Create a client instance
var client = new SampleClient("https://localhost:5001");

// Create a new user
await client.CreateUserAsync(
    "test.user@example.com", 
    "Test", 
    "User"
);

// Fetch active competitions
await client.GetActiveCompetitionsAsync();
```

### Running with Docker Compose

```bash
# Start all services
docker-compose -f samples/configuration/docker-compose.yml up -d

# Check service status
docker-compose -f samples/configuration/docker-compose.yml ps

# Stop services
docker-compose -f samples/configuration/docker-compose.yml down
```

### Database Initialization

```bash
# Using Entity Framework Core
dotnet ef migrations add InitialCreate
dotnet ef database update

# Or run SQL script directly
sqlcmd -S localhost -U sa -P YourPassword123! -i samples/data/sample-data.sql
```

## 🔄 Integration with Main Project

### Development Workflow

1. **Setup Development Environment**:
   ```bash
   # Copy sample configuration
   cp samples/configuration/appsettings.Development.json src/InnovationResearchEcosystem.API/
   
   # Start dependencies
   docker-compose -f samples/configuration/docker-compose.yml up -d
   ```

2. **Run the Application**:
   ```bash
   cd src/InnovationResearchEcosystem.API
   dotnet run
   ```

3. **Test with Sample Data**:
   - Execute `sample-data.sql` in your database
   - Use the sample clients to test API endpoints

### Configuration Management

The samples follow these configuration patterns:

- **Environment-based settings**: Different configurations for Development/Production
- **Database Agnostic**: Support for multiple database providers
- **Protocol Flexibility**: Configurable REST, WebSocket, and MCP endpoints

## 🧪 Testing with Samples

### API Testing

Use the provided samples to test:

- **User Management**: Create, read, update users
- **Competition System**: Create competitions, submit entries
- **Multi-protocol Support**: Test REST and WebSocket endpoints
- **Database Operations**: Verify CRUD operations across different providers

### Sample Test Scenarios

1. **User Registration Flow**:
   - Create user via REST API
   - Verify user profile creation
   - Test authentication

2. **Competition Lifecycle**:
   - Create competition
   - Submit user entries
   - Evaluate with AI agent
   - View leaderboards

3. **Multi-protocol Communication**:
   - REST API for synchronous operations
   - WebSocket for real-time updates
   - MCP for AI agent integration

## ⚠️ Important Notes

### Security Considerations

- 🔒 **Never commit real credentials** - The sample configurations use placeholder values
- 🔑 **Generate proper JWT secrets** for production environments
- 🗄️ **Use environment variables** for sensitive configuration in production

### Database Providers

The samples support multiple databases:

- **SQL Server**: Primary development database
- **PostgreSQL**: Alternative relational database
- **Azure SQL**: Cloud-ready configuration
- **Others**: Easily extendable to support additional providers

### Customization

- Modify connection strings for your environment
- Adjust protocol settings based on your needs
- Extend sample data for specific use cases
- Add new client examples for different platforms

## 🤝 Contributing New Samples

We welcome contributions! To add new samples:

1. Follow the existing directory structure
2. Include comprehensive comments
3. Provide usage examples
4. Update this README with new sample information
5. Test samples with the main project

### Sample Contribution Guidelines

- **Code Samples**: Should compile and run without errors
- **Configuration**: Use placeholder values for sensitive data
- **Documentation**: Include clear usage instructions
- **Testing**: Verify samples work with the latest platform version

## 📞 Support

For questions about using these samples:

- 📚 Check the main project documentation
- 🐛 Create an issue on GitHub
- 💬 Join our community discussions
- 📧 Contact the development team

## 🔗 Related Resources

- [Main Project Documentation](../docs/README.md)
- [API Documentation](../docs/api/rest-api.md)
- [Architecture Overview](../docs/architecture/system-architecture.md)
- [Build and Deployment](../build/README.md)

---

**Happy Coding!** 🚀

These samples are maintained by the **Innovasjon Forskning Stiftelsen** team to help you build amazing fitness and competition applications.