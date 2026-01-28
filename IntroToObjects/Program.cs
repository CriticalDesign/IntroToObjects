namespace IntroToObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create a die object
            Die d1 = new Die();
            Console.WriteLine("number of sides 1: " + d1.GetNumSides());

            Die d2 = new Die();
            Console.WriteLine("number of sides 2: " + d2.GetNumSides());

            Die d3 = new Die();
            Console.WriteLine("number of sides 3: " + d3.GetNumSides());

            for (int i = 0; i < 10; i++)
            {
                //call the die mutator
                d1.ChangeSideUp();
                d2.ChangeSideUp();
                d3.ChangeSideUp();

                Console.WriteLine("current side up: " + d1.GetSideUp() + "," + d2.GetSideUp() + "," + d3.GetSideUp());

            }
            //Random r1 = new Random();
            //Console.WriteLine(r1.Next());
        }
    }
}
