//This is a hangman game program which uses random words from an api
HttpClient sharedClient = new()
{
    BaseAddress = new Uri("https://random-word-api.herokuapp.com/word"),
};

string userWord;
string guessingWord;
int spaces = 0;
int[] alphabet;
string[] finalWord;

//Declares the alphabet array to be 26 elements long as for the english language only has 26 characters
alphabet = new int[26];

//Fetches the word from the API and trims it for use
guessingWord = await sharedClient.GetStringAsync("");
guessingWord = guessingWord.Trim('[', ']', '"');
spaces = guessingWord.Length;

//declares how long the array which will be shown to the user is and fills it with underscores
finalWord = new string[spaces];
FillUnderscore();


//Debugging code, REMOVE LATER
Console.WriteLine(guessingWord);
Console.WriteLine(spaces);

//Begins the loop
while (true)
{
    PrintFinalWord();
    Console.WriteLine();
    Console.Write("Input a character to test:");

    userWord = Console.ReadLine();
    userWord.ToLower();
}

//fills the final word array with underscores
void FillUnderscore ()
{
    for (int i = 0; i < spaces; i++)
    {
        finalWord[i] = "_ ";
    }
}
//prints the final word array
void PrintFinalWord()
{
    for(int i = 0;i < spaces; i++)
    {
        Console.Write(finalWord[i]);
    }
}