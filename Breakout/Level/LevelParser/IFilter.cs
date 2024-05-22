namespace Breakout.Level.LevelParser;

public interface IFilter {
    IEnumerable<string> GetDataByKey(IEnumerable<string> data, string keyToFind);
}