namespace Breakout.Level.Level;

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
    /// An integer representing the time in the level. 
    /// If the level does not have time then it is null.
    /// </summary>
    int? TimeInLevel {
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