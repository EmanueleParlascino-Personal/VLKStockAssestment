# Technical Assessment: Stock Trading Interface

This repository contains the implementation for the Van Lanschot Kempen Full Stack Developer assessment. The application allows clients to manage a mock investment account and purchase Apple (AAPL) stock.

##  Quick Start
1. **Open** `VLKStockAssessment.sln` in Visual Studio 2022.
2. **Set** the `VLKStockAssessment` (Server) project as the Startup Project.
4. **API Docs**: Access `/swagger` to view technical documentation.

##  Tech Stack
- **Frontend**: Blazor WebAssembly (.NET 8)
- **Backend**: ASP.NET Core Web API
- **State**: In-memory Singleton Service
- **Docs**: Swagger (OpenAPI)

##  Requirements Coverage

### Functional
- **Portfolio View**: Displays real-time cash balance and Apple share count.
- **Price Calculation**: Dynamically updates the total cost as the user inputs share quantities.
- **Trade Execution**: Executes buy orders via a REST API.
- **Validation**: Prevents zero/negative share orders and verifies sufficient funds.
- **Feedback**: Provides immediate UI alerts for successful trades or errors.

### Technical
- **Blazor**: Leverages `InteractiveWebAssembly` for a seamless UX without page reloads.
- **REST API**: Decoupled backend handling business logic and state.
- **Persistence**: Thread-safe in-memory storage using the Singleton pattern.
- **Documentation**: Fully documented API endpoints via Swagger.

##  Architecture
The solution uses a **Client-Server** split:
- **Server**: Manages the `AccountService` (source of truth) and exposes REST endpoints.
- **Client**: Handles UI logic, client-side validation, and state visualization.
- **Shared**: Common DTOs (Data Transfer Objects) ensure type safety across the network boundary.