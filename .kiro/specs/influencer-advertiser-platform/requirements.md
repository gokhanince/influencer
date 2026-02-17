# Requirements Document: Influencer-Advertiser Platform

## Introduction

The Influencer-Advertiser Platform is a secure marketplace that connects companies (advertisers) with social media influencers to manage campaigns, content sharing, payments, and reporting. The platform implements a mandatory escrow system where all payments are held by the platform until content is approved by the company, ensuring trust and accountability for both parties. The MVP focuses on Instagram campaigns with Reels and Stories, manual content approval, fixed-price packages, and IBAN payments.

## Glossary

- **Company (Advertiser)**: An organization that creates campaigns and pays influencers to promote their products/services
- **Influencer (Creator)**: A social media personality who applies to campaigns and creates promotional content
- **Admin**: Platform administrator who manages disputes, releases payments, and enforces platform rules
- **Campaign**: A marketing initiative created by a company with specific budget, timeline, and content requirements
- **Escrow Account**: A secure account holding company funds until content is approved
- **Content Submission**: An influencer's proof of content creation (post URL + screenshot)
- **Approval Status**: The state of content review (Pending, Approved, Rejected)
- **Platform Commission**: The percentage fee charged by the platform (15% of total budget)
- **Tax/Processing Fee**: Additional fee for payment processing (5% of total budget)
- **Influencer Pool**: The remaining budget available for influencer payments after deductions
- **Engagement Rate**: The percentage of followers who interact with content (likes + comments / followers)
- **Fake Follower Signal**: Indicators suggesting an account has purchased followers (low engagement, suspicious growth)
- **IBAN**: International Bank Account Number for payment transfers
- **Content Validation**: Automated or manual verification that content meets campaign requirements

## Requirements

### Requirement 1: User Registration and Authentication

**User Story:** As a user (company, influencer, or admin), I want to register and authenticate securely, so that I can access the platform with my credentials.

#### Acceptance Criteria

1. WHEN a user submits registration with email, password, and role (Company/Influencer), THE System SHALL create a new user account with UUID, hashed password, and timestamp
2. WHEN a user attempts to register with an existing email, THE System SHALL reject the registration and return an error message
3. WHEN a user logs in with correct email and password, THE System SHALL authenticate the user and return a session token
4. WHEN a user logs in with incorrect credentials, THE System SHALL reject the login and return an error message
5. WHEN a user logs out, THE System SHALL invalidate the session token and clear authentication state

### Requirement 2: Company Profile Management

**User Story:** As a company, I want to create and manage my profile, so that I can set up my organization details and track my account balance.

#### Acceptance Criteria

1. WHEN a company user completes registration, THE System SHALL create a CompanyProfile with company name, sector, city, and initial balance of 0
2. WHEN a company updates their profile information, THE System SHALL persist the changes and maintain audit trail
3. WHEN a company views their profile, THE System SHALL display company name, sector, city, and current account balance
4. WHEN a company deposits funds, THE System SHALL add the amount to their balance and log the transaction

### Requirement 3: Influencer Profile Management

**User Story:** As an influencer, I want to create and manage my profile, so that companies can evaluate my reach and engagement metrics.

#### Acceptance Criteria

1. WHEN an influencer completes registration, THE System SHALL create an InfluencerProfile with platform (Instagram), username, follower count, average views, engagement rate, city, and niche
2. WHEN an influencer updates their profile metrics, THE System SHALL recalculate their influencer score based on follower/view ratio, engagement rate, and fake follower signals
3. WHEN an influencer views their profile, THE System SHALL display all profile information including their current score
4. WHEN an influencer's profile is flagged as having fake followers, THE System SHALL mark the account as blacklisted and prevent campaign participation

### Requirement 4: Campaign Creation and Configuration

**User Story:** As a company, I want to create campaigns with specific requirements and budget allocation, so that I can find suitable influencers and manage my marketing spend.

#### Acceptance Criteria

