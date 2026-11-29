namespace EP4_1_Adventure_Game
{
    internal class RhodesIsland
    {
        static void Main(string[] args)
        {
            // Game starts here. Then goes to the first Method in the Location class.

            Console.WriteLine("Welcome!");
            Console.WriteLine("You, the Doctor, are trying to find your way to Dr. Kal’tsit in the \nRhodes Island Land Ship to deliver data from the last mission.");
            Console.WriteLine("You are lost in the vastness of the ship though... \nYour goal is to wander around and ask Operators questions to find your way to Dr. Kal’tsit.");
            
            Location.F1Hanger();
        }
    }
}