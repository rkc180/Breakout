namespace Breakout.LevelLoading.LevelReader;

public interface ILevelReader {
    IEnumerable<string> ReadLevel(string fileName);
}
