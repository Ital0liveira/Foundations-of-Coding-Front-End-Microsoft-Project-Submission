using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public List<double> Grades { get; set; } = new List<double>();


    public double CalculateAverageGrade()
    {
        if (Grades.Count == 0)
        {
            return 0;
        }

        double sum = 0;
      
        foreach (var grade in Grades)
        {
            sum += grade;
        }
        return sum / Grades.Count;
    }
}

public class Program
{
    
    public static Dictionary<int, Student> studentRecords = new Dictionary<int, Student>();

    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Student Grade Management System!");

       
        while (true)
        {
            DisplayMenu();
            string choice = Console.ReadLine();

            
            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    AddGrade();
                    break;
                case "3":
                    CalculateAndDisplayAverage();
                    break;
                case "4":
                    DisplayAllRecords();
                    break;
                case "5":
                    Console.WriteLine("Exiting the application. Goodbye!");
                    return; 
                default:
                    Console.WriteLine("Invalid choice. Please enter a number from 1 to 5.");
                    break;
            }
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    public static void DisplayMenu()
    {
        Console.Clear();
        Console.WriteLine("Please choose an option:");
        Console.WriteLine("1. Add a new student");
        Console.WriteLine("2. Add grades to a student");
        Console.WriteLine("3. Calculate and display a student's average grade");
        Console.WriteLine("4. Display all student records");
        Console.WriteLine("5. Exit");
        Console.Write("Enter your choice: ");
    }

    public static void AddStudent()
    {
        Console.Write("Enter student ID: ");
        int id;
        
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

       
        if (studentRecords.ContainsKey(id))
        {
            Console.WriteLine($"A student with ID {id} already exists.");
            return;
        }

        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        
        Student newStudent = new Student { StudentId = id, Name = name };
        studentRecords.Add(id, newStudent);
        Console.WriteLine($"Student '{name}' with ID '{id}' added successfully.");
    }

    public static void AddGrade()
    {
        Console.Write("Enter student ID to add a grade: ");
        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

       
        if (!studentRecords.ContainsKey(id))
        {
            Console.WriteLine($"No student found with ID {id}.");
            return;
        }

        Console.Write("Enter the grade to add: ");
        double grade;
        if (!double.TryParse(Console.ReadLine(), out grade))
        {
            Console.WriteLine("Invalid grade. Please enter a valid number.");
            return;
        }

        
        studentRecords[id].Grades.Add(grade);
        Console.WriteLine($"Grade {grade} added to student '{studentRecords[id].Name}'.");
    }

    public static void CalculateAndDisplayAverage()
    {
        Console.Write("Enter student ID to calculate average grade: ");
        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

        if (!studentRecords.ContainsKey(id))
        {
            Console.WriteLine($"No student found with ID {id}.");
            return;
        }

       
        Student student = studentRecords[id];
        double average = student.CalculateAverageGrade();

        Console.WriteLine($"Average grade for '{student.Name}' is: {average:F2}");
    }

    public static void DisplayAllRecords()
    {
        if (studentRecords.Count == 0)
        {
            Console.WriteLine("No student records found.");
            return;
        }

        Console.WriteLine("--- Student Records ---");
      
        foreach (var studentEntry in studentRecords)
        {
            Student student = studentEntry.Value;
            Console.WriteLine($"\nStudent ID: {student.StudentId}");
            Console.WriteLine($"Name: {student.Name}");
            Console.Write("Grades: ");
            if (student.Grades.Count == 0)
            {
                Console.WriteLine("None");
            }
            else
            {
               
                for (int i = 0; i < student.Grades.Count; i++)
                {
                    Console.Write(student.Grades[i]);
                    if (i < student.Grades.Count - 1)
                    {
                        Console.Write(", ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Average Grade: {student.CalculateAverageGrade():F2}");
        }
        Console.WriteLine("-----------------------");
    }
}