FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine As build
WORKDIR /src
COPY ["OrderApi.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet publish "OrderApi.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=true
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "OrderApi.dll"]
