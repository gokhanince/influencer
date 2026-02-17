# 🎨 Settings Pages - Visual Overview

## 📱 User Interface Layout

### Company Settings Page
```
┌─────────────────────────────────────────────────────────────┐
│  Company Settings                          ⚙️ Settings  Logout │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────┐  ┌─────────────────────────────────────┐  │
│  │ Sidebar Menu │  │                                     │  │
│  │              │  │  Profile Tab (Active)               │  │
│  │ 👤 Profile   │  │  ┌─────────────────────────────┐   │  │
│  │ 📋 Billing   │  │  │ Company Name: [________]    │   │  │
│  │ 💳 Payment   │  │  │ Brand Name: [________]      │   │  │
│  │ 🔔 Notif.    │  │  │ Sector: [Select ▼]         │   │  │
│  │ 👥 Team      │  │  │ City: [________]            │   │  │
│  │ 🔒 Security  │  │  │ Description: [________]     │   │  │
│  │              │  │  │ Website: [________]         │   │  │
│  │              │  │  │ Social Links: [________]    │   │  │
│  │              │  │  │                             │   │  │
│  │              │  │  │ [Save Changes] [Cancel]     │   │  │
│  │              │  │  └─────────────────────────────┘   │  │
│  │              │  │                                     │  │
│  └──────────────┘  └─────────────────────────────────────┘  │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

### Influencer Settings Page
```
┌─────────────────────────────────────────────────────────────┐
│  Profile Settings                          ⚙️ Settings  Logout │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────┐  ┌─────────────────────────────────────┐  │
│  │ Sidebar Menu │  │                                     │  │
│  │              │  │  Pricing Tab (Active)               │  │
│  │ 👤 Profile   │  │  ┌─────────────────────────────┐   │  │
│  │ 📱 Social    │  │  │ Story Price: [1000]         │   │  │
│  │ 💰 Pricing   │  │  │ Reel Price: [2000]          │   │  │
│  │ ⚙️ Prefs.    │  │  │ Post Price: [1500]          │   │  │
│  │ 🏦 Payout    │  │  │ Package Price: [5000]       │   │  │
│  │ 🔒 Security  │  │  │                             │   │  │
│  │              │  │  │ Availability Calendar:      │   │  │
│  │              │  │  │ Mon Tue Wed Thu Fri Sat Sun │   │  │
│  │              │  │  │  ✓   ✓   ✗   ✓   ✓   ✓   ✗  │   │  │
│  │              │  │  │                             │   │  │
│  │              │  │  │ [Save Pricing]              │   │  │
│  │              │  │  └─────────────────────────────┘   │  │
│  │              │  │                                     │  │
│  └──────────────┘  └─────────────────────────────────────┘  │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔄 User Flow Diagram

### Company User Flow
```
┌─────────────┐
│   Login     │
└──────┬──────┘
       │
       ▼
┌──────────────────┐
│ Company Dashboard│
│  [⚙️ Settings]   │
└──────┬───────────┘
       │
       ▼
┌──────────────────────────────┐
│  Company Settings Page       │
│  ┌────────────────────────┐  │
│  │ 1. Profile Tab         │  │
│  │ 2. Billing Tab         │  │
│  │ 3. Payment Tab         │  │
│  │ 4. Notifications Tab   │  │
│  │ 5. Team Tab            │  │
│  │ 6. Security Tab        │  │
│  └────────────────────────┘  │
└──────┬───────────────────────┘
       │
       ├─► Update Profile ──► Save ──► Success ✅
       │
       ├─► Update Billing ──► Save ──► Success ✅
       │
       ├─► Change Password ──► Save ──► Success ✅
       │
       └─► [← Back] ──► Return to Dashboard
```

### Influencer User Flow
```
┌─────────────┐
│   Login     │
└──────┬──────┘
       │
       ▼
┌──────────────────────┐
│ Influencer Dashboard │
│  [⚙️ Settings]       │
└──────┬───────────────┘
       │
       ▼
┌──────────────────────────────┐
│  Influencer Settings Page    │
│  ┌────────────────────────┐  │
│  │ 1. Profile Tab         │  │
│  │ 2. Social Accounts Tab │  │
│  │ 3. Pricing Tab         │  │
│  │ 4. Preferences Tab     │  │
│  │ 5. Payout Tab          │  │
│  │ 6. Security Tab        │  │
│  └────────────────────────┘  │
└──────┬───────────────────────┘
       │
       ├─► Update Profile ──► Save ──► Success ✅
       │
       ├─► Set Pricing ──► Save ──► Success ✅
       │
       ├─► Connect Social ──► Save ──► Success ✅
       │
       ├─► Change Password ──► Save ──► Success ✅
       │
       └─► [← Back] ──► Return to Dashboard
```

---

## 🏗️ Component Hierarchy

