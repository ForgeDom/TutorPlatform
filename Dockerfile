FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TutorPlatform/TutorPlatform.csproj", "TutorPlatform/"]
RUN dotnet restore "TutorPlatform/TutorPlatform.csproj"
COPY . .
WORKDIR "/src/TutorPlatform"
RUN dotnet build "TutorPlatform.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TutorPlatform.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TutorPlatform.dll"]