using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP07.Sealed
{
    public class Parent
    {
        private double salary;
        public virtual double Salary
        {
            get
            {
                return salary;
            }
            set
            {
                salary = value;
            }
        }
        public virtual void Print() 
        {
            Console.WriteLine("I am Parent");
        }
        
        }
    public class Child : Parent
    {
        public sealed override double Salary { get => base.Salary; set => base.Salary = value; }
        public sealed override void Print() 
        {
            Console.WriteLine("I am Child");
        }
        
    }

    public sealed class GrandChild : Child
    {
        public new double Salary { get; set; }
        public new void Print() 
        {
            Console.WriteLine("I am GrandChild");
        }
    }

    public class Test : GrandChild { }
}

