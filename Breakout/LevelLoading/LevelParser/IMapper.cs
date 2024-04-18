namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public interface IMapper {
    Dictionary<string, string> MapDataToDict(IEnumerable<string> data, string keyToSplit, IValidate<IEnumerable<string>> validator);
}