```
App Component
│
├── Login Component
│
├── Register Component
│
├── Company Dashboard
│   └── [⚙️ Settings Button]
│       └── Company Settings Component
│           ├── Profile Tab
│           ├── Billing Tab
│           ├── Payment Tab
│           ├── Notifications Tab
│           ├── Team Tab
│           └── Security Tab
│
├── Influencer Dashboard
│   └── [⚙️ Settings Button]
│       └── Influencer Settings Component
│           ├── Profile Tab
│           ├── Social Accounts Tab
│           ├── Pricing Tab
│           ├── Preferences Tab
│           ├── Payout Tab
│           └── Security Tab
│
└── Admin Dashboard
    └── [⚙️ Settings Button]
        └── (Admin Settings - Future)
```

---

## 📊 Data Flow Diagram

### Form Submission Flow
```
User Input
    │
    ▼
Form Validation
    │
    ├─► Invalid ──► Show Error Message ──► User Corrects
    │
    └─► Valid
        │
        ▼
    Show Loading State
        │
        ▼
    Call API Service
        │
        ├─► Success
        │   │
        │   ▼
        │   Update Component State
        │   │
        │   ▼
        │   Show Success Message
        │   │
        │   ▼
        │   Auto-dismiss (3s)
        │
        └─► Error
            │
            ▼
            Show Error Message
            │
            ▼
            User Can Retry
```

---

## 🎨 Color Scheme

```
Primary Colors:
┌─────────────────────────────────────────┐
│ Blue (#3B82F6)      - Primary Actions   │
│ Green (#10B981)     - Success Messages  │
│ Red (#EF4444)       - Error Messages    │
│ Orange (#F59E0B)    - Warnings          │
│ Gray (#6B7280)      - Secondary Text    │
└─────────────────────────────────────────┘

Background Colors:
┌─────────────────────────────────────────┐
│ White (#FFFFFF)     - Main Background   │
│ Gray-50 (#F9FAFB)   - Section BG        │
│ Gray-100 (#F3F4F6)  - Hover BG          │
│ Gray-200 (#E5E7EB)  - Borders           │
└─────────────────────────────────────────┘

Status Colors:
┌─────────────────────────────────────────┐
│ Green-50 (#F0FDF4)  - Success BG        │
│ Red-50 (#FEF2F2)    - Error BG          │
│ Blue-50 (#EFF6FF)   - Info BG           │
│ Orange-50 (#FFFBEB) - Warning BG        │
└─────────────────────────────────────────┘
```

---

## 📱 Responsive Breakpoints

```
Mobile (< 768px)
┌──────────────────┐
│ Header           │
├──────────────────┤
│ Sidebar (Full)   │
├──────────────────┤
│ Content (Full)   │
│ (1 Column)       │
└──────────────────┘

Tablet (768px - 1024px)
┌──────────────────────────────┐
│ Header                       │
├──────────────────────────────┤
│ Sidebar │ Content            │
│ (1/4)   │ (3/4)              │
│         │ (2 Columns)        │
└──────────────────────────────┘

Desktop (> 1024px)
┌──────────────────────────────────────┐
│ Header                               │
├──────────────────────────────────────┤
│ Sidebar │ Content                    │
│ (1/4)   │ (3/4)                      │
│         │ (3 Columns)                │
└──────────────────────────────────────┘
```

---

## 🔐 Authentication Flow

```
┌─────────────┐
│ User Login  │
└──────┬──────┘
       │
       ▼
┌──────────────────────┐
│ Validate Credentials │
└──────┬───────────────┘
       │
       ├─► Invalid ──► Show Error
       │
       └─► Valid
           │
           ▼
       ┌──────────────────┐
       │ Generate JWT     │
       └──────┬───────────┘
              │
              ▼
       ┌──────────────────┐
       │ Store in Local   │
       │ Storage          │
       └──────┬───────────┘
              │
              ▼
       ┌──────────────────┐
       │ Redirect to      │
       │ Dashboard        │
       └──────┬───────────┘
              │
              ▼
       ┌──────────────────┐
       │ Auth Guard       │
       │ Validates Token  │
       └──────┬───────────┘
              │
              ├─► Valid ──► Allow Access
              │
              └─► Invalid ──► Redirect to Login
```

---

## 📈 State Management

```
Component State:
┌─────────────────────────────────────┐
│ activeTab: 'profile'                │
│ loading: false                      │
│ successMessage: ''                  │
│ errorMessage: ''                    │
│                                     │
│ profileForm: {                      │
│   companyName: '',                  │
│   brandName: '',                    │
│   sector: '',                       │
│   city: '',                         │
│   ...                               │
│ }                                   │
│                                     │
│ billingForm: { ... }                │
│ notificationPreferences: { ... }    │
│ passwordForm: { ... }               │
└─────────────────────────────────────┘
```

---

## 🔄 API Integration Pattern

