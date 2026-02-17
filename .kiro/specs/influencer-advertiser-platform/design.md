# Design Document: Influencer-Advertiser Platform

## Overview

The Influencer-Advertiser Platform is a web-based marketplace built with ASP.NET Core backend, PostgreSQL database, and Angular frontend. The system implements a secure escrow-based payment model where all company funds are held by the platform until content is approved, ensuring trust and preventing fraud. The MVP focuses on Instagram campaigns with Reels and Stories, manual content approval, fixed-price packages, and IBAN payments.

**Key Design Principles:**
- Escrow-first: All payments held by platform until approval
- Immutable audit trail: Every transaction logged for dispute resolution
- Role-based access control: Separate workflows for companies, influencers, and admins
- Validation-driven: Content validated before payment release
- Security-focused: No external communication, all interactions logged

## Architecture

### System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        Angular Frontend                          │
│  (Company Panel | Influencer Panel | Admin Panel)               │
└────────────────────────┬────────────────────────────────────────┘
                         │ HTTPS
┌────────────────────────▼────────────────────────────────────────┐
│                  ASP.NET Core Web API                            │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │ Controllers (Auth, Campaign, Content, Payment, Admin)    │  │
│  ├──────────────────────────────────────────────────────────┤  │
│  │ Services (Campaign, Escrow, Payment, Validation, Score)  │  │
│  ├──────────────────────────────────────────────────────────┤  │
│  │ Repositories (Data Access Layer)                         │  │
│  └──────────────────────────────────────────────────────────┘  │
└────────────────────────┬────────────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────────┐
│                    PostgreSQL Database                           │
│  (Users, Profiles, Campaigns, Escrow, Payments, Audit Logs)    │
└─────────────────────────────────────────────────────────────────┘
```

### Layered Architecture

**Presentation Layer (Angular)**
- Company Panel: Campaign creation, content approval, reporting
- Influencer Panel: Profile management, campaign browsing, content submission
- Admin Panel: Campaign management, dispute resolution, user management

**API Layer (ASP.NET Core)**
- RESTful endpoints for all operations
- JWT authentication and authorization
- Request validation and error handling
- CORS configuration for frontend communication

**Business Logic Layer**
- Campaign management service
- Escrow account management
- Payment processing service
- Content validation service
- Influencer scoring service
- Audit logging service

**Data Access Layer**
- Repository pattern for database operations
- Entity Framework Core for ORM
- Transaction management for atomic operations

**Database Layer (PostgreSQL)**
- Normalized schema with referential integrity
- Audit tables for transaction logging
- Indexes for performance optimization

## Components and Interfaces

### Core Components

#### 1. Authentication & Authorization Service
- User registration and login
- JWT token generation and validation
- Role-based access control (RBAC)
- Session management

#### 2. Campaign Management Service
- Campaign creation and configuration
- Campaign rule validation
- Campaign status lifecycle management
- Campaign retrieval and filtering

#### 3. Escrow Account Service
- Escrow account creation and initialization
- Fund locking and release logic
- Balance tracking and reconciliation
- Escrow status management

#### 4. Content Validation Service
- Mandatory tag detection
- Brand mention verification
- Posting date range validation
- Content type verification
- Validation result storage

#### 5. Payment Processing Service
- Payment calculation based on offered price
- IBAN transfer initiation
- Payment status tracking
- Payment failure handling and retry logic

#### 6. Influencer Scoring Service
- Score calculation based on metrics
- Fake follower detection
- Score updates on profile changes
- Blacklist management

#### 7. Audit Logging Service
- Transaction logging
- Audit trail generation
- Dispute history retrieval
- Compliance reporting

### API Endpoints

#### Authentication Endpoints
```
POST   /api/auth/register          - Register new user
POST   /api/auth/login             - User login
POST   /api/auth/logout            - User logout
POST   /api/auth/refresh-token     - Refresh JWT token
```

#### Company Endpoints
```
GET    /api/companies/profile      - Get company profile
PUT    /api/companies/profile      - Update company profile
POST   /api/companies/deposit      - Deposit funds
GET    /api/companies/balance      - Get account balance
POST   /api/campaigns              - Create campaign
GET    /api/campaigns              - List company campaigns
GET    /api/campaigns/{id}         - Get campaign details
PUT    /api/campaigns/{id}         - Update campaign
GET    /api/campaigns/{id}/applications - List applications
PUT    /api/campaigns/{id}/applications/{appId}/approve - Approve influencer
PUT    /api/campaigns/{id}/applications/{appId}/reject  - Reject influencer
GET    /api/campaigns/{id}/submissions - List content submissions
PUT    /api/campaigns/{id}/submissions/{subId}/approve  - Approve content
PUT    /api/campaigns/{id}/submissions/{subId}/reject   - Reject content
GET    /api/campaigns/{id}/reports - Get campaign report
```

#### Influencer Endpoints
```
GET    /api/influencers/profile    - Get influencer profile
PUT    /api/influencers/profile    - Update influencer profile
GET    /api/influencers/campaigns  - List available campaigns
POST   /api/campaigns/{id}/apply   - Apply to campaign
GET    /api/influencers/applications - List my applications
POST   /api/campaigns/{id}/submissions - Submit content
GET    /api/influencers/submissions - List my submissions
GET    /api/influencers/payments   - List my payments
```

#### Admin Endpoints
```
GET    /api/admin/campaigns        - List all campaigns
GET    /api/admin/users            - List all users
PUT    /api/admin/users/{id}/ban   - Ban user
GET    /api/admin/disputes         - List disputes
POST   /api/admin/disputes/{id}/resolve - Resolve dispute
GET    /api/admin/payments         - List all payments
PUT    /api/admin/payments/{id}/release - Manually release payment
GET    /api/admin/audit-logs       - Get audit logs
```

## Data Models

### User Entity
```
User {
  Id: UUID (Primary Key)
  Email: string (Unique, Not Null)
  PasswordHash: string (Not Null)
  Role: enum (Company, Influencer, Admin)
  Status: enum (Active, Banned, Suspended)
  CreatedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### CompanyProfile Entity
```
CompanyProfile {
  Id: UUID (Primary Key)
  UserId: UUID (Foreign Key → User)
  CompanyName: string (Not Null)
  Sector: string (Not Null)
  City: string (Not Null)
  Balance: decimal (Not Null, Default: 0)
  CreatedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### InfluencerProfile Entity
```
InfluencerProfile {
  Id: UUID (Primary Key)
  UserId: UUID (Foreign Key → User)
  Platform: enum (Instagram)
  Username: string (Not Null)
  FollowerCount: int (Not Null)
  AvgViews: int (Not Null)
  EngagementRate: decimal (Not Null)
  City: string (Not Null)
  Niche: string (Not Null)
  Score: decimal (Not Null, Default: 0)
  IsBlacklisted: bool (Not Null, Default: false)
  CreatedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### Campaign Entity
```
Campaign {
  Id: UUID (Primary Key)
  CompanyId: UUID (Foreign Key → CompanyProfile)
  Title: string (Not Null)
  Platform: enum (Instagram)
  TargetCity: string (Not Null)
  Sector: string (Not Null)
  TotalBudget: decimal (Not Null)
  PlatformCommission: decimal (Not Null, Calculated: TotalBudget * 0.15)
  TaxProcessingFee: decimal (Not Null, Calculated: TotalBudget * 0.05)
  InfluencerPool: decimal (Not Null, Calculated: TotalBudget - Commission - Tax)
  CampaignType: enum (FixedPackage)
  ContentType: enum (Reels, Story)
  StartDate: DateTime (Not Null)
  EndDate: DateTime (Not Null)
  Status: enum (Draft, Active, Closed, Completed)
  CreatedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### CampaignRule Entity
```
CampaignRule {
  Id: UUID (Primary Key)
  CampaignId: UUID (Foreign Key → Campaign)
  MinFollowers: int (Not Null)
  CityFilter: string (Not Null)
  ContentType: enum (Reels, Story)
  MandatoryTags: string[] (JSON array)
  CaptionTemplate: string
  CreatedAt: DateTime (Not Null)
}
```

### CampaignApplication Entity
```
CampaignApplication {
  Id: UUID (Primary Key)
  CampaignId: UUID (Foreign Key → Campaign)
  InfluencerId: UUID (Foreign Key → InfluencerProfile)
  OfferedPrice: decimal (Not Null)
  Status: enum (Pending, Approved, Rejected, AutoAssigned)
  AppliedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### ContentSubmission Entity
```
ContentSubmission {
  Id: UUID (Primary Key)
  ApplicationId: UUID (Foreign Key → CampaignApplication)
  PostUrl: string (Not Null)
  ScreenshotUrl: string (Not Null)
  SubmittedAt: DateTime (Not Null)
  ApprovalStatus: enum (Pending, Approved, Rejected)
  ValidationResult: JSON (Contains validation details)
  ApprovedAt: DateTime
  RejectionReason: string
}
```

### EscrowAccount Entity
```
EscrowAccount {
  Id: UUID (Primary Key)
  CampaignId: UUID (Foreign Key → Campaign)
  LockedAmount: decimal (Not Null)
  ReleasedAmount: decimal (Not Null, Default: 0)
  Status: enum (Active, Closed, Reconciled)
  CreatedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### Payment Entity
```
Payment {
  Id: UUID (Primary Key)
  InfluencerId: UUID (Foreign Key → InfluencerProfile)
  ContentSubmissionId: UUID (Foreign Key → ContentSubmission)
  Amount: decimal (Not Null)
  Status: enum (Pending, Processing, Completed, Failed)
  IBAN: string (Encrypted)
  TransactionId: string
  PaidAt: DateTime
  CreatedAt: DateTime (Not Null)
  UpdatedAt: DateTime
}
```

### AuditLog Entity
```
AuditLog {
  Id: UUID (Primary Key)
  UserId: UUID (Foreign Key → User)
  Action: string (Not Null)
  EntityType: string (Not Null)
  EntityId: UUID
  OldValue: JSON
  NewValue: JSON
  Timestamp: DateTime (Not Null)
  IpAddress: string
}
```

## Correctness Properties

A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.

### Property 1: User Registration Creates Valid Account
*For any* valid registration data (email, password, role), creating a user account should result in a user record with UUID, hashed password, and creation timestamp.
**Validates: Requirements 1.1**

### Property 2: Duplicate Email Registration Rejected
*For any* existing email, attempting to register a new user with that email should be rejected and no new user created.
**Validates: Requirements 1.2**

### Property 3: Authentication Token Round Trip
*For any* registered user with correct credentials, logging in should return a valid token, and using that token should authenticate subsequent requests.
**Validates: Requirements 1.3**

### Property 4: Invalid Credentials Rejected
*For any* registered user, attempting to login with incorrect password should be rejected.
**Validates: Requirements 1.4**

### Property 5: Logout Invalidates Token
*For any* authenticated user, logging out should invalidate the session token and prevent further authenticated requests with that token.
**Validates: Requirements 1.5**

### Property 6: Company Profile Initial State
*For any* company user registration, a CompanyProfile should be created with initial balance of 0.
**Validates: Requirements 2.1**

### Property 7: Profile Updates Persist
*For any* profile update, the new values should be persisted and retrievable, and an audit log entry should be created.
**Validates: Requirements 2.2**

### Property 8: Profile Retrieval Contains All Fields
*For any* company profile, retrieving it should return all required fields (name, sector, city, balance).
**Validates: Requirements 2.3**

### Property 9: Deposit Increases Balance
*For any* company with initial balance B, depositing amount A should result in new balance B + A.
**Validates: Requirements 2.4**

### Property 10: Influencer Profile Creation
*For any* influencer registration, an InfluencerProfile should be created with all required fields (platform, username, followers, views, engagement, city, niche).
**Validates: Requirements 3.1**

### Property 11: Score Recalculation on Profile Update
*For any* influencer profile update with new metrics, the influencer score should be recalculated based on the new values.
**Validates: Requirements 3.2**

### Property 12: Blacklisted Influencer Cannot Apply
*For any* influencer marked as blacklisted, attempting to apply to a campaign should be rejected.
**Validates: Requirements 3.4**

### Property 13: Campaign Creation Stores All Fields
*For any* campaign creation with all required fields, the campaign should be stored with all fields retrievable.
**Validates: Requirements 4.1**

### Property 14: Budget Calculation Correctness
*For any* campaign with total budget B, platform commission should equal B * 0.15, tax should equal B * 0.05, and influencer pool should equal B - commission - tax.
**Validates: Requirements 4.2**

### Property 15: Escrow Account Initialization
*For any* campaign with total budget B, an EscrowAccount should be created with locked amount = B and status = "Active".
**Validates: Requirements 4.3**

### Property 16: Campaign Rules Storage
*For any* campaign with rules, the rules should be stored and retrievable with all fields intact.
**Validates: Requirements 5.1**

### Property 17: Influencer Qualification Validation
*For any* influencer applying to a campaign, if the influencer's follower count is below minimum or city doesn't match filter, the application should be rejected.
**Validates: Requirements 5.2**

### Property 18: Content Validation Checks All Criteria
*For any* content submission, validation should check for mandatory tags, brand mention, posting date range, and content type, and return validation results.
**Validates: Requirements 5.3, 8.5**

### Property 19: Invalid Content Rejected
*For any* content submission missing required elements, the submission should be rejected with specific error messages.
**Validates: Requirements 5.4**

### Property 20: Influencer Score Calculation
*For any* influencer profile with metrics (followers, views, engagement), the score should be calculated based on follower/view ratio, engagement rate, and fake follower signals.
**Validates: Requirements 6.1**

### Property 21: Campaign Matching Returns Qualified Influencers
*For any* campaign with matching criteria, the matching service should return only influencers matching niche, city, budget, and score threshold.
**Validates: Requirements 6.2**

### Property 22: Influencers Ranked by Score
*For any* set of matching influencers, they should be returned sorted by score in descending order.
**Validates: Requirements 6.3**

### Property 23: Campaign Application Creation
*For any* influencer applying to a campaign with offered price, a CampaignApplication should be created with status "Pending".
**Validates: Requirements 7.2**

### Property 24: Application Approval Updates Status
*For any* pending application, approving it should set status to "Approved".
**Validates: Requirements 7.4**

### Property 25: Application Rejection Updates Status
*For any* pending application, rejecting it should set status to "Rejected".
**Validates: Requirements 7.5**

### Property 26: Content Submission Record Creation
*For any* content submission with URLs, a ContentSubmission record should be created with status "Pending" and submission timestamp.
**Validates: Requirements 8.2**

### Property 27: Content Approval Triggers Payment
*For any* approved content submission, a Payment record should be created with status "Pending".
**Validates: Requirements 9.3**

### Property 28: Content Rejection Allows Resubmission
*For any* rejected content, the influencer should be able to submit new content for the same application.
**Validates: Requirements 9.5**

### Property 29: Escrow Fund Deduction on Payment
*For any* approved content with offered price P, the escrow locked amount should decrease by P and released amount should increase by P.
**Validates: Requirements 10.3**

### Property 30: Payment Record Creation
*For any* released payment, a Payment record should be created with influencer ID, amount, status "Pending", and timestamp.
**Validates: Requirements 10.4**

### Property 31: Campaign End Returns Remaining Funds
*For any* campaign with remaining locked funds in escrow, ending the campaign should return those funds to the company's balance.
**Validates: Requirements 10.6**

### Property 32: IBAN Storage
*For any* influencer updating payment information with IBAN, the IBAN should be stored securely (encrypted).
**Validates: Requirements 11.1**

### Property 33: Payment Processing Updates Status
*For any* payment with status "Pending", processing it should update status to "Completed".
**Validates: Requirements 11.4**

### Property 34: Payment Failure Handling
*For any* failed payment transfer, payment status should be set to "Failed" and admin should be notified.
**Validates: Requirements 11.5**

### Property 35: Audit Log Entry Creation
*For any* transaction (deposit, payment, approval, rejection), an AuditLog entry should be created with timestamp, user ID, action, and details.
**Validates: Requirements 15.1**

### Property 36: Audit Logs Chronological Order
*For any* set of audit logs, retrieving them should return them in chronological order (oldest first).
**Validates: Requirements 15.2**

### Property 37: User Banning Prevents Access
*For any* user with status "Banned", attempting to authenticate should be rejected.
**Validates: Requirements 13.5**

### Property 38: Message Logging
*For any* message sent through the platform, an audit log entry should be created with timestamp and content.
**Validates: Requirements 14.2**

## Error Handling

### Authentication Errors
- Invalid credentials: Return 401 Unauthorized with message "Invalid email or password"
- Token expired: Return 401 Unauthorized with message "Session expired, please login again"
- Banned user: Return 403 Forbidden with message "Your account has been banned"

### Validation Errors
- Duplicate email: Return 400 Bad Request with message "Email already registered"
- Invalid campaign data: Return 400 Bad Request with specific field errors
- Influencer not qualified: Return 400 Bad Request with message "You don't meet campaign requirements"
- Content validation failed: Return 400 Bad Request with specific validation errors

### Business Logic Errors
- Insufficient escrow funds: Return 400 Bad Request with message "Insufficient funds in escrow"
- Campaign not active: Return 400 Bad Request with message "Campaign is not active"
- Content already approved: Return 400 Bad Request with message "Content already approved"

### System Errors
- Database connection failure: Return 500 Internal Server Error with message "System error, please try again"
- IBAN transfer failure: Return 500 Internal Server Error, log error, notify admin
- Payment processing failure: Return 500 Internal Server Error, set payment status to "Failed"

## Testing Strategy

### Unit Testing Approach
- Test individual service methods with mocked dependencies
- Test validation logic with valid and invalid inputs
- Test error handling and edge cases
- Test business logic calculations (budget breakdown, score calculation)
- Focus on specific examples and error conditions

### Property-Based Testing Approach
- Test universal properties across randomized inputs
- Use property-based testing library (xUnit with custom generators for C#)
- Minimum 100 iterations per property test
- Each property test validates one correctness property from the design
- Tag each test with property reference: `// Feature: influencer-advertiser-platform, Property N: [Property Title]`

### Test Coverage Areas

**Authentication & Authorization**
- Property 1-5: User registration, login, logout, token management
- Unit tests: Edge cases like very long passwords, special characters in email

**Profile Management**
- Property 6-12: Profile creation, updates, balance tracking, influencer scoring
- Unit tests: Profile update conflicts, concurrent updates

**Campaign Management**
- Property 13-16: Campaign creation, budget calculations, rules storage
- Unit tests: Invalid date ranges, negative budgets, missing required fields

**Content Validation**
- Property 18-19: Content validation, error handling
- Unit tests: Various tag formats, URL validation, screenshot validation

**Escrow & Payment**
- Property 29-34: Escrow fund management, payment processing, fund returns
- Unit tests: Partial payments, multiple payments per campaign, payment failures

**Audit Logging**
- Property 35-36, 38: Audit trail creation, chronological ordering, message logging
- Unit tests: Concurrent transactions, large audit logs

### Integration Testing
- Test complete workflows: Campaign creation → Application → Content submission → Approval → Payment
- Test escrow fund flow: Deposit → Lock → Release → Transfer
- Test dispute resolution workflow
- Test admin operations

### Performance Testing
- Campaign matching with large influencer pool
- Report generation with large datasets
- Audit log retrieval with large transaction history

