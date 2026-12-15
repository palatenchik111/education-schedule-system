FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY src/ElectronicSchedule.Contracts/ElectronicSchedule.Contracts.csproj src/ElectronicSchedule.Contracts/
COPY src/ElectronicSchedule.Conflicts/ElectronicSchedule.Conflicts.csproj src/ElectronicSchedule.Conflicts/
COPY src/ElectronicSchedule.Schedule/ElectronicSchedule.Schedule.csproj src/ElectronicSchedule.Schedule/
COPY src/ElectronicSchedule.Reference/ElectronicSchedule.Reference.csproj src/ElectronicSchedule.Reference/
COPY src/ElectronicSchedule.Api/ElectronicSchedule.Api.csproj src/ElectronicSchedule.Api/

RUN dotnet restore src/ElectronicSchedule.Api/ElectronicSchedule.Api.csproj

COPY . .

RUN dotnet publish src/ElectronicSchedule.Api/ElectronicSchedule.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5001
EXPOSE 5001

ENTRYPOINT ["dotnet", "ElectronicSchedule.Api.dll"]