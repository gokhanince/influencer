# 👨‍💻 DEVELOPER GUIDE

**Version**: 1.0.0  
**Last Updated**: January 27, 2026  
**Target Audience**: Backend and Frontend Developers

---

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Node.js 18+
- SQL Server 2019+
- Git
- Visual Studio Code or Visual Studio 2022

### Clone Repository
```bash
git clone https://github.com/yourusername/influencer-advertiser-platform.git
cd influencer-advertiser-platform
```

### Setup Backend
```bash
# Navigate to backend
cd backend

# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run migrations
dotnet ef database update

# Start development server
dotnet run
```

Backend will be available at: `https://localhost:5001`

### Setup Frontend
```bash
# Navigate to frontend
cd frontend

# Install dependencies
npm install

# Start development server
npm start
```

Frontend will be available at: `http://localhost:4200`

---

## 📁 Project Structure

### Backend Structure
```
backend/
├── Controllers/          # API endpoints
│   ├── AuthController.cs
│   ├── CampaignController.cs
│   ├── CompanyController.cs
│   ├── InfluencerController.cs
│   └── ...
├── Services/             # Business logic
│   ├── AuthenticationService.cs
│   ├── CampaignService.cs
│   ├── ValidationService.cs
│   └── ...
├── Models/               # Data models
│   ├── User.cs
│   ├── Campaign.cs
│   ├── CampaignApplication.cs
│   └── ...
├── Data/                 # Database context
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── Middleware/           # Custom middleware
│   └── GlobalErrorHandlingMiddleware.cs
├── Validators/           # Custom validators
│   └── ValidationExtensions.cs
├── Program.cs            # Application startup
└── appsettings.json      # Configuration
```

### Frontend Structure
```
frontend/
├── src/
│   ├── app/
│   │   ├── components/   # Reusable components
│   │   │   ├── file-upload/
│   │   │   ├── loading-skeleton/
│   │   │   ├── modal/
│   │   │   ├── pagination/
│   │   │   ├── search-filter/
│   │   │   └── toast/
│   │   ├── pages/        # Page components
│   │   │   ├── admin-dashboard/
│   │   │   ├── company-dashboard/
│   │   │   ├── influencer-dashboard/
│   │   │   ├── login/
│   │   │   └── register/
│   │   ├── services/     # HTTP services
│   │   │   ├── auth.service.ts
│   │   │   ├── campaign.service.ts
│   │   │   └── ...
│   │   ├── guards/       # Route guards
│   │   │   └── auth.guard.ts
│   │   ├── interceptors/ # HTTP interceptors
│   │   │   └── auth.interceptor.ts
│   │   ├── app.routes.ts # Route configuration
│   │   └── app.config.ts # App configuration
│   ├── styles.scss       # Global styles
│   └── main.ts           # Entry point
├── angular.json          # Angular configuration
├── tsconfig.json         # TypeScript configuration
└── package.json          # Dependencies
```

---

## 🔧 Development Workflow

### Creating a New Feature

#### Step 1: Create Backend Service
```csharp
// backend/Services/INewFeatureService.cs
public interface INewFeatureService
{
    Task<List<NewFeatureDto>> GetAllAsync();
    Task<NewFeatureDto> GetByIdAsync(Guid id);
    Task<NewFeatureDto> CreateAsync(CreateNewFeatureDto dto);
    Task UpdateAsync(Guid id, UpdateNewFeatureDto dto);
    Task DeleteAsync(Guid id);
}

// backend/Services/NewFeatureService.cs
public class NewFeatureService : INewFeatureService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<NewFeatureService> _logger;

    public NewFeatureService(ApplicationDbContext context, ILogger<NewFeatureService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<NewFeatureDto>> GetAllAsync()
    {
        return await _context.NewFeatures
            .Select(x => new NewFeatureDto { /* mapping */ })
            .ToListAsync();
    }

    // Implement other methods...
}
```

#### Step 2: Register Service in DI Container
```csharp
// backend/Program.cs
builder.Services.AddScoped<INewFeatureService, NewFeatureService>();
```

#### Step 3: Create Controller
```csharp
// backend/Controllers/NewFeatureController.cs
[ApiController]
[Route("api/[controller]")]
public class NewFeatureController : ControllerBase
{
    private readonly INewFeatureService _service;
    private readonly ILogger<NewFeatureController> _logger;

    public NewFeatureController(INewFeatureService service, ILogger<NewFeatureController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(new { success = true, data = result });
    }

    // Implement other endpoints...
}
```

#### Step 4: Create Frontend Service
```typescript
// frontend/src/app/services/new-feature.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class NewFeatureService {
  private apiUrl = '/api/new-feature';

  constructor(private http: HttpClient) { }

  getAll(): Observable<any> {
    return this.http.get(`${this.apiUrl}`);
  }

  getById(id: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}`);
  }

  create(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}`, data);
  }

  update(id: string, data: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
```

#### Step 5: Create Frontend Component
```typescript
// frontend/src/app/pages/new-feature/new-feature.component.ts
import { Component, OnInit } from '@angular/core';
import { NewFeatureService } from '../../services/new-feature.service';

@Component({
  selector: 'app-new-feature',
  templateUrl: './new-feature.component.html',
  styleUrls: ['./new-feature.component.scss']
})
export class NewFeatureComponent implements OnInit {
  features: any[] = [];
  loading = false;

  constructor(private service: NewFeatureService) { }

  ngOnInit(): void {
    this.loadFeatures();
  }

  loadFeatures(): void {
    this.loading = true;
    this.service.getAll().subscribe({
      next: (response) => {
        this.features = response.data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading features:', error);
        this.loading = false;
      }
    });
  }
}
```

