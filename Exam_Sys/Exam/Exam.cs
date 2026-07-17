using Exam_Sys.Answers;
using Exam_Sys.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exam_Sys.Subjects;

namespace Exam_Sys.Exam
{
    internal abstract class Exam<TQuestion> : ICloneable, IComparable<Exam<TQuestion>>
           where TQuestion : Question
    {
        public event TestStartedEventHandler TestStarted;

        public string ExamTitle { get; }
        public TimeSpan TimeLimit { get; }
        public Subject CourseSubject { get; }
        public TestMode Status
        {
            get => _status;
            set
            {
                _status = value;
                if (_status == TestMode.InProgress)
                    OnTestStarted(new TestEventArgs($"Assessment '{ExamTitle}' has begun for {CourseSubject}."));
            }
        }
        private TestMode _status = TestMode.Pending;

        public QuestionList Questions { get; }
        public Dictionary<TQuestion, AnswerList> StudentResponses { get; private set; } = new();

        protected Exam(string examTitle, TimeSpan timeLimit, Subject courseSubject)
        {
            ExamTitle = examTitle;
            TimeLimit = timeLimit;
            CourseSubject = courseSubject;
            Questions = new QuestionList($"logs/{Guid.NewGuid():N}_questions.log");
        }

        protected virtual void OnTestStarted(TestEventArgs e) => TestStarted?.Invoke(this, e);

        public abstract void DisplayExam();

        public virtual void ConductExam()
        {
            StudentResponses.Clear();
            foreach (var questionBase in Questions)
            {
                if (questionBase is not TQuestion typedQuestion) continue;

                Console.WriteLine("\n" + new string('=', 60));
                Console.WriteLine(typedQuestion.GetDisplayFormat());
                Console.WriteLine(new string('-', 40));
                Console.Write("Enter your response: ");
                var userInput = Console.ReadLine() ?? "";
                StudentResponses[typedQuestion] = ProcessUserInput(userInput, typedQuestion);
            }
            Status = TestMode.Completed;
        }

        protected virtual AnswerList ProcessUserInput(string input, TQuestion question)
        {
            var responses = new AnswerList();
            var inputParts = input.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in inputParts)
            {
                var trimmedPart = part.Trim().ToUpper();
                int answerIndex = -1;

                if (trimmedPart == "A") answerIndex = 0;
                else if (trimmedPart == "B") answerIndex = 1;
                else if (trimmedPart == "C") answerIndex = 2;
                else if (trimmedPart == "D") answerIndex = 3;
                else if (trimmedPart == "E") answerIndex = 4;
                else if (trimmedPart == "F") answerIndex = 5;
                else if (int.TryParse(trimmedPart, out int numIndex))
                {
                    answerIndex = numIndex - 1;
                }

                if (answerIndex >= 0 && answerIndex < question.Answers.Count)
                    responses.Add((Answer)question.Answers[answerIndex].Clone());
            }
            return responses;
        }

        public virtual double CalculateScore()
        {
            double totalScore = 0;
            foreach (var responseEntry in StudentResponses)
            {
                var question = responseEntry.Key;
                var studentAnswers = responseEntry.Value;

                var studentTexts = new List<string>();
                foreach (var answer in studentAnswers)
                {
                    studentTexts.Add(answer.Text);
                }
                studentTexts.Sort();

                var correctTexts = new List<string>();
                foreach (var answer in question.Answers)
                {
                    if (answer.IsCorrect)
                    {
                        correctTexts.Add(answer.Text);
                    }
                }
                correctTexts.Sort();

                if (CompareAnswerLists(studentTexts, correctTexts))
                    totalScore += question.Points;
            }
            return totalScore;
        }

        private bool CompareAnswerLists(List<string> list1, List<string> list2)
        {
            if (list1.Count != list2.Count)
                return false;

            for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i] != list2[i])
                    return false;
            }

            return true;
        }

        public object Clone()
        {
            var clone = (Exam<TQuestion>)MemberwiseClone();
            clone.StudentResponses = new Dictionary<TQuestion, AnswerList>();
            return clone;
        }

        public int CompareTo(Exam<TQuestion> other) => Questions.Count.CompareTo(other?.Questions.Count ?? 0);
        public override string ToString() => $"{ExamTitle} | {CourseSubject} | {Questions.Count} Questions";
    }
}
