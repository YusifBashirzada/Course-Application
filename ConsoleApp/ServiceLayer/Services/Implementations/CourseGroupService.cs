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

        public CourseGroup UpdateGroup(int id, CourseGroup courseGroup)
        {
            throw new NotImplementedException();
        }

        public void DeleteGroup(int id)
        {
            CourseGroup courseGroup = GetGroupById(id);

            _coursegrouprepository.Delete(courseGroup);
        }

        public CourseGroup GetGroupById(int id)
        {
            CourseGroup courseGroup = _coursegrouprepository.Get(c => c.Id == id);

            if (courseGroup is null) return null;

            return courseGroup;
        }

        public List<CourseGroup> GetAllGroupsByTeacher(string teacher)
        {
            List<CourseGroup> resultteacher = new List<CourseGroup>();

            foreach(var group in _coursegrouprepository.GetAll())
            {
                if (group.Teacher == teacher) resultteacher.Add(group);
            }
            return resultteacher;
        }
        public List<CourseGroup> GetAllGroupsByRoom(int grouproom)
        {
            List<CourseGroup> resultroom = new List<CourseGroup>();

            foreach(var group in _coursegrouprepository.GetAll())
            {
                if (group.Room == grouproom) resultroom.Add(group);
            }
            return resultroom;
        }

        public List<CourseGroup> GetAll()
        {
            return _coursegrouprepository.GetAll();
        }

    }
}
