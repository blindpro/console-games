namespace console_games.games;
class typing_reaction
{
private string[] letters = new string[26] {"a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z"};
private Random rand = new Random();
private int fails = 0;
public int total = 0;
public bool game => fails<5;
public typing_reaction()
{
Console.WriteLine("Welcome to typing reaction! Your job is to type all the letters you hear. go!");
}
public string generate()
{
int num = rand.Next(letters.Length);
string letter = letters[num];
Console.WriteLine(letter);
return letter;
}
public string get_letter()
{
string input = Console.ReadLine();
return input;
}
public bool valadate(string letter, string input)
{
if(letter != input)
{
fails++;
Console.WriteLine("Wrong!");
return false;
}
else
{
Console.WriteLine("Grate job!");
total++;
return true;
}
}
}