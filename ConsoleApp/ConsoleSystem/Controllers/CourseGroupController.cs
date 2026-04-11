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
                    Helper.PrintConsole(ConsoleColor.Red, "Add correct Teacher Name");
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
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Course Group Id Type");
                goto SelectCorrectGroupId;
            }
        }
    }
}
