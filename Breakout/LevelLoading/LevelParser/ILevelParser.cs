namespace Breakout.LevelLoading.LevelParser;

public interface ILevelParser {
    LevelData ParseLevel(IEnumerable<string> data);
}