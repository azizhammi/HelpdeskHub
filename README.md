# HelpdeskHub

A web-based helpdesk ticket management system built with **ASP.NET Core MVC**, **C#**, and **SQL Server**.

HelpdeskHub helps organizations manage support requests through a role-based ticket management system. Users can create and track tickets, support agents can manage assigned tickets, and administrators can oversee the entire support workflow.

## Features

### Ticket Management
- Create and submit support tickets.
- View ticket details.
- Search tickets by title.
- Filter tickets by status, priority, and category.
- Update ticket statuses.
- Store ticket information in SQL Server.

### Authentication and Authorization
- User registration and login.
- Secure authentication using ASP.NET Core Identity.
- Role-based access control.

### User Roles

| Role | Permissions |
|---|---|
| User | Create tickets and view or manage their own tickets. |
| Support Agent | View and update tickets assigned to them. |
| Admin | View all tickets, manage assignments, and manage support agents. |

### Admin Dashboard
- Overview of all support tickets.
- Ticket statistics.
- Visual charts for ticket status, priority, and category.
- Assign and unassign tickets.
- Promote and demote support agents.

### Security
- Users cannot access other users' tickets.
- Support agents can only access tickets assigned to them.
- Administrative pages are restricted to administrators.
- Server-side validation and authorization checks.

## Technologies Used

- **Backend:** C#, ASP.NET Core MVC
- **Frontend:** HTML, CSS, Bootstrap, JavaScript
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Authentication:** ASP.NET Core Identity
- **Charts:** Chart.js
- **Testing:** xUnit, ASP.NET Core MVC Testing, EF Core InMemory
- **Tools:** Visual Studio Code, Git, GitHub

## Getting Started

### Prerequisites

Make sure you have installed:

- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio (optional)
- Git

### Installation

1. Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/HelpdeskHub.git
```

2. Navigate to the project directory:

```bash
cd HelpdeskHub
```

3. Configure your SQL Server connection string in `appsettings.json`.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=HelpdeskHubDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Adjust the server name and authentication settings to match your SQL Server installation.

4. Apply Entity Framework Core migrations:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

6. Open the local URL displayed in your terminal.

## Running Tests

The project includes automated tests covering ticket workflows and authorization rules.

Run the tests with:

```bash
dotnet test ./HelpdeskHub.Tests/HelpdeskHub.Tests.csproj
```

The test suite covers:
- Ticket ownership and access restrictions.
- Support agent assignment permissions.
- Administrator access.
- Ticket status updates.
- Invalid status validation.

## Project Structure

```text
HelpdeskHub/
│
├── Controllers/
├── Data/
├── Models/
├── Views/
├── wwwroot/
├── Migrations/
├── HelpdeskHub.Tests/
├── Program.cs
├── appsettings.json
└── README.md
```

## Future Improvements

Potential future enhancements include:
- Ticket comments and conversation history.
- File attachments.
- Email notifications.
- Additional dashboard analytics.

## Author

Developed as a portfolio project to demonstrate skills in backend development, database integration, authentication, authorization, and automated testing using ASP.NET Core.
