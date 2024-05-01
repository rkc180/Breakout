namespace Breakout.LevelLoading.LevelParser;

public delegate bool ValidatorDelegate(string data);

public interface IMapper {
    Dictionary<string, string> MapDataToDict(IEnumerable<string> data, string keyToSplit, ValidatorDelegate validator);
}