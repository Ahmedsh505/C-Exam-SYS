using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Questions
{
    internal class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string body, double points = 1) : base("Select All", body, points) { }

        public override string GetDisplayFormat()
        {
            var display = ToString() + "\n";

            char[] options = { 'A', 'B', 'C', 'D', 'E', 'F' };
            for (int i = 0; i < Answers.Count; i++)
            {
                display += $"  {options[i]}) {Answers[i].Text}\n";
            }

            display += "(Choose all correct answers - separate with commas)";
            return display;
        }
    }
}
