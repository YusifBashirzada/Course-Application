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
            Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Name");

            string courseGroupName = Console.ReadLine();

        SelectCorrectTeacher: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Teacher");

            string courseGroupTeacher = Console.ReadLine();

            foreach (char item in courseGroupTeacher)
            {
                bool isItem = int.TryParse(item.ToString(), out int GroupTeacher);
                if (isItem)
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Add correct Teacher Name type");
                    goto SelectCorrectTeacher;
                }
            }

        SelectCorrectRoom: Helper.PrintConsole(ConsoleColor.Blue, "Add CourseGroup Room");

            string courseGroupRoom = Console.ReadLine();

            int GroupRoom;

            bool iscourseGroupRoom = int.TryParse(courseGroupRoom, out GroupRoom);


            if (iscourseGroupRoom)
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
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "There are no groups belonging to this teacher.");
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
            List<CourseGroup> courseGroups = _courseGroupService.GetAll();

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

        }
    }
}
