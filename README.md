# Chandni Backend Assignment -- Hotel Booking API

## Overview

This project implements a backend module where B2B agents can:

-   Register
-   Login (JWT authentication)
-   Search hotels (3rd-party API integration)
-   Book hotels (end-to-end booking workflow)

Built using:

-   .NET 8 Web API
-   SQL Server
-   Entity Framework Core
-   Clean Architecture
-   JWT Authentication
-   Repository Pattern
-   Global Exception Middleware

------------------------------------------------------------------------

## Architecture

Domain\
Application\
Infrastructure\
Persistent\
WebApi

Responsibilities:

-   Domain → Entities + Business Rules\
-   Application → Interfaces, DTOs, Wrappers, Services\
-   Infrastructure → External API integration, Security\
-   Persistent → EF Core + Repository implementations\
-   WebApi → Controllers + Middleware + DI configuration

------------------------------------------------------------------------

## Database Setup

Update connection string in appsettings.json:

"ConnectionStrings": { "DefaultConnection":
"Server=.;Database=ChandniAssignmentDb;Trusted_Connection=True;TrustServerCertificate=True"
}

Run Migration:

Add-Migration InitialCreate -StartupProject WebApi -Project Persistent\
Update-Database -StartupProject WebApi -Project Persistent

------------------------------------------------------------------------

## Authentication Flow

POST /api/agent/register\
POST /api/agent/login

Use token in Swagger:

Bearer {your_token}

------------------------------------------------------------------------

## Hotel Endpoints

GET /api/hotels/search

Parameters: - city - checkIn - checkOut - guests

POST /api/hotels/book

Flow: 1. Validate Agent\
2. Create Pending Booking\
3. Call external API (simulated)\
4. Update Booking Status\
5. Store raw API response\
6. Create audit log

------------------------------------------------------------------------

## Audit Logging

Logs stored in AuditLogs table:

-   REGISTER_SUCCESS\
-   LOGIN_SUCCESS\
-   LOGIN_FAILED\
-   BOOKING_CREATED\
-   BOOKING_CONFIRMED\
-   BOOKING_FAILED

------------------------------------------------------------------------

## Global Exception Handling

Custom middleware handles:

-   DomainException → 400\
-   Unexpected errors → 500

Returns consistent ApiResponse format.

------------------------------------------------------------------------

## API Response Format

{ "success": true, "message": "Booking confirmed", "data": {},
"statusCode": 200 }

------------------------------------------------------------------------

## External API Integration

HotelBeds API integration structure implemented via HttpClient.

Due to third-party signature requirements (X-Signature, Timestamp,
SHA256 hashing), external API call is simulated for demonstration
purposes.

Architecture supports real integration by updating Infrastructure layer.

------------------------------------------------------------------------

## Assumptions

-   External API signature generation abstracted\
-   Single occupancy room assumed\
-   Booking price simulated for demo\
-   Unit of Work pattern intentionally avoided to prevent
    overengineering

------------------------------------------------------------------------

## How To Run

1.  Clone repository\
2.  Update connection string\
3.  Run migration\
4.  Run WebApi\
5.  Open Swagger\
6.  Register → Login → Authorize\
7.  Test search and booking

------------------------------------------------------------------------

## Features Implemented

-   Clean Architecture\
-   Repository Pattern\
-   JWT Authentication\
-   Secured endpoints\
-   Structured API response wrapper\
-   Audit Logging\
-   Global Exception Middleware

------------------------------------------------------------------------
