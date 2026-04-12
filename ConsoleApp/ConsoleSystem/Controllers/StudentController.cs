using ConsoleSystem.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace ConsoleSystem.Controllers
{
    public class StudentController
    {
        CourseGroupService _courseGroupService = new();
        StudentService _studentService = new();

        public void CreateStudent()
        {
        SelectCorrectName: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Name");

            string studentName = Console.ReadLine();

            if (!char.IsUpper(studentName[0]) && !int.TryParse(studentName, out int studentname))
            {
                Helper.PrintConsole(ConsoleColor.Red, "The first letter of the name must be capitalized.");
                goto SelectCorrectName;
            }
            else
            {
                foreach (char item in studentName)
                {
                    bool isItem = int.TryParse(item.ToString(), out int StudentName);
                    if (isItem)
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Add correct Student Name type");
                        goto SelectCorrectName;
                    }
                }
            } 

        SelectCorrectSurname: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Surname");

            string studentSurname = Console.ReadLine();

            foreach (char item in studentSurname)
            {
                bool isItem = int.TryParse(item.ToString(), out int StudentSurname);
                if (isItem)
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Add correct Student Surname type");
                    goto SelectCorrectSurname;
                }
            }

        SelectCorrectAge: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Age");

            string studentAge = Console.ReadLine();

            int StudentAge;

            bool isStudentAge = int.TryParse(studentAge, out StudentAge);

            if (isStudentAge)
            {
                Student student = new Student { Name = studentName, Surname = studentSurname, Age = StudentAge};

                var result = _studentService.CreateStudent(student);
                Helper.PrintConsole(ConsoleColor.Green, $"Student Name: {studentName}, Student Surname: {studentSurname}, Student Age: {StudentAge}");
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Student age type");
                goto SelectCorrectAge;
            }
        }
        public void UpdateStudent()
        {
        SelectCorrectStudentId: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Id");

            string studentId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(studentId))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Update operation canceled!");
                goto SelectCorrectStudentId;
            }

            int id;

            bool isStudentId = int.TryParse(studentId, out id);

            if (isStudentId)
            {
                var findStudent = _studentService.GetStudentById(id);

                if (findStudent != null)
                {
                SelectCorrectNewStudentName: Helper.PrintConsole(ConsoleColor.Blue, $"Current Name: {findStudent.Name}. Add new Student Name");

                    string studentNewName = Console.ReadLine();

                    if (!char.IsUpper(studentNewName[0]) && !int.TryParse(studentNewName, out int newstudent))
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "First character of course group name must start with a letter");
                        goto SelectCorrectNewStudentName;
                    }
                    else if(int.TryParse(studentNewName, out int newstudentt)) {
                        Helper.PrintConsole(ConsoleColor.Red, "Please add correct student name type");
                        goto SelectCorrectNewStudentName;
                    }
                    else if (string.IsNullOrWhiteSpace(studentNewName))
                    {
                        studentNewName = findStudent.Name;
                    }

                SelectCorrectNewStudentSurname:  Helper.PrintConsole(ConsoleColor.Blue, $"Current Surname: {findStudent.Surname}. Add new Student Surname");

                    string studentNewSurname = Console.ReadLine();

                    if (!char.IsUpper(studentNewSurname[0]) && !int.TryParse(studentNewSurname, out int newsurnamet))
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "First character of course group name must start with a letter");
                        goto SelectCorrectNewStudentSurname;
                    }
                    else if (int.TryParse(studentNewSurname, out int newsurname))
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Please add correct student surname type");
                        goto SelectCorrectNewStudentSurname;
                    }
                    else if (string.IsNullOrWhiteSpace(studentNewName))
                    {
                        studentNewSurname = findStudent.Surname;
                    }

                SelectCorrectAge: Helper.PrintConsole(ConsoleColor.Blue, $"Current Age: {findStudent.Age}. Add new Student Age");

                    string studentNewAge = Console.ReadLine();

                    int Age = findStudent.Age;

                    if (!string.IsNullOrWhiteSpace(studentNewAge))
                    {
                        bool isAge = int.TryParse(studentNewAge, out Age);

                        if (!isAge)
                        {
                            Helper.PrintConsole(ConsoleColor.Red, "Add correct age type");
                            goto SelectCorrectAge;
                        }
                    }

                    Student student = new Student() { Name = studentNewName, Surname = studentNewSurname, Age = Age};

                    var updatedStudent = _studentService.UpdateStudent(id, student);

                    if (updatedStudent is null)
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Student not updated, please try again");
                        goto SelectCorrectStudentId;
                    }
                    else
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Student Id: {updatedStudent.Id}, Student Name: {updatedStudent.Name}, Student Surname: {updatedStudent.Surname}, Student Age: {updatedStudent.Age}");
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student not found!");
                    goto SelectCorrectStudentId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Student ID");
                goto SelectCorrectStudentId;
            }
        }
        public void GetStudentById()
        {
        SelectCorrectGroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Id");

            string studentId = Console.ReadLine();

            int id;

            bool isCourseGroupId = int.TryParse(studentId, out id);

            if (isCourseGroupId)
            {
                Student student = _studentService.GetStudentById(id);

                if (student != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Student Id: {student.Id}, Student Name: {student.Name}, Student Surname: {student.Surname}, Student Age: {student.Age}");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student Not Found!");
                    goto SelectCorrectGroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Student Id Type");
                goto SelectCorrectGroupId;
            }
        }
        public void DeleteStudent()
        {
        SelectCorrectGroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Id");

            string studentId = Console.ReadLine();

            int id;

            bool isStudentId = int.TryParse(studentId, out id);

            if (isStudentId)
            {
                Student student = _studentService.GetStudentById(id);

                if (student != null)
                {
                    _studentService.DeleteStudent(id);
                    Helper.PrintConsole(ConsoleColor.Green, $"{student.Name} deleted succesfully!");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student Not Found!");
                    goto SelectCorrectGroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Student Not Found!");
                goto SelectCorrectGroupId;
            }
        }
        public void GetStudentsByAge()
        {
        SelectCorrectAge : Console.WriteLine("Please enter Student Age: ");

            string StudentAge = Console.ReadLine();

            int studentAge;

            bool isStudentAge = int.TryParse(StudentAge, out studentAge);

            if (isStudentAge)
            {
                List<Student> students = _studentService.GetStudentsByAge(studentAge);
                if (students.Count != 0)
                {
                    foreach (var student in students)
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Student Name: {student.Name}, Student Surname: {student.Surname}, Student Age: {student.Age}");
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "There are no students belonging to this age.");
                    goto SelectCorrectAge;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct student age type");
                goto SelectCorrectAge;
            }
        }
        public void GetAllStudentsByGroupId()
        {
        SelectCorrectGroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id");

            string GroupId = Console.ReadLine();

            int groupId;

            bool isGroupId = int.TryParse(GroupId, out groupId);

            if (isGroupId)
            {
                List<Student> student = _studentService.GetAllStudentsByGroupId(groupId);

                if (student.Count != 0)
                {
                    foreach (var s in student)
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Student Name: {s.Name}, Student Surname: {s.Surname}, Student Age: {s.Age}");
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "There are no students belonging to this group id.");
                    goto SelectCorrectGroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Group Id");
                goto SelectCorrectGroupId;
            }
        }
        public void SearchStudent()
        {
        SelectCorrectSearchName: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Search Text");

            string searchStudentName = Console.ReadLine();

            List<Student> students = _studentService.Search(searchStudentName);

            if (students.Count != 0)
            {
                foreach (var student in students)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Student Name: {student.Name}, Student Surname: {student.Surname}, Student Age: {student.Age}");
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Student not found!");
                goto SelectCorrectSearchName;
            }
        }
    }
}
