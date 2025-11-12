# Sample ASP.NET Core MVC App for SQL Server

This application demonstrates a simple user interface to input and retrieve data from a Microsoft SQL Server running on a Windows EC2 in AWS. It uses direct SQL commands via Microsoft.Data.SqlClient.

## Features
- Input user data (Name, Email) via a web form
- Insert data into SQL Server
- Fetch and display all user records from SQL Server

## Setup Instructions
1. Update the connection string in `appsettings.json` with your SQL Server details (IP, port, database, username, password).
2. Build and run the application.

## Requirements
- .NET 6 or later
- ASP.NET Core MVC
- Microsoft.Data.SqlClient NuGet package

## Usage
- Navigate to `/User` to input data and view records.

---
This is a sample. Replace connection string and model fields as needed for your use case.
