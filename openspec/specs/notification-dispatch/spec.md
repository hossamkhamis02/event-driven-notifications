## ADDED Requirements

### Requirement: Events are routed to correct notification handlers
The system SHALL route each event type to the appropriate notification handler(s).

#### Scenario: OrderPlacedEvent routes to email handler
- **WHEN** an OrderPlacedEvent is consumed
- **THEN** it SHALL be routed to the OrderPlacedEmailHandler

#### Scenario: UserRegisteredEvent routes to email and SMS handlers
- **WHEN** a UserRegisteredEvent is consumed
- **THEN** it SHALL be routed to both UserRegisteredEmailHandler and UserRegisteredSmsHandler

#### Scenario: PaymentFailedEvent routes to email and SMS handlers
- **WHEN** a PaymentFailedEvent is consumed
- **THEN** it SHALL be routed to both PaymentFailedEmailHandler and PaymentFailedSmsHandler

### Requirement: Notification handlers are decoupled
The system SHALL have no direct coupling between notification channel handlers.

#### Scenario: Email handler independent of SMS handler
- **WHEN** the email handler is modified
- **THEN** the SMS handler SHALL require no changes

#### Scenario: Add new channel without changing handlers
- **WHEN** a push notification handler is added
- **THEN** existing email and SMS handlers SHALL remain unchanged
