namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level.Level;
using DIKUArcade.Entities;

/// <summary>
/// Handles the special effects in the game.
/// </summary>
public interface IEffectHandler {
    /// <summary>
    /// Handles the special effects in the game.
    /// </summary>
    /// <param name="effect">The effect to handle.</param>
    /// <param name="player">The player affected by the hazard.</param>
    /// <param name="balls">The container of balls.</param>
    /// <param name="level">The level.</param>
    void HandleSpecialEffects(Entity effect, Player player, EntityContainer<Ball> balls, ILevel level);
}