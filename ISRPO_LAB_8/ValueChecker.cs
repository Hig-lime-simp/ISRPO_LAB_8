using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_8
{
    internal class ValueChecker
    {
        public void CheckType(object input)
        {
           if ( input is ValueType)
            {
                Console.WriteLine($"Значеный тип {input.GetType()}");
            }
            else
            {
                Console.WriteLine($"Ссылочный тип {input.GetType().Name}");
            }
        }
    }
}
