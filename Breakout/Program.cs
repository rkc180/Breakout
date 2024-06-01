namespace Breakout;

using Breakout.Level;
using DIKUArcade.GUI;

/// <summary>
/// A class for running our program.
/// </summary>
class Program {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    static void Main(string[] args) {
        var windowArgs = new WindowArgs() { Title = "Breakout" };
        var game = new Game(windowArgs);
        game.Run();
    }
}