# Event-Driven Notifications

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4)
![Azure Service Bus](https://img.shields.io/badge/Azure-Service_Bus-0078D4)
![EF Core](https://img.shields.io/badge/EF_Core-8-512BD4)
![Polly](https://img.shields.io/badge/Polly-v8-0078D4)
![Serilog](https://img.shields.io/badge/Serilog-Structured_Logging-0078D4)

A production-quality .NET 8 event-driven notification system demonstrating modern async messaging patterns using Azure Service Bus.

## Architecture

```
┌─────────────────────┐
│  Publisher API      │
│  (ASP.NET Core 8)   │
└──────────┬──────────┘
           │ HTTP POST
           │ /api/events/*
           ▼
┌─────────────────────┐
│  Azure Service Bus  │
│  Topic: notifications│
│  Subscriptions:      │
│  - order-placed     │
│  - user-registered  │
│  - payment-failed   │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│  Consumer Worker    │
│  (.NET 8 Worker)    │
│  3 Processors       │
└──────────┬──────────┘
           │ MediatR
           ▼
    ┌──────┴──────┐
    ▼             ▼
 Email Sender  SMS Sender
(MailKit)     (Twilio)
    │             │
    ▼             ▼
Mock: ./output/emails/
Mock: ./output/sms/
```

## Quick Start

### Prerequisites
- .NET 8 SDK
- Docker & Docker Compose

### Run with Docker Compose

```bash
docker-compose up -d
```

This starts:
- SQL Server on port 1433
- Publisher API on http://localhost:5000
- Consumer Worker

### Run Locally (without Docker)

```bash
# Start SQL Server (via Docker)
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest

# Apply EF Core migrations
cd src/Notifications.Infrastructure
dotnet ef database update

# Run Publisher API
cd src/Notifications.Publisher
dotnet run

# Run Consumer Worker (in another terminal)
cd src/Notifications.Consumer
dotnet run
```

### Trigger Events

Open Swagger UI: http://localhost:5000/swagger

**POST** `/api/events/order-placed`
```json
{
  "orderId": "11111111-1111-1111-1111-111111111111",
  "customerId": "22222222-2222-2222-2222-222222222222",
  "customerEmail": "customer@example.com",
  "customerName": "John Doe",
  "items": [
    { "productName": "Widget", "quantity": 2, "price": 9.99 }
  ],
  "totalAmount": 19.98,
  "currencyCode": "USD",
  "orderDate": "2024-01-15T10:30:00Z"
}
```

**POST** `/api/events/user-registered`
```json
{
  "userId": "33333333-3333-3333-3333-333333333333",
  "email": "user@example.com",
  "fullName": "Jane Smith",
  "registrationDate": "2024-01-15T10:30:00Z",
  "verificationToken": "abc123"
}
```

**POST** `/api/events/payment-failed`
```json
{
  "orderId": "44444444-4444-4444-4444-444444444444",
  "customerId": "55555555-5555-5555-5555-555555555555",
  "customerEmail": "customer@example.com",
  "failureReason": "Card declined",
  "attemptedAmount": 99.99,
  "failedAt": "2024-01-15T10:30:00Z"
}
```

### View Mock Notifications

Since `UseMockEmail=true` and `UseMockSms=true` by default, notifications are written to:

- `./output/emails/` - HTML email files
- `./output/sms/` - SMS text files
- `./output/push/` - Push notification text files

## Technology Stack

| Component | Technology |
|-----------|-----------|
| Framework | .NET 8 |
| Publisher | ASP.NET Core Web API |
| Consumer | .NET Worker Service |
| Messaging | Azure.Messaging.ServiceBus |
| Persistence | EF Core 8 + SQL Server |
| Resilience | Polly v8 |
| Logging | Serilog (structured) |
| Routing | MediatR |
| Validation | FluentValidation |
| Email | MailKit + RazorLight |
| SMS | Twilio SDK |

## Solution Structure

```
src/
  Notifications.Core/          # Events, Entities, Interfaces
  Notifications.Infrastructure/# Service Bus, EF Core, Senders
  Notifications.Publisher/     # Web API
  Notifications.Consumer/      # Worker Service
  Notifications.Templates/       # Razor email templates
tests/
  Notifications.Publisher.Tests/
  Notifications.Consumer.Tests/
  Notifications.Infrastructure.Tests/
```

## License

MIT
