using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_8
{
    internal class Car
    {
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }

        public void Print()
        {
            Console.WriteLine($"{Brand}, {Model}, {Year}, {Mileage}");
        }
    }

}
