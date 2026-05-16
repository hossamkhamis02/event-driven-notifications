## ADDED Requirements

### Requirement: Payment failure email is sent
The system SHALL send a payment failure email when a PaymentFailedEvent is received.

#### Scenario: Email contains failure details
- **WHEN** a PaymentFailedEvent is processed
- **THEN** an email SHALL be sent explaining the payment failure reason

#### Scenario: Email contains retry link
- **WHEN** a PaymentFailedEvent is processed
- **THEN** the email SHALL include a call-to-action button to retry payment

#### Scenario: Email includes amount
- **WHEN** a PaymentFailedEvent with AttemptedAmount is processed
- **THEN** the email SHALL display the attempted amount

### Requirement: Payment failure SMS is sent
The system SHALL send a payment failure SMS when a PaymentFailedEvent is received.

#### Scenario: SMS contains failure message
- **WHEN** a PaymentFailedEvent is processed
- **THEN** an SMS SHALL be sent with a brief failure notification

#### Scenario: SMS requests payment method update
- **WHEN** a PaymentFailedEvent is processed
- **THEN** the SMS SHALL instruct the user to update their payment method
