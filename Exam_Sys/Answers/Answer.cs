using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Answers
{
    public class Answer : ICloneable
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Answer(string text, bool isCorrect = false)
        {
            Text = text;
            IsCorrect = isCorrect;
        }

        public object Clone() => new Answer(Text, IsCorrect);

        public override string ToString() => $"{Text} {(IsCorrect ? "[Correct]" : "")}";
    }
}
