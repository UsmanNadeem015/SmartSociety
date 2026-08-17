

# SmartSociety

SmartSociety is a Smart Community Management System built with ASP.NET Core MVC, .NET 10, Entity Framework Core, and SQL Server Express.

## Setup

### Requirements

- Visual Studio 2022
- .NET 10 SDK
- SQL Server Express
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/SmartSociety.git

Open the project in Visual Studio.

2. Restore Packages

Visual Studio should restore the NuGet packages automatically.

If needed, run:

dotnet restore

3. Configure the Database

Open:

appsettings.json

Check the SQL Server connection string and make sure it matches your SQL Server Express instance.

4. Create the Database

Open Visual Studio's:

Tools → NuGet Package Manager → Package Manager Console

Run:

Update-Database

This will create the database and all required tables using the existing migrations.

5. Run the Project

Press:

Ctrl + F5

or click the Run button in Visual Studio.

The application will open in your browser.

Default Admin Login

Email: admin@smartsociety.com
Password: Admin@123

6. Create Test Data

The database starts empty except for the default Admin account and system roles.

After setup, log in as Admin and create the required test data such as:

- Residents
- Flats
- Guard accounts
- Maintenance Staff accounts
- Amenities
- Bills
- Notices
- Polls

This is only required when setting up the project on a new machine.
