using Exam_Sys.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Questions
{
    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string body, double points = 1) : base("True/False", body, points)
        {
            Answers.Add(new Answer("True"));
            Answers.Add(new Answer("False"));
        }

        public void SetCorrectAnswer(bool trueIsCorrect)
        {
            Answers[0].IsCorrect = trueIsCorrect;
            Answers[1].IsCorrect = !trueIsCorrect;
        }

        public override string GetDisplayFormat() =>
            $"{ToString()}\n  A) True\n  B) False";
    }
}
