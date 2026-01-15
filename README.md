# SimpleDictionary

Ứng dụng tra cứu từ điển đơn giản sử dụng ASP.NET Core, SQL Server và Docker. Khi tra cứu từ, hệ thống sẽ kiểm tra trong database cache trước, nếu chưa có thì gọi Free Dictionary API và lưu kết quả vào database.

## Công nghệ

- **Backend**: ASP.NET Core 10.0 (Minimal API)
- **Database**: SQL Server 2022
- **ORM**: Entity Framework Core 10.0
- **External API**: [Free Dictionary API](https://dictionaryapi.dev/)
- **Container**: Docker & Docker Compose

## Cấu trúc project

```
SimpleDictionary/
├── Dictionary.Api/
│   ├── Data/
│   │   ├── DictionaryDbContext.cs    # EF Core DbContext
│   │   └── Migrations/                # Database migrations
│   ├── Models/
│   │   └── Word.cs                    # Word entity
│   ├── Services/
│   │   └── DictionaryService.cs       # Business logic
│   └── Program.cs                     # API endpoints & configuration
├── compose.yaml                        # Docker Compose configuration
└── README.md
```

## Chạy project

### Yêu cầu

- Docker Desktop đã cài đặt
- Port 5000 và 1433 chưa bị sử dụng

### Khởi động

```bash
docker compose up -d --build
```

Chờ vài giây để SQL Server khởi động và migration được apply tự động.

### Kiểm tra

Tra cứu từ "hello":
```bash
curl http://localhost:5000/api/words/hello
```

Lấy tất cả từ đã cache:
```bash
curl http://localhost:5000/api/words
```

## API Endpoints

| Method | Endpoint | Mô tả |
|--------|----------|-------|
| GET | `/api/words/{word}` | Tra cứu từ (cache hoặc gọi external API) |
| GET | `/api/words` | Lấy tất cả từ đã cache trong database |

## Dừng project

```bash
# Dừng containers
docker compose down

# Dừng và xóa dữ liệu
docker compose down -v
```

## Chi tiết hơn

Xem file [COMMANDS.md](COMMANDS.md) để biết thêm các commands hữu ích.
