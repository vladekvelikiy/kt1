using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Library : Building
    {
        private List<string> _libraryBooks;
        public List<string> LibraryBooks { get { return _libraryBooks; } }
        public Library(string address, List<string> libraryBooks) : base(address)
        {
            _libraryBooks = libraryBooks;
        }
    }
}
