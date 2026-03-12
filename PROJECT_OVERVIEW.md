# Omar Engine - Comprehensive Project Overview

## Table of Contents
1. [Project Description](#project-description)
2. [Technology Stack](#technology-stack)
3. [Architecture](#architecture)
4. [Database Schema](#database-schema)
5. [Features](#features)
6. [Controllers & Actions](#controllers--actions)
7. [Models & ViewModels](#models--viewmodels)
8. [Views](#views)
9. [Authentication & Authorization](#authentication--authorization)
10. [Filtering System](#filtering-system)
11. [Player-Game Associations](#player-game-associations)
12. [Database Seeding](#database-seeding)
13. [Setup & Installation](#setup--installation)
14. [Usage Guide](#usage-guide)
15. [Project Structure](#project-structure)
16. [Documentation](#documentation)

---

## Project Description

**Omar Engine** is a comprehensive gaming management system built with ASP.NET Core MVC 8.0. It provides a complete solution for managing game studios, video games, players, and their associations. The application features secure user authentication, advanced filtering capabilities, and an analytics dashboard with interactive charts.

### Key Capabilities
- **Studio Management**: Complete CRUD operations for game development studios
- **Game Management**: Manage video games with detailed metadata (title, genre, Metacritic score, release date)
- **Player Management**: Track players and their gaming profiles with level tracking
- **Association Management**: Link players to games they own with purchase date tracking
- **Analytics Dashboard**: Visualize game distribution across studios with interactive charts
- **Advanced Filtering**: Powerful multi-criteria search and filter capabilities across all entities
- **User Authentication**: Secure login/registration system with ASP.NET Core Identity
- **Data Validation**: Client-side and server-side validation with Data Annotations

### Project Status
✅ **Production Ready** - All features implemented and tested
✅ **Database Seeded** - Pre-populated with realistic sample data
✅ **Documentation Complete** - Comprehensive documentation

---

## Technology Stack

### Backend
- **Framework**: ASP.NET Core MVC 8.0
- **Language**: C# (.NET 8.0)
- **ORM**: Entity Framework Core 8.0
- **Database**: SQLite (BaseGaming.db)
- **Authentication**: ASP.NET Core Identity 8.0
- **Migration Tool**: Entity Framework Core Migrations

### Frontend
- **UI Framework**: Bootstrap 5
- **JavaScript Libraries**:
  - jQuery 3.x (DOM manipulation and AJAX)
  - Chart.js 4.4.0 (dashboard visualizations)
  - jQuery Validation (form validation)
  - jQuery Validation Unobtrusive (MVC integration)
- **View Engine**: Razor Pages (.cshtml)
- **CSS**: Bootstrap 5 + Custom site.css

### Development Tools
- **Package Manager**: NuGet
- **Migrations**: Entity Framework Core Migrations
- **IDE Support**: Visual Studio 2022 / Visual Studio Code / Rider
- **Version Control**: Git (with .gitignore configured)

---

## Architecture

### MVC Pattern
The application follows the **Model-View-Controller (MVC)** architectural pattern:

- **Models**: Entity classes representing database tables
  - Located in `Models/` folder
  - Include Data Annotations for validation
  - Navigation properties for relationships

- **Views**: Razor views for UI rendering
  - Located in `Views/` folder
  - Organized by controller
  - Use ViewModels for data transfer

- **Controllers**: Handle HTTP requests and business logic
  - Located in `Controllers/` folder
  - Process user input
  - Coordinate between Model and View
  - Return appropriate responses

- **ViewModels**: Data transfer objects for views
  - Located in `ViewModels/` folder
  - Separate data transfer from entity models
  - Include validation attributes

### Dependency Injection
- Services registered in `Program.cs`
- Controllers receive dependencies via constructor injection
- `AppDbContext` injected into controllers requiring database access
- `UserManager` and `SignInManager` injected for authentication

### Database Context
- `AppDbContext` inherits from `IdentityDbContext<ApplicationUser>`
- Manages all database operations
- Configured with SQLite connection string
- Relationships configured in `OnModelCreating` method

### Data Flow
```
User Action (Browser)
    ↓
HTTP Request
    ↓
Controller (Receives Request)
    ↓
Controller Calls AppDbContext
    ↓
Entity Framework Core (Translates LINQ to SQL)
    ↓
SQLite Database (Executes Query)
    ↓
Results Returned to Controller
    ↓
Controller Creates ViewModel
    ↓
View Rendered with Data
    ↓
HTML Response to Browser
```

---

## Database Schema

### Tables

#### 1. **AspNetUsers** (Identity)
- `Id` (PK, string, GUID)
- `UserName` (string)
- `Email` (string)
- `PasswordHash` (string)
- `SecurityStamp` (string)
- `ConcurrencyStamp` (string)
- `EmailConfirmed` (bool)
- `PhoneNumber` (string, nullable)
- `PhoneNumberConfirmed` (bool)
- `TwoFactorEnabled` (bool)
- `LockoutEnd` (DateTimeOffset?, nullable)
- `LockoutEnabled` (bool)
- `AccessFailedCount` (int)

**Relationships**:
- Many-to-Many with `AspNetRoles` (via `AspNetUserRoles`)

#### 2. **AspNetRoles** (Identity)
- `Id` (PK, string, GUID)
- `Name` (string, nullable)
- `NormalizedName` (string, nullable)
- `ConcurrencyStamp` (string, nullable)

**Relationships**:
- Many-to-Many with `AspNetUsers` (via `AspNetUserRoles`)

#### 3. **AspNetUserRoles** (Identity Junction Table)
- `UserId` (PK, FK → AspNetUsers)
- `RoleId` (PK, FK → AspNetRoles)

#### 4. **Studios**
- `Id` (PK, int, auto-increment)
- `Nom` (string, required) - Studio name
- `Pays` (string, required) - Country

**Relationships**:
- One-to-Many with `Jeux` (one studio has many games)
- Cascade delete: Deleting a studio deletes all its games

#### 5. **Jeux** (Games)
- `Id` (PK, int, auto-increment)
- `Titre` (string, required) - Game title
- `Genre` (string, required) - Game genre (Action, RPG, Platform, etc.)
- `NoteMetacritic` (int, required) - Metacritic score (0-100)
- `DateSortie` (DateTime, required) - Release date
- `StudioId` (FK, int, required) → Studios

**Relationships**:
- Many-to-One with `Studios`
- Many-to-Many with `Joueurs` (via `JoueurJeux`)
- Cascade delete: Deleting a game deletes all associations

#### 6. **Joueurs** (Players)
- `Id` (PK, int, auto-increment)
- `Pseudo` (string, required) - Username/pseudonym
- `Niveau` (int, required) - Player level

**Relationships**:
- Many-to-Many with `Jeux` (via `JoueurJeux`)
- Cascade delete: Deleting a player deletes all associations

#### 7. **JoueurJeux** (Junction Table)
- `Id` (PK, int, auto-increment)
- `JoueurId` (FK, int, required) → Joueurs
- `JeuId` (FK, int, required) → Jeux
- `DateAchat` (DateTime, default: Now) - Purchase date

**Constraints**:
- Unique combination of `JoueurId` and `JeuId` (prevents duplicate associations)
- Cascade delete on both foreign keys
- Index on `(JoueurId, JeuId)` for performance

### Entity Relationships Diagram

```
AspNetUsers (1) ────────< (Many) AspNetUserRoles >─────── (Many) AspNetRoles

Studios (1) ────────< (Many) Jeux
                              │
                              │ Many-to-Many
                              │
Joueurs (1) ────────< (Many) JoueurJeux
```

### Database Migrations
- `20251128220152_CreationDeuxTables` - Initial tables (Studios, Jeux)
- `20251128220938_CreationToisiemeTable` - Added Joueurs table
- `20251208175654_SyncWithDocs` - Added DateSortie, JoueurJeux, and Identity tables

---

## Features

### 1. User Authentication & Authorization

#### Authentication Features
- **User Registration**: Email-based registration with password validation
- **User Login**: Secure login with remember me option
- **Password Requirements**:
  - Minimum 6 characters
  - Requires digit, lowercase, and uppercase
  - Non-alphanumeric characters optional
- **Account Lockout**: 5 failed attempts lock account for 5 minutes
- **Unique Email**: Each user must have a unique email address

#### Authorization
- All controllers (except Home and Account) require authentication
- Unauthenticated users are redirected to login page
- Access denied page for unauthorized access attempts

#### Implementation
- ASP.NET Core Identity framework
- Cookie-based authentication
- Password hashing with secure algorithms
- Session management

### 2. CRUD Operations

#### Studios Management
- **Create**: Add new game development studios
- **Read**: View list and details of studios
- **Update**: Edit studio information
- **Delete**: Remove studios (with cascade to games)

#### Games Management
- **Create**: Add new games with studio selection
- **Read**: View list and details of games
- **Update**: Edit game information
- **Delete**: Remove games

#### Players Management
- **Create**: Add new players
- **Read**: View list and details of players
- **Update**: Edit player information
- **Delete**: Remove players (with cascade to associations)

### 3. Player-Game Associations

#### Features
- **View Associations**: See all games owned by a player
- **Add Games**: Associate games with players via dropdown
- **Remove Games**: Unlink games from players
- **Purchase Date Tracking**: Automatically records when a game is added
- **Prevent Duplicates**: System prevents duplicate associations

#### User Interface
- Detailed view showing:
  - Game title, genre, studio
  - Metacritic score
  - Purchase date
  - Remove button for each game
- Add game form with dropdown of available games
- Game count badge showing total owned games

### 4. Advanced Filtering System

#### Games Filtering
- **Genre Filter**: Dropdown with all available genres
- **Studio Filter**: Dropdown with all studios
- **Metacritic Range**: Min and max score filters
- **Date Range**: Filter by release date (from/to)
- **Search**: Full-text search across title, genre, and studio name
- **Combined Filters**: All filters can be used simultaneously

#### Players Filtering
- **Level Range**: Filter by minimum and maximum level
- **Game Ownership**: Filter by whether player owns games
- **Search**: Search by player name (pseudo)
- **Combined Filters**: Multiple filters can be applied together

#### Studios Filtering
- **Country Filter**: Dropdown with all countries
- **Search**: Search by studio name or country
- **Combined Filters**: Country and search can be combined

#### Filter UI Features
- Collapsible filter cards on each index page
- Clear filters button to reset all filters
- Result count display showing filtered results
- Persistent filter values in form fields

### 5. Analytics Dashboard

#### Features
- **Bar Chart**: Games per studio (horizontal bar chart)
- **Pie Chart**: Distribution percentage by studio
- **Interactive Charts**: Built with Chart.js
- **Real-time Data**: Fetches latest data from database
- **Responsive Design**: Charts adapt to screen size

#### Data Source
- JSON API endpoint: `/Dashboard/GetGamesPerStudio`
- Returns studio names and game counts
- Ordered by game count (descending)

---

## Controllers & Actions

### AccountController
**Purpose**: Handle user authentication

**Actions**:
- `GET Register()` - Display registration form
- `POST Register(RegisterViewModel)` - Process registration
- `GET Login(string? returnUrl)` - Display login form
- `POST Login(LoginViewModel, string? returnUrl)` - Process login
- `POST Logout()` - Sign out user
- `GET AccessDenied()` - Display access denied page

**Authorization**: Public (no `[Authorize]` attribute)

### HomeController
**Purpose**: Landing page and error handling

**Actions**:
- `GET Index()` - Home page
- `GET Privacy()` - Privacy page
- `GET Error()` - Error page

**Authorization**: Public

### DashboardController
**Purpose**: Analytics and reporting

**Actions**:
- `GET Index()` - Dashboard view with charts
- `GET GetGamesPerStudio()` - JSON API for chart data

**Authorization**: Requires authentication (`[Authorize]`)

### StudiosController
**Purpose**: Studio management

**Actions**:
- `GET Index(string? pays, string? searchTerm)` - List studios with filtering
- `GET Details(int? id)` - Studio details
- `GET Create()` - Create form
- `POST Create(Studio)` - Process creation
- `GET Edit(int? id)` - Edit form
- `POST Edit(int id, Studio)` - Process update
- `GET Delete(int? id)` - Delete confirmation
- `POST DeleteConfirmed(int id)` - Process deletion

**Authorization**: Requires authentication (`[Authorize]`)

### JeuxController
**Purpose**: Game management

**Actions**:
- `GET Index(string? genre, int? studioId, int? minMetacritic, int? maxMetacritic, DateTime? dateFrom, DateTime? dateTo, string? searchTerm)` - List games with advanced filtering
- `GET Details(int? id)` - Game details
- `GET Create()` - Create form with studio dropdown
- `POST Create(JeuFormViewModel)` - Process creation
- `GET Edit(int? id)` - Edit form
- `POST Edit(int id, JeuFormViewModel)` - Process update
- `GET Delete(int? id)` - Delete confirmation
- `POST DeleteConfirmed(int id)` - Process deletion

**Authorization**: Requires authentication (`[Authorize]`)

### JoueursController
**Purpose**: Player management and game associations

**Actions**:
- `GET Index(int? minLevel, int? maxLevel, string? searchTerm, bool? hasGames)` - List players with filtering
- `GET Details(int? id)` - Player details with games
- `GET Create()` - Create form
- `POST Create(Joueurs)` - Process creation
- `GET Edit(int? id)` - Edit form
- `POST Edit(int id, Joueurs)` - Process update
- `GET Delete(int? id)` - Delete confirmation
- `POST DeleteConfirmed(int id)` - Process deletion
- `POST AddGame(int joueurId, int jeuId)` - Add game association
- `POST RemoveGame(int joueurId, int jeuId)` - Remove game association

**Authorization**: Requires authentication (`[Authorize]`)

---

## Models & ViewModels

### Entity Models

#### ApplicationUser
- Inherits from `IdentityUser`
- Used for authentication
- Properties: Email, UserName, PasswordHash (inherited from IdentityUser)

#### Studio
- Properties: `Id`, `Nom`, `Pays`
- Navigation: `Jeux` (ICollection<Jeu>)

#### Jeu
- Properties: `Id`, `Titre`, `Genre`, `NoteMetacritic`, `DateSortie`, `StudioId`
- Navigation: `Studio`, `JoueurJeux` (ICollection<JoueurJeu>)

#### Joueurs
- Properties: `Id`, `Pseudo`, `Niveau`
- Navigation: `JoueurJeux` (ICollection<JoueurJeu>)

#### JoueurJeu
- Properties: `Id`, `JoueurId`, `JeuId`, `DateAchat`
- Navigation: `Joueur`, `Jeu`

### ViewModels

#### RegisterViewModel
- `Email` (required, email format)
- `Password` (required, min 6 chars)
- `ConfirmPassword` (required, must match password)

#### LoginViewModel
- `Email` (required, email format)
- `Password` (required)
- `RememberMe` (boolean)

#### JeuFormViewModel
- `Id`, `Titre`, `Genre`, `NoteMetacritic`, `DateSortie`, `StudioId`
- `Studios` (IEnumerable<SelectListItem>)
- Methods: `ToEntity()`, `FromEntity()`

#### JeuFilterViewModel
- Filter properties: `Genre`, `StudioId`, `MinMetacritic`, `MaxMetacritic`, `DateFrom`, `DateTo`, `SearchTerm`
- `Studios` (List<Studio>)
- `Jeux` (List<Jeu>)

#### JoueurFilterViewModel
- Filter properties: `MinLevel`, `MaxLevel`, `SearchTerm`, `HasGames`
- `Joueurs` (List<Joueurs>)

#### StudioFilterViewModel
- Filter properties: `Pays`, `SearchTerm`
- `Studios` (List<Studio>)

---

## Views

### Layout
- **`_Layout.cshtml`**: Main layout with navigation
  - Dark theme (black navbar, green accents)
  - Responsive Bootstrap navigation
  - Login/Logout links based on authentication status
  - User name display when logged in

### Account Views
- **`Login.cshtml`**: Login form with email/password
- **`Register.cshtml`**: Registration form
- **`AccessDenied.cshtml`**: Access denied message

### Dashboard Views
- **`Index.cshtml`**: Dashboard with Chart.js visualizations
  - Bar chart: Games per studio
  - Pie chart: Distribution percentage

### Studios Views
- **`Index.cshtml`**: List with filtering (country, search)
- **`Create.cshtml`**: Create form
- **`Edit.cshtml`**: Edit form
- **`Details.cshtml`**: Studio details
- **`Delete.cshtml`**: Delete confirmation

### Games Views
- **`Index.cshtml`**: List with advanced filtering
- **`Create.cshtml`**: Create form with studio dropdown
- **`Edit.cshtml`**: Edit form with studio dropdown
- **`Details.cshtml`**: Game details
- **`Delete.cshtml`**: Delete confirmation

### Players Views
- **`Index.cshtml`**: List with filtering (level, games owned, search)
- **`Create.cshtml`**: Create form
- **`Edit.cshtml`**: Edit form
- **`Details.cshtml`**: Player details with game associations
  - Shows owned games table
  - Add game form
  - Remove game buttons
- **`Delete.cshtml`**: Delete confirmation

---

## Authentication & Authorization

### Identity Configuration

#### Password Policy
```csharp
RequireDigit: true
RequireLowercase: true
RequireUppercase: true
RequireNonAlphanumeric: false
RequiredLength: 6
```

#### Lockout Policy
```csharp
DefaultLockoutTimeSpan: 5 minutes
MaxFailedAccessAttempts: 5
AllowedForNewUsers: true
```

#### User Policy
```csharp
RequireUniqueEmail: true
```

### Protected Routes

**Requires Authentication**:
- `/Dashboard/*`
- `/Studios/*`
- `/Jeux/*`
- `/Joueurs/*`

**Public Routes**:
- `/Home/*`
- `/Account/Login`
- `/Account/Register`

### Cookie Configuration
- Login path: `/Account/Login`
- Logout path: `/Account/Logout`
- Access denied path: `/Account/AccessDenied`

---

## Filtering System

### Implementation Pattern

All filtering follows a consistent pattern:

1. **Controller Action**: Accepts filter parameters
2. **Query Building**: Builds IQueryable with LINQ filters
3. **ViewModel**: Contains filter values and results
4. **View**: Displays filter form and results

### Filter Types

#### Text Search
- Uses `Contains()` for case-insensitive matching
- Searches across multiple fields (e.g., title, genre, studio)

#### Dropdown Filters
- Populated from distinct database values
- "All" option to clear filter

#### Range Filters
- Numeric ranges (Metacritic score, level)
- Date ranges (release date)

#### Boolean Filters
- Has games / No games filter for players

### Performance Considerations
- Filters use LINQ expressions (executed in database)
- Includes related entities only when needed
- Indexed fields for foreign keys

---

## Player-Game Associations

### Data Model
- Junction table: `JoueurJeux`
- Tracks: Player, Game, Purchase Date
- Unique constraint: One player can own one copy of each game

### User Flow

1. **View Player Details**:
   - Shows all owned games in a table
   - Displays game metadata (title, genre, studio, score)
   - Shows purchase date

2. **Add Game**:
   - Dropdown shows only games not owned by player
   - Select game and submit
   - Purchase date automatically set to current date

3. **Remove Game**:
   - Click remove button next to game
   - Confirmation dialog
   - Association removed from database

### Business Rules
- Cannot add duplicate game to same player
- Removing player deletes all associations (cascade)
- Removing game deletes all associations (cascade)

---

## Database Seeding

### Automatic Seeding
The application includes a database seeder (`Data/DbSeeder.cs`) that automatically populates the database with realistic sample data on first run.

### Seeded Data

#### Studios (10 studios)
- CD Projekt RED (Pologne)
- Rockstar Games (États-Unis)
- Naughty Dog (États-Unis)
- Ubisoft (France)
- FromSoftware (Japon)
- Nintendo EPD (Japon)
- Bethesda Game Studios (États-Unis)
- Square Enix (Japon)
- Capcom (Japon)
- Electronic Arts (États-Unis)

#### Games (20 games)
Popular games including:
- The Witcher 3: Wild Hunt (RPG, 92 Metacritic)
- Grand Theft Auto V (Action, 97 Metacritic)
- Elden Ring (RPG, 96 Metacritic)
- The Legend of Zelda: Breath of the Wild (Action, 97 Metacritic)
- And 16 more games across various genres

#### Players (8 players)
- Various player levels (65-90)
- Realistic usernames (GamerPro, ShadowHunter, etc.)

#### Player-Game Associations (16 associations)
- Pre-configured relationships showing players owning multiple games
- Purchase dates set to realistic values

#### Demo User Account
- **Email**: `demo@omar-engine.com`
- **Password**: `Demo123!`
- Automatically created for demonstration purposes

### Seeder Implementation
- Located in `Data/DbSeeder.cs`
- Called automatically in `Program.cs` on application start
- Only runs if database is empty (prevents duplicate data)
- Uses Entity Framework Core to insert data

---

## Setup & Installation

### Prerequisites
- .NET 8.0 SDK
- SQLite (included with .NET)
- Visual Studio 2022 / Visual Studio Code / Rider (recommended)
- Git (for version control)

### Installation Steps

1. **Clone/Download Project**
   ```bash
   cd omar-engine
   ```

2. **Restore Packages**
   ```bash
   dotnet restore
   ```

3. **Install EF Core Tools** (if not installed)
   ```bash
   dotnet tool install --global dotnet-ef --version 8.0.11
   ```

4. **Apply Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run Application**
   ```bash
   dotnet run
   ```
   The database seeder will automatically populate data on first run.

6. **Access Application**
   - Navigate to: `https://localhost:5001` or `http://localhost:5000`
   - Login with demo account: `demo@omar-engine.com` / `Demo123!`
   - Or register a new account

### Database Configuration

**Connection String** (appsettings.json):
```json
{
  "ConnectionStrings": {
    "MaConnexion": "Data Source=BaseGaming.db"
  }
}
```

**Database File**: `BaseGaming.db` (SQLite)
- Created automatically on first migration
- Located in project root directory
- Pre-seeded with sample data on first run

---

## Usage Guide

### First Time Setup

1. **Run Application**
   - Execute `dotnet run` in project directory
   - Application starts on configured ports
   - Database is automatically seeded with sample data

2. **Login**
   - Use demo account: `demo@omar-engine.com` / `Demo123!`
   - Or register a new account at `/Account/Register`

### Managing Studios

1. **View Studios**
   - Navigate to Studios from navigation menu
   - See list of 10 pre-seeded studios
   - Use filters to find specific studios

2. **Create Studio**
   - Click "Create New"
   - Enter name and country
   - Submit

3. **Filter Studios**
   - Use filter form on Studios index page
   - Filter by country or search by name
   - Click "Apply Filters"

### Managing Games

1. **View Games**
   - Navigate to Games from navigation menu
   - See list of 20 pre-seeded games
   - Use advanced filters to find specific games

2. **Create Game**
   - Click "Create New"
   - Fill in all fields:
     - Title
     - Genre
     - Metacritic score (0-100)
     - Release date
     - Studio (select from dropdown)
   - Submit

3. **Filter Games**
   - Use advanced filter form:
     - Search by title/genre/studio
     - Select genre from dropdown
     - Select studio from dropdown
     - Set Metacritic score range
     - Set release date range
   - Click "Apply Filters"
   - Click "Clear" to reset

### Managing Players

1. **View Players**
   - Navigate to Players from navigation menu
   - See list of 8 pre-seeded players
   - Use filters to find specific players

2. **Manage Player Games**
   - Click "Details" on a player
   - View owned games table
   - **Add Game**: Select from dropdown and click "Add Game"
   - **Remove Game**: Click "Remove" button (with confirmation)

### Using Dashboard

1. **View Analytics**
   - Navigate to Dashboard
   - View bar chart showing games per studio
   - View pie chart showing distribution percentage
   - Charts update automatically with database changes

### Best Practices

1. **Create Studios First**: Before creating games, ensure studios exist
2. **Use Filters**: Leverage filtering to find specific records quickly
3. **Check Associations**: View player details to see game ownership
4. **Regular Backups**: Backup `BaseGaming.db` file regularly

---

## Project Structure

```
omar-engine/
├── Controllers/
│   ├── AccountController.cs       # Authentication
│   ├── DashboardController.cs      # Analytics
│   ├── HomeController.cs           # Landing page
│   ├── JeuxController.cs           # Games CRUD + filtering
│   ├── JoueursController.cs        # Players CRUD + associations
│   └── StudiosController.cs        # Studios CRUD + filtering
├── Data/
│   └── DbSeeder.cs                 # Database seeder
├── DOCUMENTATION/
│   ├── ARCHITECTURE DIAGRAM.png    # System architecture diagram
│   ├── ENTITY RELATIONSHIP DIAGRAM.png  # ER diagram
│   └── UML CLASS DIAGRAM.png       # Class diagram
├── Migrations/
│   ├── 20251128220152_CreationDeuxTables.cs
│   ├── 20251128220938_CreationToisiemeTable.cs
│   ├── 20251208175654_SyncWithDocs.cs
│   └── AppDbContextModelSnapshot.cs
├── Models/
│   ├── ApplicationUser.cs          # Identity user model
│   ├── AppDbContext.cs             # Database context
│   ├── Jeu.cs                      # Game entity
│   ├── Joueurs.cs                  # Player entity
│   ├── JoueurJeu.cs                # Association entity
│   └── Studio.cs                   # Studio entity
├── ViewModels/
│   ├── JeuFilterViewModel.cs       # Game filter model
│   ├── JeuFormViewModel.cs         # Game form model
│   ├── JoueurFilterViewModel.cs    # Player filter model
│   ├── LoginViewModel.cs           # Login form model
│   ├── RegisterViewModel.cs        # Registration form model
│   └── StudioFilterViewModel.cs    # Studio filter model
├── Views/
│   ├── Account/                     # Authentication views
│   ├── Dashboard/                   # Analytics views
│   ├── Home/                        # Landing page views
│   ├── Jeux/                        # Game views
│   ├── Joueurs/                     # Player views
│   ├── Shared/                      # Layout and partials
│   └── Studios/                     # Studio views
├── wwwroot/
│   ├── css/                         # Stylesheets
│   ├── js/                          # JavaScript files
│   └── lib/                         # Third-party libraries
│       ├── bootstrap/               # Bootstrap 5
│       ├── jquery/                  # jQuery
│       ├── jquery-validation/       # jQuery Validation
│       └── jquery-validation-unobtrusive/
├── .gitignore                       # Git ignore file
├── appsettings.json                 # Configuration
├── Program.cs                       # Application entry point
├── omar-engine.csproj              # Project file
└── omar-engine.sln                 # Solution file
```

---

## Documentation

### Project Documentation Files

1. **PROJECT_OVERVIEW.md** (This file)
   - Comprehensive project documentation
   - Complete feature list
   - Setup and usage guide



### Visual Documentation

Located in `DOCUMENTATION/` folder:
- **ARCHITECTURE DIAGRAM.png** - System architecture visualization
- **ENTITY RELATIONSHIP DIAGRAM.png** - Database schema diagram
- **UML CLASS DIAGRAM.png** - Class relationships diagram

---

## API Endpoints

### JSON API

#### Get Games Per Studio
- **URL**: `/Dashboard/GetGamesPerStudio`
- **Method**: GET
- **Response**: JSON array of `{ Studio: string, NombreJeux: int }`
- **Usage**: Used by dashboard charts

### RESTful Routes

All CRUD operations follow RESTful conventions:
- `GET /{Controller}/Index` - List
- `GET /{Controller}/Details/{id}` - Details
- `GET /{Controller}/Create` - Create form
- `POST /{Controller}/Create` - Create action
- `GET /{Controller}/Edit/{id}` - Edit form
- `POST /{Controller}/Edit/{id}` - Update action
- `GET /{Controller}/Delete/{id}` - Delete confirmation
- `POST /{Controller}/Delete/{id}` - Delete action

---

## Security Features

1. **Authentication**: Required for all data management
2. **Password Hashing**: Secure password storage via Identity
3. **CSRF Protection**: Anti-forgery tokens on forms
4. **SQL Injection Prevention**: Parameterized queries via EF Core
5. **XSS Protection**: Razor encoding by default
6. **Account Lockout**: Prevents brute force attacks

---

## Future Enhancement Ideas

1. **User Roles**: Admin, Moderator, User roles
2. **Game Reviews**: Allow players to review games
3. **Wishlist**: Players can add games to wishlist
4. **Game Recommendations**: AI-based game suggestions
5. **Export Data**: CSV/Excel export functionality
6. **Bulk Operations**: Bulk import/export
7. **Advanced Analytics**: More chart types and statistics
8. **RESTful API**: API for external integrations
9. **Image Upload**: Add game cover images
10. **Social Features**: Player profiles and friend connections
11. **Mobile App**: React Native or Xamarin mobile version
12. **Real-time Notifications**: WebSocket integration

---

## Troubleshooting

### Common Issues

1. **Migration Errors**
   - Ensure EF Core tools are installed: `dotnet tool install --global dotnet-ef --version 8.0.11`
   - Delete existing database and re-run migrations
   - Check connection string in appsettings.json

2. **Authentication Not Working**
   - Verify Identity migration is applied
   - Check cookie settings in Program.cs
   - Clear browser cookies

3. **Database Empty**
   - Delete `BaseGaming.db` file
   - Run `dotnet ef database update`
   - Run `dotnet run` (seeder will populate data)

4. **Filtering Not Working**
   - Check that filter parameters match view model properties
   - Verify database has data to filter
   - Check browser console for JavaScript errors

5. **Association Errors**
   - Ensure both player and game exist
   - Check for duplicate associations
   - Verify foreign key constraints

---

## Version Information

- **.NET Version**: 8.0
- **ASP.NET Core**: 8.0
- **Entity Framework Core**: 8.0.11
- **Bootstrap**: 5.x
- **Chart.js**: 4.4.0
- **jQuery**: 3.x

---

## License & Credits

This project is a gaming management system built with ASP.NET Core MVC.

### Technologies Used
- ASP.NET Core MVC
- Entity Framework Core
- ASP.NET Core Identity
- Bootstrap
- Chart.js
- jQuery

---

## Contact & Support

For issues, questions, or contributions, please refer to the project repository or contact the development team.

---

**Last Updated**: December 8, 2024  
**Version**: 1.0.0  
**Status**: Production Ready ✅
