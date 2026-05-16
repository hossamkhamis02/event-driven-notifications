## ADDED Requirements

### Requirement: Notification attempts are logged
The system SHALL record every notification attempt in NotificationLogs.

#### Scenario: Successful notification logged
- **WHEN** a notification is successfully dispatched
- **THEN** a log entry SHALL be created with status "Sent"

#### Scenario: Failed notification logged
- **WHEN** a notification dispatch fails
- **THEN** a log entry SHALL be created with status "Failed" and error message

#### Scenario: Log includes event metadata
- **WHEN** a notification log is created
- **THEN** it SHALL include EventId, EventType, and channel (Email/SMS/Push)

### Requirement: Publisher API exposes notification history
The Publisher API SHALL provide a paginated endpoint to query notification logs.

#### Scenario: GET history returns paginated results
- **WHEN** GET /api/events/history is called with page parameters
- **THEN** it SHALL return paginated NotificationLog entries

#### Scenario: History ordered by sent time
- **WHEN** notification history is retrieved
- **THEN** results SHALL be ordered by SentAt descending

### Requirement: Consumer writes logs after dispatch
The Consumer SHALL write to NotificationLogs after attempting notification dispatch.

#### Scenario: Log written after email dispatch
- **WHEN** an email handler completes (success or failure)
- **THEN** a NotificationLog SHALL be written within 1 second

#### Scenario: Log written after SMS dispatch
- **WHEN** an SMS handler completes (success or failure)
- **THEN** a NotificationLog SHALL be written within 1 second
