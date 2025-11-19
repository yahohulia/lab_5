using BLL.Models;
using BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace DAL
{
    public class JsonStudentRepository : IStudentRepository
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JsonStudentRepository(string filePath)
        {
            _filePath = filePath;

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,

                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)

            };
        }

        public List<Student> GetAllStudents()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Student>(); 
            }
            string jsonData = File.ReadAllText(_filePath);


            var st = JsonSerializer.Deserialize<List<Student>>(jsonData, _options);

            return st ?? new List<Student>();

        }

        public void SaveStudents(List<Student> students)
        {
            if (!File.Exists(_filePath)) { return; }

            string jsonData = JsonSerializer.Serialize<List<Student>>(students, _options);
            File.WriteAllText(_filePath, jsonData);
        }
    }
}
