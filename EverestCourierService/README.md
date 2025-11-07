# Everest Engineering Courier Service

A delivery cost and time estimation service built with ASP.NET Core.

## Problem Statement

This project solves two problems:
1. **Delivery Cost Estimation with Offers** - Calculate delivery costs with applicable discount offers
2. **Delivery Time Estimation** - Estimate delivery times based on vehicle fleet optimization

## Technology Stack

- ASP.NET Core 8.0 Web API
- xUnit for testing
- Moq for mocking
- Swagger/OpenAPI for API documentation

## Architecture

The project follows clean architecture principles with:
- **Models**: Domain entities and DTOs
- **Repositories**: Data access abstraction
- **Services**: Business logic layer
- **Controllers**: API endpoints

### SOLID Principles Applied

- **Single Responsibility**: Each service has one clear purpose
- **Open/Closed**: Easy to extend offers without modifying existing code
- **Liskov Substitution**: All interfaces are properly substitutable
- **Interface Segregation**: Small, focused interfaces
- **Dependency Inversion**: Dependencies on abstractions, not concrete types

## Getting Started

### Prerequisites
- .NET 8.0 SDK

### Running the Application

