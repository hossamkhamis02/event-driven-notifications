## ADDED Requirements

### Requirement: Order confirmation email is sent
The system SHALL send an order confirmation email when an OrderPlacedEvent is received.

#### Scenario: Email contains order details
- **WHEN** an OrderPlacedEvent is processed
- **THEN** an email SHALL be sent to the customer's email address with order summary

#### Scenario: Email includes itemized table
- **WHEN** an OrderPlacedEvent with multiple items is processed
- **THEN** the email SHALL contain a table with product names, quantities, and prices

#### Scenario: Email includes order total
- **WHEN** an OrderPlacedEvent is processed
- **THEN** the email SHALL display the total amount and currency code

### Requirement: No SMS is sent for orders
The system SHALL NOT send SMS for OrderPlacedEvent.

#### Scenario: Order event does not trigger SMS
- **WHEN** an OrderPlacedEvent is processed
- **THEN** no SMS handler SHALL be invoked
