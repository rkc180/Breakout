namespace Breakout.LevelLoading.LevelReader;

using DIKUArcade.Utilities;

public class LevelReader : ILevelReader {

    // StreamReader CAN read a file if it doesnt have access to it.
    // It handles if the file doesnt exists.
    public IEnumerable<string> ReadLevel(string fileName) {
        List<string> data = new List<string>();
        string filePath = Path.Combine(FileIO.GetProjectPath(), "Assets/Levels", fileName);
        if (!File.Exists(filePath)) {
            return data;
        }
        using (StreamReader reader = new StreamReader(filePath)) {
            string? line;
            while ((line = reader.ReadLine()) != null) {
                data.Add(line);
            }
        }
        return data;
    }
}