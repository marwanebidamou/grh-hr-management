# GRH: HR Management

A small web app for managing employees, services, divisions and job roles. GRH stands for "Gestion des ressources humaines". I built it as a student mini project in February and March 2017. The interface is in French.

## Features

- Add employees and assign them to a service
- Manage divisions, services and job roles

The project is unfinished. The employee search page is incomplete, some menu links go nowhere, and the home page still has template content.

## Built with

- ASP.NET Web Forms in C#, .NET Framework 4.5.1
- SQL Server, accessed with ADO.NET and stored procedures
- Bootstrap 3 and jQuery 3.1.1

## Running it

You need Windows, Visual Studio and SQL Server. The other packages are restored with NuGet.

The database script is not included, so the app does not run as it is. The connection string is in both `GRH/Web.config` and `GRH/App_Data/classes/DAL.cs`.

## Credits

The home page is based on a Start Bootstrap template.
