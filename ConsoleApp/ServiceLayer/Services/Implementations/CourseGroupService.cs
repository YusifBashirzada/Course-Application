using DomainLayer.Entities;
using RepositoryLayer.Repositories.Implementations;
using ServiceLayer.Services.Interfaces;

namespace ServiceLayer.Services.Implementations
{
    public class CourseGroupService : IGroupCourseService
    {
        private CourseGroupRepository  _coursegrouprepository;
        private int _count = 1;
        public CourseGroup Create(CourseGroup courseGroup)
        {
            courseGroup.Id = _count;

            _coursegrouprepository.Create(courseGroup);

            _count++;

            return courseGroup;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public CourseGroup GetById(int id)
        {
            throw new NotImplementedException();
        }

        public CourseGroup Update(int id, CourseGroup courseGroup)
        {
            throw new NotImplementedException();
        }
    }
}
