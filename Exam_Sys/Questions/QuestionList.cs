using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Questions
{
    internal class QuestionList : List<Question>
    {
        public string LogFilePath { get; }

        public QuestionList(string logFilePath)
        {
            LogFilePath = logFilePath;
            var dir = Path.GetDirectoryName(logFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }

        public new void Add(Question q)
        {
            base.Add(q);
            LogQuestion(q);
        }

        private void LogQuestion(Question q)
        {
            using var sw = new StreamWriter(LogFilePath, append: true);
            sw.WriteLine("==== Question Entry ====");
            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sw.WriteLine(q.GetDisplayFormat());
            sw.WriteLine("Available Options:");
            foreach (var a in q.Answers)
                sw.WriteLine($" * {a.Text} {(a.IsCorrect ? "[CORRECT]" : "")}");
            sw.WriteLine();
        }

        public static IEnumerable<string> ReadLog(string path)
        {
            if (File.Exists(path))
            {
                return File.ReadAllLines(path);
            }
            else
            {
                return new string[0];
            }
        }
    }
}
