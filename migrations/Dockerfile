# Стадия установки зависимостей
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS setup

WORKDIR /src

COPY TicTacToe.Server/TicTacToe.Server.csproj TicTacToe.Server/

RUN dotnet restore TicTacToe.Server/TicTacToe.Server.csproj

COPY TicTacToe.Server/ TicTacToe.Server/

RUN useradd -m -s /bin/bash developer \
    && mkdir -p /app \
    && chown -R developer:developer /src /app

USER developer

RUN dotnet tool install --global dotnet-ef --version 8.0.11

ENV PATH="${PATH}:/home/developer/.dotnet/tools"

# Ключ нужен только для того, чтобы приложение прошло проверку конфигурации при сборке бандла
ENV Jwt__Key=migrations-bundle-signing-key-01234567

# Стадия сборки efbundle
FROM setup AS publish

RUN dotnet ef migrations bundle \
    --project TicTacToe.Server/TicTacToe.Server.csproj \
    --output /app/efbundle \
    --self-contained \
    --runtime linux-x64

# Стадия продакшена
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS production

WORKDIR /app

RUN apt-get update && apt-get install -y libpq5 && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/efbundle .

RUN useradd -m -s /bin/bash migrator \
    && chown -R migrator:migrator /app

USER migrator

ENTRYPOINT ["sh", "-c", "./efbundle --connection \"$ConnectionStrings__DefaultConnection\""]