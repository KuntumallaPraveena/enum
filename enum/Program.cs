using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @enum
{
    enum weekday
    {
        Monday=1,
        Tuesday=2,
        Wednesday=3,
        Thursday=4,
        Friday=5,
        Saturday=6,
        Sunday=7
    }
    class Myweek
    {
        internal static void Display(weekday d)
        {
            switch(d)
            {
                case weekday.Monday:
                    Console.WriteLine($"{weekday.Monday} is the first day of the week.");
                    break;
                case weekday.Tuesday:
                    Console.WriteLine($"{weekday.Tuesday} is the second day of the week.");
                    break;
                case weekday.Wednesday:
                    Console.WriteLine($"{weekday.Wednesday} is the third day of the week.");
                    break;
                case weekday.Thursday:
                    Console.WriteLine($"{weekday.Thursday} is the fourth day of the week.");
                    break;
                case weekday.Friday:
                    Console.WriteLine($"{weekday.Friday} is the fifth day of the week.");
                    break;
                case weekday.Saturday:
                    Console.WriteLine($"{weekday.Saturday} is the sixth day of the week.");
                    break;
                case weekday.Sunday:
                    Console.WriteLine($"{weekday.Sunday} is the last day of the week.");
                    break;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            weekday mw = weekday.Saturday;
            Myweek.Display(mw);
        }
    }
}
