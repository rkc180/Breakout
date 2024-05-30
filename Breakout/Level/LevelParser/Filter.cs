namespace Breakout.Level.LevelParser;

/// <summary>
/// A class for extracting specific data.
/// </summary>
public class Filter : IFilter {

    /// <summary>
    /// Retrieves data based on a specified key.
    /// </summary>
    /// <param name="data">The data to search.</param>
    /// <param name="keyToFind">The key to search for.</param>
    /// <returns>Data that was within the key scope.</returns>
    public IEnumerable<string> GetDataByKey(IEnumerable<string> data, string keyToFind) {
        bool inData = false;
        List<string> foundData = new();

        foreach (string line in data) {
            if (line.ToLower().Contains(keyToFind + ":")) {
                inData = true;
                continue;
            }
            if (line.ToLower().Contains(keyToFind + "/")) {
                inData = false;
                break;
            }
            if (inData) {
                foundData.Add(line);
            }
        }
        if (inData == false) {
            return foundData;
        } else {
            return new List<string>();
        }
    }
}