HttpClient sharedClient = new()
{
    BaseAddress = new Uri("https://random-word-api.herokuapp.com/word"),
};

string UserWordInput;
string GuessingWord;
int Spaces = 0;

GuessingWord = await sharedClient.GetStringAsync("");
GuessingWord = GuessingWord.Trim('[', ']', '"');
Spaces = GuessingWord.Length;

Console.WriteLine(GuessingWord);
Console.WriteLine(Spaces);

for (int i = 0; i < Spaces; i++)
{
    Console.Write("_ ");
}