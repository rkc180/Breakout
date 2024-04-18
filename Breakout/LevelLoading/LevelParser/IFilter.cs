namespace Breakout.LevelLoading.LevelParser;

public interface IFilter {
    IEnumerable<string> GetDataByKey(IEnumerable<string> data, string keyToFind);
}