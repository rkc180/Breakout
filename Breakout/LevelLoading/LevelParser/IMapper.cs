namespace Breakout.LevelLoading.LevelParser;

public delegate bool Validator(string data);

public interface IMapper {
    Dictionary<string, string> MapDataToDict(IEnumerable<string> data, string keyToSplit, Validator validator);
}