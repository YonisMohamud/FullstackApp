# FullstackApp — Ergänzningar

Detta paket innehåller kompletterande filer för projektet `FullstackApp` så att det uppfyller kurskravens minimala G-kriterier för CI, dokumentation, frontend-starter, tester och ett SQL-skript.

Innehåll i mappen `complement`:
- `.github/workflows/dotnet.yml` — GitHub Actions för `dotnet restore/build/test`.
- `README.md` — denna fil med startinstruktioner.
- `client/` — enkel React-starter (Vite) med 4 vyer.
- `Tests/ProjectServiceTests.cs` — xUnit-tester (8 tester) för `ProjectService`.
- `sql/create_tables.sql` — SQL-script för att skapa tabeller lokalt.

Snabbstart (backend)

1. Se till att du har SQL Server (LocalDB eller full SQL Server) och en connection string i `Api/appsettings.json` eller `Api/Program.cs`.
2. Kör migrationer eller exekvera `sql/create_tables.sql` i SSMS.
3. Bygg och kör API:

```powershell
dotnet restore
dotnet build
cd Api
dotnet run
```

Frontend (client)

1. Gå till `client` och installera:

```bash
cd client
npm install
npm run dev
```

Tester

Kör tester med:

```powershell
dotnet test
```

Endpoints

Se `Api/Controllers/ProjectsController.cs` i originalrepo för CRUD-endpoints: `GET /api/projects`, `GET /api/projects/{id}`, `POST /api/projects`, `PUT /api/projects/{id}`, `DELETE /api/projects/{id}`.

Kända begränsningar

- EF Core-migrationerna ingår inte automatiskt; antingen kör `dotnet ef migrations add Initial` mot projektet eller använd `sql/create_tables.sql`.
- React-starter är minimal och behöver anpassning.
