//This is a hangman game program which uses random words from an api

Random rnd = new Random();

HttpClient sharedClient = new()
{
	BaseAddress = new Uri("https://random-word-api.herokuapp.com/word"),
};

bool isCorrect;
bool guessedCorrectly;
int spaces;
int lifes = 11;
int gamemode;
string temporaryGamemodeHolding;
string[] correctCharacterAccumulator;
string characterAccumulator ="";
string userWordInput;
string wordToGuess;
string charactersGuessed = "";
string characterHolding = "";

PrintMainMenu();

//Fetches the word from the API and trims it for use if the user choose classical
if (gamemode == 1) {
wordToGuess = await sharedClient.GetStringAsync("");
wordToGuess = wordToGuess.Trim('[', ']', '"');
}
else
{
    //Else it generates a random string of characters between 2 and 19 long with characters between a and z
    wordToGuess = "";
    int wordLength = rnd.Next(2,20);
    for (int i = 0;i < wordLength ; i++)
    {
        char j = (char) ( (int) 'a' + rnd.Next(26));
        wordToGuess += j;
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

    if (!characterAccumulator.Contains(userWordInput))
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
        //If the user inputed a string longer than one character, then the input is treated like a word and is checked if it is equal to wordToGuess
        else
        {
            if (userWordInput.Length == wordToGuess.Length)
            {
                if (wordToGuess == userWordInput)
                {
                    isCorrect = true;
                }
            }
            else
            {
                lifes -= 2;
                isCorrect = false;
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
    Console.WriteLine("There are two gamemodes to choose from, classical, and typewriting monkey.");
    Console.WriteLine("\n1:[Classical]\n2:[Typewriting monkey]");
    Console.Write("Please input the number for the gamemode you want to play:");
    temporaryGamemodeHolding = Console.ReadLine();
    gamemode = int.Parse(temporaryGamemodeHolding);
}