using System.Security.Cryptography;

public class Student
{

    public string Name { get; set; }
    public int Age { get; set; }
    public double Grade { get; set; }
    public Student(String name, int age, double grade)
    {
        Name = name;
        Age = age;
        Grade = grade;
    }

    public bool IsAdult()
    {
        return Age >= 18;
    }
}