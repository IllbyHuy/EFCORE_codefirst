# EFCore_CodeFirst - Chapter 02: Models in Web API

Project ASP.NET Core Web API theo đúng code trong slide bài giảng.

## Cấu trúc project (đúng theo Slide 15 - Solution Explorer)

```
EFCore_CodeFirst/
├── Controllers/
│   └── PlayersController.cs              ← Slide 25
├── Db/
│   ├── Migrations/
│   │   ├── 20210914080715_InitialMigration.cs   ← Slide 19
│   │   └── CodeFirstDemoContextModelSnapshot.cs
│   ├── Models/
│   │   ├── InstrumentType.cs             ← Slide 15
│   │   ├── Player.cs                     ← Slide 15
│   │   └── PlayerInstrument.cs           ← Slide 15
│   ├── CodeFirstDemoContext.cs           ← Slide 16
│   ├── DbSeeder.cs                       ← Slide 17
│   └── DbServiceExtension.cs            ← Slide 17
├── Dto/
│   ├── PlayerInstrument/
│   │   ├── CreatePlayerInstrumentRequest.cs    ← Slide 21, 22
│   │   └── GetPlayerInstrumentResponse.cs      ← Slide 21, 22
│   ├── Players/
│   │   ├── CreatePlayerRequest.cs        ← Slide 22
│   │   ├── GetPlayerDetailResponse.cs    ← Slide 22
│   │   ├── GetPlayerResponse.cs          ← Slide 22
│   │   └── UpdatePlayerRequest.cs        ← Slide 22
│   ├── PagedResponse.cs                  ← Slide 21
│   └── UrlQueryParameters.cs             ← Slide 21
├── Services/
│   ├── IPlayerService.cs                 ← Slide 18
│   └── PlayerService.cs                  ← Slide 18
├── MappingProfile.cs                     ← Slide 23
├── Program.cs                            ← Slide 19
├── appsettings.json                      ← Slide 19
└── EFCore_CodeFirst.csproj
```

---

## Hướng dẫn chạy trên Visual Studio 2022

### Bước 1 – Mở project
1. Giải nén file zip
2. **File → Open → Project/Solution**
3. Chọn `EFCore_CodeFirst.csproj`

### Bước 2 – Cấu hình Connection String (Slide 19)
Mở `appsettings.json`, sửa `CodeFirstDemoDb` cho phù hợp với SQL Server của bạn:

```json
// SQL Server Express (mặc định khi cài VS)
"Data Source=.\\SQLEXPRESS;Initial Catalog=CodeFirstDemo;Integrated Security=True;TrustServerCertificate=True"

// SQL Server LocalDB
"Data Source=(localdb)\\mssqllocaldb;Initial Catalog=CodeFirstDemo;Integrated Security=True"

// SQL Server đầy đủ (default instance)
"Data Source=.;Initial Catalog=CodeFirstDemo;Integrated Security=True;TrustServerCertificate=True"
```

### Bước 3 – Restore NuGet packages
Visual Studio tự động restore khi mở project. Nếu không, nhấn chuột phải vào Solution → **Restore NuGet Packages**.

### Bước 4 – Chạy Migration tạo database (Slide 19)

> Migration đã được tạo sẵn trong thư mục `Db/Migrations/`.
> Chỉ cần chạy `Update-Database` để tạo database.

Mở **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console):

```powershell
Update-Database -verbose
```

Database `CodeFirstDemo` sẽ được tạo tự động với 3 bảng:
- `InstrumentTypes` (có sẵn 5 bản ghi seed data)
- `Players`
- `PlayerInstruments`

#### Nếu muốn tạo lại migration từ đầu:
```powershell
Add-Migration InitialMigration -o Db/Migrations
Update-Database -verbose
```

### Bước 5 – Chạy project
- Nhấn **F5** → Swagger UI mở tại `https://localhost:{port}`

---

## API Endpoints (Slide 25)

| Method | URL | Mô tả | Slide |
|--------|-----|-------|-------|
| GET | `/api/players?pageSize=10&pageNumber=1` | Lấy danh sách players (có phân trang) | 25 |
| GET | `/api/players/{id}/detail` | Lấy chi tiết player kèm instruments | 25 |
| POST | `/api/players` | Tạo player mới | 24, 25 |
| PUT | `/api/players/{id}` | Cập nhật nickname | 25 |
| DELETE | `/api/players/{id}` | Xoá player | 25 |

### Ví dụ POST Body (tạo player mới):
```json
{
  "nickName": "GuitarHero",
  "playerInstruments": [
    {
      "instrumentTypeId": 1,
      "modelName": "Gibson Les Paul",
      "level": "Advanced"
    },
    {
      "instrumentTypeId": 3,
      "modelName": "Pearl Export",
      "level": "Beginner"
    }
  ]
}
```

### Ví dụ PUT Body (cập nhật nickname):
```json
{
  "nickName": "RockStar2024"
}
```

---

## Mapping slide → code

| Slide | Nội dung | File |
|-------|----------|------|
| 15 | Entity models (InstrumentType, Player, PlayerInstrument) | `Db/Models/` |
| 16 | Defining a DbContext | `Db/CodeFirstDemoContext.cs` |
| 17 | Seed data + Register DbContext as service | `Db/DbSeeder.cs`, `Db/DbServiceExtension.cs` |
| 18 | IPlayerService interface + PlayerService | `Services/` |
| 19 | Connection string + Startup + Migration commands | `appsettings.json`, `Program.cs`, `Db/Migrations/` |
| 21 | DTO structure (PagedResponse, UrlQueryParameters) | `Dto/PagedResponse.cs`, `Dto/UrlQueryParameters.cs` |
| 22 | DTO classes chi tiết | `Dto/Players/`, `Dto/PlayerInstrument/` |
| 23 | AutoMapper profile | `MappingProfile.cs` |
| 24 | HTTP POST endpoint | `Services/PlayerService.cs` → `CreatePlayerAsync` |
| 25 | API Controller | `Controllers/PlayersController.cs` |
