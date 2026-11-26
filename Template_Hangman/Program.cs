//This is a hangman game program which uses random words from an api

HttpClient sharedClient = new()
{
	BaseAddress = new Uri("https://random-word-api.herokuapp.com/word"),
};

bool isCorrect;
bool guessedCorrectly;
int spaces;
int lifes = 11;
string[] characterAccumulator;
string userWordInput;
string wordToGuess;
string charactersGuessed;
string characterHolding = "";

//Fetches the word from the API and trims it for use
wordToGuess = await sharedClient.GetStringAsync("");
wordToGuess = wordToGuess.Trim('[', ']', '"');
spaces = wordToGuess.Length;

//Declares how long the array which will be shown to the user is and fills it with underscores
characterAccumulator = new string[spaces];
FillUnderscore();


//Debugging code, REMOVE LATER
Console.WriteLine(wordToGuess);
Console.WriteLine(spaces);

//Begins the loop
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
    Console.WriteLine(characterHolding);

    //Fetches user input and formats it to lowercase
    userWordInput = Console.ReadLine();
	userWordInput = userWordInput.ToLower();


//Checks if the users input is 1 or larger and checks the word accordingly
	if (userWordInput.Length == 1)
	{
		characterHolding = userWordInput;
		isCorrect = false;
		guessedCorrectly = false;
		for (int i = 0;	i <= spaces-1; i++)
		{
			if (wordToGuess[i] == userWordInput[0])
			{
				characterAccumulator[i] = userWordInput;
				guessedCorrectly = true;
			}
		}	
	if (!guessedCorrectly)
		{
			lifes--;
			characterHolding += "\x1b[92m";
		}
	}
	else
	{
		if (userWordInput.Length == wordToGuess.Length)
		{
			if  (wordToGuess == userWordInput)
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
		characterAccumulator[i] = "_";
	}
}
//Prints the final word array
void PrintcharacterAccumulator()
{
	for (int i = 0; i < spaces; i++)
	{
		Console.Write(characterAccumulator[i]);
	}
	Console.WriteLine();
}

//Compares wordToGuess to characterAccumulator
bool CompareStrings()
{
	for (int i = 0;i < spaces; i++)
	{
		if (wordToGuess[i].ToString() != characterAccumulator[i])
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
    PrintcharacterAccumulator();
    Console.WriteLine($"You have {lifes} Lifes left");
    Console.WriteLine();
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