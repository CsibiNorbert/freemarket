# Shopping Basket Microservices

A microservices-based architecture for an online shopping basket system built with .NET 8, following Clean Architecture principles and Domain-Driven Design (DDD) patterns.

## Why Microservices? My Architectural Decision

When I started this project, I had to make a crucial architectural decision: **monolith vs microservices**. Here's why I chose microservices and how it solves the shopping basket problem:

### The Problem I Was Solving
The original requirements asked for a REST-based Web API for an online shopping basket. But I didn't just want to build "another API" - I wanted to build something that could actually scale and evolve in a real business environment.

### Why I Chose Microservices

**1. Business Domain Separation**
- **Basket Management**: Core shopping cart logic with complex business rules
- **Product Catalog**: Product information that changes frequently
- **Discount System**: Pricing rules that need to be updated independently
- **Each service owns its data and business logic** - no more shared database nightmares :)

**2. Independent Scaling**
- Product catalog gets hammered during browsing? Scale just that service
- Basket operations spike during checkout? Scale the basket service
- **No more scaling the entire monolith** when only one part needs it

**3. Technology Flexibility**
- Want to use Redis for basket caching? Easy - just the basket service
- Need a different database for products? No problem, each service can have it`s own data store
- **Each service can evolve its tech stack independently**

**4. Team Autonomy**
- Frontend team can work on product catalog without touching basket logic
- Backend team can optimize basket performance without affecting products
- **No more merge conflicts and deployment coordination hell**

**5. Fault Isolation**
- If the discount service goes down, users can still browse and add items to basket
- **One service failure doesn't kill the entire application**

### The Trade-offs I Made

**What I Gained:**
- True separation of concerns
- Independent deployment and scaling
- Technology diversity per service
- Better fault tolerance
- Clear service boundaries

**What I Accepted:**
- More complex deployment (multiple services)
- Might have network latency between services
- Distributed system challenges - very subjective as each team/company can have their own rules..
- More infrastructure to manage - perhaps infra as code? (terraform)

**But here's the thing** - in a real business environment, these trade-offs are worth it. The complexity is manageable with proper tooling, and the benefits far outweigh the costs. It might take some time to set things up at first but it will speed up the process and lower the costs and maintainability

## Architecture Overview

This project implements a **Microservices Architecture** with the following services:

- **Basket Service**: Manages shopping baskets and basket items
- **Product Service**: Manages product catalog and pricing  
- **Discount Service**: Manages discount codes and calculations
- **API Gateway**: Routes requests to appropriate services using Ocelot

## Key Features

- **Microservices Architecture**: Independent, scalable services
- **API Gateway**: Centralized routing with Ocelot
- **Shopping Basket Management**: Create, update, and manage shopping baskets
- **Item Management**: Add, update, and remove items from baskets
- **Product Catalog**: Manage products and pricing
- **Discount System**: Apply percentage and fixed amount discounts
- **VAT Calculation**: Automatic 20% VAT calculation
- **Shipping Calculation**: UK (£5) and International (£15) shipping costs
- **CQRS Pattern**: Command Query Responsibility Segregation with MediatR
- **Domain-Driven Design**: Rich domain model with entities and value objects
- **In-Memory Storage**: In-memory repositories for development - Redis can be used to point all services into the same redis if needed
- **API Documentation**: Swagger/OpenAPI documentation for each service
- **Comprehensive Testing**: 64 unit tests with 100% pass rate
- **Immutable DTOs**: Using C# records for data transfer objects
- **Resilience Patterns**: Polly retry, circuit breaker, and timeout policies
- **Outbox Pattern**: Message delivery with automatic retry - job
- **Idempotency**: Prevents duplicate operations with idempotency keys
- **Health Checks**: Service health monitoring and readiness probes
- **Structured Logging**: Consistent logging patterns across all services
- **Metrics**: Can further enhance with metrics where applicable

## Microservices Structure

```
Microservices/
├── Shared/
│   ├── ShoppingBasket.Shared.Domain/     # Common domain models
│   └── ShoppingBasket.Shared.Contracts/  # Shared DTOs (as records)
├── Services/
│   ├── ShoppingBasket.Basket.API/        # Basket management service
│   ├── ShoppingBasket.Product.API/       # Product catalog service
│   ├── ShoppingBasket.Discount.API/      # Discount management service
│   └── ShoppingBasket.Gateway.API/       # API Gateway (Ocelot)
├── Tests/
│   ├── ShoppingBasket.Basket.API.Tests/  # tests
│   ├── ShoppingBasket.Product.API.Tests/ # tests
│   ├── ShoppingBasket.Discount.API.Tests/# Basic test structure
│   └── ShoppingBasket.Gateway.API.Tests/ # Basic test structure
└── ShoppingBasket.Microservices.sln      
```

## Service Responsibilities

### Basket Service (Port 5001)
- **Domain**: `Basket`, `BasketItem`, `ShippingAddress`
- **Business Logic**: VAT calculation, shipping costs, discount application
- **Endpoints**: 
  - `POST /api/baskets` - Create basket
  - `GET /api/baskets/{id}` - Get basket
  - `POST /api/baskets/{id}/items` - Add items
  - `PUT /api/baskets/{id}/items/{productId}` - Update item quantity
  - `DELETE /api/baskets/{id}/items/{productId}` - Remove item

### Product Service (Port 5002)
- **Domain**: `Product`
- **Business Logic**: Product catalog management, pricing
- **Endpoints**:
  - `GET /api/products` - Get all products
  - `GET /api/products/{id}` - Get product by ID

### Discount Service (Port 5003)
- **Domain**: `DiscountCode`
- **Business Logic**: Discount validation and calculation
- **Status**: Basic structure created (ready for implementation)

### API Gateway (Port 5000)
- **Technology**: Ocelot
- **Configuration**: `ocelot.json` with routing rules
- **Routes**: All requests through gateway to appropriate services
- **Benefits**: Single entry point, load balancing, cross-cutting concerns

## Technology Stack

- **.NET 8**: Latest LTS version with excellent performance
- **ASP.NET Core Web API**: RESTful API framework for each service
- **Ocelot**: API Gateway for request routing
- **MediatR**: CQRS implementation and request/response handling
- **FluentValidation**: Input validation with clean, readable rules
- **Polly**: Resilience patterns (retry, circuit breaker, timeout)
- **xUnit**: Unit testing framework
- **NSubstitute**: Mocking framework
- **FluentAssertions**: Readable test assertions
- **Swagger/OpenAPI**: API documentation for each service
- **C# Records**: Immutable DTOs for data transfer
- **Health Checks**: Service monitoring and diagnostics

## Getting Started

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or VS Code (optional)

### Setup and Run

#### Using Visual Studio
1. **Open** `ShoppingBasket.Microservices.sln` in Visual Studio
2. **Set multiple startup projects**:
   - Right-click solution -> Properties -> Multiple startup projects
   - Set `ShoppingBasket.Gateway.API` to "Start"
   - Set `ShoppingBasket.Basket.API` to "Start" 
   - Set `ShoppingBasket.Product.API` to "Start"
3. **click "Start"** to run all services
4. **Access services**:
   - API Gateway: `http://localhost:5000`
   - Basket Service: `http://localhost:5001/swagger`
   - Product Service: `http://localhost:5002/swagger`

