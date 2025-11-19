using BLL;
using BLL.Interfaces;
using BLL.Models;
using DAL;
using System;
using System.Linq;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("--- Система управління студентами ---");

        IStudentRepository repository = new JsonStudentRepository("DAL/students.json");
        StudentService studentService = new StudentService(repository);

        try
        {
            int count = studentService.CountFifthYearStudentsWithMilitaryService();
            Console.WriteLine($"\nКількість студентів 5-го курсу, які служили в армії/проходили військову підготовку: {count}");

            var fifthYearWithArmy = studentService.GetFifthYearStudentsWithMilitaryService();
            Console.WriteLine("Список студентів 5-го курсу, які служили в армії (з файлу):");
            if (fifthYearWithArmy.Any())
            {
                foreach (var s in fifthYearWithArmy)
                {
                    Console.WriteLine($" > {s.ToString()}");
                }
            }
            else
            {
                Console.WriteLine(" > Такі студенти у файлі відсутні.");
            }

            var graduateStudent = new Student("Коваленко", "Олександр", 5, "KB200", true, "MT12345");
            Console.WriteLine($"\nВипуск студента: {graduateStudent.FirstName} {graduateStudent.LastName} (Курс: {graduateStudent.Course})");
            Console.WriteLine($"   До: Може випуститися? {graduateStudent.CanGraduate()}");
            if (graduateStudent.CanGraduate())
            {
                Console.WriteLine($"   Після: {graduateStudent.Graduate()}");
            }

            Console.WriteLine($"\n{graduateStudent.RecitePoetry()}");

            var footballPlayer = new FootballPlayer("Мессі", "Ліонель");
            var lawyer = new Lawyer("Шевченко", "Андрій");

            Console.WriteLine($"\nПеревірка практикування для {footballPlayer.FirstName}:");
            Console.WriteLine($"   До: Є м'яч? {footballPlayer.HasBall}");
            bool practiceResult = footballPlayer.TryPractice(hasBall: true);
            Console.WriteLine($"   Після (успішно): Є м'яч? {footballPlayer.HasBall}, Результат: {practiceResult}");

            Console.WriteLine($"\nПеревірка практикування для {lawyer.FirstName}:");
            Console.WriteLine($"   До: Стажування активне? {lawyer.IsInternshipActive}");
            bool internshipResult = lawyer.TryPractice(isInternshipActive: true);
            Console.WriteLine($"   Після (успішно): Стажування активне? {lawyer.IsInternshipActive}, Результат: {internshipResult}");

            Console.WriteLine($"\n{footballPlayer.RecitePoetry()}");
            Console.WriteLine($"\n{lawyer.RecitePoetry()}");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n--- ВИНИКЛА КРИТИЧНА ПОМИЛКА ---");
            Console.WriteLine(ex.Message);
            Console.ResetColor();
        }

        Console.WriteLine("\n--- Натисніть будь-яку клавішу для виходу ---");
        Console.ReadKey();
    }
}