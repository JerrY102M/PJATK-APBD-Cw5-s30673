# HospitalApi - APBD Tutorial 8

Aplikacja WebApi w C#/.NET 8 realizująca zadania:

- `GET /api/patients`
- `GET /api/patients?search=...`
- `POST /api/patients/{pesel}/bedassignments`

## 1. Utworzenie bazy danych

W SQL Server utwórz bazę, np. `HospitalDb`, a następnie uruchom skrypt:

```sql
CREATE DATABASE HospitalDb;
GO
USE HospitalDb;
GO
-- tutaj uruchom zawartość Scripts/create.sql
```

## 2. Connection string

W `appsettings.json` ustaw connection string:

```json
"ConnectionStrings": {
  "HospitalDb": "Server=localhost;Database=HospitalDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Dla SQL Server z loginem/hasłem możesz użyć np.:

```json
"HospitalDb": "Server=localhost;Database=HospitalDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True"
```

## 3. Database First / Scaffold

W projekcie są już przygotowane klasy odpowiadające scaffoldowi. Gdy chcesz wykonać scaffold samodzielnie, użyj:

```bash
dotnet tool install --global dotnet-ef

dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools

dotnet ef dbcontext scaffold \
  "Server=localhost;Database=HospitalDb;Trusted_Connection=True;TrustServerCertificate=True" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --context HospitalContext \
  --context-dir Data \
  --output-dir Models \
  --force
```

## 4. Uruchomienie

```bash
dotnet restore
dotnet run
```

Swagger będzie dostępny w środowisku developerskim pod `/swagger`.

## Przykładowy POST

```http
POST /api/patients/90010112345/bedassignments
Content-Type: application/json
```

```json
{
  "from": "2026-05-20T14:00:00",
  "to": "2026-05-30T10:00:00",
  "bedType": "Standard",
  "ward": "Kardiologia"
}
```

Pole `to` może być pominięte lub mieć wartość `null`.
