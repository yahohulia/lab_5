using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Interfaces;

namespace BLL.Models
{
    public class Lawyer : Person, IPoetryReciter
    {
        public bool IsInternshipActive { get; private set; }

        public Lawyer(string lastName, string firstName)
            : base(lastName, firstName)
        {
            IsInternshipActive = false;
        }

        public bool TryPractice(bool isInternshipActive)
        {
            if (isInternshipActive)
            {
                this.IsInternshipActive = true;
                return true;
            }
            return false;
        }

        public string RecitePoetry()
        {
            return $"{FirstName} {LastName} декламує вірші";
        }
    }
}

