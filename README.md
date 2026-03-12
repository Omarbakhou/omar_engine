# Omar Engine

**Omar Engine** is a comprehensive gaming management system built with ASP.NET Core MVC 8.0. It provides a complete solution for managing game studios, video games, players, and their associations. The application features secure user authentication, advanced filtering capabilities, and an analytics dashboard with interactive charts.

## 🚀 Features

- **Studio Management**: Complete CRUD operations for game development studios.
- **Game Management**: Manage video games with detailed metadata (title, genre, Metacritic score, release date).
- **Player Management**: Track players and their gaming profiles with level tracking.
- **Association Management**: Link players to games they own with purchase date tracking.
- **Analytics Dashboard**: Visualize game distribution across studios with interactive charts.
- **Advanced Filtering**: Powerful multi-criteria search and filter capabilities across all entities.
- **User Authentication**: Secure login/registration system with ASP.NET Core Identity.
- **Data Validation**: Client-side and server-side validation with Data Annotations.

## 🛠 Technology Stack

- **Backend**: ASP.NET Core MVC 8.0, C# (.NET 8.0), Entity Framework Core 8.0
- **Database**: SQLite
- **Authentication**: ASP.NET Core Identity 8.0
- **Frontend**: Bootstrap 5, Chart.js 4.4.0, jQuery
- **View Engine**: Razor Pages (.cshtml)

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- EF Core Tools

## ⚙️ Getting Started

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd omar-engine
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Install Entity Framework Core Tools** (if not already installed)
   ```bash
   dotnet tool install --global dotnet-ef --version 8.0.11
   ```

4. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```
   *Note: The database seeder will automatically populate sample data, including studios, games, and players, on the first run.*

6. **Access the application**
   - Navigate to: `https://localhost:5001` or `http://localhost:5000`
   - Use the demo account to log in: 
     - **Email**: `demo@omar-engine.com` 
     - **Password**: `Demo123!`
   - Or register a new account.

## 📚 Documentation

For a deep dive into the project's architecture, database schemas, filtering logic, and design patterns, please refer to the detailed [PROJECT_OVERVIEW.md](PROJECT_OVERVIEW.md) file included in the repository.

## 📄 Status

**Production Ready ✅**  
Version: 1.0.0
