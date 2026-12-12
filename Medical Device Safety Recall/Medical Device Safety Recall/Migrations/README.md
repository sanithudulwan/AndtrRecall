# EF Core migrations

This project is configured to apply migrations automatically at startup when migration classes exist. The uploaded source did not contain a generated migration, so this folder intentionally contains setup guidance rather than a fabricated migration.

From Visual Studio Package Manager Console (select this project as Default project):

```powershell
Add-Migration InitialCreate
Update-Database
```

Before creating the first migration, back up and delete the existing `MedicalDeviceSafetyRecallDB` LocalDB database if it was previously created by `EnsureCreated()`. `EnsureCreated` and migrations must not be mixed against the same existing database. Commit the generated `.cs` migration files and model snapshot to source control.

CLI alternative from this project directory (after installing the EF tool):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
```
