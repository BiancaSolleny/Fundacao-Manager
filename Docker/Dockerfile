
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/FundacaoManager/FundacaoManager.csproj src/FundacaoManager/

RUN dotnet restore src/FundacaoManager/FundacaoManager.csproj

COPY . .

RUN dotnet publish src/FundacaoManager/FundacaoManager.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0

WORKDIR /app

COPY --from=build /app/publish .

ENV PORT=10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "FundacaoManager.dll"]