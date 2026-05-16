## ADDED Requirements

### Requirement: Consumer registers processors per subscription
The system SHALL register one ServiceBusProcessor per subscription.

#### Scenario: Order subscription processor
- **WHEN** the Consumer Worker starts
- **THEN** it SHALL register a processor for the order-placed subscription

#### Scenario: User subscription processor
- **WHEN** the Consumer Worker starts
- **THEN** it SHALL register a processor for the user-registered subscription

#### Scenario: Payment subscription processor
- **WHEN** the Consumer Worker starts
- **THEN** it SHALL register a processor for the payment-failed subscription

### Requirement: Messages are deserialized and dispatched
The system SHALL deserialize messages and dispatch them via MediatR.

#### Scenario: Deserialize OrderPlacedEvent
- **WHEN** a message is received on the order-placed subscription
- **THEN** it SHALL be deserialized to OrderPlacedEvent and published via MediatR

#### Scenario: Deserialize UserRegisteredEvent
- **WHEN** a message is received on the user-registered subscription
- **THEN** it SHALL be deserialized to UserRegisteredEvent and published via MediatR

#### Scenario: Deserialize PaymentFailedEvent
- **WHEN** a message is received on the payment-failed subscription
- **THEN** it SHALL be deserialized to PaymentFailedEvent and published via MediatR

### Requirement: Successful messages are completed
The system SHALL Complete() messages after successful dispatch.

#### Scenario: Complete on success
- **WHEN** a message is successfully dispatched to MediatR
- **THEN** the Service Bus message SHALL be marked as completed

### Requirement: Failed messages are abandoned for retry
The system SHALL Abandon() messages on dispatch failure to trigger Service Bus retry.

#### Scenario: Abandon on failure
- **WHEN** dispatch to MediatR fails
- **THEN** the Service Bus message SHALL be abandoned

#### Scenario: Log on failure
- **WHEN** a message dispatch fails
- **THEN** the error SHALL be logged with correlation ID and event details
