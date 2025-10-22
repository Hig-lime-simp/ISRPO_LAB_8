using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_8
{
    internal class Person
    {
        string name = "tom";
        int age = 1;
        public int Age {set { age = value; } }
        public string Name { get { return name; } }

        public void Print() => Console.WriteLine($" Name :{name} Age :{age}");
    }
}
