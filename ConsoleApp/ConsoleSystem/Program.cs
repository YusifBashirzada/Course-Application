using ConsoleSystem.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace ConsoleSystem
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            CourseGroupService _courseGroupService = new();

            Helper.PrintConsole(ConsoleColor.Blue, "Select one option: \n");

            GetMenus();

            while (true)
            {
                string selectOption = Console.ReadLine();

                int selectNumber;

                bool isSelectedOption = int .TryParse(selectOption, out selectNumber);

                if (isSelectedOption)
                {
                    switch (selectNumber)
                    {
                        case 1:
                            Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Name");

                            string courseGroupName = Console.ReadLine();

                        SelectCorrectTeacher: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Teacher");

                            string courseGroupTeacher = Console.ReadLine();

                            foreach(char item in courseGroupTeacher)
                            {
                                bool isItem = int.TryParse(item.ToString(), out int GroupTeacher);
                                if (isItem) 
                                {
                                    Helper.PrintConsole(ConsoleColor.Red, "Add correct Teacher Name");
                                    goto SelectCorrectTeacher;       
                                }
                             
                            }

                        SelectCorrectRoom:  Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Room");

                            string courseGroupRoom = Console.ReadLine();

                            int GroupRoom;

                            bool iscourseGroupRoom = int.TryParse(courseGroupRoom, out GroupRoom);

                         
                            if (iscourseGroupRoom)
                            {
                                CourseGroup courseGroup = new CourseGroup { Name = courseGroupName, Room = GroupRoom };

                                //var result = _courseGroupService.Create(courseGroup);
                                Helper.PrintConsole(ConsoleColor.Green, $"Course Group Name: {courseGroupName}, Course Group Teacher: {courseGroupTeacher}, Course Group Room: {courseGroupRoom}");
                            }
                            else
                            {
                                Helper.PrintConsole(ConsoleColor.Red, "Add correct course Group room type");
                                goto SelectCorrectRoom;
                            }
                            break;
                       

                    }
                }
            }
        }

        private static void GetMenus()
        {
            Helper.PrintConsole(ConsoleColor.Yellow, "1 - Create CourseGroup, \n2 - Update Coursegroup, \n3 - Delete CourseGroup, \n4 - Get group  by id, \n5 - Get all groups  by teacher, \n6 - Get all groups by room, \n7 - Get all groups, \n8 - Create Student,  \n9 - Update Student, \n10- Get student  by id,  \n11 - Delete student,  \n12 - Get students by age, \n13 - Get all students  by group id , \n14- Search method for groups by name, \n15 - Search method for students by name or surname. \n");
        }

    }
}
