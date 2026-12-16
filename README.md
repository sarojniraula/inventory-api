# Inventory API

A multi-tenant inventory management and stock reservation API built with .NET and PostgreSQL.

## Overview

The application is designed to help organizations manage products, stock locations, inventory quantities and stock reservations across multiple stores and warehouses.

Each organization maintains its own product catalog, SKU conventions and inventory records.

## Technology Stack

- .NET 10
- ASP.NET Core Web API
- PostgreSQL 17
- Entity Framework Core
- SQL functions
- Docker and Docker Compose
- xUnit

## Project Structure

| Project | Responsibility |
|---|---|
| InventoryAPI | API endpoints and request/response models |
| Inventory.BusinessLayer | Entities, interfaces and business logic |
| Inventory.Infrastructure | Database access, SQL functions and migrations |
| Inventory.Authorization | Authentication and authorization |
| Inventory.Tests | Automated testing |

## Development Status

This project is currently under active development.

- [x] Solution architecture
- [x] Docker development environment
- [x] Database schema and migrations
- [x] Organization management
- [x] Product management
- [x] Stock location management
- [ ] Inventory quantity management
- [ ] Stock reservations
- [ ] Concurrency control
- [ ] Authentication and tenant authorization
- [ ] Automated business and integration tests
- [ ] Production deployment

## Design Principles

- Separation of concerns
- SQL-first database access
- Organization-scoped data access
- Reusable components
- Maintainability and extensibility

## Project Goal

The goal is to develop a production-oriented inventory API that addresses practical inventory management challenges, including stock availability, concurrent transactions and overselling prevention.

The application is not yet ready for production use.
