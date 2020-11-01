# Tour Management System

A WinForms desktop app for running a travel company. Staff manage tours, tour types, locations, prices over time, group departures, tour guides, customers and trip expenses. It is built with C# on .NET Framework 4.5.2 using a 3-layer architecture and Entity Framework.

## Features

- **Tours**: add, update and search tours by name or ID. Each tour has a tour type and an ordered list of locations to visit.
- **Tour prices**: keep a price history for every tour, with start and end dates.
- **Group inclusive tours (GIT)**: create departure groups for a tour, add customers, and assign tour guides.
- **Customers**: manage customer records.
- **Tour guides**: manage guides and the groups they lead.
- **Expenses**: record expenses for each group by expense type.
- Input validation, and Vietnamese-insensitive search.

More work, such as statistics and business-rule fixes, is on the `feature/*` and `hotfix/*` branches.

## Architecture

```
PhanLop/   Presentation layer: WinForms forms and user controls (UI/TourUI, UI/GroupInclusiveTourUI, ...)
BUS/       Business layer: one service per entity, behind interfaces
DAO/       Data access layer: generic repository, one repository per entity, Unit of Work
DTO/       Entity Framework 6 model (database first) and view models
Utils/     Helpers: input checks, Vietnamese accent removal for search
```

The layers depend on each other in one direction: **UI → BUS → DAO (Repository + Unit of Work) → SQL Server**.

Entities: `Tour`, `TourType`, `TourDetail`, `TourPrice`, `Location`, `GroupInclusiveTour`, `GITDetail`, `Customer`, `TourGuide`, `TourGuideWithGIT`, `Expense`, `ExpenseType`.

## Tech stack

- C#, .NET Framework 4.5.2
- WinForms with the Bunifu UI library
- Entity Framework 6 (database first)
- SQL Server

## Getting started

1. Clone the repository:
   ```bash
   git clone https://github.com/nguyenhuuduc458/tour-management-system.git
   ```
2. Create a `TourManagement` database in SQL Server that matches the model in `DTO/`.
3. Open `PhanLop.sln` in Visual Studio, then update the `TourManagementEntities` connection string in `PhanLop/App.config` and `DTO/App.Config`.
4. Restore NuGet packages, set `PhanLop` as the startup project, and run it.

## Git flow

1. Start from the develop branch: `git checkout develop`
2. Create a feature branch: `git checkout -b feature/{feature_name}`
3. When the feature is done, merge it into develop with `git merge --no-ff feature/{feature_name}` to keep the branch history.
4. Delete the old branch: `git branch -d feature/{feature_name}`
5. Push: `git push origin develop`

## Team

- Nguyễn Hữu Đức
- Mạc Vĩ Hào
- Phạm Minh Hiển

## License

[MIT](LICENSE) © 2020 Nguyễn Hữu Đức
