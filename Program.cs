using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Reader reader = new Reader("kniga", "listok", 15);
            Library library = new Library("", new List<string> { "11", "22" });
            reader.ReadBook(library, "33");
            reader.ReadBook(library, "22");

        }
    }
}
