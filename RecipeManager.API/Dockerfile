FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["RecipeManager.API/RecipeManager.API.csproj", "RecipeManager.API/"]
COPY ["RecipeManager.Application/RecipeManager.Application.csproj", "RecipeManager.Application/"]
COPY ["RecipeManager.Domain/RecipeManager.Domain.csproj", "RecipeManager.Domain/"]
COPY ["RecipeManager.Infrastructure/RecipeManager.Infrastructure.csproj", "RecipeManager.Infrastructure/"]

RUN dotnet restore "RecipeManager.API/RecipeManager.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/RecipeManager.API"
RUN dotnet build "RecipeManager.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RecipeManager.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Copy seed data files (they should be in the output of publish, but let's be sure)
# The csproj handles this usually, but double check if needed.

EXPOSE 8080
ENTRYPOINT ["dotnet", "RecipeManager.API.dll"]
