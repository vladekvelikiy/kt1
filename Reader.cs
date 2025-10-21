using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Reader:Person 
    {

        public Reader(string firstName, string lastName, int age) : base(firstName, lastName, age)
        {

        }
        public void ReadBook(Library library, string bookname) {
            if (library.LibraryBooks.Contains(bookname)) {
                Console.WriteLine($"Книга {bookname} найдена и прочитана");
            }
            else
            {
                Console.WriteLine($"Книга {bookname} утеряна и не прочитана");
            }

        }
    }
}
