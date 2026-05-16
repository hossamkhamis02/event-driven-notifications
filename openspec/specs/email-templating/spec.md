## ADDED Requirements

### Requirement: Email templates use RazorLight rendering
The system SHALL render email templates using RazorLight without MVC dependency.

#### Scenario: Order confirmation template renders
- **WHEN** the order-confirmation template is rendered with order data
- **THEN** it SHALL produce valid HTML with embedded CSS

#### Scenario: Welcome template renders
- **WHEN** the welcome template is rendered with user data
- **THEN** it SHALL produce valid HTML with a verification button

#### Scenario: Payment failed template renders
- **WHEN** the payment-failed template is rendered with failure data
- **THEN** it SHALL produce valid HTML with a retry button

### Requirement: Templates are responsive and email-safe
The system SHALL use inline CSS for email client compatibility.

#### Scenario: Templates use inline styles
- **WHEN** any email template is generated
- **THEN** CSS styles SHALL be inline (not external stylesheets)

#### Scenario: Templates render correctly in clients
- **WHEN** email HTML is viewed
- **THEN** it SHALL display properly in common email clients (Gmail, Outlook, Apple Mail)
