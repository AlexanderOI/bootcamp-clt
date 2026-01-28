# =========================
# BUILD
# =========================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiamos el csproj y restauramos dependencias
COPY ["Bootcamp.csproj", "./"]
RUN dotnet restore "Bootcamp.csproj"

# Copiamos el resto del codigo y compilamos
COPY . .
RUN dotnet build "Bootcamp.csproj" -c Release -o /app/build

# =========================
# PUBLISH
# =========================
FROM build AS publish
RUN dotnet publish "Bootcamp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# =========================
# RUNTIME
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

# Copiamos la app publicada al contenedor final
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bootcamp.dll"]
