FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia el proyecto Blazor
COPY ["BlazorAppReservas/BlazorAppReservas.csproj", "BlazorAppReservas/"]
RUN dotnet restore "BlazorAppReservas/BlazorAppReservas.csproj"

# Copia todo el código
COPY . .

# Publica la aplicación
WORKDIR "/src/BlazorAppReservas"
RUN dotnet publish "BlazorAppReservas.csproj" -c Release -o /app/publish

# Imagen final
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BlazorAppReservas.dll"]