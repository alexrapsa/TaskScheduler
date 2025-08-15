# TaskScheduler
Open MSSQL Server and create a database "ScheduledTaskDb"
Open the project solution and in appsettings.json file update the Server and  Database in "DefaultConnection" section

Run these commands in Package Manager Console

dotnet tool install --global dotnet-ef
Add-Migration InitialCreate
Update-Database

Create a build for deployment then deploy to your server(IIS)
