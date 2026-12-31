#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["HomeBuddy/HomeBuddy.csproj", "HomeBuddy/"]
COPY ["HomeBuddy.Infrastructure/HomeBuddy.Infrastructure.csproj", "HomeBuddy.Infrastructure/"]
COPY ["HomeBuddy.Core/HomeBuddy.Core.csproj", "HomeBuddy.Core/"]
COPY ["HomeBuddy.Persistence/HomeBuddy.Persistence.csproj", "HomeBuddy.Persistence/"]
COPY ["HomeBuddy.Domain/HomeBuddy.Domain.csproj", "HomeBuddy.Domain/"]
RUN dotnet restore "HomeBuddy/HomeBuddy.csproj"
COPY . .
WORKDIR "/src/HomeBuddy"
RUN dotnet build "HomeBuddy.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HomeBuddy.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HomeBuddy.dll"]