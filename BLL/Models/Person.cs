using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Models
{
    public abstract class Person
    {
        public string LastName { get; private set; }
        public string FirstName { get; private set; }

        protected Person(string lastName, string firstName)
        {
            LastName = lastName;
            FirstName = firstName;
        }
    }
}
