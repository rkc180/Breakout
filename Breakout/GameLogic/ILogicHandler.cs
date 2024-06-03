namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level.LevelManager;
using DIKUArcade.Entities;

/// <summary>
/// An interface for game logic.
/// </summary>
interface ILogicHandler {
    /// <summary>
    /// Updates game and checks for win and lose conditions.
    /// </summary>
    /// <param name="player">The player entity.</param>
    /// <param name="balls">The ball container.</param>
    /// <param name="level">The current level.</param>
    void Update(ref Player player, ref EntityContainer<Ball> ball, ILevelManager level);
}