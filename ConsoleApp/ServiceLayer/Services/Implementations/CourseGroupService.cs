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
            CourseGroup dbCourseGroup = GetGroupById(id);

            if (dbCourseGroup is null) return null;

            courseGroup.Id = id;

            _coursegrouprepository.Update(courseGroup);

            return GetGroupById(id);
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
                if (group.Teacher.ToLower().Trim() == teacher.ToLower().Trim()) resultteacher.Add(group);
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

        public List<CourseGroup> GetAllGroups()
        {
            return _coursegrouprepository.GetAll();
        }

        public List<CourseGroup> Search(string name)
        {
            return _coursegrouprepository.GetAll(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
        }
    }
}
