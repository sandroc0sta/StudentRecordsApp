# Student Records Management Console App

A simple **C# .NET console application** for managing student records. It uses **SQLite** as the database and provides features for adding, viewing, searching, sorting, and exporting student information.

---

## Features

* Add new students (name, age, grade)
* View all student records
* Filter students (passed / failed)
* Sort students (by name, age, grade)
* Search for a student by ID
* Save filtered or sorted results to a text file
* Data persistence with **SQLite database**

---

## Installation

1. Clone the repository:

   ```sh
   git clone https://github.com/your-username/StudentRecordsApp.git
   cd StudentRecordsApp
   ```

2. Restore dependencies (this will download SQLite and any other required packages):

   ```sh
   dotnet restore
   ```

3. Run the program:

   ```sh
   dotnet run
   ```

---

## How It Works

### 1. Program Entry Point

The application starts in `Program.cs`, which contains the main **menu loop**:

```csharp
while (option != 4)
{
    Console.Clear();
    Console.WriteLine("Choose an option:\n");
    Console.WriteLine("(1) - See records");
    Console.WriteLine("(2) - Add new Student");
    Console.WriteLine("(3) - Search for a Record by student ID");
    Console.WriteLine("(4) - Exit");
    option = ReadIntInput("Choose an option: ", 1, 4);

    switch (option)
    {
        case 1: RecordsMenu(); break;
        case 2: AddStudent(); break;
        case 3: SearchMenu(); break;
        case 4: Console.WriteLine("Shutting down..."); break;
    }
}
```

This provides a **text-based menu** for interacting with the database.

### 2. Adding Students

Users are prompted for input, which is then saved in the **SQLite database**:

```csharp
int age = ReadIntInput("Enter student age: ", 1, 120);
int grade = ReadIntInput("Enter student grade: ", 0, 100);

db.AddStudent(new Student(name, age, grade));
```

### 3. Viewing and Filtering Records

Records can be shown based on conditions:

```csharp
var students = db.GetStudents(filter: "passed");
```

Filtering logic is handled in `Database.cs` with SQL queries.

### 4. Sorting Records

Sorting is done via a menu option and passed as SQL query ordering:

```csharp
var students = db.GetStudents(sortBy: "age");
```

### 5. Exporting Data to File

Users can save results into a **text file**:

```csharp
SaveRecordsToFile(students, "SortedByAge");
```

The program creates a `StudentData` folder if it doesn’t exist.

---

## Database Interaction

The `Database.cs` file wraps all **SQLite interactions**:

* Creating the database file if it does not exist
* Creating the `Students` table
* Adding new students with `INSERT`
* Fetching students with `SELECT`
* Sorting & filtering with SQL queries

Example query in `Database.cs`:

```csharp
cmd.CommandText = "SELECT * FROM Students WHERE Grade >= 10";
```

---

## Dependencies

* [.NET 6+](https://dotnet.microsoft.com/)
* [System.Data.SQLite](https://system.data.sqlite.org/index.html/doc/trunk/www/index.wiki)

---

# Studentenverwaltung Konsolen-App

Eine einfache **C# .NET Konsolenanwendung** zur Verwaltung von Studentendaten. Sie verwendet **SQLite** als Datenbank und bietet Funktionen zum Hinzufügen, Anzeigen, Suchen, Sortieren und Exportieren von Studenteninformationen.

---

## Funktionen

* Neue Studenten hinzufügen (Name, Alter, Note)
* Alle Studentendaten anzeigen
* Studenten filtern (bestanden / nicht bestanden)
* Studenten sortieren (nach Name, Alter, Note)
* Studenten nach ID suchen
* Gefilterte oder sortierte Ergebnisse in einer Textdatei speichern
* Datenpersistenz mit **SQLite-Datenbank**

---

## Installation

1. Repository klonen:

   ```sh
   git clone https://github.com/dein-benutzername/StudentRecordsApp.git
   cd StudentRecordsApp
   ```

2. Abhängigkeiten wiederherstellen (dies lädt SQLite und andere benötigte Pakete herunter):

   ```sh
   dotnet restore
   ```

3. Programm starten:

   ```sh
   dotnet run
   ```

---

## Funktionsweise

### 1. Programmeinstieg

Die Anwendung startet in `Program.cs`, das die Hauptmenü-Schleife enthält (siehe englisches Beispiel oben).

### 2. Studenten hinzufügen

Eingaben werden abgefragt und in die **SQLite-Datenbank** gespeichert.

### 3. Datensätze anzeigen und filtern

Anzeigen z. B. nur bestandener Studenten:

```csharp
var students = db.GetStudents(filter: "passed");
```

### 4. Datensätze sortieren

Sortieren nach z. B. Alter:

```csharp
var students = db.GetStudents(sortBy: "age");
```

### 5. Daten exportieren

Benutzer können Ergebnisse in einer Textdatei speichern. Das Programm erstellt bei Bedarf den Ordner `StudentData`.

---

## Datenbank-Interaktion

`Database.cs` kapselt alle **SQLite-Operationen** (Tabellen erstellen, Datensätze hinzufügen, abfragen, sortieren, filtern).

---

## Abhängigkeiten

* [.NET 6+](https://dotnet.microsoft.com/)
* [System.Data.SQLite](https://system.data.sqlite.org/index.html/doc/trunk/www/index.wiki)
