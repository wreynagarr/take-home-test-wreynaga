FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files first for layer caching
COPY ["src/LoanManagement.Service.WebAPI/LoanManagement.Service.WebAPI.csproj", "src/LoanManagement.Service.WebAPI/"]
COPY ["src/LoanManagement.App/LoanManagement.App.csproj", "src/LoanManagement.App/"]
COPY ["src/LoanManagement.Domain/LoanManagement.Domain.csproj", "src/LoanManagement.Domain/"]
COPY ["src/LoanManagement.Infra/LoanManagement.Infra.csproj", "src/LoanManagement.Infra/"]

RUN dotnet restore "src/LoanManagement.Service.WebAPI/LoanManagement.Service.WebAPI.csproj"

COPY . .

WORKDIR "/src/src/LoanManagement.Service.WebAPI"
RUN dotnet build "LoanManagement.Service.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
RUN dotnet publish "LoanManagement.Service.WebAPI.csproj" -c $BUILD_CONFIGURATION \
    --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoanManagement.Service.WebAPI.dll"]
