# COMP1551 Music Festival Management System

This is my final COMP1551 coursework project. I built a Music Festival Management System in C# to manage performers, crew members and vendors.

## System Structure

I used a three-tier structure:

1. **Presentation tier:** `FestivalUI` and `WindowsForms` show information and collect input. The controllers handle the user's actions.
2. **Business tier:** `FestivalManager` checks the rules before records are saved. The classes in `Model` represent the people in the festival.
3. **Data tier:** `Repository` reads and writes records in MySQL. This means changes are stored in a database, not only in memory.

The system can add, list, filter, edit and delete records. It also supports multiple genres for a performer and multiple product categories for a vendor.

## Requirements

- Windows with .NET Framework 4.7.2
- MySQL
- The `MySql.Data` package used by the project

Run `databasescheme.sql` to create the database. You can run `sampledata.sql` if you want example records. Check the MySQL connection settings in `App.config` for your own computer. Do not put a real database password in a public repository.

## How to open the system

Build `MusicLibraryManagement.csproj` first. The program opens the **Windows Forms GUI by default**. You can run the built `bin\Debug\MusicLibraryManagement.exe` file, or use `RunWindowsForms.cmd` after building.

I also made a console interface. To open it, run this command in the project folder after building:

```powershell
.\bin\Debug\MusicLibraryManagement.exe --console
```

The `--console` argument tells `Program.cs` to start the console menu instead of the GUI. Both interfaces use the same manager and MySQL repository.
