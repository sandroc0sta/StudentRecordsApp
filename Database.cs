using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class Database
{
    private const string DbFile = "students.db";

    public Database()
    {
        using var connection = new SqliteConnection($"Data Source={DbFile}");
        connection.Open();

        var tableCmd = connection.CreateCommand();
        tableCmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Students (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Age INTEGER NOT NULL,
                Grade REAL NOT NULL
            )";
        tableCmd.ExecuteNonQuery();
    }

    public void AddStudent(Student s)
    {
        using var connection = new SqliteConnection($"Data Source={DbFile}");
        connection.Open();

        var insertCmd = connection.CreateCommand();
        insertCmd.CommandText = "INSERT INTO Students (Name, Age, Grade) VALUES (@name, @age, @grade)";
        insertCmd.Parameters.AddWithValue("@name", s.Name);
        insertCmd.Parameters.AddWithValue("@age", s.Age);
        insertCmd.Parameters.AddWithValue("@grade", s.Grade);
        insertCmd.ExecuteNonQuery();
    }

    public Student GetStudentById(int id)
    {
        using var connection = new SqliteConnection($"Data Source={DbFile}");
        connection.Open();

        var selectCmd = connection.CreateCommand();
        selectCmd.CommandText = "SELECT Name, Age, Grade FROM Students WHERE Id = @id";
        selectCmd.Parameters.AddWithValue("@id", id);

        using var reader = selectCmd.ExecuteReader();
        if (reader.Read())
        {
            return new Student(
                reader.GetString(0),
                reader.GetInt32(1),
                reader.GetDouble(2)
            );
        }
        return null;
    }

    public List<(int Id, Student Student)> GetStudents(string filter = null, string sortBy = null)
    {
        var students = new List<(int, Student)>();

        using var connection = new SqliteConnection($"Data Source={DbFile}");
        connection.Open();

        var selectCmd = connection.CreateCommand();

        // Base query
        string query = "SELECT Id, Name, Age, Grade FROM Students";

        // Filter
        if (filter == "passed")
            query += " WHERE Grade >= 10";
        else if (filter == "failed")
            query += " WHERE Grade < 10";

        // Sort
        if (sortBy == "name")
            query += " ORDER BY Name COLLATE NOCASE";
        else if (sortBy == "age")
            query += " ORDER BY Age";
        else if (sortBy == "grade")
            query += " ORDER BY Grade";

        selectCmd.CommandText = query;

        using var reader = selectCmd.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            var student = new Student(
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetDouble(3)
            );
            students.Add((id, student));
        }

        return students;
    }
}
