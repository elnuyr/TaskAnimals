using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskAnimals
{
    internal class Bird : Animal
    {
        public int WingLength { get; set; }
        public Bird(string name, int age, string sound, int wingLength) : base(name, age, sound)
        {
            WingLength = wingLength;
        }


    }
}
