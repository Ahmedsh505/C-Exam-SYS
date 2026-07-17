using Exam_Sys.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Questions
{
    internal abstract class Question : ICloneable, IComparable<Question>
    {
        public Guid Id { get; private set; }
        public string Header { get; set; }
        public string Body { get; set; }
        public double Points { get; set; }
        public AnswerList Answers { get; set; }

        protected Question(string header, string body, double points = 1)
        {
            Id = Guid.NewGuid();
            Header = header;
            Body = body;
            Points = points;
            Answers = new AnswerList();
        }

        public abstract string GetDisplayFormat();

        public virtual object Clone()
        {
            var clone = (Question)MemberwiseClone();
            clone.Id = Guid.NewGuid();
            clone.Answers = (AnswerList)Answers.Clone();
            return clone;
        }

        public int CompareTo(Question other) => Points.CompareTo(other?.Points ?? 0);

        public override string ToString() => $"[{Header}] {Body} ({Points} points)";
        public override bool Equals(object obj) => obj is Question q && Id.Equals(q.Id);
        public override int GetHashCode() => Id.GetHashCode();
    }
}
