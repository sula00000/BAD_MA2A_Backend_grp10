# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BAD_MA2A_Solution_grp10.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Kopiér publicerede filer fra build stage
COPY --from=build /app/publish ./ 

ENTRYPOINT ["dotnet", "BAD_MA2A_Solution_grp10.dll"]
