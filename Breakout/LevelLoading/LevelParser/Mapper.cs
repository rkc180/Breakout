namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class Mapper : IMapper {

    public Dictionary<string, string> MapDataToDict(IEnumerable<string> data, string keyToSplit, IValidate<IEnumerable<string>> validator) {
        Dictionary<string, string> dict = new Dictionary<string, string>();
        if (validator.Validate(data)) {
            foreach (string line in data) {
                string[] parts = line.Split(keyToSplit);
                dict.Add(parts[0], parts[1]);
            }
        }
        return dict;
    }
}
