# 🚀 NASA APOD - Clean Architecture (.NET 8)

Simple ASP.NET Core MVC application using Clean Architecture.\
Displays NASA Astronomy Picture of the Day (APOD).

------------------------------------------------------------------------

## 🧱 Tech Stack

-   .NET 8
-   ASP.NET Core MVC
-   Clean Architecture
-   xUnit
-   Docker

------------------------------------------------------------------------

## ▶️ Run with .NET CLI

Restore packages:

    dotnet restore

Run the application:

    dotnet run --project NasaPhoto.Web

Open in browser:

    http://localhost:5000

(Check console output for actual port if different.)

------------------------------------------------------------------------

## 🐳 Run with Docker

Build Docker image:

    docker build -t nasaphoto .

Run container:

    docker run -p 8080:8080 nasaphoto

Open:

    http://localhost:8080

------------------------------------------------------------------------
## Or run from published folder:

1. Download the release package
2. Extract the zip file
3. Open the folder
4. Double-click `NasaPhoto.Web.exe`
5. Open in browser: http://localhost:5000

------------------------------------------------------------------------

## 🧪 Run Unit Tests

    dotnet test

------------------------------------------------------------------------

## 🏗 Project Structure

```
NasaPhoto/
│
├── NasaPhoto.Domain
├── NasaPhoto.Application
├── NasaPhoto.Infrastructure
├── NasaPhoto.Web
├── NasaPhoto.Tests
│
├── Dockerfile
└── NasaPhoto.sln
```

------------------------------------------------------------------------

## 📌 Notes

-   Business rules validated in Application layer
-   Infrastructure handles external NASA API calls
-   Web layer manages UI and session-based pagination
-   Docker multi-stage build ready for production
