using System.Formats.Asn1;
//Darcy Rose

//Date Revised: 

//9/28/25 - Edited restaurant picker to have .ToLower() conversion on the play again menu per peer review

//9/27/25 - compiled all previous challenges into master doc and implemented edits as needed

//9/26/28 - added data validation and play again to all previous challenges

//Data Validation and Play Again

//All previous mini challenges, with added data validation and replay function, consolidated into one main menu

////Peer review 1 -James, Nice job, Clean and simple, Ive seen other code and its hard to follow sometimes, Nice job

//Peer review 2 - Maricella Calderon- on the magic 8 ball when asking a question you should validate it by 
//a if ends with "?" for the question to validate it. For the game reverse it on the phrase part theres no 
//validation for the phrase part it took ints as well. I really like how you added at the end of single games
//if they would like to return to main menu if not then ends all 10 games. Great job incorporating all games together! you have skills! 
//


bool isValid = false;
string playAgain = "yes";
string answer = "yes";
bool loopMenu = true;
bool loopChallenge = false;

loopMenu = true;
while (loopMenu == true)
{
    Console.Clear();
    Console.WriteLine("Welcome to the Mini Challenge Main Menu! Please enter the number of your selection.");
        Console.WriteLine("\t1. MC #1 - Hello");
        Console.WriteLine("\t2. MC #2 - Add 2 Numbers");
        Console.WriteLine("\t3. MC #3 - Asking Questions");
        Console.WriteLine("\t4. MC #4 - Greater Than or Less Than");
        Console.WriteLine("\t5. MC #5 - Mad Lib");
        Console.WriteLine("\t6. MC #6 - Odd or Even");
        Console.WriteLine("\t7. MC #7 - Reverse It");
        Console.WriteLine("\t8. MC #8 - Guess It");
        Console.WriteLine("\t9. MC #9 - Magic 8 Ball");
        Console.WriteLine("\t10. MC #10 - Restaurant Picker");
    while (loopMenu == true)
    {
        loopMenu = false;
        switch (Console.ReadLine())
        {
            case "1":
                playAgain = "y";
                while (playAgain == "y")
                {
                    Console.Clear();
                    Console.WriteLine("Hello, what is your name?");
                    string username = Console.ReadLine();
                    if (username != "")
                    {
                        Console.WriteLine("Hello, " + username + "!");
                        Console.WriteLine("Try again? Enter 'y' to repeat or anything else to end.");
                        playAgain = Console.ReadLine();
                    }
                    else
                    {
                        Console.WriteLine("Please enter valid input.");
                        playAgain = "y";
                        loopMenu = false;
                    }
                }
                break;
            case "2":
                bool isNumber = false;
                int cvtNum1 = 0;
                int cvtNum2 = 0;
                playAgain = "yes";

                while (playAgain == "yes")
                {
                    playAgain = "";
                    isNumber = false;
                    Console.Clear();
                    Console.WriteLine("Let's add some numbers! Please enter a number.");
                    while (isNumber == false)
                    {
                        isNumber = int.TryParse(Console.ReadLine(), out cvtNum1);
                        if (isNumber == false)
                        { Console.WriteLine("Your input is invalid, try again."); }
                    }
                    isNumber = false;
                    Console.WriteLine($"Your number is {cvtNum1}. Good choice.");
                    Console.WriteLine("Please enter another number.");
                    while (isNumber == false)
                    {
                        isNumber = int.TryParse(Console.ReadLine(), out cvtNum2);
                        if (isNumber == false)
                        { Console.WriteLine("Your input is invalid, try again."); }
                    }
                    int sum = cvtNum1 + cvtNum2;
                    Console.WriteLine($"Your second number is {cvtNum2}? If you say so.");
                    Console.WriteLine($"{cvtNum1} + {cvtNum2} = {sum}");
                    Console.WriteLine($"Congratulations! Your total is {sum}.");
                    while (playAgain != "yes" && playAgain != "no")
                    {
                        Console.WriteLine("Play again? Type 'yes' or 'no'.");
                        playAgain = Console.ReadLine();
                        if (playAgain == "no")
                        { Console.WriteLine("Okay, thanks for playing."); }
                    }
                }
                break;
            case "3":
                playAgain = "yes";
                while (playAgain == "yes")
                {
                    string name = "";
                    string time = "";
                    playAgain = "";
                    Console.Clear();
                    while (name == "")
                    {
                        Console.WriteLine("Hello, what is your name?");
                        name = Console.ReadLine();
                    }
                    Console.WriteLine($"{name}? That's a nice name.");
                    while (time == "")
                    {
                        Console.WriteLine($"What time did you wake up, {name}?");
                        time = Console.ReadLine();
                    }
                    Console.WriteLine($"{time}, huh?");
                    Console.WriteLine($"So, your name is {name} and you woke up at {time}. Cool! I hope you rested well.");
                    while (playAgain != "yes" && playAgain != "no")
                    {
                        Console.WriteLine($"Answer again? Type 'yes' or 'no.");
                        playAgain = Console.ReadLine();
                        if (playAgain == "no")
                        { Console.WriteLine("Okay, thanks for answering!"); }
                    }
                }
                break;
            case "4":
                isNumber = false;
                playAgain = "yes";
                cvtNum1 = 0;
                cvtNum2 = 0;

                while (playAgain == "yes")
                {
                    isNumber = false;
                    Console.Clear();
                    Console.WriteLine("Let's compare some numbers!");
                    Console.WriteLine("Please enter a number.");
                    while (isNumber == false)
                    {
                        isNumber = int.TryParse(Console.ReadLine(), out cvtNum1);
                        if (isNumber == false)
                        {
                            Console.WriteLine("Please enter a valid number.");
                        }
                    }
                    Console.WriteLine($"So your first number is {cvtNum1}? Okay.");
                    Console.WriteLine("Please enter another number.");
                    isNumber = false;
                    while (isNumber == false)
                    {
                        isNumber = int.TryParse(Console.ReadLine(), out cvtNum2);
                        if (isNumber == false)
                        {
                            Console.WriteLine("Please enter a valid number.");
                        }
                    }
                    Console.WriteLine($"Your second number is {cvtNum2}? Alrighty.");

                    if (cvtNum1 > cvtNum2)
                    {
                        Console.WriteLine($"{cvtNum1} > {cvtNum2}");
                        Console.WriteLine($"It looks like {cvtNum1} is greater than {cvtNum2}.");
                        Console.WriteLine($"That must mean that {cvtNum2} is less than {cvtNum1}. Nice!");
                    }

                    else if (cvtNum1 < cvtNum2)
                    {
                        Console.WriteLine($"{cvtNum1} < {cvtNum2}");
                        Console.WriteLine($"It looks like {cvtNum1} is less than {cvtNum2}.");
                        Console.WriteLine($"That must mean that {cvtNum2} is greater than {cvtNum1}. Cool!");
                    }

                    else if (cvtNum1 == cvtNum2)
                    {
                        Console.WriteLine($"{cvtNum1} = {cvtNum2}");
                        Console.WriteLine($"It looks like {cvtNum1} is equal to {cvtNum2}. Cool!");
                        Console.WriteLine($"It seems like {cvtNum2} is also equal to {cvtNum1}. That makes sense.");
                    }
                    playAgain = "";
                    while (playAgain != "yes" && playAgain != "no")
                    {
                        Console.WriteLine("Play again? Type 'yes' or 'no'.");
                        playAgain = Console.ReadLine();
                        if (playAgain == "no")
                        { Console.WriteLine("Okay, thanks for playing!"); }
                        else
                        { Console.WriteLine("Please enter valid input."); }
                    }

                }
                break;
            case "5":
                string adj1 = "";
                string noun1 = "";
                string food1 = "";
                string place1 = "";
                string adj2 = "";
                string creature1 = "";
                string noun2 = "";
                string object1 = "";
                string verb1 = "";
                string verb2 = "";
                string place2 = "";
                string plural1 = "";
                string adj3 = "";

                answer = ("yes");
                while (answer == "yes")
                {
                    answer = "";
                    Console.Clear();
                    Console.WriteLine("Let's play a Mad Lib!");
                    while (adj1 == "")
                    {
                        Console.WriteLine("Please enter an adjective.");
                        adj1 = Console.ReadLine();
                    }
                    while (noun1 == "")
                    {
                        Console.WriteLine("Now enter a noun for a person.");
                        noun1 = Console.ReadLine();
                    }
                    while (food1 == "")
                    {
                        Console.WriteLine("Please enter a food.");
                        food1 = Console.ReadLine();
                    }
                    while (place1 == "")
                    {
                        Console.WriteLine("Tell me a place.");
                        place1 = Console.ReadLine();
                    }
                    while (adj2 == "")
                    {
                        Console.WriteLine("Enter another adjective.");
                        adj2 = Console.ReadLine();
                    }
                    while (creature1 == "")
                    {
                        Console.WriteLine("Now name a mythical creature.");
                        creature1 = Console.ReadLine();
                    }
                    while (noun2 == "")
                    {
                        Console.WriteLine("Tell me another noun, please.");
                        noun2 = Console.ReadLine();
                    }
                    while (object1 == "")
                    {
                        Console.WriteLine("Please name an object.");
                        object1 = Console.ReadLine();
                    }
                    while (verb1 == "")
                    {
                        Console.WriteLine("Now enter a verb.");
                        verb1 = Console.ReadLine();
                    }
                    while (verb2 == "")
                    {
                        Console.WriteLine("Aaaaand a past tense verb, please.");
                        verb2 = Console.ReadLine();
                    }
                    while (place2 == "")
                    {
                        Console.WriteLine("Now please name another place.");
                        place2 = Console.ReadLine();
                    }
                    while (plural1 == "")
                    {
                        Console.WriteLine("And please enter a plural noun.");
                        plural1 = Console.ReadLine();
                    }
                    while (adj3 == "")
                    {
                        Console.WriteLine("And then enter one last and final adjective.");
                        adj3 = Console.ReadLine();
                    }

                    Console.WriteLine("Great! Now it's story time!\n\n");


                    Console.WriteLine($"Once upon a time there was a {adj1} {noun1}.\nThey were really hungry and wanted to eat a {food1}.\nThey looked far and wide but could not find any to eat.\nSo they decided to visit a {place1} and see if there was a {food1} there.\nAlong the way, they met a {adj2} {creature1}.\nThe {creature1} said he was on a quest for a magic {noun2}.\nHe gave the {noun1} a special {object1}.\nHe said it would help them {verb1}.\nIt worked! the {noun1} {verb2} all the way to a {place2} that only sold {plural1} and {food1}.\nThe {noun1} got their {food1} and had a {adj3} day.\n\n");

                    while (answer != "yes" && answer != "no")
                    {
                        Console.WriteLine("Would you like to play again?");
                        Console.WriteLine("Type yes or no.");
                        answer = Console.ReadLine().ToLower();

                        if (answer == "no")
                        {
                            Console.WriteLine("Thanks for playing!");

                        }

                        else
                        {
                            Console.WriteLine("Please enter yes or no.");
                        }
                    }
                }

                break;
            case "6":
                isValid = false;
                int rem = 0;
                answer = "yes";
                while (answer == "yes")
                {
                    isValid = false;
                    answer = "";
                    Console.Clear();
                    Console.WriteLine("Let's see if a number is even or odd.");
                    while (isValid == false)
                    {
                        Console.WriteLine("Please enter a number.");
                        isValid = int.TryParse(Console.ReadLine(), out rem);
                    }
                    if (rem % 2 == 0)
                    {
                        Console.WriteLine("This number is even. Cool!");
                    }

                    else
                    {
                        Console.WriteLine("This number is odd. Neat!");
                    }

                    while (answer != "yes" && answer != "no")
                    {
                        Console.WriteLine("Want to test another number?");
                        Console.WriteLine("Please enter yes or no.");
                        answer = Console.ReadLine().ToLower();

                        if (answer == "no")
                        {
                            Console.WriteLine("Thanks for playing!");
                        }

                        else
                        {
                            Console.WriteLine("Please enter either yes or no.\n");
                        }
                    }
                }
                break;
            case "7":
                string yesNo = "";
                loopChallenge = true;
                bool playAgainValid = false;

                string myNum = "";
                isNumber = false;
                long number = 0;
                string myPhrase = "";
                while (loopChallenge == true)
                {
                    bool isConverted = false;
                    loopChallenge = false;
                    Console.Clear();
                    Console.WriteLine("Let's reverse a number with multiple digits.");
                    while (isConverted == false)
                    {
                        Console.WriteLine("Please enter a number with multiple digits.");
                        myNum = Console.ReadLine();
                        isNumber = long.TryParse(myNum, out number);

                        if (isNumber == true)
                        {
                            isConverted = true;
                            Console.WriteLine($"Your number is {myNum}.");
                            Console.WriteLine($"Your number backwards is ");
                            for (int i = myNum.Length - 1; i >= 0; i--)
                            {
                                Console.Write(myNum[i]);
                            }
                        }
                        else
                        {
                            isConverted = false;
                            Console.WriteLine("Please enter a valid number.");
                        }

                    }
                    Console.WriteLine("\n");
                    Console.WriteLine("Now let's reverse a phrase.");
                    myPhrase = "";
                    while (myPhrase == "")
                    {
                        Console.WriteLine("Please enter a phrase.");
                        myPhrase = Console.ReadLine();
                    }
                    Console.WriteLine($"Your phrase is '{myPhrase}'.");
                    Console.WriteLine($"Your phrase backwards is ");
                    for (int i = myPhrase.Length - 1; i >= 0; i--)
                    {
                        Console.Write(myPhrase[i]);
                    }
                    playAgainValid = false;
                    while (playAgainValid == false)
                    {
                        Console.WriteLine("\nPlay again? Type 'yes' or 'no'.");
                        yesNo = Console.ReadLine().ToLower();

                        if (yesNo == "yes")
                        {
                            loopChallenge = true;
                            playAgainValid = true;
                        }
                        else if (yesNo == "no")
                        {
                            loopChallenge = false;
                            playAgainValid = true;
                            isConverted = true;
                            Console.WriteLine("Thanks for playing!");
                        }
                        else
                        {
                            loopChallenge = true;
                            playAgainValid = false;
                            isConverted = false;

                        }
                    }
                }

                break;
            case "8":

                int rightNumber = 0;
                int maxNum = 0;
                int guessCount = 0;
                int myNumGuess = 0;
                int userNum2 = 0;
                int userNum1 = 0;
                string userInput2;
                string userInput1;
                loopChallenge = true;
                while (loopChallenge == true)
                {
                    Console.Clear();
                    isValid = false;
                    loopChallenge = false;
                    Console.WriteLine("Let's play a guessing game!");
                    Console.WriteLine("Please select a difficulty.");
                    Console.WriteLine("\t1. Easy");
                    Console.WriteLine("\t2. Medium");
                    Console.WriteLine("\t3. Hard");
                    Console.WriteLine("\t4. Custom");
                    while (isValid == false)
                    {
                        Console.WriteLine("Type the name of your difficulty now.");
                        string difficulty = Console.ReadLine().ToLower();
                        if (difficulty == "easy")
                        {
                            isValid = true;
                            maxNum = 10;
                            Random rnd1 = new Random();
                            rightNumber = rnd1.Next(1, maxNum + 1);
                            Console.WriteLine($"I'm thinking of a number between 1 and {maxNum}.");
                            Console.WriteLine("Please guess a number and I'll tell you if it's correct.");
                            Console.WriteLine("If it's incorrect, I will tell you if the number is higher or lower than your guess.");
                        }
                        else if (difficulty == "medium")
                        {
                            isValid = true;
                            maxNum = 50;
                            Random rnd2 = new Random();
                            rightNumber = rnd2.Next(1, maxNum + 1);
                            Console.WriteLine($"I'm thinking of a number between 1 and {maxNum}.");
                            Console.WriteLine("Please guess a number and I'll tell you if it's correct.");
                            Console.WriteLine("If it's incorrect, I will tell you if the number is higher or lower than your guess.");
                        }
                        else if (difficulty == "hard")
                        {
                            isValid = true;
                            maxNum = 100;
                            Random rnd3 = new Random();
                            rightNumber = rnd3.Next(1, maxNum + 1);
                            Console.WriteLine($"I'm thinking of a number between 1 and {maxNum}.");
                            Console.WriteLine("Please guess a number and I'll tell you if it's correct.");
                            Console.WriteLine("If it's incorrect, I will tell you if the number is higher or lower than your guess.");
                        }
                        else if (difficulty == "custom")
                        {
                            isValid = true;
                            Console.WriteLine("Please enter a number.");
                            userInput1 = Console.ReadLine();
                            isValid = int.TryParse(userInput1, out userNum1);
                            if (isValid == true)
                            {
                                Console.WriteLine($"You have entered the number {userNum1}");
                            }
                            else
                            {
                                Console.WriteLine($"You have entered an invalid number.");
                                isValid = false;
                            }
                            isValid = false;
                            while (isValid == false)
                            {
                                Console.WriteLine("Please enter another number, this time higher than the first.");
                                userInput2 = Console.ReadLine();
                                isValid = int.TryParse(userInput2, out userNum2);
                                if (isValid == true && userNum2 > userNum1)
                                {
                                    Console.WriteLine($"You have entered the number {userNum2}");
                                    isValid = true;

                                }
                                else if (isValid == false || userNum2 <= userNum1)
                                {
                                    Console.WriteLine($"You have entered an invalid number.");
                                    isValid = false;
                                }
                            }
                            Random rnd4 = new Random();
                            rightNumber = rnd4.Next(userNum1, userNum2 + 1);
                            Console.WriteLine($"I'm thinking of a number between your first number {userNum1} and your second number {userNum2}.");
                            Console.WriteLine("Please guess a number and I'll tell you if it's correct.");
                            Console.WriteLine("If it's incorrect, I will tell you if the number is higher or lower than your guess.");
                            isValid = true;
                        }
                        else
                        {
                            isValid = false;
                        }
                    }
                    isValid = true;
                    myNumGuess = 0;
                    while (myNumGuess != rightNumber)
                    {
                        Console.WriteLine("What is your guess?");
                        string myGuess = Console.ReadLine();
                        isValid = int.TryParse(myGuess, out myNumGuess);
                        if (isValid == true)
                        {
                            if (myNumGuess == rightNumber)
                            {
                                Console.WriteLine($"Congratulations! You guessed correctly! The number was {rightNumber}.");
                            }
                            else if (myNumGuess > rightNumber)
                            {
                                Console.WriteLine("Try again, the number is lower than that!");
                            }
                            else if (myNumGuess < rightNumber)
                            {
                                Console.WriteLine("Try again, the number is higher than that!");
                            }
                            else
                            {
                                Console.WriteLine($"You have entered invalid input, please try again.");


                            }
                            guessCount++;
                        }
                        else
                        {
                            Console.WriteLine($"You have entered invalid input, please try again.");


                        }
                        Console.WriteLine($"You've guessed {guessCount} times.");
                    }
                    guessCount = 0;
                    answer = "";
                    Console.WriteLine("Play again? Type 'yes' or 'no'.");
                    while (answer != "yes" && answer != "no")
                    {
                        answer = Console.ReadLine().ToLower();
                        if (answer == "yes")
                        {
                            loopChallenge = true;
                        }
                        else if (answer == "no")
                        {
                            loopChallenge = false;
                            Console.WriteLine("Thanks for playing!");
                        }
                        else
                        {
                            loopChallenge = false;
                            Console.WriteLine("Please type only either yes or no.");
                        }
                    }
                }
                break;
            case "9":
                loopChallenge = true;
                string question = "";
                while (loopChallenge == true)
                {
                    Console.Clear();
                    Console.WriteLine("This is a Magic 8 Ball - ask it a yes or no question to discover your future!");
                    question = "";
                    while (question == "")
                    {
                        Console.WriteLine("What is your question?");
                        question = Console.ReadLine();
                    }
                    Console.WriteLine($"You asked '{question}?'");
                    Console.WriteLine("Determining your fate...");
                    Thread.Sleep(1500);
                    Console.WriteLine("Determining your fate...");
                    Thread.Sleep(1500);
                    Random rnd = new Random();
                    int magicNum = rnd.Next(1, 21);
                    switch (magicNum)
                    {
                        case 1:
                            Console.WriteLine("It is certain.");
                            break;
                        case 2:
                            Console.WriteLine("It is decidedly so.");
                            break;
                        case 3:
                            Console.WriteLine("Without a doubt.");
                            break;
                        case 4:
                            Console.WriteLine("Yes, Definitely.");
                            break;
                        case 5:
                            Console.WriteLine("You may rely on it.");
                            break;
                        case 6:
                            Console.WriteLine("As I see it, yes.");
                            break;
                        case 7:
                            Console.WriteLine("Most likely.");
                            break;
                        case 8:
                            Console.WriteLine("Outlook good.");
                            break;
                        case 9:
                            Console.WriteLine("Yes.");
                            break;
                        case 10:
                            Console.WriteLine("Signs point to yes.");
                            break;
                        case 11:
                            Console.WriteLine("Reply hazy, try again.");
                            break;
                        case 12:
                            Console.WriteLine("Ask again later.");
                            break;
                        case 13:
                            Console.WriteLine("Better not tell you now.");
                            break;
                        case 14:
                            Console.WriteLine("Cannot predict now.");
                            break;
                        case 15:
                            Console.WriteLine("Concentrate and ask again.");
                            break;
                        case 16:
                            Console.WriteLine("Don't count on it.");
                            break;
                        case 17:
                            Console.WriteLine("My reply is no.");
                            break;
                        case 18:
                            Console.WriteLine("My sources say no.");
                            break;
                        case 19:
                            Console.WriteLine("Outlook not so good.");
                            break;
                        case 20:
                            Console.WriteLine("Very Doubtful.");
                            break;
                        default:
                            break;
                    }
                    answer = "";
                    while (answer != "yes" && answer != "no")
                    {
                        Console.WriteLine("Play again? Type 'yes' or 'no'.");
                        answer = Console.ReadLine().ToLower();
                        if (answer == "yes")
                        { loopChallenge = true; }
                        else if (answer == "no")
                        {
                            Console.WriteLine("Thanks for playing!");
                            loopChallenge = false;
                        }
                        else
                        {
                            Console.WriteLine("Please enter valid input.");
                        }
                    }
                }
                break;
            case "10":
                isValid = false;
                playAgain = "yes";
                while (playAgain == "yes")
                {
                    Console.Clear();
                    Console.WriteLine("Hungry? Let's pick a restaurant!");
                    isValid = false;
                    while (isValid == false)
                    {
                        Console.WriteLine("What are you in the mood for? Please enter the number of your selection.");
                        Console.WriteLine("\t1. Mexican");
                        Console.WriteLine("\t2. Asian");
                        Console.WriteLine("\t3. Fast Food");
                        Console.WriteLine("\t4. Surprise me!");
                        switch (Console.ReadLine())
                        {
                            case "1":
                                Random rnd = new Random();
                                int mexican = rnd.Next(1, 11);
                                switch (mexican)
                                {
                                    case 1:
                                        Console.WriteLine("How about Xochimilco Cafe? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 2:
                                        Console.WriteLine("How about Carolina's Grill? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 3:
                                        Console.WriteLine("How about Tepa Taqueria? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 4:
                                        Console.WriteLine("How about El Chilango Chido? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 5:
                                        Console.WriteLine("How about Cancun? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 6:
                                        Console.WriteLine("How about El Señor Frog's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 7:
                                        Console.WriteLine("How about Irma's Place? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 8:
                                        Console.WriteLine("How about Nena's Mexican Cuisine? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 9:
                                        Console.WriteLine("How about Arroyo's Cafe? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 10:
                                        Console.WriteLine("How about Tio Pepe's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    default:
                                        Console.WriteLine("Please enter valid input.");
                                        isValid = false;
                                        break;
                                }
                                break;
                            case "2":
                                Random rnd2 = new Random();
                                int asian = rnd2.Next(1, 11);
                                switch (asian)
                                {
                                    case 1:
                                        Console.WriteLine("How about Misaki Sushi & Bar? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 2:
                                        Console.WriteLine("How about Cocoro Bistro? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 3:
                                        Console.WriteLine("How about Sushi Burrito? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 4:
                                        Console.WriteLine("How about Johnny Wokker? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 5:
                                        Console.WriteLine("How about China Palace? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 6:
                                        Console.WriteLine("How about Pho Island? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 7:
                                        Console.WriteLine("How about K-Town Korean BBQ? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 8:
                                        Console.WriteLine("How about Thai Me Up? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 9:
                                        Console.WriteLine("How about Shirasoni? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 10:
                                        Console.WriteLine("How about Domo? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    default:
                                        Console.WriteLine("Please enter valid input.");
                                        isValid = false;
                                        break;
                                }
                                break;
                            case "3":
                                Random rnd3 = new Random();
                                int fastFood = rnd3.Next(1, 11);
                                switch (fastFood)
                                {
                                    case 1:
                                        Console.WriteLine("How about KFC? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 2:
                                        Console.WriteLine("How about Raising Canes? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 3:
                                        Console.WriteLine("How about McDonald's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 4:
                                        Console.WriteLine("How about Jack in the Box? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 5:
                                        Console.WriteLine("How about Burger King? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 6:
                                        Console.WriteLine("How about Subway? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 7:
                                        Console.WriteLine("How about Carl's Jr? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 8:
                                        Console.WriteLine("How about Wendy's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 9:
                                        Console.WriteLine("How about Taco Bell? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 10:
                                        Console.WriteLine("How about Popeye's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    default:
                                        Console.WriteLine("Please enter valid input.");
                                        isValid = false;
                                        break;
                                }
                                break;
                            case "4":
                                Random rnd4 = new Random();
                                int surpriseMe = rnd4.Next(1, 11);
                                switch (surpriseMe)
                                {
                                    case 1:
                                        Console.WriteLine("How about Swagat Indian Cuisine? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 2:
                                        Console.WriteLine("How about Go Falafel? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 3:
                                        Console.WriteLine("How about Togo's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 4:
                                        Console.WriteLine("How about Whirlowe's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 5:
                                        Console.WriteLine("How about Domino's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 6:
                                        Console.WriteLine("How about Olive Garden? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 7:
                                        Console.WriteLine("How about Applebees? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 8:
                                        Console.WriteLine("How about Chili's? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 9:
                                        Console.WriteLine("How about Panda Express? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    case 10:
                                        Console.WriteLine("How about Panera Bread? That sounds delicious.");
                                        isValid = true;
                                        break;
                                    default:
                                        Console.WriteLine("Please enter valid input.");
                                        isValid = false;
                                        break;
                                }
                                break;
                            default:
                                Console.WriteLine("Please enter valid input.");
                                isValid = false;
                                break;
                        }
                    }
                    playAgain = "";

                    Console.WriteLine("Unsatisfied? You can pick again if you want! Type 'yes' or 'no'.");
                    while (playAgain != "yes" && playAgain != "no")
                    {
                        playAgain = Console.ReadLine().ToLower();
                        if (playAgain == "no")
                        {
                            Console.WriteLine("Take care! Enjoy your food!");
                        }

                        else
                        {
                            Console.WriteLine("Please type either 'yes' or 'no'.");
                        }

                    }
                }
                break;
            default:
                Console.WriteLine("Please enter only a number 1-10.");
                loopMenu = true;
                break;

        }
    }
    Console.WriteLine("Return to Main Menu? Type 'yes' or 'no'.");
    answer = "";
    while (answer != "yes" && answer != "no")
    {
        answer = Console.ReadLine().ToLower();
        if (answer == "yes")
        {
            loopMenu = true;
        }
        else if (answer == "no")
        {
            loopMenu = false;
            Console.WriteLine("Thanks for playing!");
        }
        else
        {
            loopMenu = false;
            Console.WriteLine("Please type only either yes or no.");
        }
    }
}