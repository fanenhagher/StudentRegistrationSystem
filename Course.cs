using System;

namespace StudentRegistrationSystem
{
   public class Course
    {
        // Private fields
        private string courseCode;
        private string courseName;
        private int credits;
        public string CourseCode
        {
            get { return courseCode; }
            set { courseCode = value; }
}

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }


        public int Credits
        {
            get { return credits; }
            set { credits = value; }
        }

        public Course(string code, string name, int courseCredits)
        {
            courseCode = code;
            courseName = name;
            credits = courseCredits;
        }

        public void DisplayCourseInfo()
        {
            Console.WriteLine("Course Code: " + courseCode);
            Console.WriteLine("Course Name: " + courseName);
            Console.WriteLine("Credits: " + credits);
        }
    }
}