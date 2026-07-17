using Exam_Sys.Answers;
using Exam_Sys.Exam;
using Exam_Sys.Questions;
using System;
using System.Collections.Generic;
using Exam_Sys.Subjects;
using Exam_Sys.Students;
using Exam_Sys.Security;

namespace Exam_Sys
{
    public enum TestMode { Pending, InProgress, Completed }

    public delegate void TestStartedEventHandler(object sender, TestEventArgs e);

    public class TestEventArgs : EventArgs
    {
        public string Notification { get; }
        public TestEventArgs(string notification) { Notification = notification; }
    }

    internal class Program
    {
        static void Main()
        {
            var course = new Subject("Data Structures & Algorithms", "CS202");

            var practiceTest = new PracticeExam("DSA Practice Assessment", TimeSpan.FromMinutes(15), course);
            var finalAssessment = new FinalExam("DSA Final Examination", TimeSpan.FromMinutes(120), course);

            var question1 = new TrueFalseQuestion("A binary search tree guarantees O(log n) search time in all cases.", 2);
            question1.SetCorrectAnswer(false);

            var question2 = new ChooseOneQuestion("What is the time complexity of inserting an element at the beginning of an array?", 2);
            question2.Answers.Add(new Answer("O(1)"));
            question2.Answers.Add(new Answer("O(n)"));
            question2.Answers.Add(new Answer("O(log n)"));
            question2.Answers.Add(new Answer("O(n²)"));
            question2.SetCorrectAnswer(1);

            var question3 = new ChooseAllQuestion("Which data structures use LIFO (Last In, First Out) principle?", 3);
            question3.Answers.Add(new Answer("Stack", true));
            question3.Answers.Add(new Answer("Queue", false));
            question3.Answers.Add(new Answer("Function Call Stack", true));
            question3.Answers.Add(new Answer("Linked List", false));

            var question4 = new ChooseOneQuestion("Which sorting algorithm has the best average-case time complexity?", 2);
            question4.Answers.Add(new Answer("Bubble Sort"));
            question4.Answers.Add(new Answer("Selection Sort"));
            question4.Answers.Add(new Answer("Merge Sort"));
            question4.Answers.Add(new Answer("Insertion Sort"));
            question4.SetCorrectAnswer(2);

            practiceTest.Questions.Add(question1);
            practiceTest.Questions.Add(question2);
            practiceTest.Questions.Add(question3);

            finalAssessment.Questions.Add((Question)question1.Clone());
            finalAssessment.Questions.Add((Question)question2.Clone());
            finalAssessment.Questions.Add((Question)question3.Clone());
            finalAssessment.Questions.Add(question4);

            // Demo accounts only — see README for the login table.
            var registeredStudents = new List<Student>
            {
                new Student("Sarah Johnson", "ST2001", "sarah.j", "demo123"),
                new Student("Michael Chen", "ST2002", "mike.c", "demo456"),
                new Student("Emma Rodriguez", "ST2003", "emma.r", "demo789"),
                new Student("Ahmed Sherif", "CS2004", "ahmed.s", "demo2026")
            };

            Console.WriteLine(new string('-', 60));
            Console.WriteLine("          STUDENT AUTHENTICATION PORTAL");
            Console.WriteLine(new string('-', 60));
            Console.Write(" Enter Username: ");
            string username = Console.ReadLine()?.Trim();
            Console.Write(" Enter Password: ");
            string password = SecureInput.ReadPassword()?.Trim();
            Student authenticatedStudent = null;
            foreach (var student in registeredStudents)
            {
                if (student.AuthenticateUser(username, password))
                {
                    authenticatedStudent = student;
                    break;
                }
            }

            if (authenticatedStudent == null)
            {
                Console.WriteLine("\n AUTHENTICATION FAILED - Access Denied");
                Console.WriteLine("Please check your credentials and try again.");
                return;
            }

            Console.WriteLine($"\n Welcome back, {authenticatedStudent.FullName}!");
            Console.WriteLine($"Student ID: {authenticatedStudent.StudentId}");

            practiceTest.TestStarted += authenticatedStudent.OnTestStarted;
            finalAssessment.TestStarted += authenticatedStudent.OnTestStarted;

            Console.WriteLine("\n" + new string('─', 50));
            Console.WriteLine(" Available Assessments:");
            Console.WriteLine("   [1] Practice Test (15 minutes)");
            Console.WriteLine("   [2] Final Exam (120 minutes)");
            Console.WriteLine(new string('─', 50));
            Console.Write("Select your choice (1 or 2): ");
            var selection = Console.ReadLine()?.Trim();

            if (selection == "1")
            {
                practiceTest.Status = TestMode.InProgress;
                practiceTest.DisplayExam();
            }
            else if (selection == "2")
            {
                finalAssessment.Status = TestMode.InProgress;
                finalAssessment.DisplayExam();
            }
            else
            {
                Console.WriteLine(" Invalid selection. Please choose 1 or 2.");
                return;
            }

            Console.WriteLine("\n Question Log Preview (First 30 lines):");
            Console.WriteLine(new string('─', 50));

            var logEntries = QuestionList.ReadLog(practiceTest.Questions.LogFilePath);
            int lineCounter = 0;
            foreach (var entry in logEntries)
            {
                if (lineCounter >= 150) break;
                Console.WriteLine(entry);
                lineCounter++;
            }

            Console.WriteLine("\nThank you for using the Exam System! ");
        }
    }
}
