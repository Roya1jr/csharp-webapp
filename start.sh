#!/bin/bash
set -e

export DB_HOST=localhost
export DB_USER=wonga
export DB_PASSWORD=pass
export DB_NAME=wongadb
export JWT_SECRET=W26NEToGr9X/ym5LUi6KATPbG5JVJ4qTjXUZcPq6TTI=
export ASPNETCORE_URLS=http://0.0.0.0:5000

echo "Starting PostgreSQL..."
service postgresql start

echo "Initializing database..."
sudo -u postgres psql -c "CREATE USER wonga WITH PASSWORD 'pass';" || true
sudo -u postgres psql -c "CREATE DATABASE wongadb OWNER wonga;" || true
sudo -u postgres psql wongadb < /db/init.sql || true
sudo -u postgres psql wongadb -c "GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO wonga;" || true
sudo -u postgres psql wongadb -c "GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO wonga;" || true

echo "Starting backend..."
dotnet /app/backend/backend.dll &

sleep 2
echo "Starting nginx..."
nginx -g "daemon off;"
