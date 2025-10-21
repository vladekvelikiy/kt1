using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Building
    {
        private string _address;
        public string Address {get {return _address;}}
        public Building(string address) {  _address = address; }
    }
}
