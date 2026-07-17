using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Answers
{
    internal class AnswerList : List<Answer>, ICloneable
    {
        public object Clone()
        {
            var copy = new AnswerList();
            foreach (var a in this)
                copy.Add((Answer)a.Clone());
            return copy;
        }
    }
}
