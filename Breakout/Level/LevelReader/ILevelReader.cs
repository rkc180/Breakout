namespace Breakout.Level.LevelReader;


/// <summary>
/// Interface for reading levels from text files.
/// </summary>
public interface ILevelReader {
    /// <summary>
    /// Reads all lines from a text file.
    /// </summary>
    /// <param name="fileName">The name of the text file to read from.</param>
    /// <returns>A list of strings corresponding to the lines of the text file.</returns>
    IEnumerable<string> ReadLevel(string fileName);
}
