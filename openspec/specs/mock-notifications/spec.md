## ADDED Requirements

### Requirement: Mock email sender logs to file
The system SHALL provide a mock email sender that writes emails to local files.

#### Scenario: Mock email writes HTML file
- **WHEN** an email is sent via MockEmailSender
- **THEN** a file SHALL be created in ./output/emails/ with the rendered HTML

#### Scenario: File naming includes recipient and subject
- **WHEN** a mock email is sent
- **THEN** the filename SHALL include recipient email and subject for identification

### Requirement: Mock SMS sender logs to file
The system SHALL provide a mock SMS sender that writes SMS content to local files.

#### Scenario: Mock SMS writes text file
- **WHEN** an SMS is sent via MockSmsSender
- **THEN** a file SHALL be created in ./output/sms/ with the message content

### Requirement: Mock push sender logs to file
The system SHALL provide a mock push sender that writes push notifications to local files.

#### Scenario: Mock push writes text file
- **WHEN** a push notification is sent via MockPushSender
- **THEN** a file SHALL be created in ./output/push/ with the notification content

### Requirement: Mock services are configurable
The system SHALL enable mock services via configuration.

#### Scenario: Mock email enabled by default in development
- **WHEN** running in Development environment
- **THEN** UseMockEmail SHALL default to true

#### Scenario: Mock SMS enabled by default in development
- **WHEN** running in Development environment
- **THEN** UseMockSms SHALL default to true
