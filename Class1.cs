using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Person
    {
        private string _firstName;
        private string _lastName;
        private int _age;

        public string FirstName { get { return _firstName; } }
        public string LastName { get { return _lastName; } }
        public int Age { get { return _age; } }
        public Person(string firstName, string lastName, int age) {  _firstName = firstName; _lastName = lastName; _age = age; }

    }
}
