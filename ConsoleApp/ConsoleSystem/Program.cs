using ConsoleSystem.Controllers;
using ConsoleSystem.Helpers;

namespace ConsoleSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CourseGroupController courseGroupController = new();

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
                            break;
                        case 2:
                            courseGroupController.UpdateGroup();
                            break;
                        case 3:
                            courseGroupController.DeleteGroup();
                            break;
                        case 4:
                            courseGroupController.GetGroupById();
                            break;
                        case 5:
                            courseGroupController.GetAllGroupsByTeacher();
                            break;
                        case 6:
                            courseGroupController.GetAllGroupsByRoom();
                            break;
                        case 7:
                            courseGroupController.GetAllGroups();
                            break;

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
