# Frontend
FROM oven/bun:1.3.10 AS frontend-build
WORKDIR /app/frontend
COPY frontend/package.json frontend/bun.lock* ./
RUN bun install
COPY frontend .
RUN bun run build

# Backend
FROM mcr.microsoft.com/dotnet/sdk:10.0.103 AS backend-build
WORKDIR /app/backend
COPY backend/*.csproj ./
RUN dotnet restore
COPY backend .
RUN dotnet publish -c Release -o /app/publish

# Final
FROM mcr.microsoft.com/dotnet/aspnet:10.0
ENV DEBIAN_FRONTEND=noninteractive
ENV TZ=UTC
RUN apt-get update && \
    apt-get install -y postgresql nginx curl sudo gnupg && \
    apt-get clean && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=backend-build /app/publish /app/backend
COPY --from=frontend-build /app/frontend/dist /var/www/html
COPY db /db
COPY start.sh /start.sh
RUN chmod +x /start.sh


RUN rm /etc/nginx/sites-enabled/default
RUN echo "server { \
    listen 80; \
    root /var/www/html; \
    index index.html; \
    location / { \
        try_files \$uri \$uri/ /index.html; \
    } \
    location /api/ { \
        proxy_pass http://localhost:5000/api/; \
    } \
}" > /etc/nginx/sites-enabled/default

EXPOSE 80 5432

CMD ["/start.sh"]
