# Innovasjon Forskning Stiftelsen (Innovation Research Foundation)

![License](https://img.shields.io/badge/License-GPL%2FMIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![Database](https://img.shields.io/badge/Database-Agnostic-green)
![Protocols](https://img.shields.io/badge/Protocols-Multi--Protocol-orange)

## 📖 Om Prosjektet (About the Project)

**Innovasjon Forskning Stiftelsen** er en omfattende .NET Core-plattform designet for å skape et digitalt økosystem for externe prosjekter i organisasjonens egen repository. Plattformen gjenoppliver de opprinnelige visjonene fra 2017 og 2020 ved å tilby en modulær, skalerbar og sikker arkitektur som støtter flere protokoller og sky-systemer, som for eks. Azure eller tilsvarende.


## 🏗️ Arkitektur Oversikt (Architecture Overview)

### Kjerne Moduler (Core Modules)

```
Innovation-Research-Ecosystem/
├── src/
│   ├── Core/                 # Domene-modeller og grensesnitt
│   ├── Infrastructure/       # Database-tilgang og eksterne integrasjoner
│   ├── API/                 # Fler-protokoll inngangspunkter
│   ├── Services/            # Forretningslogikk
│   └── Common/              # Delte verktøy
├── tests/                   # Enhetstester og integrasjonstester
├── docs/                    # Dokumentasjon
├── samples/                 # Eksempel implementasjoner
└── build/                   # Bygg konfigurasjoner
```

### Støttede Funksjoner (Supported Features)

- **🔌 Multi-Protokoll Støtte**: REST API, WebSockets, MCP (Model Context Protocol), gRPC, SignalR
- **🗄️ Database Agnostisk**: Støtte for SQL Server, PostgreSQL, Azure SQL, CosmosDB, MySQL, SQLite
- **🏦 Norsk Skattestandard**: Integrert støtte for norske skattestandarder
- **🤖 Microsoft Agent Framework**: AI-drevet evaluering og konkurranser
- **📊 Ytelses Overvåkning**: OpenTelemetry integrasjon for sanntids overvåkning
- **🧪 Enhetlig Testing**: Omfattende testrammeverk for alle moduler

## � Komme i Gang (Getting Started)

### Forutsetninger (Prerequisites)

- .NET 8.0 SDK eller nyere
- Database (SQL Server, PostgreSQL, etc.)
- Node.js (for frontend-utvikling)

### Installasjon (Installation)

```bash
# Klone repository
git clone https://github.com/innovasjon-forskning/stiftelsen.git
cd Innovation-Research-Ecosystem

# Restore NuGet pakker
dotnet restore

# Bygg løsningen
dotnet build

# Kjør tester
dotnet test
```

### Konfigurasjon (Configuration)

Opprett `appsettings.json` fil:

```json
{
  "Database": {
    "Type": "SqlServer",
    "ConnectionString": "Server=localhost;Database=InnovationEcosystem;Trusted_Connection=true;",
    "Timeout": 30
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "Protocols": {
    "REST": {
      "Enabled": true,
      "Port": 5000
    },
    "WebSocket": {
      "Enabled": true,
      "Path": "/ws"
    }
  }
}
```

## 💡 Brukseksempler (Usage Examples)

### REST API Eksempel

```csharp
// Opprette ny bruker
POST /api/users
{
  "email": "ola.nordmann@example.com",
  "firstName": "Ola",
  "lastName": "Nordmann",
  "type": "FitnessEnthusiast"
}

// Hente aktive konkurranser
GET /api/competitions/active

// Sende inn konkurransebidrag
POST /api/competitions/1/submissions
{
  "userId": 123,
  "submissionData": "workout_data_here"
}
```

### WebSocket Eksempel

```javascript
const socket = new WebSocket('ws://localhost:5000/ws');

socket.onmessage = function(event) {
    const data = JSON.parse(event.data);
    console.log('Mottatt data:', data);
};

// Sende melding
socket.send(JSON.stringify({
    endpoint: "competitions",
    method: "subscribe",
    payload: { competitionId: 1 }
}));
```

## 🏢 Inkluderende Standard, Modulær Struktur (Inclusive Modular Structure)

### 1. Sosial Konkurranse Plattform (Social Competition Platform)
- **Beskrivelse**: Digital møteplass for influensere, eksperter og brukere
- **Funksjoner**: Brukernettverk, gruppeutfordringer, kunnskapsdeling
- **Teknologi**: Angular/TypeScript frontend, .NET Core backend

### 2. Agent Konkurranse System (Agent Competition System)
- **Beskrivelse**: AI-drevet konkurranse evaluering
- **Funksjoner**: Automatisk vurdering, ledertavler, rettferdig konkurranse
- **Teknologi**: Microsoft Agent Framework, AI/ML modeller

### 3. Norsk Skatte Standard (Norwegian Tax Standard)
- **Beskrivelse**: Skattemessig kompatible transaksjoner
- **Funksjoner**: Automatisk skatteberegning, rapportering, Skattekort
- **Teknologi**: .NET Core, Norske skatte-APIer

### 4. Ytelses Overvåkning (Performance Monitoring)
- **Beskrivelse**: Sanntids systemovervåkning
- **Funksjoner**: Metrikk innsamling, helsesjekker, varslinger
- **Teknologi**: OpenTelemetry, Application Insights

### 5. Enhetlig Testing (Unified Testing)
- **Beskrivelse**: Omfattende testdekning
- **Funksjoner**: Enhetstester, integrasjonstester, ytelsestester
- **Teknologi**: xUnit, Moq, TestContainers

## 🔧 Utvikling (Development)

### Kode Eksempler (Code Examples)

#### Database Repository

```csharp
public class UserRepository : GenericRepository<User, int>
{
    public UserRepository(IDatabaseProvider databaseProvider) 
        : base(databaseProvider) { }

    public async Task<User> GetByEmailAsync(string email)
    {
        var users = await FindAsync(u => u.Email == email);
        return users.FirstOrDefault();
    }
}
```

#### Protokoll Handler

```csharp
public class MCPProtocolHandler : BaseProtocolHandler
{
    public override ProtocolType SupportedProtocol => ProtocolType.MCP;

    public override async Task StartAsync()
    {
        // MCP server implementasjon
        await StartMCPServerAsync();
    }
}
```

### Testing

```csharp
[Fact]
public async Task CreateUser_ShouldReturnUser_WhenValidData()
{
    // Arrange
    var userService = new UserService(_repository);
    var newUser = new User { Email = "test@example.com" };

    // Act
    var result = await userService.CreateUserAsync(newUser);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("test@example.com", result.Email);
}
```

## 🌐 API Dokumentasjon (API Documentation)

### REST Endpoints

| Endpoint | Metode | Beskrivelse |
|----------|--------|-------------|
| `/api/users` | GET | Hente alle brukere |
| `/api/users/{id}` | GET | Hente spesifikk bruker |
| `/api/users` | POST | Opprette ny bruker |
| `/api/competitions` | GET | Hente konkurranser |
| `/api/competitions/{id}/submissions` | POST | Sende inn bidrag |

### WebSocket Events

| Event | Data | Beskrivelse |
|-------|------|-------------|
| `competition_update` | `{ competitionId, updates }` | Konkurranse oppdateringer |
| `user_achievement` | `{ userId, achievement }` | Bruker prestasjoner |
| `system_health` | `{ status, metrics }` | System helse |

## 📊 Database Skjema (Database Schema)

```sql
-- Brukere tabell
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Email NVARCHAR(255) UNIQUE NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    UserType INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

-- Konkurranser tabell
CREATE TABLE Competitions (
    Id INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    CompetitionType INT NOT NULL,
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NOT NULL,
    CreatedByUserId INT NOT NULL,
    Status INT NOT NULL,
    Rules NVARCHAR(MAX),
    EntryFee DECIMAL(18,2) NULL,
    PrizePool DECIMAL(18,2) NULL
);
```

## 🔒 Sikkerhet (Security)

### Autentisering og Autorisasjon

```csharp
public class JwtAuthenticationService : IAuthenticationService
{
    public async Task<AuthResult> AuthenticateAsync(string email, string password)
    {
        // JWT token generering
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(24),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), 
                SecurityAlgorithms.HmacSha256Signature)
        };
    }
}
```

### Norsk Skattekompatibilitet

```csharp
public class NorwegianTaxService : IAccountingService
{
    public async Task<string> GenerateSkattekortAsync(int userId, int year)
    {
        // Generer skattekort i henhold til norske standarder
        var taxData = await CalculateTaxForYearAsync(userId, year);
        return await _skatteetatenAPI.GenerateTaxCardAsync(taxData);
    }
}
```

## 🚀 Produksjons Deployment (Production Deployment)

### Docker Konfigurasjon

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/InnovationResearchEcosystem.API/InnovationResearchEcosystem.API.csproj", "API/"]
RUN dotnet restore "API/InnovationResearchEcosystem.API.csproj"
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InnovationResearchEcosystem.API.dll"]
```

### Azure Deployment

```yaml
# azure-pipelines.yml
trigger:
- main

pool:
  vmImage: 'ubuntu-latest'

steps:
- task: DotNetCoreCLI@2
  displayName: 'Restore packages'
  inputs:
    command: 'restore'

- task: DotNetCoreCLI@2
  displayName: 'Build solution'
  inputs:
    command: 'build'

- task: DotNetCoreCLI@2
  displayName: 'Run tests'
  inputs:
    command: 'test'
```

## 🤝 Bidra (Contributing)

Vi oppfordrer til bidrag fra utviklermiljøet! Vennligst følg disse trinnene:

1. Fork repository
2. Opprett feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit endringer (`git commit -m 'Add some AmazingFeature'`)
4. Push til branch (`git push origin feature/AmazingFeature`)
5. Åpne Pull Request

### Utviklings Retningslinjer

- Følg C# kodekonvensjoner
- Inkluder passende tester
- Oppdater dokumentasjon
- Bruk beskrivende commit meldinger

## 📄 Lisens (License)

Dette prosjektet er lisensiert under dual-license:
- **GPL v3** for åpen kildekode bidrag
- **MIT** for kommersiell bruk

Se [LICENSE](LICENSE) filen for detaljer.

## 📞 Kontakt (Contact)

**Innovasjon Forskning Stiftelsen**  
Email: kontakt@innovasjon-forskning.no  
Website: https://innovasjon-forskning.no  
GitHub: https://github.com/innovasjon-forskning/stiftelsen

## 🙏 Takknemlighet (Acknowledgements)

- Microsoft .NET Team
- Norwegian Digitalisation Agency
- Open Source Community
- Alle våre bidragsytere

---

**Innovasjon Forskning Stiftelsen** - *Bygger fremtidens digitale treningsøkosystem* 🚀