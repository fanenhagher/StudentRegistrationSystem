using System;
using System.Collections.Generic;
namespace StudentRegistrationSystem
{
    public class Student
    {
        // Private fields
        private int studentID;
        private string studentName;
        private string email;
        private string programName;
        private List<string> registeredCourses = new List<string>();

        public int StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }
        public string StudentName
        {
            get { return studentName; }
            set { studentName = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string ProgramName
        {
            get { return programName; }
            set { programName = value; }
        }

        public Student(int id, string name, string emailAddress, string program)
        {
            studentID = id;
            studentName = name;
            email = emailAddress;
            programName = program;
        }

        public void DisplayStudentInfo()
        {
            Console.WriteLine("ID: " + studentID);
            Console.WriteLine("Name: " + studentName);
            Console.WriteLine("Email: " + email);
            Console.WriteLine("Program: " + programName);
        }


        public void EnrollInCourse(string courseCode)
        {
            if (!registeredCourses.Contains(courseCode))
            {
                registeredCourses.Add(courseCode);
            }
        }


        public void DisplayCourses()
        {
            foreach (string course in registeredCourses)
            {
                Console.WriteLine("- " + course);
            }
        }
        public List<string> GetRegisteredCourses()
        {
            return registeredCourses;
        }
    }
}
