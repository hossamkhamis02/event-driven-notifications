## ADDED Requirements

### Requirement: Welcome email is sent on registration
The system SHALL send a welcome email when a UserRegisteredEvent is received.

#### Scenario: Email contains welcome message
- **WHEN** a UserRegisteredEvent is processed
- **THEN** an email SHALL be sent with a personalized welcome message

#### Scenario: Email contains verification link
- **WHEN** a UserRegisteredEvent is processed
- **THEN** the email SHALL include a verification link using the VerificationToken

#### Scenario: Email addresses the user by name
- **WHEN** a UserRegisteredEvent with FullName is processed
- **THEN** the email greeting SHALL use the customer's full name

### Requirement: Welcome SMS is sent on registration
The system SHALL send a welcome SMS when a UserRegisteredEvent is received.

#### Scenario: SMS contains welcome message
- **WHEN** a UserRegisteredEvent is processed
- **THEN** an SMS SHALL be sent with a welcome message

#### Scenario: SMS contains verification link
- **WHEN** a UserRegisteredEvent is processed
- **THEN** the SMS SHALL include a shortened verification link
