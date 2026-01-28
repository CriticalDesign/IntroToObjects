using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroToObjects
{
    internal class Die
    {

        //blueprint 

        //attribute variables
        private int numberOfSides = 6;
        private int sideUp = 1;



        //behaviours
        //mutator (setter) - allow the 
        //external program to change the
        //attribute values
        public void ChangeSideUp()
        {
            Random rng = new Random();
            sideUp = rng.Next(1,7);
        }



        //accessors (getters) - allow
        //external programs to "see" 
        //attribute variable values
        public int GetSideUp()
        {
            return sideUp;
        }
        public int GetNumSides()
        {
            return numberOfSides;
        }
    }
}
