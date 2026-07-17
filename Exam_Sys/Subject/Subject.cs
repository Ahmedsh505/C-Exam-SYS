using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Subjects
{
    internal class Subject
    {
        public string Title { get; }
        public string SubjectCode { get; }

        public Subject(string title, string subjectCode)
        {
            Title = title;
            SubjectCode = subjectCode;
        }

        public override string ToString() => $"{SubjectCode}: {Title}";
    }
}
