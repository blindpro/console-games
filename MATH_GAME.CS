namespace console_games.games;
class math_game
{
private int fails = 0;
private int total = 0;
private Random rand = new Random();
public bool game => fails<5;
public math_game()
{
Console.WriteLine("Welcome to the math game! You will praforme basic adition until you miss 5 problems. go!");
}
public int generate_problem()
{
int num1 = rand.Next(20);
int num2 = rand.Next(20);
Console.WriteLine($"{num1} + {num2}");
int value = num1+num2;
return value;
}
public int get_num()
{
Console.WriteLine("enter your answer");
int output;
if(!int.TryParse(Console.ReadLine(), out output))
{
Console.WriteLine("That is not a number!");
}
return output;
}
public bool valadate(int input, int output)
{
if(input != output)
{
Console.WriteLine("That is incorrect");
fails++;
return false;
}
else
{
Console.WriteLine("Correct! Nice job!");
return true;
}
}
}