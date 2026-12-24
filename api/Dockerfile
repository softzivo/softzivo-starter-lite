FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Starter.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# The database and the cookie keys live here. Keep this folder in a volume.
RUN mkdir /data && chown $APP_UID /data
VOLUME /data
ENV ConnectionStrings__Default="Data Source=/data/starter.db" Auth__KeysPath=/data/keys
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Starter.Api.dll"]
