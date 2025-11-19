using System;
using BLL.Models;
using BLL.Interfaces;

namespace BLL
{
    public class StudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public int CountFifthYearStudentsWithMilitaryService()
        {
            return _repository.GetAllStudents()
                .Count(s => s.Course == 5 && s.ServedInArmy);
        }

        public List<Student> GetFifthYearStudentsWithMilitaryService()
        {
            return _repository.GetAllStudents()
                .Where(s => s.Course == 5 && s.ServedInArmy)
                .ToList();
        }
    }
}

