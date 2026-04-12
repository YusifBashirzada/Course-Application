using DomainLayer.Entities;
using RepositoryLayer.Data;
using RepositoryLayer.Repositories.Exceptions;
using RepositoryLayer.Repositories.Interfaces;

namespace RepositoryLayer.Repositories.Implementations
{
    public class StudentRepository : IRepository<Student>
    {
        public void Create(Student data)
        {
            try
            {
                if (data is null) throw new NotFoundExceptions("Student not found!");
                AppDbContext<Student>.datas.Add(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Update(Student data)
        {
            Student dbStudent = Get(s => s.Id == data.Id);

            if (dbStudent is null) return;

            dbStudent.Name = data.Name;

            dbStudent.Surname = data.Surname;

            dbStudent.Age = data.Age;
            dbStudent.Group = data.Group;
        }

        public void Delete(Student data)
        {
            AppDbContext<Student>.datas.Remove(data);
        }

        public Student Get(Predicate<Student> predicate)
        {
            return predicate != null ? AppDbContext<Student>.datas.Find(predicate) : null;
        }

        public List<Student> GetAll(Predicate<Student> predicate = null)
        {
            return predicate != null ? AppDbContext<Student>.datas.FindAll(predicate) : AppDbContext<Student>.datas;
        }
    }
}
