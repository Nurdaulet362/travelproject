# Render Deploy (ASP.NET Core + PostgreSQL)

## 1) Build and run locally
```bash
dotnet restore
dotnet build
dotnet run
```

## 2) Push project to GitHub
```bash
git init
git add .
git commit -m "Prepare for Render deploy"
git branch -M main
git remote add origin https://github.com/<YOUR_ACCOUNT>/<YOUR_REPO>.git
git push -u origin main
```

## 3) Create PostgreSQL on Render
Create a PostgreSQL instance and copy one of these:
- `External Database URL` (format `postgresql://...`)
- or separate values (host, db, user, password)

## 4) Create Web Service on Render
- Runtime: `.NET`
- Build Command: `dotnet publish -c Release -o out`
- Start Command: `dotnet out/TravelProject.dll`

## 5) Environment variables (Web Service)
Use one of two options.

Option A (recommended):
- `DATABASE_URL` = value from Render PostgreSQL (`postgresql://...`)

Option B:
- `ConnectionStrings__DefaultConnection` = `Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require`

## 6) Migrations
Migrations are applied automatically on app startup (`Database.Migrate()` is enabled in `Program.cs`).

If you need to create new migration before deploy:
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <MigrationName>
```
