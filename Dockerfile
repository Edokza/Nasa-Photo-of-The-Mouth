# -------- BUILD STAGE --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy everything into container
COPY . .

# restore solution explicitly
RUN dotnet restore NasaPhoto.sln

# publish web project explicitly
RUN dotnet publish NasaPhoto.Web/NasaPhoto.Web.csproj -c Release -o /app/publish

# -------- RUNTIME STAGE --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 80
ENTRYPOINT ["dotnet", "NasaPhoto.Web.dll"]