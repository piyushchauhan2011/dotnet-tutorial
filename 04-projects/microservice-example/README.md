# Microservice Example

A simple microservices architecture example with multiple services.

## Architecture

- **API Gateway** - Entry point for all requests
- **User Service** - Manages user data
- **Product Service** - Manages product data
- **Order Service** - Manages orders

## Project Structure

```
microservice-example/
├── ApiGateway/
├── UserService/
├── ProductService/
└── OrderService/
```

## Running the Project

Each service runs independently:

```bash
cd ApiGateway && dotnet run
cd UserService && dotnet run
cd ProductService && dotnet run
cd OrderService && dotnet run
```

## Learning Objectives

- Microservices architecture
- Service communication
- API Gateway pattern
- Service discovery concepts
- Distributed systems basics