1. WHEN a company creates a campaign, THE System SHALL accept campaign name, platform (Instagram), target city, sector/niche, total budget, campaign type (Fixed package), content type (Reels/Story), posting date range, mandatory tags, and caption template
2. WHEN a campaign is created with total budget, THE System SHALL calculate platform commission (15%), tax/processing fee (5%), and influencer pool (remaining amount)
3. WHEN a campaign is created, THE System SHALL initialize an EscrowAccount with locked amount equal to total budget and status "Active"
4. WHEN a company deposits funds for a campaign, THE System SHALL lock the funds in the escrow account and set campaign status to "Active"
5. WHEN a campaign reaches its end date, THE System SHALL automatically set campaign status to "Closed"

### Requirement 5: Campaign Rules and Constraints

**User Story:** As a company, I want to set specific rules for my campaign, so that only qualified influencers can apply and content meets my requirements.

#### Acceptance Criteria

1. WHEN a campaign is created, THE System SHALL store CampaignRules including minimum follower count, city filter, content type, mandatory tags, and caption template
2. WHEN an influencer applies to a campaign, THE System SHALL validate that the influencer meets minimum follower requirements and city filter
3. WHEN content is submitted, THE System SHALL validate that mandatory tags are present, brand is mentioned, posting date is within range, and content type matches requirements
4. WHEN validation fails, THE System SHALL reject the content submission and provide specific error messages

### Requirement 6: Influencer Scoring and Matching

**User Story:** As the platform, I want to score influencers and match them with suitable campaigns, so that companies get quality influencers and influencers get relevant opportunities.

#### Acceptance Criteria

1. WHEN an influencer profile is created or updated, THE System SHALL calculate influencer score based on follower/view ratio, engagement rate, and fake follower detection signals
2. WHEN a campaign is created, THE System SHALL identify matching influencers based on niche, city, budget, and minimum score threshold
3. WHEN matching influencers are identified, THE System SHALL rank them by score and present them to the company for selection
4. WHEN an influencer is auto-assigned to a campaign, THE System SHALL notify the influencer and set application status to "Auto-assigned"

### Requirement 7: Campaign Application and Selection

**User Story:** As an influencer, I want to apply to campaigns with my offered price, so that I can participate in marketing opportunities that match my value.

#### Acceptance Criteria

1. WHEN an influencer views available campaigns, THE System SHALL display campaigns matching their niche, city, and follower requirements
2. WHEN an influencer applies to a campaign, THE System SHALL create a CampaignApplication with offered price and status "Pending"
3. WHEN a company reviews applications, THE System SHALL display all applicants with their profiles, scores, and offered prices
4. WHEN a company selects an influencer, THE System SHALL set application status to "Approved" and notify the influencer
5. WHEN a company rejects an influencer, THE System SHALL set application status to "Rejected" and notify the influencer

### Requirement 8: Content Submission and Proof

**User Story:** As an influencer, I want to submit content proof (URL and screenshot), so that I can demonstrate I completed the campaign requirements.

#### Acceptance Criteria

1. WHEN an influencer submits content, THE System SHALL accept post URL and screenshot URL as proof
2. WHEN content is submitted, THE System SHALL create a ContentSubmission record with submission timestamp and approval status "Pending"
3. WHEN content is submitted, THE System SHALL validate that the post URL is valid and screenshot is accessible
4. WHEN content submission is invalid, THE System SHALL reject it and request resubmission
5. WHEN content is submitted, THE System SHALL trigger content validation to check mandatory tags, brand mention, posting date, and content type

### Requirement 9: Content Approval Workflow

**User Story:** As a company, I want to review and approve influencer content, so that I can ensure quality and compliance before payment is released.

#### Acceptance Criteria

1. WHEN content is submitted, THE System SHALL notify the company and present the content for review
2. WHEN a company reviews content, THE System SHALL display post URL, screenshot, submission timestamp, and validation results
3. WHEN a company approves content, THE System SHALL set approval status to "Approved" and trigger payment release
4. WHEN a company rejects content, THE System SHALL set approval status to "Rejected" and notify the influencer to resubmit
5. WHEN content is rejected, THE System SHALL preserve the influencer's ability to resubmit corrected content

