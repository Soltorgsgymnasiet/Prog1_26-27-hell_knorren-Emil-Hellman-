//This is a hangman game program which uses random words from an api

Random rnd = new Random();


bool isCorrect;
bool guessedCorrectly;
bool beginGame = true;
int spaces;
int lifes = 11;
int gameMode;
int difficulty = 0;
string temporarygameModeHolding;
string[] correctCharacterAccumulator;
string characterAccumulator ="";
string userWordInput;
string wordToGuess = "";
string charactersGuessed = "";
string characterHolding = "";

//Stats a loop where the user inputs what they want to play, 1 starts classical, 2 starts typewriting monkey, 3 quits, and anything else is dissmissed
while (beginGame) {
	PrintMainMenu();
	switch (gameMode)
	{
		case 1:
			//The user wants to play Classical, and so a difficulty is set and game begins
			while (true) { 
				Console.Clear();
				Console.Write("Choose a difficulty between 1-5: ");
				string input = Console.ReadLine();
				difficulty = int.TryParse(input, out difficulty) ? difficulty : 6;
				if (difficulty <= 5)
				{
					break;
				}
				else
				{
					Console.Clear();
					Console.WriteLine("Not a valid input\nPlease try again");
                    Thread.Sleep(1000);
                    // Clears any remaining input from the keyboard buffer
                    while (Console.KeyAvailable)
                    {
                        Console.ReadKey(true);
                    }
                }
            }

            HttpClient sharedClient = new()
			{
				BaseAddress = new Uri("https://random-word-api.herokuapp.com/word?diff=" + difficulty),
			};

            wordToGuess = await sharedClient.GetStringAsync("");
			wordToGuess = wordToGuess.Trim('[', ']', '"');
            beginGame = false;
            break;

		case 2:
			//The user wants to play typewriting monkey, so a random string is generated and the game begins
			wordToGuess = "";
			int wordLength = rnd.Next(2, 20);
			for (int i = 0; i < wordLength; i++)
			{
				char j = (char)((int)'a' + rnd.Next(26));
				wordToGuess += j;
			}
			beginGame = false;
			break;
		case 3:
			//The user wants to quit the program
			Environment.Exit(0);
			break;
		default:
			//The user has inputted a invalid input, and is told its invalid
			Console.Clear();
			Console.WriteLine("Not a valid input\nPlease try again");
			Thread.Sleep(1000);

            // Clears any remaining input from the keyboard buffer
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }

            Console.Clear();
			break;
	}
}

spaces = wordToGuess.Length;

//Declares how long the array which will be shown to the user is and fills it with underscores
correctCharacterAccumulator = new string[spaces];
FillUnderscore();

//Begin the gameloop
while (true)
{
	isCorrect = true;

	//Checks if the user is out of lifes
	if (lifes <= 0)
	{
		PrintLoosingScreen();
		break;
	}

	PrintUserInterface();

	//Fetches user input and formats it to lowercase
	userWordInput = Console.ReadLine();
	userWordInput = userWordInput.ToLower();

	isCorrect = false;
	guessedCorrectly = false;

	//After entering the game, the code checks if the user input is not a alphabetical character if the input is only 1 character long
    if (userWordInput.Length == 1 && (userWordInput[0] < 'a' || userWordInput[0] > 'z'))
    {
		Console.WriteLine();
        Console.WriteLine("Not a valid input");
        Thread.Sleep(1000);

        // Clears any remaining input from the keyboard buffer
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        Console.Clear();

    } else if (!characterAccumulator.Contains(userWordInput))
	{
		//Checks if the users input is 1 or larger and checks the word accordingly
		if (userWordInput.Length == 1)
		{
			characterHolding = "";
			characterAccumulator += userWordInput;
			for (int i = 0; i <= spaces - 1; i++)
			{
				if (wordToGuess[i] == userWordInput[0])
				{
					correctCharacterAccumulator[i] = userWordInput;
					guessedCorrectly = true;
				}
			}
			//Checks if the user guessed correctly and changes the character they guessed to the corresponding color
			if (!guessedCorrectly)
			{
				lifes--;
				characterHolding += "\x1b[91m";
			}
			else
			{
				characterHolding += "\x1b[92m";
			}
			characterHolding += userWordInput;
			charactersGuessed += characterHolding += " ";
		}
		//If the user inputed a string longer than one character, then the input is treated like a word and is checked if it contains only alphabetical charcaters and is equal to wordToGuess
		else
		{
			if (!string.IsNullOrEmpty(userWordInput) && (userWordInput.All(char.IsAsciiLetter)))
			{	
				if (wordToGuess == userWordInput)
				{
					isCorrect = true;
				}
				else
				{
					lifes -= 2;
					isCorrect = false;
				}
            } else
			{
                Console.WriteLine("Not a valid input");
                Thread.Sleep(1000);
            }
        }
	}

	//Checks if the user has successfully guessed the word
	if (isCorrect || CompareStrings())
	{
		PrintWinningScreen();
		break;
	}
}

//Fills the final word array with underscores
void FillUnderscore()
{
	for (int i = 0; i < spaces; i++)
	{
		correctCharacterAccumulator[i] = "_";
	}
}
//Prints the final word array
void PrintcorrectCharacterAccumulator()
{
	for (int i = 0; i < spaces; i++)
	{
		Console.Write(correctCharacterAccumulator[i]);
	}
	Console.WriteLine();
}

//Compares wordToGuess to correctCharacterAccumulator
bool CompareStrings()
{
	for (int i = 0;i < spaces; i++)
	{
		if (wordToGuess[i].ToString() != correctCharacterAccumulator[i])
		{
			return false;
		}
	}
	return true;
}

//Prints the user interface
void PrintUserInterface()
{
	Console.Clear();
	PrintcorrectCharacterAccumulator();
	Console.Write("\x1b[39m");
	Console.WriteLine($"You have {lifes} Lifes left");
	Console.WriteLine();
	Console.WriteLine(charactersGuessed);
	Console.WriteLine();
	Console.Write("\x1b[39m");
	Console.Write("Input a character to test:");
}

//Prints the loosing screen
void PrintLoosingScreen()
{
	Console.Clear();
	Console.WriteLine("Sorry dude, you're out of lifes");
	Console.WriteLine($"The word was {wordToGuess}");
}

//Prints winning screen
void PrintWinningScreen()
{
	Console.Clear();
	Console.WriteLine(wordToGuess);
	Console.WriteLine("Correct!");
}

//Prints main menu
void PrintMainMenu()
{
	Console.WriteLine("Welcome to Emil Hellmans hangman game.\nThis is a singleplayer game where you have to guess a word.");
	Console.WriteLine("There are two game modes to choose from, classical, and typewriting monkey.");
	Console.WriteLine("\n1:[Classical]\n2:[Typewriting monkey]\n3:[Quit]");
	Console.Write("Please input the number for the game mode you want to play:");
	temporarygameModeHolding = Console.ReadLine();
	gameMode = int.TryParse(temporarygameModeHolding, out gameMode) ? gameMode : 4;
}