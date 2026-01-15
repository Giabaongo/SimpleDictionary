# Commands hữu ích - SimpleDictionary

## Docker Compose

```bash
# Chạy containers (chế độ nền)
docker compose up -d

# Chạy containers và rebuild image
docker compose up -d --build

# Xem logs realtime
docker compose logs -f

# Xem logs của service cụ thể
docker compose logs -f dictionary.api
docker compose logs -f sqlserver

# Dừng containers
docker compose down

# Dừng và xóa volumes (reset database)
docker compose down -v

# Xem trạng thái containers
docker compose ps
```

## API Endpoints

```bash
# Tra cứu từ
curl http://localhost:5000/api/words/hello | jq

# Lấy tất cả từ đã cache
curl http://localhost:5000/api/words | jq
```

## EF Core Migrations

```bash
# Tạo migration mới
cd Dictionary.Api
dotnet ef migrations add <MigrationName> --output-dir Data/Migrations

# Xóa migration cuối
dotnet ef migrations remove

# Xem danh sách migrations
dotnet ef migrations list

# Apply migrations thủ công (local)
dotnet ef database update
```

## Development (không dùng Docker)

```bash
# Chạy SQL Server container riêng
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest

# Chạy API local
cd Dictionary.Api
dotnet run
```

## Kết nối SQL Server

```
Server: localhost,1433
Database: DictionaryDb
User: sa
Password: YourStrong@Passw0rd
```