### Requirement 10: Escrow Payment System

**User Story:** As the platform, I want to manage escrow accounts and ensure payments are only released after content approval, so that both parties are protected.

#### Acceptance Criteria

1. WHEN a campaign is created with budget, THE System SHALL create an EscrowAccount with locked amount equal to total budget
2. WHEN content is approved, THE System SHALL calculate the influencer payment amount based on offered price
3. WHEN payment is calculated, THE System SHALL deduct the amount from the escrow locked amount and add to released amount
4. WHEN payment is released, THE System SHALL create a Payment record with influencer ID, amount, status "Pending", and timestamp
5. WHEN a payment is processed, THE System SHALL transfer funds to the influencer's IBAN and set payment status to "Completed"
6. WHEN a campaign ends, THE System SHALL return any remaining locked funds to the company

### Requirement 11: Payment Processing and IBAN Transfer

**User Story:** As an influencer, I want to receive payments via IBAN transfer, so that I can access my earnings securely.

#### Acceptance Criteria

1. WHEN an influencer updates their payment information, THE System SHALL store their IBAN securely
2. WHEN a payment is released from escrow, THE System SHALL initiate an IBAN transfer to the influencer's bank account
3. WHEN an IBAN transfer is initiated, THE System SHALL log the transaction with timestamp, amount, and status
4. WHEN an IBAN transfer completes, THE System SHALL update payment status to "Completed" and notify the influencer
5. WHEN an IBAN transfer fails, THE System SHALL set payment status to "Failed" and notify the admin for manual intervention

### Requirement 12: Reporting and Analytics

**User Story:** As a company, I want to view campaign performance metrics, so that I can measure ROI and campaign effectiveness.

#### Acceptance Criteria

1. WHEN a campaign is completed, THE System SHALL calculate per-influencer metrics including views, likes, comments, engagement rate, and total reach
2. WHEN a company views campaign reports, THE System SHALL display budget spent, remaining budget, influencer count, and ROI estimate
3. WHEN a company requests a report, THE System SHALL generate a PDF with all metrics and campaign summary
4. WHEN a report is generated, THE System SHALL display the report in the company panel and provide download option

### Requirement 13: Admin Panel and Dispute Resolution

**User Story:** As an admin, I want to manage campaigns, resolve disputes, and release payments manually, so that I can ensure platform integrity and handle edge cases.

#### Acceptance Criteria

1. WHEN an admin accesses the admin panel, THE System SHALL display all campaigns, users, payments, and disputes
2. WHEN a dispute is reported, THE System SHALL create a dispute record and notify the admin
3. WHEN an admin reviews a dispute, THE System SHALL display all relevant content, communications, and transaction history
4. WHEN an admin resolves a dispute, THE System SHALL manually release payment or refund as appropriate
5. WHEN an admin bans a user, THE System SHALL set user status to "Banned" and prevent all platform access

### Requirement 14: Communication Restrictions and Security

**User Story:** As the platform, I want to prevent external communication between companies and influencers, so that all interactions are logged and disputes can be resolved.

#### Acceptance Criteria

1. WHEN a company or influencer attempts to communicate outside the platform, THE System SHALL block the communication and display a warning
2. WHEN a company or influencer communicates through the platform, THE System SHALL log all messages with timestamp and content
3. WHEN a user is flagged for suspicious activity, THE System SHALL alert the admin for review
4. WHEN a user violates platform rules, THE System SHALL log the violation and take appropriate action

### Requirement 15: Transaction Logging and Audit Trail

**User Story:** As the platform, I want to maintain complete audit trails of all transactions, so that disputes can be resolved and compliance requirements are met.

#### Acceptance Criteria

1. WHEN any transaction occurs (deposit, payment, approval, rejection), THE System SHALL create an audit log entry with timestamp, user ID, action, and details
2. WHEN an admin reviews transaction history, THE System SHALL display all audit logs in chronological order with full details
3. WHEN a dispute occurs, THE System SHALL provide complete transaction history for investigation
4. WHEN a user requests their transaction history, THE System SHALL display all their transactions with timestamps and amounts

