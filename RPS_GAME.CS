namespace console_games.games;
class rps_game
{
private int rounds = 0;
private int player_wins = 0;
private int computer_wins = 0;
private Random rand = new Random();
public bool complete = false;
public rps_game()
{
Console.WriteLine("Welcome to rock paper sizzers. You will play vs computer controled player.");
}
public int get_input()
{
Console.WriteLine($"round {rounds}");
Console.WriteLine("Enter 1 for rock, 2 for paper, 3 for sizzers");
int input;
if(!int.TryParse(Console.ReadLine(),out input))
{
Console.WriteLine("That is not a number!");
return get_input();
}
if(input == 1)
{
Console.WriteLine("You selected rock");
}
else if(input == 2)
{
Console.WriteLine("You selected paper");
}
else if(input == 3)
{
Console.WriteLine("You selected sizzers");
}
else
{
Console.WriteLine("That is a invalid number.");
return get_input();
}
return input;
}
public int get_computer_choice()
{
int num = rand.Next(1,4);
if(num == 1)
{
Console.WriteLine("Computer chooses rock");
}
else if(num == 2)
{
Console.WriteLine("Computer chooses paper");
}
else
{
Console.WriteLine("Computer chooses sizzers");
}
return num;
}
public void get_winner(int input, int output)
{
if(input == output)
{
Console.WriteLine("Its a tie!");
}
else if(input == 1 && output == 3 || input == 2 && output == 1 || input == 3 && output == 2)
{
Console.WriteLine("You winn the round!");
player_wins ++;
}
else
{
Console.WriteLine("Computer wins the round!");
computer_wins++;
}
if(player_wins == 3)
{
Console.WriteLine("You win the hole game! Grate job!");
complete = true;
}
else if(computer_wins == 3)
{
Console.WriteLine("The computer wins the hole game!");
complete = true;
}
else
{
rounds++;
Console.WriteLine("next round!");
}
}
}