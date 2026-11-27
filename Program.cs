using Pikachu_oppgave;



var myPokemon = new Pokemon("Pikachu", 50, 21);
var enemyPokemon = new Pokemon("Jolteon", 35, 18);
Console.WriteLine($"Min {myPokemon.Name} har {myPokemon.Health}hp og er level {myPokemon.Level}.");
Console.WriteLine($"Motstanderen min sin {enemyPokemon.Name} har {enemyPokemon.Health}hp og er level {enemyPokemon.Level}.");
Console.WriteLine("\nHva vil du gjøre?");
Console.WriteLine("  1. Vanlig angrep");
Console.WriteLine("  2. Spesial angrep");
var choice = Console.ReadLine();
if (choice == "1")
{
    Console.WriteLine($"Critical hit! Motstanderen din sin {enemyPokemon.Name} tok 35 damage." +
        "Du vant.");
}
else if (choice == "2")
{
    Console.WriteLine("Du gjorde 30 damage!");
    enemyPokemon.Health -= 30;
    Console.WriteLine($"Din motstander sin {enemyPokemon.Name} har nå {enemyPokemon.Health}hp");
}
else {
    Console.WriteLine("Pikachu forstår ikke hva du mener. Motstanderen din angriper og " +
        "får critical hit. Du tapte.");
}