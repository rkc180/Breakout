namespace Breakout.LevelLoading.LevelParser;

public class Mapper : IMapper {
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
