using Exam_Sys.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exam_Sys.Subjects;

namespace Exam_Sys.Exam
{
    internal class PracticeExam : Exam<Question>
    {
        public PracticeExam(string examTitle, TimeSpan timeLimit, Subject courseSubject) : base(examTitle, timeLimit, courseSubject) { }

        public override void DisplayExam()
        {
            ConductExam();

            Console.WriteLine("\n" + new string('*', 60));
            Console.WriteLine("           PRACTICE EXAM REVIEW");
            Console.WriteLine(new string('*', 60));

            foreach (var responseEntry in StudentResponses)
            {
                var question = responseEntry.Key;
                Console.WriteLine(question.GetDisplayFormat());

                var correctAnswers = new List<string>();
                foreach (var answer in question.Answers)
                {
                    if (answer.IsCorrect)
                    {
                        correctAnswers.Add(answer.Text);
                    }
                }

                var studentAnswers = new List<string>();
                foreach (var answer in responseEntry.Value)
                {
                    studentAnswers.Add(answer.Text);
                }

                Console.WriteLine("✓ Correct Answer(s): " + string.Join(", ", correctAnswers));
                Console.WriteLine("► Your Answer(s): " + string.Join(", ", studentAnswers));
                Console.WriteLine();
            }

            double totalPoints = 0;
            foreach (var question in Questions)
            {
                totalPoints += question.Points;
            }

            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"FINAL SCORE: {CalculateScore()} / {totalPoints} points");
            Console.WriteLine(new string('=', 50));
        }
    }
}
