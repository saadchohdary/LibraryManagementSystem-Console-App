# Library Management System (C# Console + JSON)

A simple console-based Library Management System written in C# (.NET 8). Data is stored as JSON (`books.json`) using `System.Text.Json`.

## ✨ Features
- Add, view, update, and delete books
- Data persisted in a JSON file
- Input validation using `int.TryParse`
- Clean, beginner-friendly structure

## 🛠️ Requirements
- .NET 8 SDK or higher
- Windows/Linux/MacOS terminal

## ▶️ How to Run
```bash
# from the project folder
dotnet run
```

## 📁 Project Structure
```
LibraryManagementSystem/
 ├─ Program.cs
 ├─ Books.cs
 └─ books.json   # auto-created after first save
```

## 🧪 Sample JSON
```json
[
  {
    "Title": "Clean Code",
    "Author": "Robert C. Martin",
    "Id": 1,
    "Copies": 3,
    "YearPublished": 2008
  }
]
```

## 🚀 Next Steps
- Add search & sort
- Export to CSV
- Migrate to SQLite + Entity Framework Core
- Build a Web API in ASP.NET Core

## 📄 License
MIT (optional)
