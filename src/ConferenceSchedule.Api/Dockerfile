FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ConferenceSchedule.Api.csproj", "./"]
RUN dotnet restore "ConferenceSchedule.Api.csproj"
COPY . .
RUN dotnet publish "ConferenceSchedule.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ConferenceSchedule.Api.dll"]
