using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalZoo
{
    internal class Lion : Animal
    {
        private string name = "Lion";

        public override string MakeSound()
        {
            var animal = new Animal();
            animal.Feed();
            return $"{name} roars.";
        }
    }
}
