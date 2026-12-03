# HelpDesk API

ASP.NET Core Web API using PostgreSQL, EF Core/Npgsql, and JWT bearer authentication.

## Roles and ticket rules
- **Admin:** list and view all tickets, manage priority/category/status, assign tickets to valid Technician accounts, and manage users.
- **Employee:** create tickets; list, view, edit the title/description of, and delete only their own tickets.
- **Technician:** list and view only tickets assigned to them; update the status of assigned tickets; cannot create or delete tickets.

Ticket list, detail, and assignment responses are projected to `TicketResponseDto`. EF navigation properties are not returned, preventing circular serialization and accidental exposure of user password hashes.

## Ticket fields
- Status: `Pending`, `InProgress`, `Resolved`
- Priority: `Low`, `Medium`, `High`, `Critical`
- Category: `Hardware`, `Software`, `Network`, `Access`, `Other`

Assigning a pending ticket automatically moves it to `InProgress`. Assignment validates that the selected account exists and has the Technician role.

## Configuration and startup
Configure the PostgreSQL connection string, JWT signing key/issuer/audience, and seeded Admin email/password using ASP.NET Core User Secrets. Do not commit secrets or paste JWTs/passwords into source control. Apply existing EF Core migrations, then run the API project. Swagger is enabled in Development.

The React Vite origin `http://localhost:5173` is allowed by the current CORS policy; update it if the frontend runs from a different origin.
