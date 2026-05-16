## Why

Modern distributed systems require a decoupled notification mechanism where services can publish events without knowing who handles them. This project demonstrates a production-quality event-driven notification system using Azure Service Bus — a pattern used by every enterprise microservices architecture. It showcases modern .NET 8 async messaging patterns for a professional portfolio.

## What Changes

- Create a complete .NET 8 solution with Publisher API and Consumer Worker services
- Implement Azure Service Bus integration with topic/subscription filtering
- Build notification dispatch system (Email/SMS/Push) with MediatR routing
- Add Razor email templating with responsive HTML designs
- Implement Polly v8 resilience patterns for transient failure handling
- Add structured logging with Serilog and correlation ID flow
- Create mock notification services for local development without real Azure/SMTP/Twilio dependencies
- Implement Dead Letter Queue (DLQ) monitoring and failed message persistence
- Add Docker Compose setup with SQL Server and local Service Bus emulator
- Provide comprehensive test coverage and documentation

## Capabilities

### New Capabilities

- `order-placed-notification`: Handle OrderPlacedEvent — send order confirmation email with itemized summary
- `user-registered-notification`: Handle UserRegisteredEvent — send welcome email with verification link and welcome SMS
- `payment-failed-notification`: Handle PaymentFailedEvent — send payment failure email and SMS with retry instructions
- `service-bus-publishing`: Publish typed events to Azure Service Bus topic with metadata and retry policies
- `service-bus-consumption`: Consume events from filtered subscriptions with multiple concurrent processors
- `notification-dispatch`: Route events to appropriate notification handlers (Email/SMS/Push) via MediatR
- `email-templating`: RazorLight-based HTML email templates (order confirmation, welcome, payment failed)
- `mock-notifications`: Local development mock services that log emails/SMS/push to files instead of sending
- `dlq-monitoring`: Monitor Dead Letter Queue counts and persist failed messages for analysis
- `notification-logging`: Track all notification attempts in SQL Server with status and error details

### Modified Capabilities

- None (this is a greenfield project)

## Impact

- **New Projects**: Notifications.Publisher (Web API), Notifications.Consumer (Worker), Notifications.Core, Notifications.Infrastructure, Notifications.Templates
- **New Tests**: Unit and integration test projects for Publisher, Consumer, and Infrastructure
- **Infrastructure**: Azure Service Bus topic with 3 subscriptions, SQL Server database
- **Dependencies**: Azure.Messaging.ServiceBus, RazorLight, MailKit, Polly, Serilog, MediatR, FluentValidation
- **Local Dev**: Docker Compose with SQL Server and Service Bus emulator; mock services enabled by default
