## 1. Solution Setup & Core

- [x] 1.1 Create .NET 8 solution file and folder structure (src/, tests/)
- [x] 1.2 Create Notifications.Core project with event record types (OrderPlacedEvent, UserRegisteredEvent, PaymentFailedEvent)
- [x] 1.3 Define shared interfaces in Core (IEmailSender, ISmsSender, IPushSender, IServiceBusPublisher, INotificationLogRepository)
- [x] 1.4 Create entity classes (NotificationLog, FailedMessage) in Core
- [x] 1.5 Add Azure.Messaging.ServiceBus NuGet package reference
- [x] 1.6 Add MediatR, FluentValidation, Serilog, Polly package references to appropriate projects

## 2. Infrastructure Layer

- [x] 2.1 Create Notifications.Infrastructure project with EF Core DbContext and entity configurations
- [x] 2.2 Implement NotificationLogRepository with AddAsync and GetPagedAsync methods
- [x] 2.3 Implement ServiceBusPublisher with metadata injection (EventId, EventType, PublishedAt, CorrelationId)
- [x] 2.4 Configure Polly v8 resilience pipeline for Service Bus publish (3 retries, exponential backoff + jitter)
- [x] 2.5 Implement SmtpEmailSender using MailKit with RazorLight template rendering
- [x] 2.6 Implement MockEmailSender that writes rendered HTML to ./output/emails/
- [x] 2.7 Implement TwilioSmsSender (skeleton with real SDK references)
- [x] 2.8 Implement MockSmsSender that writes SMS content to ./output/sms/
- [x] 2.9 Implement MockPushSender that writes push content to ./output/push/
- [x] 2.10 Add Polly retry configuration for email/SMS dispatch (2 retries, 1s delay)
- [x] 2.11 Configure DI registrations with mock/real sender selection based on appsettings

## 3. Publisher API

- [x] 3.1 Create Notifications.Publisher ASP.NET Core 8 Web API project
- [x] 3.2 Configure Serilog structured logging with correlation ID enrichment
- [x] 3.3 Implement FluentValidation validators for all event DTOs
- [x] 3.4 Create EventsController with POST endpoints: /api/events/order-placed, /api/events/user-registered, /api/events/payment-failed
- [x] 3.5 Implement GET /api/events/history endpoint with pagination
- [x] 3.6 Add Swagger/OpenAPI configuration with operation summaries
- [x] 3.7 Configure Polly resilience pipeline in Publisher DI
- [x] 3.8 Add global exception handling middleware with ProblemDetails
- [x] 3.9 Configure appsettings.Development.json with local Service Bus emulator connection string

## 4. Consumer Worker

- [x] 4.1 Create Notifications.Consumer .NET 8 Worker Service project
- [x] 4.2 Configure Serilog with correlation ID extraction from Service Bus message properties
- [x] 4.3 Implement ServiceBusConsumerBackgroundService that registers 3 processors (one per subscription)
- [x] 4.4 Implement message deserialization and MediatR publishing per subscription
- [x] 4.5 Add message completion on success and abandonment on failure
- [x] 4.6 Implement DLQ monitoring background task (logs count every 5 minutes)
- [x] 4.7 Implement failed message persistence to FailedMessages table
- [x] 4.8 Configure appsettings.Development.json with local Service Bus emulator connection string

## 5. Notification Handlers (MediatR)

- [x] 5.1 Implement OrderPlacedEmailHandler with order summary Razor template rendering
- [x] 5.2 Implement UserRegisteredEmailHandler with welcome email and verification link
- [x] 5.3 Implement UserRegisteredSmsHandler with welcome SMS
- [x] 5.4 Implement PaymentFailedEmailHandler with failure details and retry link
- [x] 5.5 Implement PaymentFailedSmsHandler with payment failure SMS
- [x] 5.6 Wire all handlers to INotificationLogRepository for audit logging
- [x] 5.7 Ensure each handler catches exceptions and logs before re-throwing for Polly retry

## 6. Email Templates

- [x] 6.1 Create order-confirmation.cshtml with responsive HTML table for items, total, and inline CSS
- [x] 6.2 Create welcome.cshtml with personalized greeting, verification button, and inline CSS
- [x] 6.3 Create payment-failed.cshtml with failure reason display, retry CTA button, and inline CSS
- [x] 6.4 Configure RazorLight template resolution in SmtpEmailSender
- [x] 6.5 Add template precompilation or caching for performance

## 7. Testing

- [x] 7.1 Create Notifications.Publisher.Tests with ServiceBusPublisher unit tests (metadata validation)
- [x] 7.2 Create unit tests for FluentValidation validators
- [x] 7.3 Create Notifications.Consumer.Tests with MediatR notification router tests
- [x] 7.4 Create Notifications.Infrastructure.Tests with email template rendering tests for each template
- [x] 7.5 Create integration test skeleton: full flow from Publisher API → MockEmailSender + MockSmsSender
- [x] 7.6 Add test project references and xUnit/Moq/FakeItEasy dependencies

## 8. Docker & Local Development

- [x] 8.1 Create docker-compose.yml with SQL Server, Azurite, Publisher API, and Consumer Worker services
- [x] 8.2 Configure Service Bus emulator connection string pointing to Azurite
- [x] 8.3 Ensure ./output/ directory is volume-mapped for viewing mock notifications
- [x] 8.4 Create .env.example with placeholder Azure Service Bus connection string
- [x] 8.5 Create comprehensive README.md with architecture diagram (ASCII), run instructions, and Swagger usage
- [x] 8.6 Add .gitignore for .env, output/, bin/, obj/, and IDE files
- [x] 8.7 Configure EF Core migrations and ensure database is created on startup

## 9. Final Integration & Verification

- [x] 9.1 Verify Publisher API builds and runs locally with Swagger accessible
- [x] 9.2 Verify Consumer Worker starts all 3 processors without errors
- [x] 9.3 Trigger test events via Swagger and verify mock output files are generated
- [x] 9.4 Verify NotificationLogs table is populated after dispatch
- [x] 9.5 Verify correlation ID flows from Publisher through Service Bus to Consumer logs
- [x] 9.6 Run all unit tests and ensure they pass
- [x] 9.7 Verify nullable reference types are enabled across all projects
