namespace Breakout.Level.LevelParser;

/// <summary>
/// A class for mapping data.
/// </summary>
public class Mapper : IMapper {
    /// <summary>
    /// Maps the data to a dictionary using the specified key to split and a validator delegate.
    /// </summary>
    /// <param name="data">The data to be mapped.</param>
    /// <param name="keyToSplit">The key used to split the data.</param>
    /// <param name="validator">The validator delegate used to validate the data.</param>
    /// <returns>A dictionary containing the mapped data.</returns>
    public Dictionary<string, string> MapDataToDict(IEnumerable<string> data, string keyToSplit, ValidatorDelegate validator) {
        Dictionary<string, string> dict = new();
        if (keyToSplit != null) {
            foreach (string line in data) {
                if (!validator(line)) {
                    return new Dictionary<string, string>();
                }
                string[] parts = line.Split(keyToSplit);
                dict.Add(parts[0], parts[1]);
            }
        }
        return dict;
    }
}
