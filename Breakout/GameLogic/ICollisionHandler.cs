namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level.Level;
using DIKUArcade.Entities;

/// <summary>
/// An interface for handling collisions in the game.
/// </summary>
public interface ICollisionHandler {
    /// <summary>
    /// Handles all collisions in the game.
    /// </summary>
    /// <param name="level">The current game level.</param>
    /// <param name="player">The player entity.</param>
    /// <param name="balls">The container of balls.</param>
    /// <param name="specialEffects">The container of special effects.</param>
    void HandleCollision(ILevel level, Player player, EntityContainer<Ball> balls, EntityContainer<Entity> specialEffects);
}