```
Component
    │
    ├─► User Action (Submit Form)
    │
    ▼
Service Method Called
    │
    ├─► Set loading = true
    │
    ▼
HTTP Request Sent
    │
    ├─► GET /api/company/settings/profile
    ├─► PUT /api/company/settings/profile
    ├─► POST /api/company/settings/team
    └─► DELETE /api/company/settings/team/{id}
    │
    ▼
Response Received
    │
    ├─► Success (200)
    │   │
    │   ├─► Set loading = false
    │   ├─► Update component state
    │   ├─► Show success message
    │   └─► Auto-dismiss (3s)
    │
    └─► Error (400/500)
        │
        ├─► Set loading = false
        ├─► Show error message
        └─► User can retry
```

---

## 📋 Form Validation Flow

```
User Input
    │
    ▼
On Change Event
    │
    ▼
Validate Field
    │
    ├─► Required Field Empty
    │   └─► Show Error: "Field is required"
    │
    ├─► Invalid Format
    │   └─► Show Error: "Invalid format"
    │
    ├─► Password Mismatch
    │   └─► Show Error: "Passwords do not match"
    │
    └─► Valid
        └─► Clear Error Message
```

---

## 🎯 Tab Navigation Pattern

```
User Clicks Tab
    │
    ▼
Update activeTab State
    │
    ▼
Tab Button Highlights (Blue)
    │
    ▼
Content Updates (ngIf)
    │
    ▼
Form Data Preserved
    │
    ▼
User Can Submit Form
```

---

## 📊 Success/Error Message Pattern

```
Form Submission
    │
    ├─► Success
    │   │
    │   ▼
    │   successMessage = "Settings updated successfully!"
    │   │
    │   ▼
    │   Display Green Message Box
    │   │
    │   ▼
    │   Wait 3 seconds
    │   │
    │   ▼
    │   Auto-dismiss Message
    │
    └─► Error
        │
        ▼
        errorMessage = "Error updating settings"
        │
        ▼
        Display Red Message Box
        │
        ▼
        User Can Retry
```

---

## 🚀 Deployment Architecture

```
┌─────────────────────────────────────────────────────┐
│                  Production Environment              │
├─────────────────────────────────────────────────────┤
│                                                       │
│  ┌──────────────────────────────────────────────┐   │
│  │         Frontend (Angular 17)                │   │
│  │  - Compiled & Minified                       │   │
│  │  - Served via Nginx                          │   │
│  │  - Port: 80/443 (HTTPS)                      │   │
│  └──────────────────────────────────────────────┘   │
│                      │                               │
│                      ▼                               │
│  ┌──────────────────────────────────────────────┐   │
│  │         API Gateway / Load Balancer          │   │
│  │  - CORS Configuration                        │   │
│  │  - Rate Limiting                             │   │
│  │  - SSL/TLS Termination                       │   │
│  └──────────────────────────────────────────────┘   │
│                      │                               │
│                      ▼                               │
│  ┌──────────────────────────────────────────────┐   │
│  │         Backend (.NET 8)                     │   │
│  │  - API Endpoints                             │   │
│  │  - Business Logic                            │   │
│  │  - Port: 5000 (Internal)                     │   │
│  └──────────────────────────────────────────────┘   │
│                      │                               │
│                      ▼                               │
│  ┌──────────────────────────────────────────────┐   │
│  │         Database (PostgreSQL)                │   │
│  │  - Data Persistence                          │   │
│  │  - Backups & Replication                     │   │
│  │  - Port: 5432 (Internal)                     │   │
│  └──────────────────────────────────────────────┘   │
│                                                       │
└─────────────────────────────────────────────────────┘
```

---

## 📞 Support Matrix

```
┌──────────────────────────────────────────────────────┐
│              Support & Documentation                 │
├──────────────────────────────────────────────────────┤
│                                                       │
│ Frontend Issues                                      │
│ └─► QUICK_REFERENCE.md                              │
│ └─► SETTINGS_IMPLEMENTATION_COMPLETE.md             │
│                                                       │
│ Integration Issues                                   │
│ └─► SETTINGS_INTEGRATION_GUIDE.md                    │
│ └─► ADD_SETTINGS_BUTTONS_TO_DASHBOARDS.md           │
│                                                       │
│ Testing Issues                                       │
│ └─► TESTING_GUIDE.md                                │
│ └─► IMPLEMENTATION_CHECKLIST.md                      │
│                                                       │
│ Deployment Issues                                    │
│ └─► DEPLOYMENT_READY.md                             │
│ └─► PROJECT_SUMMARY.md                              │
│                                                       │
└──────────────────────────────────────────────────────┘
```

---

**Visual Overview Complete! 🎨**

All diagrams and visual representations of the Settings Pages implementation are shown above. This provides a comprehensive visual understanding of the architecture, flow, and design of the system.
