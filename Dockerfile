FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["MasjidWeb/kaf.csproj", "MasjidWeb/"]
RUN dotnet restore "MasjidWeb/kaf.csproj"
COPY . .
WORKDIR "/src/MasjidWeb"
RUN dotnet publish "kaf.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "kaf.dll"]
