# Health Management System

A comprehensive health management system that allows users to track their health metrics, meals, exercises, and more.

## Tech Stack

- **Backend Framework**: ASP.NET Core Web API (.NET 9.0)
- **Architecture**: Clean Architecture pattern with separate layers (Domain, Application, Infrastructure, WebApi)
- **Database**: PostgreSQL with Entity Framework Core
- **Authentication**: JWT (JSON Web Tokens)
- **API Documentation**: OpenAPI/Swagger
- **Testing**: xUnit for unit and integration tests

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or later
- [PostgreSQL](https://www.postgresql.org/download/) database server
- [Visual Studio](https://visualstudio.microsoft.com/), [Visual Studio Code](https://code.visualstudio.com/),
  or [JetBrains Rider](https://www.jetbrains.com/rider/) (optional)

### Database Setup

1. Install and start PostgreSQL server
2. Create a database named `health_management`
3. Ensure the PostgreSQL server is running with the following default credentials:
    - Username: postgres
    - Password: postgres
    - Host: localhost

### Running the Application

#### Using .NET CLI

1. Clone the repository
2. Navigate to the project directory
3. Restore dependencies:
   ```
   dotnet restore
   ```
4. Navigate to the WebApi project:
   ```
   cd Arent.HealthManagement.WebApi
   ```
5. Run the application:
   ```
   dotnet run
   ```

#### Using an IDE

1. Open the solution in Visual Studio or JetBrains Rider
2. Set the Arent.HealthManagement.WebApi project as the startup project
3. Run the application using the IDE's run button

### Accessing the API

- HTTP: http://localhost:5195
- HTTPS: https://localhost:7181

## Database Schema

The system uses the following database tables:

### User Management Tables

| Table        | Description                                        | Key Fields                                                                                |
|--------------|----------------------------------------------------|-------------------------------------------------------------------------------------------|
| Users        | Stores user account information                    | Id, Email, Username, PasswordHash, EmailVerified, EmailVerifiedAt                         |
| UserProfiles | Stores user profile information                    | UserId, FirstName, LastName, DateOfBirth, Gender, HeightCm, TargetWeightKg, ActivityLevel |
| UserSessions | Stores user session information for authentication | Id, UserId, RefreshToken, ExpiryDate, IsActive                                            |

### Health Tracking Tables

| Table             | Description                    | Key Fields                                                                             |
|-------------------|--------------------------------|----------------------------------------------------------------------------------------|
| BodyMeasurements  | Stores user body measurements  | Id, UserId, MeasurementDate, WeightKg, BodyFatPercentage, MuscleMassKg, Bmi, Notes     |
| DailyAchievements | Stores user daily achievements | Id, UserId, Date, CaloriesBurned, CaloriesConsumed, WaterIntake, StepCount, SleepHours |

### Nutrition Tables

| Table          | Description                  | Key Fields                                                                                                  |
|----------------|------------------------------|-------------------------------------------------------------------------------------------------------------|
| Meals          | Stores user meal information | Id, UserId, Name, Description, CategoryId, CaloriesPerServing, ProteinGrams, CarbsGrams, FatGrams, MealTime |
| MealCategories | Stores meal categories       | Id, Name, Description                                                                                       |

### Exercise Tables

| Table              | Description                      | Key Fields                                                                                          |
|--------------------|----------------------------------|-----------------------------------------------------------------------------------------------------|
| Exercises          | Stores user exercise information | Id, UserId, Name, Description, CategoryId, CaloriesBurned, DurationMinutes, Intensity, ExerciseDate |
| ExerciseCategories | Stores exercise categories       | Id, Name, Description                                                                               |

### Content Tables

| Table                | Description                                  | Key Fields                                                          |
|----------------------|----------------------------------------------|---------------------------------------------------------------------|
| DiaryEntries         | Stores user diary entries                    | Id, UserId, Title, Content, EntryDate, Mood                         |
| HealthArticles       | Stores health articles                       | Id, Title, Content, CategoryId, AuthorName, PublishedDate, ImageUrl |
| HealthCategories     | Stores health article categories             | Id, Name, Description                                               |
| UserArticleFavorites | Stores user favorite articles (many-to-many) | UserId, ArticleId, FavoritedAt                                      |

### Common Fields

All tables inherit from either BaseEntity or AuditableEntity:

- **BaseEntity**: Id (Primary Key)
- **AuditableEntity**: Inherits from BaseEntity and adds CreatedAt, UpdatedAt

## API Endpoints

### Authentication

All endpoints except those marked as [AllowAnonymous] require authentication using a JWT Bearer token. The token is
obtained from the login endpoint and should be included in the Authorization header of subsequent requests.

| Endpoint           | Method | Description         | Authentication   | Request                                                                     | Response                                     |
|--------------------|--------|---------------------|------------------|-----------------------------------------------------------------------------|----------------------------------------------|
| /api/auth/register | POST   | Register a new user | [AllowAnonymous] | Username, Email, Password, FirstName, LastName, DateOfBirth, Gender, Height | User ID                                      |
| /api/auth/login    | POST   | Login a user        | [AllowAnonymous] | UsernameOrEmail, Password                                                   | UserId, Username, Email, Token, RefreshToken |
| /api/auth/logout   | POST   | Logout a user       | Required         | RefreshToken                                                                | Success/Failure                              |

### Body Measurements

| Endpoint                              | Method | Description                                                                                   | Authentication |
|---------------------------------------|--------|-----------------------------------------------------------------------------------------------|----------------|
| /api/bodymeasurements/period/{period} | GET    | Get body measurements for the authenticated user by time period (Day, Week, Month, Year, All) | Required       |

### Daily Achievements

| Endpoint                           | Method | Description                                                 | Authentication |
|------------------------------------|--------|-------------------------------------------------------------|----------------|
| /api/dailyachievements/date/{date} | GET    | Get a daily achievement for the authenticated user and date | Required       |

### Diary

| Endpoint               | Method | Description                                          | Authentication |
|------------------------|--------|------------------------------------------------------|----------------|
| /api/diary/date/{date} | GET    | Get diary entries for the authenticated user by date | Required       |

### Exercises

| Endpoint                   | Method | Description                                      | Authentication |
|----------------------------|--------|--------------------------------------------------|----------------|
| /api/exercises/date/{date} | GET    | Get exercises for the authenticated user by date | Required       |

### Health Articles

| Endpoint                                  | Method | Description                                                                                                                                      | Authentication   |
|-------------------------------------------|--------|--------------------------------------------------------------------------------------------------------------------------------------------------|------------------|
| /api/healtharticles/category/{categoryId} | GET    | Get health articles by category with optional pagination. If authenticated, articles will be marked as favorited based on the user's preferences | [AllowAnonymous] |

### Meals

| Endpoint          | Method | Description                                                               | Authentication |
|-------------------|--------|---------------------------------------------------------------------------|----------------|
| /api/meals/recent | GET    | Get recent meals for the authenticated user with optional count parameter | Required       |

## Entity Relationship Diagram

```
+---------------+       +----------------+       +----------------+
|     User      |<----->| UserProfile    |       | UserSession    |
+---------------+       +----------------+       +----------------+
| PK: Id        |       | PK: Id         |       | PK: Id         |
|               |       | FK: UserId     |       | FK: UserId     |
+---------------+       +----------------+       +----------------+
        ^                                                |
        |                                                |
        +-----+---------------+-------------------+------+
        |     |               |                   |      
        |     |               |                   |      
        |     |               |                   |      
+---------------+       +----------------+       +----------------+
| BodyMeasurement|      | DailyAchievement|      | DiaryEntry     |
+---------------+       +----------------+       +----------------+
| PK: Id        |       | PK: Id         |       | PK: Id         |
| FK: UserId    |       | FK: UserId     |       | FK: UserId     |
+---------------+       +----------------+       +----------------+
        |
        |
        +----------------------+
        |                      |
        |                      |
+---------------+       +----------------+              
|     Meal      |       |   Exercise     |              
+---------------+       +----------------+              
| PK: Id        |       | PK: Id         |              
| FK: UserId    |       | FK: UserId     |              
| FK: CategoryId|       | FK: CategoryId |              
+---------------+       +----------------+
        |                       |                       
        v                       v                       
+---------------+       +----------------+              
| MealCategory  |       | ExerciseCategory|             
+---------------+       +----------------+
| PK: Id        |       | PK: Id         |              
+---------------+       +----------------+              
                                             +----------------+
                                             | HealthArticle  |
                                             +----------------+
                                             | PK: Id         |
                                             | FK: CategoryId |
                                             +----------------+
                                                     |
                                                     v
                                             +----------------+
                                             | HealthCategory |
                                             +----------------+
                                             | PK: Id         |
                                             +----------------+
                        
+---------------+       +-------------------+       +----------------+
|     User      |<----->|UserArticleFavorite|<----->| HealthArticle  |
+---------------+       +-------------------+       +----------------+
                        | PK: UserId,       |
                        |     ArticleId     |
                        | FK: UserId        |
                        | FK: ArticleId     |
                        +-------------------+
```

This diagram shows the relationships between the different entities in the system:

- User has one UserProfile (one-to-one relationship)
- User has many UserSessions, BodyMeasurements, DailyAchievements, DiaryEntries, Meals, and Exercises (one-to-many
  relationships)
- Meal belongs to a MealCategory (many-to-one relationship)
- Exercise belongs to an ExerciseCategory (many-to-one relationship)
- HealthArticle belongs to a HealthCategory (many-to-one relationship)
- UserArticleFavorite represents a many-to-many relationship between User and HealthArticle
