using ConsoleSystem.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace ConsoleSystem.Controllers
{
    public class CourseGroupController
    {
        CourseGroupService _courseGroupService = new();

        public void CreateGroup()
        {
        SelectCorrectGroupName:  Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Name");

            string courseGroupName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(courseGroupName))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please Add correct name");
                goto SelectCorrectGroupName;
            }
            else if (string.IsNullOrWhiteSpace(courseGroupName) || !char.IsLetter(courseGroupName[0])) {
                Helper.PrintConsole(ConsoleColor.Red, "First character of course group name must start with a letter");
                goto SelectCorrectGroupName;
            }

            SelectCorrectTeacher: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Teacher");

            string courseGroupTeacher = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(courseGroupTeacher))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please Add correct Teacher name");
                goto SelectCorrectTeacher;
            }
            else if (!char.IsUpper(courseGroupTeacher[0]) && !int.TryParse(courseGroupTeacher, out int teacher))
            {
                Helper.PrintConsole(ConsoleColor.Red, "The first letter of the name must be capitalized.");
                goto SelectCorrectTeacher;
            }
            else
            {
                foreach (char item in courseGroupTeacher)
                {
                    bool isItem = int.TryParse(item.ToString(), out int GroupTeacher);
                    if (isItem)
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Add correct Teacher Name type");
                        goto SelectCorrectTeacher;
                    }
                }
            }


        SelectCorrectRoom: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Room");

            string courseGroupRoom = Console.ReadLine();

            int GroupRoom;

            bool iscourseGroupRoom = int.TryParse(courseGroupRoom, out GroupRoom);

            if (string.IsNullOrWhiteSpace(courseGroupRoom))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please Add correct Room");
                goto SelectCorrectRoom;
            }
            else if (iscourseGroupRoom)
            {
                CourseGroup courseGroup = new CourseGroup { Name = courseGroupName, Teacher = courseGroupTeacher, Room = GroupRoom };

                var result = _courseGroupService.CreateGroup(courseGroup);
                Helper.PrintConsole(ConsoleColor.Green, $"Course Group Name: {courseGroupName}, Course Group Teacher: {courseGroupTeacher}, Course Group Room: {courseGroupRoom}");
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct course Group room type");
                goto SelectCorrectRoom;
            }
        }

        public void UpdateGroup()
        {
        SelectCorrectGroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Id");

            string courseGroupId = Console.ReadLine();

            if(string.IsNullOrWhiteSpace(courseGroupId))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Update operation canceled!");
                goto SelectCorrectGroupId;
            }

            int id;

            bool isCourseGroupId = int.TryParse(courseGroupId, out id);

            if (isCourseGroupId)
            {
                var findCourseGroup = _courseGroupService.GetGroupById(id);

                if (findCourseGroup != null)
                {
                SelectCorrectNewGroupName: Helper.PrintConsole(ConsoleColor.Blue, $"Current Name: {findCourseGroup.Name}. Add new Course Group Name");

                    string courseGroupNewName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(courseGroupNewName) || !char.IsLetter(courseGroupNewName[0]))
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "First character of course group name must start with a letter");
                        goto SelectCorrectNewGroupName;
                    }
                    else if (string.IsNullOrWhiteSpace(courseGroupNewName))
                    {
                        courseGroupNewName = findCourseGroup.Name;
                    }

                SelectCorrectNewTeacher: Helper.PrintConsole(ConsoleColor.Blue, $"Current Teacher: {findCourseGroup.Teacher}. Add new Course Group Teacher");

                    string courseGroupNewTeacher = Console.ReadLine();

                    if (!char.IsUpper(courseGroupNewTeacher[0]) && !int.TryParse(courseGroupNewTeacher, out int newteacher))
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "The first letter of the name must be capitalized.");
                        goto SelectCorrectNewTeacher;
                    }
                    else
                    {
                        foreach (char item in courseGroupNewTeacher)
                        {
                            bool isItem = int.TryParse(item.ToString(), out int GroupNewTeacher);
                            if (isItem)
                            {
                                Helper.PrintConsole(ConsoleColor.Red, "Add correct Teacher Name type");
                                goto SelectCorrectNewTeacher;
                            }
                        }
                    }

                SelectCorrectRoom:  Helper.PrintConsole(ConsoleColor.Blue, $"Current Room: {findCourseGroup.Room}. Add new Course Group Room");

                    string courseGroupNewRoom = Console.ReadLine();

                    int Room = findCourseGroup.Room;

                    if (!string.IsNullOrWhiteSpace(courseGroupNewRoom))
                    {
                        bool isRoom = int.TryParse(courseGroupNewRoom, out Room);

                        if (!isRoom)
                        {
                            Helper.PrintConsole(ConsoleColor.Red, "Add correct room type");
                            goto SelectCorrectRoom;
                        }
                    }

                    CourseGroup courseGroup = new CourseGroup() { Name = courseGroupNewName, Teacher = courseGroupNewTeacher, Room = Room };

                    var updatedCourseGroup = _courseGroupService.UpdateGroup(id, courseGroup);

                    if (updatedCourseGroup is null)
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Course Group not updated, please try again");
                        goto SelectCorrectGroupId;
                    }
                    else
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Course Group Id: {updatedCourseGroup.Id}, Course Group Name: {updatedCourseGroup.Name}, Course Group Teacher: {updatedCourseGroup.Teacher}, Course Group Room: {updatedCourseGroup.Room}");
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Course Group not found!");
                    goto SelectCorrectGroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Course Group ID");
                goto SelectCorrectGroupId;
            }
        }

        public void DeleteGroup()
        {
        SelectCorrectGroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Id");

            string courseGroupId = Console.ReadLine();

            int id;

            bool isCourseGroupId = int.TryParse(courseGroupId, out id);

            if (isCourseGroupId)
            {
                CourseGroup courseGroup = _courseGroupService.GetGroupById(id);

                if (courseGroup != null)
                {
                    _courseGroupService.DeleteGroup(id);
                    Helper.PrintConsole(ConsoleColor.Green, $"{courseGroup.Name} deleted succesfully!");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Course Group Not Found!");
                    goto SelectCorrectGroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Course Group Not Found!");
                goto SelectCorrectGroupId;
            }
        }

        public void GetGroupById()
        {
        SelectCorrectGroupId:  Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Id");

            string courseGroupId = Console.ReadLine();

            int id;

            bool isCourseGroupId = int.TryParse(courseGroupId, out id);

            if (isCourseGroupId)
            {
                CourseGroup courseGroup = _courseGroupService.GetGroupById(id);

                if (courseGroup != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {courseGroup.Id}, Course Group Name: {courseGroup.Name}, Course Group Teacher: {courseGroup.Teacher}, Course Group Room: {courseGroup.Room}");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Course Group Not Found!");
                    goto SelectCorrectGroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Course Group Id Type");
                goto SelectCorrectGroupId;
            }
        }

        public void GetAllGroupsByTeacher()
        {
        SelectCorrectTeacher: Console.WriteLine("Please enter Teacher name: ");
            string teacher = Console.ReadLine();

            foreach (char item in teacher)
            {
                bool isItem = int.TryParse(item.ToString(), out int Teacher);
                if (isItem)
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Add correct Teacher Name type");
                    goto SelectCorrectTeacher;
                }
            }

            List<CourseGroup> courseGroups = _courseGroupService.GetAllGroupsByTeacher(teacher);

            if (courseGroups.Count != 0)
            {
                foreach (var courseGroup in courseGroups)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Course Group Name: {courseGroup.Name}, Course Group Teacher: {courseGroup.Teacher}, Course Group Room: {courseGroup.Room}");
                }
            }
            else if(string.IsNullOrWhiteSpace(teacher))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please correct Teacher Name");
                goto SelectCorrectTeacher;
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "There are no groups belonging to this teacher.");
                goto SelectCorrectTeacher;
            }
        }

        public void GetAllGroupsByRoom()
        {
        SelectCorrectRoom:  Console.WriteLine("Please enter Group Room: ");

            string GroupRoom = Console.ReadLine();

            int groupRoom;

            bool iscourseGroupRoom = int.TryParse(GroupRoom, out groupRoom);

            if (iscourseGroupRoom)
            {
                List<CourseGroup> courseGroups = _courseGroupService.GetAllGroupsByRoom(groupRoom);
                if (courseGroups.Count != 0)
                {
                    foreach (var courseGroup in courseGroups)
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Course Group Name: {courseGroup.Name}, Course Group Teacher: {courseGroup.Teacher}, Course Group Room: {courseGroup.Room}");
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "There are no groups belonging to this room.");
                    goto SelectCorrectRoom;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct course Group room type");
                goto SelectCorrectRoom;
            }
        }

        public void GetAllGroups()
        {
            List<CourseGroup> courseGroups = _courseGroupService.GetAllGroups();

            if (courseGroups.Count != 0)
            {
                foreach (var courseGroup in courseGroups)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Course Group Name: {courseGroup.Name}, Course Group Teacher: {courseGroup.Teacher}, Course Group Room: {courseGroup.Room}");
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please add Course Groups!");
            }
        }

        public void SearchGroup()
        {
        SelectCorrectSearchName: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Search Text");

            string searchCourseGroupName = Console.ReadLine();

            List<CourseGroup> courseGroups = _courseGroupService.Search(searchCourseGroupName);

            if (courseGroups.Count != 0)
            {
                foreach (var courseGroup in courseGroups)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Course Group Name: {courseGroup.Name}, Course Group Teacher: {courseGroup.Teacher}, Course Group Room: {courseGroup.Room}");
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Course Group not found!");
                goto SelectCorrectSearchName;
            }
        }
    }
}
