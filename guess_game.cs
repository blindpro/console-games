namespace console_games.games;
class guess_game
{
private int num;
private Random rand = new Random();
private int trys = 0;
public bool game => trys<3;
public bool completed = false;
public guess_game()
{
Console.WriteLine("Welcome too guess the number! Your job is to take 3 trys to try to guess the correct number from 1 to 10. Good luck!")  ;
num = rand.Next(1,11);
}
public bool guess(int number)
{
trys++;
if(number<num)
{
Console.WriteLine("number is too low");
return false;
}
else if(number>num)
{
Console.WriteLine("number is too hi");
return false;
}
Console.WriteLine("That is the right number! Good work!");
completed = true;
return true;
}
public int get_num()
{
Console.WriteLine("Please enter a number");
int input;
if(!int.TryParse(Console.ReadLine(), out input))
        {
Console.WriteLine("That is not a number! Please enter number");
return get_num();
}
return input;
}
}