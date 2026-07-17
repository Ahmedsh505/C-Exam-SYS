using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_Sys.Students
{
    internal class Student
    {
        public string FullName { get; set; }
        public string StudentId { get; set; }
        public string LoginName { get; set; }
        private string AccessCode { get; set; }

        public Student(string fullName, string studentId, string loginName, string accessCode)
        {
            FullName = fullName;
            StudentId = studentId;
            LoginName = loginName;
            AccessCode = accessCode;
        }

        public bool AuthenticateUser(string username, string password)
        {
            return LoginName == username && AccessCode == password;
        }

        public void OnTestStarted(object sender, TestEventArgs e)
        {
            Console.WriteLine($">> Notification for {FullName}: {e.Notification}");
        }

        public override string ToString() => $"{FullName} (ID: {StudentId})";
    }
}
