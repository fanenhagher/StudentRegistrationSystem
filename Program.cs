using System;
using System.Collections.Generic;
using System.Text;


namespace StudentRegistrationSystem
{ 
    class Program
    {
        static List<Student> students = new List<Student>();
        static List<Course> courses = new List<Course>();

        static void Main(string[] args)
        {
            int choice = 0;

            while (choice != 7)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("   STUDENT REGISTRATION SYSTEM");
                Console.WriteLine("================================");
                Console.WriteLine("1. Register a Student");
                Console.WriteLine("2. Add a Course");
                Console.WriteLine("3. Enroll a Student in a Course");
                Console.WriteLine("4. Display all Students");
                Console.WriteLine("5. Display all Courses");
                Console.WriteLine("6. Generate Registration Report");
                Console.WriteLine("7. Exit");
                Console.Write("/nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Enter a number.");
                    choice = 0;
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            RegisterStudent();
                            break;

                        case 2:
                            AddCourse();
                            break;

                        case 3:
                            EnrollStudent();
                            break;

                        case 4:
                            DisplayStudents();
                            break;

                        case 5:
                            DisplayCourses();
                            break;

                        case 6:
                            GenerateReport();
                            break;

                        case 7:
                            Console.WriteLine("Thank you for using the Student Registration System!");
                            Console.WriteLine("Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Please select a number from 1 to 7.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occured:" + ex.Message);
                }
            }
        }

        staticvoid RegisterStudent()
        {
           Console.WriteLine("\n--- Register a Student ---");
          
            int id;

            Console.Write("Enter Student ID: ");
            if (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                Console.WriteLine("Please enter a valid positive ID.");
                return;
            }

            foreach (Student s in students)
            {
                if (s.StudentID == id)
                {
                    Console.WriteLine("This student ID already exists.");
                    return;
                }
            }
              Console.Write("Enter Student Name: ");
              string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Student name cannot be empty.");
                return;
            }

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email cannot be empty.");
                return;
            }

            Console.Write("Enter Program: ");
            string program = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(program))
            {
                Console.WriteLine("Program cannot be empty.");
                return;
            }


            Student newStudent = new Student(id, name, email, program);

            students.Add(newStudent);
            Console.WriteLine("Student registered successfully!");
        }
        static void AddCourse()
        {
            Console.WriteLine("\n--- Add Course ---");


            Console.Write("Enter Course Code: ");
            string code = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(code))
            {
                Console.WriteLine("Course code cannot be empty.");
                return;
            }

            foreach (Course c in courses)
            {
                if (c.CourseCode.Equals(code,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Course code already exists.");
                    return;
                }
            }
            Console.Write("Enter Course Name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Course name cannot be empty.");
                return;
            }

            Console.Write("Enter Credits (1-6): ");
            int credits;

            if (!int.TryParse(Console.ReadLine(), out credits)
               || credits < 1 || credits > 6)
            {
                {
                    Console.WriteLine("Credits must be between 1 and 6.");
                    return;
                }

                Course newCourse = new Course(code, name, credits);

                courses.Add(newCourse);

                Console.WriteLine("Course added successfully!");
            }

            static void EnrollStudent()
            {
                Console.WriteLine("\n--- Student Enrollment ---");

                Console.Write("Enter Student ID: ");
                int id;

                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("Invalid student ID.");
                    return;
                }


                Student selectedStudent = null;

                foreach (Student s in students)
                {
                    if (s.StudentID == id)
                    {
                        {
                            selectedStudent = s;
                            break;
                        }
                    }

                    if (selectedStudent == null)
                    {
                        Console.WriteLine("Student not found.");
                        return;
                    }

                    Console.Write("Enter Course Code: ");
                    string code = Console.ReadLine();


                    Course selectedCourse = null;

                    foreach (Course c in courses)
                    {
                        if (c.CourseCode.Equals(code,
                    StringComparison.OrdinalIgnoreCase))
                        {
                            selectedCourse = c;
                            break;
                        }
                    }
                    if (selectedCourse == null)
                    {
                        Console.WriteLine("Course not found.");
                        return;
                    }

                    if (selectedStudent.GetRegisteredCourses().Contains(
                        selectedCourse.CourseCode))
                    {
                        Console.WriteLine("Student is already enrolled in this course.");
                        return;
                    }

                    selectedStudent.EnrollInCourse(selectedCourse.CourseCode);

                    Console.WriteLine(selectedStudent.StudentName
               + " successfully enrolled in "
               + selectedCourse.CourseName + "!");
                }

                
                static void DisplayStudents()
                {
                    Console.WriteLine("\n--- All Students ---");

                    if (students.Count == 0)
                    {
                        Console.WriteLine("No students have been registered yet.");
                        return;
                    }


                    foreach (Student s in students)
                    {
                        s.DisplayStudentInfo();

                        Console.WriteLine("Registered Courses:");

                        s.DisplayCourses();

                        Console.WriteLine("----------------------");
                    }
                }

                static void DisplayCourses()
                {
                    Console.WriteLine("\n--- All Courses ---");

                    if (courses.Count == 0)
                    {

                        Console.WriteLine("No courses have been added yet.");
                        return;
                    }

                    foreach (Course c in courses)
                    {
                        c.DisplayCourseInfo();
                        Console.WriteLine("----------------------");
                    }
                }


                static void GenerateReport()
                {
                    StringBuilder report = new StringBuilder();

                    report.AppendLine("==================================");
                    report.AppendLine("   STUDENT REGISTRATION REPORT");
                    report.AppendLine("==================================");


                    if (students.Count == 0)
                    {
                        Console.WriteLine("No students registered yet.");
                        return;
                    }

                    foreach (Student s in students)
                    {
                        report.AppendLine("\nStudent ID: " + s.StudentID);
                        report.AppendLine("Name: " + s.StudentName);
                        report.AppendLine("Email: " + s.Email);
                        report.AppendLine("Program: " + s.ProgramName);

                        report.AppendLine("Registered Courses:");

                        foreach (string code in s.GetRegisteredCourses())
                        {
                            foreach (Course c in courses)
                            {
                                if (c.CourseCode.Equals(code,
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    report.AppendLine("- " + c.CourseCode
                                                                   + " - " + c.CourseName);
                                }
                            }
                        }
                        report.AppendLine("----------------------------------");
                    }

                    Console.WriteLine(report.ToString());
                }
            }
        }






                      