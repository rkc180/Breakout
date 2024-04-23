namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class Mapper : IMapper {

    public Dictionary<string, string> MapDataToDict(IEnumerable<string> data, IValidate<IEnumerable<string>> validator) {
        string? keyToSplit = null;
        Dictionary<string, string> dict = new Dictionary<string, string>();
        if (validator.GetType() == typeof(ValidatorLegend)) {
            keyToSplit = ") ";
        }
        else if (validator.GetType() == typeof(ValidatorMetaData)) {
            keyToSplit = ": ";
        }
        if (validator.Validate(data) && keyToSplit != null) {
            foreach (string line in data) {
                string[] parts = line.Split(keyToSplit);
                dict.Add(parts[0], parts[1]);
            }
        }
        return dict;
    }
}
