using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP4_1_Adventure_Game
{
    class Location
    {
        // This class is full of logic that, depending on what the user inputs, takes them to other methods that runs code to ask them if they want to do something
        // in the area or if they want to leave the area.

        public static string GetUserInput()
        {
            string decision = Console.ReadLine();

            if (decision != null)
            {
                return decision.ToLower();
            }
            else
            {
                return string.Empty;
            }
        }

        // Elevator
        public static void Elevator()
        {
            Console.Write("\nWhich floor would you like to go to? Type 'E1-5'\n1-5 meaning type the number for the floor: ");
            string elevator = GetUserInput();
            if (elevator == "e1")
            {
                F1Hanger();
            }
            else if (elevator == "e2")
            {
                F2Dorms();
            }
            else if (elevator == "e3")
            {
                F3Med();
            }
            else if (elevator == "e4")
            {
                F4Green();
            }
            else if (elevator == "e5")
            {
                F5Hq();
            }
            else
            {
                Console.WriteLine("Wrong Input.");
                Elevator();
            }
        }

        // Hanger Bay
        public static void F1Hanger()
        {
            Console.WriteLine("\nYou are in the Hanger Bay of this massive land ship. Many Operators are bustling about doing their jobs.");
            Console.WriteLine("One of those Operators named 'Saria' seems to be taking a break in front of you. To your left is an 'Elevator'.");
            Console.WriteLine("To the Right is a door that says 'Messing Hall'. Behind you is another door that says 'Delivery'.");
            Console.Write("\nWhere would you like to go? ");
            string decision = GetUserInput();

            if (decision == "elevator")
            {
                Elevator();
            }
            else if (decision == "saria")
            {
                Operator.Saria();
            }
            else if (decision == "messing hall" || decision == "messing" || decision == "hall")
            {
                F1Mess();
            }
            else if (decision == "delivery")
            {
                F1Delivery();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F1Hanger();
            }
        }

        // Messing Hall
        public static void F1Mess()
        {
            Console.WriteLine("\nYou enter the doors to the messing hall to see Operators hanging around and eating their food.");
            Console.WriteLine("An Operator named 'Surtr' is leaning on the wall next to you.");
            Console.Write("\nYou can try to talk to 'Surtr' or type 'nvm' to go back to the Hanger Room. ");
            string decision = GetUserInput();

            if (decision == "surtr")
            {
                Operator.Surtr();
            }
            else if (decision == "nvm")
            {
                Console.WriteLine("\nYou walk back out the doors to the Hanger. ");
                F1Hanger();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F1Mess();
            }
        }

        // Delivery Room
        public static void F1Delivery()
        {
            Console.WriteLine("\nYou walk into the massive delivery room. Boxes are moving on huge conveyor belts to different places around the room.");
            Console.WriteLine("Your head spins at the size of this room. An Operator Named 'Texas' seems to be busy on the terminal.");
            Console.Write("\n'Texas' doesn't seem to notice you yet. Do you want to try to talk to her or type 'nvm' to go back? ");
            string decision = GetUserInput();

            if (decision == "texas")
            {
                Operator.Texas();
            }
            else if (decision == "nvm")
            {
                Console.WriteLine("\nYou push open the doors that you just came through to go back to the Hanger.");
                F1Hanger();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F1Delivery();
            }
        }

        // Dorms
        public static void F2Dorms()
        {
            Console.WriteLine("\nYou enter the Dorm floor. It is a long hallway with many Dorm rooms lining both sides including your own 'Private Dorm' not too far away from where you stand!");
            Console.WriteLine("It doesn't look like 'Dr. Kal'tsit' is here... Operator 'Skadi' is also close by busy on her tablet.");
            Console.WriteLine("\nYou can ask Skadi some questions or you can even go to your 'Private Dorm'! Or you can just go back to the 'Elevator': ");
            string decision = GetUserInput();

            if (decision == "elevator")
            {
                Elevator();
            }
            else if (decision == "skadi")
            {
                Operator.Skadi();
            }
            else if (decision == "private dorm" || decision == "dorm" || decision == "private")
            {
                F2Private();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F2Dorms();
            }
        }

        // Private Dorm
        public static void F2Private()
        {
            Operator.Lappland();
        }
        
        // Medical Bay
        public static void F3Med()
        {
            Console.WriteLine("\nYou enter the Medical Bay scanning the room for 'Dr. Kal'tist'. She doesn't seem to be anywhere in sight...");
            Console.WriteLine("But you see Operator 'Warfarin' at a desk studying something aunder a microscope.");
            Console.Write("\nYou can approach 'Warfarin' or just go back to the 'Elevator'. ");
            string decision = GetUserInput();

            if (decision == "elevator")
            {
                Elevator();
            }
            else if (decision == "warfarin")
            {
                Operator.Warfarin();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F3Med();
            }
        }

        // Greenery Room
        public static void F4Green()
        {
            Console.WriteLine("\nThe Greenery Room is bright as you enter. Straining as your eyes adjust to the light you see Operator 'Closure' walking about the aisles, noting down inventory.");
            Console.WriteLine("It doesn't seem like 'Dr. Kal'tsit' is anywhere to be seen here.");
            Console.Write("\nWould you like to talk to Operator 'Closure'? Or just go back to the 'Elevator'? ");
            string decision = GetUserInput();

            if (decision == "elevator")
            {
                Elevator();
            }
            else if (decision == "closure")
            {
                Operator.Closure();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F4Green();
            }
        }

        // Headquarters
        public static void F5Hq()
        {
            Random weather = new();

            Console.WriteLine("\nYou enter the Headquaters of the Land Ship. Many Operators are busy at work making sure the ship is on course.");
            Console.Write("The room has glass walls so that you can see into the distance where you're headed! ");
            Console.Write($"It is ");
            
            if (weather.Next(0, 3) == 0)
            {
                Console.WriteLine("very sunny right now!");
            }
            else if (weather.Next(0, 3) == 1)
            {
                Console.WriteLine("pretty cloudy right now...");
            }
            else if (weather.Next(0, 3) == 2)
            {
                Console.WriteLine("snowing outside right now!!");
            }
            else
            {
                Console.WriteLine("raining outside right now...");
            }
            
            Console.WriteLine("\nOperator 'Amiya' and 'Dr. Kal'tsit' are standing by the map!");
            Console.Write("You could speak to 'Amiya' first or just go talk to 'Dr. Kal'tsit'. Or you can type 'Elevator' to leave! ");
            string decision = GetUserInput();

            if (decision == "elevator")
            {
                Elevator();
            }
            else if (decision == "amiya")
            {
                Operator.Amiya();
            }
            else if (decision == "kal'tist" || decision == "kal" || decision == "tsit" || decision == "dr." || decision == "dr" || decision == "dr. kal'tsit")
            {
                Operator.Kaltsit();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in the name of where you want to go.");
                F5Hq();
            }
        }
    }
}