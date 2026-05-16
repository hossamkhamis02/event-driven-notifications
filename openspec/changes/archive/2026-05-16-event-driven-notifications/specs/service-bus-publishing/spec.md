## ADDED Requirements

### Requirement: Events are published to Azure Service Bus topic
The system SHALL publish events to a configured Azure Service Bus topic.

#### Scenario: Publish OrderPlacedEvent
- **WHEN** a valid OrderPlacedEvent is received by the Publisher API
- **THEN** the event SHALL be serialized to JSON and sent to the Service Bus topic

#### Scenario: Publish UserRegisteredEvent
- **WHEN** a valid UserRegisteredEvent is received by the Publisher API
- **THEN** the event SHALL be serialized to JSON and sent to the Service Bus topic

#### Scenario: Publish PaymentFailedEvent
- **WHEN** a valid PaymentFailedEvent is received by the Publisher API
- **THEN** the event SHALL be serialized to JSON and sent to the Service Bus topic

### Requirement: Message metadata is added to every event
The system SHALL add standard metadata to every Service Bus message as ApplicationProperties.

#### Scenario: Metadata includes EventId
- **WHEN** any event is published
- **THEN** the message SHALL contain an EventId (GUID) in ApplicationProperties

#### Scenario: Metadata includes EventType
- **WHEN** any event is published
- **THEN** the message SHALL contain the event type name in ApplicationProperties

#### Scenario: Metadata includes PublishedAt
- **WHEN** any event is published
- **THEN** the message SHALL contain the UTC timestamp in ApplicationProperties

#### Scenario: Metadata includes CorrelationId
- **WHEN** any event is published with a CorrelationId
- **THEN** the message SHALL propagate that CorrelationId in ApplicationProperties

### Requirement: Publish endpoint returns 202 Accepted
The Publisher API SHALL return 202 Accepted with the EventId.

#### Scenario: Successful publish
- **WHEN** an event is successfully queued for publishing
- **THEN** the API SHALL return HTTP 202 with the generated EventId in the response body

### Requirement: Polly retry policy handles transient failures
The system SHALL retry publishing on transient Service Bus failures.

#### Scenario: Retry on transient failure
- **WHEN** Service Bus returns a transient error
- **THEN** the system SHALL retry up to 3 times with exponential backoff and jitter

#### Scenario: Failure after max retries
- **WHEN** Service Bus fails after 3 retry attempts
- **THEN** the system SHALL log the error and return HTTP 500
