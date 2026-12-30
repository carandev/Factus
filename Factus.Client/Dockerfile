FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY README.md LICENSE ./
COPY Factus.SDK/ Factus.SDK/
COPY Factus.Client/ Factus.Client/
# Los permisos no deben depender del equipo donde se construye.
RUN dotnet publish Factus.Client -c Release -o /app && chmod -R a+rX /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir /claves && chown app:app /claves
ENV ASPNETCORE_URLS=http://+:8080 Claves=/claves
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "Factus.Client.dll"]
