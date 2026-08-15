namespace console_games;
using System;
using console_games.games;
class Program
{
static void Main()
{
Console.WriteLine("Welcome to console games! This is a program that contains multable games that can be played in the consle");
Console.WriteLine("Please select a game to play. games. 1. guess the number. 2. Typing reaction. 3. Math game. 4. rock paper sizzers.");
int selected = int.Parse(Console.ReadLine());
if(selected == 1)
{
game_runner.run_guess_game();
}
else if(selected == 2)
{
game_runner.run_typing_game();
}
else if(selected == 3)
{
game_runner.run_math_game();
}
else if(selected == 4)
{
game_runner.run_rps();
}
}
}