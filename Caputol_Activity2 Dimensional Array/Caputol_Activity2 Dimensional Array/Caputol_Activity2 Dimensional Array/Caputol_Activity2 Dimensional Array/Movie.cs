using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caputol_Activity2_Dimensional_Array
{
    internal class Movie
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        
        public Movie(string title, string genre, int year)
        {
            Title = title;
            Genre = genre;  
            Year = year; 
        }
        public void Display()
        {
            Console.WriteLine($"Title:" + Title);
            Console.WriteLine($"Genre:" + Genre);
            Console.WriteLine($"Rating:" + Year);
        }

    }
}