#### Step 6: Write Tests
```csharp
// backend.tests/Services/NewFeatureServiceTests.cs
public class NewFeatureServiceTests
{
    [Fact]
    public async Task GetAll_ReturnsAllFeatures()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new NewFeatureService(context, new Mock<ILogger<NewFeatureService>>().Object);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
    }
}
```

---

## 🧪 Testing

### Running Tests
```bash
# Run all tests
dotnet test backend.tests

# Run specific test
dotnet test backend.tests --filter "TestName"

# Run with coverage
dotnet test backend.tests /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Writing Unit Tests
```csharp
[Fact]
public async Task CreateCampaign_WithValidData_ReturnsCampaign()
{
    // Arrange
    var context = CreateInMemoryContext();
    var service = new CampaignService(context, /* mocks */);
    var dto = new CreateCampaignDto { /* data */ };

    // Act
    var result = await service.CreateAsync(dto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(dto.Title, result.Title);
}
```

---

## 🔍 Code Style & Standards

### C# Conventions
- Use PascalCase for class names and methods
- Use camelCase for local variables and parameters
- Use async/await for asynchronous operations
- Use dependency injection for services
- Add XML documentation comments

```csharp
/// <summary>
/// Creates a new campaign
/// </summary>
/// <param name="dto">Campaign creation data</param>
/// <returns>Created campaign</returns>
public async Task<CampaignDto> CreateAsync(CreateCampaignDto dto)
{
    // Implementation
}
```

### TypeScript Conventions
- Use PascalCase for class names
- Use camelCase for properties and methods
- Use interfaces for type definitions
- Use strong typing (avoid `any`)
- Add JSDoc comments

```typescript
/**
 * Campaign service for managing campaigns
 */
@Injectable({
  providedIn: 'root'
})
export class CampaignService {
  /**
   * Get all campaigns
   * @returns Observable of campaigns
   */
  getAll(): Observable<Campaign[]> {
    // Implementation
  }
}
```

---

## 🐛 Debugging

### Backend Debugging
```bash
# Run with debugger
dotnet run --configuration Debug

# Set breakpoints in Visual Studio or VS Code
# Press F5 to start debugging
```

### Frontend Debugging
```bash
# Chrome DevTools
# Press F12 to open developer tools
# Use Sources tab to set breakpoints
# Use Console tab for logging
```

### Logging
```csharp
// Backend logging
_logger.LogInformation("Campaign created: {CampaignId}", campaignId);
_logger.LogError(ex, "Error creating campaign");

// Frontend logging
console.log('Campaign created:', campaign);
console.error('Error creating campaign:', error);
```

---

## 📦 Dependencies

### Backend Dependencies
- ASP.NET Core 8.0
- Entity Framework Core 8.0
- JWT Bearer Authentication
- ImageSharp for image processing
- xUnit for testing
- Moq for mocking

### Frontend Dependencies
- Angular 17
- RxJS for reactive programming
- Tailwind CSS for styling
- TypeScript for type safety

---

## 🔐 Security Best Practices

### Backend
- Always validate input
- Use parameterized queries
- Implement rate limiting
- Use HTTPS only
- Validate JWT tokens
- Implement CORS properly

### Frontend
- Sanitize user input
- Use Content Security Policy
- Implement CSRF protection
- Store tokens securely
- Validate API responses

---

## 📝 Git Workflow

### Branch Naming
- `feature/feature-name` - New features
- `bugfix/bug-name` - Bug fixes
- `hotfix/issue-name` - Production hotfixes
- `docs/documentation-name` - Documentation

### Commit Messages
```
feat: Add campaign search functionality
fix: Fix authentication token expiration
docs: Update API documentation
test: Add unit tests for campaign service
```

### Pull Request Process
1. Create feature branch
2. Make changes and commit
3. Push to remote
4. Create pull request
5. Request code review
6. Address feedback
7. Merge to main

---

## 🚀 Performance Optimization

### Backend Optimization
- Use async/await for I/O operations
- Implement caching for frequently accessed data
- Use pagination for large datasets
- Optimize database queries
- Use connection pooling

### Frontend Optimization
- Lazy load modules
- Use OnPush change detection
- Implement virtual scrolling for large lists
- Minify and bundle code
- Use CDN for static assets

---

## 📚 Resources

### Documentation
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Angular Documentation](https://angular.io/docs)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)

### Tools
- Visual Studio Code
- Visual Studio 2022
- SQL Server Management Studio
- Postman for API testing
- Chrome DevTools

---

## 🆘 Troubleshooting

### Common Issues

**Issue**: Port already in use
```bash
# Find process using port
lsof -i :5001

# Kill process
kill -9 <PID>
```

**Issue**: Database connection failed
```bash
# Check connection string
# Verify SQL Server is running
# Check firewall settings
```

**Issue**: Module not found
```bash
# Reinstall dependencies
npm install

# Clear cache
npm cache clean --force
```

---

## 📞 Support

For development support, contact: dev-support@influencer-advertiser.com

---

**Last Updated**: January 27, 2026
