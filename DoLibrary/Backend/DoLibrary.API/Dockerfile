# Use the official .NET 8.0 runtime as a parent image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["DoLibrary.API.csproj", "./"]
COPY ["../DoLibrary.Domain/DoLibrary.Domain.csproj", "../DoLibrary.Domain/"]
COPY ["../DoLibrary.Application/DoLibrary.Application.csproj", "../DoLibrary.Application/"]
COPY ["../DoLibrary.Infrastructure/DoLibrary.Infrastructure.csproj", "../DoLibrary.Infrastructure/"]
RUN dotnet restore "DoLibrary.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/."
RUN dotnet build "DoLibrary.API.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "DoLibrary.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Build runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create data directory for SQLite database
RUN mkdir -p /app/data

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80;https://+:443

ENTRYPOINT ["dotnet", "DoLibrary.API.dll"]
