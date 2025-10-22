using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_8
{
    internal class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        private int _quantily;

        public int Quan
        {
            get => _quantily;
            set
            {
                if (value < 0)
                {
                    _quantily = 0;
                }
                else
                {
                    _quantily = value;
                }
            }
        }
        public decimal Total
        {
            get { return Price * Quan; }
        }
    }
}
