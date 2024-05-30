namespace Breakout.Level.LevelParser;

/// <summary>
/// Interface for validating data.
/// </summary>
public interface IValidator {
    /// <summary>
    /// Validates the map data.
    /// </summary>
    /// <param name="data">The map data to validate.</param>
    /// <returns>True if the map data is valid, false otherwise.</returns>
    bool ValidateMapData(IEnumerable<string> data);

    /// <summary>
    /// Validates the metadata of a level.
    /// </summary>
    /// <param name="data">The metadata to validate.</param>
    /// <returns>True if the metadata is valid, false otherwise.</returns>
    bool ValidateMetaData(string data);

    /// <summary>
    /// Validates the legend data for a level.
    /// </summary>
    /// <param name="data">The legend data to validate.</param>
    /// <returns>True if the legend data is valid, false otherwise.</returns>
    bool ValidateLegendData(string data);

    /// <summary>
    /// Validates the level data.
    /// </summary>
    /// <param name="data">The level data to be validated.</param>
    /// <returns>True if the level data is valid, false otherwise.</returns>
    bool ValidateLevelData(LevelData data);
}