using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

class Program
{
    static Database db = new Database();

    static void Main(string[] args)
    {
        int option = 0;

        while (option != 4)
        {
            Console.Clear();
            Console.WriteLine("Choose an option:\n");
            Console.WriteLine("(1) - See records");
            Console.WriteLine("(2) - Add new Student");
            Console.WriteLine("(3) - Search for a Record by student ID");
            Console.WriteLine("(4) - Exit");
            option = ReadIntInput("Choose an option: ", 1, 4);

            Console.WriteLine();

            switch (option)
            {
                case 1:
                    RecordsMenu();
                    break;

                case 2:
                    AddStudent();
                    break;

                case 3:
                    SearchMenu();
                    break;

                case 4:
                    Console.WriteLine("Shutting down...");
                    break;

                default:
                    Console.WriteLine("Option invalid. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static void RecordsMenu()
    {
        bool backToMain = false;
        while (!backToMain)
        {
            Console.Clear();
            Console.WriteLine("Select an option:");
            Console.WriteLine("(1) - Show passed students");
            Console.WriteLine("(2) - Show failed students");
            Console.WriteLine("(3) - Sort by name");
            Console.WriteLine("(4) - Sort by age");
            Console.WriteLine("(5) - Sort by grade");
            Console.WriteLine("(6) - Return to main menu");

            int suboption = ReadIntInput("Select an option: ", 1, 6);

            switch (suboption)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Students who passed:\n");
                    showPassed();
                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("Students who failed:\n");
                    showFailed();
                    break;

                case 3:
                case 4:
                case 5:
                    Console.Clear();
                    sort(suboption);
                    break;

                case 6:
                    backToMain = true;
                    break;

                default:
                    Console.WriteLine("Invalid option. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static void SearchMenu()
    {
        bool backToMain = false;
        while (!backToMain)
        {
            Console.Clear();
            int ID = ReadIntInput("Enter student ID (0 to return): ", 1, 9999, allowZero: true);
            if (ID == 0)
            {
                backToMain = true;
                continue;
            }
            SearchStudentByID(ID);
        }
    }

    static void AddStudent()
    {
        Console.Clear();
        string name;
        do
        {
            Console.Write("Enter student name: ");
            name = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(name));

        int age = ReadIntInput("Enter student age: ", 1, 120);
        int grade = ReadIntInput("Enter student grade: ", 0, 100);

        db.AddStudent(new Student(name, age, grade));
        Console.Clear();
        Console.WriteLine("Record added successfully!\n");
        Pause();
    }

    static void SearchStudentByID(int ID)
    {
        Student student = db.GetStudentById(ID);
        if (student != null)
        {
            PrintStudent(ID, student);
        }
        else
        {
            Console.WriteLine("Student not found");
        }
        Pause();
    }

    static void PrintStudent(int id, Student student)
    {
        Console.WriteLine($"ID: {id}");
        Console.WriteLine(student.Name);
        Console.WriteLine(student.Age);
        Console.WriteLine(student.IsAdult() ? "Adult" : "Minor");
        Console.WriteLine($"Grade: {student.Grade}");
        Console.WriteLine(student.Grade >= 10 ? "Passed" : "Failed");
        Console.WriteLine();
    }

    static void showPassed()
    {
        var students = db.GetStudents(filter: "passed");

        foreach (var (id, student) in students)
        {
            PrintStudent(id, student);
        }

        Console.Write("Do you want to save this list to a text file? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            SaveRecordsToFile(students, "Passed");
        }

        Pause();
    }

    static void showFailed()
    {
        var students = db.GetStudents(filter: "failed");

        foreach (var (id, student) in students)
        {
            PrintStudent(id, student);
        }

        Console.Write("Do you want to save this list to a text file? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            SaveRecordsToFile(students, "Failed");
        }

        Pause();
    }

    static void sort(int sortType)
    {
        string sortBy = sortType switch
        {
            3 => "name",
            4 => "age",
            5 => "grade",
            _ => null
        };

        if (sortBy == null)
        {
            Console.WriteLine("Error. Press Enter to return.");
            Console.ReadLine();
            return;
        }

        var students = db.GetStudents(sortBy: sortBy);

        Console.WriteLine($"Sorted by {sortBy}:\n");

        foreach (var (id, student) in students)
        {
            PrintStudent(id, student);
        }

        Console.Write("Do you want to save this list to a text file? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            SaveRecordsToFile(students, $"Sortedby{sortBy}");
        }

        Pause();
    }

    static void SaveRecordsToFile(List<(int Id, Student Student)> students, string opType, string folderName = "StudentData")
    {
        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), folderName);

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string filePath = Path.Combine(folderPath, opType + ".txt");

        using var writer = new StreamWriter(filePath);
        foreach (var (id, s) in students)
        {
            writer.WriteLine($"ID: {id}");
            writer.WriteLine($"Name: {s.Name}");
            writer.WriteLine($"Age: {s.Age}");
            writer.WriteLine(s.IsAdult() ? "Adult" : "Minor");
            writer.WriteLine($"Grade: {s.Grade}");
            writer.WriteLine(s.Grade >= 10 ? "Passed" : "Failed");
            writer.WriteLine();
        }

        Console.WriteLine($"Data saved to {filePath}");
    }

    static void Pause()
    {
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    static int ReadIntInput(string prompt, int min, int max, bool allowZero = false)
    {
        int value;
        bool valid = false;

        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out value) || (!allowZero && (value < min || value > max)) || (allowZero && (value < 0 || value > max)))
            {
                if (allowZero)
                    Console.WriteLine($"Please enter a number between 0 and {max}.");
                else
                    Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
            else
            {
                valid = true;
            }
        } while (!valid);

        return value;
    }


}
