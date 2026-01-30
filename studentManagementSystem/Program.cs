namespace studentManagementSystem
{
    internal class Program
    {
        class Student
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public List<string> Courses { get; set; }
            public Student(string name, int id)
            {
                Name = name;
                ID = id;
                Courses = new List<string>();
            }

            public Student(Student s)
            {
                Name = s.Name;
                ID = s.ID;
                Courses = new List<string>();
            }

            public void EnrollCourses(string courseName)
            {
                if (!Courses.Contains(courseName)) Courses.Add(courseName);
            }

            public void DisplayDetails()
            {
                Console.WriteLine($"ID: {ID}, Name: {Name}.");
                Console.WriteLine("Courses: ");
                if (Courses.Count == 0)
                    Console.WriteLine("None");
                else
                {
                    Console.WriteLine(string.Join(",", Courses));
                }
                Console.WriteLine("");
            }
        }

        class Course
        {
            public string Name { get; set; }
            public string Instructor { get; set; }

            public Course(string name, string instructor)
            {
                Name = name;
                Instructor = instructor;
            }

            public void DisplayDetails()
            {
                Console.WriteLine($"Course: {Name}, Instructor: {Instructor}.");
            }

        }

        class School
        {
            List<Student> students = new List<Student>();
            List<Course> courses = new List<Course>();

            public void AddStudent(Student newStudent)
            {
                students.Add(newStudent);
            }
            public void AddCourse(Course newCourse)
            {
                courses.Add(newCourse);

            }

            public void EnrollStudentInCourse(int studentID, string courseName)
            {
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].ID == studentID)
                    {
                        students[i].EnrollCourses(courseName);
                        Console.WriteLine("Student enrolled successfully.");
                        return;
                    }
                }
                Console.WriteLine("Student not found.");
            }

            public void DisplayAllStudents()
            {
                Console.WriteLine("\nStudents:");
                foreach (Student s in students)
                {
                    s.DisplayDetails();
                }
            }
            public void DisplayAllCourses()
            {
                Console.WriteLine("\nCourses:");
                foreach (Course c in courses)
                {
                    c.DisplayDetails();
                }
            }
        }
        static void Main(string[] args)
        {
            School school = new School();
            school.AddCourse(new Course("C#", "Dr.Handosa"));
            school.AddCourse(new Course("OOP", "Dr.Hagag"));

            Student student1 = new Student("Menna", 1);
            Student student2 = new Student("Laila", 2);

            school.AddStudent(student1);
            school.AddStudent(student2);

            school.EnrollStudentInCourse(1, "C#");
            school.EnrollStudentInCourse(1, "OOP");
            school.EnrollStudentInCourse(2, "OOP");
            school.EnrollStudentInCourse(3, "OOP");

            school.DisplayAllStudents();
            school.DisplayAllCourses();

            Student copied = new Student(student1);
            Console.WriteLine("\nCopy:");
            copied.DisplayDetails();

        }
    }
}
