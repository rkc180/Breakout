namespace Breakout.Level.LevelCreator;

using Breakout.Level;
using DIKUArcade.Entities;

/// <summary>
/// Interface for creating levels.
/// </summary>
interface ILevelCreator {
    /// <summary>
    /// Creates a level based on the provided level data.
    /// </summary>
    /// <param name="levelData">The data used to create the level.</param>
    /// <returns>The entity container containing the entities of the created level.</returns>
    EntityContainer<Entity> CreateLevel(LevelData levelData);
}