namespace Breakout.Level.LevelManager;

using Breakout.Level.Level;

/// <summary>
/// An interface for a level manager.
/// </summary>
public interface ILevelManager {
    /// <summary> Contains the currently active level. </summary>
    ILevel ActiveLevel {
        get;
    }
    /// <summary>
    /// Proceeds to the next level in the game.
    /// </summary>
    void NextLevel();

    /// <summary>
    /// Loads all levels from the specified file name.
    /// </summary>
    /// <param name="fileName">The base name of the level files.</param>
    void LoadAllLevels(string fileName);

    /// <summary>
    /// Renders the active level.
    /// </summary>
    void Render();
}