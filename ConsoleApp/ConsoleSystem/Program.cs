using ConsoleSystem.Controllers;
using ConsoleSystem.Helpers;

namespace ConsoleSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CourseGroupController courseGroupController = new();

            StudentController studentController = new();

            Helper.PrintConsole(ConsoleColor.Blue, "Select one option: \n");

            GetMenus();

            while (true)
            {
            SelectOption: string selectOption = Console.ReadLine();

                int selectNumber;

                bool isSelectedOption = int .TryParse(selectOption, out selectNumber);

                if (isSelectedOption)
                {
                    switch (selectNumber)
                    {
                        case 1:
                            courseGroupController.CreateGroup();
                            goto SelectOption;
                        case 2:
                            courseGroupController.UpdateGroup();
                            goto SelectOption;
                        case 3:
                            courseGroupController.DeleteGroup();
                            goto SelectOption;
                        case 4:
                            courseGroupController.GetGroupById();
                            goto SelectOption;
                        case 5:
                            courseGroupController.GetAllGroupsByTeacher();
                            goto SelectOption;
                        case 6:
                            courseGroupController.GetAllGroupsByRoom();
                            goto SelectOption;
                        case 7:
                            courseGroupController.GetAllGroups();
                            goto SelectOption;
                        case 8:
                            studentController.CreateStudent();
                            goto SelectOption;
                        case 9:
                            studentController.UpdateStudent();
                            goto SelectOption;
                        case 10:
                            studentController.GetStudentById();
                            goto SelectOption;
                        case 11:
                            studentController.DeleteStudent();
                            goto SelectOption;
                        case 12:
                            studentController.GetStudentsByAge();
                            goto SelectOption;
                        case 13:
                            studentController.GetAllStudentsByGroupId();
                            goto SelectOption;
                        case 14:
                            courseGroupController.SearchGroup();
                            goto SelectOption;
                        case 15:
                            studentController.SearchStudent();
                            goto SelectOption;

                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Add correct option type");
                    goto SelectOption;
                }
            }
        }

        private static void GetMenus()
        {
            Helper.PrintConsole(ConsoleColor.Yellow, "1 - Create CourseGroup, \n2 - Update Coursegroup, \n3 - Delete CourseGroup, \n4 - Get group by id, \n5 - Get all groups by teacher, \n6 - Get all groups by room, \n7 - Get all groups, \n8 - Create Student,  \n9 - Update Student, \n10- Get student by id,  \n11 - Delete student,  \n12 - Get students by age, \n13 - Get all students by group id , \n14- Search method for groups by name, \n15 - Search method for students by name or surname. \n");
        }

    }
}
