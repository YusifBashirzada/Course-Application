using DomainLayer.Entities;

namespace ServiceLayer.Services.Interfaces
{
    public interface IGroupCourseService
    {
        CourseGroup Create(CourseGroup courseGroup);
        CourseGroup Update(int id, CourseGroup courseGroup);
        void Delete(int id);
        CourseGroup GetById(int id);
    }
}
