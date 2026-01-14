using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caputol_Activity2_Dimensional_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie[] movies = new Movie[3];
            
            movies[0] = new Movie("inception","sci-fi",2010);
            movies[1] = new Movie("Titanic", "Romance", 1997);
            movies[2] = new Movie("Avengers", "Action", 2012);

            for (int i = 0; 1 < movies.Length; i++) 
            {
                movies[i].Display();

            }

            
        }
    }
}
