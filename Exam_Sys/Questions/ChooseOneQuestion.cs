using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Questions
{
    internal class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string body, double points = 1) : base("Multiple Choice", body, points) { }

        public override string GetDisplayFormat()
        {
            var display = ToString() + "\n";

            char[] options = { 'A', 'B', 'C', 'D', 'E', 'F' };
            for (int i = 0; i < Answers.Count; i++)
            {
                display += $"  {options[i]}) {Answers[i].Text}\n";
            }

            return display.TrimEnd('\n');
        }

        public void SetCorrectAnswer(int index)
        {
            if (index < 0 || index >= Answers.Count) throw new ArgumentOutOfRangeException();
            for (int i = 0; i < Answers.Count; i++)
                Answers[i].IsCorrect = (i == index);
        }
    }
}
