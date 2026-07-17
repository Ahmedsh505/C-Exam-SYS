using Exam_Sys.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exam_Sys.Subjects;

namespace Exam_Sys.Exam
{
    internal class FinalExam : Exam<Question>
    {
        public FinalExam(string examTitle, TimeSpan timeLimit, Subject courseSubject) : base(examTitle, timeLimit, courseSubject) { }

        public override void DisplayExam()
        {
            ConductExam();

            Console.WriteLine("\n" + new string('-', 50));
            Console.WriteLine("    EXAM SUBMITTED SUCCESSFULLY");
            Console.WriteLine(new string('-', 50));

            double totalPoints = 0;
            foreach (var question in Questions)
            {
                totalPoints += question.Points;
            }

            Console.WriteLine($"\n YOUR SCORE: {CalculateScore()} / {totalPoints} points");
        }
    }
}
