using DomainLayer.Entities;

namespace ServiceLayer.Services.Interfaces
{
    public interface IStudentService
    {
        Student CreateStudent(Student student);
        Student UpdateStudent(int id, Student student);
        Student GetStudentById(int id);
        void DeleteStudent(int id);
        List<Student> GetStudentsByAge(int age);
        List<Student> GetAllStudentsByGroupId(int groupId);
        List<Student> Search(string text);

    }
}