#### Using Command Line
1. **Clone the repository**
2. **Navigate to microservices**
3. **Restore dependencies**: `dotnet restore`
4. **Build the solution**: `dotnet build`
5. **Run the tests** (optional): `dotnet test`
6. **Run the services** (in separate terminals):

   **Terminal 1: Start Basket Service**
   ```bash
   dotnet run --project Services/ShoppingBasket.Basket.API/ShoppingBasket.Basket.API.csproj
   ```

   **Terminal 2: Start Product Service**
   ```bash
   dotnet run --project Services/ShoppingBasket.Product.API/ShoppingBasket.Product.API.csproj
   ```

   **Terminal 3: Start Gateway**
   ```bash
   dotnet run --project Services/ShoppingBasket.Gateway.API/ShoppingBasket.Gateway.API.csproj
   ```


## Testing Strategy

I implemented xunit tests:

### Test Coverage
- **Domain Entities**: Business logic, validation, state changes
- **Application Handlers**: Command/query processing, error handling
- **Controllers**: API endpoints, response mapping
- **Value Objects**: Money calculations, currency handling - things that are immutable
- **Edge Cases**: Invalid inputs, null handling, boundary conditions
- **Logging**: Assertions on logging behavior
- **Resilience**: Polly retry and circuit breaker testing

