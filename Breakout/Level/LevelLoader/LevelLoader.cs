namespace Breakout.Level.LevelLoader;

using Breakout.Level.LevelCreator;
using Breakout.Level.LevelParser;
using Breakout.Level.LevelReader;
using DIKUArcade.Entities;

/// <summary>
/// A class for loading levels.
/// </summary>
public class LevelLoader : ILevelLoader {
    /// <summary>
    /// Object for reading from the text file.
    /// </summary>
    private readonly ILevelReader levelReader;
    /// <summary>
    /// Object for parsing the read data.
    /// </summary>
    private readonly ILevelParser levelParser;

    /// <summary>
    /// Object for creating the level from the parsed data.
    /// </summary>
    private readonly ILevelCreator levelCreator;

    public LevelLoader() {
        this.levelReader = new LevelReader();
        this.levelParser = new LevelParser();
        this.levelCreator = new LevelCreator();
    }

    /// <summary>
    /// Loads a level from a text file.
    /// </summary>
    /// <param name="fileName">The name of the text file to load the level from.</param>
    /// <returns>An EntityContainer containing the entities loaded from the level file.</returns>
    public EntityContainer<Entity> LoadLevel(string fileName) {
        IEnumerable<string> data = this.levelReader.ReadLevel(fileName);
        LevelData newData = this.levelParser.ParseLevel(data);
        return this.levelCreator.CreateLevel(newData);
    }

    /// <summary>
    /// Loads the level data from a text file.
    /// </summary>
    /// <returns>The level data.</returns>
    public LevelData LoadLevelData(string fileName) {
        IEnumerable<string> data = this.levelReader.ReadLevel(fileName);
        return this.levelParser.ParseLevel(data);
    }
}
