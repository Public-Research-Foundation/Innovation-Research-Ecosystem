# System Architecture

## Overview
The Innovasjon Forskning Stiftelsen platform follows a modular, multi-protocol architecture built on .NET 8.

## Core Components

### 1. API Layer
- Multi-protocol support (REST, WebSocket, MCP)
- Protocol-agnostic request handling
- Authentication and authorization

### 2. Service Layer
- Business logic implementation
- Domain-driven design
- Transaction management

### 3. Data Layer
- Database-agnostic repository pattern
- Multiple database provider support
- Connection pooling and management

## Technology Stack
- **Backend**: .NET 8, C# 12
- **Database**: SQL Server, PostgreSQL, Azure SQL
- **Protocols**: REST, WebSocket, MCP, gRPC
- **Monitoring**: OpenTelemetry, Application Insights