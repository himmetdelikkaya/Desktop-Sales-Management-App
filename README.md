# Desktop Sales Management Application

A desktop point-of-sale and inventory management application developed with C# .NET WinForms, built during an internship. The application manages products, sales transactions, customers, and stock with a full SQL database backend.

---

## Features

- User login and authentication
- Product and barcode management
- Sales transaction processing
- Stock tracking and inventory management
- Price update management
- Sales reporting
- Fast product operation panel
- Scale (terazi) integration support

---

## Tech Stack

| Layer | Technology |
|---|---|
| UI Framework | C# .NET WinForms (.NET Framework 4.7.2) |
| Database | SQL Server |
| Architecture | Layered Architecture (DB / Entity / UI) |
| Pattern | CRUD Operations |

---

## Project Structure

```
SatisUygulamasi/
├── DB/                  # Database access layer
│   ├── DataBase.cs
│   ├── DbBarkod.cs
│   ├── DbSatis.cs
│   ├── DbUrunGrup.cs
│   └── ...
├── Entity/              # Data models
│   ├── BarkodDb.cs
│   ├── SatisDb.cs
│   ├── UrunDb.cs
│   └── ...
├── Forms/               # UI layer
│   ├── FormSatis.cs
│   ├── FormStokTakibi.cs
│   ├── FormRaporlama.cs
│   └── ...
└── Program.cs
```

---

## Architecture

The project follows a **3-layer architecture**:

- **Entity Layer** — Data model classes representing database tables
- **DB Layer** — Database operations and SQL queries (CRUD)
- **UI Layer** — WinForms screens consuming the DB layer

---

## Getting Started

1. Clone the repository
2. Open `SatisUygulamasi.sln` in Visual Studio
3. Configure the SQL Server connection string in `DB/DataBase.cs`
4. Build and run
