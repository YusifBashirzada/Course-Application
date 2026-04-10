using DomainLayer.Entities;

namespace ServiceLayer.Services.Interfaces
{
    public interface IStudentService
    {
        Student Create(Student student);
        Student Update(int id, Student student);
        void Delete(int id);
        Student GetById(int id);
    }
}
