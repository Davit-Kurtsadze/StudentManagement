# Student Management (ASP.NET Core MVC + Web API + EF Core + SQL Server)

Students table based on the Akademi Figma design, with search (filter), sorting (OrderBy) and pagination.

## Run

Requires the .NET 8 SDK.

```bash
dotnet restore
dotnet run
```

Open the URL printed in the console (e.g. http://localhost:5000). The database `StudentManagementDb`
is created automatically and filled with 100 test students on first start.

## Structure

| Layer | Files |
|---|---|
| Model | `Models/Student.cs`, `StudentDto.cs`, `StudentQueryParameters.cs`, `PagedResult.cs` |
| Database (EF Core + SQL Server) | `Data/AppDbContext.cs`, `Data/DbSeeder.cs` |
| Repository pattern | `Repositories/IRepository.cs`, `Repository.cs`, `IStudentRepository.cs`, `StudentRepository.cs` |
| Web API | `Controllers/Api/StudentsController.cs` |
| MVC | `Controllers/StudentsController.cs`, `Views/Students/Index.cshtml`, `wwwroot/js/students.js` |

## API

`GET /api/students?filter=sam&orderBy=birthDate&direction=desc&pageNumber=1&pageSize=6`

| Parameter | Description |
|---|---|
| `filter` | search by first name / last name (several words allowed) |
| `orderBy` | `firstName`, `lastName`, `birthDate`, `id`, `parentName`, `city`, `grade` (`birthDate_desc` suffix also works) |
| `direction` | `asc` (default) or `desc` |
| `pageNumber`, `pageSize` | pagination (default 1 and 6, max page size 100) |

Also available: `GET /api/students/{id}`, `POST`, `PUT /api/students/{id}`, `DELETE /api/students/{id}`.

## SQL Server connection

Edit `ConnectionStrings:DefaultConnection` in `appsettings.json`. Default is LocalDB (installed with Visual Studio):

```
Server=(localdb)\MSSQLLocalDB;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True
```

For a full SQL Server instance use e.g. `Server=localhost;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True`
(or `User Id=sa;Password=...` for SQL authentication).
