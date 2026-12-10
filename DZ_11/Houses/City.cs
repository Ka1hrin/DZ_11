using System;
using System.Collections.Generic;

namespace Laba13.Houses
{
    internal class City
    {
        public House[] Houses = new House[10];

        public House this[int number]
        {
            get
            {
                number -= 1; 

                if (number < 0 || number >= Houses.Length) 
                    throw new ArgumentOutOfRangeException("Неверный номер здания!");

                return Houses[number];
            }
        }
    }
}
