namespace Breakout.Level.LevelParser;

public interface ILevelParser {
    LevelData ParseLevel(IEnumerable<string> data);
}