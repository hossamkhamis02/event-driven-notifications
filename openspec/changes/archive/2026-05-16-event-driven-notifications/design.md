## Context

This is a greenfield project to build a production-quality event-driven notification system demonstrating modern .NET 8 async messaging patterns. The system serves as a professional portfolio piece showcasing enterprise-grade architecture decisions.

**Current State**: No existing codebase — starting from scratch.
**Constraints**:
- Must run locally without real Azure credentials (use emulator/mock services)
- Must demonstrate clean architecture with full testability
- Must show correlation ID propagation across distributed boundaries
- Must include realistic e-commerce notification scenarios

**Stakeholders**: Hiring managers, technical reviewers, potential team members evaluating architectural skills.

## Goals / Non-Goals

**Goals:**
- Demonstrate clean separation between event publishing and notification dispatch
- Show production-ready patterns: Polly resilience, structured logging, dependency inversion
- Provide runnable local environment with Docker Compose
- Include comprehensive test coverage demonstrating TDD approach
- Showcase Azure Service Bus topic/subscription filtering

**Non-Goals:**
- Real third-party integrations (Twilio, SendGrid) in default configuration — mocks are fine
- User interface or admin dashboard
- Multi-tenancy or multi-region deployment
- Complex authentication/authorization beyond basic API key

## Decisions

### Architecture: Clean Architecture + Microservices Communication Pattern
- **Decision**: Use Clean Architecture layers (Core, Infrastructure, Application concerns separated)
- **Rationale**: Demonstrates understanding of enterprise patterns. Core has zero dependencies. Infrastructure implements interfaces defined in Core.
- **Alternative**: N-Tier architecture — rejected because Clean Architecture better showcases modern .NET practices

### Messaging: Azure Service Bus Topics + Subscriptions
- **Decision**: Use Service Bus Topic with filtered subscriptions rather than queues
- **Rationale**: Topics enable multiple consumers with filtering (one subscription per event type). More realistic for enterprise microservices.
- **Alternative**: RabbitMQ — rejected because Azure Service Bus is more common in enterprise .NET environments

### Email Templating: RazorLight (not MVC Razor)
- **Decision**: Use RazorLight for standalone template rendering without ASP.NET MVC dependency
- **Rationale**: Consumer is a Worker Service, not a web app. RazorLight works in any .NET host.
- **Alternative**: String interpolation or Handlebars — rejected because Razor provides full HTML/CSS flexibility and is familiar to .NET developers

### Local Development: Mock Services + File Output
- **Decision**: Implement mock email/SMS/push senders that write to local files
- **Rationale**: Enables full system testing without credentials. Output files serve as demonstration artifacts.
- **Alternative**: Real SMTP/Twilio with test credentials — rejected due to credential management complexity and cost

### Resilience: Polly v8 Named Resilience Pipelines
- **Decision**: Use Polly v8 `AddResiliencePipeline()` with named policies
- **Rationale**: Latest Polly API, integrates cleanly with DI, supports both retry and circuit breaker
- **Alternative**: Polly v7 syntax — rejected because v8 is the modern approach

### Data Access: EF Core 8 Code-First
- **Decision**: Shared EF Core DbContext between Publisher (read logs) and Consumer (write logs)
- **Rationale**: Demonstrates realistic shared database access pattern. NotificationLogs table is read by Publisher API and written by Consumer.
- **Alternative**: Separate databases — rejected because it adds unnecessary complexity for a portfolio project

## Risks / Trade-offs

- **[Risk]** Shared database couples Publisher and Consumer at data layer → **Mitigation**: They share only the Core contracts and DbContext interface. Could be split later.
- **[Risk]** Service Bus emulator availability → **Mitigation**: Docker Compose includes emulator; fallback to mock in-memory bus for unit tests
- **[Risk]** RazorLight dependency on .NET 8 runtime compatibility → **Mitigation**: Use latest stable version; test during CI
- **[Trade-off]** Mock services don't validate real provider behavior → **Mitigation**: Include integration test skeletons that demonstrate where real providers would plug in

## Migration Plan

Not applicable — greenfield project. Deployment is `docker-compose up`.

## Open Questions

- Should we add OpenTelemetry tracing in addition to correlation IDs? (Nice-to-have, not critical)
- Should the Publisher API include rate limiting? (Good practice but may be out of scope)
