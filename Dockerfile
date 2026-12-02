FROM mcr.microsoft.com/dotnet/sdk:9.0 As build

WORKDIR /src


COPY ["OrderApi.csproj", "./"]
RUN dotnet restore

COPY . .
RUN dotnet publish "OrderApi.csproj" -c Release -o /app/publish 

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "OrderApi.dll"]
