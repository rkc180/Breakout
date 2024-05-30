namespace Breakout.Level.LevelParser;

/// <summary>
/// Interface for filtering data.
/// </summary>
public interface IFilter {
    /// <summary>
    /// Retrieves data based on a specified key.
    /// </summary>
    /// <param name="data">The data to search.</param>
    /// <param name="keyToFind">The key to search for.</param>
    /// <returns>Data that was within the key scope.</returns>
    IEnumerable<string> GetDataByKey(IEnumerable<string> data, string keyToFind);
}