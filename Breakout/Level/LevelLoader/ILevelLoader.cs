namespace Breakout.Level.LevelLoader;

using DIKUArcade.Entities;

/// <summary>
/// Interface for a level loader.
/// </summary>
interface ILevelLoader {
    /// <summary>
    /// Loads a level from a text file.
    /// </summary>
    /// <param name="fileName">The name of the text file to load the level from.</param>
    /// <returns>An EntityContainer containing the entities loaded from the level file.</returns>
    EntityContainer<Entity> LoadLevel(string fileName);

    /// <summary>
    /// Loads the level data from a text file.
    /// </summary>
    /// <returns>The level data.</returns>
    LevelData LoadLevelData(string fileName);
}

