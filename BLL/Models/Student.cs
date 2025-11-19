using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BLL.Interfaces;

namespace BLL.Models
{
    public class Student : Person, IPoetryReciter
    {
        int _course;

        public int Course
        {
            get => _course;
            private set
            {
                if (value < 1 || value > 6)
                {
                    throw new ArgumentException("Курс має бути в діапазоні від 1 до 6.");
                }
                _course = value;
            }
        }

        public string StudentTicket { get; private set; }
        public bool ServedInArmy { get; private set; }
        public string? MilitaryTicketNumber { get; private set; }

        [JsonConstructor]
        public Student(string lastName, string firstName, int course, string studentTicket, bool servedInArmy = false, string? militaryTicketNumber = null)
            : base(lastName, firstName)
        {
            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Ім'я та прізвище не можуть бути порожніми.");

            Course = course;
            StudentTicket = studentTicket;
            ServedInArmy = servedInArmy;
            
            if (servedInArmy && string.IsNullOrWhiteSpace(militaryTicketNumber))
            {
                throw new ArgumentException("Номер військового квитка обов'язковий для студентів, які служили в армії.");
            }
            
            MilitaryTicketNumber = militaryTicketNumber;
        }

        public bool CanGraduate()
        {
            return Course == 5 || Course == 6;
        }

        public string Graduate()
        {
            if (!CanGraduate())
            {
                throw new InvalidOperationException($"Студент {FirstName} {LastName} не може випуститися. Поточний курс: {Course}");
            }
            return $"Студент {FirstName} {LastName} (Квиток: {StudentTicket}) випустився з університету.";
        }

        public override string ToString()
        {
            string armyInfo = ServedInArmy ? $", Армія: Так, Військовий квиток: {MilitaryTicketNumber}" : ", Армія: Ні";
            return $"{LastName} {FirstName}, Курс: {Course}, Студентський квиток: {StudentTicket}{armyInfo}";
        }

        public string RecitePoetry()
        {
            return $"{FirstName} {LastName} декламує вірші";
        }
    }
}