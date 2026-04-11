using DomainLayer.Entities;
using RepositoryLayer.Repositories.Implementations;
using ServiceLayer.Services.Interfaces;

namespace ServiceLayer.Services.Implementations
{
    public class CourseGroupService : IGroupCourseService
    {
        private CourseGroupRepository  _coursegrouprepository;
        private int _count = 1;

        public CourseGroupService()
        {
            _coursegrouprepository = new CourseGroupRepository();
        }
        public CourseGroup CreateGroup(CourseGroup courseGroup)
        {
            courseGroup.Id = _count;

            _coursegrouprepository.Create(courseGroup);

            _count++;

            return courseGroup;
        }

        public void DeleteGroup(int id)
        {
            throw new NotImplementedException();
        }

        public CourseGroup GetGroupById(int id)
        {
            CourseGroup courseGroup = _coursegrouprepository.Get(c => c.Id == id);

            if (courseGroup is null) return null;

            return courseGroup;
        }

        public CourseGroup UpdateGroup(int id, CourseGroup courseGroup)
        {
            throw new NotImplementedException();
        }
    }
}
