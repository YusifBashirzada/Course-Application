using DomainLayer.Entities;

namespace ServiceLayer.Services.Interfaces
{
    public interface IGroupCourseService
    {
        CourseGroup CreateGroup(CourseGroup courseGroup);
        CourseGroup UpdateGroup(int id, CourseGroup courseGroup);
        void DeleteGroup(int id);
        CourseGroup GetGroupById(int id);
        List<CourseGroup> GetAllGroupsByTeacher(string teacher);
        List<CourseGroup> GetAllGroupsByRoom(int grouproom);
        List<CourseGroup> GetAllGroups();
        List<CourseGroup> Search(string name);
    }
}
