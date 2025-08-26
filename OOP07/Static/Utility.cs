using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP07.Static
{
    public static class Utility
    {
        //public int X { get; set; }
        //public int Y { get; set; }

        //public Utility(int x,int y)
        //{
        //    X = x;
        //    Y = y;
        //    Pi = 3.14;
        //}
        public static double MetertoCenti(double value) 
        {
            return value * 100;
        }

        //static constructor for static fields or call once
        // Does not take parameters or acces modifiers
        static Utility() 
        {
            //Pi = 3.14;
        }
        //private static double Pi = 3.14;
        public static double CalculateCircleArea(double raduis) 
        {
            //Utility ut = new Utility(10,20);
            return Math.PI * raduis * raduis;

        }

        // Constructor vs Static Constructor
    }
}
