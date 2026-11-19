//This is a hangman game program which uses random words from an api

HttpClient sharedClient = new()
{
	BaseAddress = new Uri("https://random-word-api.herokuapp.com/word"),
};

bool isCorrect = true;
bool guessedCorrectly = false;
int spaces = 0;
int lifes = 11;
string[] finalWord;
string userWord;
string wordToGuess;

//Fetches the word from the API and trims it for use
wordToGuess = await sharedClient.GetStringAsync("");
wordToGuess = wordToGuess.Trim('[', ']', '"');
spaces = wordToGuess.Length;

//Declares how long the array which will be shown to the user is and fills it with underscores
finalWord = new string[spaces];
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


	//Fetches user input and formats it to lowercase
	userWord = Console.ReadLine();
	userWord = userWord.ToLower();


//Checks if the users input is 1 or larger and checks the word accordingly
	if (userWord.Length == 1)
	{
		isCorrect = false;
		guessedCorrectly = false;
		for (int i = 0;	i <= spaces-1; i++)
		{
			if (wordToGuess[i] == userWord[0])
			{
				finalWord[i] = userWord;
				guessedCorrectly = true;
			}
		}
	
	if (!guessedCorrectly)
		{
			lifes--;
		}
	}
	else
	{
		Console.WriteLine("Thy see many");
		if (userWord.Length == wordToGuess.Length)
		{
			int index = 0;
			while (index <= userWord.Length - 1)
			{
				if (userWord[index] == wordToGuess[index]) {
					index++;
                } else
				{
					isCorrect = false;
				}
            } 
		}
		else
		{
			lifes -= 2;
		}
    }

	if (CompareWords)
	{
		Console.Clear();
		Console.WriteLine(wordToGuess);
		Console.WriteLine("Correct!");
		break;
	}
}

//Fills the final word array with underscores
void FillUnderscore()
{
	for (int i = 0; i < spaces; i++)
	{
		finalWord[i] = "_";
	}
}
//Prints the final word array
void PrintFinalWord()
{
	for (int i = 0; i < spaces; i++)
	{
		Console.Write(finalWord[i]);
	}
	Console.WriteLine();
}

//Checks if the users word is equal to the word to guess
bool CompareWords(string wordToGuess, string userWord)
{
	bool isEqual = true;
    if (userWord.Length == wordToGuess.Length)
    {
        int index = 0;
        while (index <= userWord.Length - 1)
        {
            if (userWord[index] == wordToGuess[index])
            {
                index++;
            }
            else
            {
                isEqual = false;
            }
        }
    } else
	{
		isEqual = false;
	}
		return isEqual;
}

//Prints the user interface
void PrintUserInterface()
{
    Console.Clear();
    PrintFinalWord();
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