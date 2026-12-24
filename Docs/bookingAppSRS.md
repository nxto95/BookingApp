# Booking API: System Requirements Specifications

Draft v1 · 22 December 2026

## Overview

A REST API for booking time slots on shared resources (for example rooms, courts or equipment). It is a single monolith built with ASP.NET Web API controllers, Entity Framework Core and PostgreSQL. No front end is included in this version.

## User roles

| Role  | Can do                                                            |
| ----- | ----------------------------------------------------------------- |
| Guest | Register, log in, browse resources and available slots            |
| User  | Everything a guest can, plus create, view and cancel own bookings |
| Admin | Manage resources and time slots, view and cancel any booking      |

## Functional requirements

| ID    | Requirement                                                 | Priority |
| ----- | ----------------------------------------------------------- | -------- |
| FR-01 | A visitor can register with email and password              | Must     |
| FR-02 | A registered user can log in and receive an access token    | Must     |
| FR-03 | Protected routes are restricted by role                     | Must     |
| FR-04 | An admin can create, update and deactivate resources        | Must     |
| FR-05 | An admin can create and remove time slots for a resource    | Must     |
| FR-06 | Anyone can list resources and their available slots         | Must     |
| FR-07 | A user can book an available slot                           | Must     |
| FR-08 | A user can list and cancel their own bookings               | Must     |
| FR-09 | An admin can list and cancel any booking                    | Should   |
| FR-10 | Lists support pagination and filtering by date and resource | Should   |

## Business rules

- A slot can have only one active booking, including when two requests arrive at the same moment.
- A slot’s end time must be after its start time.
- Slots of the same resource must not overlap.
- Past slots cannot be booked.
- A cancelled booking frees the slot and stays in the history.

## Data model

| Entity   | Main fields                                                      |
| -------- | ---------------------------------------------------------------- |
| User     | Id, Email, PasswordHash, Role (managed by ASP.NET Core Identity) |
| Resource | Id, Name, Description, IsActive                                  |
| TimeSlot | Id, ResourceId, StartsAt, EndsAt                                 |
| Booking  | Id, TimeSlotId, UserId, Status, CreatedAt, CancelledAt           |

## Non-functional requirements

- Security: passwords are hashed, traffic uses HTTPS, input is validated, and secrets stay out of the repository.
- Errors: responses use standard HTTP status codes and the Problem Details format.
- Time: all times are stored in UTC.
- Testing: unit tests for business rules and integration tests for the main endpoints.
- Deployment: the API and PostgreSQL start together with Docker Compose.
- Documentation: OpenAPI description and a README with setup steps.

## Out of scope

Payments, email or SMS notifications, recurring bookings and a web or mobile front end.

## System design decisions

| Area              | Decision                                                                    | Why                                                    | Alternative not chosen                                    |
| ----------------- | --------------------------------------------------------------------------- | ------------------------------------------------------ | --------------------------------------------------------- |
| Architecture      | Single monolith, one deployable API                                         | Simple to build, test and explain                      | Microservices                                             |
| Code structure    | Controllers, then services, then EF Core DbContext                          | Keeps controllers thin and business rules testable     | Extra repository layer, since DbContext already covers it |
| API style         | REST with controllers and request/response DTOs                             | Entities are not exposed to clients                    | Returning entities directly                               |
| Database          | PostgreSQL with EF Core migrations                                          | Relational data with strong constraints                | NoSQL store                                               |
| Authentication    | ASP.NET Core Identity for users, JWT bearer tokens issued by the API        | Identity handles password hashing and roles            | Hand-written user management                              |
| Authorization     | Roles (User, Admin) plus an ownership check on bookings                     | A user must not access another user’s booking          | Roles only                                                |
| Double booking    | Unique index on Booking.TimeSlotId for active bookings; return 409 Conflict | The database stays correct under simultaneous requests | Checking availability in code only                        |
| Overlapping slots | PostgreSQL exclusion constraint per resource                                | Enforced even if the code has a bug                    | Code check only                                           |
| Deletion          | Cancel or deactivate instead of deleting bookings and resources             | History is preserved                                   | Hard delete                                               |
| Errors            | Central exception handling with Problem Details                             | One consistent error format                            | try/catch in every controller                             |
| Testing           | xUnit, with integration tests against real PostgreSQL in Testcontainers     | Tests the real constraints                             | EF Core in-memory provider                                |
| Running           | Docker Compose for API and database                                         | One command to start                                   | Manual local setup                                        |

## Security concerns

| Risk                       | What could happen                                                 | Mitigation                                                                  |
| -------------------------- | ----------------------------------------------------------------- | --------------------------------------------------------------------------- |
| Broken object-level access | A user reads or cancels another user’s booking by changing the ID | Check ownership on every booking endpoint and test for it                   |
| Role escalation            | A client sends a role during registration and becomes admin       | Never accept role from the request; seed the first admin from configuration |
| Password guessing          | Repeated login attempts succeed                                   | Enable Identity lockout and rate limit the auth routes                      |
| Leaked signing key         | Anyone can forge tokens                                           | Keep the key in user secrets or environment variables, never in Git         |
| Stolen token               | An attacker acts as the user until it expires                     | Short expiry and HTTPS only                                                 |
| Account discovery          | Error messages reveal which emails are registered                 | Use the same message for any failed login                                   |
| Exposed database           | PostgreSQL is reachable from outside                              | Do not publish its port in deployment; use a strong password                |
| Sensitive logs             | Passwords or tokens end up in log files                           | Never log request bodies on auth routes or authorization headers            |
| Resource abuse             | One user books every slot or requests huge lists                  | Limit active bookings per user and cap page size                            |

## Improvement tips

After the core version works, in this order:

- Add a GitHub Actions workflow that builds and runs the tests on every push.
- Deploy it and link the live API documentation from your CV and README.
- Add refresh tokens with revocation, so users can be logged out.
- Add health checks and structured logging.
- Add email confirmation and password reset.
