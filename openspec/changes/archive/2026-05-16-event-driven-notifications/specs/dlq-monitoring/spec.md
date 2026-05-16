## ADDED Requirements

### Requirement: DLQ messages are monitored
The system SHALL monitor Dead Letter Queue counts periodically.

#### Scenario: Background task logs DLQ count
- **WHEN** the Consumer Worker is running
- **THEN** a background task SHALL log the DLQ message count every 5 minutes

#### Scenario: DLQ count includes all subscriptions
- **WHEN** DLQ count is logged
- **THEN** it SHALL include counts from all three subscriptions (order, user, payment)

### Requirement: Failed messages are persisted
The system SHALL save failed messages to the FailedMessages table.

#### Scenario: DLQ message saved to database
- **WHEN** a message reaches the Dead Letter Queue
- **THEN** it SHALL be persisted to FailedMessages with event details and failure reason

#### Scenario: Failed message includes retry count
- **WHEN** a failed message is saved
- **THEN** it SHALL include the number of delivery attempts

#### Scenario: Failed messages track resolution status
- **WHEN** a failed message is persisted
- **THEN** it SHALL have IsResolved defaulting to false
