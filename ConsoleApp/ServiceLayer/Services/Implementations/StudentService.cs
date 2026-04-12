using DomainLayer.Entities;
using RepositoryLayer.Repositories.Implementations;
using ServiceLayer.Services.Interfaces;

namespace ServiceLayer.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private StudentRepository _studentRepository;
        private int _count = 1;

        public StudentService()
        {
            _studentRepository = new StudentRepository();
        }
        public Student CreateStudent(Student student)
        {
            student.Id = _count;

            _studentRepository.Create(student);

            _count++;

            return student;
        }
        public Student UpdateStudent(int id, Student student)
        {
            Student dbStudent = GetStudentById(id);

            if (dbStudent is null) return null;

            student.Id = id;

            _studentRepository.Update(student);

            return GetStudentById(id);
        }
        public Student GetStudentById(int id)
        {
            Student student = _studentRepository.Get(s => s.Id == id);

            if (student is null) return null;

            return student;
        }
        public void DeleteStudent(int id)
        {
            Student student = GetStudentById(id);

            _studentRepository.Delete(student);
        }
        public List<Student> GetStudentsByAge(int age)
        {
            List<Student> resultage = new List<Student>();

            foreach (var student in _studentRepository.GetAll())
            {
                if (student.Age == age) resultage.Add(student);
            }
            return resultage;
        }

        public List<Student> GetAllStudentsByGroupId(int groupId)
        {
            List<Student> result = new List<Student>();

            foreach (var student in _studentRepository.GetAll())
            {
                if (student.Group != null && student.Id == groupId)
                {
                    result.Add(student);
                }
            }

            return result;
        }
        public List<Student> Search(string text)
        {
            List<Student> result = new List<Student>();

            foreach(var student in _studentRepository.GetAll())
            {
                if (student.Name.ToLower().Trim().Contains(text.ToLower().Trim()) || student.Surname.ToLower().Trim().Contains(text.ToLower().Trim())) {
                    result.Add(student);
                }
            }
            return result;
        }
    }
}
