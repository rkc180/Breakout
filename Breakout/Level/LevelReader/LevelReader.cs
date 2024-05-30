namespace Breakout.Level.LevelReader;

using DIKUArcade.Utilities;

public class LevelReader : ILevelReader {
    /// <summary>
    /// Reads all lines from a text file.
    /// </summary>
    /// <param name="fileName">The name of the text file to read from.</param>
    /// <returns>A list of strings corresponding to the lines of the text file.</returns>
    public IEnumerable<string> ReadLevel(string fileName) {
        List<string> data = new();
        string filePath = Path.Combine(FileIO.GetProjectPath(), "Assets/Levels", fileName);
        if (!File.Exists(filePath)) {
            return data;
        }
        using (StreamReader reader = new(filePath)) {
            string? line;
            while ((line = reader.ReadLine()) != null) {
                data.Add(line);
            }
        }
        return data;
    }
}