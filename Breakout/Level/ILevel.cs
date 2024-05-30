namespace Breakout.Level;

using DIKUArcade.Entities;

/// <summary>
/// Represents an interface for a game level.
/// </summary>
public interface ILevel {
    /// <summary>
    /// Gets the container containing the map entities.
    /// </summary>
    EntityContainer<Entity> MapEntities {
        get;
    }
    /// <summary>
    /// Gets the container containing the special effects entities.
    /// </summary>
    EntityContainer<Entity> SpecialEffectEntities {
        get;
    }

    /// <summary>
    /// Increments the time in the level if it has a timer.
    /// </summary>
    void IncrementTime();

    /// <summary>
    /// Decrements the time in the level if it has a timer.
    /// </summary>
    void DecrementTime();

    /// <summary>
    /// Renders the level.
    /// </summary>
    void Render();

    /// <summary>
    /// Load the next level.
    /// </summary>
    void NextLevel();

    /// <summary>
    /// Checks if the level is completed.
    /// </summary>
    /// <returns>True if the level is completed, false otherwise.</returns>
    bool IsLevelDone();

    /// <summary>
    /// Checks if the time is over in the level.
    /// </summary>
    /// <returns>True if the time is over, false otherwise.</returns>
    bool IsTimeOver();
}