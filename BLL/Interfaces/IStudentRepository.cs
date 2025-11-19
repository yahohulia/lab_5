using BLL.Models;

namespace BLL.Interfaces
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
        void SaveStudents(List<Student> students);
    }
}

