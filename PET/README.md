# Personal Expense Tracker

A Windows Forms personal finance tracker built with Visual Basic and .NET 8. It stores user accounts, income, expenses, savings goals, and shopping-list items in SQL Server.

## Requirements

- Windows
- .NET 8 SDK
- SQL Server Express (or another SQL Server instance)
- A Windows account with permission to access the database

## Database setup

For a new database, open `database/setup.sql` in SQL Server Management Studio and execute it. The script creates the `userreg` database and the tables used by the application.

If you already created the tables using the previous version of the project, execute `database/upgrade-password-storage.sql` first. Existing plaintext passwords are upgraded to PBKDF2 hashes after users enter their correct credentials; account approval is still required to enter the application.

The application defaults to `.\SQLEXPRESS` and the `userreg` database. Override this with the `PET_CONNECTION_STRING` environment variable when using another server:

```powershell
$env:PET_CONNECTION_STRING = 'Data Source=.\SQLEXPRESS;Initial Catalog=userreg;Integrated Security=True;TrustServerCertificate=True'
```

`TrustServerCertificate=True` is for local development. Use a properly trusted SQL Server certificate for production deployments.

## First administrator

Public registration only creates unapproved User accounts. Register a user, then promote that account once using SQL Server Management Studio:

```sql
UPDATE dbo.Users
SET Role = N'Admin', IsApproved = 1
WHERE Username = N'REPLACE_WITH_USERNAME';
```

After signing in as this administrator, use the admin screen to approve other accounts.

## Build and run

From this directory:

```powershell
dotnet restore PET.vbproj
dotnet build PET.vbproj
dotnet run --project PET.vbproj
```

The application is a Windows desktop app and requires a reachable SQL Server database to use its features.

## Password storage

New passwords are stored as salted PBKDF2-SHA256 hashes. The `Password` column in the setup schema is nullable and retained only to upgrade accounts from the earlier plaintext-password version; successful legacy logins move the password into `PasswordHash` and clear the old value.
