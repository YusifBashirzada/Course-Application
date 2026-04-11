using DomainLayer.Entities;

namespace ServiceLayer.Services.Interfaces
{
    public interface IGroupCourseService
    {
        CourseGroup CreateGroup(CourseGroup courseGroup);
        CourseGroup UpdateGroup(int id, CourseGroup courseGroup);
        void DeleteGroup(int id);
        CourseGroup GetGroupById(int id);
    }
}
