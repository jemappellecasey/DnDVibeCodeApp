# D&D App

React + TypeScript frontend with ASP.NET Core API and Entity Framework Core (SQLite).

## Requirements

- .NET 10 SDK
- Node.js (for the React app)

## Run the app

1. **Start the API** (from this folder):
   ```bash
   cd DnDAPI
   dotnet run
   ```
   API runs at **http://localhost:5102**

2. **Start the React app** (in a second terminal):
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
   App runs at **http://localhost:5173**

3. Open http://localhost:5173 in your browser. The table shows characters from the database.

## Project layout

- **DnDAPI/** – ASP.NET Core Web API with EF Core + SQLite
  - `GET /api/characters` – list all characters
  - `GET /api/characters/{id}` – get a single character
- **frontend/** – Vite + React + TypeScript
- **backend/** – legacy Node.js/Express folder (can be removed; replaced by DnDAPI)

## Database

The SQLite database (`DnDApp.sqlite`) is created in the project root when you run migrations. It includes seed data for 3 sample characters.

To add a new migration after changing models:
```bash
cd DnDAPI
dotnet ef migrations add YourMigrationName
dotnet ef database update
```
