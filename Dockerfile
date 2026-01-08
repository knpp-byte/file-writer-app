# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["FileWriterApp.csproj", "./"]
RUN dotnet restore "FileWriterApp.csproj"
COPY . .
RUN dotnet publish "FileWriterApp.csproj" -c Release -o /app/publish

# Serve Stage
FROM mcr.microsoft.com/dotnet/runtime:6.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FileWriterApp.dll"]
