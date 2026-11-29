using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP4_1_Adventure_Game
{
    class Operator
    {
        // This class if full of logic that keeps track of and controls what is going on with each of the Operators in the game. 

        // Fields called outside of the method to keep track of important decisions in the game.
        private static bool isFollowing = false;
        private static bool hasSkadiDocs = false;
        private static bool hasWarfarinDocs = false;

        private static int sariaCount = 0;
        private static int surtrCount = 0;
        private static int texasCount = 0;
        private static int skadiCount = 0;
        private static int closureCount = 0;
        private static int amiyaCount = 0;

        // Saria, F1Hanger
        public static void Saria()
        {
            Console.WriteLine("\nSaria: What's up Doctor?");
            Console.Write("\nType 'ask' to reply or 'nvm' to leave: ");
            string decision = Location.GetUserInput();

            if (decision == "nvm")
            {
                Console.WriteLine("\nSaria: Alright...");
                Location.F1Hanger();
            }
            else if (decision == "ask" && sariaCount == 0)
            {
                Console.WriteLine("\nDoctor: Where am I...?");
                Console.WriteLine("Saria: What are you talking about Doctor? Do you not recognize your own Hanger Bay?");
                Console.WriteLine("Saria doesn't seem to talk to you right now...");
                sariaCount++;
                Location.F1Hanger();
            }
            else if (decision == "ask" && sariaCount == 1)
            {
                Console.WriteLine("\nDoctor: Hey again... Where am I? I already forgot...");
                Console.WriteLine("Saria: Again? You're in the Hanger Bay and I don't know where Dr. Kal'tsit is.");
                Console.WriteLine("Doctor: Ah right sorry...");
                Console.WriteLine(sariaCount);
                Location.F1Hanger();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                Saria();
            }
        }

        // Surtr, F1Mess
        public static void Surtr()
        {
            Console.WriteLine("\nSurtr, leaning on the wall next to you, is eating some sort of ice cream sandwich.");
            Console.WriteLine("She shifts her neutral gaze at you as you approach.");
            Console.Write("\nType 'ask' to talk to her or 'nvm' to leave: ");
            string decision = Location.GetUserInput();

            if (decision == "nvm")
            {
                Console.WriteLine("Surtr: ...");
                Location.F1Mess();
            }
            else if (decision == "ask" && surtrCount == 0)
            {
                Console.WriteLine("\nDoctor: Do you know where Dr. Kal'tsit is?");
                Console.WriteLine("Surtr: How could I know? This place is massive... If I had to guess though she's probably in the 'Medical Bay'.");
                Console.WriteLine("Doctor: Okay thank you Surtr.");
                Console.WriteLine("Surtr nods and goes back to chilling on the wall.");
                surtrCount++;
                Location.F1Mess();
            }
            else if (decision == "ask" && surtrCount == 1)
            {
                Console.WriteLine("\nSurtr: ... I have no more information for you.");
                Location.F1Mess();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                Surtr();
            }
        }

        // Texas, F1Delivery
        public static void Texas()
        {
            Console.WriteLine("\nTexas is working the terminal while eating some Pocky. She doesn't seem to notice that you walked in.");
            Console.Write("\nType 'ask' to talk to get her attention or 'nvm' to go back to the hanger: ");
            string decision = Location.GetUserInput();

            if (isFollowing == true && decision == "ask")
            {
                if (texasCount == 0)
                {
                    Console.WriteLine("\nDoctor: Hey Texa-");
                    Console.WriteLine("Lappland: THERE YOU ARE TEXAS!!");
                    Console.WriteLine("Lappland runs to Texas and tackles her.");
                    Console.WriteLine("Texas: Ugh! Get off me! I'm working!");
                    Console.WriteLine("Lappland: Yeah yeah, that's just your excuse to leave me alone!");
                    Console.WriteLine("Texas: I'm serious Lappland! I have a life too you know!");
                    Console.WriteLine("It would be too awkward to interact with the two right now...");
                    texasCount++;
                    Location.F1Hanger();
                }
                if (texasCount == 1)
                {
                    Console.WriteLine("\nTexas grumply continues to keep working on the terminal, while Lappland lounges nearby");
                    Console.WriteLine("noisely yapping about random topics.");
                    Console.WriteLine("It doesn't seem like the best time to talk to her...");
                    Location.F1Hanger();
                }
            }
            else if (isFollowing == false && decision == "ask")
            {
                Console.WriteLine("\nDoctor: Um... Texas?");
                Console.WriteLine("Texas doesn't even move her eyes from the terminal as she taps away at it.");
                Console.WriteLine("Texas: What is it?");
                Console.WriteLine("Doctor: ... Do you know where Dr. Kal'tsit is?");
                Console.WriteLine("Texas just shrugs continuing to tap away at the terminal");
                Console.WriteLine("Doctor: Okay...");
                Location.F1Hanger();
            }
            else if (isFollowing == false && decision == "nvm")
            {
                Console.WriteLine("You walk back out to the Hanger Room.");
                Location.F1Hanger();
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                Texas();
            }
        }

        // Skadi, F2Dorms
        public static void Skadi()
        {
            Console.WriteLine("\nSkadi is holding a folder of documents.");
            Console.WriteLine("Skadi: What are you doing Doctor?");
            Console.Write("\nType 'ask' to talk to reply or 'nvm' to go back to the Dorms: ");
            string decision = Location.GetUserInput();

            if (decision == "nvm")
            {
                Console.WriteLine("\nSkadi: Oh okay...");
                Location.F2Dorms();
            }
            if (decision == "ask" && skadiCount == 0)
            {
                skadiCount++;
                Console.WriteLine("\nDoctor: I'm looking for Dr. Kal'tsit.");
                Console.WriteLine("Skadi: Oh. Why are you looking for her?");
                Console.WriteLine("Doctor: I need to deliver this data from the last Operation we came back from.");
                Console.WriteLine("Skadi shifts her gaze towards her documents that she's carrying.");
                Console.WriteLine("Skadi: Well... I don't know where she is...");
                Console.WriteLine("Skadi: But I'm too busy to deliver these documents to Dr. Kal'tsit...");
                Console.WriteLine("Skadi: would you be able to do that for me Doctor?");
                Console.Write("\nType 'yes' to take them or 'no' to leave: ");
                string decision1 = Location.GetUserInput();

                if (decision1 == "yes")
                {
                    Console.WriteLine("\nDoctor: Sure, I can do that for you.");
                    Console.WriteLine("Thanks so much!");
                    hasSkadiDocs = true;
                    Console.WriteLine("\nCongrats! You have acquired Skadi's documents!");
                    Location.F2Dorms();
                }
                else if (decision1 == "no")
                {
                    Console.WriteLine("\nDoctor: Sorry not now...");
                    Console.WriteLine("Skadi: Ah, okay. Sorry to bother you...");
                    Location.F2Dorms();
                }
                else
                {
                    Console.WriteLine("\nWrong Input...");
                    Skadi();
                }
            }
            else if (decision == "ask" && skadiCount == 1)
            {
                if (hasSkadiDocs == true)
                {
                    Console.WriteLine("\nSkadi: Hey Doctor! Thanks for taking those documents for me!");
                    Console.WriteLine("Doctor: You're welcome... what are you up to?");
                    Console.WriteLine("Skadi: Oh. Well now that I have those documents off of my hands,");
                    Console.WriteLine("Skadi: I was about to meet up with the other Abyssal members for a meeting.");
                    Console.WriteLine("Doctor: Ah nice.");
                    Location.F2Dorms();
                }
                else if (hasSkadiDocs == false)
                {
                    Console.WriteLine("\nSkadi: Hey Doctor... did you change your mind?");
                    Console.Write("\nType 'yes' to take them or 'no' to leave: ");
                    string decision2 = Location.GetUserInput();

                    if (decision2 == "yes")
                    {
                        Console.WriteLine("\nDoctor: Yeah I thought about it a bit longer. I think I can take them.");
                        Console.WriteLine("Thank you Doctor! It's a big help.");
                        hasSkadiDocs = true;
                        Console.WriteLine("\nCongrats! You have acquired Skadi's documents!");
                        Location.F2Dorms();
                    }
                    else if (decision2 == "no")
                    {
                        Console.WriteLine("\nDoctor: Sorry not now...");
                        Console.WriteLine("Skadi: Oh... okay. Well if you change your mind, just ask me again!");
                        Location.F2Dorms();
                    }
                    else
                    {
                        Console.WriteLine("\nWrong Input...");
                        Skadi();
                    }
                }
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                Skadi();
            }
        }

        // Lappland, F2Private
        public static void Lappland()
        {
            if (isFollowing == false)
            {
                Console.WriteLine("\nYou walk into your Dorm room looking around at the familiar sight of your notebooks scattered about the room and... 'Lappland'?!");
                Console.WriteLine("\nLappland: Man this room is messy!");
                Console.Write("\nYou can 'ask' Lappland or type 'nvm' to pay no attention and leave the room: ");
                string decision = Location.GetUserInput();

                if (decision == "nvm")
                {
                    Console.WriteLine("\nYou turn around and head back out the door.");
                    Console.WriteLine("Lappland: WAI-!");
                    Console.WriteLine("The door slams shut as you head back to where you started.");
                    Location.F2Dorms();
                }
                else if (decision == "ask")
                {
                    Console.WriteLine("\nDoctor: How did you get in my room?!");
                    Console.WriteLine("Lappland: ... Well you left it unlcoked... so I decided to wait for you here!");
                    Console.WriteLine("Lappland closed the book she was reading and grins at you.");
                    Console.WriteLine("Doctor: Okay... So what do you want?");
                    Console.WriteLine("I just want to practice fighting with 'Texas'!! But she's no where to be found so I got bored...");
                    Console.WriteLine("Lappland looks out the window.");
                    Console.WriteLine("Dcotor: Okay well, I need to go find Dr. Kal'tsit first... Do you know where she is?");
                    Console.WriteLine("Nah, she could be anywhere in the ship... Like, Texas?! Hey! Would I be able to follow you?");
                    Console.Write("\nType 'yes' to take them or 'no' to leave: ");
                    string decision1 = Location.GetUserInput();

                    if (decision1 == "yes")
                    {
                        Console.WriteLine("\nLappland: Yay! This should be fun!");
                        Console.WriteLine("Congrats! You now have Lappland following you! I wonder where you should take her...");
                        isFollowing = true;
                        Location.F2Private();
                    }
                    else
                    {
                        Console.WriteLine("Lappland: Aw... Alrighty then. Bye bye!");
                        Console.WriteLine("You awkwardly wave her goodbye as you leave.");
                        Location.F2Dorms();
                    }
                }
                else
                {
                    Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                    Lappland();
                }
            }
            else if (isFollowing == true)
            {
                Console.WriteLine("\nEverything seems to be the same as last time... except that Lapp-");
                Console.WriteLine("Lappland: So Doctor... what are we doing back here? Shouldn't we be looking for Texas?");
                Console.WriteLine("Doctor: Well yes... if we find her, remember I need to find Dr. Kal'tsit.");
                Console.WriteLine("Lappland: Right right... Right behind you!");
                Location.F2Dorms();
            }
        }

        // Warfarin, F3Med
        public static void Warfarin()
        {

            Console.WriteLine("\nWarfarin looks up as you approach her.");
            Console.WriteLine("Warfarin: Oh hiya Doctor! What are you here for?");
            Console.Write("\nYou can 'ask' Warfarin or type 'nvm' to go back: ");
            string decision = Location.GetUserInput();

            if (decision == "nvm")
            {
                Console.WriteLine("\nWarfarin: Ah okay...");
            }
            else if (decision == "ask")
            {
                Console.WriteLine("\nDoctor: I'm looking for Dr. Kal'tsit... I thought she would be here.");
                Console.WriteLine("Warfarin turns to her computer and types about on the keyboard.");
                Console.WriteLine("Warfarin: Nope, she's not here. She left a few hours ago.");
                Console.WriteLine("Doctor: Ah okay... I'll take my leave then");

                if (hasWarfarinDocs == false)
                {
                    Console.WriteLine("Warfarin: Wait!");
                    Console.WriteLine("Warfarin digs through a drawer and pulls out some medical documents.");
                    Console.WriteLine("Warfarin: Would you be able to deliver these to Kal'tsit? \nI'm currently busy with something and if you're already going to her then it'd be a big help!");
                    Console.WriteLine("\nType 'accept' to take the documents or 'decline'.");
                    string decision1 = Location.GetUserInput();

                    if (decision1 == "accept")
                    {
                        Console.WriteLine("\nDoctor: Sure, I'll deliver them when I find her.");
                        Console.WriteLine("Warfarin: Thanks Doctor!");
                        Console.WriteLine("Warfarin hands you the documents and sits back down to study the strange black rock under the microscope.");
                        
                        Console.WriteLine("\nCongrats! You have acquired Warfarins Documents!");
                        
                        hasWarfarinDocs = true;
                        Location.F3Med();
                    }
                    else if (decision1 == "decline")
                    {
                        Console.WriteLine("Warfarin: Ah alright... Sorry to bother you!");
                        Location.F3Med();
                    }
                    else
                    {
                        Console.WriteLine("\nWrong Input...");
                        Warfarin();
                    }
                }
                else if (hasWarfarinDocs == true)
                {
                    Console.WriteLine("Warfarin: Okay bye!");
                    Location.F3Med();
                }
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                Warfarin();
            }

        }

        // Closure, F4Green
        public static void Closure()
        {
            Console.WriteLine("\nClosure: Oh hey doc! Watcha up to?");
            Console.WriteLine("Closure continues to note down information about the greens in front of her on her clip board.");
            Console.Write("\nYou can 'ask' Closure or type 'nvm' to leave: ");
            string decision = Location.GetUserInput();

            if (decision == "nvm")
            {
                Console.WriteLine("Closure: Okay! If you need anything just ask!");
                Location.F4Green();
            }
            
            else if (decision == "ask" && closureCount == 0)
            {
                Console.WriteLine("\nDoctor: Have you seen Dr. Kal'tsit?");
                Console.WriteLine("Closure: Ah Kal? Nah, she asked me to take inventory of all the plants that we have yesterday \nand then left someplace else. She's quite the busy woman!");
                Console.WriteLine("Doctor: That she is indeed... Well let me know if you remember anything.");
                Console.WriteLine("Closure: Okay!");

                closureCount++;
                Location.F4Green();
            }
            else if (decision == "ask" && closureCount == 1)
            {
                Console.WriteLine("\nDoctor: About Dr. Kal'tsit...");
                Console.WriteLine("Closure: Oh you're back doc?");
                Console.WriteLine("Yep, I was wondering if you remembered anything since last time we talked.");
                Console.WriteLine("Closure: Uh... Give me a moment. Oh! Did you check the Med Bay? She mentioned something about giving Warfarin something new to research!");
                Console.Write("\nType 'yes' or 'no': ");
                string decision1 = Location.GetUserInput();

                if (decision1 == "yes")
                {
                    Console.WriteLine("\nDoctor: Yeah I already checked there...");
                    Console.WriteLine("Closure: Ah okay... Well good luck doc!");
                }
                else if (decision1 == "no")
                {
                    Console.WriteLine("\nClosure: Go check! Never know where she is in this place...");
                }
                else
                {
                    Console.WriteLine("\nWrong Input: Type 'yes' or 'no'");
                    Closure();
                }

                closureCount++;
                Location.F4Green();
            }
            else if (decision == "ask" && closureCount == 2)
            {
                Console.WriteLine("\nDoctor: About Dr. Kal'tsit...");
                Console.WriteLine("Closure: Oh doc! I remembered something about Kal! " +
                    "She said that she would be busy today in Hq with \nAmiya forming some sort of strategy for the next Operation. Maybe you could check there?");
                Console.WriteLine("Doctor: Okay thank you!");
                Console.WriteLine("Closure: Yep! Hope ya find her!");

                closureCount++;
                Location.F4Green();
            }
            else if (decision == "ask" && closureCount == 3)
            {
                Console.WriteLine("\nDoctor: About Dr. Kal'tsit...");
                Console.WriteLine("Closure: Good luck finding her!");

                Location.F4Green();
            }

            else
            {
                Console.WriteLine("\nWrong Input: Type in 'ask' to respond or 'nvm' to leave.");
                Closure();
            }
        }

        // Amiya, F5Hq
        public static void Amiya()
        {
            Console.WriteLine("\nAmiya stands in front of the map next to Dr. Kal'tsit. She turns around as you approach her.");
            
            if (amiyaCount == 0)
            {
                Console.WriteLine("Amiya: Hi Doctor! Glad you finally made it!");
                Console.Write("\nType 'ask' to say 'What do you mean finally?' to Amiya or type 'respond' for 'Yeah...' or type 'nvm' to leave: ");
                string decision = Location.GetUserInput();

                if (decision == "nvm")
                {
                    Console.WriteLine("\nAmiya: Oh okay Doctor! I'm just glad you finally made it!");
                    Location.F5Hq();
                }
                else if (decision == "ask")
                {
                    Console.WriteLine("\nDoctor: What do you mean 'finally'...?");
                    Console.WriteLine("Amiya: Huh? Did we not tell you the meet up here a while ago?");
                    Console.WriteLine("Doctor: No... Dr. Kal'tsit just told me to come find her when I get a chance...");
                    Console.WriteLine("Amiya: Ah... Sorry Doctor. I should've told you!");
                    Console.WriteLine("Doctor: It's alright, I'm here now.");

                    amiyaCount++;
                    Location.F5Hq();
                }
                else if (decision == "respond")
                {
                    Console.WriteLine("\nDoctor: Yeah...");
                    Console.WriteLine("Amiya: What's wrong Doctor?");
                    Console.WriteLine("Doctor: Well you guys never told me where to find... and you know how big this place is...");
                    Console.WriteLine("Amiya: Ah... did we really? How could we do that...");
                    Console.WriteLine("Doctor: It's alright, I'm here now.");
                    Console.WriteLine("Amiya: Yeah... Talk to Dr. Kal'tsit. She's been waiting for a while.");

                    amiyaCount++;
                    Location.F5Hq();
                }
                else
                {
                    Console.WriteLine("\nWrong Input: Type in 'ask' or 'respond' depending on what you want to say to her or 'nvm' to leave.");
                    Amiya();
                }
            }
            else if (amiyaCount == 1)
            {
                Console.WriteLine("\nAmiya: Sorry about earlier... You should talk to Dr. Kal'tsit, she's been waiting for you...");
                Location.F5Hq();
            }
        }

        // Kal'tsit, F5Hq
        public static void Kaltsit()
        {
            Console.WriteLine("\nKal'tsit turns around from where she stands in front of the table and looks at you sternly.");
            Console.WriteLine("Kal'tsit: You finally arrived Doctor.");
            Console.WriteLine("Doctor: I have indeed arrived finally... I brought the documents you wanted.");
            Console.WriteLine("Kal'tsit extends her hand for the documents.");
            Console.Write("\nDo you want to hand Kal'tsit you documents? Type 'yes' or 'no': ");
            string decision = Location.GetUserInput();

            if (decision == "no")
            {
                Console.WriteLine("Kal'tsit: Wait Doctor. Don't you have those documents I asked for?");
                Location.F5Hq();
            }

            else if (decision == "yes")
            {
                if (hasSkadiDocs == true)
                {
                    Console.WriteLine("\nYou pull out Skadi's documents and hand them to her");
                    Console.WriteLine("Doctor: Skadi asked me to bring you these.");
                    Console.WriteLine("Kal'tsit: Ah thank you, I was hoping to get these today.");
                }
                if (hasWarfarinDocs == true)
                {
                    Console.WriteLine("\nYou pull out Warfarin's documents and had them over");
                    Console.WriteLine("Doctor: These are-");
                    Console.WriteLine("Kal'tsit: Warfarin's documents. Thank you. \nI assigned her to study a new discovery on Oripathy but forgot to get these documents from her before I left.");
                    Console.WriteLine("Doctor: I see...");
                }
                if (isFollowing == true)
                {
                    Console.WriteLine("\nKal'tsit: Why is Lappland with you...?");
                    Console.WriteLine("Lappland: Why... can I not be with the Doctor?");
                    Console.WriteLine("Kal'tsit: No... that's not really the issue. Are you looking for Texas?");
                    Console.WriteLine("Lappland: Yep! I was hoping to run into her while the Doctor looked for you... but I didn't see her...");
                    Console.WriteLine("Kal'tsit: I see... well she is doing her shift at the delivery room right now if you want to go find her. \nHer shift shouldn't end for another 2 hours.");
                    Console.WriteLine("Lappland: Oh really!? Okay!!");
                    Console.WriteLine("Lappland leaves excitedly though the elevator waving at you as the door closes.");
                    Console.WriteLine("Doctor: ...");
                }

                Console.WriteLine("\nDoctor: Here are the documents from the last Operation.");
                Console.WriteLine("Kal'tsit: Good. Now that we have these, we should be able to plan for this next Operation better...");

                if (hasSkadiDocs == true && hasWarfarinDocs == true)
                {
                    Console.WriteLine("\nCongrats! You were able to successfully deliver both Skadi's and Warfarin's documents and the Operation data documents to Dr. Kal'tsit!");
                    hasWarfarinDocs = false;
                    hasSkadiDocs = false;
                    Console.ReadLine();
                }
                else if (hasSkadiDocs == true)
                {
                    Console.WriteLine("\nCongrats! You were able to successfully deliver Skadi's documents and the Operation data documents to Dr. Kal'tsit!");
                    hasSkadiDocs = false;
                    Console.ReadLine();
                }
                else if (hasWarfarinDocs == true)
                {
                    Console.WriteLine("\nCongrats! You were able to successfully deliver Warfarin's documents and the Operation data documents to Dr. Kal'tsit!");
                    hasWarfarinDocs = false;
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("\nCongrats! You were able to successfully deliver the Operation data documents to Dr. Kal'tsit!");
                    Console.ReadLine();
                }
            }
            else
            {
                Console.WriteLine("\nWrong Input: Type 'yes' or 'no'");
                Kaltsit();
            }
        }
    }
}
