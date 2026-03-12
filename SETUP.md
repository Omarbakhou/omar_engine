# Setup Instructions

## Database Migration for Identity

After adding ASP.NET Core Identity, you need to create and apply a migration to add the Identity tables to your database.

### Steps:

1. **Install EF Core Tools** (if not already installed):
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Create Migration**:
   ```bash
   dotnet ef migrations add AddIdentity
   ```

3. **Apply Migration**:
   ```bash
   dotnet ef database update
   ```

### Alternative: Using Package Manager Console in Visual Studio

1. Open Package Manager Console
2. Run: `Add-Migration AddIdentity`
3. Run: `Update-Database`

## First Run

1. Run the application: `dotnet run`
2. Navigate to `/Account/Register` to create your first user account
3. Login with your credentials
4. You'll now have access to all protected features:
   - Dashboard
   - Studios management
   - Games management
   - Players management
   - Player-Game associations
   - Advanced filtering

## Features Added

### ✅ User Authentication
- Login/Register functionality
- ASP.NET Core Identity integration
- Protected routes (all controllers require authentication)

### ✅ Player-Game Associations
- View games owned by each player
- Add games to players
- Remove games from players
- Purchase date tracking

### ✅ Advanced Filtering

**Games:**
- Filter by genre
- Filter by studio
- Filter by Metacritic score range
- Filter by release date range
- Search by title, genre, or studio name

**Players:**
- Filter by level range
- Filter by whether they own games
- Search by player name

**Studios:**
- Filter by country
- Search by studio name or country

