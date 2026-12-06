# TechStation IMS: Auto Service Inventory Management System

A desktop application for managing an auto service's spare-parts warehouse. It covers the parts catalogue, supplier invoices, storage zones and cells, stock movements, reservations of parts for mechanics, and PDF reports. Built with WPF on .NET 8 using the MVVM pattern, with Microsoft SQL Server as the database.

## Features

- **Parts catalogue.** Manage parts, categories, manufacturers and the car brands each part fits. Parts can have images, and the catalogue supports search and filtering.
- **Suppliers and invoices.** Register suppliers and incoming invoices with their line items. Each invoice line creates a part batch with a purchase price and quantity.
- **Warehouse.** Storage zones and cells, stock balances per cell, and the full history of part movements. Batches can be moved to a cell, between cells, or distributed automatically.
- **Reservations.** Reserve parts for a mechanic, then issue or cancel the reservation. Reserved, awaiting, issued and cancelled parts each have their own view.
- **Reports (PDF).** Available parts, out-of-stock parts, purchase expenses for a period and supplier deliveries for a period. Each report can be filtered by part category.
- **Authentication.** Users log in with a login and password. Passwords are stored as SHA-512 hashes.
- **Generated codes.** The app generates unique codes for parts, batches, invoices, reservations and other entities.

## Tech stack

| Layer | Technology |
|---|---|
| UI | WPF (.NET 8, `net8.0-windows`), custom styles and controls |
| Architecture | MVVM (`ObservableObject`, `RelayCommand`, a mediator), services registered with `Microsoft.Extensions.DependencyInjection` |
| Data access | ADO.NET with `Microsoft.Data.SqlClient`, async queries, parameterized commands |
| Database | Microsoft SQL Server: tables and stored procedures for stock operations |
| Reports | iText 7 (PDF) |
| Icons | MahApps.Metro.IconPacks.Material |

## Architecture

```
TechStationIMS.WPF/
├── Core/          # MVVM base classes: ObservableObject, ViewModel, RelayCommand
├── DataBase/      # SQL Server connection (connection string read from a file)
├── MVVM/
│   ├── Model/     # entities: Part, Part_batch, Invoice, Storage_cell, Part_reservation, ...
│   ├── View/      # XAML views: Parts, Warehouse, Invoices, Reservation, Reports, Modal, Windows
│   └── ViewModel/ # one view model per view
├── Services/      # data loading, add/update/delete, validation, filtering,
│                  # navigation, code generation, stock movements, PDF reports
├── Converters/    # XAML value converters
└── Resources/     # styles, custom controls, part images
```

Views never access the database directly. View models call services such as `LoadDataService`, `AddDataService` and `ValidationService`, and services run SQL through ADO.NET. Navigation between pages and modal dialogs goes through `NavigationService` and `ModalNavigationService`.

Stock operations that change several tables at once run as SQL Server stored procedures, so they are atomic: `DistributePartsToCell`, `MovePartsBetweenCells`, `CreateReservation`, `IssueReservedParts` and `CancelReservation`.

### Data model

The main tables are `Part`, `Part_category`, `Part_manufacturer`, `Car_brand`, `Part_brand`, `Part_image`, `Supplier`, `Invoice`, `Invoice_line`, `Part_batch`, `Storage_zone`, `Storage_cell`, `Stock_balance`, `Part_movement`, `Part_reservation` and `Users`.

## Getting started

**Requirements:** Windows, the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), and a Microsoft SQL Server instance (Express or LocalDB is enough).

1. Clone the repository:
   ```bash
   git clone https://github.com/aLjeToH/TechStationIMS.git
   ```
2. Create the database with the tables and stored procedures listed above. The schema script is not included in this repository yet.
3. Create a file named `ConnectionString.txt` next to the built executable (for example `TechStationIMS.WPF/bin/Debug/net8.0-windows/`). It must contain one line with the connection string:
   ```
   Server=localhost\SQLEXPRESS;Database=TechStationIMS;Trusted_Connection=True;TrustServerCertificate=True;
   ```
4. Build and run:
   ```bash
   dotnet run --project TechStationIMS.WPF
   ```

The publish profile (`Properties/PublishProfiles/FolderProfile.pubxml`) builds a single-file `win-x64` executable that depends on the installed .NET runtime.

## Limitations

- The SQL Server schema (tables and stored procedures) is not in the repository, so the database has to be created separately.
- The user interface is in Ukrainian.
- There are no automated tests.
