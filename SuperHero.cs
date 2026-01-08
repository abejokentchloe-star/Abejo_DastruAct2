using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abejo_Activity2
{
    internal class SuperHero
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Power { get; set; }

        public SuperHero(string name, int age, string power)
        {
            Name = name;
            Age = age;
            Power = power;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {Name}\tAge: {Age}\tPower: {Power}");
        }

    }
}
