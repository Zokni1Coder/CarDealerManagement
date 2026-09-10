# CarDealerManagement

ASP.NET Core MVC application for managing a car dealership's inventory, customers and reservations.

The project uses a layered architecture with separate entity, repository and service layers. The current `feature/car-crud` branch focuses primarily on the implementation of the **car management module**, including CRUD operations, searching, filtering, sorting and reservation-aware inventory handling.

## Table of Contents

* [Overview](#overview)
* [Features](#features)
* [Technology Stack](#technology-stack)
* [Architecture](#architecture)
* [Project Structure](#project-structure)
* [Domain Model](#domain-model)
* [Car Management](#car-management)
* [Search, Filtering and Sorting](#search-filtering-and-sorting)
* [Reservations](#reservations)
* [Database](#database)
* [Configuration](#configuration)
* [Getting Started](#getting-started)
* [Entity Framework Core Migrations](#entity-framework-core-migrations)
* [File-by-File Overview](#file-by-file-overview)
* [Current Limitations](#current-limitations)
* [Future Improvements](#future-improvements)

---

## Overview

CarDealerManagement is a multi-project .NET application designed to model the core functionality of a car dealership.

The application currently contains functionality for:

* managing cars
* managing customers
* managing reservations
* searching for cars
* filtering the car inventory
* sorting cars
* identifying cars that are currently reserved
* persisting data with Entity Framework Core and SQL Server

The application follows a layered architecture to keep the domain model, data access and business logic separated.

---

## Features

### Car management

The car module currently supports:

* Create a car
* Retrieve all cars
* Retrieve a car by ID
* Update a car
* Delete a car
* Search cars by supported properties
* Filter cars by multiple criteria
* Sort cars in ascending or descending order
* Retrieve cars that are not associated with a reservation

### Customer management

The project contains a customer domain model and corresponding:

* DTOs
* repository contract
* repository implementation
* service contract
* service implementation
* MVC controller
* views

### Reservation management

The project contains a reservation domain model and corresponding:

* DTOs
* repository contract
* repository implementation
* service contract
* service implementation
* MVC controller
* views

Reservations connect a customer with a specific car.

---

## Technology Stack

| Technology              | Purpose                   |
| ----------------------- | ------------------------- |
| C#                      | Main programming language |
| .NET 9                  | Application framework     |
| ASP.NET Core MVC        | Web application framework |
| Entity Framework Core 9 | ORM / data access         |
| SQL Server              | Relational database       |
| Razor Views             | Server-side UI            |
| Git / GitHub            | Version control           |

The main web project targets **.NET 9** and uses Entity Framework Core SQL Server version **9.0.17**.

---

## Architecture

The application uses a layered architecture:

```text
┌───────────────────────────────────────────────┐
│              ASP.NET Core MVC                 │
│         Controllers / Razor Views             │
└───────────────────────┬───────────────────────┘
                        │
                        ▼
┌───────────────────────────────────────────────┐
│                 Services                      │
│              Business logic                   │
└───────────────────────┬───────────────────────┘
                        │
                        ▼
┌───────────────────────────────────────────────┐
│              Repositories                     │
│              Data access                      │
└───────────────────────┬───────────────────────┘
                        │
                        ▼
┌───────────────────────────────────────────────┐
│              Entity Framework                 │
│            CarDealerDbContext                 │
└───────────────────────┬───────────────────────┘
                        │
                        ▼
┌───────────────────────────────────────────────┐
│                  SQL Server                   │
└───────────────────────────────────────────────┘
```

The interfaces are kept in separate contract projects:

```text
ServiceContracts
       ▲
       │
    Services
       │
       ▼
RepositoryContracts
       ▲
       │
  Repositories
       │
       ▼
    Entities
```

This separation makes the business logic independent from the concrete repository implementations.

---

## Project Structure

```text
CarDealerManagement/
│
├── CarDealerManagement.sln
├── README.md
│
└── CarDealerManagement/
    │
    ├── CarDealerManagement/
    │   ├── Controllers/
    │   ├── Properties/
    │   ├── Views/
    │   ├── wwwroot/
    │   ├── Program.cs
    │   ├── appsettings.json
    │   ├── appsettings.Development.json
    │   ├── CarDealerManagement.csproj
    │   └── SellingHistory.txt
    │
    ├── Entities/
    │   ├── DTOs/
    │   ├── Enums/
    │   ├── Migrations/
    │   ├── Car.cs
    │   ├── Customer.cs
    │   ├── Reservation.cs
    │   ├── CarDealerDbContext.cs
    │   └── Entities.csproj
    │
    ├── RepositoryContracts/
    │   ├── ICarRepository.cs
    │   ├── ICustomerRepository.cs
    │   ├── IReservationRepository.cs
    │   └── RepositoryContracts.csproj
    │
    ├── Repositories/
    │   ├── CarRepository.cs
    │   ├── CustomerRepository.cs
    │   ├── ReservationRepository.cs
    │   └── Repositories.csproj
    │
    ├── ServiceContracts/
    │   ├── ICarService.cs
    │   ├── ICustomerService.cs
    │   ├── IReservationService.cs
    │   └── ServiceContracts.csproj
    │
    └── Services/
        ├── CarService.cs
        ├── CustomerService.cs
        ├── ReservationService.cs
        └── Services.csproj
```

---

# Domain Model

The application currently contains three main entities.

```text
Customer
   │
   │ 1
   │
   └─────────── *
              Reservation
                   *
                   │
                   │ 1
                   ▼
                  Car
```

### Car

The `Car` entity represents a vehicle available in the dealership.

Its main properties include:

* `id`
* `manufacturingDate`
* `transmissionType`
* `km`
* `hp`
* `fuelType`
* `vehicleType`
* `model`
* `manufacturer`
* `price`

A car can have multiple reservations.

### Customer

The `Customer` entity contains:

* `id`
* `firstName`
* `lastName`
* `birthDate`
* `address`
* `phoneNumber`
* `email`

A customer can have multiple reservations. Validation attributes such as `[Required]`, `[Phone]`, `[EmailAddress]` and `[StringLength]` are used on the model.

### Reservation

The `Reservation` entity connects a customer and a car.

It contains:

* `ReservationId`
* `ReservationDate`
* `CustomerId`
* `Customer`
* `CarId`
* `Car`
* `PaidAmount`
* `Status`

Reservations also contain expiration logic: a reservation older than seven days is marked as expired by `CheckExpiration()`.

---

# Car Management

The current branch contains the complete repository/service layer for the basic car CRUD workflow.

## Create

A new car is created using `AddCarRequest`.

The request is converted into a `Car` entity and passed to the repository layer.

```text
AddCarRequest
      │
      ▼
  CarService
      │
      ▼
  CarRepository
      │
      ▼
    Database
```

The service exposes:

```csharp
Task<CarResponse> AddCar(AddCarRequest request);
```

The repository exposes:

```csharp
Task<CarResponse> AddCar(Car newCar);
```

## Read

The following read operations are available:

```csharp
GetAllCars()
GetCarById(Guid id)
```

These operations return `CarResponse` DTOs rather than exposing the persistence model directly.

## Update

Existing cars can be updated using `UpdateCarRequest`.

```csharp
Task<CarResponse?> UpdateCar(UpdateCarRequest request);
```

## Delete

Cars can be removed by their ID:

```csharp
Task<bool> DeleteCar(Guid id);
```

The service delegates persistence operations to `ICarRepository`.

---

# Search, Filtering and Sorting

The car service contains additional functionality beyond basic CRUD.

## Search

Cars can be searched using one of the supported properties:

* manufacturer
* model
* vehicle type
* transmission type
* fuel type
* mileage
* price

The search uses case-insensitive string matching.

```csharp
SearchingCar(string searchingParameter, string? searchingValue)
```

The supported searchable properties are maintained in the `CarService` property mapping.

## Filtering

`CarFilter` supports filtering by:

* transmission type
* fuel type
* vehicle type
* mileage range
* price range

```csharp
FilteringCars(CarFilter carFilter, List<CarResponse> cars)
```

The mileage and price filters use `RangeFilter`, while the enum-based properties are optional.

## Sorting

Cars can be sorted using:

* manufacturer
* model
* vehicle type
* transmission type
* fuel type
* mileage
* price

Both ascending and descending sorting are supported through the `SortingDirection` enum.

```csharp
Sorter(
    string? sortingProperty,
    SortingDirection? sortingDirection,
    List<CarResponse?>? cars
)
```

If no sorting property is supplied, the default ordering is by manufacturer.

---

# Reservation-aware Inventory

The car service contains a method for retrieving cars that are not currently associated with a reservation:

```csharp
GetUnreservedCars(List<CarResponse> cars)
```

The method retrieves all reservations and removes cars whose IDs occur in the reservation list.

This allows the application to distinguish between cars currently available and cars associated with a reservation.

---

# DTOs

DTOs are located in:

```text
Entities/DTOs/
```

They separate application requests/responses from the database entities.

Current DTOs include:

| DTO                        | Purpose                                 |
| -------------------------- | --------------------------------------- |
| `AddCarRequest`            | Data required to create a car           |
| `UpdateCarRequest`         | Data required to update a car           |
| `CarResponse`              | Car data returned to application layers |
| `CarFilter`                | Car filtering criteria                  |
| `RangeFilter`              | Numeric range filtering                 |
| `RequestAddCustomer`       | Customer creation request               |
| `UpdateCustomerRequest`    | Customer update request                 |
| `ResponseCustomer`         | Customer response                       |
| `RequestAddNewReservation` | Reservation creation request            |
| `ResponseReservation`      | Reservation response                    |

The current branch contains these DTOs in the `Entities` project.

---

# Enums

The application uses enums for several domain concepts:

```text
Entities/Enums/
```

Current enums include:

* `FuelType`
* `ReservationStatus`
* `SortingDirection`
* `TransmissionType`
* `VehicleType`

For example, `FuelType` currently contains:

* `Benzin`
* `Diesel`
* `HybridPetrolElectric`
* `HybridDieselElectric`

The `Extensions` directory contains `EnumExtensions.cs`, which provides helper functionality for working with enum values.

---

# Repository Layer

The repository layer contains the concrete data-access implementations.

```text
Repositories/
├── CarRepository.cs
├── CustomerRepository.cs
└── ReservationRepository.cs
```

Repository interfaces are defined separately:

```text
RepositoryContracts/
├── ICarRepository.cs
├── ICustomerRepository.cs
└── IReservationRepository.cs
```

For example, `ICarRepository` defines the following operations:

```csharp
GetAllCars()
AddCar()
UpdateCar()
DeleteCar()
GetCarById()
```

The service layer depends on these interfaces rather than directly depending on the concrete repository implementation.

---

# Service Layer

The service layer contains the application's business logic.

```text
Services/
├── CarService.cs
├── CustomerService.cs
└── ReservationService.cs
```

Corresponding interfaces are located in:

```text
ServiceContracts/
├── ICarService.cs
├── ICustomerService.cs
└── IReservationService.cs
```

`ICarService` contains both CRUD operations and car-specific functionality such as searching, filtering, sorting and retrieving unreserved cars.

---

# ASP.NET Core MVC Layer

The web application is located in:

```text
CarDealerManagement/CarDealerManagement/
```

## Controllers

The current controllers are:

```text
Controllers/
├── CustomerController.cs
├── MainController.cs
└── ReservationController.cs
```

The MVC layer uses the registered services to handle application requests and render the corresponding Razor views.

## Views

The project currently contains view folders for:

```text
Views/
├── Customer/
├── Main/
├── Reservation/
└── Shared/
```

It also contains:

* `_ViewImports.cshtml`
* `_ViewStart.cshtml`

---

# Dependency Injection

Application dependencies are registered in `Program.cs`.

The application registers:

```text
ICarService         → CarService
ICarRepository      → CarRepository

ICustomerService    → CustomerService
ICustomerRepository → CustomerRepository

IReservationService    → ReservationService
IReservationRepository → ReservationRepository
```

Entity Framework Core is registered using `CarDealerDbContext` and SQL Server.

---

# Database

The application uses:

* Entity Framework Core
* SQL Server
* `CarDealerDbContext`

The context contains:

```csharp
DbSet<Car> Cars
DbSet<Customer> Customers
DbSet<Reservation> Reservations
```

## Relationships

Entity Framework Core configures the following relationships:

```text
Customer 1 ─────── * Reservation * ─────── 1 Car
```

A reservation references one customer and one car, while both customers and cars can have multiple reservations.

## Seed Data

`CarDealerDbContext.OnModelCreating()` contains seed data for:

* customers
* cars

The seed data is inserted using Entity Framework Core's `HasData()` functionality.

---

# Configuration

The application contains:

```text
CarDealerManagement/
├── appsettings.json
└── appsettings.Development.json
```

The current `appsettings.json` contains a placeholder connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnectionString": "YOUR DEFAULT CONNECTION STRING"
  }
}
```

### Important

The current `Program.cs` reads the configuration using:

```csharp
builder.Configuration.GetValue<string>("ConnectionString")
```

while `appsettings.json` defines:

```text
ConnectionStrings:DefaultConnectionString
```

Therefore, the connection-string configuration currently needs to be aligned before the application can reliably connect to SQL Server.

A recommended configuration is to change the application registration to use:

```csharp
builder.Configuration.GetConnectionString("DefaultConnectionString")
```

and keep the connection string under:

```json
{
  "ConnectionStrings": {
    "DefaultConnectionString": "YOUR SQL SERVER CONNECTION STRING"
  }
}
```

This README intentionally documents the current state instead of pretending that these two configuration keys already match.

---

# Getting Started

## Prerequisites

Install the following:

* [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
* SQL Server
* Visual Studio 2022 or another .NET-compatible IDE
* Git

## Clone the repository

```bash
git clone https://github.com/Zokni1Coder/CarDealerManagement.git
cd CarDealerManagement
```

## Checkout the current branch

```bash
git checkout feature/car-crud
```

## Restore dependencies

```bash
dotnet restore
```

## Build the solution

```bash
dotnet build
```

## Configure SQL Server

Create a SQL Server database and configure the application's connection string.

Before running the application, make sure the configuration key used by `Program.cs` and the key in `appsettings.json` are aligned as described in the [Configuration](#configuration) section.

## Run the application

From the web project directory:

```bash
cd CarDealerManagement/CarDealerManagement
dotnet run
```

The application will start using the ASP.NET Core development server.

---

# Entity Framework Core Migrations

Entity Framework Core migrations are stored in:

```text
Entities/Migrations/
```

The repository contains the database migration history required to create/update the database schema.

After configuring the database connection, migrations can be applied using:

```bash
dotnet ef database update
```

If the Entity Framework Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

---

# File-by-File Overview

## Root

| File                      | Description                                           |
| ------------------------- | ----------------------------------------------------- |
| `CarDealerManagement.sln` | Visual Studio solution containing all project modules |
| `README.md`               | Project documentation                                 |

## Web Application

| File / Directory                                   | Description                                                                        |
| -------------------------------------------------- | ---------------------------------------------------------------------------------- |
| `CarDealerManagement/Program.cs`                   | Application startup, dependency injection and EF Core configuration                |
| `CarDealerManagement/CarDealerManagement.csproj`   | Web project configuration and NuGet dependencies                                   |
| `CarDealerManagement/appsettings.json`             | Main application configuration                                                     |
| `CarDealerManagement/appsettings.Development.json` | Development-specific configuration                                                 |
| `CarDealerManagement/SellingHistory.txt`           | Text file present in the current project for selling-history related functionality |
| `Controllers/`                                     | MVC controllers                                                                    |
| `Views/`                                           | Razor views                                                                        |
| `wwwroot/`                                         | Static web assets                                                                  |
| `Properties/`                                      | ASP.NET Core project launch configuration                                          |

## Entities

| File                    | Description                                           |
| ----------------------- | ----------------------------------------------------- |
| `Car.cs`                | Car domain entity                                     |
| `Customer.cs`           | Customer domain entity                                |
| `Reservation.cs`        | Reservation domain entity                             |
| `CarDealerDbContext.cs` | EF Core database context, relationships and seed data |
| `Entities.csproj`       | Entity project configuration                          |

## DTOs

| File                          | Description                |
| ----------------------------- | -------------------------- |
| `AddCarRequest.cs`            | Create-car request model   |
| `UpdateCarRequest.cs`         | Update-car request model   |
| `CarResponse.cs`              | Car response model         |
| `CarFilter.cs`                | Car filtering criteria     |
| `RangeFilter.cs`              | Numeric range filter       |
| `RequestAddCustomer.cs`       | Create-customer request    |
| `UpdateCustomerRequest.cs`    | Update-customer request    |
| `ResponseCustomer.cs`         | Customer response          |
| `RequestAddNewReservation.cs` | Create-reservation request |
| `ResponseReservation.cs`      | Reservation response       |

## Enums

| File                           | Description                  |
| ------------------------------ | ---------------------------- |
| `FuelType.cs`                  | Supported fuel types         |
| `ReservationStatus.cs`         | Reservation states           |
| `SortingDirection.cs`          | Ascending/descending sorting |
| `TransmissionType.cs`          | Transmission types           |
| `VehicleType.cs`               | Vehicle categories           |
| `Extensions/EnumExtensions.cs` | Enum-related helper methods  |

## Repository Contracts

| File                         | Description                               |
| ---------------------------- | ----------------------------------------- |
| `ICarRepository.cs`          | Car data-access contract                  |
| `ICustomerRepository.cs`     | Customer data-access contract             |
| `IReservationRepository.cs`  | Reservation data-access contract          |
| `RepositoryContracts.csproj` | Repository contract project configuration |

## Repositories

| File                       | Description                            |
| -------------------------- | -------------------------------------- |
| `CarRepository.cs`         | Car data-access implementation         |
| `CustomerRepository.cs`    | Customer data-access implementation    |
| `ReservationRepository.cs` | Reservation data-access implementation |
| `Repositories.csproj`      | Repository project configuration       |

## Service Contracts

| File                      | Description                            |
| ------------------------- | -------------------------------------- |
| `ICarService.cs`          | Car business-logic contract            |
| `ICustomerService.cs`     | Customer business-logic contract       |
| `IReservationService.cs`  | Reservation business-logic contract    |
| `ServiceContracts.csproj` | Service contract project configuration |

## Services

| File                    | Description                                                                          |
| ----------------------- | ------------------------------------------------------------------------------------ |
| `CarService.cs`         | Car business logic, CRUD, search, filtering, sorting and reservation-aware filtering |
| `CustomerService.cs`    | Customer business logic                                                              |
| `ReservationService.cs` | Reservation business logic                                                           |
| `Services.csproj`       | Service project configuration                                                        |

---

# Current Limitations

The current branch is still under development.

Notable limitations in the current implementation include:

* The connection-string key used by `Program.cs` does not currently match the key defined in `appsettings.json`.
* Automated tests are not currently included in the solution.
* Authentication and authorization are not implemented.
* There is no dedicated REST API project; the current application uses ASP.NET Core MVC.
* Pagination is not currently implemented for the car collection.
* Error handling and validation can be further improved.
* The current car-search implementation operates on the retrieved car collection rather than providing a dedicated database-level search query.
* The application contains some development/demo data in `CarDealerDbContext`.

---

# Future Improvements

Possible future development directions include:

* Fix and standardize database configuration.
* Add unit tests for services and repositories.
* Add integration tests for Entity Framework Core.
* Introduce stronger input validation.
* Improve exception handling and user-facing error messages.
* Add pagination to inventory queries.
* Move filtering, searching and sorting to database-level queries.
* Add authentication and authorization.
* Add role-based access control.
* Extend the sales workflow.
* Improve reservation lifecycle management.
* Add automated CI/CD.
* Add Docker support.
* Improve UI/UX and responsive design.
* Add API endpoints if a separate API layer is required.

---

# Development Status

Current branch:

```text
feature/car-crud
```

The main focus of this branch is the implementation of the **Car CRUD and inventory management functionality**, together with supporting search, filtering, sorting and reservation-aware operations.

The project is suitable as a learning project and as a demonstration of:

* C#
* .NET 9
* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* layered architecture
* repository pattern
* service layer
* dependency injection
* DTO-based application design
* basic domain modelling
