FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Dictionary.Api/Dictionary.Api.csproj", "Dictionary.Api/"]
RUN dotnet restore "Dictionary.Api/Dictionary.Api.csproj"
COPY . .
RUN dotnet publish "Dictionary.Api/Dictionary.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Dictionary.Api.dll"]
