using DomainLayer.Entities;
using RepositoryLayer.Data;
using RepositoryLayer.Repositories.Interfaces;

namespace RepositoryLayer.Repositories.Implementations
{
    public class CourseGroupRepository : IRepository<CourseGroup>
    {
        public void Create(CourseGroup data)
        {
           try
           {
                if(data is null) Console.WriteLine("Data not found!");

                AppDbContext<CourseGroup>.datas.Add(data);
           }
           catch (Exception ex) 
           {
                Console.WriteLine(ex.Message);
           }
        }

        public void Update(CourseGroup data)
        {
            CourseGroup dbCourseGroup = Get(c => c.Id == data.Id);

            if (dbCourseGroup is null) return;

            dbCourseGroup.Name = data.Name;

            dbCourseGroup.Teacher = data.Teacher;

            dbCourseGroup.Room = data.Room;
        }

        public void Delete(CourseGroup data)
        {
            AppDbContext<CourseGroup>.datas.Remove(data);
        }

        public CourseGroup Get(Predicate<CourseGroup> predicate)
        {
            return predicate != null ? AppDbContext<CourseGroup>.datas.Find(predicate) : null;
        }

        public List<CourseGroup> GetAll(Predicate<CourseGroup> predicate = null)
        {
            return predicate != null ? AppDbContext<CourseGroup>.datas.FindAll(predicate) : AppDbContext<CourseGroup>.datas;
        }
    }
}
