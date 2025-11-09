# REST API Documentation

## Authentication
All endpoints require JWT authentication.

## Endpoints

### Users
- `GET /users` - List users
- `POST /users` - Create user
- `GET /users/{id}` - Get user by ID

### Competitions
- `GET /competitions` - List competitions
- `POST /competitions` - Create competition
- `POST /competitions/{id}/submissions` - Submit to competition

## Example Request
```http
GET /api/users/123
Authorization: Bearer {token}

{
  "id": 123,
  "email": "ola.nordmann@example.com",
  "firstName": "Ola",
  "lastName": "Nordmann",
  "type": "FitnessEnthusiast"
}

```

## 2. Samples Directory Structure & Samples
samples/
├── README.md
├── configuration/
│ ├── appsettings.Development.json
│ └── docker-compose.yml
├── clients/
│ ├── dotnet-client/
│ │ └── SampleClient.cs
│ └── angular-client/
│ └── sample-service.ts
└── data/
└── sample-data.sql



