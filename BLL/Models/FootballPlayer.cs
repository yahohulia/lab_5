using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Interfaces;

namespace BLL.Models
{
    public class FootballPlayer : Person, IPoetryReciter
    {
        public bool HasBall { get; private set; }

        public FootballPlayer(string lastName, string firstName)
            : base(lastName, firstName)
        {
            HasBall = false;
        }

        public bool TryPractice(bool hasBall)
        {
            if (hasBall)
            {
                this.HasBall = true;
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