### Test Quality
- **FluentAssertions**: Readable, expressive test assertions
- **NSubstitute**: Clean mocking with minimal setup
- **xUnit**: Industry-standard testing framework
- **Comprehensive Scenarios**: Success paths, error paths, edge cases
- **WireMock**: When needed for mocking dependencies (API calls)

## Design Patterns Used

- **CQRS (Command Query Responsibility Segregation)**: Separates read and write operations
- **Repository Pattern**: Abstracts data access
- **Strategy Pattern**: Different discount types - perhaps we want to add more in the future
- **Result Pattern**: Explicit error handling
- **Value Objects**: Immutable concepts (Money, ShippingAddress)
- **Aggregate Root**: Manages collections of entities (root obj)
- **API Gateway Pattern**: Centralized routing and cross-cutting concerns - off-loading our discovery from our callers etc
- **Outbox Pattern**: Reliable message delivery with retry logic - maybe we could use Azure service bus and use the DQL pattern to re-run failed messages etc
- **Circuit Breaker Pattern**: Prevents cascading failures
- **Retry Pattern**: Automatic retry with exponential backoff
- **Idempotency Pattern**: Prevents duplicate operations - if we try to make a payment we shouldn`t make it twice etc

## SOLID Principles Applied

- **Single Responsibility**: Each service has one reason to change
- **Open/Closed**: Easy to extend without modifying existing code
- **Liskov Substitution**: Derived classes can replace base classes
- **Interface Segregation**: Small, focused interfaces
- **Dependency Inversion**: Depend on abstractions, not concretions

## Business Rules

### VAT Calculation
- 20% VAT is applied to all items - Maybe this can be in an appsetting?

### Discount Codes
- Pre-seeded discount codes
- Discounts only apply to non-discounted items
- Multiple discount codes can be applied

### Shipping Costs
- UK addresses: £5
- International addresses: £15
- Shipping is added after VAT calculation

## Basket ID Management & Client Responsibility

### Current Approach: Client-Responsible Basket Management

**Important Design Decision**: The current implementation assumes that **the client is responsible for storing and managing the basket ID**. This is a deliberate architectural choice that follows REST principles and stateless API design.

#### How It Works:
1. **Create Basket**: `POST /api/baskets` returns a basket ID (e.g., `"1891fa72-46de-4127-84a2-c5e62bc5174c"`)
2. **Client Storage**: The client must store this basket ID (localStorage, state management, memory, etc.)
3. **Subsequent Requests**: All basket operations require the client to include the basket ID in the URL path

#### Why This Approach?

**Advantages:**
- **Stateless API**: No server-side session management required
- **Scalable**: Multiple server instances can handle any request
- **RESTful**: Follows REST principles with resource identifiers
- **Simple**: Clean, predictable API design
- **Flexible**: Client can choose how to manage basket lifecycle

**Client Responsibilities:**
- Store basket ID after creation
- Include basket ID in all subsequent requests as and when needed
- Handle basket lifecycle (create, use, abandon)
- Manage basket persistence across app sessions

## Resilience & Reliability Features

### Polly Resilience Patterns
- **Retry Policy**: 3 retries with exponential backoff (2^retryCount seconds)
- **Circuit Breaker**: Opens after 3 failures, 30-second timeout
- **Timeout Policy**: 10-second timeout per request
- **Transient Error Handling**: Automatic retry for 5xx errors and timeouts

### Outbox Pattern Implementation - depending on the problem itself and what needs to be done this can be an event and used an Azure Function with SB and DQL?
- **Reliable Message Delivery**: Messages stored in database before sending
- **Automatic Retry**: Failed messages retried with exponential backoff
- **Background Processing**: Dedicated service processes outbox messages
- **Idempotency Support**: Prevents duplicate operations

### Health Checks
- **Service Health**: `/health` endpoint for each service
- **Readiness Probes**: `/health/ready` for deployment readiness
- **Liveness Probes**: `/health/live` for container health
- **Comprehensive Monitoring**: Service status and diagnostics

### Structured Logging
- **Consistent Pattern**: `ClassName : Method - Message` format
- **Minimal Logging**: Only essential information and errors
- **Contextual Information**: Structured data for better observability
- **Performance Tracking**: Request/response logging with timing

## Security & Rate Limiting Features

### **Bearer Authentication (JWT)**
The API Gateway can be configured with JWT Bearer token authentication:

```json
{
  "AuthenticationOptions": {
    "AuthenticationProviderKey": "Bearer",
    "AllowedScopes": ["basket.read", "basket.write", "product.read"]
  }
}
```

**Benefits:**
- **Centralized Authentication**: Single point for token validation
- **Service Protection**: All microservices protected through gateway
- **Role-Based Access**: Different scopes for different operations
- **Stateless Security**: No server-side session management

### **Rate Limiting**
Implement request rate limiting to prevent abuse:

```json
{
  "RateLimitOptions": {
    "ClientIdHeader": "ClientId",
    "QuotaExceededMessage": "Rate limit exceeded. Please try again later.",
    "RateLimitCounterPrefix": "ocelot_rl",
    "DisableRateLimitHeaders": false,
    "HttpStatusCode": 429
  }
}
```

**Rate Limiting Strategies:**
- **Per Client**: Limit requests per client ID
- **Per IP**: Limit requests per IP address
- **Per Endpoint**: Different limits for different APIs
- **Time Windows**: Requests per minute/hour/day

## Azure Deployment & Security Architecture

*Note: This section outlines potential Azure deployment strategies based on industry best practices. I have some experience with these concepts from previous projects, but I'm always learning and would appreciate guidance on the latest Azure security patterns.*

### **Security Layers**

#### **1. Network Security**
- **Virtual Network (VNet)**: Isolate microservices in private subnet
- **Network Security Groups (NSG)**: Control traffic flow
- **Private Endpoints**: Secure database connections
- **Azure Private Link**: Connect to Azure services privately

#### **2. Application Security**
- **Azure Front Door**: Global CDN with DDoS protection
- **Application Gateway**: WAF and SSL termination
- **API Gateway**: JWT authentication and rate limiting
- **Azure Key Vault**: Store secrets and certificates

#### **3. Identity & Access Management**
- **Azure Active Directory (AAD)**: User authentication
- **Managed Identities**: Service-to-service authentication
- **Role-Based Access Control (RBAC)**: Fine-grained permissions

#### **1. JWT Authentication with Azure AD**

#### **2. Service-to-Service Authentication**

#### **3. Network Security Groups**

### **Client Access Flow**

```
1. Client -> Azure Front Door (Public)
2. Front Door -> Application Gateway (Private)
3. App Gateway -> API Gateway (Private)
4. API Gateway -> Microservices (Private VNet)
5. Microservices -> Azure SQL (Private Endpoint)
```

### **Security Best Practices**

*These are security patterns I've learned about in my previous role*

#### **1. Network Isolation**
- **Public Subnet**: Only Gateway and Load Balancers
- **Private Subnet**: All microservices
- **Database Subnet**: Databases with Private Endpoints

#### **2. Authentication Flow**
```
Client -> Azure AD -> JWT Token -> Gateway -> Microservices
```

#### **3. Secrets Management**
- **Azure Key Vault**: Store connection strings, API keys
- **Managed Identities**: No hardcoded credentials

#### **4. Monitoring & Logging**
- **Azure Monitor**: Application insights

### **Deployment Checklist**

*This checklist represents areas I'd need to learn more about or get guidance on for a production deployment:*

## Future Enhancements

1. **Event-Driven Architecture**: Implement message queues for async communication
2. **Service Discovery**: Add service registry and discovery
3. **Database Per Service**: Replace in-memory with proper databases - perhaps if event driven then use cosmos db to construct the basket if other services work concurrently with the basket iself?
4. **Containerization**: Add Docker support
5. **Security**: Add authentication and authorization - oauth2 etc
6. **Functional Testing**: Create functional testing / conternaicontainerization
7. **Performance Testing**: Load testing for each service
8. **Distributed Tracing**: Add correlation IDs and request tracing for events for debugging and monitoring
9. **Caching**: Redis-based response caching at gateway level
10. **Monitoring**: Prometheus metrics and Grafana dashboards

## Development Time & Focus

This microservices solution was developed focusing on:

- **Core microservices architecture implementation**
- **Clean architecture and design patterns**
- **API Gateway setup with Ocelot**
- **Service separation and boundaries**
- **Code quality and best practices**
- **Comprehensive unit testing**
- **Immutable DTOs with C# records**
- **API documentation**
- **Resilience patterns with Polly**
- **Outbox pattern for reliable messaging**
- **Idempotency for duplicate prevention**
- **Health checks for monitoring**
- **Structured logging for observability**
