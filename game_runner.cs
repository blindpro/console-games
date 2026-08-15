namespace console_games;
using console_games.games;
static class game_runner
{
public static void run_guess_game()
{
guess_game g = new guess_game();
while(g.game)
{
g.guess(g.get_num());
}
if(!g.game && g.completed == false)
{
Console.WriteLine("You are out of trys, you lost!");
}
}
public static void run_typing_game()
{
typing_reaction g = new typing_reaction();
while(g.game)
{
g.valadate(g.generate(),g.get_letter());
}
if(!g.game)
{
Console.WriteLine($"You faild 5 times you lost! You got {g.total} correct.");
}
}
public static void run_math_game()
{
	math_game m = new math_game();
while(m.game)
{
m.valadate(m.generate_problem(),m.get_num());
}
if(!m.game)
{
Console.WriteLine("You are out of trys, you lost!");
}
}
public static void run_rps()
{
var r = new rps_game();
while(!r.complete)
{
r.get_winner(r.get_input(), r.get_computer_choice());
}
}
}