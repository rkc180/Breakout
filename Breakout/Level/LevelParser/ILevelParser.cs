namespace Breakout.Level.LevelParser;

/// <summary>
/// Interface for parsing level data.
/// </summary>
public interface ILevelParser {
    /// <summary>
    /// Parses the data into LevelData.
    /// </summary>
    /// <param name="data">The data to parse.</param>
    /// <returns>The level data in a LevelData object.</returns>
    LevelData ParseLevel(IEnumerable<string> data);
}